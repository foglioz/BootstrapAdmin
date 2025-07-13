// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Utils;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Text;

namespace BootstrapClient.Web.Shared.Services;

class DefaultRs422Service : IRs422Service, IDisposable
{
    private readonly ConcurrentDictionary<string, (ITcpClientService Client, Rs422lanpz1Entity Item)> _clients = new();

    private BlockingCollection<IRs4227vEntity> _messageQueue = new(new ConcurrentQueue<IRs4227vEntity>());

    private readonly IRs42211v1 _log1;


    private readonly CancellationTokenSource _rs422cellationTokenSource = new();

    private readonly ConcurrentDictionary<int, LoopSendTask> _loopCache = new();

    public bool IsConnected => _clients.Count > 0 && _clients.Values.Any(i => i.Client.IsConnected);
    public long Count => _messageQueue.Count;

    private readonly IRs4221v1 _rs4221v1Service;
    private readonly IRs4221v2 _rs4221v2Service;
    private readonly IRs4221v3 _rs4221v3Service;
    private readonly IRs4221v4 _rs4221v4Service;
    private readonly IRs4222v1 _rs4222v1Service;
    private readonly IRs4222v2 _rs4222v2Service;
    private readonly IRs4222v3 _rs4222v3Service;
    private readonly IRs4222v4 _rs4222v4Service;
    private readonly IRs4223v2 _rs4223v2Service;

    private readonly IRs4223v4 _rs4223v4Service;
    private readonly IRs4224v1 _rs4224v1Service;
    private readonly IRs4224v2 _rs4224v2Service;
    private readonly IRs4224v3 _rs4224v3Service;
    private readonly IRs4224v4 _rs4224v4Service;
    private readonly IRs4225v2 _rs4225v2Service;
    private readonly IRs4225v3 _rs4225v3Service;
    private readonly IRs4225v4 _rs4225v4Service;
    private readonly IRs4226v2 _rs4226v2Service;
    private readonly IRs4226v4 _rs4226v4Service;
    //private readonly IRs4222v1 _Rs4222v1Service;
    //private readonly IRs4228v1 _Rs4228v1Service;
    //private readonly IRs4229v1 _Rs4229v1Service;
    //private readonly IRs42210v1 _Rs42210v1Service;
    private readonly IRs422log1v1 _rs422log1v1Service;
    private readonly IRs422log1v2 _rs422log1v2Service;
    private readonly IRs422log1v3 _rs422log1v3Service;
    private readonly IRs422log1v4 _rs422log1v4Service;
    private readonly IRs422log2v1 _rs422log2v1Service;
    private readonly IRs422log2v2 _rs422log2v2Service;
    private readonly IRs422log2v3 _rs422log2v3Service;
    private readonly IRs422log2v4 _rs422log2v4Service;

    private readonly IRs422log3v4 _rs422log3v4Service;
    private readonly IRs422log4v1 _rs422log4v1Service;
    private readonly IRs422log4v2 _rs422log4v2Service;
    private readonly IRs422log4v3 _rs422log4v3Service;
    private readonly IRs422log4v4 _rs422log4v4Service;
    private readonly IRs422log5v2 _rs422log5v2Service;
    private readonly IRs422log5v3 _rs422log5v3Service;
    private readonly IRs422log5v4 _rs422log5v4Service;
    private readonly IRs422log6v2 _rs422log6v2Service;
    private readonly IRs422log6v4 _rs422log6v4Service;
    private readonly IRs422log7v2 _rs422log7v2Service;

    //private readonly IRs422log2 _Rs422log2Service;
    //private readonly IRs422log3 _Rs422log3Service;
    //private readonly IRs422log4 _Rs422log4Service;
    //private readonly IRs422log5 _Rs422log5Service;
    //private readonly IRs422log7 _Rs422log7Service;

    private readonly List<Rs422gzpz1Entity> _gzItems = [];
    private readonly List<Rs422ecdhpz1Entity> _ecItems = [];
    private readonly List<Rs422gzzmspz1Entity> _zmItems = [];

    private List<Rs4221v1Entity> Rs4221v1Items = [];
    private List<Rs4221v2Entity> Rs4221v2Items = [];
    private List<Rs4221v3Entity> Rs4221v3Items = [];
    private List<Rs4221v4Entity> Rs4221v4Items = [];
    private List<Rs4222v1Entity> Rs4222v1Items = [];
    private List<Rs4222v2Entity> Rs4222v2Items = [];
    private List<Rs4222v3Entity> Rs4222v3Items = [];
    private List<Rs4222v4Entity> Rs4222v4Items = [];
    private List<Rs4223v2Entity> Rs4223v2Items = [];

    private List<Rs4223v4Entity> Rs4223v4Items = [];
    private List<Rs4224v1Entity> Rs4224v1Items = [];
    private List<Rs4224v2Entity> Rs4224v2Items = [];
    private List<Rs4224v3Entity> Rs4224v3Items = [];
    private List<Rs4224v4Entity> Rs4224v4Items = [];
    private List<Rs4225v2Entity> Rs4225v2Items = [];
    private List<Rs4225v3Entity> Rs4225v3Items = [];
    private List<Rs4225v4Entity> Rs4225v4Items = [];
    private List<Rs4226v2Entity> Rs4226v2Items = [];
    private List<Rs4226v4Entity> Rs4226v4Items = [];
    //private List<Rs4222v1Entity> Rs4222v1Items = [];
    //private List<Rs4228v1Entity> Rs4228v1Items = [];
    //private List<Rs4229v1Entity> Rs4229v1Items = [];
    //private List<Rs42210v1Entity> Rs42210v1Items = [];

    private readonly ILogger<DefaultRs422Service> _logger;

