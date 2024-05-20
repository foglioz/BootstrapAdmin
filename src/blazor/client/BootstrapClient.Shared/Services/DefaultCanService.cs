// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Utils;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Concurrent;
using System.Text;

namespace BootstrapClient.Web.Shared.Services;

class DefaultCanService : ICanService, IDisposable
{
    private readonly ConcurrentDictionary<string, (ITcpClientService Client, Canlanpz1Entity Item)> _clients = new();

    private readonly BlockingCollection<Can3v1Entity> _messageQueue = new(new ConcurrentQueue<Can3v1Entity>());

    private readonly ICan11v1 _log1;


    private readonly CancellationTokenSource _cancellationTokenSource = new();

    private readonly ConcurrentDictionary<int, LoopSendTask> _loopCache = new();

    public bool IsConnected => _clients.Count > 0 && _clients.Values.Any(i => i.Client.IsConnected);

    private readonly ICan1v1 _can1v1Service;
    private readonly ICan6v1 _can6v1Service;
    private readonly ICan7v1 _can7v1Service;
    private readonly ICan2v1 _can2v1Service;
    private readonly ICan8v1 _can8v1Service;
    private readonly ICan9v1 _can9v1Service;
    private readonly ICanlog1 _canlog1Service;
    private readonly ICanlog2 _canlog2Service;

    private readonly List<Cangzpz1Entity> _gzItems = [];

    private List<Can1v1Entity> Can1v1Items = [];
    private List<Can6v1Entity> Can6v1Items = [];
    private List<Can7v1Entity> Can7v1Items = [];
    private List<Can2v1Entity> Can2v1Items = [];
    private List<Can8v1Entity> Can8v1Items = [];
    private List<Can9v1Entity> Can9v1Items = [];

    private readonly ILogger<DefaultCanService> _logger;

    public DefaultCanService(ICan11v1 log, ICan1v1 can1v1Service, ICangzpz1 gzService, ICan6v1 can6v1Service, ICan7v1 can7v1Service, ICan2v1 can2v1Service, ICan8v1 can8v1Service, ICan9v1 can9v1Service, ICanlog1 canlog1Service, ICanlog2 canlog2Service, ILogger<DefaultCanService> logger)
    {
        _logger = logger;
        _log1 = log;
        _can1v1Service = can1v1Service;
        _can6v1Service = can6v1Service;
        _can7v1Service = can7v1Service;
        _can2v1Service = can2v1Service;
        _can8v1Service = can8v1Service;
        _can9v1Service = can9v1Service;
        _canlog1Service = canlog1Service;
        _canlog2Service = canlog2Service;

        _gzItems.AddRange(gzService.GetAll(new PetaPoco.Sql("select * from CANGZPZ")).Where(i => i.YXX));

        Can1v1Items = _can1v1Service.GetAll(new PetaPoco.Sql("select * from CANAPIDQ"));//Can1v1 常规遥测1 C0
        Can6v1Items = _can6v1Service.GetAll(new PetaPoco.Sql("select * from CANAPIDS"));//Can6v1 常规遥测2 C1
        Can7v1Items = _can7v1Service.GetAll(new PetaPoco.Sql("select * from CANAPIDPQ"));//Can7v1 解析遥测包 C3
        Can2v1Items = _can2v1Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX1"));//Can2v1 遥测查询包1 C4
        Can8v1Items = _can8v1Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX2"));//Can8v1 遥测查询包2 C7
        Can9v1Items = _can9v1Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX3"));//Can9v1 遥测查询包3 C8

        Task.Run(DoTask);
    }

    private async Task DoTask()
    {
        while (_cancellationTokenSource is { IsCancellationRequested: false })
        {
            if (_messageQueue.TryTake(out var item))
            {
                await InternalSendAsync(item);
            }
            await Task.Delay(200);
        }
    }

    public ITcpClientService? GetClient(Canlanpz1Entity item)
    {
        ITcpClientService? client = null;
        if (_clients.TryGetValue($"{item.CANIP}:{item.CANPORT}", out var v))
        {
            client = v.Client;
        }
        return client;
    }

    public async Task ConnectAsync(Canlanpz1Entity item)
    {
        var (Client, Item) = _clients.GetOrAdd($"{item.CANIP}:{item.CANPORT}", key => (new DefaultTcpClientService(_logger), item));
        if (!Client.IsConnected)
        {
            await Client.ConnectAsync(item.CANIP, item.CANPORT);
        }
    }

