// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Utils;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Text;
using System.Threading;

namespace BootstrapClient.Web.Shared.Services;

class DefaultRs422Service : IRs422Service, IDisposable
{
    private readonly ConcurrentDictionary<string, (ITcpClientService Client, Rs422lanpz1Entity Item)> _clients = new();

    private readonly BlockingCollection<IRs4227vEntity> _messageQueue = new(new ConcurrentQueue<IRs4227vEntity>());

    private readonly IRs42211v1 _log1;


    private readonly CancellationTokenSource _rs422cellationTokenSource = new();

    private readonly ConcurrentDictionary<int, LoopSendTask> _loopCache = new();

    public bool IsConnected => _clients.Count > 0 && _clients.Values.Any(i => i.Client.IsConnected);

    private readonly IRs4221v1 _rs4221v1Service;
    private readonly IRs4222v1 _rs4222v1Service;
    //private readonly IRs4227v1 _Rs4227v1Service;
    //private readonly IRs4222v1 _Rs4222v1Service;
    //private readonly IRs4228v1 _Rs4228v1Service;
    //private readonly IRs4229v1 _Rs4229v1Service;
    //private readonly IRs42210v1 _Rs42210v1Service;
    //private readonly IRs422log1 _Rs422log1Service;
    //private readonly IRs422log2 _Rs422log2Service;
    //private readonly IRs422log3 _Rs422log3Service;
    //private readonly IRs422log4 _Rs422log4Service;
    //private readonly IRs422log5 _Rs422log5Service;
    //private readonly IRs422log7 _Rs422log7Service;

    private readonly List<Rs422gzpz1Entity> _gzItems = [];
    private readonly List<Rs422ecdhpz1Entity> _ecItems = [];
    private readonly List<Rs422gzzmspz1Entity> _zmItems = [];

    private List<Rs4221v1Entity> Rs4221v1Items = [];
    private List<Rs4222v1Entity> Rs4222v1Items = [];
    //private List<Rs4227v1Entity> Rs4227v1Items = [];
    //private List<Rs4222v1Entity> Rs4222v1Items = [];
    //private List<Rs4228v1Entity> Rs4228v1Items = [];
    //private List<Rs4229v1Entity> Rs4229v1Items = [];
    //private List<Rs42210v1Entity> Rs42210v1Items = [];

    private readonly ILogger<DefaultRs422Service> _logger;

    public DefaultRs422Service(IRs42211v1 log, IRs422gzpz1 gzService, IRs422ecdhpz1 ecService, IRs422gzzmspz1 zmService, IRs4221v1 rs4221v1Service, IRs4222v1 rs4222v1Service, ILogger<DefaultRs422Service> logger)
    {
        _logger = logger;
        _log1 = log;
        _rs4221v1Service = rs4221v1Service;
        _rs4222v1Service = rs4222v1Service;

        _gzItems.AddRange(gzService.GetAll(new PetaPoco.Sql("select * from RS422GZPZ")).Where(i => i.YXX));
        _ecItems.AddRange(ecService.GetAll(new PetaPoco.Sql("select * from RS422RCDHPZ")).Where(i => i.YXX));
        _zmItems.AddRange(zmService.GetAll(new PetaPoco.Sql("select * from RS422GZZMSPZ")).Where(i => i.YXX));


        Rs4221v1Items = _rs4221v1Service.GetAll(new PetaPoco.Sql("select * from RS422APIDQ"));//Rs4221v1 常规遥测1(快帧) C0
        Rs4222v1Items = _rs4222v1Service.GetAll(new PetaPoco.Sql("select * from RS422APIDS"));//Rs4222v1 常规遥测2(慢帧) C1


        Task.Run(DoTask);
    }

    private async Task DoTask()
    {
        while (_rs422cellationTokenSource is { IsCancellationRequested: false })
        {
            try
            {
                if (_messageQueue.TryTake(out var item))
                {
                    await InternalSendAsync(item);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "");
            }
            await Task.Delay(200);
        }
    }

    public ITcpClientService? GetClient(Rs422lanpz1Entity item)
    {
        ITcpClientService? client = null;
        if (_clients.TryGetValue($"{item.RS422IP}:{item.RS422PORT}", out var v))
        {
            client = v.Client;
        }
        return client;
    }