    public DefaultRs422Service(IRs42211v1 log, IRs422gzpz1 gzService, IRs422ecdhpz1 ecService, IRs422gzzmspz1 zmService, IRs4221v1 rs4221v1Service, IRs4221v2 rs4221v2Service, IRs4221v3 rs4221v3Service, IRs4221v4 rs4221v4Service, IRs4222v1 rs4222v1Service, IRs4222v2 rs4222v2Service, IRs4222v3 rs4222v3Service, IRs4222v4 rs4222v4Service, IRs4223v2 rs4223v2Service, IRs4223v4 rs4223v4Service, IRs4224v1 rs4224v1Service, IRs4224v2 rs4224v2Service, IRs4224v3 rs4224v3Service, IRs4224v4 rs4224v4Service, IRs4225v2 rs4225v2Service, IRs4225v3 rs4225v3Service, IRs4225v4 rs4225v4Service, IRs4226v2 rs4226v2Service, IRs4226v4 rs4226v4Service, IRs422log1v1 rs422log1v1Service, IRs422log1v2 rs422log1v2Service, IRs422log1v3 rs422log1v3Service, IRs422log1v4 rs422log1v4Service, IRs422log2v1 rs422log2v1Service, IRs422log2v2 rs422log2v2Service, IRs422log2v3 rs422log2v3Service, IRs422log2v4 rs422log2v4Service, IRs422log3v4 rs422log3v4Service, IRs422log4v1 rs422log4v1Service, IRs422log4v2 rs422log4v2Service, IRs422log4v3 rs422log4v3Service, IRs422log4v4 rs422log4v4Service, IRs422log5v2 rs422log5v2Service, IRs422log5v4 rs422log5v4Service, IRs422log6v2 rs422log6v2Service, IRs422log6v4 rs422log6v4Service, IRs422log7v2 rs422log7v2Service, ILogger<DefaultRs422Service> logger)
    {
        _logger = logger;
        _log1 = log;
        _rs4221v1Service = rs4221v1Service;
        _rs4221v2Service = rs4221v2Service;
        _rs4221v3Service = rs4221v3Service;
        _rs4221v4Service = rs4221v4Service;
        _rs4222v1Service = rs4222v1Service;
        _rs4222v2Service = rs4222v2Service;
        _rs4222v3Service = rs4222v3Service;
        _rs4222v4Service = rs4222v4Service;
        _rs4223v2Service = rs4223v2Service;
        _rs4223v4Service = rs4223v4Service;

        _rs4224v1Service = rs4224v1Service;
        _rs4224v2Service = rs4224v2Service;
        _rs4224v3Service = rs4224v3Service;
        _rs4224v4Service = rs4224v4Service;
        _rs4225v2Service = rs4225v2Service;
        _rs4225v3Service = rs4225v3Service;
        _rs4225v4Service = rs4225v4Service;
        _rs4226v2Service = rs4226v2Service;
        _rs4226v4Service = rs4226v4Service;

        _rs422log1v1Service = rs422log1v1Service;
        _rs422log1v2Service = rs422log1v2Service;
        _rs422log1v3Service = rs422log1v3Service;
        _rs422log1v4Service = rs422log1v4Service;

        _rs422log2v1Service = rs422log2v1Service;
        _rs422log2v2Service = rs422log2v2Service;
        _rs422log2v3Service = rs422log2v3Service;
        _rs422log2v4Service = rs422log2v4Service;
        _rs422log3v4Service = rs422log3v4Service;
        _rs422log4v1Service = rs422log4v1Service;
        _rs422log4v2Service = rs422log4v2Service;
        _rs422log4v3Service = rs422log4v3Service;
        _rs422log4v4Service = rs422log4v4Service;
        _rs422log5v2Service = rs422log5v2Service;
        _rs422log5v4Service = rs422log5v4Service;
        _rs422log6v2Service = rs422log6v2Service;
        _rs422log6v4Service = rs422log6v4Service;
        _rs422log7v2Service = rs422log7v2Service;


        _gzItems.AddRange(gzService.GetAll(new PetaPoco.Sql("select * from RS422GZPZ")).Where(i => i.YXX));
        _ecItems.AddRange(ecService.GetAll(new PetaPoco.Sql("select * from RS422RCDHPZ")).Where(i => i.YXX));
        _zmItems.AddRange(zmService.GetAll(new PetaPoco.Sql("select * from RS422GZZMSPZ")).Where(i => i.YXX));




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
            //await Task.Delay(200);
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
    //协议初始值
    private string _xybh = "";

    //协议初始值
    private string _fhsj = "0";



    public async Task ConnectAsync(Rs422lanpz1Entity item, string xybh, string fhsj)
    {
        _xybh = xybh;
        _fhsj = fhsj;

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
    public void Clear()
    {
        _messageQueue.CompleteAdding();
        _messageQueue.Dispose();
        _messageQueue = new(new ConcurrentQueue<IRs4227vEntity>());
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

    private bool _receiveing = false;

    /// <summary>
    /// 获得/设置 超时计数器数值
    /// </summary>
    public long TimeoutCount { get; private set; }

    /// <summary>
    /// 超时计数器归零方法
    /// </summary>
    public void ResetTimeout()
    {
        _resetTimeout = true;
        TimeoutCount = 0;
    }

    private bool _resetTimeout = false;

    private async Task SendItemAsync(IRs4227vEntity item, ITcpClientService client, Rs422lanpz1Entity entry)
    {
        if (_resetTimeout)
        {
            _resetTimeout = false;
            TimeoutCount = 0;
            client.ResetTimeout();
        }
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
                var fsid = _xybh;
                int fhsj = int.Parse(_fhsj);
                await Task.Delay(fhsj); //对有返回的数据增加等待                
                var receiveData = client.ReadExactly(item.FHCD);
                var zldh = "";
                TimeoutCount = client.TimeoutCount;
                var apidysz = "";


                //解包

                if (receiveData.Count() == item.FHCD)
                {
                    var message = MessageHelper.ConvertToHexString(receiveData.ToArray());
                    //把接收到的数据保存到数据库中
                    var me2 = message.Replace(" ", "");

                    var id = "0";
                    if (fsid == "3")
                    {
                        id = message[6..11];

                    }
                    else
                    {

                        id = message[4..8];
                    }






                    if (fsid == "3")
                    {
                        if (id == "05 25")
                        {

                            zldh = $"APID_00C0";
                        }
                        else if (id == "05 26")
                        {
                            zldh = $"APID_00C1";

                        }
                        else if (id == "05 21")
                        {
                            zldh = $"APID_00C8";


                        }



                    }
                    else if (fsid == "2")

                    {
                        var appid = message[18..23];


                        if (appid == "00 C0")
                        {

                            zldh = $"APID_00C0";
                        }
                        else if (appid == "00 C4")
                        {
                            zldh = $"APID_00C4";

                        }
                        else if (appid == "00 C3")
                        {
                            zldh = $"APID_00C3";

                        }
                        else if (appid == "00 C5")
                        {
                            zldh = $"APID_00C5";

                        }
                        else if (appid == "00 C8")
                        {
                            zldh = $"APID_00C8";

                        }
                        else if (appid == "00 C9")
                        {
                            zldh = $"APID_00C9";

                        }
                        else if (appid == "AA 9B")
                        {
                            zldh = $"APID_AA9B";

                        }
                    }

                    if (fsid == "3" || fsid == "2")
                    {

                        //把接收到的数据保存到数据库中
                        _log1.SaveAsync(new Rs42211v1Entity()
                        {
                            TIME = DateTime.Now,
                            YID = item.ID,
                            ZLDH = zldh,
                            ZLMC = item.ZLMC,
                            RS422JK = $"{entry.RS422MC} {entry.RS422IP}:{entry.RS422PORT}",
                            ZLZB = $"返回指令：",
                            FHZ = message,
                            XYID = item.XYBH
                        });

                    }

                    else
                    {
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

                    }







                    // 解包
                    UnpackageMessage(message.Replace(" ", ""));
                }
            }

        }
    }

    private void UnpackageMessage(string message)
    {
        //根据选择协议执行 20241010
        var fsid = _xybh;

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


        if (fsid == "1")
        {
            if (id == "0525")//C0 工作APIID 常规遥测1 C0
            {


                Rs4221v1Items = _rs4221v1Service.GetAll(new PetaPoco.Sql("select * from RS422APIDQ"));//Rs4221v1 常规遥测1(快帧) C0
                                                                                                      //获取实时显示C0 
                var rs4221v1Item = Rs4221v1Items.Last();

                if (binDataString.Length < (rs4221v1Item.bitsLength + rs4221v1Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Rs4221v1Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var a2 = "";//判断符号位
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, a2);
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

                Rs422log1v1Entity log = new();
                log.APID_00C0 = Rs4221v1Items[1].GCZ;
                log.TB001 = Rs4221v1Items[1].GCZ;
                log.TB002 = Rs4221v1Items[2].GCZ;
                log.TB003 = Rs4221v1Items[3].GCZ;
                log.TB004 = Rs4221v1Items[4].GCZ;
                log.TB005 = Rs4221v1Items[5].GCZ;
                log.TB006 = Rs4221v1Items[6].GCZ;
                log.TB007 = Rs4221v1Items[7].GCZ;
                log.TB008 = Rs4221v1Items[8].GCZ;
                log.TMT001 = Rs4221v1Items[9].GCZ;
                log.TMT002 = Rs4221v1Items[10].GCZ;
                log.TMT003 = Rs4221v1Items[11].GCZ;
                log.TMT004 = Rs4221v1Items[12].GCZ;
                log.TMT005 = Rs4221v1Items[13].GCZ;
                log.TMT006 = Rs4221v1Items[14].GCZ;
                log.TMT007 = Rs4221v1Items[15].GCZ;
                log.TMT008 = Rs4221v1Items[16].GCZ;
                log.TMT009 = Rs4221v1Items[17].GCZ;
                log.TMT010 = Rs4221v1Items[18].GCZ;
                log.TMT011 = Rs4221v1Items[19].GCZ;
                log.TMT012 = Rs4221v1Items[20].GCZ;
                log.TMT013 = Rs4221v1Items[21].GCZ;
                log.TMT014 = Rs4221v1Items[22].GCZ;
                log.TMT015 = Rs4221v1Items[23].GCZ;
                log.TMT016 = Rs4221v1Items[24].GCZ;
                log.TMT017 = Rs4221v1Items[25].GCZ;
                log.TMT018 = Rs4221v1Items[26].GCZ;
                log.TMT019 = Rs4221v1Items[27].GCZ;
                log.TMT020 = Rs4221v1Items[28].GCZ;
                log.TMT021 = Rs4221v1Items[29].GCZ;
                log.TMT022 = Rs4221v1Items[30].GCZ;
                log.TMT023 = Rs4221v1Items[31].GCZ;
                log.TMT024 = Rs4221v1Items[32].GCZ;
                log.TMT025 = Rs4221v1Items[33].GCZ;
                log.TMT026 = Rs4221v1Items[34].GCZ;
                log.TMT027 = Rs4221v1Items[35].GCZ;
                log.TMT028 = Rs4221v1Items[36].GCZ;
                log.TMT029 = Rs4221v1Items[37].GCZ;
                log.TMT030 = Rs4221v1Items[38].GCZ;
                log.TMT031 = Rs4221v1Items[39].GCZ;
                log.TMT032 = Rs4221v1Items[40].GCZ;
                log.TMT033 = Rs4221v1Items[41].GCZ;
                log.TMT034 = Rs4221v1Items[42].GCZ;
                log.TMT035 = Rs4221v1Items[43].GCZ;
                log.TMT036 = Rs4221v1Items[44].GCZ;
                log.TMT037 = Rs4221v1Items[45].GCZ;
                log.TMT038 = Rs4221v1Items[46].GCZ;
                log.TMT039 = Rs4221v1Items[47].GCZ;
                log.TMT040 = Rs4221v1Items[48].GCZ;
                log.TMT041 = Rs4221v1Items[49].GCZ;
                log.TMT042 = Rs4221v1Items[50].GCZ;
                log.TMT043 = Rs4221v1Items[51].GCZ;
                log.TMT044 = Rs4221v1Items[52].GCZ;
                log.TMT045 = Rs4221v1Items[53].GCZ;
                log.TMT046 = Rs4221v1Items[54].GCZ;
                log.TMT047 = Rs4221v1Items[55].GCZ;
                log.TMT048 = Rs4221v1Items[56].GCZ;

                log.Time = DateTime.Now;
                _rs422log1v1Service.SaveAsync(log);



            }
            else if (id == "0526")
            {




                Rs4222v1Items = _rs4222v1Service.GetAll(new PetaPoco.Sql("select * from RS422APIDS"));//Rs4222v1 常规遥测2(慢帧) C1
                                                                                                      //获取实时显示C1 
                var rs4222v1Item = Rs4222v1Items.Last();

                if (binDataString.Length < (rs4222v1Item.bitsLength + rs4222v1Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Rs4222v1Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var a2 = "";//判断符号位
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, a2);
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
                //存储历史LOG记录

                Rs422log2v1Entity log = new();

                log.APID_00C1 = Rs4222v1Items[1].GCZ;
                log.TB001 = Rs4222v1Items[1].GCZ;
                log.TB002 = Rs4222v1Items[2].GCZ;
                log.TB003 = Rs4222v1Items[3].GCZ;
                log.TB004 = Rs4222v1Items[4].GCZ;
                log.TB005 = Rs4222v1Items[5].GCZ;
                log.TB006 = Rs4222v1Items[6].GCZ;
                log.TB007 = Rs4222v1Items[7].GCZ;
                log.TB008 = Rs4222v1Items[8].GCZ;
                log.TMT101 = Rs4222v1Items[9].GCZ;
                log.TMT102 = Rs4222v1Items[10].GCZ;
                log.TMT103 = Rs4222v1Items[11].GCZ;
                log.TMT104 = Rs4222v1Items[12].GCZ;
                log.TMT105 = Rs4222v1Items[13].GCZ;
                log.TMT106 = Rs4222v1Items[14].GCZ;
                log.TMT107 = Rs4222v1Items[15].GCZ;
                log.TMT108 = Rs4222v1Items[16].GCZ;
                log.TMT109 = Rs4222v1Items[17].GCZ;
                log.TMT110 = Rs4222v1Items[18].GCZ;
                log.TMT111 = Rs4222v1Items[19].GCZ;
                log.TMT112 = Rs4222v1Items[20].GCZ;
                log.TMT113 = Rs4222v1Items[21].GCZ;
                log.TMT114 = Rs4222v1Items[22].GCZ;
                log.TMT115 = Rs4222v1Items[23].GCZ;
                log.TMT116 = Rs4222v1Items[24].GCZ;
                log.TMT117 = Rs4222v1Items[25].GCZ;
                log.TMT118 = Rs4222v1Items[26].GCZ;
                log.TMT119 = Rs4222v1Items[27].GCZ;
                log.TMT120 = Rs4222v1Items[28].GCZ;
                log.TMT121 = Rs4222v1Items[29].GCZ;
                log.TMT122 = Rs4222v1Items[30].GCZ;
                log.TMT123 = Rs4222v1Items[31].GCZ;
                log.TMT124 = Rs4222v1Items[32].GCZ;
                log.TMT125 = Rs4222v1Items[33].GCZ;
                log.TMT126 = Rs4222v1Items[34].GCZ;
                log.TMT127 = Rs4222v1Items[35].GCZ;
                log.TMT128 = Rs4222v1Items[36].GCZ;
                log.TMT129 = Rs4222v1Items[37].GCZ;
                log.TMT130 = Rs4222v1Items[38].GCZ;
                log.TMT131 = Rs4222v1Items[39].GCZ;
                log.TMT132 = Rs4222v1Items[40].GCZ;
                log.TMT133 = Rs4222v1Items[41].GCZ;
                log.TMT134 = Rs4222v1Items[42].GCZ;
                log.TMT135 = Rs4222v1Items[43].GCZ;
                log.TMT136 = Rs4222v1Items[44].GCZ;
                log.TMT137 = Rs4222v1Items[45].GCZ;
                log.TMT138 = Rs4222v1Items[46].GCZ;
                log.TMT139 = Rs4222v1Items[47].GCZ;
                log.TMT140 = Rs4222v1Items[48].GCZ;
                log.TMT141 = Rs4222v1Items[49].GCZ;
                log.TMT142 = Rs4222v1Items[50].GCZ;
                log.TMT143 = Rs4222v1Items[51].GCZ;
                log.TMT144 = Rs4222v1Items[52].GCZ;
                log.TMT145 = Rs4222v1Items[53].GCZ;
                log.TMT146 = Rs4222v1Items[54].GCZ;
                log.TMT147 = Rs4222v1Items[55].GCZ;
                log.TMT148 = Rs4222v1Items[56].GCZ;
                log.TMT149 = Rs4222v1Items[57].GCZ;
                log.TMT150 = Rs4222v1Items[58].GCZ;
                log.TMT151 = Rs4222v1Items[59].GCZ;
                log.TMT152 = Rs4222v1Items[60].GCZ;
                log.TMT153 = Rs4222v1Items[61].GCZ;
                log.TMT154 = Rs4222v1Items[62].GCZ;
                log.TMT155 = Rs4222v1Items[63].GCZ;
                log.TMT156 = Rs4222v1Items[64].GCZ;
                log.TMT157 = Rs4222v1Items[65].GCZ;
                log.TMT158 = Rs4222v1Items[66].GCZ;
                log.TMT159 = Rs4222v1Items[67].GCZ;
                log.TMT160 = Rs4222v1Items[68].GCZ;
                log.TMT161 = Rs4222v1Items[69].GCZ;
                log.TMT162 = Rs4222v1Items[70].GCZ;
                log.TMT163 = Rs4222v1Items[71].GCZ;
                log.TMT164 = Rs4222v1Items[72].GCZ;
                log.TMT165 = Rs4222v1Items[73].GCZ;
                log.TMT166 = Rs4222v1Items[74].GCZ;
                log.TMT167 = Rs4222v1Items[75].GCZ;
                log.TMT168 = Rs4222v1Items[76].GCZ;
                log.TMT169 = Rs4222v1Items[77].GCZ;
                log.TMT170 = Rs4222v1Items[78].GCZ;
                log.TMT171 = Rs4222v1Items[79].GCZ;
                log.TMT172 = Rs4222v1Items[80].GCZ;
                log.TMT173 = Rs4222v1Items[81].GCZ;
                log.TMT174 = Rs4222v1Items[82].GCZ;
                log.TMT175 = Rs4222v1Items[83].GCZ;
                log.TMT176 = Rs4222v1Items[84].GCZ;
                log.TMT177 = Rs4222v1Items[85].GCZ;
                log.TMT178 = Rs4222v1Items[86].GCZ;
                log.TMT179 = Rs4222v1Items[87].GCZ;
                log.TMT180 = Rs4222v1Items[88].GCZ;




                log.Time = DateTime.Now;
                _rs422log2v1Service.SaveAsync(log);


            }
            else if (id == "0521")
            {
                Rs4224v1Items = _rs4224v1Service.GetAll(new PetaPoco.Sql("select * from RS422APIDX1V1"));//Rs4224v1 查询包1 C3
                                                                                                         //获取实时显示C3 
                var rs4224v1Item = Rs4224v1Items.Last();

                if (binDataString.Length < (rs4224v1Item.bitsLength + rs4224v1Item.bitsStart))//3280 32 3296
                {
                    return;
                }

                foreach (var item in Rs4224v1Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var a2 = "";//判断符号位
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, a2);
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
                _rs4224v1Service.Update(Rs4224v1Items);
                //存储历史LOG记录
                Rs422log4v1Entity log = new();

                log.APID_00C3 = Rs4224v1Items[1].GCZ;
                log.TB001 = Rs4224v1Items[1].GCZ;
                log.TB002 = Rs4224v1Items[2].GCZ;
                log.TB003 = Rs4224v1Items[3].GCZ;
                log.TB004 = Rs4224v1Items[4].GCZ;
                log.TB005 = Rs4224v1Items[5].GCZ;
                log.TB006 = Rs4224v1Items[6].GCZ;
                log.TB007 = Rs4224v1Items[7].GCZ;
                log.TB008 = Rs4224v1Items[8].GCZ;
                log.TCT501 = Rs4224v1Items[9].GCZ;
                log.TCT502 = Rs4224v1Items[10].GCZ;
                log.TCT503 = Rs4224v1Items[11].GCZ;
                log.TCT504 = Rs4224v1Items[12].GCZ;
                log.TCT505 = Rs4224v1Items[13].GCZ;
                log.TCT506 = Rs4224v1Items[14].GCZ;
                log.TCT507 = Rs4224v1Items[15].GCZ;
                log.TCT508 = Rs4224v1Items[16].GCZ;
                log.TCT509 = Rs4224v1Items[17].GCZ;
                log.TCT510 = Rs4224v1Items[18].GCZ;
                log.TCT511 = Rs4224v1Items[19].GCZ;
                log.TCT512 = Rs4224v1Items[20].GCZ;
                log.TCT513 = Rs4224v1Items[21].GCZ;
                log.TCT514 = Rs4224v1Items[22].GCZ;
                log.TCT515 = Rs4224v1Items[23].GCZ;
                log.TCT516 = Rs4224v1Items[24].GCZ;
                log.TCT517 = Rs4224v1Items[25].GCZ;
                log.TCT518 = Rs4224v1Items[26].GCZ;
                log.TCT519 = Rs4224v1Items[27].GCZ;
                log.TCT520 = Rs4224v1Items[28].GCZ;
                log.TCT521 = Rs4224v1Items[29].GCZ;
                log.TCT522 = Rs4224v1Items[30].GCZ;
                log.TCT523 = Rs4224v1Items[31].GCZ;
                log.TCT524 = Rs4224v1Items[32].GCZ;
                log.TCT525 = Rs4224v1Items[33].GCZ;
                log.TCT526 = Rs4224v1Items[34].GCZ;
                log.TCT527 = Rs4224v1Items[35].GCZ;
                log.TCT528 = Rs4224v1Items[36].GCZ;
                log.TCT529 = Rs4224v1Items[37].GCZ;
                log.TCT530 = Rs4224v1Items[38].GCZ;
                log.TCT531 = Rs4224v1Items[39].GCZ;
                log.TCT532 = Rs4224v1Items[40].GCZ;
                log.TCT533 = Rs4224v1Items[41].GCZ;
                log.TCT534 = Rs4224v1Items[42].GCZ;
                log.TCT535 = Rs4224v1Items[43].GCZ;
                log.TCT536 = Rs4224v1Items[44].GCZ;
                log.TCT537 = Rs4224v1Items[45].GCZ;
                log.TCT538 = Rs4224v1Items[46].GCZ;
                log.TCT539 = Rs4224v1Items[47].GCZ;
                log.TCT540 = Rs4224v1Items[48].GCZ;
                log.TCT541 = Rs4224v1Items[49].GCZ;
                log.TCT542 = Rs4224v1Items[50].GCZ;
                log.TCT543 = Rs4224v1Items[51].GCZ;
                log.TCT544 = Rs4224v1Items[52].GCZ;
                log.TCT545 = Rs4224v1Items[53].GCZ;
                log.TCT546 = Rs4224v1Items[54].GCZ;
                log.TCT547 = Rs4224v1Items[55].GCZ;
                log.TCT548 = Rs4224v1Items[56].GCZ;
                log.TCT549 = Rs4224v1Items[57].GCZ;
                log.TCT550 = Rs4224v1Items[58].GCZ;
                log.TCT551 = Rs4224v1Items[59].GCZ;
                log.TCT552 = Rs4224v1Items[60].GCZ;
                log.TCT553 = Rs4224v1Items[61].GCZ;
                log.TCT554 = Rs4224v1Items[62].GCZ;
                log.TCT555 = Rs4224v1Items[63].GCZ;
                log.TCT556 = Rs4224v1Items[64].GCZ;
                log.TCT557 = Rs4224v1Items[65].GCZ;
                log.TCT558 = Rs4224v1Items[66].GCZ;
                log.TCT559 = Rs4224v1Items[67].GCZ;
                log.TCT560 = Rs4224v1Items[68].GCZ;
                log.TCT561 = Rs4224v1Items[69].GCZ;
                log.TCT562 = Rs4224v1Items[70].GCZ;
                log.TCT563 = Rs4224v1Items[71].GCZ;
                log.TCT564 = Rs4224v1Items[72].GCZ;
                log.TCT565 = Rs4224v1Items[73].GCZ;
                log.TCT566 = Rs4224v1Items[74].GCZ;
                log.TCT567 = Rs4224v1Items[75].GCZ;
                log.TCT568 = Rs4224v1Items[76].GCZ;
                log.TCT569 = Rs4224v1Items[77].GCZ;
                log.TCT570 = Rs4224v1Items[78].GCZ;
                log.TCT571 = Rs4224v1Items[79].GCZ;
                log.TCT572 = Rs4224v1Items[80].GCZ;
                log.TCT573 = Rs4224v1Items[81].GCZ;
                log.TCT574 = Rs4224v1Items[82].GCZ;
                log.TCT575 = Rs4224v1Items[83].GCZ;
                log.TCT576 = Rs4224v1Items[84].GCZ;
                log.TCT577 = Rs4224v1Items[85].GCZ;
                log.TCT578 = Rs4224v1Items[86].GCZ;
                log.TCT579 = Rs4224v1Items[87].GCZ;
                log.TCT580 = Rs4224v1Items[88].GCZ;
                log.TCT581 = Rs4224v1Items[89].GCZ;
                log.TCT582 = Rs4224v1Items[90].GCZ;
                log.TCT583 = Rs4224v1Items[91].GCZ;
                log.TCT584 = Rs4224v1Items[92].GCZ;
                log.TCT585 = Rs4224v1Items[93].GCZ;
                log.TCT586 = Rs4224v1Items[94].GCZ;
                log.TCT587 = Rs4224v1Items[95].GCZ;
                log.TCT588 = Rs4224v1Items[96].GCZ;
                log.TCT589 = Rs4224v1Items[97].GCZ;
                log.TCT590 = Rs4224v1Items[98].GCZ;
                log.TCT591 = Rs4224v1Items[99].GCZ;
                log.TCT592 = Rs4224v1Items[100].GCZ;
                log.TCT593 = Rs4224v1Items[101].GCZ;
                log.TCT594 = Rs4224v1Items[102].GCZ;
                log.TCT595 = Rs4224v1Items[103].GCZ;
                log.TCT596 = Rs4224v1Items[104].GCZ;
                log.TCT597 = Rs4224v1Items[105].GCZ;
                log.TCT598 = Rs4224v1Items[106].GCZ;
                log.TCT599 = Rs4224v1Items[107].GCZ;
                log.TCT5100 = Rs4224v1Items[108].GCZ;
                log.TCT5101 = Rs4224v1Items[109].GCZ;
                log.TCT5102 = Rs4224v1Items[110].GCZ;
                log.TCT5103 = Rs4224v1Items[111].GCZ;
                log.TCT5104 = Rs4224v1Items[112].GCZ;
                log.TCT5105 = Rs4224v1Items[113].GCZ;
                log.TCT5106 = Rs4224v1Items[114].GCZ;
                log.TCT5107 = Rs4224v1Items[115].GCZ;
                log.TCT5108 = Rs4224v1Items[116].GCZ;



                log.Time = DateTime.Now;
                _rs422log4v1Service.SaveAsync(log);


            }
        }
        else if (fsid == "2")
        {
            var appid = message[12..16];

            if (appid == "00C0")//C0 工作APIID 常规遥测1 C0
            {


                Rs4221v2Items = _rs4221v2Service.GetAll(new PetaPoco.Sql("select * from RS422APIDQ2"));//Rs4221v3 常规遥测1(快帧) C0

                //获取实时显示C0 
                var rs4221v2Item = Rs4221v2Items.Last();
                if (binDataString.Length < (rs4221v2Item.bitsLength + rs4221v2Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Rs4221v2Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;


                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, a2);
                    if (item.SFGZ == true)//是否时关注
                    {
                        if (item.GZZ != gcz)//根据锁定值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 2;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)//根据上一次值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }

                    string cllx = $"{item.CLLX}";
                    var ysz10 = Convert.ToInt32(a1, 2);
                    string ysz10dec = "";
                    if (cllx == "28" || cllx == "27" || cllx == "24" || cllx == "30")
                    {
                        ysz10dec = ysz10.ToString();
                    }
                    else if (cllx == "21" || cllx == "31" || cllx == "29" || cllx == "211")
                    {
                        ysz10dec = $"{gcz}";

                    }
                    else
                    {
                        ysz10dec = ysz10.ToString();
                    }

                    item.YSZ10 = $"{ysz10dec}";

                    item.Time = DateTime.Now;
                }
                // 批量更新数据库
                _rs4221v2Service.Update(Rs4221v2Items);
                //存储历史LOG记录

                Rs422log1v2Entity log = new();
                log.APID_00C0 = Rs4221v2Items[0].GCZ;
                log.HEAD_00C0 = Rs4221v2Items[1].GCZ;
                log.DATA_00C0 = Rs4221v2Items[2].GCZ;
                log.DATAL_00C0 = Rs4221v2Items[3].GCZ;
                log.TMT001 = Rs4221v2Items[4].GCZ;
                log.TMT002 = Rs4221v2Items[5].GCZ;
                log.TMT003 = Rs4221v2Items[6].GCZ;
                log.TMT004 = Rs4221v2Items[7].GCZ;
                log.TMT005 = Rs4221v2Items[8].GCZ;
                log.TMT006 = Rs4221v2Items[9].GCZ;
                log.TMT007 = Rs4221v2Items[10].GCZ;
                log.TMT008 = Rs4221v2Items[11].GCZ;
                log.TMT009 = Rs4221v2Items[12].GCZ;
                log.TMT010 = Rs4221v2Items[13].GCZ;
                log.TMT011 = Rs4221v2Items[14].GCZ;
                log.TMT012 = Rs4221v2Items[15].GCZ;
                log.TMT013 = Rs4221v2Items[16].GCZ;
                log.TMT014 = Rs4221v2Items[17].GCZ;
                log.TMT015 = Rs4221v2Items[18].GCZ;
                log.TMT016 = Rs4221v2Items[19].GCZ;
                log.TMT017 = Rs4221v2Items[20].GCZ;
                log.TMT018 = Rs4221v2Items[21].GCZ;
                log.TMT019 = Rs4221v2Items[22].GCZ;
                log.TMT020 = Rs4221v2Items[23].GCZ;
                log.TMT021 = Rs4221v2Items[24].GCZ;
                log.TMT022 = Rs4221v2Items[25].GCZ;
                log.TMT023 = Rs4221v2Items[26].GCZ;
                log.TMT024 = Rs4221v2Items[27].GCZ;
                log.TMT025 = Rs4221v2Items[28].GCZ;
                log.TMT026 = Rs4221v2Items[29].GCZ;
                log.TMT027 = Rs4221v2Items[30].GCZ;
                log.TMT028 = Rs4221v2Items[31].GCZ;
                log.TMT029 = Rs4221v2Items[32].GCZ;
                log.TMT030 = Rs4221v2Items[33].GCZ;
                log.TMT031 = Rs4221v2Items[34].GCZ;
                log.TMT032 = Rs4221v2Items[35].GCZ;
                log.TMT033 = Rs4221v2Items[36].GCZ;
                log.TMT034 = Rs4221v2Items[37].GCZ;
                log.TMT035 = Rs4221v2Items[38].GCZ;
                log.TMT036 = Rs4221v2Items[39].GCZ;
                log.TMT037 = Rs4221v2Items[40].GCZ;
                log.TMT038 = Rs4221v2Items[41].GCZ;
                log.TMT039 = Rs4221v2Items[42].GCZ;
                log.TMT040 = Rs4221v2Items[43].GCZ;
                log.TMT041 = Rs4221v2Items[44].GCZ;
                log.TMT042 = Rs4221v2Items[45].GCZ;
                log.TMT043 = Rs4221v2Items[46].GCZ;
                log.TMT044 = Rs4221v2Items[47].GCZ;
                log.TMT045 = Rs4221v2Items[48].GCZ;
                log.TMT046 = Rs4221v2Items[49].GCZ;
                log.TMT047 = Rs4221v2Items[50].GCZ;
                log.TMT048 = Rs4221v2Items[51].GCZ;
                log.TMT049 = Rs4221v2Items[52].GCZ;
                log.TMT050 = Rs4221v2Items[53].GCZ;
                log.TMT051 = Rs4221v2Items[54].GCZ;
                log.TMT052 = Rs4221v2Items[55].GCZ;
                log.TMT053 = Rs4221v2Items[56].GCZ;
                log.TMT054 = Rs4221v2Items[57].GCZ;
                log.TMT055 = Rs4221v2Items[58].GCZ;
                log.TMT056 = Rs4221v2Items[59].GCZ;
                log.TMT057 = Rs4221v2Items[60].GCZ;
                log.TMT058 = Rs4221v2Items[61].GCZ;
                log.TMT059 = Rs4221v2Items[62].GCZ;
                log.TMT060 = Rs4221v2Items[63].GCZ;
                log.TMT061 = Rs4221v2Items[64].GCZ;
                log.TMT062 = Rs4221v2Items[65].GCZ;
                log.TMT063 = Rs4221v2Items[66].GCZ;
                log.TMT064 = Rs4221v2Items[67].GCZ;
                log.TMT065 = Rs4221v2Items[68].GCZ;
                log.TMT066 = Rs4221v2Items[69].GCZ;
                log.TMT067 = Rs4221v2Items[70].GCZ;
                log.TMT068 = Rs4221v2Items[71].GCZ;
                log.TMT069 = Rs4221v2Items[72].GCZ;
                log.TMT070 = Rs4221v2Items[73].GCZ;
                log.TMT071 = Rs4221v2Items[74].GCZ;
                log.TMT072 = Rs4221v2Items[75].GCZ;
                log.TMT073 = Rs4221v2Items[76].GCZ;
                log.TMT074 = Rs4221v2Items[77].GCZ;
                log.TMT075 = Rs4221v2Items[78].GCZ;
                log.TMT076 = Rs4221v2Items[79].GCZ;
                log.TMT077 = Rs4221v2Items[80].GCZ;
                log.TMT078 = Rs4221v2Items[81].GCZ;
                log.TMT079 = Rs4221v2Items[82].GCZ;
                log.TMT080 = Rs4221v2Items[83].GCZ;
                log.TMT081 = Rs4221v2Items[84].GCZ;
                log.TMT082 = Rs4221v2Items[85].GCZ;
                log.TMT083 = Rs4221v2Items[86].GCZ;
                log.TMT084 = Rs4221v2Items[87].GCZ;
                log.TMT085 = Rs4221v2Items[88].GCZ;
                log.TMT086 = Rs4221v2Items[89].GCZ;
                log.TMT087 = Rs4221v2Items[90].GCZ;
                log.TMT088 = Rs4221v2Items[91].GCZ;
                log.TMT089 = Rs4221v2Items[92].GCZ;
                log.TMT090 = Rs4221v2Items[93].GCZ;
                log.TMT091 = Rs4221v2Items[94].GCZ;
                log.TMT092 = Rs4221v2Items[95].GCZ;
                log.TMT093 = Rs4221v2Items[96].GCZ;

                log.APID_00C0DEC = Rs4221v2Items[0].YSZ10;
                log.HEAD_00C0DEC = Rs4221v2Items[1].YSZ10;
                log.DATA_00C0DEC = Rs4221v2Items[2].YSZ10;
                log.DATAL_00C0DEC = Rs4221v2Items[3].YSZ10;
                log.TMT001DEC = Rs4221v2Items[4].YSZ10;
                log.TMT002DEC = Rs4221v2Items[5].YSZ10;
                log.TMT003DEC = Rs4221v2Items[6].YSZ10;
                log.TMT004DEC = Rs4221v2Items[7].YSZ10;
                log.TMT005DEC = Rs4221v2Items[8].YSZ10;
                log.TMT006DEC = Rs4221v2Items[9].YSZ10;
                log.TMT007DEC = Rs4221v2Items[10].YSZ10;
                log.TMT008DEC = Rs4221v2Items[11].YSZ10;
                log.TMT009DEC = Rs4221v2Items[12].YSZ10;
                log.TMT010DEC = Rs4221v2Items[13].YSZ10;
                log.TMT011DEC = Rs4221v2Items[14].YSZ10;
                log.TMT012DEC = Rs4221v2Items[15].YSZ10;
                log.TMT013DEC = Rs4221v2Items[16].YSZ10;
                log.TMT014DEC = Rs4221v2Items[17].YSZ10;
                log.TMT015DEC = Rs4221v2Items[18].YSZ10;
                log.TMT016DEC = Rs4221v2Items[19].YSZ10;
                log.TMT017DEC = Rs4221v2Items[20].YSZ10;
                log.TMT018DEC = Rs4221v2Items[21].YSZ10;
                log.TMT019DEC = Rs4221v2Items[22].YSZ10;
                log.TMT020DEC = Rs4221v2Items[23].YSZ10;
                log.TMT021DEC = Rs4221v2Items[24].YSZ10;
                log.TMT022DEC = Rs4221v2Items[25].YSZ10;
                log.TMT023DEC = Rs4221v2Items[26].YSZ10;
                log.TMT024DEC = Rs4221v2Items[27].YSZ10;
                log.TMT025DEC = Rs4221v2Items[28].YSZ10;
                log.TMT026DEC = Rs4221v2Items[29].YSZ10;
                log.TMT027DEC = Rs4221v2Items[30].YSZ10;
                log.TMT028DEC = Rs4221v2Items[31].YSZ10;
                log.TMT029DEC = Rs4221v2Items[32].YSZ10;
                log.TMT030DEC = Rs4221v2Items[33].YSZ10;
                log.TMT031DEC = Rs4221v2Items[34].YSZ10;
                log.TMT032DEC = Rs4221v2Items[35].YSZ10;
                log.TMT033DEC = Rs4221v2Items[36].YSZ10;
                log.TMT034DEC = Rs4221v2Items[37].YSZ10;
                log.TMT035DEC = Rs4221v2Items[38].YSZ10;
                log.TMT036DEC = Rs4221v2Items[39].YSZ10;
                log.TMT037DEC = Rs4221v2Items[40].YSZ10;
                log.TMT038DEC = Rs4221v2Items[41].YSZ10;
                log.TMT039DEC = Rs4221v2Items[42].YSZ10;
                log.TMT040DEC = Rs4221v2Items[43].YSZ10;
                log.TMT041DEC = Rs4221v2Items[44].YSZ10;
                log.TMT042DEC = Rs4221v2Items[45].YSZ10;
                log.TMT043DEC = Rs4221v2Items[46].YSZ10;
                log.TMT044DEC = Rs4221v2Items[47].YSZ10;
                log.TMT045DEC = Rs4221v2Items[48].YSZ10;
                log.TMT046DEC = Rs4221v2Items[49].YSZ10;
                log.TMT047DEC = Rs4221v2Items[50].YSZ10;
                log.TMT048DEC = Rs4221v2Items[51].YSZ10;
                log.TMT049DEC = Rs4221v2Items[52].YSZ10;
                log.TMT050DEC = Rs4221v2Items[53].YSZ10;
                log.TMT051DEC = Rs4221v2Items[54].YSZ10;
                log.TMT052DEC = Rs4221v2Items[55].YSZ10;
                log.TMT053DEC = Rs4221v2Items[56].YSZ10;
                log.TMT054DEC = Rs4221v2Items[57].YSZ10;
                log.TMT055DEC = Rs4221v2Items[58].YSZ10;
                log.TMT056DEC = Rs4221v2Items[59].YSZ10;
                log.TMT057DEC = Rs4221v2Items[60].YSZ10;
                log.TMT058DEC = Rs4221v2Items[61].YSZ10;
                log.TMT059DEC = Rs4221v2Items[62].YSZ10;
                log.TMT060DEC = Rs4221v2Items[63].YSZ10;
                log.TMT061DEC = Rs4221v2Items[64].YSZ10;
                log.TMT062DEC = Rs4221v2Items[65].YSZ10;
                log.TMT063DEC = Rs4221v2Items[66].YSZ10;
                log.TMT064DEC = Rs4221v2Items[67].YSZ10;
                log.TMT065DEC = Rs4221v2Items[68].YSZ10;
                log.TMT066DEC = Rs4221v2Items[69].YSZ10;
                log.TMT067DEC = Rs4221v2Items[70].YSZ10;
                log.TMT068DEC = Rs4221v2Items[71].YSZ10;
                log.TMT069DEC = Rs4221v2Items[72].YSZ10;
                log.TMT070DEC = Rs4221v2Items[73].YSZ10;
                log.TMT071DEC = Rs4221v2Items[74].YSZ10;
                log.TMT072DEC = Rs4221v2Items[75].YSZ10;
                log.TMT073DEC = Rs4221v2Items[76].YSZ10;
                log.TMT074DEC = Rs4221v2Items[77].YSZ10;
                log.TMT075DEC = Rs4221v2Items[78].YSZ10;
                log.TMT076DEC = Rs4221v2Items[79].YSZ10;
                log.TMT077DEC = Rs4221v2Items[80].YSZ10;
                log.TMT078DEC = Rs4221v2Items[81].YSZ10;
                log.TMT079DEC = Rs4221v2Items[82].YSZ10;
                log.TMT080DEC = Rs4221v2Items[83].YSZ10;
                log.TMT081DEC = Rs4221v2Items[84].YSZ10;
                log.TMT082DEC = Rs4221v2Items[85].YSZ10;
                log.TMT083DEC = Rs4221v2Items[86].YSZ10;
                log.TMT084DEC = Rs4221v2Items[87].YSZ10;
                log.TMT085DEC = Rs4221v2Items[88].YSZ10;
                log.TMT086DEC = Rs4221v2Items[89].YSZ10;
                log.TMT087DEC = Rs4221v2Items[90].YSZ10;
                log.TMT088DEC = Rs4221v2Items[91].YSZ10;
                log.TMT089DEC = Rs4221v2Items[92].YSZ10;
                log.TMT090DEC = Rs4221v2Items[93].YSZ10;
                log.TMT091DEC = Rs4221v2Items[94].YSZ10;
                log.TMT092DEC = Rs4221v2Items[95].YSZ10;
                log.TMT093DEC = Rs4221v2Items[96].YSZ10;


                log.Time = DateTime.Now;
                _rs422log1v2Service.SaveAsync(log);



            }
            else if (appid == "00C4")//C4 工作APIID 常规遥测2 C4
            {

                Rs4222v2Items = _rs4222v2Service.GetAll(new PetaPoco.Sql("select * from RS422APIDS2V2"));//Rs4222v1 常规遥测2(慢帧) C1
                //获取实时显示C1 
                var rs4222v2Item = Rs4222v2Items.Last();

                if (binDataString.Length < (rs4222v2Item.bitsLength + rs4222v2Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Rs4222v2Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;


                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, a2);
                    if (item.SFGZ == true)//是否时关注
                    {
                        if (item.GZZ != gcz)//根据锁定值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 2;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)//根据上一次值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }

                    string cllx = $"{item.CLLX}";
                    var ysz10 = Convert.ToInt32(a1, 2);
                    string ysz10dec = "";
                    if (cllx == "28" || cllx == "27" || cllx == "24" || cllx == "30")
                    {
                        ysz10dec = ysz10.ToString();
                    }
                    else if (cllx == "21" || cllx == "31" || cllx == "29" || cllx == "211")
                    {
                        ysz10dec = $"{gcz}";

                    }
                    else
                    {
                        ysz10dec = ysz10.ToString();
                    }

                    item.YSZ10 = $"{ysz10dec}";

                    item.Time = DateTime.Now;

                }
                // 批量更新数据库
                _rs4222v2Service.Update(Rs4222v2Items);
                //存储历史LOG记录

                Rs422log2v2Entity log = new();

                log.APID_00C4 = Rs4222v2Items[0].GCZ;
                log.HEAD_00C4 = Rs4222v2Items[1].GCZ;
                log.DATA_00C4 = Rs4222v2Items[2].GCZ;
                log.DATAL_00C4 = Rs4222v2Items[3].GCZ;
                log.TMT101 = Rs4222v2Items[4].GCZ;
                log.TMT102 = Rs4222v2Items[5].GCZ;
                log.TMT103 = Rs4222v2Items[6].GCZ;
                log.TMT104 = Rs4222v2Items[7].GCZ;
                log.TMT105 = Rs4222v2Items[8].GCZ;
                log.TMT106 = Rs4222v2Items[9].GCZ;
                log.TMT107 = Rs4222v2Items[10].GCZ;
                log.TMT108 = Rs4222v2Items[11].GCZ;
                log.TMT109 = Rs4222v2Items[12].GCZ;
                log.TMT110 = Rs4222v2Items[13].GCZ;
                log.TMT111 = Rs4222v2Items[14].GCZ;
                log.TMT112 = Rs4222v2Items[15].GCZ;
                log.TMT113 = Rs4222v2Items[16].GCZ;
                log.TMT114 = Rs4222v2Items[17].GCZ;
                log.TMT115 = Rs4222v2Items[18].GCZ;
                log.TMT116 = Rs4222v2Items[19].GCZ;
                log.TMT117 = Rs4222v2Items[20].GCZ;
                log.TMT118 = Rs4222v2Items[21].GCZ;
                log.TMT119 = Rs4222v2Items[22].GCZ;
                log.TMT120 = Rs4222v2Items[23].GCZ;
                log.TMT121 = Rs4222v2Items[24].GCZ;
                log.TMT122 = Rs4222v2Items[25].GCZ;
                log.TMT123 = Rs4222v2Items[26].GCZ;
                log.TMT124 = Rs4222v2Items[27].GCZ;
                log.TMT125 = Rs4222v2Items[28].GCZ;
                log.TMT126 = Rs4222v2Items[29].GCZ;
                log.TMT127 = Rs4222v2Items[30].GCZ;
                log.TMT128 = Rs4222v2Items[31].GCZ;
                log.TMT129 = Rs4222v2Items[32].GCZ;
                log.TMT130 = Rs4222v2Items[33].GCZ;
                log.TMT131 = Rs4222v2Items[34].GCZ;
                log.TMT132 = Rs4222v2Items[35].GCZ;
                log.TMT133 = Rs4222v2Items[36].GCZ;
                log.TMT134 = Rs4222v2Items[37].GCZ;
                log.TMT135 = Rs4222v2Items[38].GCZ;
                log.TMT136 = Rs4222v2Items[39].GCZ;
                log.TMT137 = Rs4222v2Items[40].GCZ;
                log.TMT138 = Rs4222v2Items[41].GCZ;
                log.TMT139 = Rs4222v2Items[42].GCZ;
                log.TMT140 = Rs4222v2Items[43].GCZ;
                log.TMT141 = Rs4222v2Items[44].GCZ;
                log.TMT142 = Rs4222v2Items[45].GCZ;
                log.TMT143 = Rs4222v2Items[46].GCZ;
                log.TMT144 = Rs4222v2Items[47].GCZ;
                log.TMT145 = Rs4222v2Items[48].GCZ;
                log.TMT146 = Rs4222v2Items[49].GCZ;
                log.TMT147 = Rs4222v2Items[50].GCZ;
                log.TMT148 = Rs4222v2Items[51].GCZ;
                log.TMT149 = Rs4222v2Items[52].GCZ;
                log.TMT150 = Rs4222v2Items[53].GCZ;
                log.TMT151 = Rs4222v2Items[54].GCZ;
                log.TMT152 = Rs4222v2Items[55].GCZ;
                log.TMT153 = Rs4222v2Items[56].GCZ;
                log.TMT154 = Rs4222v2Items[57].GCZ;
                log.TMT155 = Rs4222v2Items[58].GCZ;
                log.TMT156 = Rs4222v2Items[59].GCZ;
                log.TMT157 = Rs4222v2Items[60].GCZ;
                log.TMT158 = Rs4222v2Items[61].GCZ;
                log.TMT159 = Rs4222v2Items[62].GCZ;
                log.TMT160 = Rs4222v2Items[63].GCZ;
                log.TMT161 = Rs4222v2Items[64].GCZ;
                log.TMT162 = Rs4222v2Items[65].GCZ;
                log.TMT163 = Rs4222v2Items[66].GCZ;
                log.TMT164 = Rs4222v2Items[67].GCZ;
                log.TMT165 = Rs4222v2Items[68].GCZ;
                log.TMT166 = Rs4222v2Items[69].GCZ;
                log.TMT167 = Rs4222v2Items[70].GCZ;
                log.TMT000 = Rs4222v2Items[71].GCZ;
                log.APID_00C4DEC = Rs4222v2Items[0].YSZ10;
                log.HEAD_00C4DEC = Rs4222v2Items[1].YSZ10;
                log.DATA_00C4DEC = Rs4222v2Items[2].YSZ10;
                log.DATAL_00C4DEC = Rs4222v2Items[3].YSZ10;
                log.TMT101DEC = Rs4222v2Items[4].YSZ10;
                log.TMT102DEC = Rs4222v2Items[5].YSZ10;
                log.TMT103DEC = Rs4222v2Items[6].YSZ10;
                log.TMT104DEC = Rs4222v2Items[7].YSZ10;
                log.TMT105DEC = Rs4222v2Items[8].YSZ10;
                log.TMT106DEC = Rs4222v2Items[9].YSZ10;
                log.TMT107DEC = Rs4222v2Items[10].YSZ10;
                log.TMT108DEC = Rs4222v2Items[11].YSZ10;
                log.TMT109DEC = Rs4222v2Items[12].YSZ10;
                log.TMT110DEC = Rs4222v2Items[13].YSZ10;
                log.TMT111DEC = Rs4222v2Items[14].YSZ10;
                log.TMT112DEC = Rs4222v2Items[15].YSZ10;
                log.TMT113DEC = Rs4222v2Items[16].YSZ10;
                log.TMT114DEC = Rs4222v2Items[17].YSZ10;
                log.TMT115DEC = Rs4222v2Items[18].YSZ10;
                log.TMT116DEC = Rs4222v2Items[19].YSZ10;
                log.TMT117DEC = Rs4222v2Items[20].YSZ10;
                log.TMT118DEC = Rs4222v2Items[21].YSZ10;
                log.TMT119DEC = Rs4222v2Items[22].YSZ10;
                log.TMT120DEC = Rs4222v2Items[23].YSZ10;
                log.TMT121DEC = Rs4222v2Items[24].YSZ10;
                log.TMT122DEC = Rs4222v2Items[25].YSZ10;
                log.TMT123DEC = Rs4222v2Items[26].YSZ10;
                log.TMT124DEC = Rs4222v2Items[27].YSZ10;
                log.TMT125DEC = Rs4222v2Items[28].YSZ10;
                log.TMT126DEC = Rs4222v2Items[29].YSZ10;
                log.TMT127DEC = Rs4222v2Items[30].YSZ10;
                log.TMT128DEC = Rs4222v2Items[31].YSZ10;
                log.TMT129DEC = Rs4222v2Items[32].YSZ10;
                log.TMT130DEC = Rs4222v2Items[33].YSZ10;
                log.TMT131DEC = Rs4222v2Items[34].YSZ10;
                log.TMT132DEC = Rs4222v2Items[35].YSZ10;
                log.TMT133DEC = Rs4222v2Items[36].YSZ10;
                log.TMT134DEC = Rs4222v2Items[37].YSZ10;
                log.TMT135DEC = Rs4222v2Items[38].YSZ10;
                log.TMT136DEC = Rs4222v2Items[39].YSZ10;
                log.TMT137DEC = Rs4222v2Items[40].YSZ10;
                log.TMT138DEC = Rs4222v2Items[41].YSZ10;
                log.TMT139DEC = Rs4222v2Items[42].YSZ10;
                log.TMT140DEC = Rs4222v2Items[43].YSZ10;
                log.TMT141DEC = Rs4222v2Items[44].YSZ10;
                log.TMT142DEC = Rs4222v2Items[45].YSZ10;
                log.TMT143DEC = Rs4222v2Items[46].YSZ10;
                log.TMT144DEC = Rs4222v2Items[47].YSZ10;
                log.TMT145DEC = Rs4222v2Items[48].YSZ10;
                log.TMT146DEC = Rs4222v2Items[49].YSZ10;
                log.TMT147DEC = Rs4222v2Items[50].YSZ10;
                log.TMT148DEC = Rs4222v2Items[51].YSZ10;
                log.TMT149DEC = Rs4222v2Items[52].YSZ10;
                log.TMT150DEC = Rs4222v2Items[53].YSZ10;
                log.TMT151DEC = Rs4222v2Items[54].YSZ10;
                log.TMT152DEC = Rs4222v2Items[55].YSZ10;
                log.TMT153DEC = Rs4222v2Items[56].YSZ10;
                log.TMT154DEC = Rs4222v2Items[57].YSZ10;
                log.TMT155DEC = Rs4222v2Items[58].YSZ10;
                log.TMT156DEC = Rs4222v2Items[59].YSZ10;
                log.TMT157DEC = Rs4222v2Items[60].YSZ10;
                log.TMT158DEC = Rs4222v2Items[61].YSZ10;
                log.TMT159DEC = Rs4222v2Items[62].YSZ10;
                log.TMT160DEC = Rs4222v2Items[63].YSZ10;
                log.TMT161DEC = Rs4222v2Items[64].YSZ10;
                log.TMT162DEC = Rs4222v2Items[65].YSZ10;
                log.TMT163DEC = Rs4222v2Items[66].YSZ10;
                log.TMT164DEC = Rs4222v2Items[67].YSZ10;
                log.TMT165DEC = Rs4222v2Items[68].YSZ10;
                log.TMT166DEC = Rs4222v2Items[69].YSZ10;
                log.TMT167DEC = Rs4222v2Items[70].YSZ10;
                log.TMT000DEC = Rs4222v2Items[71].YSZ10;


                log.Time = DateTime.Now;
                _rs422log2v2Service.SaveAsync(log);

            }
            else if (appid == "00C3")//C3 工作APIID 查询包1 C3
            {

                Rs4223v2Items = _rs4223v2Service.GetAll(new PetaPoco.Sql("select * from RS422APIDX1V2"));//Rs4223v2 查询包1 C3
                //获取实时显示C1 
                var rs4223v2Item = Rs4223v2Items.Last();

                if (binDataString.Length < (rs4223v2Item.bitsLength + rs4223v2Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Rs4223v2Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;


                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, a2);
                    if (item.SFGZ == true)//是否时关注
                    {
                        if (item.GZZ != gcz)//根据锁定值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 2;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)//根据上一次值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }

                    string cllx = $"{item.CLLX}";
                    var ysz10 = Convert.ToInt32(a1, 2);
                    string ysz10dec = "";
                    if (cllx == "28" || cllx == "27" || cllx == "24" || cllx == "30")
                    {
                        ysz10dec = ysz10.ToString();
                    }
                    else if (cllx == "21" || cllx == "31" || cllx == "29" || cllx == "211")
                    {
                        ysz10dec = $"{gcz}";

                    }
                    else
                    {
                        ysz10dec = ysz10.ToString();
                    }



                    item.Time = DateTime.Now;

                }
                // 批量更新数据库
                _rs4223v2Service.Update(Rs4223v2Items);
                //存储历史LOG记录

                Rs422log4v2Entity log = new();

                log.APID_00C3 = Rs4223v2Items[0].GCZ;
                log.HEAD_00C3 = Rs4223v2Items[1].GCZ;
                log.DATA_00C3 = Rs4223v2Items[2].GCZ;
                log.DATAL_00C3 = Rs4223v2Items[3].GCZ;
                log.TMT301 = Rs4223v2Items[4].GCZ;
                log.TMT302 = Rs4223v2Items[5].GCZ;
                log.TMT303 = Rs4223v2Items[6].GCZ;
                log.TMT304 = Rs4223v2Items[7].GCZ;
                log.TMT305 = Rs4223v2Items[8].GCZ;
                log.TMT306 = Rs4223v2Items[9].GCZ;
                log.TMT307 = Rs4223v2Items[10].GCZ;
                log.TMT308 = Rs4223v2Items[11].GCZ;
                log.TMT309 = Rs4223v2Items[12].GCZ;
                log.TMT310 = Rs4223v2Items[13].GCZ;
                log.TMT311 = Rs4223v2Items[14].GCZ;
                log.TMT312 = Rs4223v2Items[15].GCZ;
                log.TMT313 = Rs4223v2Items[16].GCZ;
                log.TMT314 = Rs4223v2Items[17].GCZ;
                log.TMT315 = Rs4223v2Items[18].GCZ;
                log.TMT316 = Rs4223v2Items[19].GCZ;
                log.TMT317 = Rs4223v2Items[20].GCZ;
                log.TMT318 = Rs4223v2Items[21].GCZ;



                log.Time = DateTime.Now;
                _rs422log4v2Service.SaveAsync(log);

            }
            else if (appid == "00C8")//C8 工作APIID 查询包2 C8
            {

                Rs4224v2Items = _rs4224v2Service.GetAll(new PetaPoco.Sql("select * from RS422APIDX2V2"));//Rs4223v2 查询包2 C8
                //获取实时显示C1 
                var rs4224v2Item = Rs4224v2Items.Last();

                if (binDataString.Length < (rs4224v2Item.bitsLength + rs4224v2Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Rs4224v2Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;


                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, a2);
                    if (item.SFGZ == true)//是否时关注
                    {
                        if (item.GZZ != gcz)//根据锁定值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 2;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)//根据上一次值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }

                    string cllx = $"{item.CLLX}";
                    var ysz10 = Convert.ToInt32(a1, 2);
                    string ysz10dec = "";
                    if (cllx == "28" || cllx == "27" || cllx == "24" || cllx == "30")
                    {
                        ysz10dec = ysz10.ToString();
                    }
                    else if (cllx == "21" || cllx == "31" || cllx == "29" || cllx == "211")
                    {
                        ysz10dec = $"{gcz}";

                    }
                    else
                    {
                        ysz10dec = ysz10.ToString();
                    }



                    item.Time = DateTime.Now;

                }
                // 批量更新数据库
                _rs4224v2Service.Update(Rs4224v2Items);
                //存储历史LOG记录

                Rs422log5v2Entity log = new();

                log.APID_00C8 = Rs4224v2Items[0].GCZ;
                log.HEAD_00C8 = Rs4224v2Items[1].GCZ;
                log.DATA_00C8 = Rs4224v2Items[2].GCZ;
                log.DATAL_00C8 = Rs4224v2Items[3].GCZ;
                log.TMT501 = Rs4224v2Items[4].GCZ;
                log.TMT502 = Rs4224v2Items[5].GCZ;
                log.TMT503 = Rs4224v2Items[6].GCZ;
                log.TMT504 = Rs4224v2Items[7].GCZ;
                log.TMT505 = Rs4224v2Items[8].GCZ;
                log.TMT506 = Rs4224v2Items[9].GCZ;
                log.TMT507 = Rs4224v2Items[10].GCZ;
                log.TMT508 = Rs4224v2Items[11].GCZ;
                log.TMT509 = Rs4224v2Items[12].GCZ;
                log.TMT510 = Rs4224v2Items[13].GCZ;
                log.TMT511 = Rs4224v2Items[14].GCZ;
                log.TMT512 = Rs4224v2Items[15].GCZ;
                log.TMT513 = Rs4224v2Items[16].GCZ;
                log.TMT514 = Rs4224v2Items[17].GCZ;
                log.TMT515 = Rs4224v2Items[18].GCZ;
                log.TMT516 = Rs4224v2Items[19].GCZ;
                log.TMT517 = Rs4224v2Items[20].GCZ;
                log.TMT518 = Rs4224v2Items[21].GCZ;
                log.TMT519 = Rs4224v2Items[22].GCZ;
                log.TMT520 = Rs4224v2Items[23].GCZ;
                log.TMT521 = Rs4224v2Items[24].GCZ;
                log.TMT522 = Rs4224v2Items[25].GCZ;
                log.TMT523 = Rs4224v2Items[26].GCZ;
                log.TMT524 = Rs4224v2Items[27].GCZ;
                log.TMT525 = Rs4224v2Items[28].GCZ;
                log.TMT526 = Rs4224v2Items[29].GCZ;
                log.TMT527 = Rs4224v2Items[30].GCZ;
                log.TMT528 = Rs4224v2Items[31].GCZ;
                log.TMT529 = Rs4224v2Items[32].GCZ;
                log.TMT530 = Rs4224v2Items[33].GCZ;
                log.TMT531 = Rs4224v2Items[34].GCZ;
                log.TMT532 = Rs4224v2Items[35].GCZ;
                log.TMT533 = Rs4224v2Items[36].GCZ;
                log.TMT534 = Rs4224v2Items[37].GCZ;
                log.TMT535 = Rs4224v2Items[38].GCZ;
                log.TMT536 = Rs4224v2Items[39].GCZ;
                log.TMT537 = Rs4224v2Items[40].GCZ;
                log.TMT538 = Rs4224v2Items[41].GCZ;
                log.TMT539 = Rs4224v2Items[42].GCZ;
                log.TMT540 = Rs4224v2Items[43].GCZ;
                log.TMT541 = Rs4224v2Items[44].GCZ;
                log.TMT542 = Rs4224v2Items[45].GCZ;
                log.TMT543 = Rs4224v2Items[46].GCZ;
                log.TMT544 = Rs4224v2Items[47].GCZ;
                log.TMT545 = Rs4224v2Items[48].GCZ;
                log.TMT546 = Rs4224v2Items[49].GCZ;
                log.TMT547 = Rs4224v2Items[50].GCZ;
                log.TMT548 = Rs4224v2Items[51].GCZ;
                log.TMT549 = Rs4224v2Items[52].GCZ;
                log.TMT550 = Rs4224v2Items[53].GCZ;
                log.TMT551 = Rs4224v2Items[54].GCZ;
                log.TMT552 = Rs4224v2Items[55].GCZ;
                log.TMT553 = Rs4224v2Items[56].GCZ;
                log.TMT554 = Rs4224v2Items[57].GCZ;
                log.TMT555 = Rs4224v2Items[58].GCZ;
                log.TMT556 = Rs4224v2Items[59].GCZ;
                log.TMT557 = Rs4224v2Items[60].GCZ;
                log.TMT558 = Rs4224v2Items[61].GCZ;
                log.TMT559 = Rs4224v2Items[62].GCZ;
                log.TMT560 = Rs4224v2Items[63].GCZ;
                log.TMT561 = Rs4224v2Items[64].GCZ;
                log.TMT562 = Rs4224v2Items[65].GCZ;
                log.TMT563 = Rs4224v2Items[66].GCZ;
                log.TMT564 = Rs4224v2Items[67].GCZ;
                log.TMT565 = Rs4224v2Items[68].GCZ;
                log.TMT566 = Rs4224v2Items[69].GCZ;
                log.TMT567 = Rs4224v2Items[70].GCZ;
                log.TMT568 = Rs4224v2Items[71].GCZ;
                log.TMT569 = Rs4224v2Items[72].GCZ;
                log.TMT570 = Rs4224v2Items[73].GCZ;
                log.TMT571 = Rs4224v2Items[74].GCZ;
                log.TMT572 = Rs4224v2Items[75].GCZ;
                log.TMT573 = Rs4224v2Items[76].GCZ;
                log.TMT574 = Rs4224v2Items[77].GCZ;
                log.TMT575 = Rs4224v2Items[78].GCZ;
                log.TMT576 = Rs4224v2Items[79].GCZ;
                log.TMT577 = Rs4224v2Items[80].GCZ;
                log.TMT578 = Rs4224v2Items[81].GCZ;
                log.TMT579 = Rs4224v2Items[82].GCZ;
                log.TMT580 = Rs4224v2Items[83].GCZ;
                log.TMT581 = Rs4224v2Items[84].GCZ;
                log.TMT582 = Rs4224v2Items[85].GCZ;
                log.TMT583 = Rs4224v2Items[86].GCZ;
                log.TMT584 = Rs4224v2Items[87].GCZ;
                log.TMT585 = Rs4224v2Items[88].GCZ;
                log.TMT586 = Rs4224v2Items[89].GCZ;
                log.TMT587 = Rs4224v2Items[90].GCZ;
                log.TMT588 = Rs4224v2Items[91].GCZ;
                log.TMT589 = Rs4224v2Items[92].GCZ;
                log.TMT590 = Rs4224v2Items[93].GCZ;
                log.TMT591 = Rs4224v2Items[94].GCZ;
                log.TMT592 = Rs4224v2Items[95].GCZ;
                log.TMT593 = Rs4224v2Items[96].GCZ;
                log.TMT594 = Rs4224v2Items[97].GCZ;
                log.TMT595 = Rs4224v2Items[98].GCZ;
                log.TMT596 = Rs4224v2Items[99].GCZ;
                log.TMT597 = Rs4224v2Items[100].GCZ;
                log.TMT598 = Rs4224v2Items[101].GCZ;
                log.TMT599 = Rs4224v2Items[102].GCZ;
                log.TMT600 = Rs4224v2Items[103].GCZ;
                log.TMT601 = Rs4224v2Items[104].GCZ;
                log.TMT602 = Rs4224v2Items[105].GCZ;
                log.TMT603 = Rs4224v2Items[106].GCZ;
                log.TMT0000 = Rs4224v2Items[107].GCZ;



                log.Time = DateTime.Now;
                _rs422log5v2Service.SaveAsync(log);

            }
            else if (appid == "00C5")//C5 工作APIID 标定查询 C5
            {

                Rs4225v2Items = _rs4225v2Service.GetAll(new PetaPoco.Sql("select * from RS422APIDX3V2"));//Rs4223v2 标定查询 C5
                //获取实时显示C1 
                var rs4225v2Item = Rs4225v2Items.Last();

                if (binDataString.Length < (rs4225v2Item.bitsLength + rs4225v2Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Rs4225v2Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;


                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, a2);
                    if (item.SFGZ == true)//是否时关注
                    {
                        if (item.GZZ != gcz)//根据锁定值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 2;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)//根据上一次值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }

                    string cllx = $"{item.CLLX}";
                    var ysz10 = Convert.ToInt32(a1, 2);
                    string ysz10dec = "";
                    if (cllx == "28" || cllx == "27" || cllx == "24" || cllx == "30")
                    {
                        ysz10dec = ysz10.ToString();
                    }
                    else if (cllx == "21" || cllx == "31" || cllx == "29" || cllx == "211")
                    {
                        ysz10dec = $"{gcz}";

                    }
                    else
                    {
                        ysz10dec = ysz10.ToString();
                    }



                    item.Time = DateTime.Now;

                }
                // 批量更新数据库
                _rs4225v2Service.Update(Rs4225v2Items);
                //存储历史LOG记录

                Rs422log6v2Entity log = new();
                log.APID_00C5 = Rs4225v2Items[0].GCZ;
                log.HEAD_00C5 = Rs4225v2Items[1].GCZ;
                log.DATA_00C5 = Rs4225v2Items[2].GCZ;
                log.DATAL_00C5 = Rs4225v2Items[3].GCZ;
                log.DATA1_00C5 = Rs4225v2Items[4].GCZ;
                log.DATAT_00C5 = Rs4225v2Items[5].GCZ;
                log.DATAC_00C5 = Rs4225v2Items[6].GCZ;
                log.DATAJ_00C5 = Rs4225v2Items[7].GCZ;
                log.DATAID_00C5 = Rs4225v2Items[8].GCZ;
                log.TMT801 = Rs4225v2Items[9].GCZ;
                log.TMT802 = Rs4225v2Items[10].GCZ;
                log.TMT803 = Rs4225v2Items[11].GCZ;
                log.TMT804 = Rs4225v2Items[12].GCZ;
                log.TMT805 = Rs4225v2Items[13].GCZ;
                log.TMT806 = Rs4225v2Items[14].GCZ;
                log.TMT807 = Rs4225v2Items[15].GCZ;
                log.TMT808 = Rs4225v2Items[16].GCZ;
                log.TMT809 = Rs4225v2Items[17].GCZ;
                log.TMT810 = Rs4225v2Items[18].GCZ;
                log.TMT811 = Rs4225v2Items[19].GCZ;
                log.TMT812 = Rs4225v2Items[20].GCZ;
                log.TMT813 = Rs4225v2Items[21].GCZ;
                log.TMT814 = Rs4225v2Items[22].GCZ;
                log.TMT815 = Rs4225v2Items[23].GCZ;
                log.TMT816 = Rs4225v2Items[24].GCZ;
                log.TMT817 = Rs4225v2Items[25].GCZ;
                log.TMT818 = Rs4225v2Items[26].GCZ;
                log.TMT819 = Rs4225v2Items[27].GCZ;
                log.TMT820 = Rs4225v2Items[28].GCZ;
                log.TMT821 = Rs4225v2Items[29].GCZ;
                log.TMT822 = Rs4225v2Items[30].GCZ;
                log.TMT823 = Rs4225v2Items[31].GCZ;
                log.TMT824 = Rs4225v2Items[32].GCZ;
                log.TMT825 = Rs4225v2Items[33].GCZ;
                log.TMT826 = Rs4225v2Items[34].GCZ;
                log.TMT827 = Rs4225v2Items[35].GCZ;
                log.TMT828 = Rs4225v2Items[36].GCZ;
                log.TMT829 = Rs4225v2Items[37].GCZ;
                log.TMT830 = Rs4225v2Items[38].GCZ;
                log.TMT831 = Rs4225v2Items[39].GCZ;
                log.TMT832 = Rs4225v2Items[40].GCZ;
                log.TMT833 = Rs4225v2Items[41].GCZ;
                log.TMT834 = Rs4225v2Items[42].GCZ;
                log.TMT835 = Rs4225v2Items[43].GCZ;
                log.TMT836 = Rs4225v2Items[44].GCZ;
                log.TMT837 = Rs4225v2Items[45].GCZ;
                log.TMT838 = Rs4225v2Items[46].GCZ;
                log.TMT839 = Rs4225v2Items[47].GCZ;
                log.TMT840 = Rs4225v2Items[48].GCZ;
                log.TMT841 = Rs4225v2Items[49].GCZ;
                log.TMT842 = Rs4225v2Items[50].GCZ;
                log.TMT843 = Rs4225v2Items[51].GCZ;
                log.TMT844 = Rs4225v2Items[52].GCZ;
                log.TMT845 = Rs4225v2Items[53].GCZ;
                log.TMT846 = Rs4225v2Items[54].GCZ;
                log.TMT847 = Rs4225v2Items[55].GCZ;
                log.TMT848 = Rs4225v2Items[56].GCZ;
                log.TMT849 = Rs4225v2Items[57].GCZ;




                log.Time = DateTime.Now;
                _rs422log6v2Service.SaveAsync(log);

            }
            else if (appid == "00C9")//C6 工作APIID黑盒数据 C6
            {

                Rs4226v2Items = _rs4226v2Service.GetAll(new PetaPoco.Sql("select * from RS422APIDX4V2"));//Rs4226v2 黑盒数据 C6
                //获取实时显示C1 
                var rs4226v2Item = Rs4226v2Items.Last();

                if (binDataString.Length < (rs4226v2Item.bitsLength + rs4226v2Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Rs4226v2Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;


                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, a2);
                    if (item.SFGZ == true)//是否时关注
                    {
                        if (item.GZZ != gcz)//根据锁定值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 2;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)//根据上一次值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }

                    string cllx = $"{item.CLLX}";
                    var ysz10 = Convert.ToInt32(a1, 2);
                    string ysz10dec = "";
                    if (cllx == "28" || cllx == "27" || cllx == "24" || cllx == "30")
                    {
                        ysz10dec = ysz10.ToString();
                    }
                    else if (cllx == "21" || cllx == "31" || cllx == "29" || cllx == "211")
                    {
                        ysz10dec = $"{gcz}";

                    }
                    else
                    {
                        ysz10dec = ysz10.ToString();
                    }



                    item.Time = DateTime.Now;

                }
                // 批量更新数据库
                _rs4226v2Service.Update(Rs4226v2Items);
                //存储历史LOG记录

                Rs422log7v2Entity log = new();
                log.APID_00C9 = Rs4226v2Items[0].GCZ;
                log.HEAD_00C9 = Rs4226v2Items[1].GCZ;
                log.DATA_00C9 = Rs4226v2Items[2].GCZ;
                log.DATAL_00C9 = Rs4226v2Items[3].GCZ;
                log.TMT610 = Rs4226v2Items[4].GCZ;
                log.TMT611 = Rs4226v2Items[5].GCZ;
                log.TMT612 = Rs4226v2Items[6].GCZ;
                log.TMT613 = Rs4226v2Items[7].GCZ;
                log.TMT614 = Rs4226v2Items[8].GCZ;
                log.TMT615 = Rs4226v2Items[9].GCZ;
                log.TMT616 = Rs4226v2Items[10].GCZ;
                log.TMT617 = Rs4226v2Items[11].GCZ;
                log.TMT618 = Rs4226v2Items[12].GCZ;
                log.TMT619 = Rs4226v2Items[13].GCZ;
                log.TMT620 = Rs4226v2Items[14].GCZ;
                log.TMT621 = Rs4226v2Items[15].GCZ;
                log.TMT622 = Rs4226v2Items[16].GCZ;
                log.TMT623 = Rs4226v2Items[17].GCZ;
                log.TMT624 = Rs4226v2Items[18].GCZ;
                log.TMT625 = Rs4226v2Items[19].GCZ;
                log.TMT626 = Rs4226v2Items[20].GCZ;
                log.TMT627 = Rs4226v2Items[21].GCZ;
                log.TMT628 = Rs4226v2Items[22].GCZ;
                log.TMT629 = Rs4226v2Items[23].GCZ;
                log.TMT630 = Rs4226v2Items[24].GCZ;
                log.TMT631 = Rs4226v2Items[25].GCZ;
                log.TMT632 = Rs4226v2Items[26].GCZ;
                log.TMT633 = Rs4226v2Items[27].GCZ;
                log.TMT634 = Rs4226v2Items[28].GCZ;
                log.TMT635 = Rs4226v2Items[29].GCZ;
                log.TMT636 = Rs4226v2Items[30].GCZ;
                log.TMT637 = Rs4226v2Items[31].GCZ;
                log.TMT638 = Rs4226v2Items[32].GCZ;
                log.TMT639 = Rs4226v2Items[33].GCZ;
                log.TMT640 = Rs4226v2Items[34].GCZ;
                log.TMT641 = Rs4226v2Items[35].GCZ;
                log.TMT642 = Rs4226v2Items[36].GCZ;
                log.TMT643 = Rs4226v2Items[37].GCZ;
                log.TMT644 = Rs4226v2Items[38].GCZ;
                log.TMT645 = Rs4226v2Items[39].GCZ;
                log.TMT646 = Rs4226v2Items[40].GCZ;
                log.TMT647 = Rs4226v2Items[41].GCZ;
                log.TMT648 = Rs4226v2Items[42].GCZ;
                log.TMT649 = Rs4226v2Items[43].GCZ;
                log.TMT650 = Rs4226v2Items[44].GCZ;
                log.TMT651 = Rs4226v2Items[45].GCZ;
                log.TMT652 = Rs4226v2Items[46].GCZ;
                log.TMT653 = Rs4226v2Items[47].GCZ;
                log.TMT654 = Rs4226v2Items[48].GCZ;
                log.TMT655 = Rs4226v2Items[49].GCZ;
                log.TMT656 = Rs4226v2Items[50].GCZ;
                log.TMT657 = Rs4226v2Items[51].GCZ;
                log.TMT658 = Rs4226v2Items[52].GCZ;
                log.TMT659 = Rs4226v2Items[53].GCZ;
                log.TMT660 = Rs4226v2Items[54].GCZ;
                log.TMT661 = Rs4226v2Items[55].GCZ;
                log.TMT662 = Rs4226v2Items[56].GCZ;
                log.TMT663 = Rs4226v2Items[57].GCZ;
                log.TMT664 = Rs4226v2Items[58].GCZ;
                log.TMT665 = Rs4226v2Items[59].GCZ;
                log.TMT666 = Rs4226v2Items[60].GCZ;
                log.TMT667 = Rs4226v2Items[61].GCZ;
                log.TMT668 = Rs4226v2Items[62].GCZ;
                log.TMT669 = Rs4226v2Items[63].GCZ;
                log.TMT670 = Rs4226v2Items[64].GCZ;
                log.TMT671 = Rs4226v2Items[65].GCZ;
                log.TMT672 = Rs4226v2Items[66].GCZ;
                log.TMT673 = Rs4226v2Items[67].GCZ;
                log.TMT674 = Rs4226v2Items[68].GCZ;
                log.TMT675 = Rs4226v2Items[69].GCZ;
                log.TMT676 = Rs4226v2Items[70].GCZ;
                log.TMT677 = Rs4226v2Items[71].GCZ;
                log.TMT678 = Rs4226v2Items[72].GCZ;
                log.TMT679 = Rs4226v2Items[73].GCZ;
                log.TMT680 = Rs4226v2Items[74].GCZ;
                log.TMT681 = Rs4226v2Items[75].GCZ;
                log.TMT682 = Rs4226v2Items[76].GCZ;
                log.TMT683 = Rs4226v2Items[77].GCZ;
                log.TMT684 = Rs4226v2Items[78].GCZ;
                log.TMT685 = Rs4226v2Items[79].GCZ;
                log.TMT686 = Rs4226v2Items[80].GCZ;
                log.TMT687 = Rs4226v2Items[81].GCZ;
                log.TMT688 = Rs4226v2Items[82].GCZ;
                log.TMT689 = Rs4226v2Items[83].GCZ;
                log.TMT690 = Rs4226v2Items[84].GCZ;
                log.TMT691 = Rs4226v2Items[85].GCZ;
                log.TMT692 = Rs4226v2Items[86].GCZ;
                log.TMT693 = Rs4226v2Items[87].GCZ;
                log.TMT694 = Rs4226v2Items[88].GCZ;
                log.TMT695 = Rs4226v2Items[89].GCZ;
                log.TMT696 = Rs4226v2Items[90].GCZ;
                log.TMT697 = Rs4226v2Items[91].GCZ;
                log.TMT698 = Rs4226v2Items[92].GCZ;
                log.TMT699 = Rs4226v2Items[93].GCZ;
                log.TMT700 = Rs4226v2Items[94].GCZ;
                log.TMT701 = Rs4226v2Items[95].GCZ;
                log.TMT702 = Rs4226v2Items[96].GCZ;
                log.TMT703 = Rs4226v2Items[97].GCZ;
                log.TMT704 = Rs4226v2Items[98].GCZ;
                log.TMT705 = Rs4226v2Items[99].GCZ;
                log.TMT706 = Rs4226v2Items[100].GCZ;
                log.TMT707 = Rs4226v2Items[101].GCZ;
                log.TMT708 = Rs4226v2Items[102].GCZ;
                log.TMT709 = Rs4226v2Items[103].GCZ;
                log.TMT710 = Rs4226v2Items[104].GCZ;
                log.TMT711 = Rs4226v2Items[105].GCZ;
                log.TMT712 = Rs4226v2Items[106].GCZ;
                log.TMT713 = Rs4226v2Items[107].GCZ;
                log.TMT714 = Rs4226v2Items[108].GCZ;
                log.TMT715 = Rs4226v2Items[109].GCZ;
                log.TMT716 = Rs4226v2Items[110].GCZ;
                log.TMT717 = Rs4226v2Items[111].GCZ;
                log.TMT718 = Rs4226v2Items[112].GCZ;
                log.TMT719 = Rs4226v2Items[113].GCZ;
                log.TMT720 = Rs4226v2Items[114].GCZ;
                log.TMT721 = Rs4226v2Items[115].GCZ;
                log.TMT722 = Rs4226v2Items[116].GCZ;
                log.TMT723 = Rs4226v2Items[117].GCZ;
                log.TMT724 = Rs4226v2Items[118].GCZ;
                log.TMT725 = Rs4226v2Items[119].GCZ;
                log.TMT726 = Rs4226v2Items[120].GCZ;
                log.TMT727 = Rs4226v2Items[121].GCZ;
                log.TMT728 = Rs4226v2Items[122].GCZ;
                log.TMT729 = Rs4226v2Items[123].GCZ;
                log.TMT730 = Rs4226v2Items[124].GCZ;
                log.TMT731 = Rs4226v2Items[125].GCZ;
                log.TMT732 = Rs4226v2Items[126].GCZ;
                log.TMT733 = Rs4226v2Items[127].GCZ;
                log.TMT734 = Rs4226v2Items[128].GCZ;
                log.TMT735 = Rs4226v2Items[129].GCZ;
                log.TMT736 = Rs4226v2Items[130].GCZ;
                log.TMT737 = Rs4226v2Items[131].GCZ;
                log.TMT738 = Rs4226v2Items[132].GCZ;
                log.TMT739 = Rs4226v2Items[133].GCZ;
                log.TMT740 = Rs4226v2Items[134].GCZ;
                log.TMT741 = Rs4226v2Items[135].GCZ;
                log.TMT742 = Rs4226v2Items[136].GCZ;
                log.TMT743 = Rs4226v2Items[137].GCZ;
                log.TMT744 = Rs4226v2Items[138].GCZ;
                log.TMT745 = Rs4226v2Items[139].GCZ;
                log.TMT746 = Rs4226v2Items[140].GCZ;
                log.TMT747 = Rs4226v2Items[141].GCZ;
                log.TMT748 = Rs4226v2Items[142].GCZ;
                log.TMT749 = Rs4226v2Items[143].GCZ;
                log.TMT750 = Rs4226v2Items[144].GCZ;
                log.TMT751 = Rs4226v2Items[145].GCZ;
                log.TMT752 = Rs4226v2Items[146].GCZ;
                log.TMT753 = Rs4226v2Items[147].GCZ;
                log.TMT754 = Rs4226v2Items[148].GCZ;
                log.TMT755 = Rs4226v2Items[149].GCZ;
                log.TMT756 = Rs4226v2Items[150].GCZ;
                log.TMT757 = Rs4226v2Items[151].GCZ;
                log.TMT758 = Rs4226v2Items[152].GCZ;
                log.TMT759 = Rs4226v2Items[153].GCZ;
                log.TMT760 = Rs4226v2Items[154].GCZ;
                log.TMT761 = Rs4226v2Items[155].GCZ;
                log.TMT762 = Rs4226v2Items[156].GCZ;
                log.TMT763 = Rs4226v2Items[157].GCZ;
                log.TMT764 = Rs4226v2Items[158].GCZ;
                log.TMT765 = Rs4226v2Items[159].GCZ;
                log.TMT766 = Rs4226v2Items[160].GCZ;
                log.TMT767 = Rs4226v2Items[161].GCZ;
                log.TMT768 = Rs4226v2Items[162].GCZ;
                log.TMT769 = Rs4226v2Items[163].GCZ;
                log.TMT770 = Rs4226v2Items[164].GCZ;
                log.TMT771 = Rs4226v2Items[165].GCZ;
                log.TMT772 = Rs4226v2Items[166].GCZ;
                log.TMT773 = Rs4226v2Items[167].GCZ;
                log.TMT774 = Rs4226v2Items[168].GCZ;
                log.TMT775 = Rs4226v2Items[169].GCZ;
                log.TMT776 = Rs4226v2Items[170].GCZ;
                log.TMT777 = Rs4226v2Items[171].GCZ;
                log.TMT778 = Rs4226v2Items[172].GCZ;
                log.TMT779 = Rs4226v2Items[173].GCZ;
                log.TMT780 = Rs4226v2Items[174].GCZ;
                log.TMT781 = Rs4226v2Items[175].GCZ;
                log.TMT782 = Rs4226v2Items[176].GCZ;
                log.TMT783 = Rs4226v2Items[177].GCZ;
                log.TMT784 = Rs4226v2Items[178].GCZ;
                log.TMT785 = Rs4226v2Items[179].GCZ;
                log.TMT786 = Rs4226v2Items[180].GCZ;
                log.TMT787 = Rs4226v2Items[181].GCZ;
                log.TMT788 = Rs4226v2Items[182].GCZ;
                log.TMT789 = Rs4226v2Items[183].GCZ;
                log.TMT790 = Rs4226v2Items[184].GCZ;
                log.TMT791 = Rs4226v2Items[185].GCZ;
                log.TMT792 = Rs4226v2Items[186].GCZ;
                log.TMT793 = Rs4226v2Items[187].GCZ;
                log.TMT794 = Rs4226v2Items[188].GCZ;
                log.TMT795 = Rs4226v2Items[189].GCZ;
                log.TMT796 = Rs4226v2Items[190].GCZ;
                log.TMT797 = Rs4226v2Items[191].GCZ;
                log.TMT798 = Rs4226v2Items[192].GCZ;
                log.TMT799 = Rs4226v2Items[193].GCZ;
                log.TMT800 = Rs4226v2Items[194].GCZ;
                log.TMT801 = Rs4226v2Items[195].GCZ;
                log.TMT802 = Rs4226v2Items[196].GCZ;
                log.TMT803 = Rs4226v2Items[197].GCZ;
                log.TMT804 = Rs4226v2Items[198].GCZ;
                log.TMT805 = Rs4226v2Items[199].GCZ;
                log.TMT806 = Rs4226v2Items[200].GCZ;
                log.TMT807 = Rs4226v2Items[201].GCZ;
                log.TMT808 = Rs4226v2Items[202].GCZ;
                log.TMT809 = Rs4226v2Items[203].GCZ;
                log.TMT810 = Rs4226v2Items[204].GCZ;
                log.TMT811 = Rs4226v2Items[205].GCZ;
                log.TMT812 = Rs4226v2Items[206].GCZ;
                log.TMT813 = Rs4226v2Items[207].GCZ;
                log.TMT814 = Rs4226v2Items[208].GCZ;
                log.TMT815 = Rs4226v2Items[209].GCZ;
                log.TMT816 = Rs4226v2Items[210].GCZ;
                log.TMT817 = Rs4226v2Items[211].GCZ;
                log.TMT818 = Rs4226v2Items[212].GCZ;
                log.TMT819 = Rs4226v2Items[213].GCZ;
                log.TMT820 = Rs4226v2Items[214].GCZ;
                log.TMT821 = Rs4226v2Items[215].GCZ;
                log.TMT822 = Rs4226v2Items[216].GCZ;
                log.TMT823 = Rs4226v2Items[217].GCZ;
                log.TMT824 = Rs4226v2Items[218].GCZ;
                log.TMT825 = Rs4226v2Items[219].GCZ;
                log.TMT826 = Rs4226v2Items[220].GCZ;
                log.TMT827 = Rs4226v2Items[221].GCZ;
                log.TMT828 = Rs4226v2Items[222].GCZ;
                log.TMT829 = Rs4226v2Items[223].GCZ;
                log.TMT830 = Rs4226v2Items[224].GCZ;
                log.TMT831 = Rs4226v2Items[225].GCZ;
                log.TMT832 = Rs4226v2Items[226].GCZ;
                log.TMT833 = Rs4226v2Items[227].GCZ;
                log.TMT834 = Rs4226v2Items[228].GCZ;
                log.TMT835 = Rs4226v2Items[229].GCZ;
                log.TMT836 = Rs4226v2Items[230].GCZ;
                log.TMT837 = Rs4226v2Items[231].GCZ;
                log.TMT838 = Rs4226v2Items[232].GCZ;
                log.TMT839 = Rs4226v2Items[233].GCZ;
                log.TMT840 = Rs4226v2Items[234].GCZ;
                log.TMT841 = Rs4226v2Items[235].GCZ;
                log.TMT842 = Rs4226v2Items[236].GCZ;
                log.TMT843 = Rs4226v2Items[237].GCZ;
                log.TMT844 = Rs4226v2Items[238].GCZ;
                log.TMT845 = Rs4226v2Items[239].GCZ;
                log.TMT846 = Rs4226v2Items[240].GCZ;
                log.TMT847 = Rs4226v2Items[241].GCZ;
                log.TMT848 = Rs4226v2Items[242].GCZ;
                log.TMT849 = Rs4226v2Items[243].GCZ;
                log.TMT850 = Rs4226v2Items[244].GCZ;
                log.TMT851 = Rs4226v2Items[245].GCZ;
                log.TMT852 = Rs4226v2Items[246].GCZ;
                log.TMT853 = Rs4226v2Items[247].GCZ;
                log.TMT854 = Rs4226v2Items[248].GCZ;
                log.TMT855 = Rs4226v2Items[249].GCZ;
                log.TMT856 = Rs4226v2Items[250].GCZ;
                log.TMT857 = Rs4226v2Items[251].GCZ;
                log.TMT858 = Rs4226v2Items[252].GCZ;
                log.TMT859 = Rs4226v2Items[253].GCZ;
                log.TMT860 = Rs4226v2Items[254].GCZ;
                log.TMT861 = Rs4226v2Items[255].GCZ;
                log.TMT862 = Rs4226v2Items[256].GCZ;
                log.TMT863 = Rs4226v2Items[257].GCZ;
                log.TMT864 = Rs4226v2Items[258].GCZ;
                log.TMT865 = Rs4226v2Items[259].GCZ;
                log.TMT866 = Rs4226v2Items[260].GCZ;
                log.TMT867 = Rs4226v2Items[261].GCZ;
                log.TMT868 = Rs4226v2Items[262].GCZ;
                log.TMT869 = Rs4226v2Items[263].GCZ;
                log.TMT870 = Rs4226v2Items[264].GCZ;
                log.TMT871 = Rs4226v2Items[265].GCZ;
                log.TMT872 = Rs4226v2Items[266].GCZ;
                log.TMT873 = Rs4226v2Items[267].GCZ;
                log.TMT874 = Rs4226v2Items[268].GCZ;
                log.TMT875 = Rs4226v2Items[269].GCZ;
                log.TMT876 = Rs4226v2Items[270].GCZ;
                log.TMT877 = Rs4226v2Items[271].GCZ;
                log.TMT878 = Rs4226v2Items[272].GCZ;
                log.TMT879 = Rs4226v2Items[273].GCZ;
                log.TMT880 = Rs4226v2Items[274].GCZ;
                log.TMT881 = Rs4226v2Items[275].GCZ;
                log.TMT882 = Rs4226v2Items[276].GCZ;
                log.TMT883 = Rs4226v2Items[277].GCZ;
                log.TMT884 = Rs4226v2Items[278].GCZ;
                log.TMT885 = Rs4226v2Items[279].GCZ;
                log.TMT886 = Rs4226v2Items[280].GCZ;
                log.TMT887 = Rs4226v2Items[281].GCZ;
                log.TMT888 = Rs4226v2Items[282].GCZ;
                log.TMT889 = Rs4226v2Items[283].GCZ;
                log.TMT890 = Rs4226v2Items[284].GCZ;
                log.TMT891 = Rs4226v2Items[285].GCZ;
                log.TMT892 = Rs4226v2Items[286].GCZ;
                log.TMT893 = Rs4226v2Items[287].GCZ;
                log.TMT894 = Rs4226v2Items[288].GCZ;
                log.TMT895 = Rs4226v2Items[289].GCZ;
                log.TMT896 = Rs4226v2Items[290].GCZ;
                log.TMT897 = Rs4226v2Items[291].GCZ;
                log.TMT898 = Rs4226v2Items[292].GCZ;
                log.TMT899 = Rs4226v2Items[293].GCZ;
                log.TMT900 = Rs4226v2Items[294].GCZ;
                log.TMT901 = Rs4226v2Items[295].GCZ;
                log.TMT902 = Rs4226v2Items[296].GCZ;
                log.TMT903 = Rs4226v2Items[297].GCZ;
                log.TMT904 = Rs4226v2Items[298].GCZ;
                log.TMT905 = Rs4226v2Items[299].GCZ;
                log.TMT906 = Rs4226v2Items[300].GCZ;
                log.TMT907 = Rs4226v2Items[301].GCZ;
                log.TMT908 = Rs4226v2Items[302].GCZ;
                log.TMT909 = Rs4226v2Items[303].GCZ;
                log.TMT910 = Rs4226v2Items[304].GCZ;
                log.TMT911 = Rs4226v2Items[305].GCZ;
                log.TMT912 = Rs4226v2Items[306].GCZ;
                log.TMT913 = Rs4226v2Items[307].GCZ;
                log.TMT914 = Rs4226v2Items[308].GCZ;
                log.TMT915 = Rs4226v2Items[309].GCZ;
                log.TMT916 = Rs4226v2Items[310].GCZ;
                log.TMT917 = Rs4226v2Items[311].GCZ;
                log.TMT918 = Rs4226v2Items[312].GCZ;
                log.TMT919 = Rs4226v2Items[313].GCZ;
                log.TMT920 = Rs4226v2Items[314].GCZ;
                log.TMT921 = Rs4226v2Items[315].GCZ;
                log.TMT922 = Rs4226v2Items[316].GCZ;
                log.TMT923 = Rs4226v2Items[317].GCZ;
                log.TMT924 = Rs4226v2Items[318].GCZ;
                log.TMT925 = Rs4226v2Items[319].GCZ;
                log.TMT926 = Rs4226v2Items[320].GCZ;
                log.TMT927 = Rs4226v2Items[321].GCZ;
                log.TMT928 = Rs4226v2Items[322].GCZ;
                log.TMT929 = Rs4226v2Items[323].GCZ;
                log.TMT930 = Rs4226v2Items[324].GCZ;
                log.TMT931 = Rs4226v2Items[325].GCZ;
                log.TMT932 = Rs4226v2Items[326].GCZ;
                log.TMT933 = Rs4226v2Items[327].GCZ;
                log.TMT934 = Rs4226v2Items[328].GCZ;
                log.TMT935 = Rs4226v2Items[329].GCZ;
                log.TMT936 = Rs4226v2Items[330].GCZ;
                log.TMT937 = Rs4226v2Items[331].GCZ;
                log.TMT938 = Rs4226v2Items[332].GCZ;
                log.TMT939 = Rs4226v2Items[333].GCZ;
                log.TMT940 = Rs4226v2Items[334].GCZ;
                log.TMT941 = Rs4226v2Items[335].GCZ;
                log.TMT942 = Rs4226v2Items[336].GCZ;
                log.TMT943 = Rs4226v2Items[337].GCZ;
                log.TMT944 = Rs4226v2Items[338].GCZ;
                log.TMT945 = Rs4226v2Items[339].GCZ;
                log.TMT946 = Rs4226v2Items[340].GCZ;
                log.TMT947 = Rs4226v2Items[341].GCZ;
                log.TMT948 = Rs4226v2Items[342].GCZ;
                log.TMT949 = Rs4226v2Items[343].GCZ;
                log.TMT950 = Rs4226v2Items[344].GCZ;
                log.TMT951 = Rs4226v2Items[345].GCZ;
                log.TMT952 = Rs4226v2Items[346].GCZ;
                log.TMT953 = Rs4226v2Items[347].GCZ;
                log.TMT954 = Rs4226v2Items[348].GCZ;
                log.TMT955 = Rs4226v2Items[349].GCZ;
                log.TMT956 = Rs4226v2Items[350].GCZ;
                log.TMT957 = Rs4226v2Items[351].GCZ;
                log.TMT958 = Rs4226v2Items[352].GCZ;
                log.TMT959 = Rs4226v2Items[353].GCZ;
                log.TMT960 = Rs4226v2Items[354].GCZ;
                log.TMT961 = Rs4226v2Items[355].GCZ;
                log.TMT962 = Rs4226v2Items[356].GCZ;
                log.TMT963 = Rs4226v2Items[357].GCZ;
                log.TMT964 = Rs4226v2Items[358].GCZ;
                log.TMT965 = Rs4226v2Items[359].GCZ;
                log.TMT966 = Rs4226v2Items[360].GCZ;
                log.TMT967 = Rs4226v2Items[361].GCZ;
                log.TMT968 = Rs4226v2Items[362].GCZ;
                log.TMT969 = Rs4226v2Items[363].GCZ;
                log.TMT970 = Rs4226v2Items[364].GCZ;
                log.TMT971 = Rs4226v2Items[365].GCZ;
                log.TMT972 = Rs4226v2Items[366].GCZ;
                log.TMT973 = Rs4226v2Items[367].GCZ;
                log.TMT974 = Rs4226v2Items[368].GCZ;
                log.TMT975 = Rs4226v2Items[369].GCZ;
                log.TMT976 = Rs4226v2Items[370].GCZ;
                log.TMT977 = Rs4226v2Items[371].GCZ;
                log.TMT978 = Rs4226v2Items[372].GCZ;
                log.TMT979 = Rs4226v2Items[373].GCZ;
                log.TMT980 = Rs4226v2Items[374].GCZ;
                log.TMT981 = Rs4226v2Items[375].GCZ;
                log.TMT982 = Rs4226v2Items[376].GCZ;
                log.TMT983 = Rs4226v2Items[377].GCZ;
                log.TMT984 = Rs4226v2Items[378].GCZ;
                log.TMT985 = Rs4226v2Items[379].GCZ;
                log.TMT986 = Rs4226v2Items[380].GCZ;
                log.TMT987 = Rs4226v2Items[381].GCZ;
                log.TMT988 = Rs4226v2Items[382].GCZ;
                log.TMT989 = Rs4226v2Items[383].GCZ;
                log.TMT990 = Rs4226v2Items[384].GCZ;
                log.TMT991 = Rs4226v2Items[385].GCZ;
                log.TMT992 = Rs4226v2Items[386].GCZ;
                log.TMT993 = Rs4226v2Items[387].GCZ;
                log.TMT994 = Rs4226v2Items[388].GCZ;
                log.TMT995 = Rs4226v2Items[389].GCZ;
                log.TMT996 = Rs4226v2Items[390].GCZ;
                log.TMT997 = Rs4226v2Items[391].GCZ;
                log.TMT998 = Rs4226v2Items[392].GCZ;
                log.TMT999 = Rs4226v2Items[393].GCZ;
                log.TMT1000 = Rs4226v2Items[394].GCZ;
                log.TMT1001 = Rs4226v2Items[395].GCZ;
                log.TMT1002 = Rs4226v2Items[396].GCZ;
                log.TMT1003 = Rs4226v2Items[397].GCZ;
                log.TMT1004 = Rs4226v2Items[398].GCZ;
                log.TMT1005 = Rs4226v2Items[399].GCZ;
                log.TMT1006 = Rs4226v2Items[400].GCZ;
                log.TMT1007 = Rs4226v2Items[401].GCZ;
                log.TMT1008 = Rs4226v2Items[402].GCZ;
                log.TMT1009 = Rs4226v2Items[403].GCZ;
                log.TMT1010 = Rs4226v2Items[404].GCZ;
                log.TMT1011 = Rs4226v2Items[405].GCZ;
                log.TMT1012 = Rs4226v2Items[406].GCZ;
                log.TMT1013 = Rs4226v2Items[407].GCZ;
                log.TMT1014 = Rs4226v2Items[408].GCZ;
                log.TMT1015 = Rs4226v2Items[409].GCZ;
                log.TMT1016 = Rs4226v2Items[410].GCZ;
                log.TMT1017 = Rs4226v2Items[411].GCZ;
                log.TMT1018 = Rs4226v2Items[412].GCZ;
                log.TMT1019 = Rs4226v2Items[413].GCZ;
                log.TMT1020 = Rs4226v2Items[414].GCZ;
                log.TMT1021 = Rs4226v2Items[415].GCZ;
                log.TMT1022 = Rs4226v2Items[416].GCZ;
                log.TMT1023 = Rs4226v2Items[417].GCZ;
                log.TMT1024 = Rs4226v2Items[418].GCZ;
                log.TMT1025 = Rs4226v2Items[419].GCZ;
                log.TMT1026 = Rs4226v2Items[420].GCZ;
                log.TMT1027 = Rs4226v2Items[421].GCZ;
                log.TMT1028 = Rs4226v2Items[422].GCZ;
                log.TMT1029 = Rs4226v2Items[423].GCZ;
                log.TMT1030 = Rs4226v2Items[424].GCZ;
                log.TMT1031 = Rs4226v2Items[425].GCZ;
                log.TMT1032 = Rs4226v2Items[426].GCZ;
                log.TMT1033 = Rs4226v2Items[427].GCZ;
                log.TMT1034 = Rs4226v2Items[428].GCZ;
                log.TMT1035 = Rs4226v2Items[429].GCZ;
                log.TMT1036 = Rs4226v2Items[430].GCZ;
                log.TMT1037 = Rs4226v2Items[431].GCZ;
                log.TMT1038 = Rs4226v2Items[432].GCZ;
                log.TMT1039 = Rs4226v2Items[433].GCZ;
                log.TMT1040 = Rs4226v2Items[434].GCZ;
                log.TMT1041 = Rs4226v2Items[435].GCZ;
                log.TMT1042 = Rs4226v2Items[436].GCZ;
                log.TMT1043 = Rs4226v2Items[437].GCZ;
                log.TMT1044 = Rs4226v2Items[438].GCZ;
                log.TMT1045 = Rs4226v2Items[439].GCZ;
                log.TMT1046 = Rs4226v2Items[440].GCZ;
                log.TMT1047 = Rs4226v2Items[441].GCZ;
                log.TMT1048 = Rs4226v2Items[442].GCZ;
                log.TMT1049 = Rs4226v2Items[443].GCZ;
                log.TMT1050 = Rs4226v2Items[444].GCZ;
                log.TMT1051 = Rs4226v2Items[445].GCZ;
                log.TMT1052 = Rs4226v2Items[446].GCZ;
                log.TMT1053 = Rs4226v2Items[447].GCZ;
                log.TMT1054 = Rs4226v2Items[448].GCZ;
                log.TMT1055 = Rs4226v2Items[449].GCZ;
                log.TMT1056 = Rs4226v2Items[450].GCZ;
                log.TMT1057 = Rs4226v2Items[451].GCZ;
                log.TMT1058 = Rs4226v2Items[452].GCZ;
                log.TMT1059 = Rs4226v2Items[453].GCZ;
                log.TMT1060 = Rs4226v2Items[454].GCZ;
                log.TMT1061 = Rs4226v2Items[455].GCZ;
                log.TMT1062 = Rs4226v2Items[456].GCZ;
                log.TMT1063 = Rs4226v2Items[457].GCZ;
                log.TMT1064 = Rs4226v2Items[458].GCZ;
                log.TMT1065 = Rs4226v2Items[459].GCZ;
                log.TMT1066 = Rs4226v2Items[460].GCZ;
                log.TMT1067 = Rs4226v2Items[461].GCZ;
                log.TMT1068 = Rs4226v2Items[462].GCZ;
                log.TMT1069 = Rs4226v2Items[463].GCZ;
                log.TMT1070 = Rs4226v2Items[464].GCZ;
                log.TMT1071 = Rs4226v2Items[465].GCZ;
                log.TMT1072 = Rs4226v2Items[466].GCZ;
                log.TMT1073 = Rs4226v2Items[467].GCZ;
                log.TMT1074 = Rs4226v2Items[468].GCZ;
                log.TMT1075 = Rs4226v2Items[469].GCZ;
                log.TMT1076 = Rs4226v2Items[470].GCZ;
                log.TMT1077 = Rs4226v2Items[471].GCZ;
                log.TMT1078 = Rs4226v2Items[472].GCZ;
                log.TMT1079 = Rs4226v2Items[473].GCZ;
                log.TMT1080 = Rs4226v2Items[474].GCZ;
                log.TMT1081 = Rs4226v2Items[475].GCZ;
                log.TMT1082 = Rs4226v2Items[476].GCZ;
                log.TMT1083 = Rs4226v2Items[477].GCZ;
                log.TMT1084 = Rs4226v2Items[478].GCZ;
                log.TMT1085 = Rs4226v2Items[479].GCZ;
                log.TMT1086 = Rs4226v2Items[480].GCZ;
                log.TMT1087 = Rs4226v2Items[481].GCZ;
                log.TMT1088 = Rs4226v2Items[482].GCZ;
                log.TMT1089 = Rs4226v2Items[483].GCZ;
                log.TMT1090 = Rs4226v2Items[484].GCZ;
                log.TMT1091 = Rs4226v2Items[485].GCZ;
                log.TMT1092 = Rs4226v2Items[486].GCZ;
                log.TMT1093 = Rs4226v2Items[487].GCZ;
                log.TMT1094 = Rs4226v2Items[488].GCZ;
                log.TMT1095 = Rs4226v2Items[489].GCZ;
                log.TMT1096 = Rs4226v2Items[490].GCZ;
                log.TMT1097 = Rs4226v2Items[491].GCZ;
                log.TMT1098 = Rs4226v2Items[492].GCZ;
                log.TMT1099 = Rs4226v2Items[493].GCZ;
                log.TMT1100 = Rs4226v2Items[494].GCZ;
                log.TMT1101 = Rs4226v2Items[495].GCZ;
                log.TMT1102 = Rs4226v2Items[496].GCZ;
                log.TMT1103 = Rs4226v2Items[497].GCZ;
                log.TMT1104 = Rs4226v2Items[498].GCZ;
                log.TMT1105 = Rs4226v2Items[499].GCZ;
                log.TMT1106 = Rs4226v2Items[500].GCZ;
                log.TMT1107 = Rs4226v2Items[501].GCZ;
                log.TMT1108 = Rs4226v2Items[502].GCZ;
                log.TMT1109 = Rs4226v2Items[503].GCZ;
                log.TMT1110 = Rs4226v2Items[504].GCZ;
                log.TMT1111 = Rs4226v2Items[505].GCZ;
                log.TMT1112 = Rs4226v2Items[506].GCZ;
                log.TMT1113 = Rs4226v2Items[507].GCZ;
                log.TMT1114 = Rs4226v2Items[508].GCZ;
                log.TMT1115 = Rs4226v2Items[509].GCZ;
                log.TMT1116 = Rs4226v2Items[510].GCZ;
                log.TMT1117 = Rs4226v2Items[511].GCZ;
                log.TMT1118 = Rs4226v2Items[512].GCZ;
                log.TMT1119 = Rs4226v2Items[513].GCZ;
                log.TMT1120 = Rs4226v2Items[514].GCZ;
                log.TMT1121 = Rs4226v2Items[515].GCZ;
                log.TMT1122 = Rs4226v2Items[516].GCZ;
                log.TMT1123 = Rs4226v2Items[517].GCZ;
                log.TMT1124 = Rs4226v2Items[518].GCZ;
                log.TMT1125 = Rs4226v2Items[519].GCZ;
                log.TMT1126 = Rs4226v2Items[520].GCZ;
                log.TMT1127 = Rs4226v2Items[521].GCZ;
                log.TMT1128 = Rs4226v2Items[522].GCZ;
                log.TMT1129 = Rs4226v2Items[523].GCZ;
                log.TMT1130 = Rs4226v2Items[524].GCZ;
                log.TMT1131 = Rs4226v2Items[525].GCZ;
                log.TMT1132 = Rs4226v2Items[526].GCZ;
                log.TMT1133 = Rs4226v2Items[527].GCZ;
                log.TMT1134 = Rs4226v2Items[528].GCZ;
                log.TMT1135 = Rs4226v2Items[529].GCZ;
                log.TMT1136 = Rs4226v2Items[530].GCZ;
                log.TMT1137 = Rs4226v2Items[531].GCZ;
                log.TMT1138 = Rs4226v2Items[532].GCZ;
                log.TMT1139 = Rs4226v2Items[533].GCZ;
                log.TMT1140 = Rs4226v2Items[534].GCZ;
                log.TMT1141 = Rs4226v2Items[535].GCZ;
                log.TMT1142 = Rs4226v2Items[536].GCZ;
                log.TMT1143 = Rs4226v2Items[537].GCZ;
                log.TMT1144 = Rs4226v2Items[538].GCZ;
                log.TMT1145 = Rs4226v2Items[539].GCZ;
                log.TMT1146 = Rs4226v2Items[540].GCZ;
                log.TMT1147 = Rs4226v2Items[541].GCZ;
                log.TMT1148 = Rs4226v2Items[542].GCZ;
                log.TMT1149 = Rs4226v2Items[543].GCZ;
                log.TMT1150 = Rs4226v2Items[544].GCZ;
                log.TMT0000 = Rs4226v2Items[545].GCZ;




                log.Time = DateTime.Now;
                _rs422log7v2Service.SaveAsync(log);

            }
        }
        else if (fsid == "3")
        {
            if (id == "0525")//C0 工作APIID 常规遥测1 C0
            {

                Rs4221v3Items = _rs4221v3Service.GetAll(new PetaPoco.Sql("select * from RS422APIDQ3"));//Rs4221v3 常规遥测1(快帧) C0

                //获取实时显示C0 
                var rs4221v3Item = Rs4221v3Items.Last();
                if (binDataString.Length < (rs4221v3Item.bitsLength + rs4221v3Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Rs4221v3Items)
                {




                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;


                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, a2);
                    if (item.SFGZ == true)//是否时关注
                    {
                        if (item.GZZ != gcz)//根据锁定值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 2;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)//根据上一次值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }

                    string cllx = $"{item.CLLX}";
                    var ysz10 = Convert.ToInt32(a1, 2);
                    string ysz10dec = "";
                    if (cllx == "28" || cllx == "27" || cllx == "24" || cllx == "30")
                    {
                        ysz10dec = ysz10.ToString();
                    }
                    else if (cllx == "21" || cllx == "31" || cllx == "29" || cllx == "211")
                    {
                        ysz10dec = $"{gcz}";

                    }
                    else
                    {
                        ysz10dec = ysz10.ToString();
                    }

                    item.YSZ10 = $"{ysz10dec}";

                    item.Time = DateTime.Now;
                }
                // 批量更新数据库
                _rs4221v3Service.Update(Rs4221v3Items);
                //存储历史LOG记录

                Rs422log1v3Entity log = new();
                log.APID_00C0 = Rs4221v3Items[0].GCZ;
                log.TB001 = Rs4221v3Items[1].GCZ;
                log.TB002 = Rs4221v3Items[2].GCZ;
                log.TB003 = Rs4221v3Items[3].GCZ;
                log.TB004 = Rs4221v3Items[4].GCZ;
                log.TB005 = Rs4221v3Items[5].GCZ;
                log.TB006 = Rs4221v3Items[6].GCZ;
                log.TB007 = Rs4221v3Items[7].GCZ;
                log.TB008 = Rs4221v3Items[8].GCZ;
                log.TMHEDTT1001 = Rs4221v3Items[9].GCZ;
                log.TMHEDTT1002 = Rs4221v3Items[10].GCZ;
                log.TMHEDTT1003 = Rs4221v3Items[11].GCZ;
                log.TMHEDTT1004 = Rs4221v3Items[12].GCZ;
                log.TMHEDTT1005 = Rs4221v3Items[13].GCZ;
                log.TMHEDTT1006 = Rs4221v3Items[14].GCZ;
                log.TMHEDTT1007 = Rs4221v3Items[15].GCZ;
                log.TMHEDTT1008 = Rs4221v3Items[16].GCZ;
                log.TMHEDTT1009 = Rs4221v3Items[17].GCZ;
                log.TMHEDTT1010 = Rs4221v3Items[18].GCZ;
                log.TMHEDTT1011 = Rs4221v3Items[19].GCZ;
                log.TMHEDTT1012 = Rs4221v3Items[20].GCZ;
                log.TMHEDTT1013 = Rs4221v3Items[21].GCZ;
                log.TMHEDTT1014 = Rs4221v3Items[22].GCZ;
                log.TMHEDTT1015 = Rs4221v3Items[23].GCZ;
                log.TMHEDTT1016 = Rs4221v3Items[24].GCZ;
                log.TMHEDTT1017 = Rs4221v3Items[25].GCZ;
                log.TMHEDTT1018 = Rs4221v3Items[26].GCZ;
                log.TMHEDTT1019 = Rs4221v3Items[27].GCZ;
                log.TMHEDTT1020 = Rs4221v3Items[28].GCZ;
                log.TMHEDTT1021 = Rs4221v3Items[29].GCZ;
                log.TMHEDTT1022 = Rs4221v3Items[30].GCZ;
                log.TMHEDTT1023 = Rs4221v3Items[31].GCZ;
                log.TMHEDTT1024 = Rs4221v3Items[32].GCZ;
                log.TMHEDTT1025 = Rs4221v3Items[33].GCZ;
                log.TMHEDTT1026 = Rs4221v3Items[34].GCZ;
                log.TMHEDTT1027 = Rs4221v3Items[35].GCZ;
                log.TMHEDTT1028 = Rs4221v3Items[36].GCZ;
                log.TMHEDTT1029 = Rs4221v3Items[37].GCZ;
                log.TMHEDTT1030 = Rs4221v3Items[38].GCZ;
                log.TMHEDTT1031 = Rs4221v3Items[39].GCZ;
                log.TMHEDTT1032 = Rs4221v3Items[40].GCZ;
                log.TMHEDTT1033 = Rs4221v3Items[41].GCZ;
                log.TMHEDTT1034 = Rs4221v3Items[42].GCZ;
                log.TMHEDTT1035 = Rs4221v3Items[43].GCZ;
                log.TMHEDTT1036 = Rs4221v3Items[44].GCZ;
                log.TMHEDTT1037 = Rs4221v3Items[45].GCZ;
                log.TMHEDTT1038 = Rs4221v3Items[46].GCZ;
                log.TMHEDTT1039 = Rs4221v3Items[47].GCZ;
                log.TMHEDTT1040 = Rs4221v3Items[48].GCZ;
                log.TMHEDTT1041 = Rs4221v3Items[49].GCZ;
                log.TMHEDTT1042 = Rs4221v3Items[50].GCZ;
                log.TMHEDTT1043 = Rs4221v3Items[51].GCZ;
                log.TMHEDTT1044 = Rs4221v3Items[52].GCZ;
                log.TMHEDTT1045 = Rs4221v3Items[53].GCZ;
                log.TMHEDTT1046 = Rs4221v3Items[54].GCZ;
                log.TMHEDTT1047 = Rs4221v3Items[55].GCZ;
                log.TMHEDTT1048 = Rs4221v3Items[56].GCZ;

                log.APID_00C0DEC = Rs4221v3Items[0].YSZ10;
                log.TB001DEC = Rs4221v3Items[1].YSZ10;
                log.TB002DEC = Rs4221v3Items[2].YSZ10;
                log.TB003DEC = Rs4221v3Items[3].YSZ10;
                log.TB004DEC = Rs4221v3Items[4].YSZ10;
                log.TB005DEC = Rs4221v3Items[5].YSZ10;
                log.TB006DEC = Rs4221v3Items[6].YSZ10;
                log.TB007DEC = Rs4221v3Items[7].YSZ10;
                log.TB008DEC = Rs4221v3Items[8].YSZ10;
                log.TMHEDTT1001DEC = Rs4221v3Items[9].YSZ10;
                log.TMHEDTT1002DEC = Rs4221v3Items[10].YSZ10;
                log.TMHEDTT1003DEC = Rs4221v3Items[11].YSZ10;
                log.TMHEDTT1004DEC = Rs4221v3Items[12].YSZ10;
                log.TMHEDTT1005DEC = Rs4221v3Items[13].YSZ10;
                log.TMHEDTT1006DEC = Rs4221v3Items[14].YSZ10;
                log.TMHEDTT1007DEC = Rs4221v3Items[15].YSZ10;
                log.TMHEDTT1008DEC = Rs4221v3Items[16].YSZ10;
                log.TMHEDTT1009DEC = Rs4221v3Items[17].YSZ10;
                log.TMHEDTT1010DEC = Rs4221v3Items[18].YSZ10;
                log.TMHEDTT1011DEC = Rs4221v3Items[19].YSZ10;
                log.TMHEDTT1012DEC = Rs4221v3Items[20].YSZ10;
                log.TMHEDTT1013DEC = Rs4221v3Items[21].YSZ10;
                log.TMHEDTT1014DEC = Rs4221v3Items[22].YSZ10;
                log.TMHEDTT1015DEC = Rs4221v3Items[23].YSZ10;
                log.TMHEDTT1016DEC = Rs4221v3Items[24].YSZ10;
                log.TMHEDTT1017DEC = Rs4221v3Items[25].YSZ10;
                log.TMHEDTT1018DEC = Rs4221v3Items[26].YSZ10;
                log.TMHEDTT1019DEC = Rs4221v3Items[27].YSZ10;
                log.TMHEDTT1020DEC = Rs4221v3Items[28].YSZ10;
                log.TMHEDTT1021DEC = Rs4221v3Items[29].YSZ10;
                log.TMHEDTT1022DEC = Rs4221v3Items[30].YSZ10;
                log.TMHEDTT1023DEC = Rs4221v3Items[31].YSZ10;
                log.TMHEDTT1024DEC = Rs4221v3Items[32].YSZ10;
                log.TMHEDTT1025DEC = Rs4221v3Items[33].YSZ10;
                log.TMHEDTT1026DEC = Rs4221v3Items[34].YSZ10;
                log.TMHEDTT1027DEC = Rs4221v3Items[35].YSZ10;
                log.TMHEDTT1028DEC = Rs4221v3Items[36].YSZ10;
                log.TMHEDTT1029DEC = Rs4221v3Items[37].YSZ10;
                log.TMHEDTT1030DEC = Rs4221v3Items[38].YSZ10;
                log.TMHEDTT1031DEC = Rs4221v3Items[39].YSZ10;
                log.TMHEDTT1032DEC = Rs4221v3Items[40].YSZ10;
                log.TMHEDTT1033DEC = Rs4221v3Items[41].YSZ10;
                log.TMHEDTT1034DEC = Rs4221v3Items[42].YSZ10;
                log.TMHEDTT1035DEC = Rs4221v3Items[43].YSZ10;
                log.TMHEDTT1036DEC = Rs4221v3Items[44].YSZ10;
                log.TMHEDTT1037DEC = Rs4221v3Items[45].YSZ10;
                log.TMHEDTT1038DEC = Rs4221v3Items[46].YSZ10;
                log.TMHEDTT1039DEC = Rs4221v3Items[47].YSZ10;
                log.TMHEDTT1040DEC = Rs4221v3Items[48].YSZ10;
                log.TMHEDTT1041DEC = Rs4221v3Items[49].YSZ10;
                log.TMHEDTT1042DEC = Rs4221v3Items[50].YSZ10;
                log.TMHEDTT1043DEC = Rs4221v3Items[51].YSZ10;
                log.TMHEDTT1044DEC = Rs4221v3Items[52].YSZ10;
                log.TMHEDTT1045DEC = Rs4221v3Items[53].YSZ10;
                log.TMHEDTT1046DEC = Rs4221v3Items[54].YSZ10;
                log.TMHEDTT1047DEC = Rs4221v3Items[55].YSZ10;
                log.TMHEDTT1048DEC = Rs4221v3Items[56].YSZ10;


                log.Time = DateTime.Now;
                _rs422log1v3Service.SaveAsync(log);
            }

            else if (id == "0526")//C1 工作APIID 常规遥测2 C1
            {

                Rs4222v3Items = _rs4222v3Service.GetAll(new PetaPoco.Sql("select * from RS422APIDS3"));//Rs4222v1 常规遥测2(慢帧) C1
                //获取实时显示C1 
                var rs4222v3Item = Rs4222v3Items.Last();

                if (binDataString.Length < (rs4222v3Item.bitsLength + rs4222v3Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Rs4222v3Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;


                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, a2);
                    if (item.SFGZ == true)//是否时关注
                    {
                        if (item.GZZ != gcz)//根据锁定值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 2;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)//根据上一次值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }

                    string cllx = $"{item.CLLX}";
                    var ysz10 = Convert.ToInt32(a1, 2);
                    string ysz10dec = "";
                    if (cllx == "28" || cllx == "27" || cllx == "24" || cllx == "30")
                    {
                        ysz10dec = ysz10.ToString();
                    }
                    else if (cllx == "21" || cllx == "31" || cllx == "29" || cllx == "211")
                    {
                        ysz10dec = $"{gcz}";

                    }
                    else
                    {
                        ysz10dec = ysz10.ToString();
                    }

                    item.YSZ10 = $"{ysz10dec}";

                    item.Time = DateTime.Now;

                }
                // 批量更新数据库
                _rs4222v3Service.Update(Rs4222v3Items);
                //存储历史LOG记录

                Rs422log2v3Entity log = new();

                log.APID_00C1 = Rs4222v3Items[0].GCZ;
                log.TB001 = Rs4222v3Items[1].GCZ;
                log.TB002 = Rs4222v3Items[2].GCZ;
                log.TB003 = Rs4222v3Items[3].GCZ;
                log.TB004 = Rs4222v3Items[4].GCZ;
                log.TB005 = Rs4222v3Items[5].GCZ;
                log.TB006 = Rs4222v3Items[6].GCZ;
                log.TB007 = Rs4222v3Items[7].GCZ;
                log.TB008 = Rs4222v3Items[8].GCZ;
                log.TMHEDTT2001 = Rs4222v3Items[9].GCZ;
                log.TMHEDTT2002 = Rs4222v3Items[10].GCZ;
                log.TMHEDTT2003 = Rs4222v3Items[11].GCZ;
                log.TMHEDTT2004 = Rs4222v3Items[12].GCZ;
                log.TMHEDTT2005 = Rs4222v3Items[13].GCZ;
                log.TMHEDTT2006 = Rs4222v3Items[14].GCZ;
                log.TMHEDTT2007 = Rs4222v3Items[15].GCZ;
                log.TMHEDTT2008 = Rs4222v3Items[16].GCZ;
                log.TMHEDTT2009 = Rs4222v3Items[17].GCZ;
                log.TMHEDTT2010 = Rs4222v3Items[18].GCZ;
                log.TMHEDTT2011 = Rs4222v3Items[19].GCZ;
                log.TMHEDTT2012 = Rs4222v3Items[20].GCZ;
                log.TMHEDTT2013 = Rs4222v3Items[21].GCZ;
                log.TMHEDTT2014 = Rs4222v3Items[22].GCZ;
                log.TMHEDTT2015 = Rs4222v3Items[23].GCZ;
                log.TMHEDTT2016 = Rs4222v3Items[24].GCZ;
                log.TMHEDTT2017 = Rs4222v3Items[25].GCZ;
                log.TMHEDTT2018 = Rs4222v3Items[26].GCZ;
                log.TMHEDTT2019 = Rs4222v3Items[27].GCZ;
                log.TMHEDTT2020 = Rs4222v3Items[28].GCZ;
                log.TMHEDTT2021 = Rs4222v3Items[29].GCZ;
                log.TMHEDTT2022 = Rs4222v3Items[30].GCZ;
                log.TMHEDTT2023 = Rs4222v3Items[31].GCZ;
                log.TMHEDTT2024 = Rs4222v3Items[32].GCZ;
                log.TMHEDTT2025 = Rs4222v3Items[33].GCZ;
                log.TMHEDTT2026 = Rs4222v3Items[34].GCZ;
                log.TMHEDTT2027 = Rs4222v3Items[35].GCZ;
                log.TMHEDTT2028 = Rs4222v3Items[36].GCZ;
                log.TMHEDTT2029 = Rs4222v3Items[37].GCZ;
                log.TMHEDTT2030 = Rs4222v3Items[38].GCZ;
                log.TMHEDTT2031 = Rs4222v3Items[39].GCZ;
                log.TMHEDTT2032 = Rs4222v3Items[40].GCZ;
                log.TMHEDTT2033 = Rs4222v3Items[41].GCZ;
                log.TMHEDTT2034 = Rs4222v3Items[42].GCZ;
                log.TMHEDTT2035 = Rs4222v3Items[43].GCZ;
                log.TMHEDTT2036 = Rs4222v3Items[44].GCZ;
                log.TMHEDTT2037 = Rs4222v3Items[45].GCZ;
                log.TMHEDTT2038 = Rs4222v3Items[46].GCZ;
                log.TMHEDTT2039 = Rs4222v3Items[47].GCZ;
                log.TMHEDTT2040 = Rs4222v3Items[48].GCZ;
                log.TMHEDTT2041 = Rs4222v3Items[49].GCZ;
                log.TMHEDTT2042 = Rs4222v3Items[50].GCZ;
                log.TMHEDTT2043 = Rs4222v3Items[51].GCZ;
                log.TMHEDTT2044 = Rs4222v3Items[52].GCZ;
                log.TMHEDTT2045 = Rs4222v3Items[53].GCZ;
                log.TMHEDTT2046 = Rs4222v3Items[54].GCZ;
                log.TMHEDTT2047 = Rs4222v3Items[55].GCZ;
                log.TMHEDTT2048 = Rs4222v3Items[56].GCZ;
                log.TMHEDTT2049 = Rs4222v3Items[57].GCZ;
                log.TMHEDTT2050 = Rs4222v3Items[58].GCZ;
                log.TMHEDTT2051 = Rs4222v3Items[59].GCZ;
                log.TMHEDTT2052 = Rs4222v3Items[60].GCZ;
                log.TMHEDTT2053 = Rs4222v3Items[61].GCZ;
                log.TMHEDTT2054 = Rs4222v3Items[62].GCZ;
                log.TMHEDTT2055 = Rs4222v3Items[63].GCZ;
                log.TMHEDTT2056 = Rs4222v3Items[64].GCZ;
                log.TMHEDTT2057 = Rs4222v3Items[65].GCZ;
                log.TMHEDTT2058 = Rs4222v3Items[66].GCZ;
                log.TMHEDTT2059 = Rs4222v3Items[67].GCZ;
                log.TMHEDTT2060 = Rs4222v3Items[68].GCZ;
                log.TMHEDTT2061 = Rs4222v3Items[69].GCZ;
                log.TMHEDTT2062 = Rs4222v3Items[70].GCZ;
                log.TMHEDTT2063 = Rs4222v3Items[71].GCZ;
                log.TMHEDTT2064 = Rs4222v3Items[72].GCZ;
                log.TMHEDTT2065 = Rs4222v3Items[73].GCZ;
                log.TMHEDTT2066 = Rs4222v3Items[74].GCZ;
                log.TMHEDTT2067 = Rs4222v3Items[75].GCZ;
                log.TMHEDTT2068 = Rs4222v3Items[76].GCZ;
                log.TMHEDTT2069 = Rs4222v3Items[77].GCZ;
                log.TMHEDTT2070 = Rs4222v3Items[78].GCZ;
                log.TMHEDTT2071 = Rs4222v3Items[79].GCZ;
                log.TMHEDTT2072 = Rs4222v3Items[80].GCZ;
                log.TMHEDTT2073 = Rs4222v3Items[81].GCZ;
                log.TMHEDTT2074 = Rs4222v3Items[82].GCZ;
                log.TMHEDTT2075 = Rs4222v3Items[83].GCZ;
                log.TMHEDTT2076 = Rs4222v3Items[84].GCZ;
                log.TMHEDTT2077 = Rs4222v3Items[85].GCZ;
                log.TMHEDTT2078 = Rs4222v3Items[86].GCZ;
                log.TMHEDTT2079 = Rs4222v3Items[87].GCZ;
                log.TMHEDTT2080 = Rs4222v3Items[88].GCZ;
                log.TMHEDTT2081 = Rs4222v3Items[89].GCZ;
                log.TMHEDTT2082 = Rs4222v3Items[90].GCZ;
                log.TMHEDTT2083 = Rs4222v3Items[91].GCZ;
                log.TMHEDTT2084 = Rs4222v3Items[92].GCZ;
                log.TMHEDTT2085 = Rs4222v3Items[93].GCZ;
                log.TMHEDTT2086 = Rs4222v3Items[94].GCZ;
                log.TMHEDTT2087 = Rs4222v3Items[95].GCZ;
                log.TMHEDTT2088 = Rs4222v3Items[96].GCZ;

                log.APID_00C1DEC = Rs4222v3Items[0].YSZ10;
                log.TB001DEC = Rs4222v3Items[1].YSZ10;
                log.TB002DEC = Rs4222v3Items[2].YSZ10;
                log.TB003DEC = Rs4222v3Items[3].YSZ10;
                log.TB004DEC = Rs4222v3Items[4].YSZ10;
                log.TB005DEC = Rs4222v3Items[5].YSZ10;
                log.TB006DEC = Rs4222v3Items[6].YSZ10;
                log.TB007DEC = Rs4222v3Items[7].YSZ10;
                log.TB008DEC = Rs4222v3Items[8].YSZ10;
                log.TMHEDTT2001DEC = Rs4222v3Items[9].YSZ10;
                log.TMHEDTT2002DEC = Rs4222v3Items[10].YSZ10;
                log.TMHEDTT2003DEC = Rs4222v3Items[11].YSZ10;
                log.TMHEDTT2004DEC = Rs4222v3Items[12].YSZ10;
                log.TMHEDTT2005DEC = Rs4222v3Items[13].YSZ10;
                log.TMHEDTT2006DEC = Rs4222v3Items[14].YSZ10;
                log.TMHEDTT2007DEC = Rs4222v3Items[15].YSZ10;
                log.TMHEDTT2008DEC = Rs4222v3Items[16].YSZ10;
                log.TMHEDTT2009DEC = Rs4222v3Items[17].YSZ10;
                log.TMHEDTT2010DEC = Rs4222v3Items[18].YSZ10;
                log.TMHEDTT2011DEC = Rs4222v3Items[19].YSZ10;
                log.TMHEDTT2012DEC = Rs4222v3Items[20].YSZ10;
                log.TMHEDTT2013DEC = Rs4222v3Items[21].YSZ10;
                log.TMHEDTT2014DEC = Rs4222v3Items[22].YSZ10;
                log.TMHEDTT2015DEC = Rs4222v3Items[23].YSZ10;
                log.TMHEDTT2016DEC = Rs4222v3Items[24].YSZ10;
                log.TMHEDTT2017DEC = Rs4222v3Items[25].YSZ10;
                log.TMHEDTT2018DEC = Rs4222v3Items[26].YSZ10;
                log.TMHEDTT2019DEC = Rs4222v3Items[27].YSZ10;
                log.TMHEDTT2020DEC = Rs4222v3Items[28].YSZ10;
                log.TMHEDTT2021DEC = Rs4222v3Items[29].YSZ10;
                log.TMHEDTT2022DEC = Rs4222v3Items[30].YSZ10;
                log.TMHEDTT2023DEC = Rs4222v3Items[31].YSZ10;
                log.TMHEDTT2024DEC = Rs4222v3Items[32].YSZ10;
                log.TMHEDTT2025DEC = Rs4222v3Items[33].YSZ10;
                log.TMHEDTT2026DEC = Rs4222v3Items[34].YSZ10;
                log.TMHEDTT2027DEC = Rs4222v3Items[35].YSZ10;
                log.TMHEDTT2028DEC = Rs4222v3Items[36].YSZ10;
                log.TMHEDTT2029DEC = Rs4222v3Items[37].YSZ10;
                log.TMHEDTT2030DEC = Rs4222v3Items[38].YSZ10;
                log.TMHEDTT2031DEC = Rs4222v3Items[39].YSZ10;
                log.TMHEDTT2032DEC = Rs4222v3Items[40].YSZ10;
                log.TMHEDTT2033DEC = Rs4222v3Items[41].YSZ10;
                log.TMHEDTT2034DEC = Rs4222v3Items[42].YSZ10;
                log.TMHEDTT2035DEC = Rs4222v3Items[43].YSZ10;
                log.TMHEDTT2036DEC = Rs4222v3Items[44].YSZ10;
                log.TMHEDTT2037DEC = Rs4222v3Items[45].YSZ10;
                log.TMHEDTT2038DEC = Rs4222v3Items[46].YSZ10;
                log.TMHEDTT2039DEC = Rs4222v3Items[47].YSZ10;
                log.TMHEDTT2040DEC = Rs4222v3Items[48].YSZ10;
                log.TMHEDTT2041DEC = Rs4222v3Items[49].YSZ10;
                log.TMHEDTT2042DEC = Rs4222v3Items[50].YSZ10;
                log.TMHEDTT2043DEC = Rs4222v3Items[51].YSZ10;
                log.TMHEDTT2044DEC = Rs4222v3Items[52].YSZ10;
                log.TMHEDTT2045DEC = Rs4222v3Items[53].YSZ10;
                log.TMHEDTT2046DEC = Rs4222v3Items[54].YSZ10;
                log.TMHEDTT2047DEC = Rs4222v3Items[55].YSZ10;
                log.TMHEDTT2048DEC = Rs4222v3Items[56].YSZ10;
                log.TMHEDTT2049DEC = Rs4222v3Items[57].YSZ10;
                log.TMHEDTT2050DEC = Rs4222v3Items[58].YSZ10;
                log.TMHEDTT2051DEC = Rs4222v3Items[59].YSZ10;
                log.TMHEDTT2052DEC = Rs4222v3Items[60].YSZ10;
                log.TMHEDTT2053DEC = Rs4222v3Items[61].YSZ10;
                log.TMHEDTT2054DEC = Rs4222v3Items[62].YSZ10;
                log.TMHEDTT2055DEC = Rs4222v3Items[63].YSZ10;
                log.TMHEDTT2056DEC = Rs4222v3Items[64].YSZ10;
                log.TMHEDTT2057DEC = Rs4222v3Items[65].YSZ10;
                log.TMHEDTT2058DEC = Rs4222v3Items[66].YSZ10;
                log.TMHEDTT2059DEC = Rs4222v3Items[67].YSZ10;
                log.TMHEDTT2060DEC = Rs4222v3Items[68].YSZ10;
                log.TMHEDTT2061DEC = Rs4222v3Items[69].YSZ10;
                log.TMHEDTT2062DEC = Rs4222v3Items[70].YSZ10;
                log.TMHEDTT2063DEC = Rs4222v3Items[71].YSZ10;
                log.TMHEDTT2064DEC = Rs4222v3Items[72].YSZ10;
                log.TMHEDTT2065DEC = Rs4222v3Items[73].YSZ10;
                log.TMHEDTT2066DEC = Rs4222v3Items[74].YSZ10;
                log.TMHEDTT2067DEC = Rs4222v3Items[75].YSZ10;
                log.TMHEDTT2068DEC = Rs4222v3Items[76].YSZ10;
                log.TMHEDTT2069DEC = Rs4222v3Items[77].YSZ10;
                log.TMHEDTT2070DEC = Rs4222v3Items[78].YSZ10;
                log.TMHEDTT2071DEC = Rs4222v3Items[79].YSZ10;
                log.TMHEDTT2072DEC = Rs4222v3Items[80].YSZ10;
                log.TMHEDTT2073DEC = Rs4222v3Items[81].YSZ10;
                log.TMHEDTT2074DEC = Rs4222v3Items[82].YSZ10;
                log.TMHEDTT2075DEC = Rs4222v3Items[83].YSZ10;
                log.TMHEDTT2076DEC = Rs4222v3Items[84].YSZ10;
                log.TMHEDTT2077DEC = Rs4222v3Items[85].YSZ10;
                log.TMHEDTT2078DEC = Rs4222v3Items[86].YSZ10;
                log.TMHEDTT2079DEC = Rs4222v3Items[87].YSZ10;
                log.TMHEDTT2080DEC = Rs4222v3Items[88].YSZ10;
                log.TMHEDTT2081DEC = Rs4222v3Items[89].YSZ10;
                log.TMHEDTT2082DEC = Rs4222v3Items[90].YSZ10;
                log.TMHEDTT2083DEC = Rs4222v3Items[91].YSZ10;
                log.TMHEDTT2084DEC = Rs4222v3Items[92].YSZ10;
                log.TMHEDTT2085DEC = Rs4222v3Items[93].YSZ10;
                log.TMHEDTT2086DEC = Rs4222v3Items[94].YSZ10;
                log.TMHEDTT2087DEC = Rs4222v3Items[95].YSZ10;
                log.TMHEDTT2088DEC = Rs4222v3Items[96].YSZ10;



                log.Time = DateTime.Now;
                _rs422log2v3Service.SaveAsync(log);

            }

            else if (id == "0521")//C8 工作APIID 查询包1 C8
            {


                Rs4224v3Items = _rs4224v3Service.GetAll(new PetaPoco.Sql("select * from RS422APIDX1V3"));//Rs4224v3 查询包1 C8
                //获取实时显示C8 
                var rs4224v3Item = Rs4224v3Items.Last();

                if (binDataString.Length < (rs4224v3Item.bitsLength + rs4224v3Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Rs4224v3Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;


                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, a2);
                    if (item.SFGZ == true)//是否时关注
                    {
                        if (item.GZZ != gcz)//根据锁定值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 2;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)//根据上一次值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }

                    string cllx = $"{item.CLLX}";
                    var ysz10 = Convert.ToInt32(a1, 2);
                    string ysz10dec = "";
                    if (cllx == "28" || cllx == "27" || cllx == "24" || cllx == "30")
                    {
                        ysz10dec = ysz10.ToString();
                    }
                    else if (cllx == "21" || cllx == "31" || cllx == "29" || cllx == "211")
                    {
                        ysz10dec = $"{gcz}";

                    }
                    else
                    {
                        ysz10dec = ysz10.ToString();
                    }

                    item.YSZ10 = $"{ysz10dec}";

                    item.Time = DateTime.Now;

                }
                // 批量更新数据库
                _rs4224v3Service.Update(Rs4224v3Items);
                //存储历史LOG记录

                Rs422log4v3Entity log = new();
                log.APID_00C8 = Rs4224v3Items[0].GCZ;
                log.TB001 = Rs4224v3Items[1].GCZ;
                log.TB002 = Rs4224v3Items[2].GCZ;
                log.TB003 = Rs4224v3Items[3].GCZ;
                log.TB004 = Rs4224v3Items[4].GCZ;
                log.TB005 = Rs4224v3Items[5].GCZ;
                log.TB006 = Rs4224v3Items[6].GCZ;
                log.TB007 = Rs4224v3Items[7].GCZ;
                log.TB008 = Rs4224v3Items[8].GCZ;
                log.TCT501 = Rs4224v3Items[9].GCZ;
                log.TCT502 = Rs4224v3Items[10].GCZ;
                log.TCT503 = Rs4224v3Items[11].GCZ;
                log.TCT504 = Rs4224v3Items[12].GCZ;
                log.TCT505 = Rs4224v3Items[13].GCZ;
                log.TCT506 = Rs4224v3Items[14].GCZ;
                log.TCT507 = Rs4224v3Items[15].GCZ;
                log.TCT508 = Rs4224v3Items[16].GCZ;
                log.TCT509 = Rs4224v3Items[17].GCZ;
                log.TCT510 = Rs4224v3Items[18].GCZ;
                log.TCT511 = Rs4224v3Items[19].GCZ;
                log.TCT512 = Rs4224v3Items[20].GCZ;
                log.TCT513 = Rs4224v3Items[21].GCZ;
                log.TCT514 = Rs4224v3Items[22].GCZ;
                log.TCT515 = Rs4224v3Items[23].GCZ;
                log.TCT516 = Rs4224v3Items[24].GCZ;
                log.TCT517 = Rs4224v3Items[25].GCZ;
                log.TCT518 = Rs4224v3Items[26].GCZ;
                log.TCT519 = Rs4224v3Items[27].GCZ;
                log.TCT520 = Rs4224v3Items[28].GCZ;
                log.TCT521 = Rs4224v3Items[29].GCZ;
                log.TCT522 = Rs4224v3Items[30].GCZ;
                log.TCT523 = Rs4224v3Items[31].GCZ;
                log.TCT524 = Rs4224v3Items[32].GCZ;
                log.TCT525 = Rs4224v3Items[33].GCZ;
                log.TCT526 = Rs4224v3Items[34].GCZ;
                log.TCT527 = Rs4224v3Items[35].GCZ;
                log.TCT528 = Rs4224v3Items[36].GCZ;
                log.TCT529 = Rs4224v3Items[37].GCZ;
                log.TCT530 = Rs4224v3Items[38].GCZ;
                log.TCT531 = Rs4224v3Items[39].GCZ;
                log.TCT532 = Rs4224v3Items[40].GCZ;
                log.TCT533 = Rs4224v3Items[41].GCZ;
                log.TCT534 = Rs4224v3Items[42].GCZ;
                log.TCT535 = Rs4224v3Items[43].GCZ;
                log.TCT536 = Rs4224v3Items[44].GCZ;
                log.TCT537 = Rs4224v3Items[45].GCZ;
                log.TCT538 = Rs4224v3Items[46].GCZ;
                log.TCT539 = Rs4224v3Items[47].GCZ;
                log.TCT540 = Rs4224v3Items[48].GCZ;
                log.TCT541 = Rs4224v3Items[49].GCZ;
                log.TCT542 = Rs4224v3Items[50].GCZ;
                log.TCT543 = Rs4224v3Items[51].GCZ;
                log.TCT544 = Rs4224v3Items[52].GCZ;
                log.TCT545 = Rs4224v3Items[53].GCZ;
                log.TCT546 = Rs4224v3Items[54].GCZ;
                log.TCT547 = Rs4224v3Items[55].GCZ;
                log.TCT548 = Rs4224v3Items[56].GCZ;
                log.TCT549 = Rs4224v3Items[57].GCZ;
                log.TCT550 = Rs4224v3Items[58].GCZ;
                log.TCT551 = Rs4224v3Items[59].GCZ;
                log.TCT552 = Rs4224v3Items[60].GCZ;
                log.TCT553 = Rs4224v3Items[61].GCZ;
                log.TCT554 = Rs4224v3Items[62].GCZ;
                log.TCT555 = Rs4224v3Items[63].GCZ;
                log.TCT556 = Rs4224v3Items[64].GCZ;
                log.TCT557 = Rs4224v3Items[65].GCZ;
                log.TCT558 = Rs4224v3Items[66].GCZ;
                log.TCT559 = Rs4224v3Items[67].GCZ;
                log.TCT560 = Rs4224v3Items[68].GCZ;
                log.TCT561 = Rs4224v3Items[69].GCZ;
                log.TCT562 = Rs4224v3Items[70].GCZ;
                log.TCT563 = Rs4224v3Items[71].GCZ;
                log.TCT564 = Rs4224v3Items[72].GCZ;
                log.TCT565 = Rs4224v3Items[73].GCZ;
                log.TCT566 = Rs4224v3Items[74].GCZ;
                log.TCT567 = Rs4224v3Items[75].GCZ;
                log.TCT568 = Rs4224v3Items[76].GCZ;
                log.TCT569 = Rs4224v3Items[77].GCZ;
                log.TCT570 = Rs4224v3Items[78].GCZ;
                log.TCT571 = Rs4224v3Items[79].GCZ;
                log.TCT572 = Rs4224v3Items[80].GCZ;
                log.TCT573 = Rs4224v3Items[81].GCZ;
                log.TCT574 = Rs4224v3Items[82].GCZ;
                log.TCT575 = Rs4224v3Items[83].GCZ;
                log.TCT576 = Rs4224v3Items[84].GCZ;
                log.TCT577 = Rs4224v3Items[85].GCZ;
                log.TCT578 = Rs4224v3Items[86].GCZ;
                log.TCT579 = Rs4224v3Items[87].GCZ;
                log.TCT580 = Rs4224v3Items[88].GCZ;
                log.TCT581 = Rs4224v3Items[89].GCZ;
                log.TCT582 = Rs4224v3Items[90].GCZ;
                log.TCT583 = Rs4224v3Items[91].GCZ;
                log.TCT584 = Rs4224v3Items[92].GCZ;
                log.TCT585 = Rs4224v3Items[93].GCZ;
                log.TCT586 = Rs4224v3Items[94].GCZ;
                log.TCT587 = Rs4224v3Items[95].GCZ;
                log.TCT588 = Rs4224v3Items[96].GCZ;
                log.TCT589 = Rs4224v3Items[97].GCZ;
                log.TCT590 = Rs4224v3Items[98].GCZ;
                log.TCT591 = Rs4224v3Items[99].GCZ;
                log.TCT592 = Rs4224v3Items[100].GCZ;
                log.TCT593 = Rs4224v3Items[101].GCZ;
                log.TCT594 = Rs4224v3Items[102].GCZ;
                log.TCT595 = Rs4224v3Items[103].GCZ;
                log.TCT596 = Rs4224v3Items[104].GCZ;
                log.TCT597 = Rs4224v3Items[105].GCZ;
                log.TCT598 = Rs4224v3Items[106].GCZ;
                log.TCT599 = Rs4224v3Items[107].GCZ;
                log.TCT600 = Rs4224v3Items[108].GCZ;
                log.TCT601 = Rs4224v3Items[109].GCZ;
                log.TCT602 = Rs4224v3Items[110].GCZ;
                log.TCT603 = Rs4224v3Items[111].GCZ;
                log.TCT604 = Rs4224v3Items[112].GCZ;
                log.TCT605 = Rs4224v3Items[113].GCZ;
                log.TCT606 = Rs4224v3Items[114].GCZ;



                log.Time = DateTime.Now;
                _rs422log4v3Service.SaveAsync(log);

            }

            else if (id == "0522")//C8 工作APIID 查询包1 C8
            {


                Rs4225v3Items = _rs4225v3Service.GetAll(new PetaPoco.Sql("select * from RS422APIDX3V3"));//Rs4224v3 查询包1 C8
                //获取实时显示C8 
                var rs4225v3Item = Rs4225v3Items.Last();

                if (binDataString.Length < (rs4225v3Item.bitsLength + rs4225v3Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Rs4225v3Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;


                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, a2);
                    if (item.SFGZ == true)//是否时关注
                    {
                        if (item.GZZ != gcz)//根据锁定值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 2;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)//根据上一次值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }

                    string cllx = $"{item.CLLX}";
                    var ysz10 = Convert.ToInt32(a1, 2);
                    string ysz10dec = "";
                    if (cllx == "28" || cllx == "27" || cllx == "24" || cllx == "30")
                    {
                        ysz10dec = ysz10.ToString();
                    }
                    else if (cllx == "21" || cllx == "31" || cllx == "29" || cllx == "211")
                    {
                        ysz10dec = $"{gcz}";

                    }
                    else
                    {
                        ysz10dec = ysz10.ToString();
                    }



                    item.Time = DateTime.Now;

                }
                // 批量更新数据库
                _rs4225v3Service.Update(Rs4225v3Items);
                //存储历史LOG记录

                Rs422log5v3Entity log = new();
                log.APID_00CC = Rs4225v3Items[0].GCZ;
                log.TB001 = Rs4225v3Items[1].GCZ;
                log.TB002 = Rs4225v3Items[2].GCZ;
                log.TB003 = Rs4225v3Items[3].GCZ;
                log.TB004 = Rs4225v3Items[4].GCZ;
                log.TB005 = Rs4225v3Items[5].GCZ;
                log.TB006 = Rs4225v3Items[6].GCZ;
                log.TB007 = Rs4225v3Items[7].GCZ;
                log.TB008 = Rs4225v3Items[8].GCZ;
                log.TCT606 = Rs4225v3Items[9].GCZ;
                log.TCT607 = Rs4225v3Items[10].GCZ;
                log.TCT608 = Rs4225v3Items[11].GCZ;
                log.TCT609 = Rs4225v3Items[12].GCZ;
                log.TCT610 = Rs4225v3Items[13].GCZ;
                log.TCT611 = Rs4225v3Items[14].GCZ;
                log.TCT612 = Rs4225v3Items[15].GCZ;
                log.TCT613 = Rs4225v3Items[16].GCZ;
                log.TCT614 = Rs4225v3Items[17].GCZ;
                log.TCT615 = Rs4225v3Items[18].GCZ;
                log.TCT616 = Rs4225v3Items[19].GCZ;
                log.TCT617 = Rs4225v3Items[20].GCZ;
                log.TCT618 = Rs4225v3Items[21].GCZ;
                log.TCT619 = Rs4225v3Items[22].GCZ;
                log.TCT620 = Rs4225v3Items[23].GCZ;
                log.TCT621 = Rs4225v3Items[24].GCZ;
                log.TCT622 = Rs4225v3Items[25].GCZ;
                log.TCT623 = Rs4225v3Items[26].GCZ;
                log.TCT624 = Rs4225v3Items[27].GCZ;
                log.TCT625 = Rs4225v3Items[28].GCZ;
                log.TCT626 = Rs4225v3Items[29].GCZ;
                log.TCT627 = Rs4225v3Items[30].GCZ;
                log.TCT628 = Rs4225v3Items[31].GCZ;
                log.TCT629 = Rs4225v3Items[32].GCZ;
                log.TCT630 = Rs4225v3Items[33].GCZ;
                log.TCT631 = Rs4225v3Items[34].GCZ;
                log.TCT632 = Rs4225v3Items[35].GCZ;
                log.TCT633 = Rs4225v3Items[36].GCZ;
                log.TCT634 = Rs4225v3Items[37].GCZ;
                log.TCT635 = Rs4225v3Items[38].GCZ;
                log.TCT636 = Rs4225v3Items[39].GCZ;
                log.TCT637 = Rs4225v3Items[40].GCZ;
                log.TCT638 = Rs4225v3Items[41].GCZ;
                log.TCT639 = Rs4225v3Items[42].GCZ;
                log.TCT640 = Rs4225v3Items[43].GCZ;
                log.TCT641 = Rs4225v3Items[44].GCZ;
                log.TCT642 = Rs4225v3Items[45].GCZ;
                log.TCT643 = Rs4225v3Items[46].GCZ;





                log.Time = DateTime.Now;
                _rs422log5v3Service.SaveAsync(log);

            }



















        }
        else if (fsid == "4")
        {
            if (id == "0525")//C0 工作APIID 常规遥测1 C0
            {

                Rs4221v4Items = _rs4221v4Service.GetAll(new PetaPoco.Sql("select * from RS422APIDQ4"));//Rs4221v4 常规遥测1(快帧) C0

                //获取实时显示C0 
                var rs4221v4Item = Rs4221v4Items.Last();
                if (binDataString.Length < (rs4221v4Item.bitsLength + rs4221v4Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Rs4221v4Items)
                {




                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;


                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, a2);
                    if (item.SFGZ == true)//是否时关注
                    {
                        if (item.GZZ != gcz)//根据锁定值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 2;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)//根据上一次值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }

                    string cllx = $"{item.CLLX}";
                    var ysz10 = Convert.ToInt32(a1, 2);
                    string ysz10dec = "";
                    if (cllx == "28" || cllx == "27" || cllx == "24" || cllx == "30")
                    {
                        ysz10dec = ysz10.ToString();
                    }
                    else if (cllx == "21" || cllx == "31" || cllx == "29" || cllx == "211")
                    {
                        ysz10dec = $"{gcz}";

                    }
                    else
                    {
                        ysz10dec = ysz10.ToString();
                    }

                    item.YSZ10 = $"{ysz10dec}";

                    item.Time = DateTime.Now;
                }
                // 批量更新数据库
                _rs4221v4Service.Update(Rs4221v4Items);
                //存储历史LOG记录

                Rs422log1v4Entity log = new();

                log.APID_00C0 = Rs4221v4Items[0].GCZ;
                log.TB001 = Rs4221v4Items[1].GCZ;
                log.TB002 = Rs4221v4Items[2].GCZ;
                log.TB003 = Rs4221v4Items[3].GCZ;
                log.TB004 = Rs4221v4Items[4].GCZ;
                log.TB005 = Rs4221v4Items[5].GCZ;
                log.TB006 = Rs4221v4Items[6].GCZ;
                log.TB007 = Rs4221v4Items[7].GCZ;
                log.TB008 = Rs4221v4Items[8].GCZ;
                log.TMT001 = Rs4221v4Items[9].GCZ;
                log.TMT002 = Rs4221v4Items[10].GCZ;
                log.TMT003 = Rs4221v4Items[11].GCZ;
                log.TMT004 = Rs4221v4Items[12].GCZ;
                log.TMT005 = Rs4221v4Items[13].GCZ;
                log.TMT006 = Rs4221v4Items[14].GCZ;
                log.TMT007 = Rs4221v4Items[15].GCZ;
                log.TMT008 = Rs4221v4Items[16].GCZ;
                log.TMT009 = Rs4221v4Items[17].GCZ;
                log.TMT010 = Rs4221v4Items[18].GCZ;
                log.TMT011 = Rs4221v4Items[19].GCZ;
                log.TMT012 = Rs4221v4Items[20].GCZ;
                log.TMT013 = Rs4221v4Items[21].GCZ;
                log.TMT014 = Rs4221v4Items[22].GCZ;
                log.TMT015 = Rs4221v4Items[23].GCZ;
                log.TMT016 = Rs4221v4Items[24].GCZ;
                log.TMT017 = Rs4221v4Items[25].GCZ;
                log.TMT018 = Rs4221v4Items[26].GCZ;
                log.TMT019 = Rs4221v4Items[27].GCZ;
                log.TMT020 = Rs4221v4Items[28].GCZ;
                log.TMT021_b7 = Rs4221v4Items[29].GCZ;
                log.TMT021_b6 = Rs4221v4Items[30].GCZ;
                log.TMT021_b5 = Rs4221v4Items[31].GCZ;
                log.TMT021_b4 = Rs4221v4Items[32].GCZ;
                log.TMT021_b3 = Rs4221v4Items[33].GCZ;
                log.TMT021_b2 = Rs4221v4Items[34].GCZ;
                log.TMT021_b1 = Rs4221v4Items[35].GCZ;
                log.TMT021_b0 = Rs4221v4Items[36].GCZ;
                log.TMT022_b7 = Rs4221v4Items[37].GCZ;
                log.TMT022_b6 = Rs4221v4Items[38].GCZ;
                log.TMT022_b5 = Rs4221v4Items[39].GCZ;
                log.TMT022_b4 = Rs4221v4Items[40].GCZ;
                log.TMT022_b3 = Rs4221v4Items[41].GCZ;
                log.TMT022_b2 = Rs4221v4Items[42].GCZ;
                log.TMT022_b1 = Rs4221v4Items[43].GCZ;
                log.TMT022_b0 = Rs4221v4Items[44].GCZ;
                log.TMT023_b7b6b5b4 = Rs4221v4Items[45].GCZ;
                log.TMT023_b3 = Rs4221v4Items[46].GCZ;
                log.TMT023_b2 = Rs4221v4Items[47].GCZ;
                log.TMT023_b1 = Rs4221v4Items[48].GCZ;
                log.TMT023_b0 = Rs4221v4Items[49].GCZ;
                log.TMT024 = Rs4221v4Items[50].GCZ;
                log.TMT025 = Rs4221v4Items[51].GCZ;
                log.TMT026_b7 = Rs4221v4Items[52].GCZ;
                log.TMT026_b6 = Rs4221v4Items[53].GCZ;
                log.TMT026_b5 = Rs4221v4Items[54].GCZ;
                log.TMT026_b4 = Rs4221v4Items[55].GCZ;
                log.TMT026_b3 = Rs4221v4Items[56].GCZ;
                log.TMT026_b2 = Rs4221v4Items[57].GCZ;
                log.TMT026_b1 = Rs4221v4Items[58].GCZ;
                log.TMT026_b0 = Rs4221v4Items[59].GCZ;
                log.TMT027_b7 = Rs4221v4Items[60].GCZ;
                log.TMT027_b6 = Rs4221v4Items[61].GCZ;
                log.TMT027_b5 = Rs4221v4Items[62].GCZ;
                log.TMT027_b4 = Rs4221v4Items[63].GCZ;
                log.TMT027_b3 = Rs4221v4Items[64].GCZ;
                log.TMT027_b2 = Rs4221v4Items[65].GCZ;
                log.TMT027_b1 = Rs4221v4Items[66].GCZ;
                log.TMT027_b0 = Rs4221v4Items[67].GCZ;
                log.TMT028_b7 = Rs4221v4Items[68].GCZ;
                log.TMT028_b6 = Rs4221v4Items[69].GCZ;
                log.TMT028_b5 = Rs4221v4Items[70].GCZ;
                log.TMT028_b4 = Rs4221v4Items[71].GCZ;
                log.TMT028_b3 = Rs4221v4Items[72].GCZ;
                log.TMT028_b2 = Rs4221v4Items[73].GCZ;
                log.TMT028_b1 = Rs4221v4Items[74].GCZ;
                log.TMT028_b0 = Rs4221v4Items[75].GCZ;
                log.TMT029_b7 = Rs4221v4Items[76].GCZ;
                log.TMT029_b6 = Rs4221v4Items[77].GCZ;
                log.TMT029_b5 = Rs4221v4Items[78].GCZ;
                log.TMT029_b4 = Rs4221v4Items[79].GCZ;
                log.TMT029_b3 = Rs4221v4Items[80].GCZ;
                log.TMT029_b2 = Rs4221v4Items[81].GCZ;
                log.TMT029_b1 = Rs4221v4Items[82].GCZ;
                log.TMT029_b0 = Rs4221v4Items[83].GCZ;
                log.TMT030_b7b6 = Rs4221v4Items[84].GCZ;
                log.TMT030_b5b4 = Rs4221v4Items[85].GCZ;
                log.TMT030_b3b2 = Rs4221v4Items[86].GCZ;
                log.TMT030_b1 = Rs4221v4Items[87].GCZ;
                log.TMT030_b0 = Rs4221v4Items[88].GCZ;
                log.TMT031 = Rs4221v4Items[89].GCZ;
                log.TMT032 = Rs4221v4Items[90].GCZ;
                log.TMT033_b7 = Rs4221v4Items[91].GCZ;
                log.TMT033_b6 = Rs4221v4Items[92].GCZ;
                log.TMT033_b5 = Rs4221v4Items[93].GCZ;
                log.TMT033_b4b3 = Rs4221v4Items[94].GCZ;
                log.TMT033_b2b1b0 = Rs4221v4Items[95].GCZ;
                log.TMT034_b7 = Rs4221v4Items[96].GCZ;
                log.TMT034_b6 = Rs4221v4Items[97].GCZ;
                log.TMT034_b5 = Rs4221v4Items[98].GCZ;
                log.TMT034_b4 = Rs4221v4Items[99].GCZ;
                log.TMT034_b3 = Rs4221v4Items[100].GCZ;
                log.TMT034_b2 = Rs4221v4Items[101].GCZ;
                log.TMT034_b1 = Rs4221v4Items[102].GCZ;
                log.TMT034_b0 = Rs4221v4Items[103].GCZ;
                log.TMT10000 = Rs4221v4Items[104].GCZ;

                log.APID_00C0DEC = Rs4221v4Items[0].YSZ10;
                log.TB001DEC = Rs4221v4Items[1].YSZ10;
                log.TB002DEC = Rs4221v4Items[2].YSZ10;
                log.TB003DEC = Rs4221v4Items[3].YSZ10;
                log.TB004DEC = Rs4221v4Items[4].YSZ10;
                log.TB005DEC = Rs4221v4Items[5].YSZ10;
                log.TB006DEC = Rs4221v4Items[6].YSZ10;
                log.TB007DEC = Rs4221v4Items[7].YSZ10;
                log.TB008DEC = Rs4221v4Items[8].YSZ10;
                log.TMT001DEC = Rs4221v4Items[9].YSZ10;
                log.TMT002DEC = Rs4221v4Items[10].YSZ10;
                log.TMT003DEC = Rs4221v4Items[11].YSZ10;
                log.TMT004DEC = Rs4221v4Items[12].YSZ10;
                log.TMT005DEC = Rs4221v4Items[13].YSZ10;
                log.TMT006DEC = Rs4221v4Items[14].YSZ10;
                log.TMT007DEC = Rs4221v4Items[15].YSZ10;
                log.TMT008DEC = Rs4221v4Items[16].YSZ10;
                log.TMT009DEC = Rs4221v4Items[17].YSZ10;
                log.TMT010DEC = Rs4221v4Items[18].YSZ10;
                log.TMT011DEC = Rs4221v4Items[19].YSZ10;
                log.TMT012DEC = Rs4221v4Items[20].YSZ10;
                log.TMT013DEC = Rs4221v4Items[21].YSZ10;
                log.TMT014DEC = Rs4221v4Items[22].YSZ10;
                log.TMT015DEC = Rs4221v4Items[23].YSZ10;
                log.TMT016DEC = Rs4221v4Items[24].YSZ10;
                log.TMT017DEC = Rs4221v4Items[25].YSZ10;
                log.TMT018DEC = Rs4221v4Items[26].YSZ10;
                log.TMT019DEC = Rs4221v4Items[27].YSZ10;
                log.TMT020DEC = Rs4221v4Items[28].YSZ10;
                log.TMT021_b7DEC = Rs4221v4Items[29].YSZ10;
                log.TMT021_b6DEC = Rs4221v4Items[30].YSZ10;
                log.TMT021_b5DEC = Rs4221v4Items[31].YSZ10;
                log.TMT021_b4DEC = Rs4221v4Items[32].YSZ10;
                log.TMT021_b3DEC = Rs4221v4Items[33].YSZ10;
                log.TMT021_b2DEC = Rs4221v4Items[34].YSZ10;
                log.TMT021_b1DEC = Rs4221v4Items[35].YSZ10;
                log.TMT021_b0DEC = Rs4221v4Items[36].YSZ10;
                log.TMT022_b7DEC = Rs4221v4Items[37].YSZ10;
                log.TMT022_b6DEC = Rs4221v4Items[38].YSZ10;
                log.TMT022_b5DEC = Rs4221v4Items[39].YSZ10;
                log.TMT022_b4DEC = Rs4221v4Items[40].YSZ10;
                log.TMT022_b3DEC = Rs4221v4Items[41].YSZ10;
                log.TMT022_b2DEC = Rs4221v4Items[42].YSZ10;
                log.TMT022_b1DEC = Rs4221v4Items[43].YSZ10;
                log.TMT022_b0DEC = Rs4221v4Items[44].YSZ10;
                log.TMT023_b7b6b5b4DEC = Rs4221v4Items[45].YSZ10;
                log.TMT023_b3DEC = Rs4221v4Items[46].YSZ10;
                log.TMT023_b2DEC = Rs4221v4Items[47].YSZ10;
                log.TMT023_b1DEC = Rs4221v4Items[48].YSZ10;
                log.TMT023_b0DEC = Rs4221v4Items[49].YSZ10;
                log.TMT024DEC = Rs4221v4Items[50].YSZ10;
                log.TMT025DEC = Rs4221v4Items[51].YSZ10;
                log.TMT026_b7DEC = Rs4221v4Items[52].YSZ10;
                log.TMT026_b6DEC = Rs4221v4Items[53].YSZ10;
                log.TMT026_b5DEC = Rs4221v4Items[54].YSZ10;
                log.TMT026_b4DEC = Rs4221v4Items[55].YSZ10;
                log.TMT026_b3DEC = Rs4221v4Items[56].YSZ10;
                log.TMT026_b2DEC = Rs4221v4Items[57].YSZ10;
                log.TMT026_b1DEC = Rs4221v4Items[58].YSZ10;
                log.TMT026_b0DEC = Rs4221v4Items[59].YSZ10;
                log.TMT027_b7DEC = Rs4221v4Items[60].YSZ10;
                log.TMT027_b6DEC = Rs4221v4Items[61].YSZ10;
                log.TMT027_b5DEC = Rs4221v4Items[62].YSZ10;
                log.TMT027_b4DEC = Rs4221v4Items[63].YSZ10;
                log.TMT027_b3DEC = Rs4221v4Items[64].YSZ10;
                log.TMT027_b2DEC = Rs4221v4Items[65].YSZ10;
                log.TMT027_b1DEC = Rs4221v4Items[66].YSZ10;
                log.TMT027_b0DEC = Rs4221v4Items[67].YSZ10;
                log.TMT028_b7DEC = Rs4221v4Items[68].YSZ10;
                log.TMT028_b6DEC = Rs4221v4Items[69].YSZ10;
                log.TMT028_b5DEC = Rs4221v4Items[70].YSZ10;
                log.TMT028_b4DEC = Rs4221v4Items[71].YSZ10;
                log.TMT028_b3DEC = Rs4221v4Items[72].YSZ10;
                log.TMT028_b2DEC = Rs4221v4Items[73].YSZ10;
                log.TMT028_b1DEC = Rs4221v4Items[74].YSZ10;
                log.TMT028_b0DEC = Rs4221v4Items[75].YSZ10;
                log.TMT029_b7DEC = Rs4221v4Items[76].YSZ10;
                log.TMT029_b6DEC = Rs4221v4Items[77].YSZ10;
                log.TMT029_b5DEC = Rs4221v4Items[78].YSZ10;
                log.TMT029_b4DEC = Rs4221v4Items[79].YSZ10;
                log.TMT029_b3DEC = Rs4221v4Items[80].YSZ10;
                log.TMT029_b2DEC = Rs4221v4Items[81].YSZ10;
                log.TMT029_b1DEC = Rs4221v4Items[82].YSZ10;
                log.TMT029_b0DEC = Rs4221v4Items[83].YSZ10;
                log.TMT030_b7b6DEC = Rs4221v4Items[84].YSZ10;
                log.TMT030_b5b4DEC = Rs4221v4Items[85].YSZ10;
                log.TMT030_b3b2DEC = Rs4221v4Items[86].YSZ10;
                log.TMT030_b1DEC = Rs4221v4Items[87].YSZ10;
                log.TMT030_b0DEC = Rs4221v4Items[88].YSZ10;
                log.TMT031DEC = Rs4221v4Items[89].YSZ10;
                log.TMT032DEC = Rs4221v4Items[90].YSZ10;
                log.TMT033_b7DEC = Rs4221v4Items[91].YSZ10;
                log.TMT033_b6DEC = Rs4221v4Items[92].YSZ10;
                log.TMT033_b5DEC = Rs4221v4Items[93].YSZ10;
                log.TMT033_b4b3DEC = Rs4221v4Items[94].YSZ10;
                log.TMT033_b2b1b0DEC = Rs4221v4Items[95].YSZ10;
                log.TMT034_b7DEC = Rs4221v4Items[96].YSZ10;
                log.TMT034_b6DEC = Rs4221v4Items[97].YSZ10;
                log.TMT034_b5DEC = Rs4221v4Items[98].YSZ10;
                log.TMT034_b4DEC = Rs4221v4Items[99].YSZ10;
                log.TMT034_b3DEC = Rs4221v4Items[100].YSZ10;
                log.TMT034_b2DEC = Rs4221v4Items[101].YSZ10;
                log.TMT034_b1DEC = Rs4221v4Items[102].YSZ10;
                log.TMT034_b0DEC = Rs4221v4Items[103].YSZ10;
                log.TMT10000DEC = Rs4221v4Items[104].YSZ10;

                log.Time = DateTime.Now;
                _rs422log1v4Service.SaveAsync(log);
            }

            else if (id == "0526")//C1 工作APIID 常规遥测2 C1
            {

                Rs4222v4Items = _rs4222v4Service.GetAll(new PetaPoco.Sql("select * from RS422APIDS4"));//Rs4222v1 常规遥测2(慢帧) C1
                //获取实时显示C1 
                var rs4222v4Item = Rs4222v4Items.Last();

                if (binDataString.Length < (rs4222v4Item.bitsLength + rs4222v4Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Rs4222v4Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;


                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, a2);
                    if (item.SFGZ == true)//是否时关注
                    {
                        if (item.GZZ != gcz)//根据锁定值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 2;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)//根据上一次值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }

                    string cllx = $"{item.CLLX}";
                    var ysz10 = Convert.ToInt32(a1, 2);
                    string ysz10dec = "";
                    if (cllx == "28" || cllx == "27" || cllx == "24" || cllx == "30")
                    {
                        ysz10dec = ysz10.ToString();
                    }
                    else if (cllx == "21" || cllx == "31" || cllx == "29" || cllx == "211")
                    {
                        ysz10dec = $"{gcz}";

                    }
                    else
                    {
                        ysz10dec = ysz10.ToString();
                    }

                    item.YSZ10 = $"{ysz10dec}";

                    item.Time = DateTime.Now;

                }
                // 批量更新数据库
                _rs4222v4Service.Update(Rs4222v4Items);
                //存储历史LOG记录

                Rs422log2v4Entity log = new();
                log.APID_00C4 = Rs4222v4Items[0].GCZ;
                log.TB001 = Rs4222v4Items[1].GCZ;
                log.TB002 = Rs4222v4Items[2].GCZ;
                log.TB003 = Rs4222v4Items[3].GCZ;
                log.TB004 = Rs4222v4Items[4].GCZ;
                log.TB005 = Rs4222v4Items[5].GCZ;
                log.TB006 = Rs4222v4Items[6].GCZ;
                log.TB007 = Rs4222v4Items[7].GCZ;
                log.TB008 = Rs4222v4Items[8].GCZ;
                log.TMT101 = Rs4222v4Items[9].GCZ;
                log.TMT102 = Rs4222v4Items[10].GCZ;
                log.TMT103 = Rs4222v4Items[11].GCZ;
                log.TMT104 = Rs4222v4Items[12].GCZ;
                log.TMT105 = Rs4222v4Items[13].GCZ;
                log.TMT132 = Rs4222v4Items[14].GCZ;
                log.TMT106 = Rs4222v4Items[15].GCZ;
                log.TMT107 = Rs4222v4Items[16].GCZ;
                log.TMT108_b7 = Rs4222v4Items[17].GCZ;
                log.TMT108_b6 = Rs4222v4Items[18].GCZ;
                log.TMT108_b5 = Rs4222v4Items[19].GCZ;
                log.TMT108_b4 = Rs4222v4Items[20].GCZ;
                log.TMT108_b3 = Rs4222v4Items[21].GCZ;
                log.TMT108_b2 = Rs4222v4Items[22].GCZ;
                log.TMT108_b1 = Rs4222v4Items[23].GCZ;
                log.TMT108_b0 = Rs4222v4Items[24].GCZ;
                log.TMT109_b7 = Rs4222v4Items[25].GCZ;
                log.TMT109_b6 = Rs4222v4Items[26].GCZ;
                log.TMT109_b5 = Rs4222v4Items[27].GCZ;
                log.TMT109_b4 = Rs4222v4Items[28].GCZ;
                log.TMT109_b3 = Rs4222v4Items[29].GCZ;
                log.TMT109_b2 = Rs4222v4Items[30].GCZ;
                log.TMT109_b1 = Rs4222v4Items[31].GCZ;
                log.TMT109_b0 = Rs4222v4Items[32].GCZ;
                log.TMT110_b7 = Rs4222v4Items[33].GCZ;
                log.TMT110_b6 = Rs4222v4Items[34].GCZ;
                log.TMT110_b5 = Rs4222v4Items[35].GCZ;
                log.TMT110_b4 = Rs4222v4Items[36].GCZ;
                log.TMT110_b3 = Rs4222v4Items[37].GCZ;
                log.TMT110_b2 = Rs4222v4Items[38].GCZ;
                log.TMT110_b1 = Rs4222v4Items[39].GCZ;
                log.TMT110_b0 = Rs4222v4Items[40].GCZ;
                log.TMT111 = Rs4222v4Items[41].GCZ;
                log.TMT112_b7 = Rs4222v4Items[42].GCZ;
                log.TMT112_b6 = Rs4222v4Items[43].GCZ;
                log.TMT112_b5 = Rs4222v4Items[44].GCZ;
                log.TMT112_b4 = Rs4222v4Items[45].GCZ;
                log.TMT112_b3 = Rs4222v4Items[46].GCZ;
                log.TMT112_b2 = Rs4222v4Items[47].GCZ;
                log.TMT112_b1 = Rs4222v4Items[48].GCZ;
                log.TMT112_b0 = Rs4222v4Items[49].GCZ;
                log.TMT113 = Rs4222v4Items[50].GCZ;
                log.TMT114 = Rs4222v4Items[51].GCZ;
                log.TMT115_b7 = Rs4222v4Items[52].GCZ;
                log.TMT115_b6 = Rs4222v4Items[53].GCZ;
                log.TMT115_b5 = Rs4222v4Items[54].GCZ;
                log.TMT115_b4 = Rs4222v4Items[55].GCZ;
                log.TMT115_b3 = Rs4222v4Items[56].GCZ;
                log.TMT115_b2 = Rs4222v4Items[57].GCZ;
                log.TMT115_b1 = Rs4222v4Items[58].GCZ;
                log.TMT115_b0 = Rs4222v4Items[59].GCZ;
                log.TMT116 = Rs4222v4Items[60].GCZ;
                log.TMT117_b7b6b5 = Rs4222v4Items[61].GCZ;
                log.TMT117_b4 = Rs4222v4Items[62].GCZ;
                log.TMT117_b3 = Rs4222v4Items[63].GCZ;
                log.TMT117_b2 = Rs4222v4Items[64].GCZ;
                log.TMT117_b1 = Rs4222v4Items[65].GCZ;
                log.TMT117_b0 = Rs4222v4Items[66].GCZ;
                log.TMT118_b7 = Rs4222v4Items[67].GCZ;
                log.TMT118_b6 = Rs4222v4Items[68].GCZ;
                log.TMT118_b5 = Rs4222v4Items[69].GCZ;
                log.TMT118_b4 = Rs4222v4Items[70].GCZ;
                log.TMT118_b3 = Rs4222v4Items[71].GCZ;
                log.TMT118_b2 = Rs4222v4Items[72].GCZ;
                log.TMT118_b1 = Rs4222v4Items[73].GCZ;
                log.TMT118_b0 = Rs4222v4Items[74].GCZ;
                log.TMT119 = Rs4222v4Items[75].GCZ;
                log.TMT120 = Rs4222v4Items[76].GCZ;
                log.TMT121 = Rs4222v4Items[77].GCZ;
                log.TMT122 = Rs4222v4Items[78].GCZ;
                log.TMT123 = Rs4222v4Items[79].GCZ;
                log.TMT124 = Rs4222v4Items[80].GCZ;
                log.TMT125 = Rs4222v4Items[81].GCZ;
                log.TMT10000 = Rs4222v4Items[82].GCZ;

                log.APID_00C4DEC = Rs4222v4Items[0].YSZ10;
                log.TB001DEC = Rs4222v4Items[1].YSZ10;
                log.TB002DEC = Rs4222v4Items[2].YSZ10;
                log.TB003DEC = Rs4222v4Items[3].YSZ10;
                log.TB004DEC = Rs4222v4Items[4].YSZ10;
                log.TB005DEC = Rs4222v4Items[5].YSZ10;
                log.TB006DEC = Rs4222v4Items[6].YSZ10;
                log.TB007DEC = Rs4222v4Items[7].YSZ10;
                log.TB008DEC = Rs4222v4Items[8].YSZ10;
                log.TMT101DEC = Rs4222v4Items[9].YSZ10;
                log.TMT102DEC = Rs4222v4Items[10].YSZ10;
                log.TMT103DEC = Rs4222v4Items[11].YSZ10;
                log.TMT104DEC = Rs4222v4Items[12].YSZ10;
                log.TMT105DEC = Rs4222v4Items[13].YSZ10;
                log.TMT132DEC = Rs4222v4Items[14].YSZ10;
                log.TMT106DEC = Rs4222v4Items[15].YSZ10;
                log.TMT107DEC = Rs4222v4Items[16].YSZ10;
                log.TMT108_b7DEC = Rs4222v4Items[17].YSZ10;
                log.TMT108_b6DEC = Rs4222v4Items[18].YSZ10;
                log.TMT108_b5DEC = Rs4222v4Items[19].YSZ10;
                log.TMT108_b4DEC = Rs4222v4Items[20].YSZ10;
                log.TMT108_b3DEC = Rs4222v4Items[21].YSZ10;
                log.TMT108_b2DEC = Rs4222v4Items[22].YSZ10;
                log.TMT108_b1DEC = Rs4222v4Items[23].YSZ10;
                log.TMT108_b0DEC = Rs4222v4Items[24].YSZ10;
                log.TMT109_b7DEC = Rs4222v4Items[25].YSZ10;
                log.TMT109_b6DEC = Rs4222v4Items[26].YSZ10;
                log.TMT109_b5DEC = Rs4222v4Items[27].YSZ10;
                log.TMT109_b4DEC = Rs4222v4Items[28].YSZ10;
                log.TMT109_b3DEC = Rs4222v4Items[29].YSZ10;
                log.TMT109_b2DEC = Rs4222v4Items[30].YSZ10;
                log.TMT109_b1DEC = Rs4222v4Items[31].YSZ10;
                log.TMT109_b0DEC = Rs4222v4Items[32].YSZ10;
                log.TMT110_b7DEC = Rs4222v4Items[33].YSZ10;
                log.TMT110_b6DEC = Rs4222v4Items[34].YSZ10;
                log.TMT110_b5DEC = Rs4222v4Items[35].YSZ10;
                log.TMT110_b4DEC = Rs4222v4Items[36].YSZ10;
                log.TMT110_b3DEC = Rs4222v4Items[37].YSZ10;
                log.TMT110_b2DEC = Rs4222v4Items[38].YSZ10;
                log.TMT110_b1DEC = Rs4222v4Items[39].YSZ10;
                log.TMT110_b0DEC = Rs4222v4Items[40].YSZ10;
                log.TMT111DEC = Rs4222v4Items[41].YSZ10;
                log.TMT112_b7DEC = Rs4222v4Items[42].YSZ10;
                log.TMT112_b6DEC = Rs4222v4Items[43].YSZ10;
                log.TMT112_b5DEC = Rs4222v4Items[44].YSZ10;
                log.TMT112_b4DEC = Rs4222v4Items[45].YSZ10;
                log.TMT112_b3DEC = Rs4222v4Items[46].YSZ10;
                log.TMT112_b2DEC = Rs4222v4Items[47].YSZ10;
                log.TMT112_b1DEC = Rs4222v4Items[48].YSZ10;
                log.TMT112_b0DEC = Rs4222v4Items[49].YSZ10;
                log.TMT113DEC = Rs4222v4Items[50].YSZ10;
                log.TMT114DEC = Rs4222v4Items[51].YSZ10;
                log.TMT115_b7DEC = Rs4222v4Items[52].YSZ10;
                log.TMT115_b6DEC = Rs4222v4Items[53].YSZ10;
                log.TMT115_b5DEC = Rs4222v4Items[54].YSZ10;
                log.TMT115_b4DEC = Rs4222v4Items[55].YSZ10;
                log.TMT115_b3DEC = Rs4222v4Items[56].YSZ10;
                log.TMT115_b2DEC = Rs4222v4Items[57].YSZ10;
                log.TMT115_b1DEC = Rs4222v4Items[58].YSZ10;
                log.TMT115_b0DEC = Rs4222v4Items[59].YSZ10;
                log.TMT116DEC = Rs4222v4Items[60].YSZ10;
                log.TMT117_b7b6b5DEC = Rs4222v4Items[61].YSZ10;
                log.TMT117_b4DEC = Rs4222v4Items[62].YSZ10;
                log.TMT117_b3DEC = Rs4222v4Items[63].YSZ10;
                log.TMT117_b2DEC = Rs4222v4Items[64].YSZ10;
                log.TMT117_b1DEC = Rs4222v4Items[65].YSZ10;
                log.TMT117_b0DEC = Rs4222v4Items[66].YSZ10;
                log.TMT118_b7DEC = Rs4222v4Items[67].YSZ10;
                log.TMT118_b6DEC = Rs4222v4Items[68].YSZ10;
                log.TMT118_b5DEC = Rs4222v4Items[69].YSZ10;
                log.TMT118_b4DEC = Rs4222v4Items[70].YSZ10;
                log.TMT118_b3DEC = Rs4222v4Items[71].YSZ10;
                log.TMT118_b2DEC = Rs4222v4Items[72].YSZ10;
                log.TMT118_b1DEC = Rs4222v4Items[73].YSZ10;
                log.TMT118_b0DEC = Rs4222v4Items[74].YSZ10;
                log.TMT119DEC = Rs4222v4Items[75].YSZ10;
                log.TMT120DEC = Rs4222v4Items[76].YSZ10;
                log.TMT121DEC = Rs4222v4Items[77].YSZ10;
                log.TMT122DEC = Rs4222v4Items[78].YSZ10;
                log.TMT123DEC = Rs4222v4Items[79].YSZ10;
                log.TMT124DEC = Rs4222v4Items[80].YSZ10;
                log.TMT125DEC = Rs4222v4Items[81].YSZ10;
                log.TMT10000DEC = Rs4222v4Items[82].YSZ10;



                log.Time = DateTime.Now;
                _rs422log2v4Service.SaveAsync(log);

            }

            else if (id == "0521")//C8 工作APIID 查询包1 C8
            {


                Rs4223v4Items = _rs4223v4Service.GetAll(new PetaPoco.Sql("select * from RS422APIDX1V4"));//Rs4224v3 查询包1 C8
                //获取实时显示C8 
                var rs4223v4Item = Rs4223v4Items.Last();

                if (binDataString.Length < (rs4223v4Item.bitsLength + rs4223v4Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Rs4223v4Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;


                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, a2);
                    if (item.SFGZ == true)//是否时关注
                    {
                        if (item.GZZ != gcz)//根据锁定值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 2;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)//根据上一次值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }

                    string cllx = $"{item.CLLX}";
                    var ysz10 = Convert.ToInt32(a1, 2);
                    string ysz10dec = "";
                    if (cllx == "28" || cllx == "27" || cllx == "24" || cllx == "30")
                    {
                        ysz10dec = ysz10.ToString();
                    }
                    else if (cllx == "21" || cllx == "31" || cllx == "29" || cllx == "211")
                    {
                        ysz10dec = $"{gcz}";

                    }
                    else
                    {
                        ysz10dec = ysz10.ToString();
                    }

                    //item.YSZ10 = $"{ysz10dec}";

                    item.Time = DateTime.Now;

                }
                // 批量更新数据库
                _rs4223v4Service.Update(Rs4223v4Items);
                //存储历史LOG记录

                Rs422log3v4Entity log = new();
                log.APID_00C3 = Rs4223v4Items[0].GCZ;
                log.TB001 = Rs4223v4Items[1].GCZ;
                log.TB002 = Rs4223v4Items[2].GCZ;
                log.TB003 = Rs4223v4Items[3].GCZ;
                log.TB004 = Rs4223v4Items[4].GCZ;
                log.TB005 = Rs4223v4Items[5].GCZ;
                log.TB006 = Rs4223v4Items[6].GCZ;
                log.TB007 = Rs4223v4Items[7].GCZ;
                log.TB008 = Rs4223v4Items[8].GCZ;
                log.TMT301 = Rs4223v4Items[9].GCZ;
                log.TMT302 = Rs4223v4Items[10].GCZ;
                log.TMT303 = Rs4223v4Items[11].GCZ;
                log.TMT304 = Rs4223v4Items[12].GCZ;
                log.TMT305 = Rs4223v4Items[13].GCZ;
                log.TMT306 = Rs4223v4Items[14].GCZ;
                log.TMT307 = Rs4223v4Items[15].GCZ;
                log.TMT308 = Rs4223v4Items[16].GCZ;
                log.TMT309 = Rs4223v4Items[17].GCZ;
                log.TMT310 = Rs4223v4Items[18].GCZ;
                log.TMT311 = Rs4223v4Items[19].GCZ;
                log.TMT312 = Rs4223v4Items[20].GCZ;
                log.TMT313 = Rs4223v4Items[21].GCZ;
                log.TMT314 = Rs4223v4Items[22].GCZ;
                log.TMT315 = Rs4223v4Items[23].GCZ;
                log.TMT316 = Rs4223v4Items[24].GCZ;
                log.TMT317 = Rs4223v4Items[25].GCZ;
                log.TMT318 = Rs4223v4Items[26].GCZ;


                log.Time = DateTime.Now;
                _rs422log3v4Service.SaveAsync(log);

            }
            else if (id == "0522")//C8 工作APIID 查询包1 C8
            {


                Rs4224v4Items = _rs4224v4Service.GetAll(new PetaPoco.Sql("select * from RS422APIDX2V4"));//Rs4224v3 查询包1 C8
                //获取实时显示C8 
                var rs4224v4Item = Rs4224v4Items.Last();

                if (binDataString.Length < (rs4224v4Item.bitsLength + rs4224v4Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Rs4224v4Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;


                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, a2);
                    if (item.SFGZ == true)//是否时关注
                    {
                        if (item.GZZ != gcz)//根据锁定值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 2;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)//根据上一次值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }

                    string cllx = $"{item.CLLX}";
                    var ysz10 = Convert.ToInt32(a1, 2);
                    string ysz10dec = "";
                    if (cllx == "28" || cllx == "27" || cllx == "24" || cllx == "30")
                    {
                        ysz10dec = ysz10.ToString();
                    }
                    else if (cllx == "21" || cllx == "31" || cllx == "29" || cllx == "211")
                    {
                        ysz10dec = $"{gcz}";

                    }
                    else
                    {
                        ysz10dec = ysz10.ToString();
                    }

                    //item.YSZ10 = $"{ysz10dec}";

                    item.Time = DateTime.Now;

                }
                // 批量更新数据库
                _rs4224v4Service.Update(Rs4224v4Items);
                //存储历史LOG记录

                Rs422log4v4Entity log = new();

                log.APID_00C8 = Rs4224v4Items[0].GCZ;
                log.TB001 = Rs4224v4Items[1].GCZ;
                log.TB002 = Rs4224v4Items[2].GCZ;
                log.TB003 = Rs4224v4Items[3].GCZ;
                log.TB004 = Rs4224v4Items[4].GCZ;
                log.TB005 = Rs4224v4Items[5].GCZ;
                log.TB006 = Rs4224v4Items[6].GCZ;
                log.TB007 = Rs4224v4Items[7].GCZ;
                log.TB008 = Rs4224v4Items[8].GCZ;
                log.TMT501 = Rs4224v4Items[9].GCZ;
                log.TMT502 = Rs4224v4Items[10].GCZ;
                log.TMT503 = Rs4224v4Items[11].GCZ;
                log.TMT504 = Rs4224v4Items[12].GCZ;
                log.TMT505 = Rs4224v4Items[13].GCZ;
                log.TMT506 = Rs4224v4Items[14].GCZ;
                log.TMT507 = Rs4224v4Items[15].GCZ;
                log.TMT508 = Rs4224v4Items[16].GCZ;
                log.TMT509 = Rs4224v4Items[17].GCZ;
                log.TMT510 = Rs4224v4Items[18].GCZ;
                log.TMT511 = Rs4224v4Items[19].GCZ;
                log.TMT512 = Rs4224v4Items[20].GCZ;
                log.TMT513 = Rs4224v4Items[21].GCZ;
                log.TMT514 = Rs4224v4Items[22].GCZ;
                log.TMT515 = Rs4224v4Items[23].GCZ;
                log.TMT516 = Rs4224v4Items[24].GCZ;
                log.TMT517 = Rs4224v4Items[25].GCZ;
                log.TMT518 = Rs4224v4Items[26].GCZ;
                log.TMT519 = Rs4224v4Items[27].GCZ;
                log.TMT520 = Rs4224v4Items[28].GCZ;
                log.TMT521 = Rs4224v4Items[29].GCZ;
                log.TMT522 = Rs4224v4Items[30].GCZ;
                log.TMT523 = Rs4224v4Items[31].GCZ;
                log.TMT524 = Rs4224v4Items[32].GCZ;
                log.TMT525 = Rs4224v4Items[33].GCZ;
                log.TMT526 = Rs4224v4Items[34].GCZ;
                log.TMT527 = Rs4224v4Items[35].GCZ;
                log.TMT528 = Rs4224v4Items[36].GCZ;
                log.TMT529 = Rs4224v4Items[37].GCZ;
                log.TMT530 = Rs4224v4Items[38].GCZ;
                log.TMT531 = Rs4224v4Items[39].GCZ;
                log.TMT532 = Rs4224v4Items[40].GCZ;
                log.TMT533 = Rs4224v4Items[41].GCZ;
                log.TMT534 = Rs4224v4Items[42].GCZ;
                log.TMT535 = Rs4224v4Items[43].GCZ;
                log.TMT536 = Rs4224v4Items[44].GCZ;
                log.TMT537 = Rs4224v4Items[45].GCZ;
                log.TMT538 = Rs4224v4Items[46].GCZ;
                log.TMT539 = Rs4224v4Items[47].GCZ;
                log.TMT540 = Rs4224v4Items[48].GCZ;
                log.TMT541 = Rs4224v4Items[49].GCZ;
                log.TMT542 = Rs4224v4Items[50].GCZ;
                log.TMT543 = Rs4224v4Items[51].GCZ;
                log.TMT544 = Rs4224v4Items[52].GCZ;
                log.TMT545 = Rs4224v4Items[53].GCZ;
                log.TMT546 = Rs4224v4Items[54].GCZ;
                log.TMT547 = Rs4224v4Items[55].GCZ;
                log.TMT548 = Rs4224v4Items[56].GCZ;
                log.TMT549 = Rs4224v4Items[57].GCZ;
                log.TMT550 = Rs4224v4Items[58].GCZ;
                log.TMT551 = Rs4224v4Items[59].GCZ;
                log.TMT552 = Rs4224v4Items[60].GCZ;
                log.TMT553 = Rs4224v4Items[61].GCZ;
                log.TMT554 = Rs4224v4Items[62].GCZ;
                log.TMT555 = Rs4224v4Items[63].GCZ;
                log.TMT556 = Rs4224v4Items[64].GCZ;
                log.TMT557 = Rs4224v4Items[65].GCZ;
                log.TMT558 = Rs4224v4Items[66].GCZ;
                log.TMT559 = Rs4224v4Items[67].GCZ;
                log.TMT560 = Rs4224v4Items[68].GCZ;
                log.TMT561 = Rs4224v4Items[69].GCZ;
                log.TMT562 = Rs4224v4Items[70].GCZ;
                log.TMT563 = Rs4224v4Items[71].GCZ;
                log.TMT564 = Rs4224v4Items[72].GCZ;
                log.TMT565 = Rs4224v4Items[73].GCZ;
                log.TMT566 = Rs4224v4Items[74].GCZ;
                log.TMT567 = Rs4224v4Items[75].GCZ;
                log.TMT568 = Rs4224v4Items[76].GCZ;
                log.TMT569 = Rs4224v4Items[77].GCZ;
                log.TMT570 = Rs4224v4Items[78].GCZ;
                log.TMT571 = Rs4224v4Items[79].GCZ;
                log.TMT572 = Rs4224v4Items[80].GCZ;
                log.TMT10000 = Rs4224v4Items[81].GCZ;


                log.Time = DateTime.Now;
                _rs422log4v4Service.SaveAsync(log);

            }
            else if (id == "0523")//C8 工作APIID 查询包1 C8
            {


                Rs4225v4Items = _rs4225v4Service.GetAll(new PetaPoco.Sql("select * from RS422APIDX3V4"));//Rs4224v3 查询包1 C8
                //获取实时显示C8 
                var rs4225v4Item = Rs4225v4Items.Last();

                if (binDataString.Length < (rs4225v4Item.bitsLength + rs4225v4Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Rs4225v4Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;


                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, a2);
                    if (item.SFGZ == true)//是否时关注
                    {
                        if (item.GZZ != gcz)//根据锁定值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 2;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)//根据上一次值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }

                    string cllx = $"{item.CLLX}";
                    var ysz10 = Convert.ToInt32(a1, 2);
                    string ysz10dec = "";
                    if (cllx == "28" || cllx == "27" || cllx == "24" || cllx == "30")
                    {
                        ysz10dec = ysz10.ToString();
                    }
                    else if (cllx == "21" || cllx == "31" || cllx == "29" || cllx == "211")
                    {
                        ysz10dec = $"{gcz}";

                    }
                    else
                    {
                        ysz10dec = ysz10.ToString();
                    }

                    //item.YSZ10 = $"{ysz10dec}";

                    item.Time = DateTime.Now;

                }
                // 批量更新数据库
                _rs4225v4Service.Update(Rs4225v4Items);
                //存储历史LOG记录

                Rs422log5v4Entity log = new();

                log.APID_00CC = Rs4225v4Items[0].GCZ;
                log.TB001 = Rs4225v4Items[1].GCZ;
                log.TB002 = Rs4225v4Items[2].GCZ;
                log.TB003 = Rs4225v4Items[3].GCZ;
                log.TB004 = Rs4225v4Items[4].GCZ;
                log.TB005 = Rs4225v4Items[5].GCZ;
                log.TB006 = Rs4225v4Items[6].GCZ;
                log.TB007 = Rs4225v4Items[7].GCZ;
                log.TB008 = Rs4225v4Items[8].GCZ;
                log.TMT401 = Rs4225v4Items[9].GCZ;
                log.TMT402 = Rs4225v4Items[10].GCZ;
                log.TMT403 = Rs4225v4Items[11].GCZ;
                log.TMT404 = Rs4225v4Items[12].GCZ;
                log.TMT405 = Rs4225v4Items[13].GCZ;
                log.TMT406 = Rs4225v4Items[14].GCZ;
                log.TMT407 = Rs4225v4Items[15].GCZ;
                log.TMT408 = Rs4225v4Items[16].GCZ;
                log.TMT409 = Rs4225v4Items[17].GCZ;
                log.TMT410 = Rs4225v4Items[18].GCZ;
                log.TMT411 = Rs4225v4Items[19].GCZ;
                log.TMT412 = Rs4225v4Items[20].GCZ;
                log.TMT413 = Rs4225v4Items[21].GCZ;
                log.TMT414 = Rs4225v4Items[22].GCZ;
                log.TMT415 = Rs4225v4Items[23].GCZ;
                log.TMT416 = Rs4225v4Items[24].GCZ;
                log.TMT417 = Rs4225v4Items[25].GCZ;
                log.TMT418 = Rs4225v4Items[26].GCZ;
                log.TMT419 = Rs4225v4Items[27].GCZ;
                log.TMT420 = Rs4225v4Items[28].GCZ;
                log.TMT421 = Rs4225v4Items[29].GCZ;
                log.TMT422 = Rs4225v4Items[30].GCZ;
                log.TMT423 = Rs4225v4Items[31].GCZ;
                log.TMT424 = Rs4225v4Items[32].GCZ;
                log.TMT425 = Rs4225v4Items[33].GCZ;
                log.TMT426 = Rs4225v4Items[34].GCZ;
                log.TMT427 = Rs4225v4Items[35].GCZ;
                log.TMT10000 = Rs4225v4Items[36].GCZ;



                log.Time = DateTime.Now;
                _rs422log5v4Service.SaveAsync(log);

            }
            else if (id == "0524")//C8 工作APIID 查询包1 C8
            {


                Rs4226v4Items = _rs4226v4Service.GetAll(new PetaPoco.Sql("select * from RS422APIDX4V4"));//Rs4224v3 查询包1 C8
                //获取实时显示C8 
                var rs4226v4Item = Rs4226v4Items.Last();

                if (binDataString.Length < (rs4226v4Item.bitsLength + rs4226v4Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Rs4226v4Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;


                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, a2);
                    if (item.SFGZ == true)//是否时关注
                    {
                        if (item.GZZ != gcz)//根据锁定值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 2;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)//根据上一次值来判断
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }

                    string cllx = $"{item.CLLX}";
                    var ysz10 = Convert.ToInt32(a1, 2);
                    string ysz10dec = "";
                    if (cllx == "28" || cllx == "27" || cllx == "24" || cllx == "30")
                    {
                        ysz10dec = ysz10.ToString();
                    }
                    else if (cllx == "21" || cllx == "31" || cllx == "29" || cllx == "211")
                    {
                        ysz10dec = $"{gcz}";

                    }
                    else
                    {
                        ysz10dec = ysz10.ToString();
                    }

                    //item.YSZ10 = $"{ysz10dec}";

                    item.Time = DateTime.Now;

                }
                // 批量更新数据库
                _rs4226v4Service.Update(Rs4226v4Items);
                //存储历史LOG记录

                Rs422log6v4Entity log = new();

                log.APID_00CA = Rs4226v4Items[0].GCZ;
                log.TB001 = Rs4226v4Items[1].GCZ;
                log.TB002 = Rs4226v4Items[2].GCZ;
                log.TB003 = Rs4226v4Items[3].GCZ;
                log.TB004 = Rs4226v4Items[4].GCZ;
                log.TB005 = Rs4226v4Items[5].GCZ;
                log.TB006 = Rs4226v4Items[6].GCZ;
                log.TB007 = Rs4226v4Items[7].GCZ;
                log.TB008 = Rs4226v4Items[8].GCZ;
                log.TMT901 = Rs4226v4Items[9].GCZ;
                log.TMT902 = Rs4226v4Items[10].GCZ;
                log.TMT903 = Rs4226v4Items[11].GCZ;
                log.TMT904 = Rs4226v4Items[12].GCZ;
                log.TMT905 = Rs4226v4Items[13].GCZ;
                log.TMT906 = Rs4226v4Items[14].GCZ;
                log.TMT907 = Rs4226v4Items[15].GCZ;
                log.TMT908 = Rs4226v4Items[16].GCZ;
                log.TMT909 = Rs4226v4Items[17].GCZ;
                log.TMT910 = Rs4226v4Items[18].GCZ;
                log.TMT911 = Rs4226v4Items[19].GCZ;
                log.TMT912 = Rs4226v4Items[20].GCZ;
                log.TMT913 = Rs4226v4Items[21].GCZ;
                log.TMT914 = Rs4226v4Items[22].GCZ;
                log.TMT915 = Rs4226v4Items[23].GCZ;
                log.TMT916 = Rs4226v4Items[24].GCZ;
                log.TMT917 = Rs4226v4Items[25].GCZ;
                log.TMT918 = Rs4226v4Items[26].GCZ;
                log.TMT919 = Rs4226v4Items[27].GCZ;
                log.TMT920 = Rs4226v4Items[28].GCZ;
                log.TMT921 = Rs4226v4Items[29].GCZ;
                log.TMT922 = Rs4226v4Items[30].GCZ;
                log.TMT923 = Rs4226v4Items[31].GCZ;
                log.TMT924 = Rs4226v4Items[32].GCZ;
                log.TMT925 = Rs4226v4Items[33].GCZ;
                log.TMT926 = Rs4226v4Items[34].GCZ;
                log.TMT927 = Rs4226v4Items[35].GCZ;
                log.TMT928 = Rs4226v4Items[36].GCZ;
                log.TMT929 = Rs4226v4Items[37].GCZ;
                log.TMT930 = Rs4226v4Items[38].GCZ;
                log.TMT931 = Rs4226v4Items[39].GCZ;
                log.TMT932 = Rs4226v4Items[40].GCZ;
                log.TMT933 = Rs4226v4Items[41].GCZ;
                log.TMT934 = Rs4226v4Items[42].GCZ;
                log.TMT935 = Rs4226v4Items[43].GCZ;
                log.TMT936 = Rs4226v4Items[44].GCZ;
                log.TMT937 = Rs4226v4Items[45].GCZ;
                log.TMT938 = Rs4226v4Items[46].GCZ;
                log.TMT939 = Rs4226v4Items[47].GCZ;
                log.TMT940 = Rs4226v4Items[48].GCZ;
                log.TMT941 = Rs4226v4Items[49].GCZ;
                log.TMT942 = Rs4226v4Items[50].GCZ;
                log.TMT943 = Rs4226v4Items[51].GCZ;
                log.TMT944 = Rs4226v4Items[52].GCZ;
                log.TMT10000 = Rs4226v4Items[53].GCZ;


                log.Time = DateTime.Now;
                _rs422log6v4Service.SaveAsync(log);

            }

        }


    }

    private void UnpackageMessage2(string message)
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
        Rs4223v2Items = _rs4223v2Service.GetAll(new PetaPoco.Sql("select * from RS422APIDX1V2"));//Rs4223v2 查询包1 C3
                                                                                                 //获取实时显示C1 
        var rs4223v2Item = Rs4223v2Items.Last();
        if (binDataString.Length < (rs4223v2Item.bitsLength + rs4223v2Item.bitsStart))
        {
            return;
        }
        foreach (var item in Rs4223v2Items)
        {
            var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
            var a2 = "";//判断符号位
            string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
            item.YSZ16 = ysz16;
            var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, a2);
            if (item.SFGZ == true)//是否时关注
            {
                if (item.GZZ != gcz)//根据锁定值来判断
                {
                    item.GCZ = gcz;
                    item.GCZ2 = 2;
                }
                else
                {
                    item.GCZ2 = 0;
                }
            }
            else
            {
                if (item.GCZ != gcz)//根据上一次值来判断
                {
                    item.GCZ = gcz;
                    item.GCZ2 = 1;
                }
                else
                {
                    item.GCZ2 = 0;
                }
            }
            string cllx = $"{item.CLLX}";
            var ysz10 = Convert.ToInt32(a1, 2);
            string ysz10dec = "";
            if (cllx == "28" || cllx == "27" || cllx == "24" || cllx == "30")
            {
                ysz10dec = ysz10.ToString();
            }
            else if (cllx == "21" || cllx == "31" || cllx == "29" || cllx == "211")
            {
                ysz10dec = $"{gcz}";

            }
            else
            {
                ysz10dec = ysz10.ToString();
            }
            item.Time = DateTime.Now;
        }
        // 批量更新数据库
        _rs4223v2Service.Update(Rs4223v2Items);
    }

    private string CalcGCZ(int cllx, string a1, string clbf, string state_info, string a2)
    {
        var gcz = "";
        var ysz16 = Convert.ToInt32(a1, 2).ToString("X");
        var ysz10 = Convert.ToInt32(a1, 2);
        var xyid = _xybh;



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
            if (xyid == "2" || xyid == "4")
            {

                var item = _gzItems.Find(i => i.GZDH == ysz16 && i.XYBH == "2");


                if (item != null)//根据GZDH 参数 对应名称
                {
                    gcz = item.GZMC;//工字模式名称
                }

            }
            else
            {

                var item = _gzItems.Find(i => i.GZDH == ysz16 && i.XYBH == "1");


                if (item != null)//根据GZDH 参数 对应名称
                {
                    gcz = item.GZMC;//工字模式名称
                }

            }


        }
        else if (cllx == 271)//处理类型16进制 二次点火故障类型
        {

            if (xyid == "2" || xyid == "4")
            {

                var item = _zmItems.Find(i => i.GZDH == ysz16 && i.XYBH == "2");


                if (item != null)//根据GZDH 参数 对应名称
                {
                    gcz = item.GZMC;//工字模式名称
                }

            }
            else if (xyid == "3")
            {

                var item = _zmItems.Find(i => i.GZDH == ysz16 && i.XYBH == "3");


                if (item != null)//根据GZDH 参数 对应名称
                {
                    gcz = item.GZMC;//工字模式名称
                }

            }

            else
            {

                var item = _zmItems.Find(i => i.GZDH == ysz16 && i.XYBH == "1");


                if (item != null)//根据GZDH 参数 对应名称
                {
                    gcz = item.GZMC;//工字模式名称
                }

            }


        }
        else if (cllx == 272)//处理类型16进制 
        {
            var item = _ecItems.Find(i => i.GZDH == ysz16);
            if (item != null)//根据GZDH 参数 对应名称
            {
                gcz = item.GZMC;//工字模式名称
            }
        }
        else if (cllx == 28)//处理类型 10进制  判断类型
        {
            if (state_info?.Contains(';') ?? false)
            {
                // 关:[0,0];开:[3,3]
                var segs = state_info.Split(';').Where(i => i.Contains(':')).ToList();
                var val = segs.FirstOrDefault(i => i.Contains($"[{ysz10},{ysz10}]"));
                gcz = val?.Split(':').First() ?? $"无匹配项值:{ysz10}";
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
        else if (cllx == 30)//处理类型 10进制  判断类型 软件版本
        {


            var r = Convert.ToInt32(a1, 2);
            var a = ((r >> 12) & 0x000F) + 2020; var b = (r >> 8) & 0x000F; var c = (r >> 3) & 0x001F; var d = r & 0x0007;

            gcz = a + "  - " + b + "  - " + c + "  - " + d;




        }
        else if (cllx == 300)//处理类型 10进制  判断类型 软件版本 二院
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
                    await Task.Delay(_item.Delay, _rs422cellationTokenSource.Token);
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

















