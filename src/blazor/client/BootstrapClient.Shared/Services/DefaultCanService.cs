// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Utils;
using Microsoft.Extensions.Logging;
using PetaPoco;
using System.Collections.Concurrent;
using System.Text;

namespace BootstrapClient.Web.Shared.Services;

class DefaultCanService : ICanService, IDisposable
{
    private readonly ConcurrentDictionary<string, (ITcpClientService Client, Canlanpz1Entity Item)> _clients = new();

    private BlockingCollection<ICan3vEntity> _messageQueue = new(new ConcurrentQueue<ICan3vEntity>());

    private readonly ICan11v1 _log1;


    private readonly CancellationTokenSource _cancellationTokenSource = new();

    private readonly ConcurrentDictionary<int, LoopSendTask> _loopCache = new();

    public bool IsConnected => _clients.Count > 0 && _clients.Values.Any(i => i.Client.IsConnected);

    public long Count => _messageQueue.Count;

    private readonly ICan1v1 _can1v1Service;
    private readonly ICan1v2 _can1v2Service;
    private readonly ICan1v3 _can1v3Service;
    private readonly ICan1v4 _can1v4Service;
    private readonly ICan1v5 _can1v5Service;
    private readonly ICan1v6 _can1v6Service;
    private readonly ICan1v7 _can1v7Service;
    private readonly ICan1v8 _can1v8Service;
    private readonly ICan1v9 _can1v9Service;
    private readonly ICan6v1 _can6v1Service;
    private readonly ICan6v3 _can6v3Service;
    private readonly ICan6v5 _can6v5Service;
    private readonly ICan6v9 _can6v9Service;
    private readonly ICan7v1 _can7v1Service;
    private readonly ICan7v2 _can7v2Service;
    private readonly ICan7v5 _can7v5Service;
    private readonly ICan7v9 _can7v9Service;

    private readonly ICan2v1 _can2v1Service;
    private readonly ICan2v2 _can2v2Service;
    private readonly ICan2v3 _can2v3Service;
    private readonly ICan2v4 _can2v4Service;
    private readonly ICan2v5 _can2v5Service;
    private readonly ICan2v6 _can2v6Service;
    private readonly ICan2v8 _can2v8Service;
    private readonly ICan2v9 _can2v9Service;

    private readonly ICan8v1 _can8v1Service;
    private readonly ICan8v2 _can8v2Service;
    private readonly ICan8v3 _can8v3Service;
    private readonly ICan8v5 _can8v5Service;
    private readonly ICan8v6 _can8v6Service;
    private readonly ICan8v9 _can8v9Service;
    private readonly ICan9v1 _can9v1Service;
    private readonly ICan9v2 _can9v2Service;
    private readonly ICan9v5 _can9v5Service;
    private readonly ICan10v1 _can10v1Service;
    private readonly ICan10v9 _can10v9Service;
    private readonly ICan12v1 _can12v1Service;
    private readonly ICan12v2 _can12v2Service;
    private readonly ICan12v5 _can12v5Service;
    private readonly ICan12v6 _can12v6Service;
    private readonly ICan12v8 _can12v8Service;
    private readonly ICan12v9 _can12v9Service;
    private readonly ICanlog1 _canlog1Service;
    private readonly ICanlog1v2 _canlog1v2Service;
    private readonly ICanlog1v3 _canlog1v3Service;
    private readonly ICanlog1v4 _canlog1v4Service;
    private readonly ICanlog1v5 _canlog1v5Service;
    private readonly ICanlog1v6 _canlog1v6Service;
    private readonly ICanlog1v8 _canlog1v8Service;
    private readonly ICanlog1v9 _canlog1v9Service;
    private readonly ICanlog2 _canlog2Service;
    private readonly ICanlog2v3 _canlog2v3Service;
    private readonly ICanlog2v4 _canlog2v4Service;
    private readonly ICanlog2v5 _canlog2v5Service;
    private readonly ICanlog2v9 _canlog2v9Service;
    private readonly ICanlog3 _canlog3Service;
    private readonly ICanlog3v2 _canlog3v2Service;
    private readonly ICanlog3v5 _canlog3v5Service;
    private readonly ICanlog3v9 _canlog3v9Service;

    private readonly ICanlog4 _canlog4Service;
    private readonly ICanlog4v2 _canlog4v2Service;
    private readonly ICanlog4v3 _canlog4v3Service;
    private readonly ICanlog4v5 _canlog4v5Service;
    private readonly ICanlog4v6 _canlog4v6Service;
    private readonly ICanlog4v8 _canlog4v8Service;
    private readonly ICanlog4v9 _canlog4v9Service;
    private readonly ICanlog5 _canlog5Service;
    private readonly ICanlog5v2 _canlog5v2Service;
    private readonly ICanlog5v3 _canlog5v3Service;
    private readonly ICanlog5v5 _canlog5v5Service;
    private readonly ICanlog5v6 _canlog5v6Service;
    private readonly ICanlog5v9 _canlog5v9Service;
    private readonly ICanlog6v5 _canlog6v5Service;
    private readonly ICanlog7 _canlog7Service;
    private readonly ICanlog7v2 _canlog7v2Service;
    private readonly ICanlog7v5 _canlog7v5Service;
    private readonly ICanlog7v6 _canlog7v6Service;
    private readonly ICanlog7v8 _canlog7v8Service;
    private readonly ICanlog7v9 _canlog7v9Service;

    private readonly ICanlog8 _canlog8Service;
    private readonly ICanlog8v9 _canlog8v9Service;


    private readonly List<Cangzpz1Entity> _gzItems = [];

    private List<Can1v1Entity> Can1v1Items = [];
    private List<Can1v2Entity> Can1v2Items = [];
    private List<Can1v3Entity> Can1v3Items = [];
    private List<Can1v4Entity> Can1v4Items = [];
    private List<Can1v5Entity> Can1v5Items = [];
    private List<Can1v6Entity> Can1v6Items = [];
    private List<Can1v7Entity> Can1v7Items = [];
    private List<Can1v8Entity> Can1v8Items = [];
    private List<Can1v9Entity> Can1v9Items = [];
    private List<Can6v1Entity> Can6v1Items = [];
    private List<Can6v3Entity> Can6v3Items = [];
    private List<Can6v5Entity> Can6v5Items = [];
    private List<Can6v9Entity> Can6v9Items = [];
    private List<Can7v1Entity> Can7v1Items = [];
    private List<Can7v2Entity> Can7v2Items = [];
    private List<Can7v5Entity> Can7v5Items = [];
    private List<Can7v9Entity> Can7v9Items = [];

    private List<Can2v1Entity> Can2v1Items = [];
    private List<Can2v2Entity> Can2v2Items = [];
    private List<Can2v3Entity> Can2v3Items = [];
    private List<Can2v4Entity> Can2v4Items = [];
    private List<Can2v5Entity> Can2v5Items = [];
    private List<Can2v6Entity> Can2v6Items = [];
    private List<Can2v8Entity> Can2v8Items = [];
    private List<Can2v9Entity> Can2v9Items = [];
    private List<Can8v1Entity> Can8v1Items = [];
    private List<Can8v2Entity> Can8v2Items = [];
    private List<Can8v3Entity> Can8v3Items = [];
    private List<Can8v5Entity> Can8v5Items = [];
    private List<Can8v6Entity> Can8v6Items = [];
    private List<Can8v9Entity> Can8v9Items = [];
    private List<Can9v1Entity> Can9v1Items = [];
    private List<Can9v2Entity> Can9v2Items = [];
    private List<Can9v5Entity> Can9v5Items = [];
    private List<Can10v1Entity> Can10v1Items = [];
    private List<Can10v9Entity> Can10v9Items = [];
    private List<Can12v1Entity> Can12v1Items = [];
    private List<Can12v2Entity> Can12v2Items = [];
    private List<Can12v5Entity> Can12v5Items = [];
    private List<Can12v6Entity> Can12v6Items = [];
    private List<Can12v8Entity> Can12v8Items = [];
    private List<Can12v9Entity> Can12v9Items = [];

    private readonly ILogger<DefaultCanService> _logger;

    private readonly DefaultGZService<Can1v3Entity> _gzService;

    public DefaultCanService(ICan11v1 log, ICan1v1 can1v1Service, ICan1v2 can1v2Service, ICan1v3 can1v3Service, ICan1v4 can1v4Service, ICan1v5 can1v5Service, ICan1v6 can1v6Service, ICan1v7 can1v7Service, ICan1v8 can1v8Service, ICan1v9 can1v9Service, ICangzpz1 gzService, ICan6v1 can6v1Service, ICan6v3 can6v3Service, ICan6v5 can6v5Service, ICan6v9 can6v9Service, ICan7v1 can7v1Service, ICan7v2 can7v2Service, ICan7v5 can7v5Service, ICan7v9 can7v9Service, ICan2v1 can2v1Service, ICan2v2 can2v2Service, ICan2v3 can2v3Service, ICan2v4 can2v4Service, ICan2v5 can2v5Service, ICan2v6 can2v6Service, ICan2v8 can2v8Service, ICan2v9 can2v9Service, ICan8v1 can8v1Service, ICan8v2 can8v2Service, ICan8v3 can8v3Service, ICan8v5 can8v5Service, ICan8v6 can8v6Service, ICan8v9 can8v9Service, ICan9v1 can9v1Service, ICan9v2 can9v2Service, ICan9v5 can9v5Service, ICan10v1 can10v1Service, ICan10v9 can10v9Service, ICan12v1 can12v1Service, ICan12v2 can12v2Service, ICan12v5 can12v5Service, ICan12v6 can12v6Service, ICan12v8 can12v8Service, ICan12v9 can12v9Service, ICanlog1 canlog1Service, ICanlog1v2 canlog1v2Service, ICanlog1v3 canlog1v3Service, ICanlog1v4 canlog1v4Service, ICanlog1v5 canlog1v5Service, ICanlog1v6 canlog1v6Service, ICanlog1v8 canlog1v8Service, ICanlog1v9 canlog1v9Service, ICanlog2 canlog2Service, ICanlog2v3 canlog2v3Service, ICanlog2v4 canlog2v4Service, ICanlog2v5 canlog2v5Service, ICanlog2v9 canlog2v9Service, ICanlog3 canlog3Service, ICanlog3v2 canlog3v2Service, ICanlog3v5 canlog3v5Service, ICanlog3v9 canlog3v9Service, ICanlog4 canlog4Service, ICanlog4v2 canlog4v2Service, ICanlog4v3 canlog4v3Service, ICanlog4v5 canlog4v5Service, ICanlog4v6 canlog4v6Service, ICanlog4v8 canlog4v8Service, ICanlog4v9 canlog4v9Service, ICanlog5 canlog5Service, ICanlog5v2 canlog5v2Service, ICanlog5v3 canlog5v3Service, ICanlog5v5 canlog5v5Service, ICanlog5v6 canlog5v6Service, ICanlog5v9 canlog5v9Service, ICanlog6v5 canlog6v5Service, ICanlog7 canlog7Service, ICanlog7v2 canlog7v2Service, ICanlog7v5 canlog7v5Service, ICanlog7v6 canlog7v6Service, ICanlog7v8 canlog7v8Service, ICanlog7v9 canlog7v9Service, ICanlog8 canlog8Service, ICanlog8v9 canlog8v9Service, ILogger<DefaultCanService> logger, DefaultGZService<Can1v3Entity> gz2Service)
    {
        _logger = logger;
        _log1 = log;
        _can1v1Service = can1v1Service;
        _can1v2Service = can1v2Service;
        _can1v3Service = can1v3Service;
        _can1v4Service = can1v4Service;
        _can1v5Service = can1v5Service;
        _can1v6Service = can1v6Service;
        _can1v7Service = can1v7Service;
        _can1v8Service = can1v8Service;
        _can1v9Service = can1v9Service;
        _can6v1Service = can6v1Service;
        _can6v3Service = can6v3Service;
        _can6v5Service = can6v5Service;
        _can6v9Service = can6v9Service;
        _can7v1Service = can7v1Service;
        _can7v2Service = can7v2Service;
        _can7v5Service = can7v5Service;
        _can7v9Service = can7v9Service;
        _can2v1Service = can2v1Service;
        _can2v2Service = can2v2Service;
        _can2v3Service = can2v3Service;
        _can2v4Service = can2v4Service;
        _can2v5Service = can2v5Service;
        _can2v6Service = can2v6Service;
        _can2v8Service = can2v8Service;
        _can2v9Service = can2v9Service;
        _can8v1Service = can8v1Service;
        _can8v2Service = can8v2Service;
        _can8v3Service = can8v3Service;
        _can8v5Service = can8v5Service;
        _can8v6Service = can8v6Service;
        _can8v9Service = can8v9Service;
        _can9v1Service = can9v1Service;
        _can9v2Service = can9v2Service;
        _can9v5Service = can9v5Service;
        _can10v1Service = can10v1Service;
        _can10v9Service = can10v9Service;
        _can12v1Service = can12v1Service;
        _can12v2Service = can12v2Service;
        _can12v5Service = can12v5Service;
        _can12v6Service = can12v6Service;
        _can12v8Service = can12v8Service;
        _can12v9Service = can12v9Service;

        _canlog1Service = canlog1Service;
        _canlog1v2Service = canlog1v2Service;
        _canlog1v3Service = canlog1v3Service;
        _canlog1v4Service = canlog1v4Service;
        _canlog1v5Service = canlog1v5Service;
        _canlog1v6Service = canlog1v6Service;
        _canlog1v8Service = canlog1v8Service;
        _canlog1v9Service = canlog1v9Service;
        _canlog2Service = canlog2Service;
        _canlog2v3Service = canlog2v3Service;
        _canlog2v4Service = canlog2v4Service;
        _canlog2v5Service = canlog2v5Service;
        _canlog2v9Service = canlog2v9Service;

        _canlog3Service = canlog3Service;
        _canlog3v2Service = canlog3v2Service;
        _canlog3v5Service = canlog3v5Service;
        _canlog3v9Service = canlog3v9Service;

        _canlog4Service = canlog4Service;
        _canlog4v2Service = canlog4v2Service;
        _canlog4v3Service = canlog4v3Service;
        _canlog4v5Service = canlog4v5Service;
        _canlog4v6Service = canlog4v6Service;
        _canlog4v8Service = canlog4v8Service;
        _canlog4v9Service = canlog4v9Service;
        _canlog5Service = canlog5Service;
        _canlog5v2Service = canlog5v2Service;
        _canlog5v3Service = canlog5v3Service;
        _canlog5v5Service = canlog5v5Service;
        _canlog5v6Service = canlog5v6Service;
        _canlog5v9Service = canlog5v9Service;
        _canlog6v5Service = canlog6v5Service;
        _canlog7Service = canlog7Service;
        _canlog7v2Service = canlog7v2Service;
        _canlog7v5Service = canlog7v5Service;
        _canlog7v6Service = canlog7v6Service;
        _canlog7v8Service = canlog7v8Service;
        _canlog7v9Service = canlog7v9Service;

        _canlog8Service = canlog8Service;
        _canlog8v9Service = canlog8v9Service;


        _gzItems.AddRange(gzService.GetAll(new PetaPoco.Sql("select * from CANGZPZ")).Where(i => i.YXX));

        Can1v1Items = _can1v1Service.GetAll(new PetaPoco.Sql("select * from CANAPIDQ"));//Can1v1 常规遥测1(快帧) C0
        Can1v2Items = _can1v2Service.GetAll(new PetaPoco.Sql("select * from CANAPIDQ2"));//Can1v2 常规遥测1(快帧) C0
        Can1v3Items = _can1v3Service.GetAll(new PetaPoco.Sql("select * from CANAPIDQ3"));//Can1v2 常规遥测1(快帧) C0
        Can1v4Items = _can1v4Service.GetAll(new PetaPoco.Sql("select * from CANAPIDQ4"));//Can1v4 常规遥测1(快帧) C0
        Can1v5Items = _can1v5Service.GetAll(new PetaPoco.Sql("select * from CANAPIDQ5"));//Can1v5 常规遥测1(快帧) C0
        Can1v6Items = _can1v6Service.GetAll(new PetaPoco.Sql("select * from CANAPIDQ6"));//Can1v6 常规遥测1(快帧) C0
        Can1v7Items = _can1v7Service.GetAll(new PetaPoco.Sql("select * from CANAPIDQ7"));//Can1v7 常规遥测1(快帧) C0
        Can1v8Items = _can1v8Service.GetAll(new PetaPoco.Sql("select * from CANAPIDQ8"));//Can1v8 常规遥测1(快帧) C0
        Can1v9Items = _can1v9Service.GetAll(new PetaPoco.Sql("select * from CANAPIDQ9"));//Can1v9 常规遥测1(快帧) C0
        Can6v1Items = _can6v1Service.GetAll(new PetaPoco.Sql("select * from CANAPIDS"));//Can6v1 常规遥测2(慢帧) C4
        Can6v3Items = _can6v3Service.GetAll(new PetaPoco.Sql("select * from CANAPIDS3"));//Can6v5 常规遥测2(慢帧) C4
        Can6v5Items = _can6v5Service.GetAll(new PetaPoco.Sql("select * from CANAPIDS5"));//Can6v5 常规遥测2(慢帧) C4
        Can6v9Items = _can6v9Service.GetAll(new PetaPoco.Sql("select * from CANAPIDS9"));//Can6v5 常规遥测2(慢帧) C4
        Can7v1Items = _can7v1Service.GetAll(new PetaPoco.Sql("select * from CANAPIDPQ"));//Can7v1 解析遥测包 C7
        Can7v2Items = _can7v2Service.GetAll(new PetaPoco.Sql("select * from CANAPIDPQ2"));//Can7v1 解析遥测包 C7
        Can7v5Items = _can7v5Service.GetAll(new PetaPoco.Sql("select * from CANAPIDPQ5"));//Can7v5 解析遥测包 C7
        Can7v9Items = _can7v9Service.GetAll(new PetaPoco.Sql("select * from CANAPIDPQ9"));//Can7v5 解析遥测包 C7

        Can2v1Items = _can2v1Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX1"));//Can2v1 遥测查询包1 C3
        Can2v2Items = _can2v2Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX1V2"));//Can2v4 遥测查询包1 C3
        Can2v3Items = _can2v3Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX1V3"));//Can2v3 遥测查询包1 C3
        Can2v4Items = _can2v4Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX1V4"));//Can2v4 遥测查询包1 C3
        Can2v5Items = _can2v5Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX1V5"));//Can2v5 遥测查询包1 C3
        Can2v6Items = _can2v6Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX1V6"));//Can2v5 遥测查询包1 C3
        Can2v8Items = _can2v8Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX1V8"));//Can2v5 遥测查询包1 C3
        Can2v9Items = _can2v9Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX1V9"));//Can2v5 遥测查询包1 C3
        Can8v1Items = _can8v1Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX2"));//Can8v1 遥测查询包2 C8
        Can8v2Items = _can8v2Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX2V2"));//Can8v1 遥测查询包2 C8
        Can8v3Items = _can8v3Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX2V3"));//Can8v3 遥测查询包2 C8
        Can8v5Items = _can8v5Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX2V5"));//Can8v5 遥测查询包2 C8
        Can8v6Items = _can8v6Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX2V6"));//Can8v5 遥测查询包2 C8
        Can8v9Items = _can8v9Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX2V9"));//Can8v5 遥测查询包2 C8
        Can9v1Items = _can9v1Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX3"));//Can9v1 遥测查询包3 C9
        Can9v2Items = _can9v2Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX3V2"));//Can9v1 遥测查询包3 C9
        Can9v5Items = _can9v5Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX3V5"));//Can9v5 遥测查询包3 C9
        Can10v1Items = _can10v1Service.GetAll(new PetaPoco.Sql("select * from CANZE"));//Can10v1 巡检包 C1
        Can10v9Items = _can10v9Service.GetAll(new PetaPoco.Sql("select * from CANZE9"));//Can10v9 巡检包 C1

        Can12v1Items = _can12v1Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX4"));//Can12v1 标定包 CA
        Can12v2Items = _can12v2Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX4V2"));//Can12v2 标定包 CA
        Can12v5Items = _can12v5Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX4V5"));//Can12v5 标定包 CA
        Can12v6Items = _can12v6Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX4V6"));//Can12v6 标定包 CA
        Can12v8Items = _can12v8Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX4V8"));//Can12v8 标定包 CA
        Can12v9Items = _can12v9Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX4V9"));//Can12v9 标定包 CA


        _gzService = gz2Service;

        Task.Run(DoTask);
    }

    private async Task DoTask()
    {
        while (_cancellationTokenSource is { IsCancellationRequested: false })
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
            //await Task.Delay(200);//20241128升级缩小队列排队等待时间200变100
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


    //协议初始值
    private string _xybh = "";

    public async Task ConnectAsync(Canlanpz1Entity item, string xybh)
    {
        _xybh = xybh;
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
    public void Send(ICan3vEntity item)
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
    public bool IsLoopSend(ICan3vEntity item)
    {
        return _loopCache.TryGetValue(item.ID, out _);
    }

    /// <summary>
    /// 
    /// </summary>
    public void LoopSend(ICan3vEntity item)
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
    public void StopLoopSend(ICan3vEntity item)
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
        _messageQueue = new(new ConcurrentQueue<ICan3vEntity>());
    }

    private async Task InternalSendAsync(ICan3vEntity item)
    {
        if (item.CANMODE)
        {
            await ConcurrentSendAsync(item);
        }
        else
        {
            await QueueSendAsync(item);
            //await Task.Delay(300);//20241128升级缩小队列排队等待时间200变100
        }
        //await QueueSendAsync(item);
    }

    private async Task QueueSendAsync(ICan3vEntity item)
    {
        foreach (var (Client, Item) in _clients.Values)
        {
            await SendItemAsync(item, Client, Item);
        }
    }

    private Task ConcurrentSendAsync(ICan3vEntity item)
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



    private async Task SendItemAsync(ICan3vEntity item, ITcpClientService client, Canlanpz1Entity entry)
    {
        if (client.IsConnected && !string.IsNullOrEmpty(item.ZLZB))
        {

            var zlzb1 = item.ZLZB;
            await client.SendAsync(MessageHelper.ConvertFromHexString(item.ZLZB));

            _log1.SaveAsync(new Can11v1Entity()//存储发送记录
            {
                TIME = DateTime.Now,
                YID = item.ID,
                ZLDH = item.ZLDH,
                ZLMC = item.ZLMC,
                ZLZB = $"发送指令：",
                FHZ = $"{item.ZLZB}",
                CANJK = $"{entry.CANMC} {entry.CANIP}:{entry.CANPORT}",
                FHCD = item.FHCD,
                XYID = item.XYBH,
                YHID = $"1"//获取发送用户id
            });


            if (item.FHCD > 0)
            {
                var receiveData = await client.Receive(d =>
                {
                    return d.Length < item.FHCD ? -1 : item.FHCD;
                }, CancellationToken.None);

                // 解包
                if (receiveData.Count() == item.FHCD)
                {
                    var message = MessageHelper.ConvertToHexString(receiveData.ToArray());
                    //把接收到的数据保存到数据库中
                    var me2 = message.Replace(" ", "");

                    var apidcan = item.APID;
                    var fsid = _xybh;

                    // 先解析数据包，再解包
                    // 转换 2 进制
                    var data = new StringBuilder();
                    var id = "";
                    for (int i = 0; i < me2.Length; i += 26)
                    {
                        var segs = me2.Substring(i, 26);
                        var segString = segs[10..];
                        id = segs[2..10];
                        for (int index = 0; index < segString.Length; index += 2)
                        {
                            data.Append(Convert.ToString(Convert.ToInt32(segString.Substring(index, 2), 16), 2).PadLeft(8, '0'));
                        }
                    }

                    var binDataString = data.ToString();
                    var zldh = "";
                    var apid16 = "";
                    var apidysz = "";

                    if (fsid == "8")
                    {

                        apidysz = me2.Substring(14, 2); //用来区分数据包返回值属于APID 单帧


                        if (apidysz == "FE")
                        {

                            zldh = $"APID_00{me2.Substring(14, 2)}";
                        }
                        else if (apidysz == "FD")
                        {
                            zldh = $"APID_00{me2.Substring(14, 2)}";
                        }
                        else
                        {
                            zldh = $"APID_00FF";

                        }

                    }
                    else if (fsid == "9")
                    {
                        apidysz = me2.Substring(16, 2); //用来区分数据包返回值属于APID 单帧
                        if (apidysz == "C0" || apidysz == "C3" || apidysz == "C4" || apidysz == "C7" || apidysz == "C8" || apidysz == "C9" || apidysz == "CA")
                        {
                            zldh = $"APID_00{me2.Substring(16, 2)}";
                        }
                        else
                        {
                            zldh = $"APID_00{me2.Substring(12, 2)}";
                        }

                    }
                    else if (fsid == "7")
                    {
                        apidysz = me2.Substring(16, 2); //用来区分数据包返回值属于APID 单帧

                        zldh = $"APID_00{me2.Substring(16, 2)}";


                    }

                    else
                    {


                        if (id == "00000310")//区分 单帧还是 多帧
                        {
                            apidysz = binDataString.Substring(0, 16); //用来区分数据包返回值属于APID 单帧
                        }
                        else if (id == "00000783" || id == "00000782" || id == "00000787")//海哨1号 600W 20241102
                        {
                            apidysz = binDataString.Substring(24, 8); //用来区分数据包返回值属于APID  多帧
                        }
                        else if (id == "03FF7260")
                        {
                            apidysz = binDataString.Substring(0, 32); //用来区分数据包返回值属于APID  多帧
                        }
                        else if (id == "0000030B")//灵知06星 20241009
                        {
                            apidysz = binDataString.Substring(16, 16); //用来区分数据包返回值属于APID  多帧
                        }
                        else if (id == "0000078B" || id == "0000078F")//海哨1号400W 20241030
                        {
                            apidysz = binDataString.Substring(24, 8); //用来区分数据包返回值属于APID  多帧
                        }

                        else
                        {
                            apidysz = binDataString.Substring(16, 16); //用来区分数据包返回值属于APID  多帧
                        }

                        apid16 = $"00 {Convert.ToInt32(apidysz, 2).ToString("X2")}";//转换16进制
                        zldh = $"APID_00{Convert.ToInt32(apidysz, 2).ToString("X2")}";


                    }
                    //获取帧ID1 ~ ID0   单帧 00



                    _log1.SaveAsync(new Can11v1Entity()//存储返回数据
                    {
                        TIME = DateTime.Now,
                        YID = item.ID,
                        ZLDH = zldh,
                        ZLMC = item.ZLMC,
                        CANJK = $"{entry.CANMC} {entry.CANIP}:{entry.CANPORT}",
                        ZLZB = $"返回指令：",
                        FHZ = message,
                        FHCD = item.FHCD,
                        XYID = item.XYBH,
                        YHID = $"1"//获取发送用户id
                    });

                    //lastMessage = message;
                    // 解包
                    //_ = Task.Run(() => UnpackageMessage(message.Replace(" ", "")));//异步解包
                    UnpackageMessage(message.Replace(" ", ""));//同步解包

                }
            }
            else
            {
                _log1.SaveAsync(new Can11v1Entity()
                {
                    TIME = DateTime.Now,
                    YID = item.ID,
                    ZLDH = item.ZLDH,
                    ZLMC = item.ZLMC,
                    ZLZB = $"发送指令：",
                    FHZ = $"{item.ZLZB}",
                    CANJK = $"{entry.CANMC} {entry.CANIP}:{entry.CANPORT}",
                    XYID = item.XYBH,
                    YHID = $"1"//获取发送用户id
                });
            }
        }
    }


    private void UnpackageMessage(string message)
    {

        //获取实时显示C0 
        var can1v1Item = Can1v1Items.Last();
        //获取实时显示C0 
        var can1v2Item = Can1v2Items.Last();
        //获取实时显示C0 
        var can1v3Item = Can1v3Items.Last();
        //获取实时显示C0 
        var can1v4Item = Can1v4Items.Last();
        //获取实时显示C0 
        var can1v5Item = Can1v5Items.Last();
        //获取实时显示C0 
        var can1v6Item = Can1v6Items.Last();
        //获取实时显示C0 
        var can1v7Item = Can1v7Items.Last();
        //获取实时显示C0 
        var can1v8Item = Can1v8Items.Last();
        //获取实时显示C0 
        var can1v9Item = Can1v9Items.Last();
        //获取实时显示C3 
        var can2v1Item = Can2v1Items.Last();
        //获取实时显示C3 
        var can2v2Item = Can2v2Items.Last();
        //获取实时显示C3 
        var can2v3Item = Can2v3Items.Last();
        //获取实时显示C3 
        var can2v4Item = Can2v4Items.Last();
        //获取实时显示C3 
        var can2v5Item = Can2v5Items.Last();
        //获取实时显示C3 
        var can2v6Item = Can2v6Items.Last();
        //获取实时显示C3 
        var can2v8Item = Can2v8Items.Last();
        //获取实时显示C3 
        var can2v9Item = Can2v9Items.Last();
        //获取实时显示C4 
        var can6v1Item = Can6v1Items.Last();
        //获取实时显示C4 
        var can6v3Item = Can6v3Items.Last();
        //获取实时显示C4 
        var can6v5Item = Can6v5Items.Last();
        //获取实时显示C4 
        var can6v9Item = Can6v9Items.Last();
        //获取实时显示C7
        var can7v1Item = Can7v1Items.Last();
        //获取实时显示C7
        var can7v2Item = Can7v2Items.Last();
        //获取实时显示C7
        var can7v5Item = Can7v5Items.Last();
        //获取实时显示C7
        var can7v9Item = Can7v9Items.Last();

        //获取实时显示C8
        var can8v1Item = Can8v1Items.Last();
        //获取实时显示C8
        var can8v2Item = Can8v2Items.Last();
        //获取实时显示C8
        var can8v3Item = Can8v3Items.Last();
        //获取实时显示C8
        var can8v5Item = Can8v5Items.Last();
        //获取实时显示C8
        var can8v6Item = Can8v6Items.Last();
        //获取实时显示C8
        var can8v9Item = Can8v9Items.Last();
        //获取实时显示C9
        var can9v2Item = Can9v2Items.Last();
        //获取实时显示C9
        var can9v5Item = Can9v5Items.Last();
        //获取实时显示C1
        var can10v9Item = Can10v9Items.Last();

        //获取实时显示CA
        var can12v1Item = Can12v1Items.Last();
        //获取实时显示CA
        var can12v2Item = Can12v2Items.Last();
        //获取实时显示CA
        var can12v5Item = Can12v5Items.Last();
        //获取实时显示CA
        var can12v6Item = Can12v6Items.Last();
        //获取实时显示CA
        var can12v8Item = Can12v8Items.Last();
        //获取实时显示CA
        var can12v9Item = Can12v9Items.Last();


        //获取帧ID1 ~ ID0   单帧 00

        var apidysz = "";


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
        var me2 = message.Replace(" ", "");

        if (id == "00000310")//区分 单帧还是 多帧
        {
            apidysz = binDataString.Substring(0, 16); //用来区分数据包返回值属于APID 单帧
        }
        else if (id == "00000783" || id == "00000782" || id == "00000787")//海哨1号 600W 20241102
        {
            apidysz = binDataString.Substring(24, 8); //用来区分数据包返回值属于APID  多帧
        }
        else if (id == "03FF7260")
        {
            apidysz = binDataString.Substring(0, 32); //用来区分数据包返回值属于APID  多帧
        }
        else if (id == "0000030B")//灵知06星 20241009
        {
            apidysz = binDataString.Substring(16, 16); //用来区分数据包返回值属于APID  多帧
        }
        else if (id == "0000078B" || id == "0000078F")//海哨1号400W 20241030
        {
            apidysz = binDataString.Substring(24, 8); //用来区分数据包返回值属于APID  多帧
        }

        else
        {
            apidysz = binDataString.Substring(16, 16); //用来区分数据包返回值属于APID  多帧
        }
        var apid16 = Convert.ToString(Convert.ToInt32(apidysz, 2), 16);//转换16进制


        //根据选择协议执行 20241010
        var fsid = _xybh;

        if (fsid == "8")//C1 工作APIID 巡检包 C1
        {
            //获取实时显示C0 
            var can10v1Item = Can10v1Items.Last();
            //获取协议ID
            var xyid1c1 = can10v1Item.XYID;
            apidysz = me2.Substring(14, 2); //用来区分数据包返回值属于APID 单帧


            if (apidysz == "FE")//查询包1
            {
                if (binDataString.Length < (can2v8Item.bitsLength + can2v8Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can2v8Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                    item.Time = DateTime.Now;
                }
                // 批量更新数据库
                _can2v8Service.Update(Can2v8Items);
                //存储历史LOG记录

                Canlog4v8Entity log = new();
                log.APID_00FE = Can2v8Items[0].GCZ;
                log.DataLen = Can2v8Items[1].GCZ;
                log.TMT = Can2v8Items[2].GCZ;
                log.D1 = Can2v8Items[3].GCZ;
                log.D2_1 = Can2v8Items[4].GCZ;
                log.D2_2 = Can2v8Items[5].GCZ;
                log.D3 = Can2v8Items[6].GCZ;
                log.D4 = Can2v8Items[7].GCZ;
                log.W1W2 = Can2v8Items[8].GCZ;
                log.W3W4 = Can2v8Items[9].GCZ;
                log.W5W6 = Can2v8Items[10].GCZ;
                log.W7W8 = Can2v8Items[11].GCZ;
                log.W9W10 = Can2v8Items[12].GCZ;
                log.W11W12 = Can2v8Items[13].GCZ;
                log.W13W14 = Can2v8Items[14].GCZ;
                log.W15W16 = Can2v8Items[15].GCZ;
                log.W17W18 = Can2v8Items[16].GCZ;
                log.W19W20 = Can2v8Items[17].GCZ;
                log.W21W22 = Can2v8Items[18].GCZ;
                log.W23W24 = Can2v8Items[19].GCZ;
                log.W25W26 = Can2v8Items[20].GCZ;
                log.W27W28 = Can2v8Items[21].GCZ;
                log.W29W30 = Can2v8Items[22].GCZ;
                log.W31W32 = Can2v8Items[23].GCZ;
                log.W33W34 = Can2v8Items[24].GCZ;
                log.W35W36 = Can2v8Items[25].GCZ;
                log.W37W38 = Can2v8Items[26].GCZ;
                log.W39W40 = Can2v8Items[27].GCZ;
                log.W41W42 = Can2v8Items[28].GCZ;
                log.W43W44 = Can2v8Items[29].GCZ;
                log.W45W46 = Can2v8Items[30].GCZ;
                log.W47W48 = Can2v8Items[31].GCZ;
                log.W49W50 = Can2v8Items[32].GCZ;
                log.W51W52 = Can2v8Items[33].GCZ;
                log.W53W54 = Can2v8Items[34].GCZ;
                log.W55W56 = Can2v8Items[35].GCZ;
                log.W57W58 = Can2v8Items[36].GCZ;
                log.W59W60 = Can2v8Items[37].GCZ;
                log.W61W62 = Can2v8Items[38].GCZ;
                log.W63W64 = Can2v8Items[39].GCZ;
                log.W65W66 = Can2v8Items[40].GCZ;
                log.W67W68 = Can2v8Items[41].GCZ;
                log.W69W70 = Can2v8Items[42].GCZ;
                log.W71W72 = Can2v8Items[43].GCZ;
                log.W73W74 = Can2v8Items[44].GCZ;
                log.W75W76 = Can2v8Items[45].GCZ;
                log.W77W78 = Can2v8Items[46].GCZ;
                log.W79W80 = Can2v8Items[47].GCZ;
                log.W81W82 = Can2v8Items[48].GCZ;
                log.W83W84 = Can2v8Items[49].GCZ;
                log.W85W86 = Can2v8Items[50].GCZ;
                log.W87W88 = Can2v8Items[51].GCZ;
                log.W89W90 = Can2v8Items[52].GCZ;
                log.W91W92 = Can2v8Items[53].GCZ;
                log.W93W94 = Can2v8Items[54].GCZ;
                log.W95W96 = Can2v8Items[55].GCZ;
                log.W97W98 = Can2v8Items[56].GCZ;
                log.W99W100 = Can2v8Items[57].GCZ;
                log.W101W102 = Can2v8Items[58].GCZ;
                log.W103W104 = Can2v8Items[59].GCZ;
                log.W105W106 = Can2v8Items[60].GCZ;
                log.W107W108 = Can2v8Items[61].GCZ;
                log.W109W110 = Can2v8Items[62].GCZ;
                log.W111W112 = Can2v8Items[63].GCZ;
                log.W113W114 = Can2v8Items[64].GCZ;
                log.W115W116 = Can2v8Items[65].GCZ;
                log.W117W118 = Can2v8Items[66].GCZ;
                log.W119W120 = Can2v8Items[67].GCZ;
                log.SUM = Can2v8Items[68].GCZ;

                log.Time = DateTime.Now;
                _canlog4v8Service.SaveAsync(log);



            }
            else if (apidysz == "FD")//标定参数
            {
                if (binDataString.Length < (can12v8Item.bitsLength + can12v8Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can12v8Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                    item.Time = DateTime.Now;
                }
                // 批量更新数据库
                _can12v8Service.Update(Can12v8Items);
                //存储历史LOG记录

                Canlog7v8Entity log = new();
                log.APID_00FD = Can12v8Items[0].GCZ;
                log.DataLen = Can12v8Items[1].GCZ;
                log.TMT = Can12v8Items[2].GCZ;
                log.D1 = Can12v8Items[3].GCZ;
                log.D2_1 = Can12v8Items[4].GCZ;
                log.D2_2 = Can12v8Items[5].GCZ;
                log.D3 = Can12v8Items[6].GCZ;
                log.D4 = Can12v8Items[7].GCZ;
                log.W1W2W3W4 = Can12v8Items[8].GCZ;
                log.W5W6W7W8 = Can12v8Items[9].GCZ;
                log.W9W10W11W12 = Can12v8Items[10].GCZ;
                log.W13W14W15W16 = Can12v8Items[11].GCZ;
                log.W17W18W19W20 = Can12v8Items[12].GCZ;
                log.W21W22W23W24 = Can12v8Items[13].GCZ;
                log.W25W26W27W28 = Can12v8Items[14].GCZ;
                log.W29W30W31W32 = Can12v8Items[15].GCZ;
                log.W33W34W35W36 = Can12v8Items[16].GCZ;
                log.W37W38W39W40 = Can12v8Items[17].GCZ;
                log.W41W42W43W44 = Can12v8Items[18].GCZ;
                log.W45W46W47W48 = Can12v8Items[19].GCZ;
                log.W49W50W51W52 = Can12v8Items[20].GCZ;
                log.W53W54W55W56 = Can12v8Items[21].GCZ;
                log.W57W58W59W60 = Can12v8Items[22].GCZ;
                log.W61W62W63W64 = Can12v8Items[23].GCZ;
                log.W65W66W67W68 = Can12v8Items[24].GCZ;
                log.W69W70W71W72 = Can12v8Items[25].GCZ;
                log.W73W74W75W76 = Can12v8Items[26].GCZ;
                log.W77W78W79W80 = Can12v8Items[27].GCZ;
                log.W81W82W83W84 = Can12v8Items[28].GCZ;
                log.W85W86W87W88 = Can12v8Items[29].GCZ;
                log.W89W90W91W92 = Can12v8Items[30].GCZ;
                log.W93W94W95W96 = Can12v8Items[31].GCZ;
                log.W97W98W99W100 = Can12v8Items[32].GCZ;
                log.W101W102W103W104 = Can12v8Items[33].GCZ;
                log.W105W106W107W108 = Can12v8Items[34].GCZ;
                log.W109W110W111W112 = Can12v8Items[35].GCZ;
                log.W113W114W115W116 = Can12v8Items[36].GCZ;
                log.W117W118W119W120 = Can12v8Items[37].GCZ;
                log.W121W122W123W124 = Can12v8Items[38].GCZ;
                log.W125W126W127W128 = Can12v8Items[39].GCZ;
                log.W129W130W131W132 = Can12v8Items[40].GCZ;
                log.W133W134W135W136 = Can12v8Items[41].GCZ;
                log.W137W138W139W140 = Can12v8Items[42].GCZ;
                log.W141W142W143W144 = Can12v8Items[43].GCZ;
                log.W145W146W147W148 = Can12v8Items[44].GCZ;
                log.W149W150W151W152 = Can12v8Items[45].GCZ;
                log.W153 = Can12v8Items[46].GCZ;




                log.Time = DateTime.Now;
                _canlog7v8Service.SaveAsync(log);
            }
            else//遥测查询FF
            {
                if (binDataString.Length < (can1v8Item.bitsLength + can1v8Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can1v8Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                    else if (cllx == "21" || cllx == "31" || cllx == "29")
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
                _can1v8Service.Update(Can1v8Items);

                //存储历史LOG记录

                Canlog1v8Entity log = new();
                log.APID_00FF = Can1v8Items[0].GCZ;
                log.TMT = Can1v8Items[1].GCZ;
                log.D1 = Can1v8Items[2].GCZ;
                log.D2_1 = Can1v8Items[3].GCZ;
                log.D2_2 = Can1v8Items[4].GCZ;
                log.D3 = Can1v8Items[5].GCZ;
                log.D4 = Can1v8Items[6].GCZ;
                log.W1W2 = Can1v8Items[7].GCZ;
                log.W3W4 = Can1v8Items[8].GCZ;
                log.W5W6 = Can1v8Items[9].GCZ;
                log.W7W8 = Can1v8Items[10].GCZ;
                log.W9W10 = Can1v8Items[11].GCZ;
                log.W11W12 = Can1v8Items[12].GCZ;
                log.W13W14 = Can1v8Items[13].GCZ;
                log.W15W16 = Can1v8Items[14].GCZ;
                log.W17 = Can1v8Items[15].GCZ;
                log.W18_b7 = Can1v8Items[16].GCZ;
                log.W18_b6 = Can1v8Items[17].GCZ;
                log.W18_b5 = Can1v8Items[18].GCZ;
                log.W18_b4 = Can1v8Items[19].GCZ;
                log.W18_b3 = Can1v8Items[20].GCZ;
                log.W18_b2 = Can1v8Items[21].GCZ;
                log.W18_b1 = Can1v8Items[22].GCZ;
                log.W18_b0 = Can1v8Items[23].GCZ;
                log.W19_b7b4 = Can1v8Items[24].GCZ;
                log.W19_b3b0 = Can1v8Items[25].GCZ;
                log.W20 = Can1v8Items[26].GCZ;
                log.W21 = Can1v8Items[27].GCZ;
                log.W22_b7b4 = Can1v8Items[28].GCZ;
                log.W22_b3b0 = Can1v8Items[29].GCZ;
                log.W23_b7b4 = Can1v8Items[30].GCZ;
                log.W23_b3b0 = Can1v8Items[31].GCZ;
                log.W24 = Can1v8Items[32].GCZ;
                log.W25 = Can1v8Items[33].GCZ;
                log.W26_b7 = Can1v8Items[34].GCZ;
                log.W26_b6 = Can1v8Items[35].GCZ;
                log.W26_b5 = Can1v8Items[36].GCZ;
                log.W26_b4 = Can1v8Items[37].GCZ;
                log.W26_b3 = Can1v8Items[38].GCZ;
                log.W26_b2 = Can1v8Items[39].GCZ;
                log.W26_b1 = Can1v8Items[40].GCZ;
                log.W26_b0 = Can1v8Items[41].GCZ;
                log.W27_b7 = Can1v8Items[42].GCZ;
                log.W27_b6 = Can1v8Items[43].GCZ;
                log.W27_b5 = Can1v8Items[44].GCZ;
                log.W27_b4 = Can1v8Items[45].GCZ;
                log.W27_b3 = Can1v8Items[46].GCZ;
                log.W27_b2 = Can1v8Items[47].GCZ;
                log.W27_b1 = Can1v8Items[48].GCZ;
                log.W27_b0 = Can1v8Items[49].GCZ;
                log.W28W29 = Can1v8Items[50].GCZ;
                log.W30W31 = Can1v8Items[51].GCZ;
                log.W32W33 = Can1v8Items[52].GCZ;
                log.W34W35 = Can1v8Items[53].GCZ;
                log.W36W37 = Can1v8Items[54].GCZ;
                log.W38W39 = Can1v8Items[55].GCZ;
                log.W40W41 = Can1v8Items[56].GCZ;
                log.W42W43 = Can1v8Items[57].GCZ;
                log.W44_b7 = Can1v8Items[58].GCZ;
                log.W44_b6 = Can1v8Items[59].GCZ;
                log.W44_b5 = Can1v8Items[60].GCZ;
                log.W44_b4 = Can1v8Items[61].GCZ;
                log.W44_b3 = Can1v8Items[62].GCZ;
                log.W44_b2 = Can1v8Items[63].GCZ;
                log.W44_b1 = Can1v8Items[64].GCZ;
                log.W44_b0 = Can1v8Items[65].GCZ;
                log.W45_b7 = Can1v8Items[66].GCZ;
                log.W45_b6 = Can1v8Items[67].GCZ;
                log.W45_b5 = Can1v8Items[68].GCZ;
                log.W45_b4 = Can1v8Items[69].GCZ;
                log.W45_b3 = Can1v8Items[70].GCZ;
                log.W45_b2 = Can1v8Items[71].GCZ;
                log.W45_b1 = Can1v8Items[72].GCZ;
                log.W45_b0 = Can1v8Items[73].GCZ;
                log.W46_b7 = Can1v8Items[74].GCZ;
                log.W46_b6 = Can1v8Items[75].GCZ;
                log.W46_b5 = Can1v8Items[76].GCZ;
                log.W46_b4 = Can1v8Items[77].GCZ;
                log.W46_b3 = Can1v8Items[78].GCZ;
                log.W46_b2 = Can1v8Items[79].GCZ;
                log.W46_b1 = Can1v8Items[80].GCZ;
                log.W46_b0 = Can1v8Items[81].GCZ;
                log.W47_b7 = Can1v8Items[82].GCZ;
                log.W47_b6 = Can1v8Items[83].GCZ;
                log.W47_b5 = Can1v8Items[84].GCZ;
                log.W47_b4 = Can1v8Items[85].GCZ;
                log.W47_b3 = Can1v8Items[86].GCZ;
                log.W47_b2 = Can1v8Items[87].GCZ;
                log.W47_b1 = Can1v8Items[88].GCZ;
                log.W47_b0 = Can1v8Items[89].GCZ;
                log.W48_b7b6 = Can1v8Items[90].GCZ;
                log.W48_b5b4 = Can1v8Items[91].GCZ;
                log.W48_b3b2 = Can1v8Items[92].GCZ;
                log.W48_b1 = Can1v8Items[93].GCZ;
                log.W48_b0 = Can1v8Items[94].GCZ;
                log.W49_b7 = Can1v8Items[95].GCZ;
                log.W49_b6 = Can1v8Items[96].GCZ;
                log.W49_b5 = Can1v8Items[97].GCZ;
                log.W49_b4b3 = Can1v8Items[98].GCZ;
                log.W49_b2b0 = Can1v8Items[99].GCZ;
                log.W50_b7 = Can1v8Items[100].GCZ;
                log.W50_b6 = Can1v8Items[101].GCZ;
                log.W50_b5 = Can1v8Items[102].GCZ;
                log.W50_b4 = Can1v8Items[103].GCZ;
                log.W50_b3 = Can1v8Items[104].GCZ;
                log.W50_b2 = Can1v8Items[105].GCZ;
                log.W50_b1 = Can1v8Items[106].GCZ;
                log.W50_b0 = Can1v8Items[107].GCZ;
                log.W51_b7 = Can1v8Items[108].GCZ;
                log.W51_b6 = Can1v8Items[109].GCZ;
                log.W51_b5 = Can1v8Items[110].GCZ;
                log.W51_b4 = Can1v8Items[111].GCZ;
                log.W51_b3 = Can1v8Items[112].GCZ;
                log.W51_b2 = Can1v8Items[113].GCZ;
                log.W51_b1 = Can1v8Items[114].GCZ;
                log.W51_b0 = Can1v8Items[115].GCZ;
                log.W52_b7 = Can1v8Items[116].GCZ;
                log.W52_b6 = Can1v8Items[117].GCZ;
                log.W52_b5 = Can1v8Items[118].GCZ;
                log.W52_b4 = Can1v8Items[119].GCZ;
                log.W52_b3 = Can1v8Items[120].GCZ;
                log.W52_b2 = Can1v8Items[121].GCZ;
                log.W52_b1 = Can1v8Items[122].GCZ;
                log.W52_b0 = Can1v8Items[123].GCZ;
                log.W53_b7 = Can1v8Items[124].GCZ;
                log.W53_b6 = Can1v8Items[125].GCZ;
                log.W53_b5 = Can1v8Items[126].GCZ;
                log.W53_b4 = Can1v8Items[127].GCZ;
                log.W53_b3 = Can1v8Items[128].GCZ;
                log.W53_b2 = Can1v8Items[129].GCZ;
                log.W53_b1 = Can1v8Items[130].GCZ;
                log.W53_b0 = Can1v8Items[131].GCZ;
                log.W54 = Can1v8Items[132].GCZ;
                log.W55_b7b3 = Can1v8Items[133].GCZ;
                log.W55_b2 = Can1v8Items[134].GCZ;
                log.W55_b1 = Can1v8Items[135].GCZ;
                log.W55_b0 = Can1v8Items[136].GCZ;
                log.W56_b7 = Can1v8Items[137].GCZ;
                log.W56_b6 = Can1v8Items[138].GCZ;
                log.W56_b5 = Can1v8Items[139].GCZ;
                log.W56_b4 = Can1v8Items[140].GCZ;
                log.W56_b3 = Can1v8Items[141].GCZ;
                log.W56_b2 = Can1v8Items[142].GCZ;
                log.W56_b1 = Can1v8Items[143].GCZ;
                log.W56_b0 = Can1v8Items[144].GCZ;
                log.SUM = Can1v8Items[145].GCZ;

                log.APID_00FFDEC = Can1v8Items[0].YSZ10;
                log.TMTDEC = Can1v8Items[1].YSZ10;
                log.D1DEC = Can1v8Items[2].YSZ10;
                log.D2_1DEC = Can1v8Items[3].YSZ10;
                log.D2_2DEC = Can1v8Items[4].YSZ10;
                log.D3DEC = Can1v8Items[5].YSZ10;
                log.D4DEC = Can1v8Items[6].YSZ10;
                log.W1W2DEC = Can1v8Items[7].YSZ10;
                log.W3W4DEC = Can1v8Items[8].YSZ10;
                log.W5W6DEC = Can1v8Items[9].YSZ10;
                log.W7W8DEC = Can1v8Items[10].YSZ10;
                log.W9W10DEC = Can1v8Items[11].YSZ10;
                log.W11W12DEC = Can1v8Items[12].YSZ10;
                log.W13W14DEC = Can1v8Items[13].YSZ10;
                log.W15W16DEC = Can1v8Items[14].YSZ10;
                log.W17DEC = Can1v8Items[15].YSZ10;
                log.W18_b7DEC = Can1v8Items[16].YSZ10;
                log.W18_b6DEC = Can1v8Items[17].YSZ10;
                log.W18_b5DEC = Can1v8Items[18].YSZ10;
                log.W18_b4DEC = Can1v8Items[19].YSZ10;
                log.W18_b3DEC = Can1v8Items[20].YSZ10;
                log.W18_b2DEC = Can1v8Items[21].YSZ10;
                log.W18_b1DEC = Can1v8Items[22].YSZ10;
                log.W18_b0DEC = Can1v8Items[23].YSZ10;
                log.W19_b7b4DEC = Can1v8Items[24].YSZ10;
                log.W19_b3b0DEC = Can1v8Items[25].YSZ10;
                log.W20DEC = Can1v8Items[26].YSZ10;
                log.W21DEC = Can1v8Items[27].YSZ10;
                log.W22_b7b4DEC = Can1v8Items[28].YSZ10;
                log.W22_b3b0DEC = Can1v8Items[29].YSZ10;
                log.W23_b7b4DEC = Can1v8Items[30].YSZ10;
                log.W23_b3b0DEC = Can1v8Items[31].YSZ10;
                log.W24DEC = Can1v8Items[32].YSZ10;
                log.W25DEC = Can1v8Items[33].YSZ10;
                log.W26_b7DEC = Can1v8Items[34].YSZ10;
                log.W26_b6DEC = Can1v8Items[35].YSZ10;
                log.W26_b5DEC = Can1v8Items[36].YSZ10;
                log.W26_b4DEC = Can1v8Items[37].YSZ10;
                log.W26_b3DEC = Can1v8Items[38].YSZ10;
                log.W26_b2DEC = Can1v8Items[39].YSZ10;
                log.W26_b1DEC = Can1v8Items[40].YSZ10;
                log.W26_b0DEC = Can1v8Items[41].YSZ10;
                log.W27_b7DEC = Can1v8Items[42].YSZ10;
                log.W27_b6DEC = Can1v8Items[43].YSZ10;
                log.W27_b5DEC = Can1v8Items[44].YSZ10;
                log.W27_b4DEC = Can1v8Items[45].YSZ10;
                log.W27_b3DEC = Can1v8Items[46].YSZ10;
                log.W27_b2DEC = Can1v8Items[47].YSZ10;
                log.W27_b1DEC = Can1v8Items[48].YSZ10;
                log.W27_b0DEC = Can1v8Items[49].YSZ10;
                log.W28W29DEC = Can1v8Items[50].YSZ10;
                log.W30W31DEC = Can1v8Items[51].YSZ10;
                log.W32W33DEC = Can1v8Items[52].YSZ10;
                log.W34W35DEC = Can1v8Items[53].YSZ10;
                log.W36W37DEC = Can1v8Items[54].YSZ10;
                log.W38W39DEC = Can1v8Items[55].YSZ10;
                log.W40W41DEC = Can1v8Items[56].YSZ10;
                log.W42W43DEC = Can1v8Items[57].YSZ10;
                log.W44_b7DEC = Can1v8Items[58].YSZ10;
                log.W44_b6DEC = Can1v8Items[59].YSZ10;
                log.W44_b5DEC = Can1v8Items[60].YSZ10;
                log.W44_b4DEC = Can1v8Items[61].YSZ10;
                log.W44_b3DEC = Can1v8Items[62].YSZ10;
                log.W44_b2DEC = Can1v8Items[63].YSZ10;
                log.W44_b1DEC = Can1v8Items[64].YSZ10;
                log.W44_b0DEC = Can1v8Items[65].YSZ10;
                log.W45_b7DEC = Can1v8Items[66].YSZ10;
                log.W45_b6DEC = Can1v8Items[67].YSZ10;
                log.W45_b5DEC = Can1v8Items[68].YSZ10;
                log.W45_b4DEC = Can1v8Items[69].YSZ10;
                log.W45_b3DEC = Can1v8Items[70].YSZ10;
                log.W45_b2DEC = Can1v8Items[71].YSZ10;
                log.W45_b1DEC = Can1v8Items[72].YSZ10;
                log.W45_b0DEC = Can1v8Items[73].YSZ10;
                log.W46_b7DEC = Can1v8Items[74].YSZ10;
                log.W46_b6DEC = Can1v8Items[75].YSZ10;
                log.W46_b5DEC = Can1v8Items[76].YSZ10;
                log.W46_b4DEC = Can1v8Items[77].YSZ10;
                log.W46_b3DEC = Can1v8Items[78].YSZ10;
                log.W46_b2DEC = Can1v8Items[79].YSZ10;
                log.W46_b1DEC = Can1v8Items[80].YSZ10;
                log.W46_b0DEC = Can1v8Items[81].YSZ10;
                log.W47_b7DEC = Can1v8Items[82].YSZ10;
                log.W47_b6DEC = Can1v8Items[83].YSZ10;
                log.W47_b5DEC = Can1v8Items[84].YSZ10;
                log.W47_b4DEC = Can1v8Items[85].YSZ10;
                log.W47_b3DEC = Can1v8Items[86].YSZ10;
                log.W47_b2DEC = Can1v8Items[87].YSZ10;
                log.W47_b1DEC = Can1v8Items[88].YSZ10;
                log.W47_b0DEC = Can1v8Items[89].YSZ10;
                log.W48_b7b6DEC = Can1v8Items[90].YSZ10;
                log.W48_b5b4DEC = Can1v8Items[91].YSZ10;
                log.W48_b3b2DEC = Can1v8Items[92].YSZ10;
                log.W48_b1DEC = Can1v8Items[93].YSZ10;
                log.W48_b0DEC = Can1v8Items[94].YSZ10;
                log.W49_b7DEC = Can1v8Items[95].YSZ10;
                log.W49_b6DEC = Can1v8Items[96].YSZ10;
                log.W49_b5DEC = Can1v8Items[97].YSZ10;
                log.W49_b4b3DEC = Can1v8Items[98].YSZ10;
                log.W49_b2b0DEC = Can1v8Items[99].YSZ10;
                log.W50_b7DEC = Can1v8Items[100].YSZ10;
                log.W50_b6DEC = Can1v8Items[101].YSZ10;
                log.W50_b5DEC = Can1v8Items[102].YSZ10;
                log.W50_b4DEC = Can1v8Items[103].YSZ10;
                log.W50_b3DEC = Can1v8Items[104].YSZ10;
                log.W50_b2DEC = Can1v8Items[105].YSZ10;
                log.W50_b1DEC = Can1v8Items[106].YSZ10;
                log.W50_b0DEC = Can1v8Items[107].YSZ10;
                log.W51_b7DEC = Can1v8Items[108].YSZ10;
                log.W51_b6DEC = Can1v8Items[109].YSZ10;
                log.W51_b5DEC = Can1v8Items[110].YSZ10;
                log.W51_b4DEC = Can1v8Items[111].YSZ10;
                log.W51_b3DEC = Can1v8Items[112].YSZ10;
                log.W51_b2DEC = Can1v8Items[113].YSZ10;
                log.W51_b1DEC = Can1v8Items[114].YSZ10;
                log.W51_b0DEC = Can1v8Items[115].YSZ10;
                log.W52_b7DEC = Can1v8Items[116].YSZ10;
                log.W52_b6DEC = Can1v8Items[117].YSZ10;
                log.W52_b5DEC = Can1v8Items[118].YSZ10;
                log.W52_b4DEC = Can1v8Items[119].YSZ10;
                log.W52_b3DEC = Can1v8Items[120].YSZ10;
                log.W52_b2DEC = Can1v8Items[121].YSZ10;
                log.W52_b1DEC = Can1v8Items[122].YSZ10;
                log.W52_b0DEC = Can1v8Items[123].YSZ10;
                log.W53_b7DEC = Can1v8Items[124].YSZ10;
                log.W53_b6DEC = Can1v8Items[125].YSZ10;
                log.W53_b5DEC = Can1v8Items[126].YSZ10;
                log.W53_b4DEC = Can1v8Items[127].YSZ10;
                log.W53_b3DEC = Can1v8Items[128].YSZ10;
                log.W53_b2DEC = Can1v8Items[129].YSZ10;
                log.W53_b1DEC = Can1v8Items[130].YSZ10;
                log.W53_b0DEC = Can1v8Items[131].YSZ10;
                log.W54DEC = Can1v8Items[132].YSZ10;
                log.W55_b7b3DEC = Can1v8Items[133].YSZ10;
                log.W55_b2DEC = Can1v8Items[134].YSZ10;
                log.W55_b1DEC = Can1v8Items[135].YSZ10;
                log.W55_b0DEC = Can1v8Items[136].YSZ10;
                log.W56_b7DEC = Can1v8Items[137].YSZ10;
                log.W56_b6DEC = Can1v8Items[138].YSZ10;
                log.W56_b5DEC = Can1v8Items[139].YSZ10;
                log.W56_b4DEC = Can1v8Items[140].YSZ10;
                log.W56_b3DEC = Can1v8Items[141].YSZ10;
                log.W56_b2DEC = Can1v8Items[142].YSZ10;
                log.W56_b1DEC = Can1v8Items[143].YSZ10;
                log.W56_b0DEC = Can1v8Items[144].YSZ10;
                log.SUMDEC = Can1v8Items[145].YSZ10;

                log.Time = DateTime.Now;
                _canlog1v8Service.SaveAsync(log);
            }

        }
        else if (fsid == "9")//C1 工作APIID 巡检包 C1
        {

            //获取协议ID
            var xyid1c1 = can1v9Item.XYID;
            apidysz = me2.Substring(16, 2); //用来区分数据包返回值属于APID 单帧

            if (apidysz == "C0" || apidysz == "C3" || apidysz == "C4" || apidysz == "C7" || apidysz == "C8" || apidysz == "C9" || apidysz == "CA")
            {
                if (apidysz == "C0")
                {
                    if (binDataString.Length < (can1v9Item.bitsLength + can1v9Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can1v9Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                        else if (cllx == "21" || cllx == "31" || cllx == "29")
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
                    _can1v9Service.Update(Can1v9Items);
                    //存储历史LOG记录

                    Canlog1v9Entity log = new();
                    log.APID_00C0 = Can1v9Items[0].GCZ;
                    log.APID_00C0 = Can1v9Items[0].GCZ;
                    log.FHLEN_00C0 = Can1v9Items[1].GCZ;
                    log.TAPID_00C0 = Can1v9Items[2].GCZ;
                    log.SID_00C0 = Can1v9Items[3].GCZ;
                    log.CNT_00C0 = Can1v9Items[4].GCZ;
                    log.LEN_00C0 = Can1v9Items[5].GCZ;
                    log.TMT001 = Can1v9Items[6].GCZ;
                    log.TMT002 = Can1v9Items[7].GCZ;
                    log.TMT003 = Can1v9Items[8].GCZ;
                    log.TMT004 = Can1v9Items[9].GCZ;
                    log.TMT005 = Can1v9Items[10].GCZ;
                    log.TMT006 = Can1v9Items[11].GCZ;
                    log.TMT007 = Can1v9Items[12].GCZ;
                    log.TMT008 = Can1v9Items[13].GCZ;
                    log.TMT009 = Can1v9Items[14].GCZ;
                    log.TMT010 = Can1v9Items[15].GCZ;
                    log.TMT011 = Can1v9Items[16].GCZ;
                    log.TMT012 = Can1v9Items[17].GCZ;
                    log.TMT013 = Can1v9Items[18].GCZ;
                    log.TMT014_b7 = Can1v9Items[19].GCZ;
                    log.TMT014_b6 = Can1v9Items[20].GCZ;
                    log.TMT014_b5 = Can1v9Items[21].GCZ;
                    log.TMT014_b4 = Can1v9Items[22].GCZ;
                    log.TMT014_b3 = Can1v9Items[23].GCZ;
                    log.TMT014_b2 = Can1v9Items[24].GCZ;
                    log.TMT014_b1 = Can1v9Items[25].GCZ;
                    log.TMT014_b0 = Can1v9Items[26].GCZ;
                    log.TMT015_b7 = Can1v9Items[27].GCZ;
                    log.TMT015_b6 = Can1v9Items[28].GCZ;
                    log.TMT015_b5 = Can1v9Items[29].GCZ;
                    log.TMT015_b4 = Can1v9Items[30].GCZ;
                    log.TMT015_b3 = Can1v9Items[31].GCZ;
                    log.TMT015_b2 = Can1v9Items[32].GCZ;
                    log.TMT015_b1 = Can1v9Items[33].GCZ;
                    log.TMT015_b0 = Can1v9Items[34].GCZ;
                    log.TMT016_b7b6b5b4 = Can1v9Items[35].GCZ;
                    log.TMT016_b3 = Can1v9Items[36].GCZ;
                    log.TMT016_b2 = Can1v9Items[37].GCZ;
                    log.TMT016_b1 = Can1v9Items[38].GCZ;
                    log.TMT016_b0 = Can1v9Items[39].GCZ;
                    log.TMT017 = Can1v9Items[40].GCZ;
                    log.TMT018 = Can1v9Items[41].GCZ;
                    log.TMT019 = Can1v9Items[42].GCZ;
                    log.TMT020_b7 = Can1v9Items[43].GCZ;
                    log.TMT020_b6 = Can1v9Items[44].GCZ;
                    log.TMT020_b5 = Can1v9Items[45].GCZ;
                    log.TMT020_b4 = Can1v9Items[46].GCZ;
                    log.TMT020_b3 = Can1v9Items[47].GCZ;
                    log.TMT020_b2 = Can1v9Items[48].GCZ;
                    log.TMT020_b1 = Can1v9Items[49].GCZ;
                    log.TMT020_b0 = Can1v9Items[50].GCZ;
                    log.TMT021_b7 = Can1v9Items[51].GCZ;
                    log.TMT021_b6 = Can1v9Items[52].GCZ;
                    log.TMT021_b5 = Can1v9Items[53].GCZ;
                    log.TMT021_b4 = Can1v9Items[54].GCZ;
                    log.TMT021_b3 = Can1v9Items[55].GCZ;
                    log.TMT021_b2 = Can1v9Items[56].GCZ;
                    log.TMT021_b1 = Can1v9Items[57].GCZ;
                    log.TMT021_b0 = Can1v9Items[58].GCZ;
                    log.TMT022_b7 = Can1v9Items[59].GCZ;
                    log.TMT022_b6 = Can1v9Items[60].GCZ;
                    log.TMT022_b5 = Can1v9Items[61].GCZ;
                    log.TMT022_b4 = Can1v9Items[62].GCZ;
                    log.TMT022_b3 = Can1v9Items[63].GCZ;
                    log.TMT022_b2 = Can1v9Items[64].GCZ;
                    log.TMT022_b1 = Can1v9Items[65].GCZ;
                    log.TMT022_b0 = Can1v9Items[66].GCZ;
                    log.TMT023_b7 = Can1v9Items[67].GCZ;
                    log.TMT023_b6 = Can1v9Items[68].GCZ;
                    log.TMT023_b5 = Can1v9Items[69].GCZ;
                    log.TMT023_b4 = Can1v9Items[70].GCZ;
                    log.TMT023_b3 = Can1v9Items[71].GCZ;
                    log.TMT023_b2 = Can1v9Items[72].GCZ;
                    log.TMT023_b1 = Can1v9Items[73].GCZ;
                    log.TMT023_b0 = Can1v9Items[74].GCZ;
                    log.TMT024_b7b6 = Can1v9Items[75].GCZ;
                    log.TMT024_b5b4 = Can1v9Items[76].GCZ;
                    log.TMT024_b3b2 = Can1v9Items[77].GCZ;
                    log.TMT024_b1 = Can1v9Items[78].GCZ;
                    log.TMT024_b0 = Can1v9Items[79].GCZ;
                    log.TMT025 = Can1v9Items[80].GCZ;
                    log.TMT026 = Can1v9Items[81].GCZ;
                    log.TMT027 = Can1v9Items[82].GCZ;
                    log.TMT028_b7 = Can1v9Items[83].GCZ;
                    log.TMT028_b6 = Can1v9Items[84].GCZ;
                    log.TMT028_b5 = Can1v9Items[85].GCZ;
                    log.TMT028_b4b3 = Can1v9Items[86].GCZ;
                    log.TMT028_b2b1b0 = Can1v9Items[87].GCZ;
                    log.TMT029_b7 = Can1v9Items[88].GCZ;
                    log.TMT029_b6 = Can1v9Items[89].GCZ;
                    log.TMT029_b5 = Can1v9Items[90].GCZ;
                    log.TMT029_b4 = Can1v9Items[91].GCZ;
                    log.TMT029_b3 = Can1v9Items[92].GCZ;
                    log.TMT029_b2 = Can1v9Items[93].GCZ;
                    log.TMT029_b1 = Can1v9Items[94].GCZ;
                    log.TMT029_b0 = Can1v9Items[95].GCZ;
                    log.TMT030 = Can1v9Items[96].GCZ;

                    log.APID_00C0DEC = Can1v9Items[0].YSZ10;
                    log.FHLEN_00C0DEC = Can1v9Items[1].YSZ10;
                    log.TAPID_00C0DEC = Can1v9Items[2].YSZ10;
                    log.SID_00C0DEC = Can1v9Items[3].YSZ10;
                    log.CNT_00C0DEC = Can1v9Items[4].YSZ10;
                    log.LEN_00C0DEC = Can1v9Items[5].YSZ10;
                    log.TMT001DEC = Can1v9Items[6].YSZ10;
                    log.TMT002DEC = Can1v9Items[7].YSZ10;
                    log.TMT003DEC = Can1v9Items[8].YSZ10;
                    log.TMT004DEC = Can1v9Items[9].YSZ10;
                    log.TMT005DEC = Can1v9Items[10].YSZ10;
                    log.TMT006DEC = Can1v9Items[11].YSZ10;
                    log.TMT007DEC = Can1v9Items[12].YSZ10;
                    log.TMT008DEC = Can1v9Items[13].YSZ10;
                    log.TMT009DEC = Can1v9Items[14].YSZ10;
                    log.TMT010DEC = Can1v9Items[15].YSZ10;
                    log.TMT011DEC = Can1v9Items[16].YSZ10;
                    log.TMT012DEC = Can1v9Items[17].YSZ10;
                    log.TMT013DEC = Can1v9Items[18].YSZ10;
                    log.TMT014_b7DEC = Can1v9Items[19].YSZ10;
                    log.TMT014_b6DEC = Can1v9Items[20].YSZ10;
                    log.TMT014_b5DEC = Can1v9Items[21].YSZ10;
                    log.TMT014_b4DEC = Can1v9Items[22].YSZ10;
                    log.TMT014_b3DEC = Can1v9Items[23].YSZ10;
                    log.TMT014_b2DEC = Can1v9Items[24].YSZ10;
                    log.TMT014_b1DEC = Can1v9Items[25].YSZ10;
                    log.TMT014_b0DEC = Can1v9Items[26].YSZ10;
                    log.TMT015_b7DEC = Can1v9Items[27].YSZ10;
                    log.TMT015_b6DEC = Can1v9Items[28].YSZ10;
                    log.TMT015_b5DEC = Can1v9Items[29].YSZ10;
                    log.TMT015_b4DEC = Can1v9Items[30].YSZ10;
                    log.TMT015_b3DEC = Can1v9Items[31].YSZ10;
                    log.TMT015_b2DEC = Can1v9Items[32].YSZ10;
                    log.TMT015_b1DEC = Can1v9Items[33].YSZ10;
                    log.TMT015_b0DEC = Can1v9Items[34].YSZ10;
                    log.TMT016_b7b6b5b4DEC = Can1v9Items[35].YSZ10;
                    log.TMT016_b3DEC = Can1v9Items[36].YSZ10;
                    log.TMT016_b2DEC = Can1v9Items[37].YSZ10;
                    log.TMT016_b1DEC = Can1v9Items[38].YSZ10;
                    log.TMT016_b0DEC = Can1v9Items[39].YSZ10;
                    log.TMT017DEC = Can1v9Items[40].YSZ10;
                    log.TMT018DEC = Can1v9Items[41].YSZ10;
                    log.TMT019DEC = Can1v9Items[42].YSZ10;
                    log.TMT020_b7DEC = Can1v9Items[43].YSZ10;
                    log.TMT020_b6DEC = Can1v9Items[44].YSZ10;
                    log.TMT020_b5DEC = Can1v9Items[45].YSZ10;
                    log.TMT020_b4DEC = Can1v9Items[46].YSZ10;
                    log.TMT020_b3DEC = Can1v9Items[47].YSZ10;
                    log.TMT020_b2DEC = Can1v9Items[48].YSZ10;
                    log.TMT020_b1DEC = Can1v9Items[49].YSZ10;
                    log.TMT020_b0DEC = Can1v9Items[50].YSZ10;
                    log.TMT021_b7DEC = Can1v9Items[51].YSZ10;
                    log.TMT021_b6DEC = Can1v9Items[52].YSZ10;
                    log.TMT021_b5DEC = Can1v9Items[53].YSZ10;
                    log.TMT021_b4DEC = Can1v9Items[54].YSZ10;
                    log.TMT021_b3DEC = Can1v9Items[55].YSZ10;
                    log.TMT021_b2DEC = Can1v9Items[56].YSZ10;
                    log.TMT021_b1DEC = Can1v9Items[57].YSZ10;
                    log.TMT021_b0DEC = Can1v9Items[58].YSZ10;
                    log.TMT022_b7DEC = Can1v9Items[59].YSZ10;
                    log.TMT022_b6DEC = Can1v9Items[60].YSZ10;
                    log.TMT022_b5DEC = Can1v9Items[61].YSZ10;
                    log.TMT022_b4DEC = Can1v9Items[62].YSZ10;
                    log.TMT022_b3DEC = Can1v9Items[63].YSZ10;
                    log.TMT022_b2DEC = Can1v9Items[64].YSZ10;
                    log.TMT022_b1DEC = Can1v9Items[65].YSZ10;
                    log.TMT022_b0DEC = Can1v9Items[66].YSZ10;
                    log.TMT023_b7DEC = Can1v9Items[67].YSZ10;
                    log.TMT023_b6DEC = Can1v9Items[68].YSZ10;
                    log.TMT023_b5DEC = Can1v9Items[69].YSZ10;
                    log.TMT023_b4DEC = Can1v9Items[70].YSZ10;
                    log.TMT023_b3DEC = Can1v9Items[71].YSZ10;
                    log.TMT023_b2DEC = Can1v9Items[72].YSZ10;
                    log.TMT023_b1DEC = Can1v9Items[73].YSZ10;
                    log.TMT023_b0DEC = Can1v9Items[74].YSZ10;
                    log.TMT024_b7b6DEC = Can1v9Items[75].YSZ10;
                    log.TMT024_b5b4DEC = Can1v9Items[76].YSZ10;
                    log.TMT024_b3b2DEC = Can1v9Items[77].YSZ10;
                    log.TMT024_b1DEC = Can1v9Items[78].YSZ10;
                    log.TMT024_b0DEC = Can1v9Items[79].YSZ10;
                    log.TMT025DEC = Can1v9Items[80].YSZ10;
                    log.TMT026DEC = Can1v9Items[81].YSZ10;
                    log.TMT027DEC = Can1v9Items[82].YSZ10;
                    log.TMT028_b7DEC = Can1v9Items[83].YSZ10;
                    log.TMT028_b6DEC = Can1v9Items[84].YSZ10;
                    log.TMT028_b5DEC = Can1v9Items[85].YSZ10;
                    log.TMT028_b4b3DEC = Can1v9Items[86].YSZ10;
                    log.TMT028_b2b1b0DEC = Can1v9Items[87].YSZ10;
                    log.TMT029_b7DEC = Can1v9Items[88].YSZ10;
                    log.TMT029_b6DEC = Can1v9Items[89].YSZ10;
                    log.TMT029_b5DEC = Can1v9Items[90].YSZ10;
                    log.TMT029_b4DEC = Can1v9Items[91].YSZ10;
                    log.TMT029_b3DEC = Can1v9Items[92].YSZ10;
                    log.TMT029_b2DEC = Can1v9Items[93].YSZ10;
                    log.TMT029_b1DEC = Can1v9Items[94].YSZ10;
                    log.TMT029_b0DEC = Can1v9Items[95].YSZ10;
                    log.TMT030DEC = Can1v9Items[96].YSZ10;

                    log.Time = DateTime.Now;
                    _canlog1v9Service.SaveAsync(log);
                }
                else if (apidysz == "C3")
                {
                    if (binDataString.Length < (can2v9Item.bitsLength + can2v9Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can2v9Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                        else if (cllx == "21" || cllx == "31" || cllx == "29")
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
                    _can2v9Service.Update(Can2v9Items);
                    //存储历史LOG记录

                    Canlog4v9Entity log = new();
                    log.APID_00C3 = Can2v9Items[0].GCZ;
                    log.FHZLEN_00C3 = Can2v9Items[1].GCZ;
                    log.TAPID_00C3 = Can2v9Items[2].GCZ;
                    log.SID_00C3 = Can2v9Items[3].GCZ;
                    log.CNT_00C3 = Can2v9Items[4].GCZ;
                    log.LEN_00C3 = Can2v9Items[5].GCZ;
                    log.TMT301 = Can2v9Items[6].GCZ;
                    log.TMT302 = Can2v9Items[7].GCZ;
                    log.TMT303 = Can2v9Items[8].GCZ;
                    log.TMT304 = Can2v9Items[9].GCZ;
                    log.TMT305 = Can2v9Items[10].GCZ;
                    log.TMT306 = Can2v9Items[11].GCZ;
                    log.TMT307 = Can2v9Items[12].GCZ;
                    log.TMT308 = Can2v9Items[13].GCZ;
                    log.TMT309 = Can2v9Items[14].GCZ;
                    log.TMT310 = Can2v9Items[15].GCZ;
                    log.TMT311 = Can2v9Items[16].GCZ;
                    log.TMT312 = Can2v9Items[17].GCZ;
                    log.TMT313 = Can2v9Items[18].GCZ;
                    log.TMT314 = Can2v9Items[19].GCZ;
                    log.TMT315 = Can2v9Items[20].GCZ;
                    log.TMT316 = Can2v9Items[21].GCZ;
                    log.TMT317 = Can2v9Items[22].GCZ;

                    log.Time = DateTime.Now;
                    _canlog4v9Service.SaveAsync(log);
                }
                else if (apidysz == "C4")
                {
                    if (binDataString.Length < (can6v9Item.bitsLength + can6v9Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can6v9Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                        else if (cllx == "21" || cllx == "31" || cllx == "29")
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
                    _can6v9Service.Update(Can6v9Items);
                    //存储历史LOG记录

                    Canlog2v9Entity log = new();
                    log.APID_00C4 = Can6v9Items[0].GCZ;
                    log.FHLEN_00C4 = Can6v9Items[1].GCZ;
                    log.TAPID_00C4 = Can6v9Items[2].GCZ;
                    log.SID_00C4 = Can6v9Items[3].GCZ;
                    log.CNT_00C4 = Can6v9Items[4].GCZ;
                    log.LEN_00C4 = Can6v9Items[5].GCZ;
                    log.TMT101 = Can6v9Items[6].GCZ;
                    log.TMT102 = Can6v9Items[7].GCZ;
                    log.TMT103 = Can6v9Items[8].GCZ;
                    log.TMT104 = Can6v9Items[9].GCZ;
                    log.TMT105 = Can6v9Items[10].GCZ;
                    log.TMT106 = Can6v9Items[11].GCZ;
                    log.TMT107 = Can6v9Items[12].GCZ;
                    log.TMT108 = Can6v9Items[13].GCZ;
                    log.TMT109 = Can6v9Items[14].GCZ;
                    log.TMT110 = Can6v9Items[15].GCZ;
                    log.TMT111_b7 = Can6v9Items[16].GCZ;
                    log.TMT111_b6 = Can6v9Items[17].GCZ;
                    log.TMT111_b5 = Can6v9Items[18].GCZ;
                    log.TMT111_b4 = Can6v9Items[19].GCZ;
                    log.TMT111_b3 = Can6v9Items[20].GCZ;
                    log.TMT111_b2 = Can6v9Items[21].GCZ;
                    log.TMT111_b1 = Can6v9Items[22].GCZ;
                    log.TMT111_b0 = Can6v9Items[23].GCZ;
                    log.TMT112_b7 = Can6v9Items[24].GCZ;
                    log.TMT112_b6 = Can6v9Items[25].GCZ;
                    log.TMT112_b5 = Can6v9Items[26].GCZ;
                    log.TMT112_b4 = Can6v9Items[27].GCZ;
                    log.TMT112_b3 = Can6v9Items[28].GCZ;
                    log.TMT112_b2 = Can6v9Items[29].GCZ;
                    log.TMT112_b1 = Can6v9Items[30].GCZ;
                    log.TMT112_b0 = Can6v9Items[31].GCZ;
                    log.TMT113_b7 = Can6v9Items[32].GCZ;
                    log.TMT113_b6 = Can6v9Items[33].GCZ;
                    log.TMT113_b5 = Can6v9Items[34].GCZ;
                    log.TMT113_b4 = Can6v9Items[35].GCZ;
                    log.TMT113_b3 = Can6v9Items[36].GCZ;
                    log.TMT113_b2 = Can6v9Items[37].GCZ;
                    log.TMT113_b1 = Can6v9Items[38].GCZ;
                    log.TMT113_b0 = Can6v9Items[39].GCZ;
                    log.TMT114_b7 = Can6v9Items[40].GCZ;
                    log.TMT114_b6 = Can6v9Items[41].GCZ;
                    log.TMT114_b5 = Can6v9Items[42].GCZ;
                    log.TMT114_b4 = Can6v9Items[43].GCZ;
                    log.TMT114_b3 = Can6v9Items[44].GCZ;
                    log.TMT114_b2 = Can6v9Items[45].GCZ;
                    log.TMT114_b1 = Can6v9Items[46].GCZ;
                    log.TMT114_b0 = Can6v9Items[47].GCZ;
                    log.TMT115 = Can6v9Items[48].GCZ;
                    log.TMT116 = Can6v9Items[49].GCZ;
                    log.TMT117_b7 = Can6v9Items[50].GCZ;
                    log.TMT117_b6 = Can6v9Items[51].GCZ;
                    log.TMT117_b5 = Can6v9Items[52].GCZ;
                    log.TMT117_b4 = Can6v9Items[53].GCZ;
                    log.TMT117_b3 = Can6v9Items[54].GCZ;
                    log.TMT117_b2 = Can6v9Items[55].GCZ;
                    log.TMT117_b1 = Can6v9Items[56].GCZ;
                    log.TMT117_b0 = Can6v9Items[57].GCZ;
                    log.TMT118 = Can6v9Items[58].GCZ;
                    log.TMT119 = Can6v9Items[59].GCZ;
                    log.TMT120_b7 = Can6v9Items[60].GCZ;
                    log.TMT120_b6 = Can6v9Items[61].GCZ;
                    log.TMT120_b5 = Can6v9Items[62].GCZ;
                    log.TMT120_b4 = Can6v9Items[63].GCZ;
                    log.TMT120_b3 = Can6v9Items[64].GCZ;
                    log.TMT120_b2 = Can6v9Items[65].GCZ;
                    log.TMT120_b1 = Can6v9Items[66].GCZ;
                    log.TMT120_b0 = Can6v9Items[67].GCZ;
                    log.TMT121 = Can6v9Items[68].GCZ;
                    log.TMT122 = Can6v9Items[69].GCZ;
                    log.TMT123_b7b6b5 = Can6v9Items[70].GCZ;
                    log.TMT123_b4 = Can6v9Items[71].GCZ;
                    log.TMT123_b3 = Can6v9Items[72].GCZ;
                    log.TMT123_b2 = Can6v9Items[73].GCZ;
                    log.TMT123_b1 = Can6v9Items[74].GCZ;
                    log.TMT123_b0 = Can6v9Items[75].GCZ;
                    log.TMT124_b7 = Can6v9Items[76].GCZ;
                    log.TMT124_b6 = Can6v9Items[77].GCZ;
                    log.TMT124_b5 = Can6v9Items[78].GCZ;
                    log.TMT124_b4 = Can6v9Items[79].GCZ;
                    log.TMT124_b3 = Can6v9Items[80].GCZ;
                    log.TMT124_b2 = Can6v9Items[81].GCZ;
                    log.TMT124_b1 = Can6v9Items[82].GCZ;
                    log.TMT124_b0 = Can6v9Items[83].GCZ;
                    log.TMT125 = Can6v9Items[84].GCZ;
                    log.TMT126 = Can6v9Items[85].GCZ;
                    log.TMT127 = Can6v9Items[86].GCZ;
                    log.TMT128 = Can6v9Items[87].GCZ;
                    log.TMT129 = Can6v9Items[88].GCZ;
                    log.TMT130 = Can6v9Items[89].GCZ;
                    log.APID_00C4DEC = Can6v9Items[0].YSZ10;
                    log.FHLEN_00C4DEC = Can6v9Items[1].YSZ10;
                    log.TAPID_00C4DEC = Can6v9Items[2].YSZ10;
                    log.SID_00C4DEC = Can6v9Items[3].YSZ10;
                    log.CNT_00C4DEC = Can6v9Items[4].YSZ10;
                    log.LEN_00C4DEC = Can6v9Items[5].YSZ10;
                    log.TMT101DEC = Can6v9Items[6].YSZ10;
                    log.TMT102DEC = Can6v9Items[7].YSZ10;
                    log.TMT103DEC = Can6v9Items[8].YSZ10;
                    log.TMT104DEC = Can6v9Items[9].YSZ10;
                    log.TMT105DEC = Can6v9Items[10].YSZ10;
                    log.TMT106DEC = Can6v9Items[11].YSZ10;
                    log.TMT107DEC = Can6v9Items[12].YSZ10;
                    log.TMT108DEC = Can6v9Items[13].YSZ10;
                    log.TMT109DEC = Can6v9Items[14].YSZ10;
                    log.TMT110DEC = Can6v9Items[15].YSZ10;
                    log.TMT111_b7DEC = Can6v9Items[16].YSZ10;
                    log.TMT111_b6DEC = Can6v9Items[17].YSZ10;
                    log.TMT111_b5DEC = Can6v9Items[18].YSZ10;
                    log.TMT111_b4DEC = Can6v9Items[19].YSZ10;
                    log.TMT111_b3DEC = Can6v9Items[20].YSZ10;
                    log.TMT111_b2DEC = Can6v9Items[21].YSZ10;
                    log.TMT111_b1DEC = Can6v9Items[22].YSZ10;
                    log.TMT111_b0DEC = Can6v9Items[23].YSZ10;
                    log.TMT112_b7DEC = Can6v9Items[24].YSZ10;
                    log.TMT112_b6DEC = Can6v9Items[25].YSZ10;
                    log.TMT112_b5DEC = Can6v9Items[26].YSZ10;
                    log.TMT112_b4DEC = Can6v9Items[27].YSZ10;
                    log.TMT112_b3DEC = Can6v9Items[28].YSZ10;
                    log.TMT112_b2DEC = Can6v9Items[29].YSZ10;
                    log.TMT112_b1DEC = Can6v9Items[30].YSZ10;
                    log.TMT112_b0DEC = Can6v9Items[31].YSZ10;
                    log.TMT113_b7DEC = Can6v9Items[32].YSZ10;
                    log.TMT113_b6DEC = Can6v9Items[33].YSZ10;
                    log.TMT113_b5DEC = Can6v9Items[34].YSZ10;
                    log.TMT113_b4DEC = Can6v9Items[35].YSZ10;
                    log.TMT113_b3DEC = Can6v9Items[36].YSZ10;
                    log.TMT113_b2DEC = Can6v9Items[37].YSZ10;
                    log.TMT113_b1DEC = Can6v9Items[38].YSZ10;
                    log.TMT113_b0DEC = Can6v9Items[39].YSZ10;
                    log.TMT114_b7DEC = Can6v9Items[40].YSZ10;
                    log.TMT114_b6DEC = Can6v9Items[41].YSZ10;
                    log.TMT114_b5DEC = Can6v9Items[42].YSZ10;
                    log.TMT114_b4DEC = Can6v9Items[43].YSZ10;
                    log.TMT114_b3DEC = Can6v9Items[44].YSZ10;
                    log.TMT114_b2DEC = Can6v9Items[45].YSZ10;
                    log.TMT114_b1DEC = Can6v9Items[46].YSZ10;
                    log.TMT114_b0DEC = Can6v9Items[47].YSZ10;
                    log.TMT115DEC = Can6v9Items[48].YSZ10;
                    log.TMT116DEC = Can6v9Items[49].YSZ10;
                    log.TMT117_b7DEC = Can6v9Items[50].YSZ10;
                    log.TMT117_b6DEC = Can6v9Items[51].YSZ10;
                    log.TMT117_b5DEC = Can6v9Items[52].YSZ10;
                    log.TMT117_b4DEC = Can6v9Items[53].YSZ10;
                    log.TMT117_b3DEC = Can6v9Items[54].YSZ10;
                    log.TMT117_b2DEC = Can6v9Items[55].YSZ10;
                    log.TMT117_b1DEC = Can6v9Items[56].YSZ10;
                    log.TMT117_b0DEC = Can6v9Items[57].YSZ10;
                    log.TMT118DEC = Can6v9Items[58].YSZ10;
                    log.TMT119DEC = Can6v9Items[59].YSZ10;
                    log.TMT120_b7DEC = Can6v9Items[60].YSZ10;
                    log.TMT120_b6DEC = Can6v9Items[61].YSZ10;
                    log.TMT120_b5DEC = Can6v9Items[62].YSZ10;
                    log.TMT120_b4DEC = Can6v9Items[63].YSZ10;
                    log.TMT120_b3DEC = Can6v9Items[64].YSZ10;
                    log.TMT120_b2DEC = Can6v9Items[65].YSZ10;
                    log.TMT120_b1DEC = Can6v9Items[66].YSZ10;
                    log.TMT120_b0DEC = Can6v9Items[67].YSZ10;
                    log.TMT121DEC = Can6v9Items[68].YSZ10;
                    log.TMT122DEC = Can6v9Items[69].YSZ10;
                    log.TMT123_b7b6b5DEC = Can6v9Items[70].YSZ10;
                    log.TMT123_b4DEC = Can6v9Items[71].YSZ10;
                    log.TMT123_b3DEC = Can6v9Items[72].YSZ10;
                    log.TMT123_b2DEC = Can6v9Items[73].YSZ10;
                    log.TMT123_b1DEC = Can6v9Items[74].YSZ10;
                    log.TMT123_b0DEC = Can6v9Items[75].YSZ10;
                    log.TMT124_b7DEC = Can6v9Items[76].YSZ10;
                    log.TMT124_b6DEC = Can6v9Items[77].YSZ10;
                    log.TMT124_b5DEC = Can6v9Items[78].YSZ10;
                    log.TMT124_b4DEC = Can6v9Items[79].YSZ10;
                    log.TMT124_b3DEC = Can6v9Items[80].YSZ10;
                    log.TMT124_b2DEC = Can6v9Items[81].YSZ10;
                    log.TMT124_b1DEC = Can6v9Items[82].YSZ10;
                    log.TMT124_b0DEC = Can6v9Items[83].YSZ10;
                    log.TMT125DEC = Can6v9Items[84].YSZ10;
                    log.TMT126DEC = Can6v9Items[85].YSZ10;
                    log.TMT127DEC = Can6v9Items[86].YSZ10;
                    log.TMT128DEC = Can6v9Items[87].YSZ10;
                    log.TMT129DEC = Can6v9Items[88].YSZ10;
                    log.TMT130DEC = Can6v9Items[89].YSZ10;


                    log.Time = DateTime.Now;
                    _canlog2v9Service.SaveAsync(log);
                }
                else if (apidysz == "C7")
                {
                    if (binDataString.Length < (can7v9Item.bitsLength + can7v9Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can7v9Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                        else if (cllx == "21" || cllx == "31" || cllx == "29")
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
                    _can7v9Service.Update(Can7v9Items);
                    //存储历史LOG记录

                    Canlog3v9Entity log = new();
                    log.APID_00C7 = Can7v9Items[0].GCZ;
                    log.FHZLEN_00C7 = Can7v9Items[1].GCZ;
                    log.TAPID_00C7 = Can7v9Items[2].GCZ;
                    log.SID_00C7 = Can7v9Items[3].GCZ;
                    log.CNT_00C7 = Can7v9Items[4].GCZ;
                    log.LEN_00C7 = Can7v9Items[5].GCZ;
                    log.TMT001 = Can7v9Items[6].GCZ;
                    log.TMT003 = Can7v9Items[7].GCZ;
                    log.TMT018 = Can7v9Items[8].GCZ;
                    log.TMT008 = Can7v9Items[9].GCZ;
                    log.TMT109 = Can7v9Items[10].GCZ;
                    log.TMT014_b7 = Can7v9Items[11].GCZ;
                    log.TMT014_b6 = Can7v9Items[12].GCZ;
                    log.TMT014_b5 = Can7v9Items[13].GCZ;
                    log.TMT014_b4 = Can7v9Items[14].GCZ;
                    log.TMT014_b3 = Can7v9Items[15].GCZ;
                    log.TMT014_b2 = Can7v9Items[16].GCZ;
                    log.TMT014_b1 = Can7v9Items[17].GCZ;
                    log.TMT014_b0 = Can7v9Items[18].GCZ;
                    log.TMT015_b7 = Can7v9Items[19].GCZ;
                    log.TMT015_b6 = Can7v9Items[20].GCZ;
                    log.TMT015_b5 = Can7v9Items[21].GCZ;
                    log.TMT015_b4 = Can7v9Items[22].GCZ;
                    log.TMT015_b3 = Can7v9Items[23].GCZ;
                    log.TMT015_b2 = Can7v9Items[24].GCZ;
                    log.TMT015_b1 = Can7v9Items[25].GCZ;
                    log.TMT015_b0 = Can7v9Items[26].GCZ;
                    log.TMT004 = Can7v9Items[27].GCZ;
                    log.TMT013 = Can7v9Items[28].GCZ;
                    log.TMT028_b7 = Can7v9Items[29].GCZ;
                    log.TMT028_b6 = Can7v9Items[30].GCZ;
                    log.TMT028_b5 = Can7v9Items[31].GCZ;
                    log.TMT028_b4b3 = Can7v9Items[32].GCZ;
                    log.TMT028_b2b1b0 = Can7v9Items[33].GCZ;
                    log.TMT027 = Can7v9Items[34].GCZ;
                    log.TMT009 = Can7v9Items[35].GCZ;
                    log.TMT005 = Can7v9Items[36].GCZ;
                    log.TMT022_b7 = Can7v9Items[37].GCZ;
                    log.TMT022_b6 = Can7v9Items[38].GCZ;
                    log.TMT022_b5 = Can7v9Items[39].GCZ;
                    log.TMT022_b4 = Can7v9Items[40].GCZ;
                    log.TMT022_b3 = Can7v9Items[41].GCZ;
                    log.TMT022_b2 = Can7v9Items[42].GCZ;
                    log.TMT022_b1 = Can7v9Items[43].GCZ;
                    log.TMT022_b0 = Can7v9Items[44].GCZ;
                    log.TMT021_b7 = Can7v9Items[45].GCZ;
                    log.TMT021_b6 = Can7v9Items[46].GCZ;
                    log.TMT021_b5 = Can7v9Items[47].GCZ;
                    log.TMT021_b4 = Can7v9Items[48].GCZ;
                    log.TMT021_b3 = Can7v9Items[49].GCZ;
                    log.TMT021_b2 = Can7v9Items[50].GCZ;
                    log.TMT021_b1 = Can7v9Items[51].GCZ;
                    log.TMT021_b0 = Can7v9Items[52].GCZ;
                    log.TMT0000 = Can7v9Items[53].GCZ;



                    log.Time = DateTime.Now;
                    _canlog3v9Service.SaveAsync(log);
                }
                else if (apidysz == "C8")
                {
                    if (binDataString.Length < (can8v9Item.bitsLength + can8v9Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can8v9Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                        else if (cllx == "21" || cllx == "31" || cllx == "29")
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
                    _can8v9Service.Update(Can8v9Items);
                    //存储历史LOG记录

                    Canlog5v9Entity log = new();
                    log.APID_00C8 = Can8v9Items[0].GCZ;
                    log.FHZLEN_00C8 = Can8v9Items[1].GCZ;
                    log.TAPID_00C8 = Can8v9Items[2].GCZ;
                    log.SID_00C8 = Can8v9Items[3].GCZ;
                    log.CNT_00C8 = Can8v9Items[4].GCZ;
                    log.LEN_00C8 = Can8v9Items[5].GCZ;
                    log.TMT501 = Can8v9Items[6].GCZ;
                    log.TMT502 = Can8v9Items[7].GCZ;
                    log.TMT503 = Can8v9Items[8].GCZ;
                    log.TMT504 = Can8v9Items[9].GCZ;
                    log.TMT505 = Can8v9Items[10].GCZ;
                    log.TMT506 = Can8v9Items[11].GCZ;
                    log.TMT507 = Can8v9Items[12].GCZ;
                    log.TMT508 = Can8v9Items[13].GCZ;
                    log.TMT509 = Can8v9Items[14].GCZ;
                    log.TMT510 = Can8v9Items[15].GCZ;
                    log.TMT511 = Can8v9Items[16].GCZ;
                    log.TMT512 = Can8v9Items[17].GCZ;
                    log.TMT513 = Can8v9Items[18].GCZ;
                    log.TMT514 = Can8v9Items[19].GCZ;
                    log.TMT515 = Can8v9Items[20].GCZ;
                    log.TMT516 = Can8v9Items[21].GCZ;
                    log.TMT517 = Can8v9Items[22].GCZ;
                    log.TMT518 = Can8v9Items[23].GCZ;
                    log.TMT519 = Can8v9Items[24].GCZ;
                    log.TMT520 = Can8v9Items[25].GCZ;
                    log.TMT521 = Can8v9Items[26].GCZ;
                    log.TMT522 = Can8v9Items[27].GCZ;
                    log.TMT523 = Can8v9Items[28].GCZ;
                    log.TMT524 = Can8v9Items[29].GCZ;
                    log.TMT525 = Can8v9Items[30].GCZ;
                    log.TMT526 = Can8v9Items[31].GCZ;
                    log.TMT527 = Can8v9Items[32].GCZ;
                    log.TMT528 = Can8v9Items[33].GCZ;
                    log.TMT529 = Can8v9Items[34].GCZ;
                    log.TMT530 = Can8v9Items[35].GCZ;
                    log.TMT531 = Can8v9Items[36].GCZ;
                    log.TMT532 = Can8v9Items[37].GCZ;
                    log.TMT533 = Can8v9Items[38].GCZ;
                    log.TMT534 = Can8v9Items[39].GCZ;
                    log.TMT535 = Can8v9Items[40].GCZ;
                    log.TMT536 = Can8v9Items[41].GCZ;
                    log.TMT537 = Can8v9Items[42].GCZ;
                    log.TMT538 = Can8v9Items[43].GCZ;
                    log.TMT539 = Can8v9Items[44].GCZ;
                    log.TMT540 = Can8v9Items[45].GCZ;
                    log.TMT541 = Can8v9Items[46].GCZ;
                    log.TMT542 = Can8v9Items[47].GCZ;
                    log.TMT543 = Can8v9Items[48].GCZ;
                    log.TMT544 = Can8v9Items[49].GCZ;
                    log.TMT545 = Can8v9Items[50].GCZ;
                    log.TMT546 = Can8v9Items[51].GCZ;
                    log.TMT547 = Can8v9Items[52].GCZ;
                    log.TMT548 = Can8v9Items[53].GCZ;
                    log.TMT549 = Can8v9Items[54].GCZ;
                    log.TMT550 = Can8v9Items[55].GCZ;
                    log.TMT551 = Can8v9Items[56].GCZ;
                    log.TMT552 = Can8v9Items[57].GCZ;
                    log.TMT553 = Can8v9Items[58].GCZ;
                    log.TMT554 = Can8v9Items[59].GCZ;
                    log.TMT555 = Can8v9Items[60].GCZ;
                    log.TMT556 = Can8v9Items[61].GCZ;
                    log.TMT557 = Can8v9Items[62].GCZ;
                    log.TMT558 = Can8v9Items[63].GCZ;
                    log.TMT559 = Can8v9Items[64].GCZ;
                    log.TMT560 = Can8v9Items[65].GCZ;
                    log.TMT561 = Can8v9Items[66].GCZ;
                    log.TMT562 = Can8v9Items[67].GCZ;
                    log.TMT563 = Can8v9Items[68].GCZ;
                    log.TMT564 = Can8v9Items[69].GCZ;
                    log.TMT565 = Can8v9Items[70].GCZ;
                    log.TMT566 = Can8v9Items[71].GCZ;
                    log.TMT567 = Can8v9Items[72].GCZ;
                    log.TMT568 = Can8v9Items[73].GCZ;
                    log.TMT569 = Can8v9Items[74].GCZ;
                    log.TMT570 = Can8v9Items[75].GCZ;
                    log.TMT571 = Can8v9Items[76].GCZ;
                    log.TMT572 = Can8v9Items[77].GCZ;
                    log.TMT573 = Can8v9Items[78].GCZ;
                    log.TMT574 = Can8v9Items[79].GCZ;
                    log.TMT575 = Can8v9Items[80].GCZ;
                    log.TMT576 = Can8v9Items[81].GCZ;
                    log.TMT577 = Can8v9Items[82].GCZ;
                    log.TMT578 = Can8v9Items[83].GCZ;
                    log.TMT579 = Can8v9Items[84].GCZ;
                    log.TMT580 = Can8v9Items[85].GCZ;
                    log.TMT581 = Can8v9Items[86].GCZ;
                    log.TMT582 = Can8v9Items[87].GCZ;
                    log.TMT583 = Can8v9Items[88].GCZ;
                    log.TMT584 = Can8v9Items[89].GCZ;
                    log.TMT585 = Can8v9Items[90].GCZ;
                    log.TMT586 = Can8v9Items[91].GCZ;
                    log.TMT587 = Can8v9Items[92].GCZ;
                    log.TMT588 = Can8v9Items[93].GCZ;
                    log.TMT589 = Can8v9Items[94].GCZ;
                    log.TMT590 = Can8v9Items[95].GCZ;
                    log.TMT591 = Can8v9Items[96].GCZ;
                    log.TMT592 = Can8v9Items[97].GCZ;
                    log.TMT593 = Can8v9Items[98].GCZ;
                    log.TMT594 = Can8v9Items[99].GCZ;
                    log.TMT595 = Can8v9Items[100].GCZ;
                    log.TMT596 = Can8v9Items[101].GCZ;
                    log.TMT597 = Can8v9Items[102].GCZ;
                    log.TMT598 = Can8v9Items[103].GCZ;
                    log.TMT599 = Can8v9Items[104].GCZ;
                    log.TMT600 = Can8v9Items[105].GCZ;
                    log.TMT601 = Can8v9Items[106].GCZ;
                    log.TMT602 = Can8v9Items[107].GCZ;
                    log.TMT603 = Can8v9Items[108].GCZ;
                    log.TMT604 = Can8v9Items[109].GCZ;



                    log.Time = DateTime.Now;
                    _canlog5v9Service.SaveAsync(log);
                }
                else if (apidysz == "CA")
                {
                    if (binDataString.Length < (can12v9Item.bitsLength + can12v9Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can12v9Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                        else if (cllx == "21" || cllx == "31" || cllx == "29")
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
                    _can12v9Service.Update(Can12v9Items);
                    //存储历史LOG记录

                    Canlog8v9Entity log = new();
                    log.APID_00CA = Can12v9Items[0].GCZ;
                    log.FHZLEN_00CA = Can12v9Items[1].GCZ;
                    log.TAPID_00CA = Can12v9Items[2].GCZ;
                    log.SID_00CA = Can12v9Items[3].GCZ;
                    log.CNT_00CA = Can12v9Items[4].GCZ;
                    log.LEN_00CA = Can12v9Items[5].GCZ;
                    log.TMT901 = Can12v9Items[6].GCZ;
                    log.TMT902 = Can12v9Items[7].GCZ;
                    log.TMT903 = Can12v9Items[8].GCZ;
                    log.TMT904 = Can12v9Items[9].GCZ;
                    log.TMT905 = Can12v9Items[10].GCZ;
                    log.TMT906 = Can12v9Items[11].GCZ;
                    log.TMT907 = Can12v9Items[12].GCZ;
                    log.TMT908 = Can12v9Items[13].GCZ;
                    log.TMT909 = Can12v9Items[14].GCZ;
                    log.TMT910 = Can12v9Items[15].GCZ;
                    log.TMT911 = Can12v9Items[16].GCZ;
                    log.TMT912 = Can12v9Items[17].GCZ;
                    log.TMT913 = Can12v9Items[18].GCZ;
                    log.TMT914 = Can12v9Items[19].GCZ;
                    log.TMT915 = Can12v9Items[20].GCZ;
                    log.TMT916 = Can12v9Items[21].GCZ;
                    log.TMT917 = Can12v9Items[22].GCZ;
                    log.TMT918 = Can12v9Items[23].GCZ;
                    log.TMT919 = Can12v9Items[24].GCZ;
                    log.TMT920 = Can12v9Items[25].GCZ;
                    log.TMT921 = Can12v9Items[26].GCZ;
                    log.TMT922 = Can12v9Items[27].GCZ;
                    log.TMT923 = Can12v9Items[28].GCZ;
                    log.TMT924 = Can12v9Items[29].GCZ;
                    log.TMT925 = Can12v9Items[30].GCZ;
                    log.TMT926 = Can12v9Items[31].GCZ;
                    log.TMT927 = Can12v9Items[32].GCZ;
                    log.TMT928 = Can12v9Items[33].GCZ;
                    log.TMT929 = Can12v9Items[34].GCZ;
                    log.TMT930 = Can12v9Items[35].GCZ;
                    log.TMT931 = Can12v9Items[36].GCZ;
                    log.TMT932 = Can12v9Items[37].GCZ;
                    log.TMT933 = Can12v9Items[38].GCZ;
                    log.TMT934 = Can12v9Items[39].GCZ;
                    log.TMT935 = Can12v9Items[40].GCZ;
                    log.TMT936 = Can12v9Items[41].GCZ;
                    log.TMT937 = Can12v9Items[42].GCZ;
                    log.TMT938 = Can12v9Items[43].GCZ;
                    log.TMT939 = Can12v9Items[44].GCZ;
                    log.TMT940 = Can12v9Items[45].GCZ;
                    log.TMT941 = Can12v9Items[46].GCZ;
                    log.TMT942 = Can12v9Items[47].GCZ;
                    log.TMT943 = Can12v9Items[48].GCZ;
                    log.TMT944 = Can12v9Items[49].GCZ;
                    log.TMT945 = Can12v9Items[50].GCZ;
                    log.TMT946 = Can12v9Items[51].GCZ;
                    log.TMT947 = Can12v9Items[52].GCZ;
                    log.TMT948 = Can12v9Items[53].GCZ;
                    log.TMT949 = Can12v9Items[54].GCZ;
                    log.TMT950 = Can12v9Items[55].GCZ;
                    log.TMT951 = Can12v9Items[56].GCZ;
                    log.TMT952 = Can12v9Items[57].GCZ;
                    log.TMT953 = Can12v9Items[58].GCZ;
                    log.TMT954 = Can12v9Items[59].GCZ;
                    log.TMT955 = Can12v9Items[60].GCZ;
                    log.TMT956 = Can12v9Items[61].GCZ;
                    log.TMT957 = Can12v9Items[62].GCZ;
                    log.TMT958 = Can12v9Items[63].GCZ;
                    log.TMT959 = Can12v9Items[64].GCZ;
                    log.TMT960 = Can12v9Items[65].GCZ;
                    log.TMT961 = Can12v9Items[66].GCZ;
                    log.TMT962 = Can12v9Items[67].GCZ;
                    log.TMT963 = Can12v9Items[68].GCZ;
                    log.TMT964 = Can12v9Items[69].GCZ;
                    log.TMT965 = Can12v9Items[70].GCZ;
                    log.TMT966 = Can12v9Items[71].GCZ;
                    log.TMT967 = Can12v9Items[72].GCZ;
                    log.TMT968 = Can12v9Items[73].GCZ;
                    log.TMT969 = Can12v9Items[74].GCZ;
                    log.TMT970 = Can12v9Items[75].GCZ;
                    log.TMT971 = Can12v9Items[76].GCZ;
                    log.TMT972 = Can12v9Items[77].GCZ;
                    log.TMT973 = Can12v9Items[78].GCZ;
                    log.TMT974 = Can12v9Items[79].GCZ;
                    log.TMT975 = Can12v9Items[80].GCZ;




                    log.Time = DateTime.Now;
                    _canlog8v9Service.SaveAsync(log);
                }

            }
            else//C1 巡检包
            {
                if (binDataString.Length < (can10v9Item.bitsLength + can10v9Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can10v9Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");

                    item.YSZ16 = ysz16;

                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                    else if (cllx == "21" || cllx == "31" || cllx == "29")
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
                _can10v9Service.Update(Can10v9Items);
                //存储历史LOG记录

                Canlog7v9Entity log = new();
                log.APID_00C1 = Can10v9Items[0].GCZ;
                log.SID_00C1 = Can10v9Items[1].GCZ;
                log.CNT_00C1 = Can10v9Items[2].GCZ;
                log.LEN_00C1 = Can10v9Items[3].GCZ;
                log.TMT801 = Can10v9Items[4].GCZ;
                log.TMT802 = Can10v9Items[5].GCZ;
                log.TMT803 = Can10v9Items[6].GCZ;
                log.TMT804 = Can10v9Items[7].GCZ;
                log.TMT805 = Can10v9Items[8].GCZ;


                log.Time = DateTime.Now;
                _canlog7v9Service.SaveAsync(log);
            }



        }
        else if (fsid == "7")//C1 工作APIID 巡检包 C1
        {

            //获取协议ID
            var xyid1c1 = can1v7Item.XYID;
            apidysz = me2.Substring(16, 2); //用来区分数据包返回值属于APID 单帧

            if (apidysz == "01" || apidysz == "02" || apidysz == "03" || apidysz == "04" || apidysz == "05")
            {
                if (apidysz == "01")
                {
                    if (binDataString.Length < (can1v7Item.bitsLength + can1v7Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can1v7Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                        else if (cllx == "21" || cllx == "31" || cllx == "29")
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
                    _can1v7Service.Update(Can1v7Items);
                    //存储历史LOG记录

                    //Canlog1v9Entity log = new();
                    //log.APID_00C0 = Can1v9Items[0].GCZ;
                    //log.APID_00C0 = Can1v9Items[0].GCZ;
                    //log.FHLEN_00C0 = Can1v9Items[1].GCZ;
                    //log.TAPID_00C0 = Can1v9Items[2].GCZ;
                    //log.SID_00C0 = Can1v9Items[3].GCZ;
                    //log.CNT_00C0 = Can1v9Items[4].GCZ;
                    //log.LEN_00C0 = Can1v9Items[5].GCZ;
                    //log.TMT001 = Can1v9Items[6].GCZ;
                    //log.TMT002 = Can1v9Items[7].GCZ;
                    //log.TMT003 = Can1v9Items[8].GCZ;
                    //log.TMT004 = Can1v9Items[9].GCZ;
                    //log.TMT005 = Can1v9Items[10].GCZ;
                    //log.TMT006 = Can1v9Items[11].GCZ;
                    //log.TMT007 = Can1v9Items[12].GCZ;
                    //log.TMT008 = Can1v9Items[13].GCZ;
                    //log.TMT009 = Can1v9Items[14].GCZ;
                    //log.TMT010 = Can1v9Items[15].GCZ;
                    //log.TMT011 = Can1v9Items[16].GCZ;
                    //log.TMT012 = Can1v9Items[17].GCZ;
                    //log.TMT013 = Can1v9Items[18].GCZ;
                    //log.TMT014_b7 = Can1v9Items[19].GCZ;
                    //log.TMT014_b6 = Can1v9Items[20].GCZ;
                    //log.TMT014_b5 = Can1v9Items[21].GCZ;
                    //log.TMT014_b4 = Can1v9Items[22].GCZ;
                    //log.TMT014_b3 = Can1v9Items[23].GCZ;
                    //log.TMT014_b2 = Can1v9Items[24].GCZ;
                    //log.TMT014_b1 = Can1v9Items[25].GCZ;
                    //log.TMT014_b0 = Can1v9Items[26].GCZ;
                    //log.TMT015_b7 = Can1v9Items[27].GCZ;
                    //log.TMT015_b6 = Can1v9Items[28].GCZ;
                    //log.TMT015_b5 = Can1v9Items[29].GCZ;
                    //log.TMT015_b4 = Can1v9Items[30].GCZ;
                    //log.TMT015_b3 = Can1v9Items[31].GCZ;
                    //log.TMT015_b2 = Can1v9Items[32].GCZ;
                    //log.TMT015_b1 = Can1v9Items[33].GCZ;
                    //log.TMT015_b0 = Can1v9Items[34].GCZ;
                    //log.TMT016_b7b6b5b4 = Can1v9Items[35].GCZ;
                    //log.TMT016_b3 = Can1v9Items[36].GCZ;
                    //log.TMT016_b2 = Can1v9Items[37].GCZ;
                    //log.TMT016_b1 = Can1v9Items[38].GCZ;
                    //log.TMT016_b0 = Can1v9Items[39].GCZ;
                    //log.TMT017 = Can1v9Items[40].GCZ;
                    //log.TMT018 = Can1v9Items[41].GCZ;
                    //log.TMT019 = Can1v9Items[42].GCZ;
                    //log.TMT020_b7 = Can1v9Items[43].GCZ;
                    //log.TMT020_b6 = Can1v9Items[44].GCZ;
                    //log.TMT020_b5 = Can1v9Items[45].GCZ;
                    //log.TMT020_b4 = Can1v9Items[46].GCZ;
                    //log.TMT020_b3 = Can1v9Items[47].GCZ;
                    //log.TMT020_b2 = Can1v9Items[48].GCZ;
                    //log.TMT020_b1 = Can1v9Items[49].GCZ;
                    //log.TMT020_b0 = Can1v9Items[50].GCZ;
                    //log.TMT021_b7 = Can1v9Items[51].GCZ;
                    //log.TMT021_b6 = Can1v9Items[52].GCZ;
                    //log.TMT021_b5 = Can1v9Items[53].GCZ;
                    //log.TMT021_b4 = Can1v9Items[54].GCZ;
                    //log.TMT021_b3 = Can1v9Items[55].GCZ;
                    //log.TMT021_b2 = Can1v9Items[56].GCZ;
                    //log.TMT021_b1 = Can1v9Items[57].GCZ;
                    //log.TMT021_b0 = Can1v9Items[58].GCZ;
                    //log.TMT022_b7 = Can1v9Items[59].GCZ;
                    //log.TMT022_b6 = Can1v9Items[60].GCZ;
                    //log.TMT022_b5 = Can1v9Items[61].GCZ;
                    //log.TMT022_b4 = Can1v9Items[62].GCZ;
                    //log.TMT022_b3 = Can1v9Items[63].GCZ;
                    //log.TMT022_b2 = Can1v9Items[64].GCZ;
                    //log.TMT022_b1 = Can1v9Items[65].GCZ;
                    //log.TMT022_b0 = Can1v9Items[66].GCZ;
                    //log.TMT023_b7 = Can1v9Items[67].GCZ;
                    //log.TMT023_b6 = Can1v9Items[68].GCZ;
                    //log.TMT023_b5 = Can1v9Items[69].GCZ;
                    //log.TMT023_b4 = Can1v9Items[70].GCZ;
                    //log.TMT023_b3 = Can1v9Items[71].GCZ;
                    //log.TMT023_b2 = Can1v9Items[72].GCZ;
                    //log.TMT023_b1 = Can1v9Items[73].GCZ;
                    //log.TMT023_b0 = Can1v9Items[74].GCZ;
                    //log.TMT024_b7b6 = Can1v9Items[75].GCZ;
                    //log.TMT024_b5b4 = Can1v9Items[76].GCZ;
                    //log.TMT024_b3b2 = Can1v9Items[77].GCZ;
                    //log.TMT024_b1 = Can1v9Items[78].GCZ;
                    //log.TMT024_b0 = Can1v9Items[79].GCZ;
                    //log.TMT025 = Can1v9Items[80].GCZ;
                    //log.TMT026 = Can1v9Items[81].GCZ;
                    //log.TMT027 = Can1v9Items[82].GCZ;
                    //log.TMT028_b7 = Can1v9Items[83].GCZ;
                    //log.TMT028_b6 = Can1v9Items[84].GCZ;
                    //log.TMT028_b5 = Can1v9Items[85].GCZ;
                    //log.TMT028_b4b3 = Can1v9Items[86].GCZ;
                    //log.TMT028_b2b1b0 = Can1v9Items[87].GCZ;
                    //log.TMT029_b7 = Can1v9Items[88].GCZ;
                    //log.TMT029_b6 = Can1v9Items[89].GCZ;
                    //log.TMT029_b5 = Can1v9Items[90].GCZ;
                    //log.TMT029_b4 = Can1v9Items[91].GCZ;
                    //log.TMT029_b3 = Can1v9Items[92].GCZ;
                    //log.TMT029_b2 = Can1v9Items[93].GCZ;
                    //log.TMT029_b1 = Can1v9Items[94].GCZ;
                    //log.TMT029_b0 = Can1v9Items[95].GCZ;
                    //log.TMT030 = Can1v9Items[96].GCZ;

                    //log.APID_00C0DEC = Can1v9Items[0].YSZ10;
                    //log.FHLEN_00C0DEC = Can1v9Items[1].YSZ10;
                    //log.TAPID_00C0DEC = Can1v9Items[2].YSZ10;
                    //log.SID_00C0DEC = Can1v9Items[3].YSZ10;
                    //log.CNT_00C0DEC = Can1v9Items[4].YSZ10;
                    //log.LEN_00C0DEC = Can1v9Items[5].YSZ10;
                    //log.TMT001DEC = Can1v9Items[6].YSZ10;
                    //log.TMT002DEC = Can1v9Items[7].YSZ10;
                    //log.TMT003DEC = Can1v9Items[8].YSZ10;
                    //log.TMT004DEC = Can1v9Items[9].YSZ10;
                    //log.TMT005DEC = Can1v9Items[10].YSZ10;
                    //log.TMT006DEC = Can1v9Items[11].YSZ10;
                    //log.TMT007DEC = Can1v9Items[12].YSZ10;
                    //log.TMT008DEC = Can1v9Items[13].YSZ10;
                    //log.TMT009DEC = Can1v9Items[14].YSZ10;
                    //log.TMT010DEC = Can1v9Items[15].YSZ10;
                    //log.TMT011DEC = Can1v9Items[16].YSZ10;
                    //log.TMT012DEC = Can1v9Items[17].YSZ10;
                    //log.TMT013DEC = Can1v9Items[18].YSZ10;
                    //log.TMT014_b7DEC = Can1v9Items[19].YSZ10;
                    //log.TMT014_b6DEC = Can1v9Items[20].YSZ10;
                    //log.TMT014_b5DEC = Can1v9Items[21].YSZ10;
                    //log.TMT014_b4DEC = Can1v9Items[22].YSZ10;
                    //log.TMT014_b3DEC = Can1v9Items[23].YSZ10;
                    //log.TMT014_b2DEC = Can1v9Items[24].YSZ10;
                    //log.TMT014_b1DEC = Can1v9Items[25].YSZ10;
                    //log.TMT014_b0DEC = Can1v9Items[26].YSZ10;
                    //log.TMT015_b7DEC = Can1v9Items[27].YSZ10;
                    //log.TMT015_b6DEC = Can1v9Items[28].YSZ10;
                    //log.TMT015_b5DEC = Can1v9Items[29].YSZ10;
                    //log.TMT015_b4DEC = Can1v9Items[30].YSZ10;
                    //log.TMT015_b3DEC = Can1v9Items[31].YSZ10;
                    //log.TMT015_b2DEC = Can1v9Items[32].YSZ10;
                    //log.TMT015_b1DEC = Can1v9Items[33].YSZ10;
                    //log.TMT015_b0DEC = Can1v9Items[34].YSZ10;
                    //log.TMT016_b7b6b5b4DEC = Can1v9Items[35].YSZ10;
                    //log.TMT016_b3DEC = Can1v9Items[36].YSZ10;
                    //log.TMT016_b2DEC = Can1v9Items[37].YSZ10;
                    //log.TMT016_b1DEC = Can1v9Items[38].YSZ10;
                    //log.TMT016_b0DEC = Can1v9Items[39].YSZ10;
                    //log.TMT017DEC = Can1v9Items[40].YSZ10;
                    //log.TMT018DEC = Can1v9Items[41].YSZ10;
                    //log.TMT019DEC = Can1v9Items[42].YSZ10;
                    //log.TMT020_b7DEC = Can1v9Items[43].YSZ10;
                    //log.TMT020_b6DEC = Can1v9Items[44].YSZ10;
                    //log.TMT020_b5DEC = Can1v9Items[45].YSZ10;
                    //log.TMT020_b4DEC = Can1v9Items[46].YSZ10;
                    //log.TMT020_b3DEC = Can1v9Items[47].YSZ10;
                    //log.TMT020_b2DEC = Can1v9Items[48].YSZ10;
                    //log.TMT020_b1DEC = Can1v9Items[49].YSZ10;
                    //log.TMT020_b0DEC = Can1v9Items[50].YSZ10;
                    //log.TMT021_b7DEC = Can1v9Items[51].YSZ10;
                    //log.TMT021_b6DEC = Can1v9Items[52].YSZ10;
                    //log.TMT021_b5DEC = Can1v9Items[53].YSZ10;
                    //log.TMT021_b4DEC = Can1v9Items[54].YSZ10;
                    //log.TMT021_b3DEC = Can1v9Items[55].YSZ10;
                    //log.TMT021_b2DEC = Can1v9Items[56].YSZ10;
                    //log.TMT021_b1DEC = Can1v9Items[57].YSZ10;
                    //log.TMT021_b0DEC = Can1v9Items[58].YSZ10;
                    //log.TMT022_b7DEC = Can1v9Items[59].YSZ10;
                    //log.TMT022_b6DEC = Can1v9Items[60].YSZ10;
                    //log.TMT022_b5DEC = Can1v9Items[61].YSZ10;
                    //log.TMT022_b4DEC = Can1v9Items[62].YSZ10;
                    //log.TMT022_b3DEC = Can1v9Items[63].YSZ10;
                    //log.TMT022_b2DEC = Can1v9Items[64].YSZ10;
                    //log.TMT022_b1DEC = Can1v9Items[65].YSZ10;
                    //log.TMT022_b0DEC = Can1v9Items[66].YSZ10;
                    //log.TMT023_b7DEC = Can1v9Items[67].YSZ10;
                    //log.TMT023_b6DEC = Can1v9Items[68].YSZ10;
                    //log.TMT023_b5DEC = Can1v9Items[69].YSZ10;
                    //log.TMT023_b4DEC = Can1v9Items[70].YSZ10;
                    //log.TMT023_b3DEC = Can1v9Items[71].YSZ10;
                    //log.TMT023_b2DEC = Can1v9Items[72].YSZ10;
                    //log.TMT023_b1DEC = Can1v9Items[73].YSZ10;
                    //log.TMT023_b0DEC = Can1v9Items[74].YSZ10;
                    //log.TMT024_b7b6DEC = Can1v9Items[75].YSZ10;
                    //log.TMT024_b5b4DEC = Can1v9Items[76].YSZ10;
                    //log.TMT024_b3b2DEC = Can1v9Items[77].YSZ10;
                    //log.TMT024_b1DEC = Can1v9Items[78].YSZ10;
                    //log.TMT024_b0DEC = Can1v9Items[79].YSZ10;
                    //log.TMT025DEC = Can1v9Items[80].YSZ10;
                    //log.TMT026DEC = Can1v9Items[81].YSZ10;
                    //log.TMT027DEC = Can1v9Items[82].YSZ10;
                    //log.TMT028_b7DEC = Can1v9Items[83].YSZ10;
                    //log.TMT028_b6DEC = Can1v9Items[84].YSZ10;
                    //log.TMT028_b5DEC = Can1v9Items[85].YSZ10;
                    //log.TMT028_b4b3DEC = Can1v9Items[86].YSZ10;
                    //log.TMT028_b2b1b0DEC = Can1v9Items[87].YSZ10;
                    //log.TMT029_b7DEC = Can1v9Items[88].YSZ10;
                    //log.TMT029_b6DEC = Can1v9Items[89].YSZ10;
                    //log.TMT029_b5DEC = Can1v9Items[90].YSZ10;
                    //log.TMT029_b4DEC = Can1v9Items[91].YSZ10;
                    //log.TMT029_b3DEC = Can1v9Items[92].YSZ10;
                    //log.TMT029_b2DEC = Can1v9Items[93].YSZ10;
                    //log.TMT029_b1DEC = Can1v9Items[94].YSZ10;
                    //log.TMT029_b0DEC = Can1v9Items[95].YSZ10;
                    //log.TMT030DEC = Can1v9Items[96].YSZ10;

                    //log.Time = DateTime.Now;
                    //_canlog1v9Service.SaveAsync(log);
                }
                else if (apidysz == "C3")
                {
                    if (binDataString.Length < (can2v9Item.bitsLength + can2v9Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can2v9Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                        else if (cllx == "21" || cllx == "31" || cllx == "29")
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
                    _can2v9Service.Update(Can2v9Items);
                    //存储历史LOG记录

                    Canlog4v9Entity log = new();
                    log.APID_00C3 = Can2v9Items[0].GCZ;
                    log.FHZLEN_00C3 = Can2v9Items[1].GCZ;
                    log.TAPID_00C3 = Can2v9Items[2].GCZ;
                    log.SID_00C3 = Can2v9Items[3].GCZ;
                    log.CNT_00C3 = Can2v9Items[4].GCZ;
                    log.LEN_00C3 = Can2v9Items[5].GCZ;
                    log.TMT301 = Can2v9Items[6].GCZ;
                    log.TMT302 = Can2v9Items[7].GCZ;
                    log.TMT303 = Can2v9Items[8].GCZ;
                    log.TMT304 = Can2v9Items[9].GCZ;
                    log.TMT305 = Can2v9Items[10].GCZ;
                    log.TMT306 = Can2v9Items[11].GCZ;
                    log.TMT307 = Can2v9Items[12].GCZ;
                    log.TMT308 = Can2v9Items[13].GCZ;
                    log.TMT309 = Can2v9Items[14].GCZ;
                    log.TMT310 = Can2v9Items[15].GCZ;
                    log.TMT311 = Can2v9Items[16].GCZ;
                    log.TMT312 = Can2v9Items[17].GCZ;
                    log.TMT313 = Can2v9Items[18].GCZ;
                    log.TMT314 = Can2v9Items[19].GCZ;
                    log.TMT315 = Can2v9Items[20].GCZ;
                    log.TMT316 = Can2v9Items[21].GCZ;
                    log.TMT317 = Can2v9Items[22].GCZ;

                    log.Time = DateTime.Now;
                    _canlog4v9Service.SaveAsync(log);
                }
                else if (apidysz == "C4")
                {
                    if (binDataString.Length < (can6v9Item.bitsLength + can6v9Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can6v9Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                        else if (cllx == "21" || cllx == "31" || cllx == "29")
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
                    _can6v9Service.Update(Can6v9Items);
                    //存储历史LOG记录

                    Canlog2v9Entity log = new();
                    log.APID_00C4 = Can6v9Items[0].GCZ;
                    log.FHLEN_00C4 = Can6v9Items[1].GCZ;
                    log.TAPID_00C4 = Can6v9Items[2].GCZ;
                    log.SID_00C4 = Can6v9Items[3].GCZ;
                    log.CNT_00C4 = Can6v9Items[4].GCZ;
                    log.LEN_00C4 = Can6v9Items[5].GCZ;
                    log.TMT101 = Can6v9Items[6].GCZ;
                    log.TMT102 = Can6v9Items[7].GCZ;
                    log.TMT103 = Can6v9Items[8].GCZ;
                    log.TMT104 = Can6v9Items[9].GCZ;
                    log.TMT105 = Can6v9Items[10].GCZ;
                    log.TMT106 = Can6v9Items[11].GCZ;
                    log.TMT107 = Can6v9Items[12].GCZ;
                    log.TMT108 = Can6v9Items[13].GCZ;
                    log.TMT109 = Can6v9Items[14].GCZ;
                    log.TMT110 = Can6v9Items[15].GCZ;
                    log.TMT111_b7 = Can6v9Items[16].GCZ;
                    log.TMT111_b6 = Can6v9Items[17].GCZ;
                    log.TMT111_b5 = Can6v9Items[18].GCZ;
                    log.TMT111_b4 = Can6v9Items[19].GCZ;
                    log.TMT111_b3 = Can6v9Items[20].GCZ;
                    log.TMT111_b2 = Can6v9Items[21].GCZ;
                    log.TMT111_b1 = Can6v9Items[22].GCZ;
                    log.TMT111_b0 = Can6v9Items[23].GCZ;
                    log.TMT112_b7 = Can6v9Items[24].GCZ;
                    log.TMT112_b6 = Can6v9Items[25].GCZ;
                    log.TMT112_b5 = Can6v9Items[26].GCZ;
                    log.TMT112_b4 = Can6v9Items[27].GCZ;
                    log.TMT112_b3 = Can6v9Items[28].GCZ;
                    log.TMT112_b2 = Can6v9Items[29].GCZ;
                    log.TMT112_b1 = Can6v9Items[30].GCZ;
                    log.TMT112_b0 = Can6v9Items[31].GCZ;
                    log.TMT113_b7 = Can6v9Items[32].GCZ;
                    log.TMT113_b6 = Can6v9Items[33].GCZ;
                    log.TMT113_b5 = Can6v9Items[34].GCZ;
                    log.TMT113_b4 = Can6v9Items[35].GCZ;
                    log.TMT113_b3 = Can6v9Items[36].GCZ;
                    log.TMT113_b2 = Can6v9Items[37].GCZ;
                    log.TMT113_b1 = Can6v9Items[38].GCZ;
                    log.TMT113_b0 = Can6v9Items[39].GCZ;
                    log.TMT114_b7 = Can6v9Items[40].GCZ;
                    log.TMT114_b6 = Can6v9Items[41].GCZ;
                    log.TMT114_b5 = Can6v9Items[42].GCZ;
                    log.TMT114_b4 = Can6v9Items[43].GCZ;
                    log.TMT114_b3 = Can6v9Items[44].GCZ;
                    log.TMT114_b2 = Can6v9Items[45].GCZ;
                    log.TMT114_b1 = Can6v9Items[46].GCZ;
                    log.TMT114_b0 = Can6v9Items[47].GCZ;
                    log.TMT115 = Can6v9Items[48].GCZ;
                    log.TMT116 = Can6v9Items[49].GCZ;
                    log.TMT117_b7 = Can6v9Items[50].GCZ;
                    log.TMT117_b6 = Can6v9Items[51].GCZ;
                    log.TMT117_b5 = Can6v9Items[52].GCZ;
                    log.TMT117_b4 = Can6v9Items[53].GCZ;
                    log.TMT117_b3 = Can6v9Items[54].GCZ;
                    log.TMT117_b2 = Can6v9Items[55].GCZ;
                    log.TMT117_b1 = Can6v9Items[56].GCZ;
                    log.TMT117_b0 = Can6v9Items[57].GCZ;
                    log.TMT118 = Can6v9Items[58].GCZ;
                    log.TMT119 = Can6v9Items[59].GCZ;
                    log.TMT120_b7 = Can6v9Items[60].GCZ;
                    log.TMT120_b6 = Can6v9Items[61].GCZ;
                    log.TMT120_b5 = Can6v9Items[62].GCZ;
                    log.TMT120_b4 = Can6v9Items[63].GCZ;
                    log.TMT120_b3 = Can6v9Items[64].GCZ;
                    log.TMT120_b2 = Can6v9Items[65].GCZ;
                    log.TMT120_b1 = Can6v9Items[66].GCZ;
                    log.TMT120_b0 = Can6v9Items[67].GCZ;
                    log.TMT121 = Can6v9Items[68].GCZ;
                    log.TMT122 = Can6v9Items[69].GCZ;
                    log.TMT123_b7b6b5 = Can6v9Items[70].GCZ;
                    log.TMT123_b4 = Can6v9Items[71].GCZ;
                    log.TMT123_b3 = Can6v9Items[72].GCZ;
                    log.TMT123_b2 = Can6v9Items[73].GCZ;
                    log.TMT123_b1 = Can6v9Items[74].GCZ;
                    log.TMT123_b0 = Can6v9Items[75].GCZ;
                    log.TMT124_b7 = Can6v9Items[76].GCZ;
                    log.TMT124_b6 = Can6v9Items[77].GCZ;
                    log.TMT124_b5 = Can6v9Items[78].GCZ;
                    log.TMT124_b4 = Can6v9Items[79].GCZ;
                    log.TMT124_b3 = Can6v9Items[80].GCZ;
                    log.TMT124_b2 = Can6v9Items[81].GCZ;
                    log.TMT124_b1 = Can6v9Items[82].GCZ;
                    log.TMT124_b0 = Can6v9Items[83].GCZ;
                    log.TMT125 = Can6v9Items[84].GCZ;
                    log.TMT126 = Can6v9Items[85].GCZ;
                    log.TMT127 = Can6v9Items[86].GCZ;
                    log.TMT128 = Can6v9Items[87].GCZ;
                    log.TMT129 = Can6v9Items[88].GCZ;
                    log.TMT130 = Can6v9Items[89].GCZ;
                    log.APID_00C4DEC = Can6v9Items[0].YSZ10;
                    log.FHLEN_00C4DEC = Can6v9Items[1].YSZ10;
                    log.TAPID_00C4DEC = Can6v9Items[2].YSZ10;
                    log.SID_00C4DEC = Can6v9Items[3].YSZ10;
                    log.CNT_00C4DEC = Can6v9Items[4].YSZ10;
                    log.LEN_00C4DEC = Can6v9Items[5].YSZ10;
                    log.TMT101DEC = Can6v9Items[6].YSZ10;
                    log.TMT102DEC = Can6v9Items[7].YSZ10;
                    log.TMT103DEC = Can6v9Items[8].YSZ10;
                    log.TMT104DEC = Can6v9Items[9].YSZ10;
                    log.TMT105DEC = Can6v9Items[10].YSZ10;
                    log.TMT106DEC = Can6v9Items[11].YSZ10;
                    log.TMT107DEC = Can6v9Items[12].YSZ10;
                    log.TMT108DEC = Can6v9Items[13].YSZ10;
                    log.TMT109DEC = Can6v9Items[14].YSZ10;
                    log.TMT110DEC = Can6v9Items[15].YSZ10;
                    log.TMT111_b7DEC = Can6v9Items[16].YSZ10;
                    log.TMT111_b6DEC = Can6v9Items[17].YSZ10;
                    log.TMT111_b5DEC = Can6v9Items[18].YSZ10;
                    log.TMT111_b4DEC = Can6v9Items[19].YSZ10;
                    log.TMT111_b3DEC = Can6v9Items[20].YSZ10;
                    log.TMT111_b2DEC = Can6v9Items[21].YSZ10;
                    log.TMT111_b1DEC = Can6v9Items[22].YSZ10;
                    log.TMT111_b0DEC = Can6v9Items[23].YSZ10;
                    log.TMT112_b7DEC = Can6v9Items[24].YSZ10;
                    log.TMT112_b6DEC = Can6v9Items[25].YSZ10;
                    log.TMT112_b5DEC = Can6v9Items[26].YSZ10;
                    log.TMT112_b4DEC = Can6v9Items[27].YSZ10;
                    log.TMT112_b3DEC = Can6v9Items[28].YSZ10;
                    log.TMT112_b2DEC = Can6v9Items[29].YSZ10;
                    log.TMT112_b1DEC = Can6v9Items[30].YSZ10;
                    log.TMT112_b0DEC = Can6v9Items[31].YSZ10;
                    log.TMT113_b7DEC = Can6v9Items[32].YSZ10;
                    log.TMT113_b6DEC = Can6v9Items[33].YSZ10;
                    log.TMT113_b5DEC = Can6v9Items[34].YSZ10;
                    log.TMT113_b4DEC = Can6v9Items[35].YSZ10;
                    log.TMT113_b3DEC = Can6v9Items[36].YSZ10;
                    log.TMT113_b2DEC = Can6v9Items[37].YSZ10;
                    log.TMT113_b1DEC = Can6v9Items[38].YSZ10;
                    log.TMT113_b0DEC = Can6v9Items[39].YSZ10;
                    log.TMT114_b7DEC = Can6v9Items[40].YSZ10;
                    log.TMT114_b6DEC = Can6v9Items[41].YSZ10;
                    log.TMT114_b5DEC = Can6v9Items[42].YSZ10;
                    log.TMT114_b4DEC = Can6v9Items[43].YSZ10;
                    log.TMT114_b3DEC = Can6v9Items[44].YSZ10;
                    log.TMT114_b2DEC = Can6v9Items[45].YSZ10;
                    log.TMT114_b1DEC = Can6v9Items[46].YSZ10;
                    log.TMT114_b0DEC = Can6v9Items[47].YSZ10;
                    log.TMT115DEC = Can6v9Items[48].YSZ10;
                    log.TMT116DEC = Can6v9Items[49].YSZ10;
                    log.TMT117_b7DEC = Can6v9Items[50].YSZ10;
                    log.TMT117_b6DEC = Can6v9Items[51].YSZ10;
                    log.TMT117_b5DEC = Can6v9Items[52].YSZ10;
                    log.TMT117_b4DEC = Can6v9Items[53].YSZ10;
                    log.TMT117_b3DEC = Can6v9Items[54].YSZ10;
                    log.TMT117_b2DEC = Can6v9Items[55].YSZ10;
                    log.TMT117_b1DEC = Can6v9Items[56].YSZ10;
                    log.TMT117_b0DEC = Can6v9Items[57].YSZ10;
                    log.TMT118DEC = Can6v9Items[58].YSZ10;
                    log.TMT119DEC = Can6v9Items[59].YSZ10;
                    log.TMT120_b7DEC = Can6v9Items[60].YSZ10;
                    log.TMT120_b6DEC = Can6v9Items[61].YSZ10;
                    log.TMT120_b5DEC = Can6v9Items[62].YSZ10;
                    log.TMT120_b4DEC = Can6v9Items[63].YSZ10;
                    log.TMT120_b3DEC = Can6v9Items[64].YSZ10;
                    log.TMT120_b2DEC = Can6v9Items[65].YSZ10;
                    log.TMT120_b1DEC = Can6v9Items[66].YSZ10;
                    log.TMT120_b0DEC = Can6v9Items[67].YSZ10;
                    log.TMT121DEC = Can6v9Items[68].YSZ10;
                    log.TMT122DEC = Can6v9Items[69].YSZ10;
                    log.TMT123_b7b6b5DEC = Can6v9Items[70].YSZ10;
                    log.TMT123_b4DEC = Can6v9Items[71].YSZ10;
                    log.TMT123_b3DEC = Can6v9Items[72].YSZ10;
                    log.TMT123_b2DEC = Can6v9Items[73].YSZ10;
                    log.TMT123_b1DEC = Can6v9Items[74].YSZ10;
                    log.TMT123_b0DEC = Can6v9Items[75].YSZ10;
                    log.TMT124_b7DEC = Can6v9Items[76].YSZ10;
                    log.TMT124_b6DEC = Can6v9Items[77].YSZ10;
                    log.TMT124_b5DEC = Can6v9Items[78].YSZ10;
                    log.TMT124_b4DEC = Can6v9Items[79].YSZ10;
                    log.TMT124_b3DEC = Can6v9Items[80].YSZ10;
                    log.TMT124_b2DEC = Can6v9Items[81].YSZ10;
                    log.TMT124_b1DEC = Can6v9Items[82].YSZ10;
                    log.TMT124_b0DEC = Can6v9Items[83].YSZ10;
                    log.TMT125DEC = Can6v9Items[84].YSZ10;
                    log.TMT126DEC = Can6v9Items[85].YSZ10;
                    log.TMT127DEC = Can6v9Items[86].YSZ10;
                    log.TMT128DEC = Can6v9Items[87].YSZ10;
                    log.TMT129DEC = Can6v9Items[88].YSZ10;
                    log.TMT130DEC = Can6v9Items[89].YSZ10;


                    log.Time = DateTime.Now;
                    _canlog2v9Service.SaveAsync(log);
                }
                else if (apidysz == "C7")
                {
                    if (binDataString.Length < (can7v9Item.bitsLength + can7v9Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can7v9Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                        else if (cllx == "21" || cllx == "31" || cllx == "29")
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
                    _can7v9Service.Update(Can7v9Items);
                    //存储历史LOG记录

                    Canlog3v9Entity log = new();
                    log.APID_00C7 = Can7v9Items[0].GCZ;
                    log.FHZLEN_00C7 = Can7v9Items[1].GCZ;
                    log.TAPID_00C7 = Can7v9Items[2].GCZ;
                    log.SID_00C7 = Can7v9Items[3].GCZ;
                    log.CNT_00C7 = Can7v9Items[4].GCZ;
                    log.LEN_00C7 = Can7v9Items[5].GCZ;
                    log.TMT001 = Can7v9Items[6].GCZ;
                    log.TMT003 = Can7v9Items[7].GCZ;
                    log.TMT018 = Can7v9Items[8].GCZ;
                    log.TMT008 = Can7v9Items[9].GCZ;
                    log.TMT109 = Can7v9Items[10].GCZ;
                    log.TMT014_b7 = Can7v9Items[11].GCZ;
                    log.TMT014_b6 = Can7v9Items[12].GCZ;
                    log.TMT014_b5 = Can7v9Items[13].GCZ;
                    log.TMT014_b4 = Can7v9Items[14].GCZ;
                    log.TMT014_b3 = Can7v9Items[15].GCZ;
                    log.TMT014_b2 = Can7v9Items[16].GCZ;
                    log.TMT014_b1 = Can7v9Items[17].GCZ;
                    log.TMT014_b0 = Can7v9Items[18].GCZ;
                    log.TMT015_b7 = Can7v9Items[19].GCZ;
                    log.TMT015_b6 = Can7v9Items[20].GCZ;
                    log.TMT015_b5 = Can7v9Items[21].GCZ;
                    log.TMT015_b4 = Can7v9Items[22].GCZ;
                    log.TMT015_b3 = Can7v9Items[23].GCZ;
                    log.TMT015_b2 = Can7v9Items[24].GCZ;
                    log.TMT015_b1 = Can7v9Items[25].GCZ;
                    log.TMT015_b0 = Can7v9Items[26].GCZ;
                    log.TMT004 = Can7v9Items[27].GCZ;
                    log.TMT013 = Can7v9Items[28].GCZ;
                    log.TMT028_b7 = Can7v9Items[29].GCZ;
                    log.TMT028_b6 = Can7v9Items[30].GCZ;
                    log.TMT028_b5 = Can7v9Items[31].GCZ;
                    log.TMT028_b4b3 = Can7v9Items[32].GCZ;
                    log.TMT028_b2b1b0 = Can7v9Items[33].GCZ;
                    log.TMT027 = Can7v9Items[34].GCZ;
                    log.TMT009 = Can7v9Items[35].GCZ;
                    log.TMT005 = Can7v9Items[36].GCZ;
                    log.TMT022_b7 = Can7v9Items[37].GCZ;
                    log.TMT022_b6 = Can7v9Items[38].GCZ;
                    log.TMT022_b5 = Can7v9Items[39].GCZ;
                    log.TMT022_b4 = Can7v9Items[40].GCZ;
                    log.TMT022_b3 = Can7v9Items[41].GCZ;
                    log.TMT022_b2 = Can7v9Items[42].GCZ;
                    log.TMT022_b1 = Can7v9Items[43].GCZ;
                    log.TMT022_b0 = Can7v9Items[44].GCZ;
                    log.TMT021_b7 = Can7v9Items[45].GCZ;
                    log.TMT021_b6 = Can7v9Items[46].GCZ;
                    log.TMT021_b5 = Can7v9Items[47].GCZ;
                    log.TMT021_b4 = Can7v9Items[48].GCZ;
                    log.TMT021_b3 = Can7v9Items[49].GCZ;
                    log.TMT021_b2 = Can7v9Items[50].GCZ;
                    log.TMT021_b1 = Can7v9Items[51].GCZ;
                    log.TMT021_b0 = Can7v9Items[52].GCZ;
                    log.TMT0000 = Can7v9Items[53].GCZ;



                    log.Time = DateTime.Now;
                    _canlog3v9Service.SaveAsync(log);
                }
                else if (apidysz == "C8")
                {
                    if (binDataString.Length < (can8v9Item.bitsLength + can8v9Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can8v9Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                        else if (cllx == "21" || cllx == "31" || cllx == "29")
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
                    _can8v9Service.Update(Can8v9Items);
                    //存储历史LOG记录

                    Canlog5v9Entity log = new();
                    log.APID_00C8 = Can8v9Items[0].GCZ;
                    log.FHZLEN_00C8 = Can8v9Items[1].GCZ;
                    log.TAPID_00C8 = Can8v9Items[2].GCZ;
                    log.SID_00C8 = Can8v9Items[3].GCZ;
                    log.CNT_00C8 = Can8v9Items[4].GCZ;
                    log.LEN_00C8 = Can8v9Items[5].GCZ;
                    log.TMT501 = Can8v9Items[6].GCZ;
                    log.TMT502 = Can8v9Items[7].GCZ;
                    log.TMT503 = Can8v9Items[8].GCZ;
                    log.TMT504 = Can8v9Items[9].GCZ;
                    log.TMT505 = Can8v9Items[10].GCZ;
                    log.TMT506 = Can8v9Items[11].GCZ;
                    log.TMT507 = Can8v9Items[12].GCZ;
                    log.TMT508 = Can8v9Items[13].GCZ;
                    log.TMT509 = Can8v9Items[14].GCZ;
                    log.TMT510 = Can8v9Items[15].GCZ;
                    log.TMT511 = Can8v9Items[16].GCZ;
                    log.TMT512 = Can8v9Items[17].GCZ;
                    log.TMT513 = Can8v9Items[18].GCZ;
                    log.TMT514 = Can8v9Items[19].GCZ;
                    log.TMT515 = Can8v9Items[20].GCZ;
                    log.TMT516 = Can8v9Items[21].GCZ;
                    log.TMT517 = Can8v9Items[22].GCZ;
                    log.TMT518 = Can8v9Items[23].GCZ;
                    log.TMT519 = Can8v9Items[24].GCZ;
                    log.TMT520 = Can8v9Items[25].GCZ;
                    log.TMT521 = Can8v9Items[26].GCZ;
                    log.TMT522 = Can8v9Items[27].GCZ;
                    log.TMT523 = Can8v9Items[28].GCZ;
                    log.TMT524 = Can8v9Items[29].GCZ;
                    log.TMT525 = Can8v9Items[30].GCZ;
                    log.TMT526 = Can8v9Items[31].GCZ;
                    log.TMT527 = Can8v9Items[32].GCZ;
                    log.TMT528 = Can8v9Items[33].GCZ;
                    log.TMT529 = Can8v9Items[34].GCZ;
                    log.TMT530 = Can8v9Items[35].GCZ;
                    log.TMT531 = Can8v9Items[36].GCZ;
                    log.TMT532 = Can8v9Items[37].GCZ;
                    log.TMT533 = Can8v9Items[38].GCZ;
                    log.TMT534 = Can8v9Items[39].GCZ;
                    log.TMT535 = Can8v9Items[40].GCZ;
                    log.TMT536 = Can8v9Items[41].GCZ;
                    log.TMT537 = Can8v9Items[42].GCZ;
                    log.TMT538 = Can8v9Items[43].GCZ;
                    log.TMT539 = Can8v9Items[44].GCZ;
                    log.TMT540 = Can8v9Items[45].GCZ;
                    log.TMT541 = Can8v9Items[46].GCZ;
                    log.TMT542 = Can8v9Items[47].GCZ;
                    log.TMT543 = Can8v9Items[48].GCZ;
                    log.TMT544 = Can8v9Items[49].GCZ;
                    log.TMT545 = Can8v9Items[50].GCZ;
                    log.TMT546 = Can8v9Items[51].GCZ;
                    log.TMT547 = Can8v9Items[52].GCZ;
                    log.TMT548 = Can8v9Items[53].GCZ;
                    log.TMT549 = Can8v9Items[54].GCZ;
                    log.TMT550 = Can8v9Items[55].GCZ;
                    log.TMT551 = Can8v9Items[56].GCZ;
                    log.TMT552 = Can8v9Items[57].GCZ;
                    log.TMT553 = Can8v9Items[58].GCZ;
                    log.TMT554 = Can8v9Items[59].GCZ;
                    log.TMT555 = Can8v9Items[60].GCZ;
                    log.TMT556 = Can8v9Items[61].GCZ;
                    log.TMT557 = Can8v9Items[62].GCZ;
                    log.TMT558 = Can8v9Items[63].GCZ;
                    log.TMT559 = Can8v9Items[64].GCZ;
                    log.TMT560 = Can8v9Items[65].GCZ;
                    log.TMT561 = Can8v9Items[66].GCZ;
                    log.TMT562 = Can8v9Items[67].GCZ;
                    log.TMT563 = Can8v9Items[68].GCZ;
                    log.TMT564 = Can8v9Items[69].GCZ;
                    log.TMT565 = Can8v9Items[70].GCZ;
                    log.TMT566 = Can8v9Items[71].GCZ;
                    log.TMT567 = Can8v9Items[72].GCZ;
                    log.TMT568 = Can8v9Items[73].GCZ;
                    log.TMT569 = Can8v9Items[74].GCZ;
                    log.TMT570 = Can8v9Items[75].GCZ;
                    log.TMT571 = Can8v9Items[76].GCZ;
                    log.TMT572 = Can8v9Items[77].GCZ;
                    log.TMT573 = Can8v9Items[78].GCZ;
                    log.TMT574 = Can8v9Items[79].GCZ;
                    log.TMT575 = Can8v9Items[80].GCZ;
                    log.TMT576 = Can8v9Items[81].GCZ;
                    log.TMT577 = Can8v9Items[82].GCZ;
                    log.TMT578 = Can8v9Items[83].GCZ;
                    log.TMT579 = Can8v9Items[84].GCZ;
                    log.TMT580 = Can8v9Items[85].GCZ;
                    log.TMT581 = Can8v9Items[86].GCZ;
                    log.TMT582 = Can8v9Items[87].GCZ;
                    log.TMT583 = Can8v9Items[88].GCZ;
                    log.TMT584 = Can8v9Items[89].GCZ;
                    log.TMT585 = Can8v9Items[90].GCZ;
                    log.TMT586 = Can8v9Items[91].GCZ;
                    log.TMT587 = Can8v9Items[92].GCZ;
                    log.TMT588 = Can8v9Items[93].GCZ;
                    log.TMT589 = Can8v9Items[94].GCZ;
                    log.TMT590 = Can8v9Items[95].GCZ;
                    log.TMT591 = Can8v9Items[96].GCZ;
                    log.TMT592 = Can8v9Items[97].GCZ;
                    log.TMT593 = Can8v9Items[98].GCZ;
                    log.TMT594 = Can8v9Items[99].GCZ;
                    log.TMT595 = Can8v9Items[100].GCZ;
                    log.TMT596 = Can8v9Items[101].GCZ;
                    log.TMT597 = Can8v9Items[102].GCZ;
                    log.TMT598 = Can8v9Items[103].GCZ;
                    log.TMT599 = Can8v9Items[104].GCZ;
                    log.TMT600 = Can8v9Items[105].GCZ;
                    log.TMT601 = Can8v9Items[106].GCZ;
                    log.TMT602 = Can8v9Items[107].GCZ;
                    log.TMT603 = Can8v9Items[108].GCZ;
                    log.TMT604 = Can8v9Items[109].GCZ;



                    log.Time = DateTime.Now;
                    _canlog5v9Service.SaveAsync(log);
                }
                else if (apidysz == "CA")
                {
                    if (binDataString.Length < (can12v9Item.bitsLength + can12v9Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can12v9Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                        else if (cllx == "21" || cllx == "31" || cllx == "29")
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
                    _can12v9Service.Update(Can12v9Items);
                    //存储历史LOG记录

                    Canlog8v9Entity log = new();
                    log.APID_00CA = Can12v9Items[0].GCZ;
                    log.FHZLEN_00CA = Can12v9Items[1].GCZ;
                    log.TAPID_00CA = Can12v9Items[2].GCZ;
                    log.SID_00CA = Can12v9Items[3].GCZ;
                    log.CNT_00CA = Can12v9Items[4].GCZ;
                    log.LEN_00CA = Can12v9Items[5].GCZ;
                    log.TMT901 = Can12v9Items[6].GCZ;
                    log.TMT902 = Can12v9Items[7].GCZ;
                    log.TMT903 = Can12v9Items[8].GCZ;
                    log.TMT904 = Can12v9Items[9].GCZ;
                    log.TMT905 = Can12v9Items[10].GCZ;
                    log.TMT906 = Can12v9Items[11].GCZ;
                    log.TMT907 = Can12v9Items[12].GCZ;
                    log.TMT908 = Can12v9Items[13].GCZ;
                    log.TMT909 = Can12v9Items[14].GCZ;
                    log.TMT910 = Can12v9Items[15].GCZ;
                    log.TMT911 = Can12v9Items[16].GCZ;
                    log.TMT912 = Can12v9Items[17].GCZ;
                    log.TMT913 = Can12v9Items[18].GCZ;
                    log.TMT914 = Can12v9Items[19].GCZ;
                    log.TMT915 = Can12v9Items[20].GCZ;
                    log.TMT916 = Can12v9Items[21].GCZ;
                    log.TMT917 = Can12v9Items[22].GCZ;
                    log.TMT918 = Can12v9Items[23].GCZ;
                    log.TMT919 = Can12v9Items[24].GCZ;
                    log.TMT920 = Can12v9Items[25].GCZ;
                    log.TMT921 = Can12v9Items[26].GCZ;
                    log.TMT922 = Can12v9Items[27].GCZ;
                    log.TMT923 = Can12v9Items[28].GCZ;
                    log.TMT924 = Can12v9Items[29].GCZ;
                    log.TMT925 = Can12v9Items[30].GCZ;
                    log.TMT926 = Can12v9Items[31].GCZ;
                    log.TMT927 = Can12v9Items[32].GCZ;
                    log.TMT928 = Can12v9Items[33].GCZ;
                    log.TMT929 = Can12v9Items[34].GCZ;
                    log.TMT930 = Can12v9Items[35].GCZ;
                    log.TMT931 = Can12v9Items[36].GCZ;
                    log.TMT932 = Can12v9Items[37].GCZ;
                    log.TMT933 = Can12v9Items[38].GCZ;
                    log.TMT934 = Can12v9Items[39].GCZ;
                    log.TMT935 = Can12v9Items[40].GCZ;
                    log.TMT936 = Can12v9Items[41].GCZ;
                    log.TMT937 = Can12v9Items[42].GCZ;
                    log.TMT938 = Can12v9Items[43].GCZ;
                    log.TMT939 = Can12v9Items[44].GCZ;
                    log.TMT940 = Can12v9Items[45].GCZ;
                    log.TMT941 = Can12v9Items[46].GCZ;
                    log.TMT942 = Can12v9Items[47].GCZ;
                    log.TMT943 = Can12v9Items[48].GCZ;
                    log.TMT944 = Can12v9Items[49].GCZ;
                    log.TMT945 = Can12v9Items[50].GCZ;
                    log.TMT946 = Can12v9Items[51].GCZ;
                    log.TMT947 = Can12v9Items[52].GCZ;
                    log.TMT948 = Can12v9Items[53].GCZ;
                    log.TMT949 = Can12v9Items[54].GCZ;
                    log.TMT950 = Can12v9Items[55].GCZ;
                    log.TMT951 = Can12v9Items[56].GCZ;
                    log.TMT952 = Can12v9Items[57].GCZ;
                    log.TMT953 = Can12v9Items[58].GCZ;
                    log.TMT954 = Can12v9Items[59].GCZ;
                    log.TMT955 = Can12v9Items[60].GCZ;
                    log.TMT956 = Can12v9Items[61].GCZ;
                    log.TMT957 = Can12v9Items[62].GCZ;
                    log.TMT958 = Can12v9Items[63].GCZ;
                    log.TMT959 = Can12v9Items[64].GCZ;
                    log.TMT960 = Can12v9Items[65].GCZ;
                    log.TMT961 = Can12v9Items[66].GCZ;
                    log.TMT962 = Can12v9Items[67].GCZ;
                    log.TMT963 = Can12v9Items[68].GCZ;
                    log.TMT964 = Can12v9Items[69].GCZ;
                    log.TMT965 = Can12v9Items[70].GCZ;
                    log.TMT966 = Can12v9Items[71].GCZ;
                    log.TMT967 = Can12v9Items[72].GCZ;
                    log.TMT968 = Can12v9Items[73].GCZ;
                    log.TMT969 = Can12v9Items[74].GCZ;
                    log.TMT970 = Can12v9Items[75].GCZ;
                    log.TMT971 = Can12v9Items[76].GCZ;
                    log.TMT972 = Can12v9Items[77].GCZ;
                    log.TMT973 = Can12v9Items[78].GCZ;
                    log.TMT974 = Can12v9Items[79].GCZ;
                    log.TMT975 = Can12v9Items[80].GCZ;




                    log.Time = DateTime.Now;
                    _canlog8v9Service.SaveAsync(log);
                }

            }
            else//C1 巡检包
            {
                if (binDataString.Length < (can10v9Item.bitsLength + can10v9Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can10v9Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");

                    item.YSZ16 = ysz16;

                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                    else if (cllx == "21" || cllx == "31" || cllx == "29")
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
                _can10v9Service.Update(Can10v9Items);
                //存储历史LOG记录

                Canlog7v9Entity log = new();
                log.APID_00C1 = Can10v9Items[0].GCZ;
                log.SID_00C1 = Can10v9Items[1].GCZ;
                log.CNT_00C1 = Can10v9Items[2].GCZ;
                log.LEN_00C1 = Can10v9Items[3].GCZ;
                log.TMT801 = Can10v9Items[4].GCZ;
                log.TMT802 = Can10v9Items[5].GCZ;
                log.TMT803 = Can10v9Items[6].GCZ;
                log.TMT804 = Can10v9Items[7].GCZ;
                log.TMT805 = Can10v9Items[8].GCZ;


                log.Time = DateTime.Now;
                _canlog7v9Service.SaveAsync(log);
            }



        }

        else if (apid16 == "c0" || apid16 == "eb901111")//C0 工作APIID 常规遥测1 C0
        {


            if (fsid == "1" && id == "0000030B")
            {
                if (binDataString.Length < (can1v1Item.bitsLength + can1v1Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can1v1Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart + 16, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                    item.YSZ16 = ysz16;


                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                    else if (cllx == "21" || cllx == "31" || cllx == "29")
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
                _can1v1Service.Update(Can1v1Items);
                //存储历史LOG记录

                Canlog1Entity log = new();
                log.APID_00C0 = Can1v1Items[0].GCZ;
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
                log.TMT014_b7 = Can1v1Items[17].GCZ;
                log.TMT014_b6 = Can1v1Items[18].GCZ;
                log.TMT014_b5 = Can1v1Items[19].GCZ;
                log.TMT014_b4 = Can1v1Items[20].GCZ;
                log.TMT014_b3 = Can1v1Items[21].GCZ;
                log.TMT014_b2 = Can1v1Items[22].GCZ;
                log.TMT014_b1 = Can1v1Items[23].GCZ;
                log.TMT014_b0 = Can1v1Items[24].GCZ;
                log.TMT015_b7 = Can1v1Items[25].GCZ;
                log.TMT015_b6 = Can1v1Items[26].GCZ;
                log.TMT015_b5 = Can1v1Items[27].GCZ;
                log.TMT015_b4 = Can1v1Items[28].GCZ;
                log.TMT015_b3 = Can1v1Items[29].GCZ;
                log.TMT015_b2 = Can1v1Items[30].GCZ;
                log.TMT015_b1 = Can1v1Items[31].GCZ;
                log.TMT015_b0 = Can1v1Items[32].GCZ;
                log.TMT016_b7b6b5b4 = Can1v1Items[33].GCZ;
                log.TMT016_b3 = Can1v1Items[34].GCZ;
                log.TMT016_b2 = Can1v1Items[35].GCZ;
                log.TMT016_b1 = Can1v1Items[36].GCZ;
                log.TMT016_b0 = Can1v1Items[37].GCZ;
                log.TMT017 = Can1v1Items[38].GCZ;
                log.TMT018 = Can1v1Items[39].GCZ;
                log.TMT019 = Can1v1Items[40].GCZ;
                log.TMT020_b7 = Can1v1Items[41].GCZ;
                log.TMT020_b6 = Can1v1Items[42].GCZ;
                log.TMT020_b5 = Can1v1Items[43].GCZ;
                log.TMT020_b4 = Can1v1Items[44].GCZ;
                log.TMT020_b3 = Can1v1Items[45].GCZ;
                log.TMT020_b2 = Can1v1Items[46].GCZ;
                log.TMT020_b1 = Can1v1Items[47].GCZ;
                log.TMT020_b0 = Can1v1Items[48].GCZ;
                log.TMT021_b7 = Can1v1Items[49].GCZ;
                log.TMT021_b6 = Can1v1Items[50].GCZ;
                log.TMT021_b5 = Can1v1Items[51].GCZ;
                log.TMT021_b4 = Can1v1Items[52].GCZ;
                log.TMT021_b3 = Can1v1Items[53].GCZ;
                log.TMT021_b2 = Can1v1Items[54].GCZ;
                log.TMT021_b1 = Can1v1Items[55].GCZ;
                log.TMT021_b0 = Can1v1Items[56].GCZ;
                log.TMT022_b7 = Can1v1Items[57].GCZ;
                log.TMT022_b6 = Can1v1Items[58].GCZ;
                log.TMT022_b5 = Can1v1Items[59].GCZ;
                log.TMT022_b4 = Can1v1Items[60].GCZ;
                log.TMT022_b3 = Can1v1Items[61].GCZ;
                log.TMT022_b2 = Can1v1Items[62].GCZ;
                log.TMT022_b1 = Can1v1Items[63].GCZ;
                log.TMT022_b0 = Can1v1Items[64].GCZ;
                log.TMT023_b7 = Can1v1Items[65].GCZ;
                log.TMT023_b6 = Can1v1Items[66].GCZ;
                log.TMT023_b5 = Can1v1Items[67].GCZ;
                log.TMT023_b4 = Can1v1Items[68].GCZ;
                log.TMT023_b3 = Can1v1Items[69].GCZ;
                log.TMT023_b2 = Can1v1Items[70].GCZ;
                log.TMT023_b1 = Can1v1Items[71].GCZ;
                log.TMT023_b0 = Can1v1Items[72].GCZ;
                log.TMT024_b7b6 = Can1v1Items[73].GCZ;
                log.TMT024_b5b4 = Can1v1Items[74].GCZ;
                log.TMT024_b3b2 = Can1v1Items[75].GCZ;
                log.TMT024_b1 = Can1v1Items[76].GCZ;
                log.TMT024_b0 = Can1v1Items[77].GCZ;
                log.TMT025 = Can1v1Items[78].GCZ;
                log.TMT026 = Can1v1Items[79].GCZ;
                log.TMT027 = Can1v1Items[80].GCZ;
                log.TMT028_b7 = Can1v1Items[81].GCZ;
                log.TMT028_b6 = Can1v1Items[82].GCZ;
                log.TMT028_b5 = Can1v1Items[83].GCZ;
                log.TMT028_b4b3 = Can1v1Items[84].GCZ;
                log.TMT028_b2b1b0 = Can1v1Items[85].GCZ;
                log.TMT029_b7 = Can1v1Items[86].GCZ;
                log.TMT029_b6 = Can1v1Items[87].GCZ;
                log.TMT029_b5 = Can1v1Items[88].GCZ;
                log.TMT029_b4 = Can1v1Items[89].GCZ;
                log.TMT029_b3 = Can1v1Items[90].GCZ;
                log.TMT029_b2 = Can1v1Items[91].GCZ;
                log.TMT029_b1 = Can1v1Items[92].GCZ;
                log.TMT029_b0 = Can1v1Items[93].GCZ;
                log.TMT030 = Can1v1Items[94].GCZ;

                log.APID_00C0DEC = Can1v1Items[0].YSZ10;
                log.SID_00C0DEC = Can1v1Items[1].YSZ10;
                log.CNT_00C0DEC = Can1v1Items[2].YSZ10;
                log.LEN_00C0DEC = Can1v1Items[3].YSZ10;
                log.TMT001DEC = Can1v1Items[4].YSZ10;
                log.TMT002DEC = Can1v1Items[5].YSZ10;
                log.TMT003DEC = Can1v1Items[6].YSZ10;
                log.TMT004DEC = Can1v1Items[7].YSZ10;
                log.TMT005DEC = Can1v1Items[8].YSZ10;
                log.TMT006DEC = Can1v1Items[9].YSZ10;
                log.TMT007DEC = Can1v1Items[10].YSZ10;
                log.TMT008DEC = Can1v1Items[11].YSZ10;
                log.TMT009DEC = Can1v1Items[12].YSZ10;
                log.TMT010DEC = Can1v1Items[13].YSZ10;
                log.TMT011DEC = Can1v1Items[14].YSZ10;
                log.TMT012DEC = Can1v1Items[15].YSZ10;
                log.TMT013DEC = Can1v1Items[16].YSZ10;
                log.TMT014_b7DEC = Can1v1Items[17].YSZ10;
                log.TMT014_b6DEC = Can1v1Items[18].YSZ10;
                log.TMT014_b5DEC = Can1v1Items[19].YSZ10;
                log.TMT014_b4DEC = Can1v1Items[20].YSZ10;
                log.TMT014_b3DEC = Can1v1Items[21].YSZ10;
                log.TMT014_b2DEC = Can1v1Items[22].YSZ10;
                log.TMT014_b1DEC = Can1v1Items[23].YSZ10;
                log.TMT014_b0DEC = Can1v1Items[24].YSZ10;
                log.TMT015_b7DEC = Can1v1Items[25].YSZ10;
                log.TMT015_b6DEC = Can1v1Items[26].YSZ10;
                log.TMT015_b5DEC = Can1v1Items[27].YSZ10;
                log.TMT015_b4DEC = Can1v1Items[28].YSZ10;
                log.TMT015_b3DEC = Can1v1Items[29].YSZ10;
                log.TMT015_b2DEC = Can1v1Items[30].YSZ10;
                log.TMT015_b1DEC = Can1v1Items[31].YSZ10;
                log.TMT015_b0DEC = Can1v1Items[32].YSZ10;
                log.TMT016_b7b6b5b4DEC = Can1v1Items[33].YSZ10;
                log.TMT016_b3DEC = Can1v1Items[34].YSZ10;
                log.TMT016_b2DEC = Can1v1Items[35].YSZ10;
                log.TMT016_b1DEC = Can1v1Items[36].YSZ10;
                log.TMT016_b0DEC = Can1v1Items[37].YSZ10;
                log.TMT017DEC = Can1v1Items[38].YSZ10;
                log.TMT018DEC = Can1v1Items[39].YSZ10;
                log.TMT019DEC = Can1v1Items[40].YSZ10;
                log.TMT020_b7DEC = Can1v1Items[41].YSZ10;
                log.TMT020_b6DEC = Can1v1Items[42].YSZ10;
                log.TMT020_b5DEC = Can1v1Items[43].YSZ10;
                log.TMT020_b4DEC = Can1v1Items[44].YSZ10;
                log.TMT020_b3DEC = Can1v1Items[45].YSZ10;
                log.TMT020_b2DEC = Can1v1Items[46].YSZ10;
                log.TMT020_b1DEC = Can1v1Items[47].YSZ10;
                log.TMT020_b0DEC = Can1v1Items[48].YSZ10;
                log.TMT021_b7DEC = Can1v1Items[49].YSZ10;
                log.TMT021_b6DEC = Can1v1Items[50].YSZ10;
                log.TMT021_b5DEC = Can1v1Items[51].YSZ10;
                log.TMT021_b4DEC = Can1v1Items[52].YSZ10;
                log.TMT021_b3DEC = Can1v1Items[53].YSZ10;
                log.TMT021_b2DEC = Can1v1Items[54].YSZ10;
                log.TMT021_b1DEC = Can1v1Items[55].YSZ10;
                log.TMT021_b0DEC = Can1v1Items[56].YSZ10;
                log.TMT022_b7DEC = Can1v1Items[57].YSZ10;
                log.TMT022_b6DEC = Can1v1Items[58].YSZ10;
                log.TMT022_b5DEC = Can1v1Items[59].YSZ10;
                log.TMT022_b4DEC = Can1v1Items[60].YSZ10;
                log.TMT022_b3DEC = Can1v1Items[61].YSZ10;
                log.TMT022_b2DEC = Can1v1Items[62].YSZ10;
                log.TMT022_b1DEC = Can1v1Items[63].YSZ10;
                log.TMT022_b0DEC = Can1v1Items[64].YSZ10;
                log.TMT023_b7DEC = Can1v1Items[65].YSZ10;
                log.TMT023_b6DEC = Can1v1Items[66].YSZ10;
                log.TMT023_b5DEC = Can1v1Items[67].YSZ10;
                log.TMT023_b4DEC = Can1v1Items[68].YSZ10;
                log.TMT023_b3DEC = Can1v1Items[69].YSZ10;
                log.TMT023_b2DEC = Can1v1Items[70].YSZ10;
                log.TMT023_b1DEC = Can1v1Items[71].YSZ10;
                log.TMT023_b0DEC = Can1v1Items[72].YSZ10;
                log.TMT024_b7b6DEC = Can1v1Items[73].YSZ10;
                log.TMT024_b5b4DEC = Can1v1Items[74].YSZ10;
                log.TMT024_b3b2DEC = Can1v1Items[75].YSZ10;
                log.TMT024_b1DEC = Can1v1Items[76].YSZ10;
                log.TMT024_b0DEC = Can1v1Items[77].YSZ10;
                log.TMT025DEC = Can1v1Items[78].YSZ10;
                log.TMT026DEC = Can1v1Items[79].YSZ10;
                log.TMT027DEC = Can1v1Items[80].YSZ10;
                log.TMT028_b7DEC = Can1v1Items[81].YSZ10;
                log.TMT028_b6DEC = Can1v1Items[82].YSZ10;
                log.TMT028_b5DEC = Can1v1Items[83].YSZ10;
                log.TMT028_b4b3DEC = Can1v1Items[84].YSZ10;
                log.TMT028_b2b1b0DEC = Can1v1Items[85].YSZ10;
                log.TMT029_b7DEC = Can1v1Items[86].YSZ10;
                log.TMT029_b6DEC = Can1v1Items[87].YSZ10;
                log.TMT029_b5DEC = Can1v1Items[88].YSZ10;
                log.TMT029_b4DEC = Can1v1Items[89].YSZ10;
                log.TMT029_b3DEC = Can1v1Items[90].YSZ10;
                log.TMT029_b2DEC = Can1v1Items[91].YSZ10;
                log.TMT029_b1DEC = Can1v1Items[92].YSZ10;
                log.TMT029_b0DEC = Can1v1Items[93].YSZ10;
                log.TMT030DEC = Can1v1Items[94].YSZ10;





                log.TIME = DateTime.Now;
                _canlog1Service.SaveAsync(log);
            }

            else if (fsid == "2" && id == "00000783" || id == "00000787")
            {
                if (binDataString.Length < (can1v2Item.bitsLength + can1v2Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can1v2Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;

                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
                    if (item.GCZ != gcz)
                    {
                        item.GCZ = gcz;
                        item.GCZ2 = 1;
                        item.Time = DateTime.Now;
                    }
                    else
                    {
                        item.GCZ2 = 0;
                        item.Time = DateTime.Now;
                    }
                }
                // 批量更新数据库
                _can1v2Service.Update(Can1v2Items);

                //存储历史LOG记录

                Canlog1v2Entity log = new();

                log.APID_00C0 = Can1v2Items[0].GCZ;
                log.TMT001 = Can1v2Items[1].GCZ;
                log.TMT002 = Can1v2Items[2].GCZ;
                log.TMT003 = Can1v2Items[3].GCZ;
                log.TMT004 = Can1v2Items[4].GCZ;
                log.TMT005 = Can1v2Items[5].GCZ;
                log.TMT006 = Can1v2Items[6].GCZ;
                log.TMT007 = Can1v2Items[7].GCZ;
                log.TMT008 = Can1v2Items[8].GCZ;
                log.TMT009 = Can1v2Items[9].GCZ;
                log.TMT010 = Can1v2Items[10].GCZ;
                log.TMT011 = Can1v2Items[11].GCZ;
                log.TMT012 = Can1v2Items[12].GCZ;
                log.TMT013 = Can1v2Items[13].GCZ;
                log.TMT014 = Can1v2Items[14].GCZ;
                log.TMT015 = Can1v2Items[15].GCZ;
                log.TMT016 = Can1v2Items[16].GCZ;
                log.TMT017 = Can1v2Items[17].GCZ;
                log.TMT018 = Can1v2Items[18].GCZ;
                log.TMT019 = Can1v2Items[19].GCZ;
                log.TMT020 = Can1v2Items[20].GCZ;
                log.TMT021 = Can1v2Items[21].GCZ;
                log.TMT022 = Can1v2Items[22].GCZ;
                log.TMT023 = Can1v2Items[23].GCZ;
                log.TMT024 = Can1v2Items[24].GCZ;
                log.TMT025 = Can1v2Items[25].GCZ;
                log.TMT026 = Can1v2Items[26].GCZ;
                log.TMT027 = Can1v2Items[27].GCZ;
                log.TMT028 = Can1v2Items[28].GCZ;
                log.TMT029 = Can1v2Items[29].GCZ;
                log.TMT030 = Can1v2Items[30].GCZ;
                log.TMT031 = Can1v2Items[31].GCZ;
                log.TMT032 = Can1v2Items[32].GCZ;
                log.TMT033 = Can1v2Items[33].GCZ;
                log.TMT034 = Can1v2Items[34].GCZ;
                log.TMT035 = Can1v2Items[35].GCZ;
                log.TMT036 = Can1v2Items[36].GCZ;
                log.TMT037 = Can1v2Items[37].GCZ;
                log.TMT038 = Can1v2Items[38].GCZ;
                log.TMT039 = Can1v2Items[39].GCZ;
                log.TMT040 = Can1v2Items[40].GCZ;
                log.TMT041 = Can1v2Items[41].GCZ;
                log.TMT042 = Can1v2Items[42].GCZ;
                log.TMT043 = Can1v2Items[43].GCZ;
                log.TMT044 = Can1v2Items[44].GCZ;
                log.TMT045 = Can1v2Items[45].GCZ;
                log.TMT046 = Can1v2Items[46].GCZ;
                log.TMT047 = Can1v2Items[47].GCZ;
                log.TMT048 = Can1v2Items[48].GCZ;
                log.TMT049 = Can1v2Items[49].GCZ;
                log.TMT050 = Can1v2Items[50].GCZ;
                log.TMT051 = Can1v2Items[51].GCZ;
                log.TMT052 = Can1v2Items[52].GCZ;
                log.TMT053 = Can1v2Items[53].GCZ;
                log.TMT054 = Can1v2Items[54].GCZ;
                log.TMT055 = Can1v2Items[55].GCZ;
                log.TMT056 = Can1v2Items[56].GCZ;
                log.TMT057 = Can1v2Items[57].GCZ;
                log.TMT058 = Can1v2Items[58].GCZ;
                log.TMT059 = Can1v2Items[59].GCZ;
                log.TMT060 = Can1v2Items[60].GCZ;
                log.TMT061 = Can1v2Items[61].GCZ;
                log.TMT062 = Can1v2Items[62].GCZ;
                log.TMT063 = Can1v2Items[63].GCZ;
                log.TMT064 = Can1v2Items[64].GCZ;
                log.TMT065 = Can1v2Items[65].GCZ;
                log.TMT066 = Can1v2Items[66].GCZ;
                log.TMT067 = Can1v2Items[67].GCZ;
                log.TMT068 = Can1v2Items[68].GCZ;
                log.TMT069 = Can1v2Items[69].GCZ;
                log.TMT070 = Can1v2Items[70].GCZ;
                log.TMT071 = Can1v2Items[71].GCZ;
                log.TMT072 = Can1v2Items[72].GCZ;
                log.TMT073 = Can1v2Items[73].GCZ;
                log.TMT074 = Can1v2Items[74].GCZ;
                log.TMT075 = Can1v2Items[75].GCZ;
                log.TMT076 = Can1v2Items[76].GCZ;
                log.TMT077 = Can1v2Items[77].GCZ;
                log.TMT078 = Can1v2Items[78].GCZ;
                log.TMT079 = Can1v2Items[79].GCZ;
                log.TMT080 = Can1v2Items[80].GCZ;
                log.TMT081 = Can1v2Items[81].GCZ;
                log.TMT082 = Can1v2Items[82].GCZ;
                log.TMT083 = Can1v2Items[83].GCZ;
                log.TMT084 = Can1v2Items[84].GCZ;
                log.TMT085 = Can1v2Items[85].GCZ;
                log.TMT086 = Can1v2Items[86].GCZ;
                log.TMT087 = Can1v2Items[87].GCZ;
                log.TMT088 = Can1v2Items[88].GCZ;
                log.TMT089 = Can1v2Items[89].GCZ;
                log.TMT090 = Can1v2Items[90].GCZ;
                log.TMT091 = Can1v2Items[91].GCZ;
                log.TMT092 = Can1v2Items[92].GCZ;
                log.TMT093 = Can1v2Items[93].GCZ;
                log.TMT094 = Can1v2Items[94].GCZ;
                log.TMT095 = Can1v2Items[95].GCZ;
                log.TMT096 = Can1v2Items[96].GCZ;
                log.TMT097 = Can1v2Items[97].GCZ;
                log.TMT098 = Can1v2Items[98].GCZ;
                log.TMT099 = Can1v2Items[99].GCZ;
                log.TMT100 = Can1v2Items[100].GCZ;
                log.TMT101 = Can1v2Items[101].GCZ;
                log.TMT102 = Can1v2Items[102].GCZ;
                log.TMT103 = Can1v2Items[103].GCZ;
                log.TMT104 = Can1v2Items[104].GCZ;
                log.TMT105 = Can1v2Items[105].GCZ;
                log.TMT106 = Can1v2Items[106].GCZ;
                log.TMT107 = Can1v2Items[107].GCZ;
                log.TMT108 = Can1v2Items[108].GCZ;
                log.TMT109 = Can1v2Items[109].GCZ;
                log.TMT110 = Can1v2Items[110].GCZ;
                log.TMT111 = Can1v2Items[111].GCZ;
                log.TMT112 = Can1v2Items[112].GCZ;
                log.TMT113 = Can1v2Items[113].GCZ;
                log.TMT114 = Can1v2Items[114].GCZ;
                log.TMT115 = Can1v2Items[115].GCZ;
                log.TMT116 = Can1v2Items[116].GCZ;
                log.TMT117 = Can1v2Items[117].GCZ;
                log.TMT118 = Can1v2Items[118].GCZ;
                log.TMT119 = Can1v2Items[119].GCZ;
                log.TMT120 = Can1v2Items[120].GCZ;
                log.TMT121 = Can1v2Items[121].GCZ;
                log.TMT122 = Can1v2Items[122].GCZ;
                log.TMT123 = Can1v2Items[123].GCZ;
                log.TMT124 = Can1v2Items[124].GCZ;
                log.TMT125 = Can1v2Items[125].GCZ;
                log.TMT126 = Can1v2Items[126].GCZ;
                log.TMT127 = Can1v2Items[127].GCZ;
                log.TMT128 = Can1v2Items[128].GCZ;
                log.TMT129 = Can1v2Items[129].GCZ;
                log.TMT130 = Can1v2Items[130].GCZ;
                log.TMT131 = Can1v2Items[131].GCZ;
                log.TMT132 = Can1v2Items[132].GCZ;
                log.TMT133 = Can1v2Items[133].GCZ;
                log.TMT134 = Can1v2Items[134].GCZ;
                log.TMT135 = Can1v2Items[135].GCZ;
                log.TMT136 = Can1v2Items[136].GCZ;
                log.TMT137 = Can1v2Items[137].GCZ;
                log.TMT138 = Can1v2Items[138].GCZ;
                log.TMT139 = Can1v2Items[139].GCZ;
                log.TMT140 = Can1v2Items[140].GCZ;
                log.TMT141 = Can1v2Items[141].GCZ;
                log.TMT142 = Can1v2Items[142].GCZ;
                log.TMT143 = Can1v2Items[143].GCZ;
                log.TMT144 = Can1v2Items[144].GCZ;
                log.TMT145 = Can1v2Items[145].GCZ;
                log.TMT146 = Can1v2Items[146].GCZ;
                log.TMT147 = Can1v2Items[147].GCZ;
                log.TMT148 = Can1v2Items[148].GCZ;
                log.TMT149 = Can1v2Items[149].GCZ;
                log.TMT150 = Can1v2Items[150].GCZ;
                log.TMT151 = Can1v2Items[151].GCZ;
                log.TMT152 = Can1v2Items[152].GCZ;
                log.TMT153 = Can1v2Items[153].GCZ;
                log.TMT154 = Can1v2Items[154].GCZ;
                log.TMT155 = Can1v2Items[155].GCZ;
                log.TMT156 = Can1v2Items[156].GCZ;
                log.TMT157 = Can1v2Items[157].GCZ;
                log.TMT158 = Can1v2Items[158].GCZ;
                log.TMT159 = Can1v2Items[159].GCZ;
                log.TMT160 = Can1v2Items[160].GCZ;
                log.TMT161 = Can1v2Items[161].GCZ;
                log.TMT162 = Can1v2Items[162].GCZ;
                log.TMT163 = Can1v2Items[163].GCZ;
                log.TMT164 = Can1v2Items[164].GCZ;
                log.TMT165 = Can1v2Items[165].GCZ;
                log.TMT166 = Can1v2Items[166].GCZ;
                log.TMT167 = Can1v2Items[167].GCZ;
                log.TMT168 = Can1v2Items[168].GCZ;
                log.TMT169 = Can1v2Items[169].GCZ;
                log.TMT170 = Can1v2Items[170].GCZ;
                log.TMT171 = Can1v2Items[171].GCZ;
                log.TMT172 = Can1v2Items[172].GCZ;
                log.TMT173 = Can1v2Items[173].GCZ;
                log.TMT174 = Can1v2Items[174].GCZ;
                log.TMT175 = Can1v2Items[175].GCZ;
                log.TMT176 = Can1v2Items[176].GCZ;
                log.TMT177 = Can1v2Items[177].GCZ;
                log.TMT178 = Can1v2Items[178].GCZ;
                log.TMT179 = Can1v2Items[179].GCZ;


                log.Time = DateTime.Now;
                _canlog1v2Service.SaveAsync(log);
            }
            else if (fsid == "3" && id == "0000030B")
            {
                if (binDataString.Length < (can1v3Item.bitsLength + can1v3Item.bitsStart))
                {
                    return;
                }



                foreach (var item in Can1v3Items)//根据实时显示界面 抓取最新数据
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;

                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                    item.Time = DateTime.Now;
                }
                // 批量更新数据库
                _can1v3Service.Update(Can1v3Items);



                //存储历史LOG记录

                Canlog1v3Entity log = new();

                log.APID_00C0 = Can1v3Items[0].GCZ;
                log.FRA_LEN_00C0 = Can1v3Items[1].GCZ;
                log.SID_00C0 = Can1v3Items[2].GCZ;
                log.CNT_00C0 = Can1v3Items[3].GCZ;
                log.LEN_00C0 = Can1v3Items[4].GCZ;
                log.TMT001 = Can1v3Items[5].GCZ;
                log.TMT002 = Can1v3Items[6].GCZ;
                log.TMT003 = Can1v3Items[7].GCZ;
                log.TMT004 = Can1v3Items[8].GCZ;
                log.TMT005 = Can1v3Items[9].GCZ;
                log.TMT006 = Can1v3Items[10].GCZ;
                log.TMT007 = Can1v3Items[11].GCZ;
                log.TMT008 = Can1v3Items[12].GCZ;
                log.TMT009 = Can1v3Items[13].GCZ;
                log.TMT010 = Can1v3Items[14].GCZ;
                log.TMT011 = Can1v3Items[15].GCZ;
                log.TMT012 = Can1v3Items[16].GCZ;
                log.TMT013 = Can1v3Items[17].GCZ;
                log.TMT014 = Can1v3Items[18].GCZ;
                log.TMT015 = Can1v3Items[19].GCZ;
                log.TMT016 = Can1v3Items[20].GCZ;
                log.TMT017 = Can1v3Items[21].GCZ;
                log.TMT018 = Can1v3Items[22].GCZ;
                log.TMT019 = Can1v3Items[23].GCZ;
                log.TMT020 = Can1v3Items[24].GCZ;
                log.TMT021 = Can1v3Items[25].GCZ;
                log.TMT022 = Can1v3Items[26].GCZ;
                log.TMT023 = Can1v3Items[27].GCZ;
                log.TMT024 = Can1v3Items[28].GCZ;
                log.TMT025 = Can1v3Items[29].GCZ;
                log.TMT026 = Can1v3Items[30].GCZ;
                log.TMT027 = Can1v3Items[31].GCZ;
                log.TMT028 = Can1v3Items[32].GCZ;
                log.TMT029 = Can1v3Items[33].GCZ;
                log.TMT030 = Can1v3Items[34].GCZ;
                log.TMT031 = Can1v3Items[35].GCZ;
                log.TMT032 = Can1v3Items[36].GCZ;
                log.TMT033 = Can1v3Items[37].GCZ;
                log.TMT034 = Can1v3Items[38].GCZ;
                log.TMT035 = Can1v3Items[39].GCZ;
                log.TMT036 = Can1v3Items[40].GCZ;
                log.TMT037 = Can1v3Items[41].GCZ;
                log.TMT038 = Can1v3Items[42].GCZ;
                log.TMT039 = Can1v3Items[43].GCZ;
                log.TMT040 = Can1v3Items[44].GCZ;
                log.TMT041 = Can1v3Items[45].GCZ;
                log.TMT042 = Can1v3Items[46].GCZ;
                log.TMT043 = Can1v3Items[47].GCZ;
                log.TMT044 = Can1v3Items[48].GCZ;
                log.TMT045 = Can1v3Items[49].GCZ;
                log.TMT046 = Can1v3Items[50].GCZ;
                log.TMT047 = Can1v3Items[51].GCZ;
                log.TMT048 = Can1v3Items[52].GCZ;
                log.TMT049 = Can1v3Items[53].GCZ;
                log.TMT050 = Can1v3Items[54].GCZ;
                log.TMT051 = Can1v3Items[55].GCZ;
                log.TMT052 = Can1v3Items[56].GCZ;
                log.TMT053 = Can1v3Items[57].GCZ;
                log.TMT054 = Can1v3Items[58].GCZ;
                log.TMT055 = Can1v3Items[59].GCZ;
                log.TMT056 = Can1v3Items[60].GCZ;
                log.TMT057 = Can1v3Items[61].GCZ;
                log.TMT058 = Can1v3Items[62].GCZ;
                log.TMT059 = Can1v3Items[63].GCZ;
                log.TMT060 = Can1v3Items[64].GCZ;
                log.TMT061 = Can1v3Items[65].GCZ;
                log.TMT062 = Can1v3Items[66].GCZ;
                log.TMT063 = Can1v3Items[67].GCZ;
                log.TMT064 = Can1v3Items[68].GCZ;
                log.TMT065 = Can1v3Items[69].GCZ;
                log.TMT066 = Can1v3Items[70].GCZ;
                log.TMT067 = Can1v3Items[71].GCZ;
                log.TMT068 = Can1v3Items[72].GCZ;
                log.TMT069 = Can1v3Items[73].GCZ;
                log.TMT070 = Can1v3Items[74].GCZ;



                log.Time = DateTime.Now;
                _canlog1v3Service.SaveAsync(log);
            }
            else if (fsid == "4" && id == "03FF7260")
            {
                if (binDataString.Length < (can1v4Item.bitsLength + can1v4Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can1v4Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;

                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                _can1v4Service.Update(Can1v4Items);

                //存储历史LOG记录

                Canlog1v4Entity log = new();
                log.APID_00C0 = Can1v4Items[1].GCZ;
                log.W01W02 = Can1v4Items[1].GCZ;
                log.W03W04 = Can1v4Items[2].GCZ;
                log.W05 = Can1v4Items[3].GCZ;
                log.W06 = Can1v4Items[4].GCZ;
                log.W07W08 = Can1v4Items[5].GCZ;
                log.W09W10 = Can1v4Items[6].GCZ;
                log.W11W12 = Can1v4Items[7].GCZ;
                log.W13W14 = Can1v4Items[8].GCZ;
                log.W15W16 = Can1v4Items[9].GCZ;
                log.W17W18 = Can1v4Items[10].GCZ;
                log.W19W20 = Can1v4Items[11].GCZ;
                log.W21W22 = Can1v4Items[12].GCZ;
                log.W23W24 = Can1v4Items[13].GCZ;
                log.W25W26 = Can1v4Items[14].GCZ;
                log.W27W28 = Can1v4Items[15].GCZ;
                log.W29W30 = Can1v4Items[16].GCZ;
                log.W31W32 = Can1v4Items[17].GCZ;
                log.W33W34 = Can1v4Items[18].GCZ;
                log.W35W36 = Can1v4Items[19].GCZ;
                log.W37W38 = Can1v4Items[20].GCZ;
                log.W39W40 = Can1v4Items[21].GCZ;
                log.W41_b7 = Can1v4Items[22].GCZ;
                log.W41_b6 = Can1v4Items[23].GCZ;
                log.W41_b5 = Can1v4Items[24].GCZ;
                log.W41_b4 = Can1v4Items[25].GCZ;
                log.W41_b3 = Can1v4Items[26].GCZ;
                log.W41_b2 = Can1v4Items[27].GCZ;
                log.W41_b1 = Can1v4Items[28].GCZ;
                log.W41_b0 = Can1v4Items[29].GCZ;
                log.W42_b7 = Can1v4Items[30].GCZ;
                log.W42_b6 = Can1v4Items[31].GCZ;
                log.W42_b5 = Can1v4Items[32].GCZ;
                log.W42_b4 = Can1v4Items[33].GCZ;
                log.W42_b3 = Can1v4Items[34].GCZ;
                log.W42_b2 = Can1v4Items[35].GCZ;
                log.W42_b1 = Can1v4Items[36].GCZ;
                log.W42_b0 = Can1v4Items[37].GCZ;
                log.W43W44W45W56 = Can1v4Items[38].GCZ;
                log.W47W48W49W50 = Can1v4Items[39].GCZ;
                log.W51_b7 = Can1v4Items[40].GCZ;
                log.W51_b6 = Can1v4Items[41].GCZ;
                log.W51_b5 = Can1v4Items[42].GCZ;
                log.W51_b4 = Can1v4Items[43].GCZ;
                log.W51_b3 = Can1v4Items[44].GCZ;
                log.W51_b2 = Can1v4Items[45].GCZ;
                log.W51_b1 = Can1v4Items[46].GCZ;
                log.W51_b0 = Can1v4Items[47].GCZ;
                log.W52_b7 = Can1v4Items[48].GCZ;
                log.W52_b6 = Can1v4Items[49].GCZ;
                log.W52_b5 = Can1v4Items[50].GCZ;
                log.W52_b4 = Can1v4Items[51].GCZ;
                log.W52_b3 = Can1v4Items[52].GCZ;
                log.W52_b2 = Can1v4Items[53].GCZ;
                log.W52_b1 = Can1v4Items[54].GCZ;
                log.W52_b0 = Can1v4Items[55].GCZ;
                log.W53_b7 = Can1v4Items[56].GCZ;
                log.W53_b6 = Can1v4Items[57].GCZ;
                log.W53_b5 = Can1v4Items[58].GCZ;
                log.W53_b4 = Can1v4Items[59].GCZ;
                log.W53_b3 = Can1v4Items[60].GCZ;
                log.W53_b2 = Can1v4Items[61].GCZ;
                log.W53_b1 = Can1v4Items[62].GCZ;
                log.W53_b0 = Can1v4Items[63].GCZ;
                log.W54_b7 = Can1v4Items[64].GCZ;
                log.W54_b6 = Can1v4Items[65].GCZ;
                log.W54_b5 = Can1v4Items[66].GCZ;
                log.W54_b4 = Can1v4Items[67].GCZ;
                log.W54_b3 = Can1v4Items[68].GCZ;
                log.W54_b2 = Can1v4Items[69].GCZ;
                log.W54_b1 = Can1v4Items[70].GCZ;
                log.W54_b0 = Can1v4Items[71].GCZ;
                log.W55_b7 = Can1v4Items[72].GCZ;
                log.W55_b6 = Can1v4Items[73].GCZ;
                log.W55_b5 = Can1v4Items[74].GCZ;
                log.W55_b4 = Can1v4Items[75].GCZ;
                log.W55_b3 = Can1v4Items[76].GCZ;
                log.W55_b2 = Can1v4Items[77].GCZ;
                log.W55_b1 = Can1v4Items[78].GCZ;
                log.W55_b0 = Can1v4Items[79].GCZ;
                log.W56_b7b6 = Can1v4Items[80].GCZ;
                log.W56_b5b4 = Can1v4Items[81].GCZ;
                log.W56_b3b2 = Can1v4Items[82].GCZ;
                log.W56_b1 = Can1v4Items[83].GCZ;
                log.W56_b0 = Can1v4Items[84].GCZ;
                log.W57W58 = Can1v4Items[85].GCZ;
                log.W59W60 = Can1v4Items[86].GCZ;
                log.W61W62 = Can1v4Items[87].GCZ;
                log.W63W64 = Can1v4Items[88].GCZ;
                log.W65W66 = Can1v4Items[89].GCZ;
                log.W67W68 = Can1v4Items[90].GCZ;
                log.W69W70 = Can1v4Items[91].GCZ;
                log.W71_b7 = Can1v4Items[92].GCZ;
                log.W71_b6 = Can1v4Items[93].GCZ;
                log.W71_b5 = Can1v4Items[94].GCZ;
                log.W71_b4 = Can1v4Items[95].GCZ;
                log.W71_b3 = Can1v4Items[96].GCZ;
                log.W71_b2 = Can1v4Items[97].GCZ;
                log.W71_b1 = Can1v4Items[98].GCZ;
                log.W71_b0 = Can1v4Items[99].GCZ;
                log.W72_b7 = Can1v4Items[100].GCZ;
                log.W72_b6 = Can1v4Items[101].GCZ;
                log.W72_b5 = Can1v4Items[102].GCZ;
                log.W72_b4 = Can1v4Items[103].GCZ;
                log.W72_b3 = Can1v4Items[104].GCZ;
                log.W72_b2 = Can1v4Items[105].GCZ;
                log.W72_b1 = Can1v4Items[106].GCZ;
                log.W72_b0 = Can1v4Items[107].GCZ;
                log.W73_b7 = Can1v4Items[108].GCZ;
                log.W73_b6 = Can1v4Items[109].GCZ;
                log.W73_b5 = Can1v4Items[110].GCZ;
                log.W73_b4 = Can1v4Items[111].GCZ;
                log.W73_b3 = Can1v4Items[112].GCZ;
                log.W73_b2 = Can1v4Items[113].GCZ;
                log.W73_b1 = Can1v4Items[114].GCZ;
                log.W73_b0 = Can1v4Items[115].GCZ;
                log.W74 = Can1v4Items[116].GCZ;
                log.W75_b7 = Can1v4Items[117].GCZ;
                log.W75_b6 = Can1v4Items[118].GCZ;
                log.W75_b5 = Can1v4Items[119].GCZ;
                log.W75_b4 = Can1v4Items[120].GCZ;
                log.W75_b3 = Can1v4Items[121].GCZ;
                log.W75_b2 = Can1v4Items[122].GCZ;
                log.W75_b1 = Can1v4Items[123].GCZ;
                log.W75_b0 = Can1v4Items[124].GCZ;
                log.W76_b7 = Can1v4Items[125].GCZ;
                log.W76_b6 = Can1v4Items[126].GCZ;
                log.W76_b5 = Can1v4Items[127].GCZ;
                log.W76_b4 = Can1v4Items[128].GCZ;
                log.W76_b3 = Can1v4Items[129].GCZ;
                log.W76_b2 = Can1v4Items[130].GCZ;
                log.W76_b1 = Can1v4Items[131].GCZ;
                log.W76_b0 = Can1v4Items[132].GCZ;
                log.W77_b7 = Can1v4Items[133].GCZ;
                log.W77_b6 = Can1v4Items[134].GCZ;
                log.W77_b5 = Can1v4Items[135].GCZ;
                log.W77_b4 = Can1v4Items[136].GCZ;
                log.W77_b3 = Can1v4Items[137].GCZ;
                log.W77_b2 = Can1v4Items[138].GCZ;
                log.W77_b1 = Can1v4Items[139].GCZ;
                log.W77_b0 = Can1v4Items[140].GCZ;
                log.W78_b7 = Can1v4Items[141].GCZ;
                log.W78_b6 = Can1v4Items[142].GCZ;
                log.W78_b5 = Can1v4Items[143].GCZ;
                log.W78_b4b3 = Can1v4Items[144].GCZ;
                log.W78_b2b1b0 = Can1v4Items[145].GCZ;
                log.W79_b7 = Can1v4Items[146].GCZ;
                log.W79_b6 = Can1v4Items[147].GCZ;
                log.W79_b5 = Can1v4Items[148].GCZ;
                log.W79_b4 = Can1v4Items[149].GCZ;
                log.W79_b3 = Can1v4Items[150].GCZ;
                log.W79_b2 = Can1v4Items[151].GCZ;
                log.W79_b1 = Can1v4Items[152].GCZ;
                log.W79_b0 = Can1v4Items[153].GCZ;
                log.W80 = Can1v4Items[154].GCZ;
                log.W81 = Can1v4Items[155].GCZ;
                log.W82 = Can1v4Items[156].GCZ;
                log.W83 = Can1v4Items[157].GCZ;
                log.W84W85 = Can1v4Items[158].GCZ;
                log.W86W87 = Can1v4Items[159].GCZ;
                log.W88 = Can1v4Items[160].GCZ;
                log.W89W90 = Can1v4Items[161].GCZ;



                log.Time = DateTime.Now;
                _canlog1v4Service.SaveAsync(log);
            }
            else if (fsid == "5" && id == "0000030B")
            {
                if (binDataString.Length < (can1v5Item.bitsLength + can1v5Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can1v5Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;

                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                    else if (cllx == "21" || cllx == "31" || cllx == "29")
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
                _can1v5Service.Update(Can1v5Items);

                //存储历史LOG记录

                Canlog1v5Entity log = new();
                log.TAPID_00C0 = Can1v5Items[2].GCZ;
                log.FRA_LEN_00C0 = Can1v5Items[1].GCZ;
                log.APID_00C0 = Can1v5Items[2].GCZ;
                log.SCNT_00C0 = Can1v5Items[3].GCZ;
                log.LEN_00C0 = Can1v5Items[4].GCZ;
                log.TMT001 = Can1v5Items[5].GCZ;
                log.TMT002 = Can1v5Items[6].GCZ;
                log.TMT003 = Can1v5Items[7].GCZ;
                log.TMT004 = Can1v5Items[8].GCZ;
                log.TMT005 = Can1v5Items[9].GCZ;
                log.TMT006 = Can1v5Items[10].GCZ;
                log.TMT007 = Can1v5Items[11].GCZ;
                log.TMT008 = Can1v5Items[12].GCZ;
                log.TMT009 = Can1v5Items[13].GCZ;
                log.TMT010 = Can1v5Items[14].GCZ;
                log.TMT011 = Can1v5Items[15].GCZ;
                log.TMT012 = Can1v5Items[16].GCZ;
                log.TMT013 = Can1v5Items[17].GCZ;
                log.TMT014 = Can1v5Items[18].GCZ;
                log.TMT015 = Can1v5Items[19].GCZ;
                log.TMT016 = Can1v5Items[20].GCZ;
                log.TMT017 = Can1v5Items[21].GCZ;
                log.TMT018 = Can1v5Items[22].GCZ;
                log.TMT019 = Can1v5Items[23].GCZ;
                log.TMT020 = Can1v5Items[24].GCZ;
                log.TMT021 = Can1v5Items[25].GCZ;
                log.TMT022 = Can1v5Items[26].GCZ;
                log.TMT023 = Can1v5Items[27].GCZ;
                log.TMT024 = Can1v5Items[28].GCZ;
                log.TMT025 = Can1v5Items[29].GCZ;
                log.TMT026 = Can1v5Items[30].GCZ;
                log.TMT027 = Can1v5Items[31].GCZ;
                log.TMT028 = Can1v5Items[32].GCZ;
                log.TMT029 = Can1v5Items[33].GCZ;
                log.TMT030 = Can1v5Items[34].GCZ;
                log.TMT031 = Can1v5Items[35].GCZ;
                log.TMT032 = Can1v5Items[36].GCZ;
                log.TMT033 = Can1v5Items[37].GCZ;
                log.TMT034 = Can1v5Items[38].GCZ;
                log.TMT035 = Can1v5Items[39].GCZ;
                log.TMT036 = Can1v5Items[40].GCZ;
                log.TMT037 = Can1v5Items[41].GCZ;
                log.TMT038 = Can1v5Items[42].GCZ;
                log.TMT039 = Can1v5Items[43].GCZ;
                log.TMT040 = Can1v5Items[44].GCZ;
                log.TMT041 = Can1v5Items[45].GCZ;
                log.TMT042 = Can1v5Items[46].GCZ;
                log.TMT043 = Can1v5Items[47].GCZ;
                log.TMT044 = Can1v5Items[48].GCZ;
                log.TMT045 = Can1v5Items[49].GCZ;
                log.TMT046 = Can1v5Items[50].GCZ;
                log.TMT047 = Can1v5Items[51].GCZ;
                log.TMT048 = Can1v5Items[52].GCZ;
                log.TMT049 = Can1v5Items[53].GCZ;
                log.TMT050 = Can1v5Items[54].GCZ;
                log.TMT051 = Can1v5Items[55].GCZ;
                log.TMT052 = Can1v5Items[56].GCZ;
                log.TMT053 = Can1v5Items[57].GCZ;
                log.TMT054 = Can1v5Items[58].GCZ;
                log.TMT055 = Can1v5Items[59].GCZ;
                log.TMT056 = Can1v5Items[60].GCZ;
                log.TMT057 = Can1v5Items[61].GCZ;
                log.TMT058 = Can1v5Items[62].GCZ;
                log.TMT059 = Can1v5Items[63].GCZ;
                log.TMT060 = Can1v5Items[64].GCZ;
                log.TMT061 = Can1v5Items[65].GCZ;
                log.TMT062 = Can1v5Items[66].GCZ;
                log.TMT063 = Can1v5Items[67].GCZ;
                log.TMT064 = Can1v5Items[68].GCZ;
                log.TMT065 = Can1v5Items[69].GCZ;
                log.TMT066 = Can1v5Items[70].GCZ;
                log.TMT067 = Can1v5Items[71].GCZ;
                log.TMT068 = Can1v5Items[72].GCZ;
                log.TMT069 = Can1v5Items[73].GCZ;
                log.TMT070 = Can1v5Items[74].GCZ;
                log.FRA_LEN_00C0DEC = Can1v5Items[1].YSZ10;
                log.APID_00C0DEC = Can1v5Items[2].YSZ10;
                log.SCNT_00C0DEC = Can1v5Items[3].YSZ10;
                log.LEN_00C0DEC = Can1v5Items[4].YSZ10;
                log.TMT001DEC = Can1v5Items[5].YSZ10;
                log.TMT002DEC = Can1v5Items[6].YSZ10;
                log.TMT003DEC = Can1v5Items[7].YSZ10;
                log.TMT004DEC = Can1v5Items[8].YSZ10;
                log.TMT005DEC = Can1v5Items[9].YSZ10;
                log.TMT006DEC = Can1v5Items[10].YSZ10;
                log.TMT007DEC = Can1v5Items[11].YSZ10;
                log.TMT008DEC = Can1v5Items[12].YSZ10;
                log.TMT009DEC = Can1v5Items[13].YSZ10;
                log.TMT010DEC = Can1v5Items[14].YSZ10;
                log.TMT011DEC = Can1v5Items[15].YSZ10;
                log.TMT012DEC = Can1v5Items[16].YSZ10;
                log.TMT013DEC = Can1v5Items[17].YSZ10;
                log.TMT014DEC = Can1v5Items[18].YSZ10;
                log.TMT015DEC = Can1v5Items[19].YSZ10;
                log.TMT016DEC = Can1v5Items[20].YSZ10;
                log.TMT017DEC = Can1v5Items[21].YSZ10;
                log.TMT018DEC = Can1v5Items[22].YSZ10;
                log.TMT019DEC = Can1v5Items[23].YSZ10;
                log.TMT020DEC = Can1v5Items[24].YSZ10;
                log.TMT021DEC = Can1v5Items[25].YSZ10;
                log.TMT022DEC = Can1v5Items[26].YSZ10;
                log.TMT023DEC = Can1v5Items[27].YSZ10;
                log.TMT024DEC = Can1v5Items[28].YSZ10;
                log.TMT025DEC = Can1v5Items[29].YSZ10;
                log.TMT026DEC = Can1v5Items[30].YSZ10;
                log.TMT027DEC = Can1v5Items[31].YSZ10;
                log.TMT028DEC = Can1v5Items[32].YSZ10;
                log.TMT029DEC = Can1v5Items[33].YSZ10;
                log.TMT030DEC = Can1v5Items[34].YSZ10;
                log.TMT031DEC = Can1v5Items[35].YSZ10;
                log.TMT032DEC = Can1v5Items[36].YSZ10;
                log.TMT033DEC = Can1v5Items[37].YSZ10;
                log.TMT034DEC = Can1v5Items[38].YSZ10;
                log.TMT035DEC = Can1v5Items[39].YSZ10;
                log.TMT036DEC = Can1v5Items[40].YSZ10;
                log.TMT037DEC = Can1v5Items[41].YSZ10;
                log.TMT038DEC = Can1v5Items[42].YSZ10;
                log.TMT039DEC = Can1v5Items[43].YSZ10;
                log.TMT040DEC = Can1v5Items[44].YSZ10;
                log.TMT041DEC = Can1v5Items[45].YSZ10;
                log.TMT042DEC = Can1v5Items[46].YSZ10;
                log.TMT043DEC = Can1v5Items[47].YSZ10;
                log.TMT044DEC = Can1v5Items[48].YSZ10;
                log.TMT045DEC = Can1v5Items[49].YSZ10;
                log.TMT046DEC = Can1v5Items[50].YSZ10;
                log.TMT047DEC = Can1v5Items[51].YSZ10;
                log.TMT048DEC = Can1v5Items[52].YSZ10;
                log.TMT049DEC = Can1v5Items[53].YSZ10;
                log.TMT050DEC = Can1v5Items[54].YSZ10;
                log.TMT051DEC = Can1v5Items[55].YSZ10;
                log.TMT052DEC = Can1v5Items[56].YSZ10;
                log.TMT053DEC = Can1v5Items[57].YSZ10;
                log.TMT054DEC = Can1v5Items[58].YSZ10;
                log.TMT055DEC = Can1v5Items[59].YSZ10;
                log.TMT056DEC = Can1v5Items[60].YSZ10;
                log.TMT057DEC = Can1v5Items[61].YSZ10;
                log.TMT058DEC = Can1v5Items[62].YSZ10;
                log.TMT059DEC = Can1v5Items[63].YSZ10;
                log.TMT060DEC = Can1v5Items[64].YSZ10;
                log.TMT061DEC = Can1v5Items[65].YSZ10;
                log.TMT062DEC = Can1v5Items[66].YSZ10;
                log.TMT063DEC = Can1v5Items[67].YSZ10;
                log.TMT064DEC = Can1v5Items[68].YSZ10;
                log.TMT065DEC = Can1v5Items[69].YSZ10;
                log.TMT066DEC = Can1v5Items[70].YSZ10;
                log.TMT067DEC = Can1v5Items[71].YSZ10;
                log.TMT068DEC = Can1v5Items[72].YSZ10;
                log.TMT069DEC = Can1v5Items[73].YSZ10;
                log.TMT070DEC = Can1v5Items[74].YSZ10;




                log.Time = DateTime.Now;
                _canlog1v5Service.SaveAsync(log);
            }
            else if (fsid == "6" && id == "0000078B" || id == "0000078F")
            {
                if (binDataString.Length < (can1v6Item.bitsLength + can1v6Item.bitsStart))
                {
                    return;
                }


                foreach (var item in Can1v6Items)//根据实时显示界面 抓取最新数据
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;

                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                    item.Time = DateTime.Now;
                }

                // 批量更新数据库
                _can1v6Service.Update(Can1v6Items);



                //存储历史LOG记录

                Canlog1v6Entity log = new();

                log.APID_00C0 = Can1v6Items[0].GCZ;
                log.DATAL_00C0 = Can1v6Items[1].GCZ;
                log.DATAM_00C0 = Can1v6Items[2].GCZ;
                log.DATAN_00C0 = Can1v6Items[3].GCZ;
                log.ORDERC_00C0 = Can1v6Items[4].GCZ;
                log.RORDER_00C0 = Can1v6Items[5].GCZ;
                log.ORDER_00C0 = Can1v6Items[6].GCZ;
                log.TMT001 = Can1v6Items[7].GCZ;
                log.TMT002 = Can1v6Items[8].GCZ;
                log.TMT003 = Can1v6Items[9].GCZ;
                log.TMT004 = Can1v6Items[10].GCZ;
                log.TMT005 = Can1v6Items[11].GCZ;
                log.TMT006 = Can1v6Items[12].GCZ;
                log.TMT007 = Can1v6Items[13].GCZ;
                log.TMT008 = Can1v6Items[14].GCZ;
                log.TMT009 = Can1v6Items[15].GCZ;
                log.TMT010 = Can1v6Items[16].GCZ;
                log.TMT011 = Can1v6Items[17].GCZ;
                log.TMT012 = Can1v6Items[18].GCZ;
                log.TMT013 = Can1v6Items[19].GCZ;
                log.TMT014 = Can1v6Items[20].GCZ;
                log.TMT015 = Can1v6Items[21].GCZ;
                log.TMT016 = Can1v6Items[22].GCZ;
                log.TMT017 = Can1v6Items[23].GCZ;
                log.TMT018 = Can1v6Items[24].GCZ;
                log.TMT019 = Can1v6Items[25].GCZ;
                log.TMT020 = Can1v6Items[26].GCZ;
                log.TMT021 = Can1v6Items[27].GCZ;
                log.TMT022 = Can1v6Items[28].GCZ;
                log.TMT023 = Can1v6Items[29].GCZ;
                log.TMT024 = Can1v6Items[30].GCZ;
                log.TMT025 = Can1v6Items[31].GCZ;
                log.TMT026 = Can1v6Items[32].GCZ;
                log.TMT027 = Can1v6Items[33].GCZ;
                log.TMT028 = Can1v6Items[34].GCZ;
                log.TMT029 = Can1v6Items[35].GCZ;
                log.TMT030 = Can1v6Items[36].GCZ;
                log.TMT031 = Can1v6Items[37].GCZ;
                log.TMT032 = Can1v6Items[38].GCZ;
                log.TMT033 = Can1v6Items[39].GCZ;
                log.TMT034 = Can1v6Items[40].GCZ;
                log.TMT035 = Can1v6Items[41].GCZ;
                log.TMT036 = Can1v6Items[42].GCZ;
                log.TMT037 = Can1v6Items[43].GCZ;
                log.TMT038 = Can1v6Items[44].GCZ;
                log.TMT039 = Can1v6Items[45].GCZ;
                log.TMT040 = Can1v6Items[46].GCZ;
                log.TMT041 = Can1v6Items[47].GCZ;
                log.TMT042 = Can1v6Items[48].GCZ;
                log.TMT043 = Can1v6Items[49].GCZ;
                log.TMT044 = Can1v6Items[50].GCZ;
                log.TMT045 = Can1v6Items[51].GCZ;
                log.TMT046 = Can1v6Items[52].GCZ;
                log.TMT047 = Can1v6Items[53].GCZ;
                log.TMT048 = Can1v6Items[54].GCZ;
                log.TMT049 = Can1v6Items[55].GCZ;
                log.TMT050 = Can1v6Items[56].GCZ;
                log.TMT051 = Can1v6Items[57].GCZ;
                log.TMT052 = Can1v6Items[58].GCZ;
                log.TMT053 = Can1v6Items[59].GCZ;
                log.TMT054 = Can1v6Items[60].GCZ;
                log.TMT055 = Can1v6Items[61].GCZ;
                log.TMT056 = Can1v6Items[62].GCZ;
                log.TMT057 = Can1v6Items[63].GCZ;
                log.TMT058 = Can1v6Items[64].GCZ;
                log.TMT059 = Can1v6Items[65].GCZ;
                log.TMT060 = Can1v6Items[66].GCZ;
                log.TMT061 = Can1v6Items[67].GCZ;
                log.TMT062 = Can1v6Items[68].GCZ;
                log.TMT063 = Can1v6Items[69].GCZ;
                log.TMT064 = Can1v6Items[70].GCZ;
                log.TMT065 = Can1v6Items[71].GCZ;
                log.TMT066 = Can1v6Items[72].GCZ;
                log.TMT067 = Can1v6Items[73].GCZ;
                log.TMT068 = Can1v6Items[74].GCZ;
                log.TMT069 = Can1v6Items[75].GCZ;
                log.TMT070 = Can1v6Items[76].GCZ;
                log.TMT071 = Can1v6Items[77].GCZ;
                log.TMT072 = Can1v6Items[78].GCZ;
                log.TMT073 = Can1v6Items[79].GCZ;
                log.TMT074 = Can1v6Items[80].GCZ;
                log.TMT075 = Can1v6Items[81].GCZ;
                log.TMT076 = Can1v6Items[82].GCZ;
                log.TMT077 = Can1v6Items[83].GCZ;
                log.TMT078 = Can1v6Items[84].GCZ;
                log.TMT079 = Can1v6Items[85].GCZ;
                log.TMT080 = Can1v6Items[86].GCZ;
                log.TMT081 = Can1v6Items[87].GCZ;
                log.TMT082 = Can1v6Items[88].GCZ;
                log.TMT083 = Can1v6Items[89].GCZ;
                log.TMT084 = Can1v6Items[90].GCZ;
                log.TMT085 = Can1v6Items[91].GCZ;
                log.TMT086 = Can1v6Items[92].GCZ;
                log.TMT087 = Can1v6Items[93].GCZ;
                log.TMT088 = Can1v6Items[94].GCZ;
                log.TMT089 = Can1v6Items[95].GCZ;
                log.TMT090 = Can1v6Items[96].GCZ;
                log.TMT091 = Can1v6Items[97].GCZ;
                log.TMT092 = Can1v6Items[98].GCZ;
                log.TMT093 = Can1v6Items[99].GCZ;
                log.TMT094 = Can1v6Items[100].GCZ;
                log.TMT095 = Can1v6Items[101].GCZ;
                log.TMT096 = Can1v6Items[102].GCZ;
                log.TMT097 = Can1v6Items[103].GCZ;
                log.TMT098 = Can1v6Items[104].GCZ;
                log.TMT099 = Can1v6Items[105].GCZ;
                log.TMT100 = Can1v6Items[106].GCZ;
                log.TMT101 = Can1v6Items[107].GCZ;
                log.TMT102 = Can1v6Items[108].GCZ;
                log.TMT103 = Can1v6Items[109].GCZ;
                log.TMT104 = Can1v6Items[110].GCZ;
                log.TMT105 = Can1v6Items[111].GCZ;
                log.TMT106 = Can1v6Items[112].GCZ;
                log.TMT107 = Can1v6Items[113].GCZ;
                log.TMT108 = Can1v6Items[114].GCZ;
                log.TMT109 = Can1v6Items[115].GCZ;
                log.TMT110 = Can1v6Items[116].GCZ;
                log.TMT111 = Can1v6Items[117].GCZ;
                log.TMT112 = Can1v6Items[118].GCZ;
                log.TMT113 = Can1v6Items[119].GCZ;
                log.TMT114 = Can1v6Items[120].GCZ;
                log.TMT115 = Can1v6Items[121].GCZ;
                log.TMT116 = Can1v6Items[122].GCZ;
                log.TMT117 = Can1v6Items[123].GCZ;
                log.TMT118 = Can1v6Items[124].GCZ;
                log.TMT119 = Can1v6Items[125].GCZ;
                log.TMT120 = Can1v6Items[126].GCZ;
                log.TMT121 = Can1v6Items[127].GCZ;
                log.TMT122 = Can1v6Items[128].GCZ;
                log.TMT123 = Can1v6Items[129].GCZ;
                log.TMT124 = Can1v6Items[130].GCZ;
                log.TMT125 = Can1v6Items[131].GCZ;
                log.TMT126 = Can1v6Items[132].GCZ;
                log.TMT127 = Can1v6Items[133].GCZ;
                log.TMT128 = Can1v6Items[134].GCZ;
                log.TMT129 = Can1v6Items[135].GCZ;
                log.TMT130 = Can1v6Items[136].GCZ;
                log.TMT131 = Can1v6Items[137].GCZ;
                log.TMT132 = Can1v6Items[138].GCZ;
                log.TMT133 = Can1v6Items[139].GCZ;
                log.TMT134 = Can1v6Items[140].GCZ;
                log.TMT135 = Can1v6Items[141].GCZ;
                log.TMT136 = Can1v6Items[142].GCZ;
                log.TMT137 = Can1v6Items[143].GCZ;
                log.TMT138 = Can1v6Items[144].GCZ;
                log.TMT139 = Can1v6Items[145].GCZ;



                log.Time = DateTime.Now;
                _canlog1v6Service.SaveAsync(log);
            }


        }


        else if (apid16 == "c1")//C1 工作APIID 巡检包 C1
        {
            //获取实时显示C0 
            var can10v1Item = Can10v1Items.Last();
            //获取协议ID
            var xyid1c1 = can10v1Item.XYID;

            if (fsid == "1" && id == "00000310")
            {
                if (binDataString.Length < (can10v1Item.bitsLength + can10v1Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can10v1Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                    item.Time = DateTime.Now;

                }
                // 批量更新数据库
                _can10v1Service.Update(Can10v1Items);

                //存储历史LOG记录

                Canlog7Entity log = new();

                log.APID_00C1 = Can12v1Items[0].GCZ;
                log.SID_00C1 = Can12v1Items[1].GCZ;
                log.CNT_00C1 = Can12v1Items[2].GCZ;
                log.LEN_00C1 = Can10v1Items[3].GCZ;
                log.TMT801 = Can10v1Items[4].GCZ;
                log.TMT802 = Can10v1Items[5].GCZ;
                log.TMT803 = Can10v1Items[6].GCZ;
                log.TMT804 = Can10v1Items[7].GCZ;
                log.TMT805 = Can10v1Items[8].GCZ;



                log.Time = DateTime.Now;
                _canlog7Service.SaveAsync(log);

            }
            //if (binDataString.Length < (can10v1Item.bitsLength + can10v1Item.bitsStart))
            //{
            //    return;
            //}


            //foreach (var item in Can10v1Items)
            //{
            //    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
            //    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info);
            //    if (item.SFGZ)
            //    {
            //        if (item.GZZ != gcz)
            //        {
            //            item.GCZ = gcz;
            //            item.GCZ2 = 1;
            //        }
            //        else
            //        {
            //            item.GCZ2 = 0;
            //        }
            //    }
            //    else
            //    {
            //        if (item.GCZ != gcz)
            //        {
            //            item.GCZ = gcz;
            //            item.GCZ2 = 1;
            //        }
            //        else
            //        {
            //            item.GCZ2 = 0;
            //        }
            //    }
            //    item.Time = DateTime.Now;
            //}
            //// 批量更新数据库
            //_can10v1Service.Update(Can10v1Items);
            ////存储历史LOG记录

            //Canlog7Entity log = new();

            //log.LEN_00C1 = Can10v1Items[0].GCZ;
            //log.TMT801 = Can10v1Items[1].GCZ;
            //log.TMT802 = Can10v1Items[2].GCZ;
            //log.TMT803 = Can10v1Items[3].GCZ;
            //log.TMT804 = Can10v1Items[4].GCZ;
            //log.TMT805 = Can10v1Items[5].GCZ;
            //log.TMT806 = Can10v1Items[6].GCZ;

            //log.Time = DateTime.Now;
            //_canlog7Service.SaveAsync(log);
        }

        else if (apid16 == "c3" || apid16 == "eb902222")//C3 工作APIID 查询包 C3
        {


            if (fsid == "1" && id == "0000030F")
            {
                if (binDataString.Length < (can2v1Item.bitsLength + can2v1Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can2v1Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart + 16, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                    item.Time = DateTime.Now;
                }
                // 批量更新数据库
                _can2v1Service.Update(Can2v1Items);
                //存储历史LOG记录

                Canlog4Entity log = new();

                log.APID_00C3 = Can2v1Items[0].GCZ;
                log.SID_00C3 = Can2v1Items[1].GCZ;
                log.CNT_00C3 = Can2v1Items[2].GCZ;
                log.LEN_00C3 = Can2v1Items[3].GCZ;
                log.TMT301 = Can2v1Items[4].GCZ;
                log.TMT302 = Can2v1Items[5].GCZ;
                log.TMT303 = Can2v2Items[6].GCZ;
                log.TMT304 = Can2v1Items[7].GCZ;
                log.TMT305 = Can2v1Items[8].GCZ;
                log.TMT306 = Can2v1Items[9].GCZ;
                log.TMT307 = Can2v1Items[10].GCZ;
                log.TMT308 = Can2v1Items[11].GCZ;
                log.TMT309 = Can2v1Items[12].GCZ;
                log.TMT310 = Can2v1Items[13].GCZ;
                log.TMT311 = Can2v1Items[14].GCZ;
                log.TMT312 = Can2v1Items[15].GCZ;
                log.TMT313 = Can2v1Items[16].GCZ;
                log.TMT314 = Can2v1Items[17].GCZ;
                log.TMT315 = Can2v1Items[18].GCZ;
                log.TMT316 = Can2v1Items[19].GCZ;
                log.TMT317 = Can2v1Items[20].GCZ;
                log.TMT0000 = Can2v1Items[21].GCZ;




                log.Time = DateTime.Now;
                _canlog4Service.SaveAsync(log);

            }
            else if (fsid == "2" && id == "00000783" || id == "00000787")

            {
                if (binDataString.Length < (can2v2Item.bitsLength + can2v2Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can2v2Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                _can2v2Service.Update(Can2v2Items);
                //存储历史LOG记录

                Canlog4v2Entity log = new();
                log.APID_00C3 = Can2v2Items[3].GCZ;
                log.TMT001 = Can2v2Items[1].GCZ;
                log.TMT002 = Can2v2Items[2].GCZ;
                log.TMT003 = Can2v2Items[3].GCZ;
                log.TMT004 = Can2v2Items[4].GCZ;
                log.TMT005 = Can2v2Items[5].GCZ;
                log.TMT006 = Can2v2Items[6].GCZ;
                log.TMT007 = Can2v2Items[7].GCZ;
                log.TMT301 = Can2v2Items[8].GCZ;
                log.TMT302 = Can2v2Items[9].GCZ;
                log.TMT303 = Can2v2Items[10].GCZ;
                log.TMT304 = Can2v2Items[11].GCZ;
                log.TMT305 = Can2v2Items[12].GCZ;
                log.TMT306 = Can2v2Items[13].GCZ;
                log.TMT307 = Can2v2Items[14].GCZ;
                log.TMT308 = Can2v2Items[15].GCZ;
                log.TMT309 = Can2v2Items[16].GCZ;
                log.TMT310 = Can2v2Items[17].GCZ;
                log.TMT311 = Can2v2Items[18].GCZ;
                log.TMT312 = Can2v2Items[19].GCZ;
                log.TMT313 = Can2v2Items[20].GCZ;
                log.TMT314 = Can2v2Items[21].GCZ;
                log.TMT315 = Can2v2Items[22].GCZ;



                log.Time = DateTime.Now;
                _canlog4v2Service.SaveAsync(log);
            }
            else if (fsid == "3" && id == "0000030F")

            {
                if (binDataString.Length < (can2v3Item.bitsLength + can2v3Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can2v3Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
                    if (item.SFGZ)
                    {
                        if (item.GZZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    item.Time = DateTime.Now;
                }
                // 批量更新数据库
                _can2v3Service.Update(Can2v3Items);
                //存储历史LOG记录

                Canlog4v3Entity log = new();

                log.APID_00C3 = Can2v3Items[0].GCZ;
                log.FRA_LEN_00C3 = Can2v3Items[1].GCZ;
                log.SID_00C3 = Can2v3Items[2].GCZ;
                log.CNT_00C3 = Can2v3Items[3].GCZ;
                log.LEN_00C3 = Can2v3Items[4].GCZ;
                log.TMT301 = Can2v3Items[5].GCZ;
                log.TMT302 = Can2v3Items[6].GCZ;
                log.TMT303 = Can2v3Items[7].GCZ;
                log.TMT304 = Can2v3Items[8].GCZ;
                log.TMT305 = Can2v3Items[9].GCZ;
                log.TMT306 = Can2v3Items[10].GCZ;
                log.TMT307 = Can2v3Items[11].GCZ;
                log.TMT308 = Can2v3Items[12].GCZ;
                log.TMT309 = Can2v3Items[13].GCZ;
                log.TMT310 = Can2v3Items[14].GCZ;
                log.TMT311 = Can2v3Items[15].GCZ;
                log.TMT312 = Can2v3Items[16].GCZ;
                log.TMT313 = Can2v3Items[17].GCZ;
                log.TMT314 = Can2v3Items[18].GCZ;
                log.TMT315 = Can2v3Items[19].GCZ;



                log.Time = DateTime.Now;
                _canlog4v3Service.SaveAsync(log);
            }
            else if (fsid == "4" && id == "03FF7260")

            {
                if (binDataString.Length < (can2v4Item.bitsLength + can2v4Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can2v4Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                _can2v4Service.Update(Can2v4Items);
                //存储历史LOG记录

                Canlog2v4Entity log = new();
                log.APID_00C3 = Can2v4Items[1].GCZ;
                log.APID_00C3 = Can2v4Items[1].GCZ;
                log.W01W02 = Can2v4Items[1].GCZ;
                log.W03W04 = Can2v4Items[2].GCZ;
                log.W05W06W07W08 = Can2v4Items[3].GCZ;
                log.W09W10W11W12 = Can2v4Items[4].GCZ;
                log.W13W14W15W16 = Can2v4Items[5].GCZ;
                log.W17W18W19W20 = Can2v4Items[6].GCZ;
                log.W21W22W23W24 = Can2v4Items[7].GCZ;
                log.W25W26W27W28 = Can2v4Items[8].GCZ;
                log.W29W30W31W32 = Can2v4Items[9].GCZ;
                log.W33W34W35W36 = Can2v4Items[10].GCZ;
                log.W37W38W39W40 = Can2v4Items[11].GCZ;
                log.W41W42W43W44 = Can2v4Items[12].GCZ;
                log.W45W46W47W48 = Can2v4Items[13].GCZ;
                log.W49W50W51W52 = Can2v4Items[14].GCZ;
                log.W53W54W55W56 = Can2v4Items[15].GCZ;
                log.W57W58W59W60 = Can2v4Items[16].GCZ;
                log.W61W62W63W64 = Can2v4Items[17].GCZ;
                log.W65W66W67W68 = Can2v4Items[18].GCZ;
                log.W69W70W71W72 = Can2v4Items[19].GCZ;
                log.W73W74W75W76 = Can2v4Items[20].GCZ;
                log.W77W78W79W80 = Can2v4Items[21].GCZ;
                log.W81W82W83W84 = Can2v4Items[22].GCZ;
                log.W85W86W87W88 = Can2v4Items[23].GCZ;
                log.W89W90W91W92 = Can2v4Items[24].GCZ;
                log.W93W94W95W96 = Can2v4Items[25].GCZ;
                log.W97W98W99W100 = Can2v4Items[26].GCZ;
                log.W101W102W103W104 = Can2v4Items[27].GCZ;
                log.W105W106W107W108 = Can2v4Items[28].GCZ;
                log.W109W110W111W112 = Can2v4Items[29].GCZ;
                log.W113W114W115W116 = Can2v4Items[30].GCZ;
                log.W117W118W119W120 = Can2v4Items[31].GCZ;
                log.W121W122W123W124 = Can2v4Items[32].GCZ;
                log.W125W126W127W128 = Can2v4Items[33].GCZ;
                log.W129W130W131W132 = Can2v4Items[34].GCZ;
                log.W133W134W135W136 = Can2v4Items[35].GCZ;
                log.W137W138W139W140 = Can2v4Items[36].GCZ;
                log.W141W142W143W144 = Can2v4Items[37].GCZ;
                log.W145W146W147W148 = Can2v4Items[38].GCZ;
                log.W149W150W151W152 = Can2v4Items[39].GCZ;
                log.W153W154W155W156 = Can2v4Items[40].GCZ;
                log.W157W158W159W160 = Can2v4Items[41].GCZ;
                log.W161W162W163W164 = Can2v4Items[42].GCZ;
                log.W165W166W167W168 = Can2v4Items[43].GCZ;
                log.W169W170W171W172 = Can2v4Items[44].GCZ;
                log.W173W174W175W176 = Can2v4Items[45].GCZ;
                log.W177W178W179W180 = Can2v4Items[46].GCZ;
                log.W181W182W183W184 = Can2v4Items[47].GCZ;
                log.W185W186W187W188 = Can2v4Items[48].GCZ;
                log.W189W190W191W192 = Can2v4Items[49].GCZ;
                log.W193W194W195W196 = Can2v4Items[50].GCZ;
                log.W197W198W199W200 = Can2v4Items[51].GCZ;
                log.W201W202W203W204 = Can2v4Items[52].GCZ;
                log.W205W206W207W208 = Can2v4Items[53].GCZ;
                log.W209W210W211W212 = Can2v4Items[54].GCZ;
                log.W213W214W215W216 = Can2v4Items[55].GCZ;
                log.W217W218W219W220 = Can2v4Items[56].GCZ;
                log.W221W222W223W224 = Can2v4Items[57].GCZ;
                log.W225W226W227W228 = Can2v4Items[58].GCZ;
                log.W229W230W231W232 = Can2v4Items[59].GCZ;
                log.W233W234W235W236 = Can2v4Items[60].GCZ;
                log.W237W238W239W240 = Can2v4Items[61].GCZ;
                log.W241W242W243W244 = Can2v4Items[62].GCZ;
                log.W245W246W247W248 = Can2v4Items[63].GCZ;
                log.W249W250W251W252 = Can2v4Items[64].GCZ;
                log.W253W254W255W256 = Can2v4Items[65].GCZ;
                log.W257W258W259W260 = Can2v4Items[66].GCZ;
                log.W261W262W263W264 = Can2v4Items[67].GCZ;
                log.W265W266W267W268 = Can2v4Items[68].GCZ;
                log.W269W270W271W272 = Can2v4Items[69].GCZ;
                log.W273W274W275W276 = Can2v4Items[70].GCZ;
                log.W277W278W279W280 = Can2v4Items[71].GCZ;
                log.W281W282W283W284 = Can2v4Items[72].GCZ;
                log.W285W286W287W288 = Can2v4Items[73].GCZ;
                log.W289W290W291W292 = Can2v4Items[74].GCZ;
                log.W293W294W295W296 = Can2v4Items[75].GCZ;
                log.W297W298W299W300 = Can2v4Items[76].GCZ;
                log.W301W302W303W304 = Can2v4Items[77].GCZ;
                log.W305W306W307W308 = Can2v4Items[78].GCZ;
                log.W309W310W311W312 = Can2v4Items[79].GCZ;
                log.W313W314W315W316 = Can2v4Items[80].GCZ;
                log.W317W318W319W320 = Can2v4Items[81].GCZ;
                log.W321W322W323W324 = Can2v4Items[82].GCZ;
                log.W325W326W327W328 = Can2v4Items[83].GCZ;
                log.W329W330W331W332 = Can2v4Items[84].GCZ;
                log.W333W334W335W336 = Can2v4Items[85].GCZ;
                log.W337W338W339W340 = Can2v4Items[86].GCZ;
                log.W341W342W343W344 = Can2v4Items[87].GCZ;
                log.W345W346W347W348 = Can2v4Items[88].GCZ;
                log.W349W350W351W352 = Can2v4Items[89].GCZ;
                log.W353W354W355W356 = Can2v4Items[90].GCZ;
                log.W357W358W359W360 = Can2v4Items[91].GCZ;
                log.W361W362W363W364 = Can2v4Items[92].GCZ;
                log.W365W366W367W368 = Can2v4Items[93].GCZ;
                log.W369W370W371W372 = Can2v4Items[94].GCZ;
                log.W373W374W375W376 = Can2v4Items[95].GCZ;
                log.W377W378W379W380 = Can2v4Items[96].GCZ;
                log.W381W382W383W384 = Can2v4Items[97].GCZ;
                log.W385W386 = Can2v4Items[98].GCZ;




                log.Time = DateTime.Now;
                _canlog2v4Service.SaveAsync(log);
            }
            else if (fsid == "5" && id == "0000030F")

            {
                if (binDataString.Length < (can2v5Item.bitsLength + can2v5Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can2v5Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
                    if (item.SFGZ)
                    {
                        if (item.GZZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    item.Time = DateTime.Now;
                }
                // 批量更新数据库
                _can2v5Service.Update(Can2v5Items);
                //存储历史LOG记录

                Canlog4v5Entity log = new();

                log.TAPID_00C3 = Can2v5Items[2].GCZ;
                log.FRA_LEN_00C3 = Can2v5Items[1].GCZ;
                log.APID_00C3 = Can2v5Items[2].GCZ;
                log.SCNT_00C3 = Can2v5Items[3].GCZ;
                log.LEN_00C3 = Can2v5Items[4].GCZ;
                log.TMT301 = Can2v5Items[5].GCZ;
                log.TMT302 = Can2v5Items[6].GCZ;
                log.TMT303 = Can2v5Items[7].GCZ;
                log.TMT304 = Can2v5Items[8].GCZ;
                log.TMT305 = Can2v5Items[9].GCZ;
                log.TMT306 = Can2v5Items[10].GCZ;
                log.TMT307 = Can2v5Items[11].GCZ;
                log.TMT308 = Can2v5Items[12].GCZ;
                log.TMT309 = Can2v5Items[13].GCZ;
                log.TMT310 = Can2v5Items[14].GCZ;
                log.TMT311 = Can2v5Items[15].GCZ;
                log.TMT312 = Can2v5Items[16].GCZ;
                log.TMT313 = Can2v5Items[17].GCZ;
                log.TMT314 = Can2v5Items[18].GCZ;
                log.TMT315 = Can2v5Items[19].GCZ;


                log.Time = DateTime.Now;
                _canlog4v5Service.SaveAsync(log);
            }
            else if (fsid == "6" && id == "0000078B" || id == "0000078F")

            {
                if (binDataString.Length < (can2v6Item.bitsLength + can2v6Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can2v6Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
                    if (item.SFGZ)
                    {
                        if (item.GZZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    item.Time = DateTime.Now;
                }
                // 批量更新数据库
                _can2v6Service.Update(Can2v6Items);
                //存储历史LOG记录

                Canlog4v6Entity log = new();

                log.APID_00C3 = Can2v6Items[0].GCZ;
                log.DATAL_00C3 = Can2v6Items[1].GCZ;
                log.DATAM_00C3 = Can2v6Items[2].GCZ;
                log.DATAN_00C3 = Can2v6Items[3].GCZ;
                log.ORDERC_00C3 = Can2v6Items[4].GCZ;
                log.RORDER_00C3 = Can2v6Items[5].GCZ;
                log.ORDER_00C3 = Can2v6Items[6].GCZ;
                log.TMT301 = Can2v6Items[7].GCZ;
                log.TMT302 = Can2v6Items[8].GCZ;
                log.TMT303 = Can2v6Items[9].GCZ;
                log.TMT304 = Can2v6Items[10].GCZ;
                log.TMT305 = Can2v6Items[11].GCZ;
                log.TMT306 = Can2v6Items[12].GCZ;
                log.TMT307 = Can2v6Items[13].GCZ;
                log.TMT308 = Can2v6Items[14].GCZ;
                log.TMT309 = Can2v6Items[15].GCZ;
                log.TMT310 = Can2v6Items[16].GCZ;
                log.TMT311 = Can2v6Items[17].GCZ;
                log.TMT312 = Can2v6Items[18].GCZ;
                log.TMT313 = Can2v6Items[19].GCZ;
                log.TMT314 = Can2v6Items[20].GCZ;
                log.TMT315 = Can2v6Items[21].GCZ;




                log.Time = DateTime.Now;
                _canlog4v6Service.SaveAsync(log);
            }

        }
        else if (apid16 == "c4")//C4 工作APIID 遥测查询包1 C4   慢摇
        {


            if (fsid == "1" && id == "0000030B")
            {
                if (binDataString.Length < (can6v1Item.bitsLength + can6v1Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can6v1Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                    else if (cllx == "21" || cllx == "31" || cllx == "29")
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
                _can6v1Service.Update(Can6v1Items);

                //存储历史LOG记录

                Canlog2Entity log = new();

                log.APID_00C4 = Can6v1Items[0].GCZ;
                log.SID_00C4 = Can6v1Items[1].GCZ;
                log.CNT_00C4 = Can6v1Items[2].GCZ;
                log.LEN_00C4 = Can6v1Items[3].GCZ;
                log.TMT101 = Can6v1Items[4].GCZ;
                log.TMT102 = Can6v1Items[5].GCZ;
                log.TMT103 = Can6v1Items[6].GCZ;
                log.TMT104 = Can6v1Items[7].GCZ;
                log.TMT105 = Can6v1Items[8].GCZ;
                log.TMT106 = Can6v1Items[9].GCZ;
                log.TMT107 = Can6v1Items[10].GCZ;
                log.TMT108 = Can6v1Items[11].GCZ;
                log.TMT109 = Can6v1Items[12].GCZ;
                log.TMT110_b7 = Can6v1Items[13].GCZ;
                log.TMT110_b6 = Can6v1Items[14].GCZ;
                log.TMT110_b5 = Can6v1Items[15].GCZ;
                log.TMT110_b4 = Can6v1Items[16].GCZ;
                log.TMT110_b3 = Can6v1Items[17].GCZ;
                log.TMT110_b2 = Can6v1Items[18].GCZ;
                log.TMT110_b1 = Can6v1Items[19].GCZ;
                log.TMT110_b0 = Can6v1Items[20].GCZ;
                log.TMT111_b7 = Can6v1Items[21].GCZ;
                log.TMT111_b6 = Can6v1Items[22].GCZ;
                log.TMT111_b5 = Can6v1Items[23].GCZ;
                log.TMT111_b4 = Can6v1Items[24].GCZ;
                log.TMT111_b3 = Can6v1Items[25].GCZ;
                log.TMT111_b2 = Can6v1Items[26].GCZ;
                log.TMT111_b1 = Can6v1Items[27].GCZ;
                log.TMT111_b0 = Can6v1Items[28].GCZ;
                log.TMT112_b7 = Can6v1Items[29].GCZ;
                log.TMT112_b6 = Can6v1Items[30].GCZ;
                log.TMT112_b5 = Can6v1Items[31].GCZ;
                log.TMT112_b4 = Can6v1Items[32].GCZ;
                log.TMT112_b3 = Can6v1Items[33].GCZ;
                log.TMT112_b2 = Can6v1Items[34].GCZ;
                log.TMT112_b1 = Can6v1Items[35].GCZ;
                log.TMT112_b0 = Can6v1Items[36].GCZ;
                log.TMT113_b7 = Can6v1Items[37].GCZ;
                log.TMT113_b6 = Can6v1Items[38].GCZ;
                log.TMT113_b5 = Can6v1Items[39].GCZ;
                log.TMT113_b4 = Can6v1Items[40].GCZ;
                log.TMT113_b3 = Can6v1Items[41].GCZ;
                log.TMT113_b2 = Can6v1Items[42].GCZ;
                log.TMT113_b1 = Can6v1Items[43].GCZ;
                log.TMT113_b0 = Can6v1Items[44].GCZ;
                log.TMT114 = Can6v1Items[45].GCZ;
                log.TMT115 = Can6v1Items[46].GCZ;
                log.TMT116_b7 = Can6v1Items[47].GCZ;
                log.TMT116_b6 = Can6v1Items[48].GCZ;
                log.TMT116_b5 = Can6v1Items[49].GCZ;
                log.TMT116_b4 = Can6v1Items[50].GCZ;
                log.TMT116_b3 = Can6v1Items[51].GCZ;
                log.TMT116_b2 = Can6v1Items[52].GCZ;
                log.TMT116_b1 = Can6v1Items[53].GCZ;
                log.TMT116_b0 = Can6v1Items[54].GCZ;
                log.TMT117 = Can6v1Items[55].GCZ;
                log.TMT118 = Can6v1Items[56].GCZ;
                log.TMT119_b7 = Can6v1Items[57].GCZ;
                log.TMT119_b6 = Can6v1Items[58].GCZ;
                log.TMT119_b5 = Can6v1Items[59].GCZ;
                log.TMT119_b4 = Can6v1Items[60].GCZ;
                log.TMT119_b3 = Can6v1Items[61].GCZ;
                log.TMT119_b2 = Can6v1Items[62].GCZ;
                log.TMT119_b1 = Can6v1Items[63].GCZ;
                log.TMT119_b0 = Can6v1Items[64].GCZ;
                log.TMT120 = Can6v1Items[65].GCZ;
                log.TMT121 = Can6v1Items[66].GCZ;
                log.TMT122_b7b6b5 = Can6v1Items[67].GCZ;
                log.TMT122_b4 = Can6v1Items[68].GCZ;
                log.TMT122_b3 = Can6v1Items[69].GCZ;
                log.TMT122_b2 = Can6v1Items[70].GCZ;
                log.TMT122_b1 = Can6v1Items[71].GCZ;
                log.TMT122_b0 = Can6v1Items[72].GCZ;
                log.TMT123_b7 = Can6v1Items[73].GCZ;
                log.TMT123_b6 = Can6v1Items[74].GCZ;
                log.TMT123_b5 = Can6v1Items[75].GCZ;
                log.TMT123_b4 = Can6v1Items[76].GCZ;
                log.TMT123_b3 = Can6v1Items[77].GCZ;
                log.TMT123_b2 = Can6v1Items[78].GCZ;
                log.TMT123_b1 = Can6v1Items[79].GCZ;
                log.TMT123_b0 = Can6v1Items[80].GCZ;
                log.TMT124 = Can6v1Items[81].GCZ;
                log.TMT125 = Can6v1Items[82].GCZ;
                log.TMT126 = Can6v1Items[83].GCZ;
                log.TMT127 = Can6v1Items[84].GCZ;
                log.TMT128 = Can6v1Items[85].GCZ;
                log.TMT129 = Can6v1Items[86].GCZ;
                log.TMT130 = Can6v1Items[87].GCZ;
                log.TMT131 = Can6v1Items[88].GCZ;

                log.APID_00C4DEC = Can6v1Items[0].YSZ10;
                log.SID_00C4DEC = Can6v1Items[1].YSZ10;
                log.CNT_00C4DEC = Can6v1Items[2].YSZ10;
                log.LEN_00C4DEC = Can6v1Items[3].YSZ10;
                log.TMT101DEC = Can6v1Items[4].YSZ10;
                log.TMT102DEC = Can6v1Items[5].YSZ10;
                log.TMT103DEC = Can6v1Items[6].YSZ10;
                log.TMT104DEC = Can6v1Items[7].YSZ10;
                log.TMT105DEC = Can6v1Items[8].YSZ10;
                log.TMT106DEC = Can6v1Items[9].YSZ10;
                log.TMT107DEC = Can6v1Items[10].YSZ10;
                log.TMT108DEC = Can6v1Items[11].YSZ10;
                log.TMT109DEC = Can6v1Items[12].YSZ10;
                log.TMT110_b7DEC = Can6v1Items[13].YSZ10;
                log.TMT110_b6DEC = Can6v1Items[14].YSZ10;
                log.TMT110_b5DEC = Can6v1Items[15].YSZ10;
                log.TMT110_b4DEC = Can6v1Items[16].YSZ10;
                log.TMT110_b3DEC = Can6v1Items[17].YSZ10;
                log.TMT110_b2DEC = Can6v1Items[18].YSZ10;
                log.TMT110_b1DEC = Can6v1Items[19].YSZ10;
                log.TMT110_b0DEC = Can6v1Items[20].YSZ10;
                log.TMT111_b7DEC = Can6v1Items[21].YSZ10;
                log.TMT111_b6DEC = Can6v1Items[22].YSZ10;
                log.TMT111_b5DEC = Can6v1Items[23].YSZ10;
                log.TMT111_b4DEC = Can6v1Items[24].YSZ10;
                log.TMT111_b3DEC = Can6v1Items[25].YSZ10;
                log.TMT111_b2DEC = Can6v1Items[26].YSZ10;
                log.TMT111_b1DEC = Can6v1Items[27].YSZ10;
                log.TMT111_b0DEC = Can6v1Items[28].YSZ10;
                log.TMT112_b7DEC = Can6v1Items[29].YSZ10;
                log.TMT112_b6DEC = Can6v1Items[30].YSZ10;
                log.TMT112_b5DEC = Can6v1Items[31].YSZ10;
                log.TMT112_b4DEC = Can6v1Items[32].YSZ10;
                log.TMT112_b3DEC = Can6v1Items[33].YSZ10;
                log.TMT112_b2DEC = Can6v1Items[34].YSZ10;
                log.TMT112_b1DEC = Can6v1Items[35].YSZ10;
                log.TMT112_b0DEC = Can6v1Items[36].YSZ10;
                log.TMT113_b7DEC = Can6v1Items[37].YSZ10;
                log.TMT113_b6DEC = Can6v1Items[38].YSZ10;
                log.TMT113_b5DEC = Can6v1Items[39].YSZ10;
                log.TMT113_b4DEC = Can6v1Items[40].YSZ10;
                log.TMT113_b3DEC = Can6v1Items[41].YSZ10;
                log.TMT113_b2DEC = Can6v1Items[42].YSZ10;
                log.TMT113_b1DEC = Can6v1Items[43].YSZ10;
                log.TMT113_b0DEC = Can6v1Items[44].YSZ10;
                log.TMT114DEC = Can6v1Items[45].YSZ10;
                log.TMT115DEC = Can6v1Items[46].YSZ10;
                log.TMT116_b7DEC = Can6v1Items[47].YSZ10;
                log.TMT116_b6DEC = Can6v1Items[48].YSZ10;
                log.TMT116_b5DEC = Can6v1Items[49].YSZ10;
                log.TMT116_b4DEC = Can6v1Items[50].YSZ10;
                log.TMT116_b3DEC = Can6v1Items[51].YSZ10;
                log.TMT116_b2DEC = Can6v1Items[52].YSZ10;
                log.TMT116_b1DEC = Can6v1Items[53].YSZ10;
                log.TMT116_b0DEC = Can6v1Items[54].YSZ10;
                log.TMT117DEC = Can6v1Items[55].YSZ10;
                log.TMT118DEC = Can6v1Items[56].YSZ10;
                log.TMT119_b7DEC = Can6v1Items[57].YSZ10;
                log.TMT119_b6DEC = Can6v1Items[58].YSZ10;
                log.TMT119_b5DEC = Can6v1Items[59].YSZ10;
                log.TMT119_b4DEC = Can6v1Items[60].YSZ10;
                log.TMT119_b3DEC = Can6v1Items[61].YSZ10;
                log.TMT119_b2DEC = Can6v1Items[62].YSZ10;
                log.TMT119_b1DEC = Can6v1Items[63].YSZ10;
                log.TMT119_b0DEC = Can6v1Items[64].YSZ10;
                log.TMT120DEC = Can6v1Items[65].YSZ10;
                log.TMT121DEC = Can6v1Items[66].YSZ10;
                log.TMT122_b7b6b5DEC = Can6v1Items[67].YSZ10;
                log.TMT122_b4DEC = Can6v1Items[68].YSZ10;
                log.TMT122_b3DEC = Can6v1Items[69].YSZ10;
                log.TMT122_b2DEC = Can6v1Items[70].YSZ10;
                log.TMT122_b1DEC = Can6v1Items[71].YSZ10;
                log.TMT122_b0DEC = Can6v1Items[72].YSZ10;
                log.TMT123_b7DEC = Can6v1Items[73].YSZ10;
                log.TMT123_b6DEC = Can6v1Items[74].YSZ10;
                log.TMT123_b5DEC = Can6v1Items[75].YSZ10;
                log.TMT123_b4DEC = Can6v1Items[76].YSZ10;
                log.TMT123_b3DEC = Can6v1Items[77].YSZ10;
                log.TMT123_b2DEC = Can6v1Items[78].YSZ10;
                log.TMT123_b1DEC = Can6v1Items[79].YSZ10;
                log.TMT123_b0DEC = Can6v1Items[80].YSZ10;
                log.TMT124DEC = Can6v1Items[81].YSZ10;
                log.TMT125DEC = Can6v1Items[82].YSZ10;
                log.TMT126DEC = Can6v1Items[83].YSZ10;
                log.TMT127DEC = Can6v1Items[84].YSZ10;
                log.TMT128DEC = Can6v1Items[85].YSZ10;
                log.TMT129DEC = Can6v1Items[86].YSZ10;
                log.TMT130DEC = Can6v1Items[87].YSZ10;
                log.TMT131DEC = Can6v1Items[88].YSZ10;






                log.Time = DateTime.Now;
                _canlog2Service.SaveAsync(log);

            }
            else if (fsid == "3" && id == "0000030B")
            {
                if (binDataString.Length < (can6v3Item.bitsLength + can6v3Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can6v3Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
                    if (item.SFGZ)
                    {
                        if (item.GZZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    item.Time = DateTime.Now;
                }
                // 批量更新数据库
                _can6v3Service.Update(Can6v3Items);

                //存储历史LOG记录

                Canlog2v3Entity log = new();
                log.APID_00C4 = Can6v3Items[0].GCZ;
                log.FRA_LEN_00C4 = Can6v3Items[1].GCZ;
                log.SID_00C4 = Can6v3Items[2].GCZ;
                log.CNT_00C4 = Can6v3Items[3].GCZ;
                log.LEN_00C4 = Can6v3Items[4].GCZ;
                log.TMT101 = Can6v3Items[5].GCZ;
                log.TMT102 = Can6v3Items[6].GCZ;
                log.TMT103 = Can6v3Items[7].GCZ;
                log.TMT104 = Can6v3Items[8].GCZ;
                log.TMT105 = Can6v3Items[9].GCZ;
                log.TMT106 = Can6v3Items[10].GCZ;
                log.TMT107 = Can6v3Items[11].GCZ;
                log.TMT108 = Can6v3Items[12].GCZ;
                log.TMT109 = Can6v3Items[13].GCZ;
                log.TMT110 = Can6v3Items[14].GCZ;
                log.TMT111 = Can6v3Items[15].GCZ;
                log.TMT112 = Can6v3Items[16].GCZ;
                log.TMT113 = Can6v3Items[17].GCZ;
                log.TMT114 = Can6v3Items[18].GCZ;
                log.TMT115 = Can6v3Items[19].GCZ;
                log.TMT116 = Can6v3Items[20].GCZ;
                log.TMT117 = Can6v3Items[21].GCZ;
                log.TMT118 = Can6v3Items[22].GCZ;
                log.TMT119 = Can6v3Items[23].GCZ;
                log.TMT120 = Can6v3Items[24].GCZ;
                log.TMT121 = Can6v3Items[25].GCZ;
                log.TMT122 = Can6v3Items[26].GCZ;
                log.TMT123 = Can6v3Items[27].GCZ;
                log.TMT124 = Can6v3Items[28].GCZ;
                log.TMT125 = Can6v3Items[29].GCZ;
                log.TMT126 = Can6v3Items[30].GCZ;
                log.TMT127 = Can6v3Items[31].GCZ;
                log.TMT128 = Can6v3Items[32].GCZ;
                log.TMT129 = Can6v3Items[33].GCZ;
                log.TMT130 = Can6v3Items[34].GCZ;
                log.TMT131 = Can6v3Items[35].GCZ;
                log.TMT132 = Can6v3Items[36].GCZ;
                log.TMT133 = Can6v3Items[37].GCZ;
                log.TMT134 = Can6v3Items[38].GCZ;
                log.TMT135 = Can6v3Items[39].GCZ;
                log.TMT136 = Can6v3Items[40].GCZ;
                log.TMT137 = Can6v3Items[41].GCZ;
                log.TMT138 = Can6v3Items[42].GCZ;
                log.TMT139 = Can6v3Items[43].GCZ;
                log.TMT140 = Can6v3Items[44].GCZ;
                log.TMT141 = Can6v3Items[45].GCZ;
                log.TMT142 = Can6v3Items[46].GCZ;
                log.TMT143 = Can6v3Items[47].GCZ;
                log.TMT144 = Can6v3Items[48].GCZ;
                log.TMT145 = Can6v3Items[49].GCZ;
                log.TMT146 = Can6v3Items[50].GCZ;
                log.TMT147 = Can6v3Items[51].GCZ;
                log.TMT148 = Can6v3Items[52].GCZ;
                log.TMT149 = Can6v3Items[53].GCZ;
                log.TMT150 = Can6v3Items[54].GCZ;
                log.TMT151 = Can6v3Items[55].GCZ;
                log.TMT152 = Can6v3Items[56].GCZ;
                log.TMT153 = Can6v3Items[57].GCZ;
                log.TMT154 = Can6v3Items[58].GCZ;
                log.TMT155 = Can6v3Items[59].GCZ;
                log.TMT156 = Can6v3Items[60].GCZ;
                log.TMT157 = Can6v3Items[61].GCZ;
                log.TMT158 = Can6v3Items[62].GCZ;
                log.TMT159 = Can6v3Items[63].GCZ;
                log.TMT160 = Can6v3Items[64].GCZ;
                log.TMT161 = Can6v3Items[65].GCZ;
                log.TMT162 = Can6v3Items[66].GCZ;
                log.TMT163 = Can6v3Items[67].GCZ;
                log.TMT164 = Can6v3Items[68].GCZ;
                log.TMT165 = Can6v3Items[69].GCZ;
                log.TMT166 = Can6v3Items[70].GCZ;
                log.TMT167 = Can6v3Items[71].GCZ;
                log.TMT186 = Can6v3Items[72].GCZ;




                log.Time = DateTime.Now;
                _canlog2v3Service.SaveAsync(log);

            }
            else if (fsid == "5" && id == "0000030B")
            {
                if (binDataString.Length < (can6v5Item.bitsLength + can6v5Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can6v5Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
                    if (item.SFGZ)
                    {
                        if (item.GZZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)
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
                    else if (cllx == "21" || cllx == "31" || cllx == "29")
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
                _can6v5Service.Update(Can6v5Items);

                //存储历史LOG记录

                Canlog2v5Entity log = new();

                log.TAPID_00C4 = Can6v5Items[2].GCZ;
                log.FRA_LEN_00C4 = Can6v5Items[1].GCZ;
                log.APID_00C4 = Can6v5Items[2].GCZ;
                log.SCNT_00C4 = Can6v5Items[3].GCZ;
                log.LEN_00C4 = Can6v5Items[4].GCZ;
                log.TMT101 = Can6v5Items[5].GCZ;
                log.TMT102 = Can6v5Items[6].GCZ;
                log.TMT103 = Can6v5Items[7].GCZ;
                log.TMT104 = Can6v5Items[8].GCZ;
                log.TMT105 = Can6v5Items[9].GCZ;
                log.TMT106 = Can6v5Items[10].GCZ;
                log.TMT107 = Can6v5Items[11].GCZ;
                log.TMT108 = Can6v5Items[12].GCZ;
                log.TMT109 = Can6v5Items[13].GCZ;
                log.TMT110 = Can6v5Items[14].GCZ;
                log.TMT111 = Can6v5Items[15].GCZ;
                log.TMT112 = Can6v5Items[16].GCZ;
                log.TMT113 = Can6v5Items[17].GCZ;
                log.TMT114 = Can6v5Items[18].GCZ;
                log.TMT115 = Can6v5Items[19].GCZ;
                log.TMT116 = Can6v5Items[20].GCZ;
                log.TMT117 = Can6v5Items[21].GCZ;
                log.TMT118 = Can6v5Items[22].GCZ;
                log.TMT119 = Can6v5Items[23].GCZ;
                log.TMT120 = Can6v5Items[24].GCZ;
                log.TMT121 = Can6v5Items[25].GCZ;
                log.TMT122 = Can6v5Items[26].GCZ;
                log.TMT123 = Can6v5Items[27].GCZ;
                log.TMT124 = Can6v5Items[28].GCZ;
                log.TMT125 = Can6v5Items[29].GCZ;
                log.TMT126 = Can6v5Items[30].GCZ;
                log.TMT127 = Can6v5Items[31].GCZ;
                log.TMT128 = Can6v5Items[32].GCZ;
                log.TMT129 = Can6v5Items[33].GCZ;
                log.TMT130 = Can6v5Items[34].GCZ;
                log.TMT131 = Can6v5Items[35].GCZ;
                log.TMT132 = Can6v5Items[36].GCZ;
                log.TMT133 = Can6v5Items[37].GCZ;
                log.TMT134 = Can6v5Items[38].GCZ;
                log.TMT135 = Can6v5Items[39].GCZ;
                log.TMT136 = Can6v5Items[40].GCZ;
                log.TMT137 = Can6v5Items[41].GCZ;
                log.TMT138 = Can6v5Items[42].GCZ;
                log.TMT139 = Can6v5Items[43].GCZ;
                log.TMT140 = Can6v5Items[44].GCZ;
                log.TMT141 = Can6v5Items[45].GCZ;
                log.TMT142 = Can6v5Items[46].GCZ;
                log.TMT143 = Can6v5Items[47].GCZ;
                log.TMT144 = Can6v5Items[48].GCZ;
                log.TMT145 = Can6v5Items[49].GCZ;
                log.TMT146 = Can6v5Items[50].GCZ;
                log.TMT147 = Can6v5Items[51].GCZ;
                log.TMT148 = Can6v5Items[52].GCZ;
                log.TMT149 = Can6v5Items[53].GCZ;
                log.TMT150 = Can6v5Items[54].GCZ;
                log.TMT151 = Can6v5Items[55].GCZ;
                log.TMT152 = Can6v5Items[56].GCZ;
                log.TMT153 = Can6v5Items[57].GCZ;
                log.TMT154 = Can6v5Items[58].GCZ;
                log.TMT155 = Can6v5Items[59].GCZ;
                log.TMT156 = Can6v5Items[60].GCZ;
                log.TMT157 = Can6v5Items[61].GCZ;
                log.TMT158 = Can6v5Items[62].GCZ;
                log.TMT159 = Can6v5Items[63].GCZ;
                log.TMT160 = Can6v5Items[64].GCZ;
                log.TMT161 = Can6v5Items[65].GCZ;
                log.TMT162 = Can6v5Items[66].GCZ;
                log.TMT163 = Can6v5Items[67].GCZ;
                log.TMT164 = Can6v5Items[68].GCZ;
                log.TMT165 = Can6v5Items[69].GCZ;
                log.TMT166 = Can6v5Items[70].GCZ;
                log.TMT167 = Can6v5Items[71].GCZ;
                log.TMT168 = Can6v5Items[72].GCZ;

                log.FRA_LEN_00C4DEC = Can6v5Items[1].YSZ10;
                log.APID_00C4DEC = Can6v5Items[2].YSZ10;
                log.SCNT_00C4DEC = Can6v5Items[3].YSZ10;
                log.LEN_00C4DEC = Can6v5Items[4].YSZ10;
                log.TMT101DEC = Can6v5Items[5].YSZ10;
                log.TMT102DEC = Can6v5Items[6].YSZ10;
                log.TMT103DEC = Can6v5Items[7].YSZ10;
                log.TMT104DEC = Can6v5Items[8].YSZ10;
                log.TMT105DEC = Can6v5Items[9].YSZ10;
                log.TMT106DEC = Can6v5Items[10].YSZ10;
                log.TMT107DEC = Can6v5Items[11].YSZ10;
                log.TMT108DEC = Can6v5Items[12].YSZ10;
                log.TMT109DEC = Can6v5Items[13].YSZ10;
                log.TMT110DEC = Can6v5Items[14].YSZ10;
                log.TMT111DEC = Can6v5Items[15].YSZ10;
                log.TMT112DEC = Can6v5Items[16].YSZ10;
                log.TMT113DEC = Can6v5Items[17].YSZ10;
                log.TMT114DEC = Can6v5Items[18].YSZ10;
                log.TMT115DEC = Can6v5Items[19].YSZ10;
                log.TMT116DEC = Can6v5Items[20].YSZ10;
                log.TMT117DEC = Can6v5Items[21].YSZ10;
                log.TMT118DEC = Can6v5Items[22].YSZ10;
                log.TMT119DEC = Can6v5Items[23].YSZ10;
                log.TMT120DEC = Can6v5Items[24].YSZ10;
                log.TMT121DEC = Can6v5Items[25].YSZ10;
                log.TMT122DEC = Can6v5Items[26].YSZ10;
                log.TMT123DEC = Can6v5Items[27].YSZ10;
                log.TMT124DEC = Can6v5Items[28].YSZ10;
                log.TMT125DEC = Can6v5Items[29].YSZ10;
                log.TMT126DEC = Can6v5Items[30].YSZ10;
                log.TMT127DEC = Can6v5Items[31].YSZ10;
                log.TMT128DEC = Can6v5Items[32].YSZ10;
                log.TMT129DEC = Can6v5Items[33].YSZ10;
                log.TMT130DEC = Can6v5Items[34].YSZ10;
                log.TMT131DEC = Can6v5Items[35].YSZ10;
                log.TMT132DEC = Can6v5Items[36].YSZ10;
                log.TMT133DEC = Can6v5Items[37].YSZ10;
                log.TMT134DEC = Can6v5Items[38].YSZ10;
                log.TMT135DEC = Can6v5Items[39].YSZ10;
                log.TMT136DEC = Can6v5Items[40].YSZ10;
                log.TMT137DEC = Can6v5Items[41].YSZ10;
                log.TMT138DEC = Can6v5Items[42].YSZ10;
                log.TMT139DEC = Can6v5Items[43].YSZ10;
                log.TMT140DEC = Can6v5Items[44].YSZ10;
                log.TMT141DEC = Can6v5Items[45].YSZ10;
                log.TMT142DEC = Can6v5Items[46].YSZ10;
                log.TMT143DEC = Can6v5Items[47].YSZ10;
                log.TMT144DEC = Can6v5Items[48].YSZ10;
                log.TMT145DEC = Can6v5Items[49].YSZ10;
                log.TMT146DEC = Can6v5Items[50].YSZ10;
                log.TMT147DEC = Can6v5Items[51].YSZ10;
                log.TMT148DEC = Can6v5Items[52].YSZ10;
                log.TMT149DEC = Can6v5Items[53].YSZ10;
                log.TMT150DEC = Can6v5Items[54].YSZ10;
                log.TMT151DEC = Can6v5Items[55].YSZ10;
                log.TMT152DEC = Can6v5Items[56].YSZ10;
                log.TMT153DEC = Can6v5Items[57].YSZ10;
                log.TMT154DEC = Can6v5Items[58].YSZ10;
                log.TMT155DEC = Can6v5Items[59].YSZ10;
                log.TMT156DEC = Can6v5Items[60].YSZ10;
                log.TMT157DEC = Can6v5Items[61].YSZ10;
                log.TMT158DEC = Can6v5Items[62].YSZ10;
                log.TMT159DEC = Can6v5Items[63].YSZ10;
                log.TMT160DEC = Can6v5Items[64].YSZ10;
                log.TMT161DEC = Can6v5Items[65].YSZ10;
                log.TMT162DEC = Can6v5Items[66].YSZ10;
                log.TMT163DEC = Can6v5Items[67].YSZ10;
                log.TMT164DEC = Can6v5Items[68].YSZ10;
                log.TMT165DEC = Can6v5Items[69].YSZ10;
                log.TMT166DEC = Can6v5Items[70].YSZ10;
                log.TMT167DEC = Can6v5Items[71].YSZ10;
                log.TMT168DEC = Can6v5Items[72].YSZ10;


                log.Time = DateTime.Now;
                _canlog2v5Service.SaveAsync(log);

            }


        }
        else if (apid16 == "c7")//C7 工作APIID 解析包 C7
        {
            //获取协议ID1
            var xyid1c0 = can7v1Item.XYID;
            //获取协议ID1
            var xyid2c0 = can7v2Item.XYID;
            //获取协议ID1
            var xyid5c0 = can7v5Item.XYID;

            if (fsid == "1" && id == "00000317")
            {
                if (binDataString.Length < (can7v1Item.bitsLength + can7v1Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can7v1Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart + 16, item.bitsLength);
                    var time = $"{DateTime.Now}";
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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

                //存储历史LOG记录

                Canlog3Entity log = new();
                log.APID_00C7 = Can7v1Items[0].GCZ;
                log.SID_00C7 = Can7v1Items[1].GCZ;
                log.CNT_00C7 = Can7v1Items[2].GCZ;
                log.LEN_00C7 = Can7v1Items[3].GCZ;
                log.TMT001 = Can7v1Items[4].GCZ;
                log.TMT003 = Can7v1Items[5].GCZ;
                log.TMT005 = Can7v1Items[6].GCZ;
                log.TMT008 = Can7v1Items[7].GCZ;
                log.TMT109 = Can7v1Items[8].GCZ;
                log.TMT014_b7 = Can7v1Items[9].GCZ;
                log.TMT014_b6 = Can7v1Items[10].GCZ;
                log.TMT014_b5 = Can7v1Items[11].GCZ;
                log.TMT014_b4 = Can7v1Items[12].GCZ;
                log.TMT014_b3 = Can7v1Items[13].GCZ;
                log.TMT014_b2 = Can7v1Items[14].GCZ;
                log.TMT014_b1 = Can7v1Items[15].GCZ;
                log.TMT014_b0 = Can7v1Items[16].GCZ;
                log.TMT015_b7 = Can7v1Items[17].GCZ;
                log.TMT015_b6 = Can7v1Items[18].GCZ;
                log.TMT015_b5 = Can7v1Items[19].GCZ;
                log.TMT015_b4 = Can7v1Items[20].GCZ;
                log.TMT015_b3 = Can7v1Items[21].GCZ;
                log.TMT015_b2 = Can7v1Items[22].GCZ;
                log.TMT015_b1 = Can7v1Items[23].GCZ;
                log.TMT015_b0 = Can7v1Items[24].GCZ;
                log.TMT004 = Can7v1Items[25].GCZ;
                log.TMT013 = Can7v1Items[26].GCZ;
                log.TMT028_b7 = Can7v1Items[27].GCZ;
                log.TMT028_b6 = Can7v1Items[28].GCZ;
                log.TMT028_b5 = Can7v1Items[29].GCZ;
                log.TMT028_b4b3 = Can7v1Items[30].GCZ;
                log.TMT028_b2b1b0 = Can7v1Items[31].GCZ;
                log.TMT027 = Can7v1Items[32].GCZ;
                log.TMT009 = Can7v1Items[33].GCZ;
                log.TMT105 = Can7v1Items[34].GCZ;
                log.TMT022_b7 = Can7v1Items[35].GCZ;
                log.TMT022_b6 = Can7v1Items[36].GCZ;
                log.TMT022_b5 = Can7v1Items[37].GCZ;
                log.TMT022_b4 = Can7v1Items[38].GCZ;
                log.TMT022_b3 = Can7v1Items[39].GCZ;
                log.TMT022_b2 = Can7v1Items[40].GCZ;
                log.TMT022_b1 = Can7v1Items[41].GCZ;
                log.TMT022_b0 = Can7v1Items[42].GCZ;
                log.TMT021_b7 = Can7v1Items[43].GCZ;
                log.TMT021_b6 = Can7v1Items[44].GCZ;
                log.TMT021_b5 = Can7v1Items[45].GCZ;
                log.TMT021_b4 = Can7v1Items[46].GCZ;
                log.TMT021_b3 = Can7v1Items[47].GCZ;
                log.TMT021_b2 = Can7v1Items[48].GCZ;
                log.TMT021_b1 = Can7v1Items[49].GCZ;
                log.TMT021_b0 = Can7v1Items[50].GCZ;
                log.TMT0000 = Can7v1Items[51].GCZ;


                log.Time = DateTime.Now;
                _canlog3Service.SaveAsync(log);
            }
            else if (fsid == "2" && id == "00000783")
            {
                if (binDataString.Length < (can7v2Item.bitsLength + can7v2Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can7v2Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                _can7v2Service.Update(Can7v2Items);
                //存储历史LOG记录

                Canlog3v2Entity log = new();
                log.APID_00C7 = Can7v2Items[3].GCZ;
                log.TMT001 = Can7v2Items[1].GCZ;
                log.TMT002 = Can7v2Items[2].GCZ;
                log.TMT003 = Can7v2Items[3].GCZ;
                log.TMT004 = Can7v2Items[4].GCZ;
                log.TMT005 = Can7v2Items[5].GCZ;
                log.TMT006 = Can7v2Items[6].GCZ;
                log.TMT007 = Can7v2Items[7].GCZ;
                log.TMT008 = Can7v2Items[8].GCZ;
                log.TMT010 = Can7v2Items[9].GCZ;
                log.TMT112 = Can7v2Items[10].GCZ;
                log.TMT015 = Can7v2Items[11].GCZ;
                log.TMT179 = Can7v2Items[12].GCZ;
                log.TMT021 = Can7v2Items[13].GCZ;
                log.TMT022 = Can7v2Items[14].GCZ;
                log.TMT023 = Can7v2Items[15].GCZ;
                log.TMT024 = Can7v2Items[16].GCZ;
                log.TMT025 = Can7v2Items[17].GCZ;
                log.TMT026 = Can7v2Items[18].GCZ;
                log.TMT027 = Can7v2Items[19].GCZ;
                log.TMT028 = Can7v2Items[20].GCZ;
                log.TMT029 = Can7v2Items[21].GCZ;
                log.TMT030 = Can7v2Items[22].GCZ;
                log.TMT031 = Can7v2Items[23].GCZ;
                log.TMT032 = Can7v2Items[24].GCZ;
                log.TMT033 = Can7v2Items[25].GCZ;
                log.TMT034 = Can7v2Items[26].GCZ;
                log.TMT035 = Can7v2Items[27].GCZ;
                log.TMT036 = Can7v2Items[28].GCZ;
                log.TMT011 = Can7v2Items[29].GCZ;
                log.TMT020 = Can7v2Items[30].GCZ;
                log.TMT083 = Can7v2Items[31].GCZ;
                log.TMT084 = Can7v2Items[32].GCZ;
                log.TMT085 = Can7v2Items[33].GCZ;
                log.TMT086 = Can7v2Items[34].GCZ;
                log.TMT087 = Can7v2Items[35].GCZ;
                log.TMT090 = Can7v2Items[36].GCZ;
                log.TMT016 = Can7v2Items[37].GCZ;
                log.TMT012 = Can7v2Items[38].GCZ;
                log.TMT056 = Can7v2Items[39].GCZ;
                log.TMT057 = Can7v2Items[40].GCZ;
                log.TMT058 = Can7v2Items[41].GCZ;
                log.TMT059 = Can7v2Items[42].GCZ;
                log.TMT060 = Can7v2Items[43].GCZ;
                log.TMT061 = Can7v2Items[44].GCZ;
                log.TMT062 = Can7v2Items[45].GCZ;
                log.TMT063 = Can7v2Items[46].GCZ;
                log.TMT064 = Can7v2Items[47].GCZ;
                log.TMT065 = Can7v2Items[48].GCZ;
                log.TMT066 = Can7v2Items[49].GCZ;
                log.TMT067 = Can7v2Items[50].GCZ;
                log.TMT068 = Can7v2Items[51].GCZ;
                log.TMT069 = Can7v2Items[52].GCZ;
                log.TMT070 = Can7v2Items[53].GCZ;
                log.TMT071 = Can7v2Items[54].GCZ;
                log.TMT072 = Can7v2Items[55].GCZ;


                log.Time = DateTime.Now;
                _canlog3v2Service.SaveAsync(log);
            }
            else if (fsid == "5" && id == "00000317")
            {
                if (binDataString.Length < (can7v5Item.bitsLength + can7v5Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can7v5Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
                    if (item.SFGZ)
                    {
                        if (item.GZZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    item.Time = DateTime.Now;
                }
                // 批量更新数据库
                _can7v5Service.Update(Can7v5Items);
                //存储历史LOG记录

                Canlog3v5Entity log = new();
                log.TAPID_00C7 = Can7v5Items[2].GCZ;
                log.FRA_LEN_00C7 = Can7v5Items[1].GCZ;
                log.APID_00C7 = Can7v5Items[2].GCZ;
                log.SCNT_00C7 = Can7v5Items[3].GCZ;
                log.LEN_00C7 = Can7v5Items[4].GCZ;
                log.TMT001 = Can7v5Items[5].GCZ;
                log.TMT003 = Can7v5Items[6].GCZ;
                log.TMT005 = Can7v5Items[7].GCZ;
                log.TMT008 = Can7v5Items[8].GCZ;
                log.TMT166 = Can7v5Items[9].GCZ;
                log.TMT013 = Can7v5Items[10].GCZ;
                log.TMT014 = Can7v5Items[11].GCZ;
                log.TMT015 = Can7v5Items[12].GCZ;
                log.TMT016 = Can7v5Items[13].GCZ;
                log.TMT017 = Can7v5Items[14].GCZ;
                log.TMT018 = Can7v5Items[15].GCZ;
                log.TMT019 = Can7v5Items[16].GCZ;
                log.TMT020 = Can7v5Items[17].GCZ;
                log.TMT021 = Can7v5Items[18].GCZ;
                log.TMT022 = Can7v5Items[19].GCZ;
                log.TMT023 = Can7v5Items[20].GCZ;
                log.TMT024 = Can7v5Items[21].GCZ;
                log.TMT025 = Can7v5Items[22].GCZ;
                log.TMT026 = Can7v5Items[23].GCZ;
                log.TMT027 = Can7v5Items[24].GCZ;
                log.TMT028 = Can7v5Items[25].GCZ;
                log.TMT004 = Can7v5Items[26].GCZ;
                log.TMT012 = Can7v5Items[27].GCZ;
                log.TMT062 = Can7v5Items[28].GCZ;
                log.BL001 = Can7v5Items[29].GCZ;
                log.BL002 = Can7v5Items[30].GCZ;
                log.TMT065 = Can7v5Items[31].GCZ;
                log.TMT066 = Can7v5Items[32].GCZ;
                log.TMT068 = Can7v5Items[33].GCZ;
                log.TMT009 = Can7v5Items[34].GCZ;
                log.TMT105 = Can7v5Items[35].GCZ;
                log.BL003 = Can7v5Items[36].GCZ;
                log.BL004 = Can7v5Items[37].GCZ;
                log.BL005 = Can7v5Items[38].GCZ;
                log.BL006 = Can7v5Items[39].GCZ;
                log.BL007 = Can7v5Items[40].GCZ;
                log.TMT045 = Can7v5Items[41].GCZ;
                log.TMT046 = Can7v5Items[42].GCZ;
                log.TMT047 = Can7v5Items[43].GCZ;
                log.TMT048 = Can7v5Items[44].GCZ;
                log.TMT049 = Can7v5Items[45].GCZ;
                log.TMT050 = Can7v5Items[46].GCZ;
                log.TMT051 = Can7v5Items[47].GCZ;
                log.TMT052 = Can7v5Items[48].GCZ;
                log.TMT053 = Can7v5Items[49].GCZ;
                log.TMT054 = Can7v5Items[50].GCZ;
                log.BL008 = Can7v5Items[51].GCZ;
                log.JYH001 = Can7v5Items[52].GCZ;


                log.Time = DateTime.Now;
                _canlog3v5Service.SaveAsync(log);
            }

        }
        else if (apid16 == "c8")//C8 工作APIID 遥测查询包2 C8
        {

            if (fsid == "1" && id == "0000030F")
            {
                if (binDataString.Length < (can8v1Item.bitsLength + can8v1Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can8v1Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart + 16, item.bitsLength);
                    var time = $"{DateTime.Now}";
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
                    if (item.SFGZ)
                    {
                        if (item.GZZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    item.Time = DateTime.Now;
                }
                // 批量更新数据库
                _can8v1Service.Update(Can8v1Items);

                //存储历史LOG记录

                Canlog5Entity log = new();

                log.APID_00C8 = Can8v1Items[0].GCZ;
                log.SID_00C8 = Can8v1Items[1].GCZ;
                log.CNT_00C8 = Can8v1Items[2].GCZ;
                log.LEN_00C8 = Can8v1Items[3].GCZ;
                log.TMT501 = Can8v1Items[4].GCZ;
                log.TMT502 = Can8v1Items[5].GCZ;
                log.TMT503 = Can8v1Items[6].GCZ;
                log.TMT504 = Can8v1Items[7].GCZ;
                log.TMT505 = Can8v1Items[8].GCZ;
                log.TMT506 = Can8v1Items[9].GCZ;
                log.TMT507 = Can8v1Items[10].GCZ;
                log.TMT508 = Can8v1Items[11].GCZ;
                log.TMT509 = Can8v1Items[12].GCZ;
                log.TMT510 = Can8v1Items[13].GCZ;
                log.TMT511 = Can8v1Items[14].GCZ;
                log.TMT512 = Can8v1Items[15].GCZ;
                log.TMT513 = Can8v1Items[16].GCZ;
                log.TMT514 = Can8v1Items[17].GCZ;
                log.TMT515 = Can8v1Items[18].GCZ;
                log.TMT516 = Can8v1Items[19].GCZ;
                log.TMT517 = Can8v1Items[20].GCZ;
                log.TMT518 = Can8v1Items[21].GCZ;
                log.TMT519 = Can8v1Items[22].GCZ;
                log.TMT520 = Can8v1Items[23].GCZ;
                log.TMT521 = Can8v1Items[24].GCZ;
                log.TMT522 = Can8v1Items[25].GCZ;
                log.TMT523 = Can8v1Items[26].GCZ;
                log.TMT524 = Can8v1Items[27].GCZ;
                log.TMT525 = Can8v1Items[28].GCZ;
                log.TMT526 = Can8v1Items[29].GCZ;
                log.TMT527 = Can8v1Items[30].GCZ;
                log.TMT528 = Can8v1Items[31].GCZ;
                log.TMT529 = Can8v1Items[32].GCZ;
                log.TMT530 = Can8v1Items[33].GCZ;
                log.TMT531 = Can8v1Items[34].GCZ;
                log.TMT532 = Can8v1Items[35].GCZ;
                log.TMT533 = Can8v1Items[36].GCZ;
                log.TMT534 = Can8v1Items[37].GCZ;
                log.TMT535 = Can8v1Items[38].GCZ;
                log.TMT536 = Can8v1Items[39].GCZ;
                log.TMT537 = Can8v1Items[40].GCZ;
                log.TMT538 = Can8v1Items[41].GCZ;
                log.TMT539 = Can8v1Items[42].GCZ;
                log.TMT540 = Can8v1Items[43].GCZ;
                log.TMT541 = Can8v1Items[44].GCZ;
                log.TMT542 = Can8v1Items[45].GCZ;
                log.TMT543 = Can8v1Items[46].GCZ;
                log.TMT544 = Can8v1Items[47].GCZ;
                log.TMT545 = Can8v1Items[48].GCZ;
                log.TMT546 = Can8v1Items[49].GCZ;
                log.TMT547 = Can8v1Items[50].GCZ;
                log.TMT548 = Can8v1Items[51].GCZ;
                log.TMT549 = Can8v1Items[52].GCZ;
                log.TMT550 = Can8v1Items[53].GCZ;
                log.TMT551 = Can8v1Items[54].GCZ;
                log.TMT552 = Can8v1Items[55].GCZ;
                log.TMT553 = Can8v1Items[56].GCZ;
                log.TMT554 = Can8v1Items[57].GCZ;
                log.TMT555 = Can8v1Items[58].GCZ;
                log.TMT556 = Can8v1Items[59].GCZ;
                log.TMT557 = Can8v1Items[60].GCZ;
                log.TMT558 = Can8v1Items[61].GCZ;
                log.TMT559 = Can8v1Items[62].GCZ;
                log.TMT560 = Can8v1Items[63].GCZ;
                log.TMT561 = Can8v1Items[64].GCZ;
                log.TMT562 = Can8v1Items[65].GCZ;
                log.TMT563 = Can8v1Items[66].GCZ;
                log.TMT564 = Can8v1Items[67].GCZ;
                log.TMT565 = Can8v1Items[68].GCZ;
                log.TMT566 = Can8v1Items[69].GCZ;
                log.TMT567 = Can8v1Items[70].GCZ;
                log.TMT568 = Can8v1Items[71].GCZ;
                log.TMT569 = Can8v1Items[72].GCZ;
                log.TMT570 = Can8v1Items[73].GCZ;
                log.TMT571 = Can8v1Items[74].GCZ;
                log.TMT572 = Can8v1Items[75].GCZ;
                log.TMT573 = Can8v1Items[76].GCZ;
                log.TMT574 = Can8v1Items[77].GCZ;
                log.TMT575 = Can8v1Items[78].GCZ;
                log.TMT576 = Can8v1Items[79].GCZ;
                log.TMT577 = Can8v1Items[80].GCZ;
                log.TMT578 = Can8v1Items[81].GCZ;
                log.TMT579 = Can8v1Items[82].GCZ;
                log.TMT580 = Can8v1Items[83].GCZ;
                log.TMT581 = Can8v1Items[84].GCZ;
                log.TMT582 = Can8v1Items[85].GCZ;
                log.TMT583 = Can8v1Items[86].GCZ;
                log.TMT584 = Can8v1Items[87].GCZ;
                log.TMT585 = Can8v1Items[88].GCZ;
                log.TMT586 = Can8v1Items[89].GCZ;
                log.TMT587 = Can8v1Items[90].GCZ;
                log.TMT588 = Can8v1Items[91].GCZ;
                log.TMT589 = Can8v1Items[92].GCZ;
                log.TMT590 = Can8v1Items[93].GCZ;
                log.TMT591 = Can8v1Items[94].GCZ;
                log.TMT592 = Can8v1Items[95].GCZ;
                log.TMT593 = Can8v1Items[96].GCZ;
                log.TMT594 = Can8v1Items[97].GCZ;
                log.TMT595 = Can8v1Items[98].GCZ;
                log.TMT596 = Can8v1Items[99].GCZ;
                log.TMT597 = Can8v1Items[100].GCZ;
                log.TMT598 = Can8v1Items[101].GCZ;
                log.TMT0000 = Can8v1Items[102].GCZ;


                log.Time = DateTime.Now;
                _canlog5Service.SaveAsync(log);
            }
            else if (fsid == "2" && id == "00000783" || id == "00000787")
            {
                if (binDataString.Length < (can8v2Item.bitsLength + can8v2Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can8v2Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                _can8v2Service.Update(Can8v2Items);

                ////存储历史LOG记录

                Canlog5v2Entity log = new();
                log.APID_00C8 = Can8v2Items[0].GCZ;
                log.TMT001 = Can8v2Items[1].GCZ;
                log.TMT002 = Can8v2Items[2].GCZ;
                log.TMT003 = Can8v2Items[3].GCZ;
                log.TMT004 = Can8v2Items[4].GCZ;
                log.TMT005 = Can8v2Items[5].GCZ;
                log.TMT006 = Can8v2Items[6].GCZ;
                log.TMT007 = Can8v2Items[7].GCZ;
                log.TMT501 = Can8v2Items[8].GCZ;
                log.TMT502 = Can8v2Items[9].GCZ;
                log.TMT503 = Can8v2Items[10].GCZ;
                log.TMT504 = Can8v2Items[11].GCZ;
                log.TMT505 = Can8v2Items[12].GCZ;
                log.TMT506 = Can8v2Items[13].GCZ;
                log.TMT507 = Can8v2Items[14].GCZ;
                log.TMT508 = Can8v2Items[15].GCZ;
                log.TMT509 = Can8v2Items[16].GCZ;
                log.TMT510 = Can8v2Items[17].GCZ;
                log.TMT511 = Can8v2Items[18].GCZ;
                log.TMT512 = Can8v2Items[19].GCZ;
                log.TMT513 = Can8v2Items[20].GCZ;
                log.TMT514 = Can8v2Items[21].GCZ;
                log.TMT515 = Can8v2Items[22].GCZ;
                log.TMT516 = Can8v2Items[23].GCZ;
                log.TMT517 = Can8v2Items[24].GCZ;
                log.TMT518 = Can8v2Items[25].GCZ;
                log.TMT519 = Can8v2Items[26].GCZ;
                log.TMT520 = Can8v2Items[27].GCZ;
                log.TMT521 = Can8v2Items[28].GCZ;
                log.TMT522 = Can8v2Items[29].GCZ;
                log.TMT523 = Can8v2Items[30].GCZ;
                log.TMT524 = Can8v2Items[31].GCZ;
                log.TMT525 = Can8v2Items[32].GCZ;
                log.TMT526 = Can8v2Items[33].GCZ;
                log.TMT527 = Can8v2Items[34].GCZ;
                log.TMT528 = Can8v2Items[35].GCZ;
                log.TMT529 = Can8v2Items[36].GCZ;
                log.TMT530 = Can8v2Items[37].GCZ;
                log.TMT531 = Can8v2Items[38].GCZ;
                log.TMT532 = Can8v2Items[39].GCZ;
                log.TMT533 = Can8v2Items[40].GCZ;
                log.TMT534 = Can8v2Items[41].GCZ;
                log.TMT535 = Can8v2Items[42].GCZ;
                log.TMT536 = Can8v2Items[43].GCZ;
                log.TMT537 = Can8v2Items[44].GCZ;
                log.TMT538 = Can8v2Items[45].GCZ;
                log.TMT539 = Can8v2Items[46].GCZ;
                log.TMT540 = Can8v2Items[47].GCZ;
                log.TMT541 = Can8v2Items[48].GCZ;
                log.TMT542 = Can8v2Items[49].GCZ;
                log.TMT543 = Can8v2Items[50].GCZ;
                log.TMT544 = Can8v2Items[51].GCZ;
                log.TMT545 = Can8v2Items[52].GCZ;
                log.TMT546 = Can8v2Items[53].GCZ;
                log.TMT547 = Can8v2Items[54].GCZ;
                log.TMT548 = Can8v2Items[55].GCZ;
                log.TMT549 = Can8v2Items[56].GCZ;
                log.TMT550 = Can8v2Items[57].GCZ;
                log.TMT551 = Can8v2Items[58].GCZ;
                log.TMT552 = Can8v2Items[59].GCZ;
                log.TMT553 = Can8v2Items[60].GCZ;
                log.TMT554 = Can8v2Items[61].GCZ;
                log.TMT555 = Can8v2Items[62].GCZ;
                log.TMT556 = Can8v2Items[63].GCZ;
                log.TMT557 = Can8v2Items[64].GCZ;
                log.TMT558 = Can8v2Items[65].GCZ;
                log.TMT559 = Can8v2Items[66].GCZ;
                log.TMT560 = Can8v2Items[67].GCZ;
                log.TMT561 = Can8v2Items[68].GCZ;
                log.TMT562 = Can8v2Items[69].GCZ;
                log.TMT563 = Can8v2Items[70].GCZ;
                log.TMT564 = Can8v2Items[71].GCZ;
                log.TMT565 = Can8v2Items[72].GCZ;
                log.TMT566 = Can8v2Items[73].GCZ;
                log.TMT567 = Can8v2Items[74].GCZ;
                log.TMT568 = Can8v2Items[75].GCZ;
                log.TMT569 = Can8v2Items[76].GCZ;
                log.TMT570 = Can8v2Items[77].GCZ;
                log.TMT571 = Can8v2Items[78].GCZ;
                log.TMT572 = Can8v2Items[79].GCZ;
                log.TMT573 = Can8v2Items[80].GCZ;
                log.TMT574 = Can8v2Items[81].GCZ;
                log.TMT575 = Can8v2Items[82].GCZ;
                log.TMT576 = Can8v2Items[83].GCZ;
                log.TMT577 = Can8v2Items[84].GCZ;
                log.TMT578 = Can8v2Items[85].GCZ;
                log.TMT579 = Can8v2Items[86].GCZ;
                log.TMT580 = Can8v2Items[87].GCZ;
                log.TMT581 = Can8v2Items[88].GCZ;
                log.TMT582 = Can8v2Items[89].GCZ;
                log.TMT583 = Can8v2Items[90].GCZ;
                log.TMT584 = Can8v2Items[91].GCZ;
                log.TMT585 = Can8v2Items[92].GCZ;
                log.TMT586 = Can8v2Items[93].GCZ;
                log.TMT587 = Can8v2Items[94].GCZ;
                log.TMT588 = Can8v2Items[95].GCZ;
                log.TMT589 = Can8v2Items[96].GCZ;
                log.TMT590 = Can8v2Items[97].GCZ;
                log.TMT591 = Can8v2Items[98].GCZ;
                log.TMT592 = Can8v2Items[99].GCZ;
                log.TMT593 = Can8v2Items[100].GCZ;
                log.TMT594 = Can8v2Items[101].GCZ;
                log.TMT595 = Can8v2Items[102].GCZ;
                log.TMT596 = Can8v2Items[103].GCZ;
                log.TMT597 = Can8v2Items[104].GCZ;
                log.TMT598 = Can8v2Items[105].GCZ;
                log.TMT599 = Can8v2Items[106].GCZ;
                log.TMT600 = Can8v2Items[107].GCZ;
                log.TMT601 = Can8v2Items[108].GCZ;


                log.Time = DateTime.Now;
                _canlog5v2Service.SaveAsync(log);
            }
            else if (fsid == "3" && id == "0000030F")
            {
                if (binDataString.Length < (can8v3Item.bitsLength + can8v3Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can8v3Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
                    if (item.SFGZ)
                    {
                        if (item.GZZ != gcz)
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
                        if (item.GCZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    item.Time = DateTime.Now;
                }
                // 批量更新数据库
                _can8v3Service.Update(Can8v3Items);

                //存储历史LOG记录

                Canlog5v3Entity log = new();
                log.APID_00C8 = Can8v3Items[0].GCZ;
                log.FRA_LEN_00C8 = Can8v3Items[1].GCZ;
                log.SID_00C8 = Can8v3Items[2].GCZ;
                log.CNT_00C8 = Can8v3Items[3].GCZ;
                log.LEN_00C8 = Can8v3Items[4].GCZ;
                log.TMT501 = Can8v3Items[5].GCZ;
                log.TMT502 = Can8v3Items[6].GCZ;
                log.TMT503 = Can8v3Items[7].GCZ;
                log.TMT504 = Can8v3Items[8].GCZ;
                log.TMT505 = Can8v3Items[9].GCZ;
                log.TMT506 = Can8v3Items[10].GCZ;
                log.TMT507 = Can8v3Items[11].GCZ;
                log.TMT508 = Can8v3Items[12].GCZ;
                log.TMT509 = Can8v3Items[13].GCZ;
                log.TMT510 = Can8v3Items[14].GCZ;
                log.TMT511 = Can8v3Items[15].GCZ;
                log.TMT512 = Can8v3Items[16].GCZ;
                log.TMT513 = Can8v3Items[17].GCZ;
                log.TMT514 = Can8v3Items[18].GCZ;
                log.TMT515 = Can8v3Items[19].GCZ;
                log.TMT516 = Can8v3Items[20].GCZ;
                log.TMT517 = Can8v3Items[21].GCZ;
                log.TMT518 = Can8v3Items[22].GCZ;
                log.TMT519 = Can8v3Items[23].GCZ;
                log.TMT520 = Can8v3Items[24].GCZ;
                log.TMT521 = Can8v3Items[25].GCZ;
                log.TMT522 = Can8v3Items[26].GCZ;
                log.TMT523 = Can8v3Items[27].GCZ;
                log.TMT524 = Can8v3Items[28].GCZ;
                log.TMT525 = Can8v3Items[29].GCZ;
                log.TMT526 = Can8v3Items[30].GCZ;
                log.TMT527 = Can8v3Items[31].GCZ;
                log.TMT528 = Can8v3Items[32].GCZ;
                log.TMT529 = Can8v3Items[33].GCZ;
                log.TMT530 = Can8v3Items[34].GCZ;
                log.TMT531 = Can8v3Items[35].GCZ;
                log.TMT532 = Can8v3Items[36].GCZ;
                log.TMT533 = Can8v3Items[37].GCZ;
                log.TMT534 = Can8v3Items[38].GCZ;
                log.TMT535 = Can8v3Items[39].GCZ;
                log.TMT536 = Can8v3Items[40].GCZ;
                log.TMT537 = Can8v3Items[41].GCZ;
                log.TMT538 = Can8v3Items[42].GCZ;
                log.TMT539 = Can8v3Items[43].GCZ;
                log.TMT540 = Can8v3Items[44].GCZ;
                log.TMT541 = Can8v3Items[45].GCZ;
                log.TMT542 = Can8v3Items[46].GCZ;
                log.TMT543 = Can8v3Items[47].GCZ;
                log.TMT544 = Can8v3Items[48].GCZ;
                log.TMT545 = Can8v3Items[49].GCZ;
                log.TMT546 = Can8v3Items[50].GCZ;
                log.TMT547 = Can8v3Items[51].GCZ;
                log.TMT548 = Can8v3Items[52].GCZ;
                log.TMT549 = Can8v3Items[53].GCZ;
                log.TMT550 = Can8v3Items[54].GCZ;
                log.TMT551 = Can8v3Items[55].GCZ;
                log.TMT552 = Can8v3Items[56].GCZ;
                log.TMT553 = Can8v3Items[57].GCZ;
                log.TMT554 = Can8v3Items[58].GCZ;
                log.TMT555 = Can8v3Items[59].GCZ;
                log.TMT556 = Can8v3Items[60].GCZ;
                log.TMT557 = Can8v3Items[61].GCZ;
                log.TMT558 = Can8v3Items[62].GCZ;
                log.TMT559 = Can8v3Items[63].GCZ;
                log.TMT560 = Can8v3Items[64].GCZ;
                log.TMT561 = Can8v3Items[65].GCZ;
                log.TMT562 = Can8v3Items[66].GCZ;
                log.TMT563 = Can8v3Items[67].GCZ;
                log.TMT564 = Can8v3Items[68].GCZ;
                log.TMT565 = Can8v3Items[69].GCZ;
                log.TMT566 = Can8v3Items[70].GCZ;
                log.TMT567 = Can8v3Items[71].GCZ;
                log.TMT568 = Can8v3Items[72].GCZ;
                log.TMT569 = Can8v3Items[73].GCZ;
                log.TMT570 = Can8v3Items[74].GCZ;
                log.TMT571 = Can8v3Items[75].GCZ;
                log.TMT572 = Can8v3Items[76].GCZ;
                log.TMT573 = Can8v3Items[77].GCZ;
                log.TMT574 = Can8v3Items[78].GCZ;
                log.TMT575 = Can8v3Items[79].GCZ;
                log.TMT576 = Can8v3Items[80].GCZ;
                log.TMT577 = Can8v3Items[81].GCZ;
                log.TMT578 = Can8v3Items[82].GCZ;
                log.TMT579 = Can8v3Items[83].GCZ;
                log.TMT580 = Can8v3Items[84].GCZ;
                log.TMT581 = Can8v3Items[85].GCZ;
                log.TMT582 = Can8v3Items[86].GCZ;
                log.TMT583 = Can8v3Items[87].GCZ;
                log.TMT584 = Can8v3Items[88].GCZ;
                log.TMT585 = Can8v3Items[89].GCZ;
                log.TMT586 = Can8v3Items[90].GCZ;
                log.TMT587 = Can8v3Items[91].GCZ;
                log.TMT588 = Can8v3Items[92].GCZ;
                log.TMT589 = Can8v3Items[93].GCZ;
                log.TMT590 = Can8v3Items[94].GCZ;
                log.TMT591 = Can8v3Items[95].GCZ;
                log.TMT592 = Can8v3Items[96].GCZ;
                log.TMT593 = Can8v3Items[97].GCZ;
                log.TMT594 = Can8v3Items[98].GCZ;
                log.TMT595 = Can8v3Items[99].GCZ;




                log.Time = DateTime.Now;
                _canlog5v3Service.SaveAsync(log);
            }
            else if (fsid == "5" && id == "0000030F")
            {
                if (binDataString.Length < (can8v5Item.bitsLength + can8v5Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can8v5Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
                    if (item.SFGZ)
                    {
                        if (item.GZZ != gcz)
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
                        if (item.GCZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    item.Time = DateTime.Now;
                }
                // 批量更新数据库
                _can8v5Service.Update(Can8v5Items);

                //存储历史LOG记录

                Canlog5v5Entity log = new();
                log.TAPID_00C8 = Can8v5Items[2].GCZ;
                log.FRA_LEN_00C8 = Can8v5Items[1].GCZ;
                log.APID_00C8 = Can8v5Items[2].GCZ;
                log.SCNT_00C8 = Can8v5Items[3].GCZ;
                log.LEN_00C8 = Can8v5Items[4].GCZ;
                log.TMT501 = Can8v5Items[5].GCZ;
                log.TMT502 = Can8v5Items[6].GCZ;
                log.TMT503 = Can8v5Items[7].GCZ;
                log.TMT504 = Can8v5Items[8].GCZ;
                log.TMT505 = Can8v5Items[9].GCZ;
                log.TMT506 = Can8v5Items[10].GCZ;
                log.TMT507 = Can8v5Items[11].GCZ;
                log.TMT508 = Can8v5Items[12].GCZ;
                log.TMT509 = Can8v5Items[13].GCZ;
                log.TMT510 = Can8v5Items[14].GCZ;
                log.TMT511 = Can8v5Items[15].GCZ;
                log.TMT512 = Can8v5Items[16].GCZ;
                log.TMT513 = Can8v5Items[17].GCZ;
                log.TMT514 = Can8v5Items[18].GCZ;
                log.TMT515 = Can8v5Items[19].GCZ;
                log.TMT516 = Can8v5Items[20].GCZ;
                log.TMT517 = Can8v5Items[21].GCZ;
                log.TMT518 = Can8v5Items[22].GCZ;
                log.TMT519 = Can8v5Items[23].GCZ;
                log.TMT520 = Can8v5Items[24].GCZ;
                log.TMT521 = Can8v5Items[25].GCZ;
                log.TMT522 = Can8v5Items[26].GCZ;
                log.TMT523 = Can8v5Items[27].GCZ;
                log.TMT524 = Can8v5Items[28].GCZ;
                log.TMT525 = Can8v5Items[29].GCZ;
                log.TMT526 = Can8v5Items[30].GCZ;
                log.TMT527 = Can8v5Items[31].GCZ;
                log.TMT528 = Can8v5Items[32].GCZ;
                log.TMT529 = Can8v5Items[33].GCZ;
                log.TMT530 = Can8v5Items[34].GCZ;
                log.TMT531 = Can8v5Items[35].GCZ;
                log.TMT532 = Can8v5Items[36].GCZ;
                log.TMT533 = Can8v5Items[37].GCZ;
                log.TMT534 = Can8v5Items[38].GCZ;
                log.TMT535 = Can8v5Items[39].GCZ;
                log.TMT536 = Can8v5Items[40].GCZ;
                log.TMT537 = Can8v5Items[41].GCZ;
                log.TMT538 = Can8v5Items[42].GCZ;
                log.TMT539 = Can8v5Items[43].GCZ;
                log.TMT540 = Can8v5Items[44].GCZ;
                log.TMT541 = Can8v5Items[45].GCZ;
                log.TMT542 = Can8v5Items[46].GCZ;
                log.TMT543 = Can8v5Items[47].GCZ;
                log.TMT544 = Can8v5Items[48].GCZ;
                log.TMT545 = Can8v5Items[49].GCZ;
                log.TMT546 = Can8v5Items[50].GCZ;
                log.TMT547 = Can8v5Items[51].GCZ;
                log.TMT548 = Can8v5Items[52].GCZ;
                log.TMT549 = Can8v5Items[53].GCZ;
                log.TMT550 = Can8v5Items[54].GCZ;
                log.TMT551 = Can8v5Items[55].GCZ;
                log.TMT552 = Can8v5Items[56].GCZ;
                log.TMT553 = Can8v5Items[57].GCZ;
                log.TMT554 = Can8v5Items[58].GCZ;
                log.TMT555 = Can8v5Items[59].GCZ;
                log.TMT556 = Can8v5Items[60].GCZ;
                log.TMT557 = Can8v5Items[61].GCZ;
                log.TMT558 = Can8v5Items[62].GCZ;
                log.TMT559 = Can8v5Items[63].GCZ;
                log.TMT560 = Can8v5Items[64].GCZ;
                log.TMT561 = Can8v5Items[65].GCZ;
                log.TMT562 = Can8v5Items[66].GCZ;
                log.TMT563 = Can8v5Items[67].GCZ;
                log.TMT564 = Can8v5Items[68].GCZ;
                log.TMT565 = Can8v5Items[69].GCZ;
                log.TMT566 = Can8v5Items[70].GCZ;
                log.TMT567 = Can8v5Items[71].GCZ;
                log.TMT568 = Can8v5Items[72].GCZ;
                log.TMT569 = Can8v5Items[73].GCZ;
                log.TMT570 = Can8v5Items[74].GCZ;
                log.TMT571 = Can8v5Items[75].GCZ;
                log.TMT572 = Can8v5Items[76].GCZ;
                log.TMT573 = Can8v5Items[77].GCZ;
                log.TMT574 = Can8v5Items[78].GCZ;
                log.TMT575 = Can8v5Items[79].GCZ;
                log.TMT576 = Can8v5Items[80].GCZ;
                log.TMT577 = Can8v5Items[81].GCZ;
                log.TMT578 = Can8v5Items[82].GCZ;
                log.TMT579 = Can8v5Items[83].GCZ;
                log.TMT580 = Can8v5Items[84].GCZ;
                log.TMT581 = Can8v5Items[85].GCZ;
                log.TMT582 = Can8v5Items[86].GCZ;
                log.TMT583 = Can8v5Items[87].GCZ;
                log.TMT584 = Can8v5Items[88].GCZ;
                log.TMT585 = Can8v5Items[89].GCZ;
                log.TMT586 = Can8v5Items[90].GCZ;
                log.TMT587 = Can8v5Items[91].GCZ;
                log.TMT588 = Can8v5Items[92].GCZ;
                log.TMT589 = Can8v5Items[93].GCZ;
                log.TMT590 = Can8v5Items[94].GCZ;
                log.TMT591 = Can8v5Items[95].GCZ;
                log.TMT592 = Can8v5Items[96].GCZ;
                log.TMT593 = Can8v5Items[97].GCZ;
                log.TMT594 = Can8v5Items[98].GCZ;
                log.TMT595 = Can8v5Items[99].GCZ;
                log.TMT596 = Can8v5Items[100].GCZ;



                log.Time = DateTime.Now;
                _canlog5v5Service.SaveAsync(log);
            }
            else if (fsid == "6" && id == "0000078B" || id == "0000078F")
            {
                if (binDataString.Length < (can8v6Item.bitsLength + can8v6Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can8v6Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
                    if (item.SFGZ)
                    {
                        if (item.GZZ != gcz)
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
                        if (item.GCZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    item.Time = DateTime.Now;
                }
                // 批量更新数据库
                _can8v6Service.Update(Can8v6Items);

                //存储历史LOG记录

                Canlog5v6Entity log = new();
                log.APID_00C8 = Can8v6Items[0].GCZ;
                log.DATAL_00C8 = Can8v6Items[1].GCZ;
                log.DATAM_00C8 = Can8v6Items[2].GCZ;
                log.DATAN_00C8 = Can8v6Items[3].GCZ;
                log.ORDERC_00C8 = Can8v6Items[4].GCZ;
                log.RORDER_00C8 = Can8v6Items[5].GCZ;
                log.ORDER_00C8 = Can8v6Items[6].GCZ;
                log.TMT501 = Can8v6Items[7].GCZ;
                log.TMT502 = Can8v6Items[8].GCZ;
                log.TMT503 = Can8v6Items[9].GCZ;
                log.TMT504 = Can8v6Items[10].GCZ;
                log.TMT505 = Can8v6Items[11].GCZ;
                log.TMT506 = Can8v6Items[12].GCZ;
                log.TMT507 = Can8v6Items[13].GCZ;
                log.TMT508 = Can8v6Items[14].GCZ;
                log.TMT509 = Can8v6Items[15].GCZ;
                log.TMT510 = Can8v6Items[16].GCZ;
                log.TMT511 = Can8v6Items[17].GCZ;
                log.TMT512 = Can8v6Items[18].GCZ;
                log.TMT513 = Can8v6Items[19].GCZ;
                log.TMT514 = Can8v6Items[20].GCZ;
                log.TMT515 = Can8v6Items[21].GCZ;
                log.TMT516 = Can8v6Items[22].GCZ;
                log.TMT517 = Can8v6Items[23].GCZ;
                log.TMT518 = Can8v6Items[24].GCZ;
                log.TMT519 = Can8v6Items[25].GCZ;
                log.TMT520 = Can8v6Items[26].GCZ;
                log.TMT521 = Can8v6Items[27].GCZ;
                log.TMT522 = Can8v6Items[28].GCZ;
                log.TMT523 = Can8v6Items[29].GCZ;
                log.TMT524 = Can8v6Items[30].GCZ;
                log.TMT525 = Can8v6Items[31].GCZ;
                log.TMT526 = Can8v6Items[32].GCZ;
                log.TMT527 = Can8v6Items[33].GCZ;
                log.TMT528 = Can8v6Items[34].GCZ;
                log.TMT529 = Can8v6Items[35].GCZ;
                log.TMT530 = Can8v6Items[36].GCZ;
                log.TMT531 = Can8v6Items[37].GCZ;
                log.TMT532 = Can8v6Items[38].GCZ;
                log.TMT533 = Can8v6Items[39].GCZ;
                log.TMT534 = Can8v6Items[40].GCZ;
                log.TMT535 = Can8v6Items[41].GCZ;
                log.TMT536 = Can8v6Items[42].GCZ;
                log.TMT537 = Can8v6Items[43].GCZ;
                log.TMT538 = Can8v6Items[44].GCZ;
                log.TMT539 = Can8v6Items[45].GCZ;
                log.TMT540 = Can8v6Items[46].GCZ;
                log.TMT541 = Can8v6Items[47].GCZ;
                log.TMT542 = Can8v6Items[48].GCZ;
                log.TMT543 = Can8v6Items[49].GCZ;
                log.TMT544 = Can8v6Items[50].GCZ;
                log.TMT545 = Can8v6Items[51].GCZ;
                log.TMT546 = Can8v6Items[52].GCZ;
                log.TMT547 = Can8v6Items[53].GCZ;
                log.TMT548 = Can8v6Items[54].GCZ;
                log.TMT549 = Can8v6Items[55].GCZ;
                log.TMT550 = Can8v6Items[56].GCZ;
                log.TMT551 = Can8v6Items[57].GCZ;
                log.TMT552 = Can8v6Items[58].GCZ;
                log.TMT553 = Can8v6Items[59].GCZ;
                log.TMT554 = Can8v6Items[60].GCZ;
                log.TMT555 = Can8v6Items[61].GCZ;
                log.TMT556 = Can8v6Items[62].GCZ;
                log.TMT557 = Can8v6Items[63].GCZ;
                log.TMT558 = Can8v6Items[64].GCZ;
                log.TMT559 = Can8v6Items[65].GCZ;
                log.TMT560 = Can8v6Items[66].GCZ;
                log.TMT561 = Can8v6Items[67].GCZ;
                log.TMT562 = Can8v6Items[68].GCZ;
                log.TMT563 = Can8v6Items[69].GCZ;
                log.TMT564 = Can8v6Items[70].GCZ;
                log.TMT565 = Can8v6Items[71].GCZ;
                log.TMT566 = Can8v6Items[72].GCZ;
                log.TMT567 = Can8v6Items[73].GCZ;
                log.TMT568 = Can8v6Items[74].GCZ;
                log.TMT569 = Can8v6Items[75].GCZ;
                log.TMT570 = Can8v6Items[76].GCZ;
                log.TMT571 = Can8v6Items[77].GCZ;
                log.TMT572 = Can8v6Items[78].GCZ;
                log.TMT573 = Can8v6Items[79].GCZ;
                log.TMT574 = Can8v6Items[80].GCZ;
                log.TMT575 = Can8v6Items[81].GCZ;
                log.TMT576 = Can8v6Items[82].GCZ;
                log.TMT577 = Can8v6Items[83].GCZ;
                log.TMT578 = Can8v6Items[84].GCZ;
                log.TMT579 = Can8v6Items[85].GCZ;
                log.TMT580 = Can8v6Items[86].GCZ;
                log.TMT581 = Can8v6Items[87].GCZ;
                log.TMT582 = Can8v6Items[88].GCZ;
                log.TMT583 = Can8v6Items[89].GCZ;
                log.TMT584 = Can8v6Items[90].GCZ;
                log.TMT585 = Can8v6Items[91].GCZ;
                log.TMT586 = Can8v6Items[92].GCZ;
                log.TMT587 = Can8v6Items[93].GCZ;
                log.TMT588 = Can8v6Items[94].GCZ;
                log.TMT589 = Can8v6Items[95].GCZ;
                log.TMT590 = Can8v6Items[96].GCZ;
                log.TMT591 = Can8v6Items[97].GCZ;
                log.TMT592 = Can8v6Items[98].GCZ;
                log.TMT593 = Can8v6Items[99].GCZ;
                log.TMT594 = Can8v6Items[100].GCZ;
                log.TMT595 = Can8v6Items[101].GCZ;
                log.TMT596 = Can8v6Items[102].GCZ;





                log.Time = DateTime.Now;
                _canlog5v6Service.SaveAsync(log);
            }

        }
        else if (apid16 == "c9")//C9 工作APIID 遥测查询包3 C9
        {
            //获取协议ID1

            //获取协议ID1
            var xyid2c0 = can9v2Item.XYID;
            //获取协议ID1
            var xyid5c0 = can9v5Item.XYID;

            if (fsid == "2" && id == "00000783" || id == "00000787")
            {
                if (binDataString.Length < (can9v2Item.bitsLength + can9v2Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can9v2Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart + 16, item.bitsLength);
                    var time = $"{DateTime.Now}";
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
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
                _can9v2Service.Update(Can9v2Items);

                //存储历史LOG记录

                //Canlog5Entity log = new();


                //log.Time = DateTime.Now;
                //_canlog5Service.SaveAsync(log);
            }
            else if (fsid == "5" && id == "0000030F")
            {
                if (binDataString.Length < (can9v5Item.bitsLength + can9v5Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can9v5Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
                    if (item.SFGZ)
                    {
                        if (item.GZZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    item.Time = DateTime.Now;
                }
                // 批量更新数据库
                _can9v5Service.Update(Can9v5Items);

                //存储历史LOG记录

                Canlog6v5Entity log = new();
                log.TAPID_00C9 = Can9v5Items[2].GCZ;
                log.FRA_LEN_00C9 = Can9v5Items[1].GCZ;
                log.APID_00C9 = Can9v5Items[2].GCZ;
                log.SCNT_00C9 = Can9v5Items[3].GCZ;
                log.LEN_00C9 = Can9v5Items[4].GCZ;
                log.TMT901 = Can9v5Items[5].GCZ;
                log.TMT902 = Can9v5Items[6].GCZ;
                log.TMT903 = Can9v5Items[7].GCZ;
                log.TMT904 = Can9v5Items[8].GCZ;
                log.TMT905 = Can9v5Items[9].GCZ;
                log.TMT906 = Can9v5Items[10].GCZ;
                log.TMT907 = Can9v5Items[11].GCZ;
                log.TMT908 = Can9v5Items[12].GCZ;
                log.TMT909 = Can9v5Items[13].GCZ;
                log.TMT910b7 = Can9v5Items[14].GCZ;
                log.TMT910b6 = Can9v5Items[15].GCZ;
                log.TMT910b5 = Can9v5Items[16].GCZ;
                log.TMT910b4 = Can9v5Items[17].GCZ;
                log.TMT910b3 = Can9v5Items[18].GCZ;
                log.TMT910b2 = Can9v5Items[19].GCZ;
                log.TMT910b1 = Can9v5Items[20].GCZ;
                log.TMT910b0 = Can9v5Items[21].GCZ;
                log.TMT911b7 = Can9v5Items[22].GCZ;
                log.TMT911b6 = Can9v5Items[23].GCZ;
                log.TMT911b5 = Can9v5Items[24].GCZ;
                log.TMT911b4 = Can9v5Items[25].GCZ;
                log.TMT911b3 = Can9v5Items[26].GCZ;
                log.TMT911b2 = Can9v5Items[27].GCZ;
                log.TMT911b1 = Can9v5Items[28].GCZ;
                log.TMT911b0 = Can9v5Items[29].GCZ;
                log.TMT912 = Can9v5Items[30].GCZ;




                log.Time = DateTime.Now;
                _canlog6v5Service.SaveAsync(log);
            }


        }
        else if (apid16 == "ca" || apid16 == "c5")//CA 工作APIID 遥测查询包3 C9
        {
            //获取协议ID1
            var xyid1c0 = can12v1Item.XYID;

            //获取协议ID1
            var xyid2c0 = can12v2Item.XYID;
            //获取协议ID1
            var xyid5c0 = can12v5Item.XYID;

            if (fsid == "2" && id == "00000783" || id == "00000787")
            {
                if (binDataString.Length < (can12v2Item.bitsLength + can12v2Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can12v2Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var time = $"{DateTime.Now}";
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
                    if (item.SFGZ)
                    {
                        if (item.GZZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    item.Time = DateTime.Now;
                }
                // 批量更新数据库
                _can12v2Service.Update(Can12v2Items);

                //存储历史LOG记录

                Canlog7v2Entity log = new();
                log.APID_00C5 = Can12v2Items[3].GCZ;
                log.TMT001 = Can12v2Items[1].GCZ;
                log.TMT002 = Can12v2Items[2].GCZ;
                log.TMT003 = Can12v2Items[3].GCZ;
                log.TMT004 = Can12v2Items[4].GCZ;
                log.TMT005 = Can12v2Items[5].GCZ;
                log.TMT006 = Can12v2Items[6].GCZ;
                log.TMT007 = Can12v2Items[7].GCZ;
                log.TMT601 = Can12v2Items[8].GCZ;
                log.TMT602 = Can12v2Items[9].GCZ;
                log.TMT603 = Can12v2Items[10].GCZ;
                log.TMT604 = Can12v2Items[11].GCZ;
                log.TMT605 = Can12v2Items[12].GCZ;
                log.TMT606 = Can12v2Items[13].GCZ;
                log.TMT607 = Can12v2Items[14].GCZ;
                log.TMT608 = Can12v2Items[15].GCZ;
                log.TMT609 = Can12v2Items[16].GCZ;
                log.TMT610 = Can12v2Items[17].GCZ;
                log.TMT611 = Can12v2Items[18].GCZ;
                log.TMT612 = Can12v2Items[19].GCZ;
                log.TMT613 = Can12v2Items[20].GCZ;
                log.TMT614 = Can12v2Items[21].GCZ;
                log.TMT615 = Can12v2Items[22].GCZ;
                log.TMT616 = Can12v2Items[23].GCZ;
                log.TMT617 = Can12v2Items[24].GCZ;
                log.TMT618 = Can12v2Items[25].GCZ;
                log.TMT619 = Can12v2Items[26].GCZ;
                log.TMT620 = Can12v2Items[27].GCZ;
                log.TMT621 = Can12v2Items[28].GCZ;
                log.TMT622 = Can12v2Items[29].GCZ;
                log.TMT623 = Can12v2Items[30].GCZ;
                log.TMT624 = Can12v2Items[31].GCZ;
                log.TMT625 = Can12v2Items[32].GCZ;
                log.TMT626 = Can12v2Items[33].GCZ;
                log.TMT627 = Can12v2Items[34].GCZ;
                log.TMT628 = Can12v2Items[35].GCZ;
                log.TMT629 = Can12v2Items[36].GCZ;
                log.TMT630 = Can12v2Items[37].GCZ;
                log.TMT631 = Can12v2Items[38].GCZ;
                log.TMT632 = Can12v2Items[39].GCZ;
                log.TMT633 = Can12v2Items[40].GCZ;
                log.TMT634 = Can12v2Items[41].GCZ;
                log.TMT635 = Can12v2Items[42].GCZ;
                log.TMT636 = Can12v2Items[43].GCZ;
                log.TMT637 = Can12v2Items[44].GCZ;
                log.TMT638 = Can12v2Items[45].GCZ;
                log.TMT639 = Can12v2Items[46].GCZ;
                log.TMT640 = Can12v2Items[47].GCZ;
                log.TMT641 = Can12v2Items[48].GCZ;
                log.TMT642 = Can12v2Items[49].GCZ;
                log.TMT643 = Can12v2Items[50].GCZ;
                log.TMT644 = Can12v2Items[51].GCZ;
                log.TMT645 = Can12v2Items[52].GCZ;
                log.TMT646 = Can12v2Items[53].GCZ;
                log.TMT647 = Can12v2Items[54].GCZ;
                log.TMT648 = Can12v2Items[55].GCZ;
                log.TMT649 = Can12v2Items[56].GCZ;
                log.TMT650 = Can12v2Items[57].GCZ;
                log.TMT651 = Can12v2Items[58].GCZ;
                log.TMT652 = Can12v2Items[59].GCZ;
                log.TMT653 = Can12v2Items[60].GCZ;
                log.TMT654 = Can12v2Items[61].GCZ;
                log.TMT655 = Can12v2Items[62].GCZ;
                log.TMT656 = Can12v2Items[63].GCZ;
                log.TMT657 = Can12v2Items[64].GCZ;
                log.TMT658 = Can12v2Items[65].GCZ;
                log.TMT659 = Can12v2Items[66].GCZ;
                log.TMT660 = Can12v2Items[67].GCZ;
                log.TMT661 = Can12v2Items[68].GCZ;







                log.Time = DateTime.Now;
                _canlog7v2Service.SaveAsync(log);
            }
            else if (fsid == "1" && id == "0000030F")
            {
                if (binDataString.Length < (can12v1Item.bitsLength + can12v1Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can12v1Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var time = $"{DateTime.Now}";
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
                    if (item.SFGZ)
                    {
                        if (item.GZZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    item.Time = DateTime.Now;
                }
                // 批量更新数据库
                _can12v1Service.Update(Can12v1Items);

                //存储历史LOG记录

                Canlog8Entity log = new();

                log.APID_00CA = Can12v1Items[0].GCZ;
                log.SID_00CA = Can12v1Items[1].GCZ;
                log.CNT_00CA = Can12v1Items[2].GCZ;
                log.LEN_00CA = Can12v1Items[3].GCZ;
                log.TMT901 = Can12v1Items[4].GCZ;
                log.TMT902 = Can12v1Items[5].GCZ;
                log.TMT903 = Can12v1Items[6].GCZ;
                log.TMT904 = Can12v1Items[7].GCZ;
                log.TMT905 = Can12v1Items[8].GCZ;
                log.TMT906 = Can12v1Items[9].GCZ;
                log.TMT907 = Can12v1Items[10].GCZ;
                log.TMT908 = Can12v1Items[11].GCZ;
                log.TMT909 = Can12v1Items[12].GCZ;
                log.TMT910 = Can12v1Items[13].GCZ;
                log.TMT911 = Can12v1Items[14].GCZ;
                log.TMT912 = Can12v1Items[15].GCZ;
                log.TMT913 = Can12v1Items[16].GCZ;
                log.TMT914 = Can12v1Items[17].GCZ;
                log.TMT915 = Can12v1Items[18].GCZ;
                log.TMT916 = Can12v1Items[19].GCZ;
                log.TMT917 = Can12v1Items[20].GCZ;
                log.TMT918 = Can12v1Items[21].GCZ;
                log.TMT919 = Can12v1Items[22].GCZ;
                log.TMT920 = Can12v1Items[23].GCZ;
                log.TMT921 = Can12v1Items[24].GCZ;
                log.TMT922 = Can12v1Items[25].GCZ;
                log.TMT923 = Can12v1Items[26].GCZ;
                log.TMT924 = Can12v1Items[27].GCZ;
                log.TMT925 = Can12v1Items[28].GCZ;
                log.TMT926 = Can12v1Items[29].GCZ;
                log.TMT927 = Can12v1Items[30].GCZ;
                log.TMT928 = Can12v1Items[31].GCZ;
                log.TMT929 = Can12v1Items[32].GCZ;
                log.TMT930 = Can12v1Items[33].GCZ;
                log.TMT931 = Can12v1Items[34].GCZ;
                log.TMT932 = Can12v1Items[35].GCZ;
                log.TMT933 = Can12v1Items[36].GCZ;
                log.TMT934 = Can12v1Items[37].GCZ;
                log.TMT935 = Can12v1Items[38].GCZ;
                log.TMT936 = Can12v1Items[39].GCZ;
                log.TMT937 = Can12v1Items[40].GCZ;
                log.TMT938 = Can12v1Items[41].GCZ;
                log.TMT939 = Can12v1Items[42].GCZ;
                log.TMT940 = Can12v1Items[43].GCZ;
                log.TMT941 = Can12v1Items[44].GCZ;
                log.TMT942 = Can12v1Items[45].GCZ;
                log.TMT943 = Can12v1Items[46].GCZ;
                log.TMT944 = Can12v1Items[47].GCZ;
                log.TMT945 = Can12v1Items[48].GCZ;
                log.TMT946 = Can12v1Items[49].GCZ;
                log.TMT947 = Can12v1Items[50].GCZ;
                log.TMT948 = Can12v1Items[51].GCZ;
                log.TMT949 = Can12v1Items[52].GCZ;
                log.TMT950 = Can12v1Items[53].GCZ;
                log.TMT951 = Can12v1Items[54].GCZ;
                log.TMT952 = Can12v1Items[55].GCZ;
                log.TMT953 = Can12v1Items[56].GCZ;
                log.TMT954 = Can12v1Items[57].GCZ;
                log.TMT955 = Can12v1Items[58].GCZ;
                log.TMT956 = Can12v1Items[59].GCZ;
                log.TMT957 = Can12v1Items[60].GCZ;
                log.TMT958 = Can12v1Items[61].GCZ;
                log.TMT959 = Can12v1Items[62].GCZ;
                log.TMT960 = Can12v1Items[63].GCZ;
                log.TMT961 = Can12v1Items[64].GCZ;
                log.TMT962 = Can12v1Items[65].GCZ;
                log.TMT963 = Can12v1Items[66].GCZ;
                log.TMT964 = Can12v1Items[67].GCZ;
                log.TMT965 = Can12v1Items[68].GCZ;
                log.TMT966 = Can12v1Items[69].GCZ;
                log.TMT967 = Can12v1Items[70].GCZ;





                log.Time = DateTime.Now;
                _canlog8Service.SaveAsync(log);
            }
            else if (fsid == "5" && id == "0000030F")
            {
                if (binDataString.Length < (can12v5Item.bitsLength + can12v5Item.bitsStart))//832 16 1024
                {
                    return;
                }

                foreach (var item in Can12v5Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var time = $"{DateTime.Now}";
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
                    if (item.SFGZ)
                    {
                        if (item.GZZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    item.Time = DateTime.Now;
                }
                // 批量更新数据库
                _can12v5Service.Update(Can12v5Items);

                //存储历史LOG记录

                Canlog7v5Entity log = new();
                log.TAPID_00CA = Can12v5Items[2].GCZ;
                log.FRA_LEN_00CA = Can12v5Items[1].GCZ;
                log.APID_00CA = Can12v5Items[2].GCZ;
                log.SCNT_00CA = Can12v5Items[3].GCZ;
                log.LEN_00CA = Can12v5Items[4].GCZ;
                log.TMT901 = Can12v5Items[5].GCZ;
                log.TMT902 = Can12v5Items[6].GCZ;
                log.TMT903 = Can12v5Items[7].GCZ;
                log.TMT904 = Can12v5Items[8].GCZ;
                log.TMT905 = Can12v5Items[9].GCZ;
                log.TMT906 = Can12v5Items[10].GCZ;
                log.TMT907 = Can12v5Items[11].GCZ;
                log.TMT908 = Can12v5Items[12].GCZ;
                log.TMT909 = Can12v5Items[13].GCZ;
                log.TMT910 = Can12v5Items[14].GCZ;
                log.TMT911 = Can12v5Items[15].GCZ;
                log.TMT912 = Can12v5Items[16].GCZ;
                log.TMT913 = Can12v5Items[17].GCZ;
                log.TMT914 = Can12v5Items[18].GCZ;
                log.TMT915 = Can12v5Items[19].GCZ;
                log.TMT916 = Can12v5Items[20].GCZ;
                log.TMT917 = Can12v5Items[21].GCZ;
                log.TMT918 = Can12v5Items[22].GCZ;
                log.TMT919 = Can12v5Items[23].GCZ;
                log.TMT920 = Can12v5Items[24].GCZ;
                log.TMT921 = Can12v5Items[25].GCZ;
                log.TMT922 = Can12v5Items[26].GCZ;
                log.TMT923 = Can12v5Items[27].GCZ;
                log.TMT924 = Can12v5Items[28].GCZ;
                log.TMT925 = Can12v5Items[29].GCZ;
                log.TMT926 = Can12v5Items[30].GCZ;
                log.TMT927 = Can12v5Items[31].GCZ;
                log.TMT928 = Can12v5Items[32].GCZ;
                log.TMT929 = Can12v5Items[33].GCZ;
                log.TMT930 = Can12v5Items[34].GCZ;
                log.TMT931 = Can12v5Items[35].GCZ;




                log.Time = DateTime.Now;
                _canlog7v5Service.SaveAsync(log);
            }
            else if (fsid == "6" && id == "0000078B" || id == "0000078F")
            {
                if (binDataString.Length < (can12v6Item.bitsLength + can12v6Item.bitsStart))//832 16 1024
                {
                    return;
                }

                foreach (var item in Can12v6Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var time = $"{DateTime.Now}";
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID);
                    if (item.SFGZ)
                    {
                        if (item.GZZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    else
                    {
                        if (item.GCZ != gcz)
                        {
                            item.GCZ = gcz;
                            item.GCZ2 = 1;
                        }
                        else
                        {
                            item.GCZ2 = 0;
                        }
                    }
                    item.Time = DateTime.Now;
                }
                // 批量更新数据库
                _can12v6Service.Update(Can12v6Items);

                //存储历史LOG记录

                Canlog7v6Entity log = new();
                log.APID_00C5 = Can12v6Items[0].GCZ;
                log.DATAL_00C5 = Can12v6Items[1].GCZ;
                log.DATAM_00C5 = Can12v6Items[2].GCZ;
                log.DATAN_00C5 = Can12v6Items[3].GCZ;
                log.ORDERC_00C5 = Can12v6Items[4].GCZ;
                log.RORDER_00C5 = Can12v6Items[5].GCZ;
                log.ORDER_00C5 = Can12v6Items[6].GCZ;
                log.TMT901 = Can12v6Items[7].GCZ;
                log.TMT902 = Can12v6Items[8].GCZ;
                log.TMT903 = Can12v6Items[9].GCZ;
                log.TMT904 = Can12v6Items[10].GCZ;
                log.TMT905 = Can12v6Items[11].GCZ;
                log.TMT906 = Can12v6Items[12].GCZ;
                log.TMT907 = Can12v6Items[13].GCZ;
                log.TMT908 = Can12v6Items[14].GCZ;
                log.TMT909 = Can12v6Items[15].GCZ;
                log.TMT910 = Can12v6Items[16].GCZ;
                log.TMT911 = Can12v6Items[17].GCZ;
                log.TMT912 = Can12v6Items[18].GCZ;
                log.TMT913 = Can12v6Items[19].GCZ;
                log.TMT914 = Can12v6Items[20].GCZ;
                log.TMT915 = Can12v6Items[21].GCZ;
                log.TMT916 = Can12v6Items[22].GCZ;
                log.TMT917 = Can12v6Items[23].GCZ;
                log.TMT918 = Can12v6Items[24].GCZ;
                log.TMT919 = Can12v6Items[25].GCZ;
                log.TMT920 = Can12v6Items[26].GCZ;
                log.TMT921 = Can12v6Items[27].GCZ;
                log.TMT922 = Can12v6Items[28].GCZ;
                log.TMT923 = Can12v6Items[29].GCZ;
                log.TMT924 = Can12v6Items[30].GCZ;
                log.TMT925 = Can12v6Items[31].GCZ;
                log.TMT926 = Can12v6Items[32].GCZ;
                log.TMT927 = Can12v6Items[33].GCZ;
                log.TMT928 = Can12v6Items[34].GCZ;
                log.TMT929 = Can12v6Items[35].GCZ;


                log.Time = DateTime.Now;
                _canlog7v6Service.SaveAsync(log);
            }

        }
    }

    private List<Can1v3Entity> FetchData(string key)
    {
        var sql = new Sql("SELECT * from CANAPIDQ3");
        return _can1v3Service.GetAll(sql);
    }

    private string CalcGCZ(int cllx, string a1, string clbf, string state_info, int id)
    {
        var gcz = "";
        var ysz16 = Convert.ToInt32(a1, 2).ToString("X");
        var ysz10 = Convert.ToInt32(a1, 2);
        var zxid = id;
        if (cllx == 20)//处理类型 10进制
        {

            gcz = ysz10.ToString();

        }
        else if (cllx == 21)//处理类型 10进制  K0; K1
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
        else if (cllx == 22)//处理类型 10进制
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
        //else if (cllx == 271)//处理类型16进制 电推进工作模式字
        //{
        //    var item = _ecItems.Find(i => i.GZDH == ysz16);
        //    if (item != null)//根据GZDH 参数 对应名称
        //    {
        //        gcz = item.GZMC;//工字模式名称
        //    }
        //}
        //else if (cllx == 272)//处理类型16进制 电推进工作模式字
        //{
        //    var item = _zmItems.Find(i => i.GZDH == ysz16);
        //    if (item != null)//根据GZDH 参数 对应名称
        //    {
        //        gcz = item.GZMC;//工字模式名称
        //    }
        //}
        else if (cllx == 28)//处理类型 10进制  判断类型
        {
            var zxid28 = zxid;//已经执行的id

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
        else if (cllx == 29)//处理类型 高前低位再后 C
        {
            if (ysz16.Length == 8)
            {
                var data = new List<byte>();

                for (var index = 0; index < ysz16.Length; index += 2)
                {
                    data.Add(Convert.ToByte(ysz16.Substring(index, 2).ToString(), 16));
                }
                data.Reverse();
                gcz = BitConverter.ToSingle([.. data], 0).ToString("G");
                //gcz = BitConverter.ToSingle([.. data], 0).ToString();
            }

            else
            {
                gcz = ysz10.ToString();
            }


        }
        else if (cllx == 30)//处理类型 10进制  判断类型 软件版本 计算
        {
            var r = Convert.ToInt32(a1, 2);
            var a = ((r >> 12) & 0x000F) + 2020; var b = (r >> 8) & 0x000F; var c = (r >> 3) & 0x001F; var d = r & 0x0007;

            gcz = a + "  - " + b + "  - " + c + "  - " + d;

        }
        else if (cllx == 31)//处理类型 16进制 计算类型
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
        private readonly ICan3vEntity _item;

        private readonly CancellationTokenSource _cancellationTokenSource = new();

        private readonly Action<ICan3vEntity> _callback;

        public LoopSendTask(ICan3vEntity item, Action<ICan3vEntity> callback)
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
                try
                {
                    _callback(_item);
                    await Task.Delay(_item.LXJG, _cancellationTokenSource.Token);//lun轮询间隔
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

