    public async Task ConnectAsync(Rs422lanpz1Entity item)
    {
        var (Client, Item) = _clients.GetOrAdd($"{item.RS422IP}:{item.RS422PORT}", key => (new DefaultTcpClientService(_logger), item));
        if (!Client.IsConnected)
        {
            await Client.ConnectAsync(item.RS422IP, item.RS422PORT);
        }
    }

    public void Disconnect(Rs422lanpz1Entity item)
    {
        if (_clients.TryGetValue($"{item.RS422IP}:{item.RS422PORT}", out var v))
        {
            v.Client.Close();
        }
    }

    public void DisconnectAll()
    {
        foreach (var item in _clients)
        {
            if (item.Value.Client.IsConnected)
            {
                item.Value.Client.Close();
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public void Send(IRs4227vEntity item)
    {
        if (!_messageQueue.IsAddingCompleted)
        {
            _messageQueue.TryAdd(item);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    public bool IsLoopSend(IRs4227vEntity item)
    {
        return _loopCache.TryGetValue(item.ID, out _);
    }

    /// <summary>
    /// 
    /// </summary>
    public void LoopSend(IRs4227vEntity item)
    {
        _loopCache.GetOrAdd(item.ID, key =>
        {
            var task = new LoopSendTask(item, Send);
            return task;
        });
    }

    /// <summary>
    /// 
    /// </summary>
    public void StopLoopSend(IRs4227vEntity item)
    {
        if (_loopCache.TryRemove(item.ID, out var task))
        {
            task.Dispose();
        }
    }
    private async Task InternalSendAsync(IRs4227vEntity item)
    {
        if (item.RS422MODE)
        {
            await ConcurrentSendAsync(item);
        }
        else
        {
            await QueueSendAsync(item);
        }
    }
    private async Task QueueSendAsync(IRs4227vEntity item)
    {
        foreach (var (Client, Item) in _clients.Values)
        {
            await SendItemAsync(item, Client, Item);
        }
    }

    private Task ConcurrentSendAsync(IRs4227vEntity item)
    {
        var tasks = new List<Task>();
        foreach (var v in _clients.Values)
        {
            tasks.Add(SendItemAsync(item, v.Client, v.Item));
        }
        if (tasks.Any())
        {
            Task.WaitAll(tasks.ToArray());
        }
        return Task.CompletedTask;
    }



    private async Task SendItemAsync(IRs4227vEntity item, ITcpClientService client, Rs422lanpz1Entity entry)
    {
        if (client.IsConnected && !string.IsNullOrEmpty(item.ZLZB))
        {
            var zlzb1 = item.ZLZB;
            await client.SendAsync(MessageHelper.ConvertFromHexString(item.ZLZB));
            _log1.SaveAsync(new Rs42211v1Entity()
            {
                TIME = DateTime.Now,
                YID = item.ID,
                ZLDH = item.SIDN,
                ZLMC = item.ZLMC,
                ZLZB = $"发送指令：",
                FHZ = $"{item.ZLZB}",
                RS422JK = $"{entry.RS422MC} {entry.RS422IP}:{entry.RS422PORT}",
                XYID = item.XYBH
            });


            if (item.FHCD > 0)
            {
                var receiveData = await client.Receive(d => item.FHCD, new CancellationTokenSource(500).Token);

                if (receiveData.Count() == item.FHCD)
                {
                    var message = MessageHelper.ConvertToHexString(receiveData.ToArray());
                    //把接收到的数据保存到数据库中
                    _log1.SaveAsync(new Rs42211v1Entity()
                    {
                        TIME = DateTime.Now,
                        YID = item.ID,
                        ZLDH = item.SIDN,
                        ZLMC = item.ZLMC,
                        RS422JK = $"{entry.RS422MC} {entry.RS422IP}:{entry.RS422PORT}",
                        ZLZB = $"返回指令：",
                        FHZ = message,
                        XYID = item.XYBH
                    });

                    // 解包
                    _ = Task.Run(() => UnpackageMessage(message.Replace(" ", "")));
                }
            }

        }
    }

    private void UnpackageMessage(string message)
    {
        // 先解析数据包，再解包
        // 转换 2 进制
        var data = new StringBuilder();

        for (int i = 0; i < message.Length; i += 2)
        {
            var segs = message.Substring(i, 2);
            var segString = segs[0..];

            for (int index = 0; index < segString.Length; index += 2)
            {
                data.Append(Convert.ToString(Convert.ToInt32(segString.Substring(index, 2), 16), 2).PadLeft(8, '0'));
            }
        }
        var id = message[4..8];
        var binDataString = data.ToString();
        //获取实时显示C0 
        var rs4221v1Item = Rs4221v1Items.Last();
        //获取实时显示C1 
        var rs4222v1Item = Rs4222v1Items.Last();
        //var apidysz = "";
        //if (id == "C0")//区分 单帧还是 多帧
        //{
        //    apidysz = binDataString.Substring(0, 10); //用来区分数据包返回值属于APID 单帧
        //}
        //var apid16 = Convert.ToString(Convert.ToInt32(apidysz, 2), 16);//转换16进制

        if (id == "0525")//C0 工作APIID 常规遥测1 C0
        {

            //获取协议ID1
            var xyid1c0 = rs4221v1Item.XYID;



            if (xyid1c0 == "1")
            {
                if (binDataString.Length < (rs4221v1Item.bitsLength + rs4221v1Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Rs4221v1Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;

                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info);
                    if (item.GCZ != gcz)
                    {
                        item.GCZ = gcz;
                        item.GCZ2 = 1;
                        item.Time = DateTime.Now;
                    }
                    else
                    {
                        item.GCZ2 = 0;
                    }
                }
                // 批量更新数据库
                _rs4221v1Service.Update(Rs4221v1Items);
                //存储历史LOG记录

                //Canlog1Entity log = new();

                //log.APID_00C0 = $"00C0";

                //log.SID_00C0 = Can1v1Items[1].GCZ;





                //log.Time = DateTime.Now;
                //_canlog1Service.SaveAsync(log);
            }






        }


        else if (id == "0526")
        {
            //获取协议ID1
            var xyid1c0 = rs4222v1Item.XYID;
            if (xyid1c0 == "1")
            {
                if (binDataString.Length < (rs4222v1Item.bitsLength + rs4222v1Item.bitsStart))//456  152 390
                {
                    return;
                }

                foreach (var item in Rs4222v1Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;

                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info);
                    if (item.GCZ != gcz)
                    {
                        item.GCZ = gcz;
                        item.GCZ2 = 1;
                        item.Time = DateTime.Now;
                    }
                    else
                    {
                        item.GCZ2 = 0;
                    }

                }
                // 批量更新数据库
                _rs4222v1Service.Update(Rs4222v1Items);
            }
        }

    }

    private string CalcGCZ(int cllx, string a1, string clbf, string state_info)
    {
        var gcz = "";
        var ysz16 = Convert.ToInt32(a1, 2).ToString("X");
        var ysz10 = Convert.ToInt32(a1, 2);
        if (cllx == 20)//处理类型 10进制
        {

            gcz = ysz10.ToString();

        }
        else if (cllx == 21)//处理类型 K0; K1
        {
            float clbfk0 = 0f;
            float clbfk1 = 0f;
            if (clbf?.Contains(';') ?? false)
            {
                var segs = clbf.Split(';').Where(i => i.Contains('=')).Select(i => i.Split('=').LastOrDefault()).ToList();
                if (segs.Count > 0 && float.TryParse(segs[0], out var k0))
                {
                    clbfk0 = k0;
                }
                if (segs.Count > 1 && float.TryParse(segs[1], out var k1))
                {
                    clbfk1 = k1;
                }
                var jsgcz = ysz10 * clbfk1 + clbfk0;
                gcz = jsgcz.ToString();
            }
            else
            {
                gcz = "0";
            }
        }
        else if (cllx == 22)//处理类型
        {
            gcz = ysz10.ToString();
        }
        else if (cllx == 23)//处理类型
        {
        }
        else if (cllx == 24)//处理类型16进制uint_hex
        {
            gcz = Convert.ToInt32(a1, 2).ToString("X");
        }
        else if (cllx == 25)//处理类型
        {
        }
        else if (cllx == 26)//处理类型二进制
        {
            gcz = a1;
        }
        else if (cllx == 27)//处理类型10进制 电推进工作模式字
        {
            var item = _gzItems.Find(i => i.GZDH == ysz16);
            if (item != null)//根据GZDH 参数 对应名称
            {
                gcz = item.GZMC;//工字模式名称
            }
        }
        else if (cllx == 271)//处理类型16进制 二次点火故障类型
        {
            var item = _ecItems.Find(i => i.GZDH == ysz16);
            if (item != null)//根据GZDH 参数 对应名称
            {
                gcz = item.GZMC;//工字模式名称
            }
        }
        else if (cllx == 272)//处理类型16进制 
        {
            var item = _zmItems.Find(i => i.GZDH == ysz16);
            if (item != null)//根据GZDH 参数 对应名称
            {
                gcz = item.GZMC;//工字模式名称
            }
        }
        else if (cllx == 28)//处理类型 10进制  判断类型
        {
            if (state_info?.Contains(';') ?? false)
            {
                var segs = state_info.Split(';').Where(i => i.Contains(':')).Select(i => i.Split(':').FirstOrDefault()).ToList();
                if (segs.Count > ysz10)
                {
                    gcz = segs[ysz10];
                }
            }
            else
            {
                gcz = "无匹配项";
            }

        }
        else if (cllx == 29)//处理类型 高低位反转
        {
            if (ysz16.Length == 8)
            {
                var data = new List<byte>();

                for (var index = 0; index < ysz16.Length; index += 2)
                {
                    data.Add(Convert.ToByte(ysz16.Substring(index, 2).ToString(), 16));
                }
                data.Reverse();
                gcz = BitConverter.ToSingle([.. data], 0).ToString();
            }
            else
            {
                gcz = ysz10.ToString();
            }


        }
        else if (cllx == 30)//处理类型 10进制  判断类型
        {
            var r = Convert.ToInt32(a1, 2);
            var a = ((r >> 12) & 0x000F) + 2020; var b = (r >> 8) & 0x000F; var c = (r >> 3) & 0x001F; var d = r & 0x0007;

            gcz = a + "  - " + b + "  - " + c + "  - " + d;

        }
        else if (cllx == 31)//处理类型 10进制  判断类型
        {
            float clbfk0 = 0f;
            float clbfk1 = 0f;
            if (clbf?.Contains(';') ?? false)
            {
                var segs = clbf.Split(';').Where(i => i.Contains('=')).Select(i => i.Split('=').LastOrDefault()).ToList();
                if (segs.Count > 0 && float.TryParse(segs[0], out var k0))
                {
                    clbfk0 = k0;
                }
                if (segs.Count > 1 && float.TryParse(segs[1], out var k1))
                {
                    clbfk1 = k1;
                }
                var jsgcz = Convert.ToInt16(ysz16, 16) * clbfk1 + clbfk0;
                gcz = jsgcz.ToString();
            }
            else
            {
                gcz = "0";
            }

        }
        return gcz;
    }

    private void Dispose(bool disposing)
    {
        if (disposing)
        {
            _messageQueue.CompleteAdding();

            _rs422cellationTokenSource.Cancel();
            _rs422cellationTokenSource.Dispose();
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    class LoopSendTask : IDisposable
    {
        private readonly IRs4227vEntity _item;

        private readonly CancellationTokenSource _rs422cellationTokenSource = new();

        private readonly Action<IRs4227vEntity> _callback;

        public LoopSendTask(IRs4227vEntity item, Action<IRs4227vEntity> callback)
        {
            _item = item;
            _callback = callback;

            if (item.ZLLX > 0)
            {
                Task.Run(DoTask);
            }
        }

        private async Task DoTask()
        {
            while (_rs422cellationTokenSource is { IsCancellationRequested: false })
            {
                try
                {
                    _callback(_item);
                    await Task.Delay(_item.LXJG, _rs422cellationTokenSource.Token);
                }
                catch (OperationCanceledException)
                {

                }
            }
        }

        private void Dispose(bool disposing)
        {
            if (disposing)
            {
                _rs422cellationTokenSource.Cancel();
                _rs422cellationTokenSource.Dispose();
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}

