    public void Disconnect(Canlanpz1Entity item)
    {
        if (_clients.TryGetValue($"{item.CANIP}:{item.CANPORT}", out var v))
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
    public void Send(Can3v1Entity item)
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
    public bool IsLoopSend(Can3v1Entity item)
    {
        return _loopCache.TryGetValue(item.ID, out _);
    }

    /// <summary>
    /// 
    /// </summary>
    public void LoopSend(Can3v1Entity item)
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
    public void StopLoopSend(Can3v1Entity item)
    {
        if (_loopCache.TryRemove(item.ID, out var task))
        {
            task.Dispose();
        }
    }

    private async Task InternalSendAsync(Can3v1Entity item)
    {
        foreach (var v in _clients.Values)
        {
            if (v.Client.IsConnected && !string.IsNullOrEmpty(item.ZLZB))
            {
                var data = MessageHelper.ConvertFromHexString(item.ZLZB);
                await v.Client.SendAsync(data);
                _log1.SaveAsync(new Can11v1Entity()
                {
                    TIME = DateTime.Now,
                    YID = item.ID,
                    ZLDH = item.ZLDH,
                    ZLMC = item.ZLMC,
                    ZLZB = $"发送指令：",
                    FHZ = $"{item.ZLZB}",
                    CANJK = $"{v.Item.CANMC} {v.Item.CANIP}:{v.Item.CANPORT}"
                });


                if (item.FHCD > 0)
                {
                    var receiveData = await v.Client.Receive(d => item.FHCD, new CancellationTokenSource(1000).Token);
                    var message = MessageHelper.ConvertToHexString(receiveData.ToArray());
                    _log1.SaveAsync(new Can11v1Entity()
                    {
                        TIME = DateTime.Now,
                        YID = item.ID,
                        ZLDH = item.ZLDH,
                        ZLMC = item.ZLMC,
                        CANJK = $"{v.Item.CANMC} {v.Item.CANIP}:{v.Item.CANPORT}",
                        ZLZB = $"返回指令：",
                        FHZ = message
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
        var id = "";
        for (int i = 0; i < message.Length; i += 26)
        {
            var segs = message.Substring(i, 26);
            var segString = segs[10..];
            id = segs[2..10];
            for (int index = 0; index < segString.Length; index += 2)
            {
                data.Append(Convert.ToString(Convert.ToInt32(segString.Substring(index, 2), 16), 2).PadLeft(8, '0'));
            }
        }

        var binDataString = data.ToString();


        //获取帧ID1 ~ ID0   单帧 00

        var apidysz = "";

        if (id == "00000310")//区分 单帧还是 多帧
        {
            apidysz = binDataString.Substring(0, 16); //用来区分数据包返回值属于APID 单帧
        }
        else
        {
            apidysz = binDataString.Substring(16, 16); //用来区分数据包返回值属于APID  多帧
        }

        var apid16 = Convert.ToString(Convert.ToInt32(apidysz, 2), 16);//转换16进制


        if (apid16 == "c0")//C0 工作APIID 常规遥测1 C0
        {
            var can1v1Item = Can1v1Items.Last();
            if (binDataString.Length < (can1v1Item.bitsLength + can1v1Item.bitsStart))
            {
                return;
            }

            foreach (var item in Can1v1Items)
            {
                var a1 = binDataString.Substring(item.bitsStart + 16, item.bitsLength);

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
            _can1v1Service.Update(Can1v1Items);
            //存储历史LOG记录

            Canlog1Entity log = new();

            log.APID_00C0 = $"00C0";

            log.SID_00C0 = Can1v1Items[1].GCZ;

            log.CNT_00C0 = Can1v1Items[2].GCZ;

            log.LEN_00C0 = Can1v1Items[3].GCZ;

            log.TMT001 = Can1v1Items[4].GCZ;

            log.TMT002 = Can1v1Items[5].GCZ;

            log.TMT003 = Can1v1Items[6].GCZ;

            log.TMT004 = Can1v1Items[7].GCZ;

            log.TMT005 = Can1v1Items[8].GCZ;

            log.TMT006 = Can1v1Items[9].GCZ;

            log.TMT007 = Can1v1Items[10].GCZ;

            log.TMT008 = Can1v1Items[11].GCZ;

            log.TMT009 = Can1v1Items[12].GCZ;

            log.TMT010 = Can1v1Items[13].GCZ;

            log.TMT011 = Can1v1Items[14].GCZ;

            log.TMT012 = Can1v1Items[15].GCZ;

            log.TMT013 = Can1v1Items[16].GCZ;

            log.TMT014_7 = Can1v1Items[17].GCZ;

            log.TMT014_6 = Can1v1Items[18].GCZ;

            log.TMT014_5 = Can1v1Items[19].GCZ;

            log.TMT014_4 = Can1v1Items[20].GCZ;

            log.TMT014_3 = Can1v1Items[21].GCZ;

            log.TMT014_2 = Can1v1Items[22].GCZ;

            log.TMT014_1 = Can1v1Items[23].GCZ;

            log.TMT014_0 = Can1v1Items[24].GCZ;

            log.TMT015_7 = Can1v1Items[25].GCZ;

            log.TMT015_6 = Can1v1Items[26].GCZ;

            log.TMT015_5 = Can1v1Items[27].GCZ;

            log.TMT015_4 = Can1v1Items[28].GCZ;

            log.TMT015_3 = Can1v1Items[29].GCZ;

            log.TMT015_2 = Can1v1Items[30].GCZ;

            log.TMT015_1 = Can1v1Items[31].GCZ;

            log.TMT015_0 = Can1v1Items[32].GCZ;

            log.TMT016_74 = Can1v1Items[33].GCZ;

            log.TMT016_3 = Can1v1Items[34].GCZ;

            log.TMT016_2 = Can1v1Items[35].GCZ;

            log.TMT016_1 = Can1v1Items[36].GCZ;

            log.TMT016_0 = Can1v1Items[37].GCZ;

            log.TMT017 = Can1v1Items[38].GCZ;

            log.TMT018 = Can1v1Items[39].GCZ;

            log.TMT019 = Can1v1Items[40].GCZ;

            log.TMT020_7 = Can1v1Items[41].GCZ;

            log.TMT020_6 = Can1v1Items[42].GCZ;

            log.TMT020_5 = Can1v1Items[43].GCZ;

            log.TMT020_4 = Can1v1Items[44].GCZ;

            log.TMT020_3 = Can1v1Items[45].GCZ;

            log.TMT020_2 = Can1v1Items[46].GCZ;

            log.TMT020_1 = Can1v1Items[47].GCZ;

            log.TMT020_0 = Can1v1Items[48].GCZ;

            log.TMT021_7 = Can1v1Items[49].GCZ;

            log.TMT021_6 = Can1v1Items[50].GCZ;

            log.TMT021_5 = Can1v1Items[51].GCZ;

            log.TMT021_4 = Can1v1Items[52].GCZ;

            log.TMT021_3 = Can1v1Items[53].GCZ;

            log.TMT021_2 = Can1v1Items[54].GCZ;

            log.TMT021_1 = Can1v1Items[55].GCZ;

            log.TMT021_0 = Can1v1Items[56].GCZ;

            log.TMT022_7 = Can1v1Items[57].GCZ;

            log.TMT022_6 = Can1v1Items[58].GCZ;

            log.TMT022_5 = Can1v1Items[59].GCZ;

            log.TMT022_4 = Can1v1Items[60].GCZ;

            log.TMT022_3 = Can1v1Items[61].GCZ;

            log.TMT022_2 = Can1v1Items[62].GCZ;

            log.TMT022_1 = Can1v1Items[63].GCZ;

            log.TMT022_0 = Can1v1Items[64].GCZ;

            log.TMT023_7 = Can1v1Items[65].GCZ;

            log.TMT023_6 = Can1v1Items[66].GCZ;

            log.TMT023_5 = Can1v1Items[67].GCZ;

            log.TMT023_4 = Can1v1Items[68].GCZ;

            log.TMT023_3 = Can1v1Items[69].GCZ;

            log.TMT023_2 = Can1v1Items[70].GCZ;

            log.TMT023_1 = Can1v1Items[71].GCZ;

            log.TMT023_0 = Can1v1Items[72].GCZ;

            log.TMT024_76 = Can1v1Items[73].GCZ;

            log.TMT024_54 = Can1v1Items[74].GCZ;

            log.TMT024_32 = Can1v1Items[75].GCZ;

            log.TMT024_1 = Can1v1Items[76].GCZ;

            log.TMT024_0 = Can1v1Items[77].GCZ;

            log.TMT025 = Can1v1Items[78].GCZ;

            log.TMT026 = Can1v1Items[79].GCZ;

            log.TMT027 = Can1v1Items[80].GCZ;

            log.TMT028_7 = Can1v1Items[81].GCZ;

            log.TMT028_6 = Can1v1Items[82].GCZ;

            log.TMT028_5 = Can1v1Items[83].GCZ;

            log.TMT028_43 = Can1v1Items[84].GCZ;

            log.TMT028_20 = Can1v1Items[85].GCZ;

            log.TMT029_7 = Can1v1Items[86].GCZ;

            log.TMT029_6 = Can1v1Items[87].GCZ;

            log.TMT029_5 = Can1v1Items[88].GCZ;

            log.TMT029_4 = Can1v1Items[89].GCZ;

            log.TMT029_3 = Can1v1Items[90].GCZ;

            log.TMT029_2 = Can1v1Items[91].GCZ;

            log.TMT029_1 = Can1v1Items[92].GCZ;

            log.TMT029_0 = Can1v1Items[93].GCZ;

            //log.TMT002 = Can1v1Items[0].CSDH;
            //log.TMT003 = Can1v1Items[3].CSDH;

            _canlog1Service.SaveAsync(log);
        }
        else if (apid16 == "c1")//C1 工作APIID 常规遥测2 C1
        {
            var can6v1Item = Can6v1Items.Last();
            if (binDataString.Length < (can6v1Item.bitsLength + can6v1Item.bitsStart))
            {
                return;
            }


            foreach (var item in Can6v1Items)
            {
                var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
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
            _can6v1Service.Update(Can6v1Items);
            //存储历史LOG记录

            Canlog2Entity log = new();

            log.APID_00C1 = Can6v1Items[0].GCZ;

            log.SID_00C1 = Can6v1Items[1].GCZ;

            log.CNT_00C1 = Can6v1Items[2].GCZ;

            log.LEN_00C1 = Can6v1Items[3].GCZ;

            log.TMT801 = Can6v1Items[4].GCZ;

            log.TMT802 = Can6v1Items[5].GCZ;

            log.TMT803 = Can6v1Items[6].GCZ;

            log.TMT804 = Can6v1Items[7].GCZ;
            _canlog2Service.SaveAsync(log);
        }

        else if (apid16 == "c3")//C3 工作APIID 解析遥测包 C3
        {
            var can7v1Item = Can7v1Items.Last();
            if (binDataString.Length < (can7v1Item.bitsLength + can7v1Item.bitsStart))
            {
                return;
            }

            foreach (var item in Can7v1Items)
            {
                var a1 = binDataString.Substring(item.bitsStart + 16, item.bitsLength);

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
            _can7v1Service.Update(Can7v1Items);
        }
        else if (apid16 == "c4")//C4 工作APIID 遥测查询包1 C4
        {
            var can2v1Item = Can2v1Items.Last();
            if (binDataString.Length < (can2v1Item.bitsLength + can2v1Item.bitsStart))
            {
                return;
            }

            foreach (var item in Can2v1Items)
            {
                var a1 = binDataString.Substring(item.bitsStart + 16, item.bitsLength);
                var time = $"{DateTime.Now}";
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
            _can2v1Service.Update(Can2v1Items);
        }
        else if (apid16 == "c7")//C7 工作APIID 遥测查询包2 C7
        {
            var can8v1Item = Can8v1Items.Last();
            if (binDataString.Length < (can8v1Item.bitsLength + can8v1Item.bitsStart))
            {
                return;
            }

            foreach (var item in Can8v1Items)
            {
                var a1 = binDataString.Substring(item.bitsStart + 16, item.bitsLength);
                var time = $"{DateTime.Now}";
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
            _can8v1Service.Update(Can8v1Items);
        }
        else if (apid16 == "c8")//C8 工作APIID 遥测查询包3 C8
        {
            var can9v1Item = Can9v1Items.Last();
            if (binDataString.Length < (can9v1Item.bitsLength + can9v1Item.bitsStart))
            {
                return;
            }

            foreach (var item in Can9v1Items)
            {
                var a1 = binDataString.Substring(item.bitsStart + 16, item.bitsLength);
                var time = $"{DateTime.Now}";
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
            _can9v1Service.Update(Can9v1Items);
        }
    }

    private string CalcGCZ(int cllx, string a1, string clbf, string state_info)
    {
        var gcz = "";
        var ysz16 = Convert.ToString(Convert.ToInt32(a1, 2), 16);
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
            gcz = ysz16;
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
            var item = _gzItems.Find(i => i.GZDH == ysz10);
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
        return gcz;
    }

    private void Dispose(bool disposing)
    {
        if (disposing)
        {
            _messageQueue.CompleteAdding();

            _cancellationTokenSource.Cancel();
            _cancellationTokenSource.Dispose();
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
        private readonly Can3v1Entity _item;

        private readonly CancellationTokenSource _cancellationTokenSource = new();

        private readonly Action<Can3v1Entity> _callback;

        public LoopSendTask(Can3v1Entity item, Action<Can3v1Entity> callback)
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
            while (_cancellationTokenSource is { IsCancellationRequested: false })
            {
                _callback(_item);
                await Task.Delay(_item.ZLLX, _cancellationTokenSource.Token);
            }
        }

        private void Dispose(bool disposing)
        {
            if (disposing)
            {
                _cancellationTokenSource.Cancel();
                _cancellationTokenSource.Dispose();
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
