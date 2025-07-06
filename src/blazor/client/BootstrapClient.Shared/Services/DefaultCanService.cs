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
using System.Diagnostics;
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
    private readonly ICanyjdhsjlog _canyjdhsjlogService;

    private readonly ICan1v1 _can1v1Service;
    private readonly ICan1v2 _can1v2Service;
    private readonly ICan1v3 _can1v3Service;
    private readonly ICan1v4 _can1v4Service;
    private readonly ICan1v5 _can1v5Service;
    private readonly ICan1v6 _can1v6Service;
    private readonly ICan1v7 _can1v7Service;
    private readonly ICan1v8 _can1v8Service;
    private readonly ICan1v9 _can1v9Service;
    private readonly ICan1v10 _can1v10Service;
    private readonly ICan1v11 _can1v11Service;
    private readonly ICan6v1 _can6v1Service;
    private readonly ICan6v3 _can6v3Service;
    private readonly ICan6v5 _can6v5Service;
    private readonly ICan6v7 _can6v7Service;
    private readonly ICan6v9 _can6v9Service;
    private readonly ICan6v11 _can6v11Service;
    private readonly ICan7v1 _can7v1Service;
    private readonly ICan7v2 _can7v2Service;
    private readonly ICan7v3 _can7v3Service;
    private readonly ICan7v5 _can7v5Service;
    private readonly ICan7v9 _can7v9Service;

    private readonly ICan2v1 _can2v1Service;
    private readonly ICan2v2 _can2v2Service;
    private readonly ICan2v3 _can2v3Service;
    private readonly ICan2v4 _can2v4Service;
    private readonly ICan2v5 _can2v5Service;
    private readonly ICan2v6 _can2v6Service;
    private readonly ICan2v7 _can2v7Service;
    private readonly ICan2v8 _can2v8Service;
    private readonly ICan2v9 _can2v9Service;
    private readonly ICan2v10 _can2v10Service;
    private readonly ICan2v11 _can2v11Service;

    private readonly ICan8v1 _can8v1Service;
    private readonly ICan8v2 _can8v2Service;
    private readonly ICan8v3 _can8v3Service;
    private readonly ICan8v5 _can8v5Service;
    private readonly ICan8v6 _can8v6Service;
    private readonly ICan8v7 _can8v7Service;
    private readonly ICan8v8 _can8v8Service;
    private readonly ICan8v9 _can8v9Service;
    private readonly ICan8v10 _can8v10Service;
    private readonly ICan8v11 _can8v11Service;

    private readonly ICan9v1 _can9v1Service;
    private readonly ICan9v2 _can9v2Service;
    private readonly ICan9v5 _can9v5Service;
    private readonly ICan9v11 _can9v11Service;
    private readonly ICan10v1 _can10v1Service;
    private readonly ICan10v9 _can10v9Service;
    private readonly ICan12v1 _can12v1Service;
    private readonly ICan12v2 _can12v2Service;
    private readonly ICan12v5 _can12v5Service;
    private readonly ICan12v6 _can12v6Service;
    private readonly ICan12v7 _can12v7Service;
    private readonly ICan12v8 _can12v8Service;
    private readonly ICan12v9 _can12v9Service;
    private readonly ICan12v10 _can12v10Service;
    private readonly ICan12v11 _can12v11Service;

    private readonly ICan13v9 _can13v9Service;
    private readonly ICan13v11 _can13v11Service;


    private readonly ICan14v3 _can14v3Service;

    private readonly ICanlog1 _canlog1Service;
    private readonly ICanlog1v2 _canlog1v2Service;
    private readonly ICanlog1v3 _canlog1v3Service;
    private readonly ICanlog1v4 _canlog1v4Service;
    private readonly ICanlog1v5 _canlog1v5Service;
    private readonly ICanlog1v6 _canlog1v6Service;
    private readonly ICanlog1v7 _canlog1v7Service;
    private readonly ICanlog1v8 _canlog1v8Service;
    private readonly ICanlog1v9 _canlog1v9Service;
    private readonly ICanlog1v10 _canlog1v10Service;
    private readonly ICanlog1v11 _canlog1v11Service;

    private readonly ICanlog2 _canlog2Service;
    private readonly ICanlog2v3 _canlog2v3Service;
    private readonly ICanlog2v4 _canlog2v4Service;
    private readonly ICanlog2v5 _canlog2v5Service;
    private readonly ICanlog2v7 _canlog2v7Service;
    private readonly ICanlog2v9 _canlog2v9Service;
    private readonly ICanlog2v11 _canlog2v11Service;

    private readonly ICanlog3 _canlog3Service;
    private readonly ICanlog3v2 _canlog3v2Service;
    private readonly ICanlog3v3 _canlog3v3Service;
    private readonly ICanlog3v5 _canlog3v5Service;
    private readonly ICanlog3v9 _canlog3v9Service;

    private readonly ICanlog4 _canlog4Service;
    private readonly ICanlog4v2 _canlog4v2Service;
    private readonly ICanlog4v3 _canlog4v3Service;
    private readonly ICanlog4v5 _canlog4v5Service;
    private readonly ICanlog4v6 _canlog4v6Service;
    private readonly ICanlog4v7 _canlog4v7Service;
    private readonly ICanlog4v8 _canlog4v8Service;
    private readonly ICanlog4v9 _canlog4v9Service;
    private readonly ICanlog4v10 _canlog4v10Service;
    private readonly ICanlog4v11 _canlog4v11Service;


    private readonly ICanlog5 _canlog5Service;
    private readonly ICanlog5v2 _canlog5v2Service;
    private readonly ICanlog5v3 _canlog5v3Service;
    private readonly ICanlog5v5 _canlog5v5Service;
    private readonly ICanlog5v6 _canlog5v6Service;
    private readonly ICanlog5v7 _canlog5v7Service;
    private readonly ICanlog5v8 _canlog5v8Service;
    private readonly ICanlog5v9 _canlog5v9Service;
    private readonly ICanlog5v10 _canlog5v10Service;
    private readonly ICanlog5v11 _canlog5v11Service;

    private readonly ICanlog6v5 _canlog6v5Service;
    private readonly ICanlog6v11 _canlog6v11Service;

    private readonly ICanlog7 _canlog7Service;
    private readonly ICanlog7v2 _canlog7v2Service;
    private readonly ICanlog7v5 _canlog7v5Service;
    private readonly ICanlog7v6 _canlog7v6Service;
    private readonly ICanlog7v8 _canlog7v8Service;
    private readonly ICanlog7v9 _canlog7v9Service;
    private readonly ICanlog7v10 _canlog7v10Service;
    private readonly ICanlog7v11 _canlog7v11Service;

    private readonly ICanlog8 _canlog8Service;
    private readonly ICanlog8v7 _canlog8v7Service;
    private readonly ICanlog8v9 _canlog8v9Service;
    private readonly ICanlog9v9 _canlog9v9Service;

    private readonly ICanlog13v11 _canlog13v11Service;


    private readonly List<Cangzpz1Entity> _gzItems = [];
    private List<CanyjdhsjlogEntity> CanyjdhsjlogItems = [];

    private List<Can1v1Entity> Can1v1Items = [];
    private List<Can1v2Entity> Can1v2Items = [];
    private List<Can1v3Entity> Can1v3Items = [];
    private List<Can1v4Entity> Can1v4Items = [];
    private List<Can1v5Entity> Can1v5Items = [];
    private List<Can1v6Entity> Can1v6Items = [];
    private List<Can1v7Entity> Can1v7Items = [];
    private List<Can1v8Entity> Can1v8Items = [];
    private List<Can1v9Entity> Can1v9Items = [];
    private List<Can1v10Entity> Can1v10Items = [];
    private List<Can1v11Entity> Can1v11Items = [];

    private List<Can6v1Entity> Can6v1Items = [];
    private List<Can6v3Entity> Can6v3Items = [];
    private List<Can6v5Entity> Can6v5Items = [];
    private List<Can6v7Entity> Can6v7Items = [];
    private List<Can6v9Entity> Can6v9Items = [];
    private List<Can6v11Entity> Can6v11Items = [];

    private List<Can7v1Entity> Can7v1Items = [];
    private List<Can7v2Entity> Can7v2Items = [];
    private List<Can7v3Entity> Can7v3Items = [];
    private List<Can7v5Entity> Can7v5Items = [];
    private List<Can7v9Entity> Can7v9Items = [];

    private List<Can2v1Entity> Can2v1Items = [];
    private List<Can2v2Entity> Can2v2Items = [];
    private List<Can2v3Entity> Can2v3Items = [];
    private List<Can2v4Entity> Can2v4Items = [];
    private List<Can2v5Entity> Can2v5Items = [];
    private List<Can2v6Entity> Can2v6Items = [];
    private List<Can2v7Entity> Can2v7Items = [];
    private List<Can2v8Entity> Can2v8Items = [];
    private List<Can2v9Entity> Can2v9Items = [];
    private List<Can2v10Entity> Can2v10Items = [];
    private List<Can2v11Entity> Can2v11Items = [];

    private List<Can8v1Entity> Can8v1Items = [];
    private List<Can8v2Entity> Can8v2Items = [];
    private List<Can8v3Entity> Can8v3Items = [];
    private List<Can8v5Entity> Can8v5Items = [];
    private List<Can8v6Entity> Can8v6Items = [];
    private List<Can8v7Entity> Can8v7Items = [];
    private List<Can8v8Entity> Can8v8Items = [];
    private List<Can8v9Entity> Can8v9Items = [];
    private List<Can8v10Entity> Can8v10Items = [];
    private List<Can8v11Entity> Can8v11Items = [];

    private List<Can9v1Entity> Can9v1Items = [];
    private List<Can9v2Entity> Can9v2Items = [];
    private List<Can9v5Entity> Can9v5Items = [];
    private List<Can9v11Entity> Can9v11Items = [];

    private List<Can10v1Entity> Can10v1Items = [];
    private List<Can10v9Entity> Can10v9Items = [];
    private List<Can12v1Entity> Can12v1Items = [];
    private List<Can12v2Entity> Can12v2Items = [];
    private List<Can12v5Entity> Can12v5Items = [];
    private List<Can12v6Entity> Can12v6Items = [];
    private List<Can12v7Entity> Can12v7Items = [];
    private List<Can12v8Entity> Can12v8Items = [];
    private List<Can12v9Entity> Can12v9Items = [];
    private List<Can12v10Entity> Can12v10Items = [];
    private List<Can12v11Entity> Can12v11Items = [];

    private List<Can13v9Entity> Can13v9Items = [];
    private List<Can13v11Entity> Can13v11Items = [];

    private List<Can14v3Entity> Can14v3Items = [];

    private readonly ILogger<DefaultCanService> _logger;

    private readonly DefaultGZService<Can1v3Entity> _gzService;

    public DefaultCanService(ICan11v1 log, ICanyjdhsjlog canyjdhsjlogService, ICan1v1 can1v1Service, ICan1v2 can1v2Service, ICan1v3 can1v3Service, ICan1v4 can1v4Service, ICan1v5 can1v5Service, ICan1v6 can1v6Service, ICan1v7 can1v7Service, ICan1v8 can1v8Service, ICan1v9 can1v9Service, ICan1v10 can1v10Service, ICan1v11 can1v11Service, ICangzpz1 gzService, ICan6v1 can6v1Service, ICan6v3 can6v3Service, ICan6v5 can6v5Service, ICan6v7 can6v7Service, ICan6v9 can6v9Service, ICan6v11 can6v11Service, ICan7v1 can7v1Service, ICan7v2 can7v2Service, ICan7v3 can7v3Service, ICan7v5 can7v5Service, ICan7v9 can7v9Service, ICan2v1 can2v1Service, ICan2v2 can2v2Service, ICan2v3 can2v3Service, ICan2v4 can2v4Service, ICan2v5 can2v5Service, ICan2v6 can2v6Service, ICan2v7 can2v7Service, ICan2v8 can2v8Service, ICan2v9 can2v9Service, ICan2v10 can2v10Service, ICan2v11 can2v11Service, ICan8v1 can8v1Service, ICan8v2 can8v2Service, ICan8v3 can8v3Service, ICan8v5 can8v5Service, ICan8v6 can8v6Service, ICan8v7 can8v7Service, ICan8v8 can8v8Service, ICan8v9 can8v9Service, ICan8v10 can8v10Service, ICan8v11 can8v11Service, ICan9v1 can9v1Service, ICan9v2 can9v2Service, ICan9v5 can9v5Service, ICan9v11 can9v11Service, ICan10v1 can10v1Service, ICan10v9 can10v9Service, ICan12v1 can12v1Service, ICan12v2 can12v2Service, ICan12v5 can12v5Service, ICan12v6 can12v6Service, ICan12v7 can12v7Service, ICan12v8 can12v8Service, ICan12v9 can12v9Service, ICan12v10 can12v10Service, ICan12v11 can12v11Service, ICan13v9 can13v9Service, ICan13v11 can13v11Service, ICan14v3 can14v3Service, ICanlog1 canlog1Service, ICanlog1v2 canlog1v2Service, ICanlog1v3 canlog1v3Service, ICanlog1v4 canlog1v4Service, ICanlog1v5 canlog1v5Service, ICanlog1v6 canlog1v6Service, ICanlog1v7 canlog1v7Service, ICanlog1v8 canlog1v8Service, ICanlog1v9 canlog1v9Service, ICanlog1v10 canlog1v10Service, ICanlog1v11 canlog1v11Service, ICanlog2 canlog2Service, ICanlog2v3 canlog2v3Service, ICanlog2v4 canlog2v4Service, ICanlog2v5 canlog2v5Service, ICanlog2v7 canlog2v7Service, ICanlog2v9 canlog2v9Service, ICanlog2v11 canlog2v11Service, ICanlog3 canlog3Service, ICanlog3v2 canlog3v2Service, ICanlog3v3 canlog3v3Service, ICanlog3v5 canlog3v5Service, ICanlog3v9 canlog3v9Service, ICanlog4 canlog4Service, ICanlog4v2 canlog4v2Service, ICanlog4v3 canlog4v3Service, ICanlog4v5 canlog4v5Service, ICanlog4v6 canlog4v6Service, ICanlog4v7 canlog4v7Service, ICanlog4v8 canlog4v8Service, ICanlog4v9 canlog4v9Service, ICanlog4v10 canlog4v10Service, ICanlog4v11 canlog4v11Service, ICanlog5 canlog5Service, ICanlog5v2 canlog5v2Service, ICanlog5v3 canlog5v3Service, ICanlog5v5 canlog5v5Service, ICanlog5v6 canlog5v6Service, ICanlog5v7 canlog5v7Service, ICanlog5v8 canlog5v8Service, ICanlog5v9 canlog5v9Service, ICanlog5v10 canlog5v10Service, ICanlog5v11 canlog5v11Service, ICanlog6v5 canlog6v5Service, ICanlog6v11 canlog6v11Service, ICanlog7 canlog7Service, ICanlog7v2 canlog7v2Service, ICanlog7v5 canlog7v5Service, ICanlog7v6 canlog7v6Service, ICanlog7v8 canlog7v8Service, ICanlog7v9 canlog7v9Service, ICanlog7v10 canlog7v10Service, ICanlog7v11 canlog7v11Service, ICanlog8 canlog8Service, ICanlog8v7 canlog8v7Service, ICanlog8v9 canlog8v9Service, ICanlog9v9 canlog9v9Service, ICanlog13v11 canlog13v11Service, ILogger<DefaultCanService> logger, DefaultGZService<Can1v3Entity> gz2Service)
    {
        _logger = logger;
        _log1 = log;
        _canyjdhsjlogService = canyjdhsjlogService;
        _can1v1Service = can1v1Service;
        _can1v2Service = can1v2Service;
        _can1v3Service = can1v3Service;
        _can1v4Service = can1v4Service;
        _can1v5Service = can1v5Service;
        _can1v6Service = can1v6Service;
        _can1v7Service = can1v7Service;
        _can1v8Service = can1v8Service;
        _can1v9Service = can1v9Service;
        _can1v10Service = can1v10Service;
        _can1v11Service = can1v11Service;
        _can6v1Service = can6v1Service;
        _can6v3Service = can6v3Service;
        _can6v5Service = can6v5Service;
        _can6v7Service = can6v7Service;
        _can6v9Service = can6v9Service;
        _can6v11Service = can6v11Service;

        _can7v1Service = can7v1Service;
        _can7v2Service = can7v2Service;
        _can7v3Service = can7v3Service;

        _can7v5Service = can7v5Service;
        _can7v9Service = can7v9Service;
        _can2v1Service = can2v1Service;
        _can2v2Service = can2v2Service;
        _can2v3Service = can2v3Service;
        _can2v4Service = can2v4Service;
        _can2v5Service = can2v5Service;
        _can2v6Service = can2v6Service;
        _can2v7Service = can2v7Service;
        _can2v8Service = can2v8Service;
        _can2v9Service = can2v9Service;
        _can2v10Service = can2v10Service;
        _can2v11Service = can2v11Service;

        _can8v1Service = can8v1Service;
        _can8v2Service = can8v2Service;
        _can8v3Service = can8v3Service;
        _can8v5Service = can8v5Service;
        _can8v6Service = can8v6Service;
        _can8v7Service = can8v7Service;
        _can8v8Service = can8v8Service;
        _can8v9Service = can8v9Service;
        _can8v10Service = can8v10Service;
        _can8v11Service = can8v11Service;

        _can9v1Service = can9v1Service;
        _can9v2Service = can9v2Service;
        _can9v5Service = can9v5Service;
        _can9v11Service = can9v11Service;

        _can10v1Service = can10v1Service;
        _can10v9Service = can10v9Service;
        _can12v1Service = can12v1Service;
        _can12v2Service = can12v2Service;
        _can12v5Service = can12v5Service;
        _can12v6Service = can12v6Service;
        _can12v7Service = can12v7Service;
        _can12v8Service = can12v8Service;
        _can12v9Service = can12v9Service;
        _can12v10Service = can12v10Service;
        _can12v11Service = can12v11Service;

        _can13v9Service = can13v9Service;
        _can13v11Service = can13v11Service;

        _can14v3Service = can14v3Service;

        _canlog1Service = canlog1Service;
        _canlog1v2Service = canlog1v2Service;
        _canlog1v3Service = canlog1v3Service;
        _canlog1v4Service = canlog1v4Service;
        _canlog1v5Service = canlog1v5Service;
        _canlog1v6Service = canlog1v6Service;
        _canlog1v7Service = canlog1v7Service;
        _canlog1v8Service = canlog1v8Service;
        _canlog1v9Service = canlog1v9Service;
        _canlog1v10Service = canlog1v10Service;
        _canlog1v11Service = canlog1v11Service;

        _canlog2Service = canlog2Service;
        _canlog2v3Service = canlog2v3Service;
        _canlog2v4Service = canlog2v4Service;
        _canlog2v5Service = canlog2v5Service;
        _canlog2v7Service = canlog2v7Service;
        _canlog2v9Service = canlog2v9Service;
        _canlog2v11Service = canlog2v11Service;

        _canlog3Service = canlog3Service;
        _canlog3v2Service = canlog3v2Service;
        _canlog3v3Service = canlog3v3Service;
        _canlog3v5Service = canlog3v5Service;
        _canlog3v9Service = canlog3v9Service;

        _canlog4Service = canlog4Service;
        _canlog4v2Service = canlog4v2Service;
        _canlog4v3Service = canlog4v3Service;
        _canlog4v5Service = canlog4v5Service;
        _canlog4v6Service = canlog4v6Service;
        _canlog4v7Service = canlog4v7Service;
        _canlog4v8Service = canlog4v8Service;
        _canlog4v9Service = canlog4v9Service;
        _canlog4v10Service = canlog4v10Service;
        _canlog4v11Service = canlog4v11Service;

        _canlog5Service = canlog5Service;
        _canlog5v2Service = canlog5v2Service;
        _canlog5v3Service = canlog5v3Service;
        _canlog5v5Service = canlog5v5Service;
        _canlog5v6Service = canlog5v6Service;
        _canlog5v7Service = canlog5v7Service;
        _canlog5v8Service = canlog5v8Service;
        _canlog5v9Service = canlog5v9Service;
        _canlog5v10Service = canlog5v10Service;
        _canlog5v11Service = canlog5v11Service;

        _canlog6v5Service = canlog6v5Service;
        _canlog6v11Service = canlog6v11Service;

        _canlog7Service = canlog7Service;
        _canlog7v2Service = canlog7v2Service;
        _canlog7v5Service = canlog7v5Service;
        _canlog7v6Service = canlog7v6Service;
        _canlog7v8Service = canlog7v8Service;
        _canlog7v9Service = canlog7v9Service;
        _canlog7v10Service = canlog7v10Service;
        _canlog7v11Service = canlog7v11Service;


        _canlog8Service = canlog8Service;
        _canlog8v7Service = canlog8v7Service;
        _canlog8v9Service = canlog8v9Service;
        _canlog9v9Service = canlog9v9Service;

        _canlog13v11Service = canlog13v11Service;


        _gzItems.AddRange(gzService.GetAll(new PetaPoco.Sql("select * from CANGZPZ")).Where(i => i.YXX));

        CanyjdhsjlogItems = _canyjdhsjlogService.GetAll(new PetaPoco.Sql("select * from CANYJDHLOG"));//存储阳极点火时间LOG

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
        TimeoutCount = 0;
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
            //await Task.Delay(200);//20241128升级缩小队列排队等待时间200变100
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

    private async Task SendItemAsync(ICan3vEntity item, ITcpClientService client, Canlanpz1Entity entry)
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
                await Task.Delay(10);
                var receiveData = client.ReadExactly(item.FHCD);
                var zldh = "";
                var zldhysz = item.ZLDH;
                TimeoutCount = client.TimeoutCount;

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

                    var apid16 = "";
                    var apidysz = "";


                    if (fsid == "9")
                    {
                        apidysz = me2.Substring(16, 2); //用来区分数据包返回值属于APID 单帧
                        if (apidysz == "C0" || apidysz == "C3" || apidysz == "C4" || apidysz == "C7" || apidysz == "C8" || apidysz == "C9" || apidysz == "CA" || apidysz == "CC")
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
                    else if (fsid == "6")
                    {
                        apidysz = me2.Substring(16, 2); //用来区分数据包返回值属于APID 单帧

                        zldh = $"APID_00{me2.Substring(16, 2)}";



                    }
                    else if (fsid == "11")
                    {
                        apidysz = me2.Substring(14, 4); //用来区分数据包返回值属于APID 单帧
                        var bsw = me2.Substring(8, 2); //用来区分数据包返回值属于APID 单帧
                        if (bsw == "D0")
                        {
                            zldh = $"APID_{me2.Substring(10, 4)}";
                        }
                        else
                        {

                            zldh = $"APID_{me2.Substring(14, 4)}";

                        }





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

                    if (fsid == "8")
                    {

                        _log1.SaveAsync(new Can11v1Entity()//存储返回数据
                        {
                            TIME = DateTime.Now,
                            YID = item.ID,
                            ZLDH = item.ZLDH,
                            ZLMC = item.ZLMC,
                            CANJK = $"{entry.CANMC} {entry.CANIP}:{entry.CANPORT}",
                            ZLZB = $"返回指令：",
                            FHZ = message,
                            FHCD = item.FHCD,
                            XYID = item.XYBH,
                            YHID = $"1"//获取发送用户id
                        });

                    }
                    else if (fsid == "10")
                    {

                        _log1.SaveAsync(new Can11v1Entity()//存储返回数据
                        {
                            TIME = DateTime.Now,
                            YID = item.ID,
                            ZLDH = item.ZLDH,
                            ZLMC = item.ZLMC,
                            CANJK = $"{entry.CANMC} {entry.CANIP}:{entry.CANPORT}",
                            ZLZB = $"返回指令：",
                            FHZ = message,
                            FHCD = item.FHCD,
                            XYID = item.XYBH,
                            YHID = $"1"//获取发送用户id
                        });

                    }
                    else
                    {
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

                    }
                    //lastMessage = message;
                    // 解包
                    //_ = Task.Run(() => UnpackageMessage(message.Replace(" ", "")));//异步解包
                    UnpackageMessage(message.Replace(" ", ""), zldhysz);//同步解包

                }
            }
        }
    }


    private void UnpackageMessage(string message, string zldhysz)
    {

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

            //apidysz = me2.Substring(14, 2); //用来区分数据包返回值属于APID 单帧



            if (zldhysz == "APID_00F2")//查询包1
            {
                Can2v8Items = _can2v8Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX1V8"));
                //获取实时显示C3 
                var can2v8Item = Can2v8Items.Last();

                if (binDataString.Length < (can2v8Item.bitsLength + can2v8Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can2v8Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                log.APID_00F2 = Can2v8Items[0].GCZ;
                log.DataLen = Can2v8Items[1].GCZ;
                log.W1W2W3W4 = Can2v8Items[2].GCZ;
                log.W5W6W7W8 = Can2v8Items[3].GCZ;
                log.W9W10W11W12 = Can2v8Items[4].GCZ;
                log.W13W14W15W16 = Can2v8Items[5].GCZ;
                log.W17W18W19W20 = Can2v8Items[6].GCZ;
                log.W21W22W23W24 = Can2v8Items[7].GCZ;
                log.W25W26W27W28 = Can2v8Items[8].GCZ;
                log.W29W30W31W32 = Can2v8Items[9].GCZ;
                log.W33W34W35W36 = Can2v8Items[10].GCZ;
                log.W37W38W39W40 = Can2v8Items[11].GCZ;
                log.W41W42W43W44 = Can2v8Items[12].GCZ;
                log.W45W46W47W48 = Can2v8Items[13].GCZ;
                log.W49W50W51W52 = Can2v8Items[14].GCZ;
                log.W53W54W55W56 = Can2v8Items[15].GCZ;
                log.W57W58W59W60 = Can2v8Items[16].GCZ;
                log.W61W62W63W64 = Can2v8Items[17].GCZ;
                log.W65W66W67W68 = Can2v8Items[18].GCZ;
                log.W69W70W71W72 = Can2v8Items[19].GCZ;
                log.W73W74W75W76 = Can2v8Items[20].GCZ;
                log.W77W78W79W80 = Can2v8Items[21].GCZ;
                log.W81W82W83W84 = Can2v8Items[22].GCZ;
                log.W85W86W87W88 = Can2v8Items[23].GCZ;
                log.W89W90W91W92 = Can2v8Items[24].GCZ;
                log.W93W94W95W96 = Can2v8Items[25].GCZ;
                log.W97W98W99W100 = Can2v8Items[26].GCZ;
                log.W101W102W103W104 = Can2v8Items[27].GCZ;
                log.W105W106W107W108 = Can2v8Items[28].GCZ;
                log.W109W110W111W112 = Can2v8Items[29].GCZ;
                log.W113W114W115W116 = Can2v8Items[30].GCZ;
                log.W117W118W119W120 = Can2v8Items[31].GCZ;
                log.W121W122W123W124 = Can2v8Items[32].GCZ;
                log.W125W126W127W128 = Can2v8Items[33].GCZ;
                log.W129W130W131W132 = Can2v8Items[34].GCZ;
                log.W133W134W135W136 = Can2v8Items[35].GCZ;
                log.W137W138W139W140 = Can2v8Items[36].GCZ;
                log.W141W142W143W144 = Can2v8Items[37].GCZ;
                log.W145W146W147W148 = Can2v8Items[38].GCZ;
                log.W149W150W151W152 = Can2v8Items[39].GCZ;
                log.W153W154W155W156 = Can2v8Items[40].GCZ;
                log.W157W158W159W160 = Can2v8Items[41].GCZ;
                log.W161W162W163W164 = Can2v8Items[42].GCZ;
                log.W165W166W167W168 = Can2v8Items[43].GCZ;
                log.W169W170W171W172 = Can2v8Items[44].GCZ;
                log.W173W174W175W176 = Can2v8Items[45].GCZ;
                log.W177W178W179W180 = Can2v8Items[46].GCZ;
                log.W181W182W183W184 = Can2v8Items[47].GCZ;
                log.W185W186W187W188 = Can2v8Items[48].GCZ;
                log.W189W190W191W192 = Can2v8Items[49].GCZ;
                log.W193W194W195W196 = Can2v8Items[50].GCZ;
                log.W197W198W199W200 = Can2v8Items[51].GCZ;
                log.W201W202W203W204 = Can2v8Items[52].GCZ;
                log.W205W206W207W208 = Can2v8Items[53].GCZ;
                log.W209W210W211W212 = Can2v8Items[54].GCZ;
                log.W213W214W215W216 = Can2v8Items[55].GCZ;
                log.W217W218W219W220 = Can2v8Items[56].GCZ;
                log.W221W222W223W224 = Can2v8Items[57].GCZ;
                log.W225W226W227W228 = Can2v8Items[58].GCZ;
                log.W229W230W231W232 = Can2v8Items[59].GCZ;
                log.W233W234W235W236 = Can2v8Items[60].GCZ;
                log.W237W238W239W240 = Can2v8Items[61].GCZ;
                log.W241W242W243W244 = Can2v8Items[62].GCZ;
                log.W245W246W247W248 = Can2v8Items[63].GCZ;
                log.W249W250W251W252 = Can2v8Items[64].GCZ;
                log.W253W254W255W256 = Can2v8Items[65].GCZ;
                log.W257W258W259W260 = Can2v8Items[66].GCZ;
                log.W261W262W263W264 = Can2v8Items[67].GCZ;
                log.W265W266W267W268 = Can2v8Items[68].GCZ;
                log.W269W270W271W272 = Can2v8Items[69].GCZ;
                log.W273W274W275W276 = Can2v8Items[70].GCZ;
                log.W277W278W279W280 = Can2v8Items[71].GCZ;
                log.W281W282W283W284 = Can2v8Items[72].GCZ;
                log.W285W286W287W288 = Can2v8Items[73].GCZ;
                log.W289W290W291W292 = Can2v8Items[74].GCZ;
                log.W293W294W295W296 = Can2v8Items[75].GCZ;
                log.W297W298W299W300 = Can2v8Items[76].GCZ;
                log.W301W302W303W304 = Can2v8Items[77].GCZ;
                log.W305W306W307W308 = Can2v8Items[78].GCZ;
                log.W309W310W311W312 = Can2v8Items[79].GCZ;
                log.W313W314W315W316 = Can2v8Items[80].GCZ;
                log.W317W318W319W320 = Can2v8Items[81].GCZ;
                log.W321W322W323W324 = Can2v8Items[82].GCZ;
                log.W325W326W327W328 = Can2v8Items[83].GCZ;
                log.W329W330W331W332 = Can2v8Items[84].GCZ;
                log.W333W334W335W336 = Can2v8Items[85].GCZ;
                log.W337W338W339W340 = Can2v8Items[86].GCZ;
                log.W341W342W343W344 = Can2v8Items[87].GCZ;
                log.W345W346W347W348 = Can2v8Items[88].GCZ;
                log.W349W350W351W352 = Can2v8Items[89].GCZ;
                log.W353W354W355W356 = Can2v8Items[90].GCZ;
                log.W357W358W359W360 = Can2v8Items[91].GCZ;
                log.W361W362W363W364 = Can2v8Items[92].GCZ;
                log.W365W366W367W368 = Can2v8Items[93].GCZ;
                log.W369W370W371W372 = Can2v8Items[94].GCZ;
                log.W373W374W375W376 = Can2v8Items[95].GCZ;
                log.W377W378W379W380 = Can2v8Items[96].GCZ;
                log.SUM = Can2v8Items[97].GCZ;




                log.Time = DateTime.Now;
                _canlog4v8Service.SaveAsync(log);



            }
            else if (zldhysz == "APID_00FD")//标定参数
            {
                Can12v8Items = _can12v8Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX4V8"));//Can12v8 标定包 CA

                //获取实时显示CA
                var can12v8Item = Can12v8Items.Last();

                if (binDataString.Length < (can12v8Item.bitsLength + can12v8Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can12v8Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                log.APID_00FD = $"FD";
                log.DataLen = Can12v8Items[1].GCZ;
                log.W1W2W3W4 = Can12v8Items[2].GCZ;
                log.W5W6W7W8 = Can12v8Items[3].GCZ;
                log.W9W10W11W12 = Can12v8Items[4].GCZ;
                log.W13W14W15W16 = Can12v8Items[5].GCZ;
                log.W17W18W19W20 = Can12v8Items[6].GCZ;
                log.W21W22W23W24 = Can12v8Items[7].GCZ;
                log.W25W26W27W28 = Can12v8Items[8].GCZ;
                log.W29W30W31W32 = Can12v8Items[9].GCZ;
                log.W33W34W35W36 = Can12v8Items[10].GCZ;
                log.W37W38W39W40 = Can12v8Items[11].GCZ;
                log.W41W42W43W44 = Can12v8Items[12].GCZ;
                log.W45W46W47W48 = Can12v8Items[13].GCZ;
                log.W49W50W51W52 = Can12v8Items[14].GCZ;
                log.W53W54W55W56 = Can12v8Items[15].GCZ;
                log.W57W58W59W60 = Can12v8Items[16].GCZ;
                log.W61W62W63W64 = Can12v8Items[17].GCZ;
                log.W65W66W67W68 = Can12v8Items[18].GCZ;
                log.W69W70W71W72 = Can12v8Items[19].GCZ;
                log.W73W74W75W76 = Can12v8Items[20].GCZ;
                log.W77W78W79W80 = Can12v8Items[21].GCZ;
                log.W81W82W83W84 = Can12v8Items[22].GCZ;
                log.W85W86W87W88 = Can12v8Items[23].GCZ;
                log.W89W90W91W92 = Can12v8Items[24].GCZ;
                log.W93W94W95W96 = Can12v8Items[25].GCZ;
                log.W97W98W99W100 = Can12v8Items[26].GCZ;
                log.W101W102W103W104 = Can12v8Items[27].GCZ;
                log.W105W106W107W108 = Can12v8Items[28].GCZ;
                log.W109W110W111W112 = Can12v8Items[29].GCZ;
                log.W113W114W115W116 = Can12v8Items[30].GCZ;
                log.W117W118W119W120 = Can12v8Items[31].GCZ;
                log.W121W122W123W124 = Can12v8Items[32].GCZ;
                log.W125W126W127W128 = Can12v8Items[33].GCZ;
                log.W129W130W131W132 = Can12v8Items[34].GCZ;
                log.W133W134W135W136 = Can12v8Items[35].GCZ;
                log.W137W138W139W140 = Can12v8Items[36].GCZ;
                log.W141W142W143W144 = Can12v8Items[37].GCZ;
                log.W145W146W147W148 = Can12v8Items[38].GCZ;
                log.W149W150W151W152 = Can12v8Items[39].GCZ;
                log.W153 = Can12v8Items[40].GCZ;





                log.Time = DateTime.Now;
                _canlog7v8Service.SaveAsync(log);
            }
            else if (zldhysz == "APID_00F0")//标定参数
            {
                Can8v8Items = _can8v8Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX2V8"));//Can8v5 遥测查询包2 C8
                //获取实时显示CA
                var can8v8Item = Can8v8Items.Last();


                if (binDataString.Length < (can8v8Item.bitsLength + can8v8Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can8v8Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                _can8v8Service.Update(Can8v8Items);
                //存储历史LOG记录

                Canlog5v8Entity log = new();

                log.APID_00F0 = $"F0";
                log.DhDl = Can8v8Items[1].GCZ;
                log.W0W1 = Can8v8Items[2].GCZ;
                log.W2W3 = Can8v8Items[3].GCZ;
                log.W4W5 = Can8v8Items[4].GCZ;
                log.W6W7 = Can8v8Items[5].GCZ;
                log.W8W9 = Can8v8Items[6].GCZ;
                log.W10W11 = Can8v8Items[7].GCZ;
                log.W12W13 = Can8v8Items[8].GCZ;
                log.W14W15 = Can8v8Items[9].GCZ;
                log.W16 = Can8v8Items[10].GCZ;
                log.W17W18 = Can8v8Items[11].GCZ;
                log.W19 = Can8v8Items[12].GCZ;
                log.W20_b7654 = Can8v8Items[13].GCZ;
                log.W20_b3 = Can8v8Items[14].GCZ;
                log.W20_b2 = Can8v8Items[15].GCZ;
                log.W20_b10 = Can8v8Items[16].GCZ;
                log.W21 = Can8v8Items[17].GCZ;
                log.W22W23 = Can8v8Items[18].GCZ;
                log.W24W25 = Can8v8Items[19].GCZ;
                log.W26W27 = Can8v8Items[20].GCZ;
                log.W28W29 = Can8v8Items[21].GCZ;
                log.W30W31 = Can8v8Items[22].GCZ;
                log.W32W33 = Can8v8Items[23].GCZ;
                log.W34W35 = Can8v8Items[24].GCZ;
                log.W36W37 = Can8v8Items[25].GCZ;
                log.W38W39W40 = Can8v8Items[26].GCZ;
                log.W41W42 = Can8v8Items[27].GCZ;
                log.W43 = Can8v8Items[28].GCZ;
                log.W44W45W46 = Can8v8Items[29].GCZ;
                log.W47W48 = Can8v8Items[30].GCZ;
                log.W49 = Can8v8Items[31].GCZ;
                log.W50W51W52 = Can8v8Items[32].GCZ;
                log.W53W54 = Can8v8Items[33].GCZ;
                log.W55 = Can8v8Items[34].GCZ;
                log.W56W57W58 = Can8v8Items[35].GCZ;
                log.W59W60 = Can8v8Items[36].GCZ;
                log.W61 = Can8v8Items[37].GCZ;
                log.W62W63W64 = Can8v8Items[38].GCZ;
                log.W65W66 = Can8v8Items[39].GCZ;
                log.W67 = Can8v8Items[40].GCZ;
                log.W68W69W70 = Can8v8Items[41].GCZ;
                log.W71W72 = Can8v8Items[42].GCZ;
                log.W73 = Can8v8Items[43].GCZ;
                log.W74W75W76 = Can8v8Items[44].GCZ;
                log.W77W78 = Can8v8Items[45].GCZ;
                log.W79 = Can8v8Items[46].GCZ;
                log.W80W81W82 = Can8v8Items[47].GCZ;
                log.W83W84 = Can8v8Items[48].GCZ;
                log.W85 = Can8v8Items[49].GCZ;
                log.W86W87 = Can8v8Items[50].GCZ;
                log.W88W89 = Can8v8Items[51].GCZ;
                log.W90W91 = Can8v8Items[52].GCZ;
                log.W92W93 = Can8v8Items[53].GCZ;
                log.W94W95 = Can8v8Items[54].GCZ;
                log.W96W97 = Can8v8Items[55].GCZ;
                log.W98W99 = Can8v8Items[56].GCZ;
                log.W100W101 = Can8v8Items[57].GCZ;
                log.W102W103 = Can8v8Items[58].GCZ;
                log.W104W123 = Can8v8Items[59].GCZ;
                log.SUM = Can8v8Items[60].GCZ;





                log.Time = DateTime.Now;
                _canlog5v8Service.SaveAsync(log);
            }
            else if (zldhysz == "APID_00FF")//遥测FF
            {
                Can1v8Items = _can1v8Service.GetAll(new PetaPoco.Sql("select * from CANAPIDQ8"));//Can1v8 常规遥测1(快帧) C0
                //获取实时显示C0 
                var can1v8Item = Can1v8Items.Last();

                if (binDataString.Length < (can1v8Item.bitsLength + can1v8Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can1v8Items)
                {

                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                _can1v8Service.Update(Can1v8Items);

                //存储历史LOG记录

                Canlog1v8Entity log = new();

                log.APID_00FF = $"FF";
                log.DhDl = Can1v8Items[1].GCZ;
                log.W0 = Can1v8Items[2].GCZ;
                log.W1 = Can1v8Items[3].GCZ;
                log.W2_b7654 = Can1v8Items[4].GCZ;
                log.W2_b3210 = Can1v8Items[5].GCZ;
                log.W3 = Can1v8Items[6].GCZ;
                log.W4 = Can1v8Items[7].GCZ;
                log.W5W6 = Can1v8Items[8].GCZ;
                log.W7W8 = Can1v8Items[9].GCZ;
                log.W9W10 = Can1v8Items[10].GCZ;
                log.W11W12 = Can1v8Items[11].GCZ;
                log.W13W14 = Can1v8Items[12].GCZ;
                log.W15W16 = Can1v8Items[13].GCZ;
                log.W17W18 = Can1v8Items[14].GCZ;
                log.W19W20 = Can1v8Items[15].GCZ;
                log.W21 = Can1v8Items[16].GCZ;
                log.W22 = Can1v8Items[17].GCZ;
                log.W23 = Can1v8Items[18].GCZ;
                log.W24 = Can1v8Items[19].GCZ;
                log.W25 = Can1v8Items[20].GCZ;
                log.W26 = Can1v8Items[21].GCZ;
                log.W27_b7654 = Can1v8Items[22].GCZ;
                log.W27_b3210 = Can1v8Items[23].GCZ;
                log.W28_b7654 = Can1v8Items[24].GCZ;
                log.W28_b3210 = Can1v8Items[25].GCZ;
                log.W29_b7 = Can1v8Items[26].GCZ;
                log.W29_b6543 = Can1v8Items[27].GCZ;
                log.W29_b210 = Can1v8Items[28].GCZ;
                log.W30 = Can1v8Items[29].GCZ;
                log.W31_b7 = Can1v8Items[30].GCZ;
                log.W31_b6 = Can1v8Items[31].GCZ;
                log.W31_b5 = Can1v8Items[32].GCZ;
                log.W31_b4 = Can1v8Items[33].GCZ;
                log.W31_b3 = Can1v8Items[34].GCZ;
                log.W31_b2 = Can1v8Items[35].GCZ;
                log.W31_b1 = Can1v8Items[36].GCZ;
                log.W31_b0 = Can1v8Items[37].GCZ;
                log.W32_b76 = Can1v8Items[38].GCZ;
                log.W32_b54 = Can1v8Items[39].GCZ;
                log.W32_b32 = Can1v8Items[40].GCZ;
                log.W32_b10 = Can1v8Items[41].GCZ;
                log.W33W34W35 = Can1v8Items[42].GCZ;
                log.W36 = Can1v8Items[43].GCZ;
                log.W37_b7 = Can1v8Items[44].GCZ;
                log.W37_b6 = Can1v8Items[45].GCZ;
                log.W37_b5 = Can1v8Items[46].GCZ;
                log.W37_b43 = Can1v8Items[47].GCZ;
                log.W37_b210 = Can1v8Items[48].GCZ;
                log.W38_b7 = Can1v8Items[49].GCZ;
                log.W38_b6 = Can1v8Items[50].GCZ;
                log.W38_b5 = Can1v8Items[51].GCZ;
                log.W38_b4 = Can1v8Items[52].GCZ;
                log.W38_b3 = Can1v8Items[53].GCZ;
                log.W38_b2 = Can1v8Items[54].GCZ;
                log.W38_b1 = Can1v8Items[55].GCZ;
                log.W38_b0 = Can1v8Items[56].GCZ;
                log.W39_b7 = Can1v8Items[57].GCZ;
                log.W39_b6 = Can1v8Items[58].GCZ;
                log.W39_b5 = Can1v8Items[59].GCZ;
                log.W39_b4 = Can1v8Items[60].GCZ;
                log.W39_b3 = Can1v8Items[61].GCZ;
                log.W39_b2 = Can1v8Items[62].GCZ;
                log.W39_b1 = Can1v8Items[63].GCZ;
                log.W39_b0 = Can1v8Items[64].GCZ;
                log.W40_b7 = Can1v8Items[65].GCZ;
                log.W40_b6 = Can1v8Items[66].GCZ;
                log.W40_b5 = Can1v8Items[67].GCZ;
                log.W40_b4 = Can1v8Items[68].GCZ;
                log.W40_b3 = Can1v8Items[69].GCZ;
                log.W40_b2 = Can1v8Items[70].GCZ;
                log.W40_b1 = Can1v8Items[71].GCZ;
                log.W40_b0 = Can1v8Items[72].GCZ;
                log.W41_b76 = Can1v8Items[73].GCZ;
                log.W41_b54 = Can1v8Items[74].GCZ;
                log.W41_b32 = Can1v8Items[75].GCZ;
                log.W41_b1 = Can1v8Items[76].GCZ;
                log.W41_b0 = Can1v8Items[77].GCZ;
                log.W42_b7 = Can1v8Items[78].GCZ;
                log.W42_b6 = Can1v8Items[79].GCZ;
                log.W42_b5 = Can1v8Items[80].GCZ;
                log.W42_b4 = Can1v8Items[81].GCZ;
                log.W42_b3 = Can1v8Items[82].GCZ;
                log.W42_b2 = Can1v8Items[83].GCZ;
                log.W42_b1 = Can1v8Items[84].GCZ;
                log.W42_b0 = Can1v8Items[85].GCZ;
                log.W43_b7 = Can1v8Items[86].GCZ;
                log.W43_b6 = Can1v8Items[87].GCZ;
                log.W43_b5 = Can1v8Items[88].GCZ;
                log.W43_b4 = Can1v8Items[89].GCZ;
                log.W43_b3 = Can1v8Items[90].GCZ;
                log.W43_b2 = Can1v8Items[91].GCZ;
                log.W43_b1 = Can1v8Items[92].GCZ;
                log.W43_b0 = Can1v8Items[93].GCZ;
                log.W44W45 = Can1v8Items[94].GCZ;
                log.W46W47 = Can1v8Items[95].GCZ;
                log.W48W49 = Can1v8Items[96].GCZ;
                log.W50W51 = Can1v8Items[97].GCZ;
                log.W52W53 = Can1v8Items[98].GCZ;
                log.W54W55 = Can1v8Items[99].GCZ;
                log.W56W57 = Can1v8Items[100].GCZ;
                log.W58 = Can1v8Items[101].GCZ;
                log.W59_b7 = Can1v8Items[102].GCZ;
                log.W59_b6 = Can1v8Items[103].GCZ;
                log.W59_b5 = Can1v8Items[104].GCZ;
                log.W59_b4 = Can1v8Items[105].GCZ;
                log.W59_b3210 = Can1v8Items[106].GCZ;
                log.W60 = Can1v8Items[107].GCZ;
                log.SUM = Can1v8Items[108].GCZ;
                log.APID_00FFDEC = Can1v8Items[0].YSZ10;
                log.DhDlDEC = Can1v8Items[1].YSZ10;
                log.W0DEC = Can1v8Items[2].YSZ10;
                log.W1DEC = Can1v8Items[3].YSZ10;
                log.W2_b7654DEC = Can1v8Items[4].YSZ10;
                log.W2_b3210DEC = Can1v8Items[5].YSZ10;
                log.W3DEC = Can1v8Items[6].YSZ10;
                log.W4DEC = Can1v8Items[7].YSZ10;
                log.W5W6DEC = Can1v8Items[8].YSZ10;
                log.W7W8DEC = Can1v8Items[9].YSZ10;
                log.W9W10DEC = Can1v8Items[10].YSZ10;
                log.W11W12DEC = Can1v8Items[11].YSZ10;
                log.W13W14DEC = Can1v8Items[12].YSZ10;
                log.W15W16DEC = Can1v8Items[13].YSZ10;
                log.W17W18DEC = Can1v8Items[14].YSZ10;
                log.W19W20DEC = Can1v8Items[15].YSZ10;
                log.W21DEC = Can1v8Items[16].YSZ10;
                log.W22DEC = Can1v8Items[17].YSZ10;
                log.W23DEC = Can1v8Items[18].YSZ10;
                log.W24DEC = Can1v8Items[19].YSZ10;
                log.W25DEC = Can1v8Items[20].YSZ10;
                log.W26DEC = Can1v8Items[21].YSZ10;
                log.W27_b7654DEC = Can1v8Items[22].YSZ10;
                log.W27_b3210DEC = Can1v8Items[23].YSZ10;
                log.W28_b7654DEC = Can1v8Items[24].YSZ10;
                log.W28_b3210DEC = Can1v8Items[25].YSZ10;
                log.W29_b7DEC = Can1v8Items[26].YSZ10;
                log.W29_b6543DEC = Can1v8Items[27].YSZ10;
                log.W29_b210DEC = Can1v8Items[28].YSZ10;
                log.W30DEC = Can1v8Items[29].YSZ10;
                log.W31_b7DEC = Can1v8Items[30].YSZ10;
                log.W31_b6DEC = Can1v8Items[31].YSZ10;
                log.W31_b5DEC = Can1v8Items[32].YSZ10;
                log.W31_b4DEC = Can1v8Items[33].YSZ10;
                log.W31_b3DEC = Can1v8Items[34].YSZ10;
                log.W31_b2DEC = Can1v8Items[35].YSZ10;
                log.W31_b1DEC = Can1v8Items[36].YSZ10;
                log.W31_b0DEC = Can1v8Items[37].YSZ10;
                log.W32_b76DEC = Can1v8Items[38].YSZ10;
                log.W32_b54DEC = Can1v8Items[39].YSZ10;
                log.W32_b32DEC = Can1v8Items[40].YSZ10;
                log.W32_b10DEC = Can1v8Items[41].YSZ10;
                log.W33W34W35DEC = Can1v8Items[42].YSZ10;
                log.W36DEC = Can1v8Items[43].YSZ10;
                log.W37_b7DEC = Can1v8Items[44].YSZ10;
                log.W37_b6DEC = Can1v8Items[45].YSZ10;
                log.W37_b5DEC = Can1v8Items[46].YSZ10;
                log.W37_b43DEC = Can1v8Items[47].YSZ10;
                log.W37_b210DEC = Can1v8Items[48].YSZ10;
                log.W38_b7DEC = Can1v8Items[49].YSZ10;
                log.W38_b6DEC = Can1v8Items[50].YSZ10;
                log.W38_b5DEC = Can1v8Items[51].YSZ10;
                log.W38_b4DEC = Can1v8Items[52].YSZ10;
                log.W38_b3DEC = Can1v8Items[53].YSZ10;
                log.W38_b2DEC = Can1v8Items[54].YSZ10;
                log.W38_b1DEC = Can1v8Items[55].YSZ10;
                log.W38_b0DEC = Can1v8Items[56].YSZ10;
                log.W39_b7DEC = Can1v8Items[57].YSZ10;
                log.W39_b6DEC = Can1v8Items[58].YSZ10;
                log.W39_b5DEC = Can1v8Items[59].YSZ10;
                log.W39_b4DEC = Can1v8Items[60].YSZ10;
                log.W39_b3DEC = Can1v8Items[61].YSZ10;
                log.W39_b2DEC = Can1v8Items[62].YSZ10;
                log.W39_b1DEC = Can1v8Items[63].YSZ10;
                log.W39_b0DEC = Can1v8Items[64].YSZ10;
                log.W40_b7DEC = Can1v8Items[65].YSZ10;
                log.W40_b6DEC = Can1v8Items[66].YSZ10;
                log.W40_b5DEC = Can1v8Items[67].YSZ10;
                log.W40_b4DEC = Can1v8Items[68].YSZ10;
                log.W40_b3DEC = Can1v8Items[69].YSZ10;
                log.W40_b2DEC = Can1v8Items[70].YSZ10;
                log.W40_b1DEC = Can1v8Items[71].YSZ10;
                log.W40_b0DEC = Can1v8Items[72].YSZ10;
                log.W41_b76DEC = Can1v8Items[73].YSZ10;
                log.W41_b54DEC = Can1v8Items[74].YSZ10;
                log.W41_b32DEC = Can1v8Items[75].YSZ10;
                log.W41_b1DEC = Can1v8Items[76].YSZ10;
                log.W41_b0DEC = Can1v8Items[77].YSZ10;
                log.W42_b7DEC = Can1v8Items[78].YSZ10;
                log.W42_b6DEC = Can1v8Items[79].YSZ10;
                log.W42_b5DEC = Can1v8Items[80].YSZ10;
                log.W42_b4DEC = Can1v8Items[81].YSZ10;
                log.W42_b3DEC = Can1v8Items[82].YSZ10;
                log.W42_b2DEC = Can1v8Items[83].YSZ10;
                log.W42_b1DEC = Can1v8Items[84].YSZ10;
                log.W42_b0DEC = Can1v8Items[85].YSZ10;
                log.W43_b7DEC = Can1v8Items[86].YSZ10;
                log.W43_b6DEC = Can1v8Items[87].YSZ10;
                log.W43_b5DEC = Can1v8Items[88].YSZ10;
                log.W43_b4DEC = Can1v8Items[89].YSZ10;
                log.W43_b3DEC = Can1v8Items[90].YSZ10;
                log.W43_b2DEC = Can1v8Items[91].YSZ10;
                log.W43_b1DEC = Can1v8Items[92].YSZ10;
                log.W43_b0DEC = Can1v8Items[93].YSZ10;
                log.W44W45DEC = Can1v8Items[94].YSZ10;
                log.W46W47DEC = Can1v8Items[95].YSZ10;
                log.W48W49DEC = Can1v8Items[96].YSZ10;
                log.W50W51DEC = Can1v8Items[97].YSZ10;
                log.W52W53DEC = Can1v8Items[98].YSZ10;
                log.W54W55DEC = Can1v8Items[99].YSZ10;
                log.W56W57DEC = Can1v8Items[100].YSZ10;
                log.W58DEC = Can1v8Items[101].YSZ10;
                log.W59_b7DEC = Can1v8Items[102].YSZ10;
                log.W59_b6DEC = Can1v8Items[103].YSZ10;
                log.W59_b5DEC = Can1v8Items[104].YSZ10;
                log.W59_b4DEC = Can1v8Items[105].YSZ10;
                log.W59_b3210DEC = Can1v8Items[106].YSZ10;
                log.W60DEC = Can1v8Items[107].YSZ10;
                log.SUMDEC = Can1v8Items[108].YSZ10;


                log.Time = DateTime.Now;
                _canlog1v8Service.SaveAsync(log);
            }

        }
        else if (fsid == "10")//C1 工作APIID 巡检包 C1
        {

            //apidysz = me2.Substring(14, 2); //用来区分数据包返回值属于APID 单帧



            if (zldhysz == "APID_00F2")//查询包1
            {
                Can2v10Items = _can2v10Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX1V10"));
                //获取实时显示C3 
                var can2v10Item = Can2v10Items.Last();

                if (binDataString.Length < (can2v10Item.bitsLength + can2v10Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can2v10Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                _can2v10Service.Update(Can2v10Items);
                //存储历史LOG记录

                Canlog4v10Entity log = new();
                log.APID_00F2 = $"F2";
                log.DataLen = Can2v10Items[1].GCZ;
                log.W1W2W3W4 = Can2v10Items[2].GCZ;
                log.W5W6W7W8 = Can2v10Items[3].GCZ;
                log.W9W10W11W12 = Can2v10Items[4].GCZ;
                log.W13W14W15W16 = Can2v10Items[5].GCZ;
                log.W17W18W19W20 = Can2v10Items[6].GCZ;
                log.W21W22W23W24 = Can2v10Items[7].GCZ;
                log.W25W26W27W28 = Can2v10Items[8].GCZ;
                log.W29W30W31W32 = Can2v10Items[9].GCZ;
                log.W33W34W35W36 = Can2v10Items[10].GCZ;
                log.W37W38W39W40 = Can2v10Items[11].GCZ;
                log.W41W42W43W44 = Can2v10Items[12].GCZ;
                log.W45W46W47W48 = Can2v10Items[13].GCZ;
                log.W49W50W51W52 = Can2v10Items[14].GCZ;
                log.W53W54W55W56 = Can2v10Items[15].GCZ;
                log.W57W58W59W60 = Can2v10Items[16].GCZ;
                log.W61W62W63W64 = Can2v10Items[17].GCZ;
                log.W65W66W67W68 = Can2v10Items[18].GCZ;
                log.W69W70W71W72 = Can2v10Items[19].GCZ;
                log.W73W74W75W76 = Can2v10Items[20].GCZ;
                log.W77W78W79W80 = Can2v10Items[21].GCZ;
                log.W81W82W83W84 = Can2v10Items[22].GCZ;
                log.W85W86W87W88 = Can2v10Items[23].GCZ;
                log.W89W90W91W92 = Can2v10Items[24].GCZ;
                log.W93W94W95W96 = Can2v10Items[25].GCZ;
                log.W97W98W99W100 = Can2v10Items[26].GCZ;
                log.W101W102W103W104 = Can2v10Items[27].GCZ;
                log.W105W106W107W108 = Can2v10Items[28].GCZ;
                log.W109W110W111W112 = Can2v10Items[29].GCZ;
                log.W113W114W115W116 = Can2v10Items[30].GCZ;
                log.W117W118W119W120 = Can2v10Items[31].GCZ;
                log.W121W122W123W124 = Can2v10Items[32].GCZ;
                log.W125W126W127W128 = Can2v10Items[33].GCZ;
                log.W129W130W131W132 = Can2v10Items[34].GCZ;
                log.W133W134W135W136 = Can2v10Items[35].GCZ;
                log.W137W138W139W140 = Can2v10Items[36].GCZ;
                log.W141W142W143W144 = Can2v10Items[37].GCZ;
                log.W145W146W147W148 = Can2v10Items[38].GCZ;
                log.W149W150W151W152 = Can2v10Items[39].GCZ;
                log.W153W154W155W156 = Can2v10Items[40].GCZ;
                log.W157W158W159W160 = Can2v10Items[41].GCZ;
                log.W161W162W163W164 = Can2v10Items[42].GCZ;
                log.W165W166W167W168 = Can2v10Items[43].GCZ;
                log.W169W170W171W172 = Can2v10Items[44].GCZ;
                log.W173W174W175W176 = Can2v10Items[45].GCZ;
                log.W177W178W179W180 = Can2v10Items[46].GCZ;
                log.W181W182W183W184 = Can2v10Items[47].GCZ;
                log.W185W186W187W188 = Can2v10Items[48].GCZ;
                log.W189W190W191W192 = Can2v10Items[49].GCZ;
                log.W193W194W195W196 = Can2v10Items[50].GCZ;
                log.W197W198W199W200 = Can2v10Items[51].GCZ;
                log.W201W202W203W204 = Can2v10Items[52].GCZ;
                log.W205W206W207W208 = Can2v10Items[53].GCZ;
                log.W209W210W211W212 = Can2v10Items[54].GCZ;
                log.W213W214W215W216 = Can2v10Items[55].GCZ;
                log.W217W218W219W220 = Can2v10Items[56].GCZ;
                log.W221W222W223W224 = Can2v10Items[57].GCZ;
                log.W225W226W227W228 = Can2v10Items[58].GCZ;
                log.W229W230W231W232 = Can2v10Items[59].GCZ;
                log.W233W234W235W236 = Can2v10Items[60].GCZ;
                log.W237W238W239W240 = Can2v10Items[61].GCZ;
                log.W241W242W243W244 = Can2v10Items[62].GCZ;
                log.W245W246W247W248 = Can2v10Items[63].GCZ;
                log.W249W250W251W252 = Can2v10Items[64].GCZ;
                log.W253W254W255W256 = Can2v10Items[65].GCZ;
                log.W257W258W259W260 = Can2v10Items[66].GCZ;
                log.W261W262W263W264 = Can2v10Items[67].GCZ;
                log.W265W266W267W268 = Can2v10Items[68].GCZ;
                log.W269W270W271W272 = Can2v10Items[69].GCZ;
                log.W273W274W275W276 = Can2v10Items[70].GCZ;
                log.W277W278W279W280 = Can2v10Items[71].GCZ;
                log.W281W282W283W284 = Can2v10Items[72].GCZ;
                log.W285W286W287W288 = Can2v10Items[73].GCZ;
                log.W289W290W291W292 = Can2v10Items[74].GCZ;
                log.W293W294W295W296 = Can2v10Items[75].GCZ;
                log.W297W298W299W300 = Can2v10Items[76].GCZ;
                log.W301W302W303W304 = Can2v10Items[77].GCZ;
                log.W305W306W307W308 = Can2v10Items[78].GCZ;
                log.W309W310W311W312 = Can2v10Items[79].GCZ;
                log.W313W314W315W316 = Can2v10Items[80].GCZ;
                log.W317W318W319W320 = Can2v10Items[81].GCZ;
                log.W321W322W323W324 = Can2v10Items[82].GCZ;
                log.W325W326W327W328 = Can2v10Items[83].GCZ;
                log.W329W330W331W332 = Can2v10Items[84].GCZ;
                log.W333W334W335W336 = Can2v10Items[85].GCZ;
                log.W337W338W339W340 = Can2v10Items[86].GCZ;
                log.W341W342W343W344 = Can2v10Items[87].GCZ;
                log.W345W346W347W348 = Can2v10Items[88].GCZ;
                log.W349W350W351W352 = Can2v10Items[89].GCZ;
                log.W353W354W355W356 = Can2v10Items[90].GCZ;
                log.W357W358W359W360 = Can2v10Items[91].GCZ;
                log.W361W362W363W364 = Can2v10Items[92].GCZ;
                log.W365W366W367W368 = Can2v10Items[93].GCZ;
                log.W369W370W371W372 = Can2v10Items[94].GCZ;
                log.W373W374W375W376 = Can2v10Items[95].GCZ;
                log.W377W378W379W380 = Can2v10Items[96].GCZ;
                log.SUM = Can2v10Items[97].GCZ;





                log.Time = DateTime.Now;
                _canlog4v10Service.SaveAsync(log);



            }
            else if (zldhysz == "APID_00FD")//标定参数
            {
                Can12v10Items = _can12v10Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX4V10"));//Can12v8 标定包 CA

                //获取实时显示CA
                var can12v10Item = Can12v10Items.Last();

                if (binDataString.Length < (can12v10Item.bitsLength + can12v10Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can12v10Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                _can12v10Service.Update(Can12v10Items);
                //存储历史LOG记录

                Canlog7v10Entity log = new();
                log.APID_00FD = $"FD";

                log.DataLen = Can12v10Items[1].GCZ;
                log.W1W2W3W4 = Can12v10Items[2].GCZ;
                log.W5W6W7W8 = Can12v10Items[3].GCZ;
                log.W9W10W11W12 = Can12v10Items[4].GCZ;
                log.W13W14W15W16 = Can12v10Items[5].GCZ;
                log.W17W18W19W20 = Can12v10Items[6].GCZ;
                log.W21W22W23W24 = Can12v10Items[7].GCZ;
                log.W25W26W27W28 = Can12v10Items[8].GCZ;
                log.W29W30W31W32 = Can12v10Items[9].GCZ;
                log.W33W34W35W36 = Can12v10Items[10].GCZ;
                log.W37W38W39W40 = Can12v10Items[11].GCZ;
                log.W41W42W43W44 = Can12v10Items[12].GCZ;
                log.W45W46W47W48 = Can12v10Items[13].GCZ;
                log.W49W50W51W52 = Can12v10Items[14].GCZ;
                log.W53W54W55W56 = Can12v10Items[15].GCZ;
                log.W57W58W59W60 = Can12v10Items[16].GCZ;
                log.W61W62W63W64 = Can12v10Items[17].GCZ;
                log.W65W66W67W68 = Can12v10Items[18].GCZ;
                log.W69W70W71W72 = Can12v10Items[19].GCZ;
                log.W73W74W75W76 = Can12v10Items[20].GCZ;
                log.W77W78W79W80 = Can12v10Items[21].GCZ;
                log.W81W82W83W84 = Can12v10Items[22].GCZ;
                log.W85W86W87W88 = Can12v10Items[23].GCZ;
                log.W89W90W91W92 = Can12v10Items[24].GCZ;
                log.W93W94W95W96 = Can12v10Items[25].GCZ;
                log.W97W98W99W100 = Can12v10Items[26].GCZ;
                log.W101W102W103W104 = Can12v10Items[27].GCZ;
                log.W105W106W107W108 = Can12v10Items[28].GCZ;
                log.W109W110W111W112 = Can12v10Items[29].GCZ;
                log.W113W114W115W116 = Can12v10Items[30].GCZ;
                log.W117W118W119W120 = Can12v10Items[31].GCZ;
                log.W121W122W123W124 = Can12v10Items[32].GCZ;
                log.W125W126W127W128 = Can12v10Items[33].GCZ;
                log.W129W130W131W132 = Can12v10Items[34].GCZ;
                log.W133W134W135W136 = Can12v10Items[35].GCZ;
                log.W137W138W139W140 = Can12v10Items[36].GCZ;
                log.W141W142W143W144 = Can12v10Items[37].GCZ;
                log.W145W146W147W148 = Can12v10Items[38].GCZ;
                log.W149W150W151W152 = Can12v10Items[39].GCZ;
                log.W153 = Can12v10Items[40].GCZ;







                log.Time = DateTime.Now;
                _canlog7v10Service.SaveAsync(log);
            }
            else if (zldhysz == "APID_00F0")//标定参数
            {
                Can8v10Items = _can8v10Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX2V10"));//Can8v5 遥测查询包2 C8
                //获取实时显示CA
                var can8v10Item = Can8v10Items.Last();


                if (binDataString.Length < (can8v10Item.bitsLength + can8v10Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can8v10Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                _can8v10Service.Update(Can8v10Items);
                //存储历史LOG记录

                Canlog5v10Entity log = new();

                log.APID_00F0 = $"F0";

                log.DhDl = Can8v10Items[1].GCZ;
                log.W0W1 = Can8v10Items[2].GCZ;
                log.W2W3 = Can8v10Items[3].GCZ;
                log.W4W5 = Can8v10Items[4].GCZ;
                log.W6W7 = Can8v10Items[5].GCZ;
                log.W8W9 = Can8v10Items[6].GCZ;
                log.W10W11 = Can8v10Items[7].GCZ;
                log.W12W13 = Can8v10Items[8].GCZ;
                log.W14W15 = Can8v10Items[9].GCZ;
                log.W16 = Can8v10Items[10].GCZ;
                log.W17W18 = Can8v10Items[11].GCZ;
                log.W19 = Can8v10Items[12].GCZ;
                log.W20_b7654 = Can8v10Items[13].GCZ;
                log.W20_b3 = Can8v10Items[14].GCZ;
                log.W20_b2 = Can8v10Items[15].GCZ;
                log.W20_b10 = Can8v10Items[16].GCZ;
                log.W21 = Can8v10Items[17].GCZ;
                log.W22W23 = Can8v10Items[18].GCZ;
                log.W24W25 = Can8v10Items[19].GCZ;
                log.W26W27 = Can8v10Items[20].GCZ;
                log.W28W29 = Can8v10Items[21].GCZ;
                log.W30W31 = Can8v10Items[22].GCZ;
                log.W32W33 = Can8v10Items[23].GCZ;
                log.W34W35 = Can8v10Items[24].GCZ;
                log.W36W37 = Can8v10Items[25].GCZ;
                log.W38W39W40 = Can8v10Items[26].GCZ;
                log.W41W42 = Can8v10Items[27].GCZ;
                log.W43 = Can8v10Items[28].GCZ;
                log.W44W45W46 = Can8v10Items[29].GCZ;
                log.W47W48 = Can8v10Items[30].GCZ;
                log.W49 = Can8v10Items[31].GCZ;
                log.W50W51W52 = Can8v10Items[32].GCZ;
                log.W53W54 = Can8v10Items[33].GCZ;
                log.W55 = Can8v10Items[34].GCZ;
                log.W56W57W58 = Can8v10Items[35].GCZ;
                log.W59W60 = Can8v10Items[36].GCZ;
                log.W61 = Can8v10Items[37].GCZ;
                log.W62W63W64 = Can8v10Items[38].GCZ;
                log.W65W66 = Can8v10Items[39].GCZ;
                log.W67 = Can8v10Items[40].GCZ;
                log.W68W69W70 = Can8v10Items[41].GCZ;
                log.W71W72 = Can8v10Items[42].GCZ;
                log.W73 = Can8v10Items[43].GCZ;
                log.W74W75W76 = Can8v10Items[44].GCZ;
                log.W77W78 = Can8v10Items[45].GCZ;
                log.W79 = Can8v10Items[46].GCZ;
                log.W80W81W82 = Can8v10Items[47].GCZ;
                log.W83W84 = Can8v10Items[48].GCZ;
                log.W85 = Can8v10Items[49].GCZ;
                log.W86W87 = Can8v10Items[50].GCZ;
                log.W88W89 = Can8v10Items[51].GCZ;
                log.W90W91 = Can8v10Items[52].GCZ;
                log.W92W93 = Can8v10Items[53].GCZ;
                log.W94W95 = Can8v10Items[54].GCZ;
                log.W96W97 = Can8v10Items[55].GCZ;
                log.W98W99 = Can8v10Items[56].GCZ;
                log.W100W101 = Can8v10Items[57].GCZ;
                log.W102W103 = Can8v10Items[58].GCZ;
                log.W104W105 = Can8v10Items[59].GCZ;
                log.W106W107 = Can8v10Items[60].GCZ;
                log.W108W109 = Can8v10Items[61].GCZ;
                log.W110W111 = Can8v10Items[62].GCZ;
                log.W112W113 = Can8v10Items[63].GCZ;
                log.W114W115 = Can8v10Items[64].GCZ;
                log.W116W117 = Can8v10Items[65].GCZ;
                log.W118W119 = Can8v10Items[66].GCZ;
                log.W120W121 = Can8v10Items[67].GCZ;
                log.W122W123 = Can8v10Items[68].GCZ;
                log.SUM = Can8v10Items[69].GCZ;







                log.Time = DateTime.Now;
                _canlog5v10Service.SaveAsync(log);
            }
            else if (zldhysz == "APID_00FF")//遥测FF
            {
                Can1v10Items = _can1v10Service.GetAll(new PetaPoco.Sql("select * from CANAPIDQ10"));//Can1v8 常规遥测1(快帧) C0
                //获取实时显示C0 
                var can1v10Item = Can1v10Items.Last();

                if (binDataString.Length < (can1v10Item.bitsLength + can1v10Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can1v10Items)
                {

                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                _can1v10Service.Update(Can1v10Items);

                //存储历史LOG记录

                Canlog1v10Entity log = new();

                log.APID_00FF = $"FF";
                log.DhDl = Can1v10Items[1].GCZ;
                log.W0 = Can1v10Items[2].GCZ;
                log.W1 = Can1v10Items[3].GCZ;
                log.W2_b7654 = Can1v10Items[4].GCZ;
                log.W2_b3210 = Can1v10Items[5].GCZ;
                log.W3 = Can1v10Items[6].GCZ;
                log.W4 = Can1v10Items[7].GCZ;
                log.W5W6 = Can1v10Items[8].GCZ;
                log.W7W8 = Can1v10Items[9].GCZ;
                log.W9W10 = Can1v10Items[10].GCZ;
                log.W11W12 = Can1v10Items[11].GCZ;
                log.W13W14 = Can1v10Items[12].GCZ;
                log.W15W16 = Can1v10Items[13].GCZ;
                log.W17W18 = Can1v10Items[14].GCZ;
                log.W19W20 = Can1v10Items[15].GCZ;
                log.W21 = Can1v10Items[16].GCZ;
                log.W22 = Can1v10Items[17].GCZ;
                log.W23 = Can1v10Items[18].GCZ;
                log.W24 = Can1v10Items[19].GCZ;
                log.W25 = Can1v10Items[20].GCZ;
                log.W26 = Can1v10Items[21].GCZ;
                log.W27_b7654 = Can1v10Items[22].GCZ;
                log.W27_b3210 = Can1v10Items[23].GCZ;
                log.W28_b7654 = Can1v10Items[24].GCZ;
                log.W28_b3210 = Can1v10Items[25].GCZ;
                log.W29_b7 = Can1v10Items[26].GCZ;
                log.W29_b6543 = Can1v10Items[27].GCZ;
                log.W29_b210 = Can1v10Items[28].GCZ;
                log.W30 = Can1v10Items[29].GCZ;
                log.W31_b7 = Can1v10Items[30].GCZ;
                log.W31_b6 = Can1v10Items[31].GCZ;
                log.W31_b5 = Can1v10Items[32].GCZ;
                log.W31_b4 = Can1v10Items[33].GCZ;
                log.W31_b3 = Can1v10Items[34].GCZ;
                log.W31_b2 = Can1v10Items[35].GCZ;
                log.W31_b1 = Can1v10Items[36].GCZ;
                log.W31_b0 = Can1v10Items[37].GCZ;
                log.W32_b76 = Can1v10Items[38].GCZ;
                log.W32_b54 = Can1v10Items[39].GCZ;
                log.W32_b32 = Can1v10Items[40].GCZ;
                log.W32_b10 = Can1v10Items[41].GCZ;
                log.W33W34W35 = Can1v10Items[42].GCZ;
                log.W36 = Can1v10Items[43].GCZ;
                log.W37_b7 = Can1v10Items[44].GCZ;
                log.W37_b6 = Can1v10Items[45].GCZ;
                log.W37_b5 = Can1v10Items[46].GCZ;
                log.W37_b43 = Can1v10Items[47].GCZ;
                log.W37_b210 = Can1v10Items[48].GCZ;
                log.W38_b7 = Can1v10Items[49].GCZ;
                log.W38_b6 = Can1v10Items[50].GCZ;
                log.W38_b5 = Can1v10Items[51].GCZ;
                log.W38_b4 = Can1v10Items[52].GCZ;
                log.W38_b3 = Can1v10Items[53].GCZ;
                log.W38_b2 = Can1v10Items[54].GCZ;
                log.W38_b1 = Can1v10Items[55].GCZ;
                log.W38_b0 = Can1v10Items[56].GCZ;
                log.W39_b7 = Can1v10Items[57].GCZ;
                log.W39_b6 = Can1v10Items[58].GCZ;
                log.W39_b5 = Can1v10Items[59].GCZ;
                log.W39_b4 = Can1v10Items[60].GCZ;
                log.W39_b3 = Can1v10Items[61].GCZ;
                log.W39_b2 = Can1v10Items[62].GCZ;
                log.W39_b1 = Can1v10Items[63].GCZ;
                log.W39_b0 = Can1v10Items[64].GCZ;
                log.W40_b7 = Can1v10Items[65].GCZ;
                log.W40_b6 = Can1v10Items[66].GCZ;
                log.W40_b5 = Can1v10Items[67].GCZ;
                log.W40_b4 = Can1v10Items[68].GCZ;
                log.W40_b3 = Can1v10Items[69].GCZ;
                log.W40_b2 = Can1v10Items[70].GCZ;
                log.W40_b1 = Can1v10Items[71].GCZ;
                log.W40_b0 = Can1v10Items[72].GCZ;
                log.W41_b76 = Can1v10Items[73].GCZ;
                log.W41_b54 = Can1v10Items[74].GCZ;
                log.W41_b3 = Can1v10Items[75].GCZ;
                log.W41_b2 = Can1v10Items[76].GCZ;
                log.W41_b1 = Can1v10Items[77].GCZ;
                log.W41_b0 = Can1v10Items[78].GCZ;
                log.W42_b7 = Can1v10Items[79].GCZ;
                log.W42_b6 = Can1v10Items[80].GCZ;
                log.W42_b5 = Can1v10Items[81].GCZ;
                log.W42_b4 = Can1v10Items[82].GCZ;
                log.W42_b3 = Can1v10Items[83].GCZ;
                log.W42_b2 = Can1v10Items[84].GCZ;
                log.W42_b1 = Can1v10Items[85].GCZ;
                log.W42_b0 = Can1v10Items[86].GCZ;
                log.W43_b7 = Can1v10Items[87].GCZ;
                log.W43_b6 = Can1v10Items[88].GCZ;
                log.W43_b5 = Can1v10Items[89].GCZ;
                log.W43_b4 = Can1v10Items[90].GCZ;
                log.W43_b3 = Can1v10Items[91].GCZ;
                log.W43_b2 = Can1v10Items[92].GCZ;
                log.W43_b1 = Can1v10Items[93].GCZ;
                log.W43_b0 = Can1v10Items[94].GCZ;
                log.W44W45 = Can1v10Items[95].GCZ;
                log.W46W47 = Can1v10Items[96].GCZ;
                log.W48W49 = Can1v10Items[97].GCZ;
                log.W50W51 = Can1v10Items[98].GCZ;
                log.W52W53 = Can1v10Items[99].GCZ;
                log.W54W55 = Can1v10Items[100].GCZ;
                log.W56W57 = Can1v10Items[101].GCZ;
                log.W58 = Can1v10Items[102].GCZ;
                log.W59_b7 = Can1v10Items[103].GCZ;
                log.W59_b6 = Can1v10Items[104].GCZ;
                log.W59_b5 = Can1v10Items[105].GCZ;
                log.W59_b4 = Can1v10Items[106].GCZ;
                log.W59_b3210 = Can1v10Items[107].GCZ;
                log.W60 = Can1v10Items[108].GCZ;
                log.SUM = Can1v10Items[109].GCZ;
                log.APID_00FFDEC = Can1v10Items[0].YSZ10;
                log.DhDlDEC = Can1v10Items[1].YSZ10;
                log.W0DEC = Can1v10Items[2].YSZ10;
                log.W1DEC = Can1v10Items[3].YSZ10;
                log.W2_b7654DEC = Can1v10Items[4].YSZ10;
                log.W2_b3210DEC = Can1v10Items[5].YSZ10;
                log.W3DEC = Can1v10Items[6].YSZ10;
                log.W4DEC = Can1v10Items[7].YSZ10;
                log.W5W6DEC = Can1v10Items[8].YSZ10;
                log.W7W8DEC = Can1v10Items[9].YSZ10;
                log.W9W10DEC = Can1v10Items[10].YSZ10;
                log.W11W12DEC = Can1v10Items[11].YSZ10;
                log.W13W14DEC = Can1v10Items[12].YSZ10;
                log.W15W16DEC = Can1v10Items[13].YSZ10;
                log.W17W18DEC = Can1v10Items[14].YSZ10;
                log.W19W20DEC = Can1v10Items[15].YSZ10;
                log.W21DEC = Can1v10Items[16].YSZ10;
                log.W22DEC = Can1v10Items[17].YSZ10;
                log.W23DEC = Can1v10Items[18].YSZ10;
                log.W24DEC = Can1v10Items[19].YSZ10;
                log.W25DEC = Can1v10Items[20].YSZ10;
                log.W26DEC = Can1v10Items[21].YSZ10;
                log.W27_b7654DEC = Can1v10Items[22].YSZ10;
                log.W27_b3210DEC = Can1v10Items[23].YSZ10;
                log.W28_b7654DEC = Can1v10Items[24].YSZ10;
                log.W28_b3210DEC = Can1v10Items[25].YSZ10;
                log.W29_b7DEC = Can1v10Items[26].YSZ10;
                log.W29_b6543DEC = Can1v10Items[27].YSZ10;
                log.W29_b210DEC = Can1v10Items[28].YSZ10;
                log.W30DEC = Can1v10Items[29].YSZ10;
                log.W31_b7DEC = Can1v10Items[30].YSZ10;
                log.W31_b6DEC = Can1v10Items[31].YSZ10;
                log.W31_b5DEC = Can1v10Items[32].YSZ10;
                log.W31_b4DEC = Can1v10Items[33].YSZ10;
                log.W31_b3DEC = Can1v10Items[34].YSZ10;
                log.W31_b2DEC = Can1v10Items[35].YSZ10;
                log.W31_b1DEC = Can1v10Items[36].YSZ10;
                log.W31_b0DEC = Can1v10Items[37].YSZ10;
                log.W32_b76DEC = Can1v10Items[38].YSZ10;
                log.W32_b54DEC = Can1v10Items[39].YSZ10;
                log.W32_b32DEC = Can1v10Items[40].YSZ10;
                log.W32_b10DEC = Can1v10Items[41].YSZ10;
                log.W33W34W35DEC = Can1v10Items[42].YSZ10;
                log.W36DEC = Can1v10Items[43].YSZ10;
                log.W37_b7DEC = Can1v10Items[44].YSZ10;
                log.W37_b6DEC = Can1v10Items[45].YSZ10;
                log.W37_b5DEC = Can1v10Items[46].YSZ10;
                log.W37_b43DEC = Can1v10Items[47].YSZ10;
                log.W37_b210DEC = Can1v10Items[48].YSZ10;
                log.W38_b7DEC = Can1v10Items[49].YSZ10;
                log.W38_b6DEC = Can1v10Items[50].YSZ10;
                log.W38_b5DEC = Can1v10Items[51].YSZ10;
                log.W38_b4DEC = Can1v10Items[52].YSZ10;
                log.W38_b3DEC = Can1v10Items[53].YSZ10;
                log.W38_b2DEC = Can1v10Items[54].YSZ10;
                log.W38_b1DEC = Can1v10Items[55].YSZ10;
                log.W38_b0DEC = Can1v10Items[56].YSZ10;
                log.W39_b7DEC = Can1v10Items[57].YSZ10;
                log.W39_b6DEC = Can1v10Items[58].YSZ10;
                log.W39_b5DEC = Can1v10Items[59].YSZ10;
                log.W39_b4DEC = Can1v10Items[60].YSZ10;
                log.W39_b3DEC = Can1v10Items[61].YSZ10;
                log.W39_b2DEC = Can1v10Items[62].YSZ10;
                log.W39_b1DEC = Can1v10Items[63].YSZ10;
                log.W39_b0DEC = Can1v10Items[64].YSZ10;
                log.W40_b7DEC = Can1v10Items[65].YSZ10;
                log.W40_b6DEC = Can1v10Items[66].YSZ10;
                log.W40_b5DEC = Can1v10Items[67].YSZ10;
                log.W40_b4DEC = Can1v10Items[68].YSZ10;
                log.W40_b3DEC = Can1v10Items[69].YSZ10;
                log.W40_b2DEC = Can1v10Items[70].YSZ10;
                log.W40_b1DEC = Can1v10Items[71].YSZ10;
                log.W40_b0DEC = Can1v10Items[72].YSZ10;
                log.W41_b76DEC = Can1v10Items[73].YSZ10;
                log.W41_b54DEC = Can1v10Items[74].YSZ10;
                log.W41_b3DEC = Can1v10Items[75].YSZ10;
                log.W41_b2DEC = Can1v10Items[76].YSZ10;
                log.W41_b1DEC = Can1v10Items[77].YSZ10;
                log.W41_b0DEC = Can1v10Items[78].YSZ10;
                log.W42_b7DEC = Can1v10Items[79].YSZ10;
                log.W42_b6DEC = Can1v10Items[80].YSZ10;
                log.W42_b5DEC = Can1v10Items[81].YSZ10;
                log.W42_b4DEC = Can1v10Items[82].YSZ10;
                log.W42_b3DEC = Can1v10Items[83].YSZ10;
                log.W42_b2DEC = Can1v10Items[84].YSZ10;
                log.W42_b1DEC = Can1v10Items[85].YSZ10;
                log.W42_b0DEC = Can1v10Items[86].YSZ10;
                log.W43_b7DEC = Can1v10Items[87].YSZ10;
                log.W43_b6DEC = Can1v10Items[88].YSZ10;
                log.W43_b5DEC = Can1v10Items[89].YSZ10;
                log.W43_b4DEC = Can1v10Items[90].YSZ10;
                log.W43_b3DEC = Can1v10Items[91].YSZ10;
                log.W43_b2DEC = Can1v10Items[92].YSZ10;
                log.W43_b1DEC = Can1v10Items[93].YSZ10;
                log.W43_b0DEC = Can1v10Items[94].YSZ10;
                log.W44W45DEC = Can1v10Items[95].YSZ10;
                log.W46W47DEC = Can1v10Items[96].YSZ10;
                log.W48W49DEC = Can1v10Items[97].YSZ10;
                log.W50W51DEC = Can1v10Items[98].YSZ10;
                log.W52W53DEC = Can1v10Items[99].YSZ10;
                log.W54W55DEC = Can1v10Items[100].YSZ10;
                log.W56W57DEC = Can1v10Items[101].YSZ10;
                log.W58DEC = Can1v10Items[102].YSZ10;
                log.W59_b7DEC = Can1v10Items[103].YSZ10;
                log.W59_b6DEC = Can1v10Items[104].YSZ10;
                log.W59_b5DEC = Can1v10Items[105].YSZ10;
                log.W59_b4DEC = Can1v10Items[106].YSZ10;
                log.W59_b3210DEC = Can1v10Items[107].YSZ10;
                log.W60DEC = Can1v10Items[108].YSZ10;
                log.SUMDEC = Can1v10Items[109].YSZ10;



                log.Time = DateTime.Now;
                _canlog1v10Service.SaveAsync(log);
            }

        }

        else if (fsid == "9")//C1 工作APIID 巡检包 C1
        {

            //Can9v1Items = _can9v1Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX3"));//Can9v1 遥测查询包3 C9
            apidysz = me2.Substring(16, 2); //用来区分数据包返回值属于APID 单帧

            if (apidysz == "C0" || apidysz == "C3" || apidysz == "C4" || apidysz == "C7" || apidysz == "C8" || apidysz == "C9" || apidysz == "CA" || apidysz == "CC")
            {
                if (apidysz == "C0")
                {

                    Can1v9Items = _can1v9Service.GetAll(new PetaPoco.Sql("select * from CANAPIDQ9"));//Can1v9 常规遥测1(快帧) C0
                                                                                                     //获取实时显示C0 
                    var can1v9Item = Can1v9Items.Last();



                    if (binDataString.Length < (can1v9Item.bitsLength + can1v9Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can1v9Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        var a2 = "";//判断符号位
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                    _can1v9Service.Update(Can1v9Items);
                    //存储历史LOG记录

                    Canlog1v9Entity log = new();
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
                    log.TMT019 = Can1v9Items[41].GCZ;
                    log.TMT018 = Can1v9Items[42].GCZ;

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
                    log.TMT019DEC = Can1v9Items[41].YSZ10;
                    log.TMT018DEC = Can1v9Items[42].YSZ10;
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
                    Can2v9Items = _can2v9Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX1V9"));//Can2v5 遥测查询包1 C3
                                                                                                       //获取实时显示C3 
                    var can2v9Item = Can2v9Items.Last();

                    if (binDataString.Length < (can2v9Item.bitsLength + can2v9Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can2v9Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        var a2 = "";//判断符号位
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                    log.TMT0000 = Can2v9Items[23].GCZ;

                    log.Time = DateTime.Now;
                    _canlog4v9Service.SaveAsync(log);
                }
                else if (apidysz == "C4")
                {
                    Can6v9Items = _can6v9Service.GetAll(new PetaPoco.Sql("select * from CANAPIDS9"));//Can6v5 常规遥测2(慢帧) C4
                                                                                                     //获取实时显示C4 
                    var can6v9Item = Can6v9Items.Last();

                    if (binDataString.Length < (can6v9Item.bitsLength + can6v9Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can6v9Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        var a2 = "";//判断符号位
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                    log.TMT132 = Can6v9Items[13].GCZ;
                    log.TMT108 = Can6v9Items[14].GCZ;
                    log.TMT109 = Can6v9Items[15].GCZ;
                    log.TMT110_b7 = Can6v9Items[16].GCZ;
                    log.TMT110_b6 = Can6v9Items[17].GCZ;
                    log.TMT110_b5 = Can6v9Items[18].GCZ;
                    log.TMT110_b4 = Can6v9Items[19].GCZ;
                    log.TMT110_b3 = Can6v9Items[20].GCZ;
                    log.TMT110_b2 = Can6v9Items[21].GCZ;
                    log.TMT110_b1 = Can6v9Items[22].GCZ;
                    log.TMT110_b0 = Can6v9Items[23].GCZ;
                    log.TMT111_b7 = Can6v9Items[24].GCZ;
                    log.TMT111_b6 = Can6v9Items[25].GCZ;
                    log.TMT111_b5 = Can6v9Items[26].GCZ;
                    log.TMT111_b4 = Can6v9Items[27].GCZ;
                    log.TMT111_b3 = Can6v9Items[28].GCZ;
                    log.TMT111_b2 = Can6v9Items[29].GCZ;
                    log.TMT111_b1 = Can6v9Items[30].GCZ;
                    log.TMT111_b0 = Can6v9Items[31].GCZ;
                    log.TMT112_b7 = Can6v9Items[32].GCZ;
                    log.TMT112_b6 = Can6v9Items[33].GCZ;
                    log.TMT112_b5 = Can6v9Items[34].GCZ;
                    log.TMT112_b4 = Can6v9Items[35].GCZ;
                    log.TMT112_b3 = Can6v9Items[36].GCZ;
                    log.TMT112_b2 = Can6v9Items[37].GCZ;
                    log.TMT112_b1 = Can6v9Items[38].GCZ;
                    log.TMT112_b0 = Can6v9Items[39].GCZ;
                    log.TMT113_b7 = Can6v9Items[40].GCZ;
                    log.TMT113_b6 = Can6v9Items[41].GCZ;
                    log.TMT113_b5 = Can6v9Items[42].GCZ;
                    log.TMT113_b4 = Can6v9Items[43].GCZ;
                    log.TMT113_b3 = Can6v9Items[44].GCZ;
                    log.TMT113_b2 = Can6v9Items[45].GCZ;
                    log.TMT113_b1 = Can6v9Items[46].GCZ;
                    log.TMT113_b0 = Can6v9Items[47].GCZ;
                    log.TMT114 = Can6v9Items[48].GCZ;
                    log.TMT115 = Can6v9Items[49].GCZ;
                    log.TMT116_b7 = Can6v9Items[50].GCZ;
                    log.TMT116_b6 = Can6v9Items[51].GCZ;
                    log.TMT116_b5 = Can6v9Items[52].GCZ;
                    log.TMT116_b4 = Can6v9Items[53].GCZ;
                    log.TMT116_b3 = Can6v9Items[54].GCZ;
                    log.TMT116_b2 = Can6v9Items[55].GCZ;
                    log.TMT116_b1 = Can6v9Items[56].GCZ;
                    log.TMT116_b0 = Can6v9Items[57].GCZ;
                    log.TMT117 = Can6v9Items[58].GCZ;
                    log.TMT118 = Can6v9Items[59].GCZ;
                    log.TMT119_b7 = Can6v9Items[60].GCZ;
                    log.TMT119_b6 = Can6v9Items[61].GCZ;
                    log.TMT119_b5 = Can6v9Items[62].GCZ;
                    log.TMT119_b4 = Can6v9Items[63].GCZ;
                    log.TMT119_b3 = Can6v9Items[64].GCZ;
                    log.TMT119_b2 = Can6v9Items[65].GCZ;
                    log.TMT119_b1 = Can6v9Items[66].GCZ;
                    log.TMT119_b0 = Can6v9Items[67].GCZ;
                    log.TMT120 = Can6v9Items[68].GCZ;
                    log.TMT121 = Can6v9Items[69].GCZ;
                    log.TMT122_b7b6b5 = Can6v9Items[70].GCZ;
                    log.TMT122_b4 = Can6v9Items[71].GCZ;
                    log.TMT122_b3 = Can6v9Items[72].GCZ;
                    log.TMT122_b2 = Can6v9Items[73].GCZ;
                    log.TMT122_b1 = Can6v9Items[74].GCZ;
                    log.TMT122_b0 = Can6v9Items[75].GCZ;
                    log.TMT123_b7 = Can6v9Items[76].GCZ;
                    log.TMT123_b6 = Can6v9Items[77].GCZ;
                    log.TMT123_b5 = Can6v9Items[78].GCZ;
                    log.TMT123_b4 = Can6v9Items[79].GCZ;
                    log.TMT123_b3 = Can6v9Items[80].GCZ;
                    log.TMT123_b2 = Can6v9Items[81].GCZ;
                    log.TMT123_b1 = Can6v9Items[82].GCZ;
                    log.TMT123_b0 = Can6v9Items[83].GCZ;
                    log.TMT124 = Can6v9Items[84].GCZ;
                    log.TMT125 = Can6v9Items[85].GCZ;
                    log.TMT126 = Can6v9Items[86].GCZ;
                    log.TMT127 = Can6v9Items[87].GCZ;
                    log.TMT129 = Can6v9Items[88].GCZ;
                    log.TMT130 = Can6v9Items[89].GCZ;
                    log.TMT128 = Can6v9Items[90].GCZ;
                    log.TMT133 = Can6v9Items[91].GCZ;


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
                    log.TMT132DEC = Can6v9Items[13].YSZ10;
                    log.TMT108DEC = Can6v9Items[14].YSZ10;
                    log.TMT109DEC = Can6v9Items[15].YSZ10;
                    log.TMT110_b7DEC = Can6v9Items[16].YSZ10;
                    log.TMT110_b6DEC = Can6v9Items[17].YSZ10;
                    log.TMT110_b5DEC = Can6v9Items[18].YSZ10;
                    log.TMT110_b4DEC = Can6v9Items[19].YSZ10;
                    log.TMT110_b3DEC = Can6v9Items[20].YSZ10;
                    log.TMT110_b2DEC = Can6v9Items[21].YSZ10;
                    log.TMT110_b1DEC = Can6v9Items[22].YSZ10;
                    log.TMT110_b0DEC = Can6v9Items[23].YSZ10;
                    log.TMT111_b7DEC = Can6v9Items[24].YSZ10;
                    log.TMT111_b6DEC = Can6v9Items[25].YSZ10;
                    log.TMT111_b5DEC = Can6v9Items[26].YSZ10;
                    log.TMT111_b4DEC = Can6v9Items[27].YSZ10;
                    log.TMT111_b3DEC = Can6v9Items[28].YSZ10;
                    log.TMT111_b2DEC = Can6v9Items[29].YSZ10;
                    log.TMT111_b1DEC = Can6v9Items[30].YSZ10;
                    log.TMT111_b0DEC = Can6v9Items[31].YSZ10;
                    log.TMT112_b7DEC = Can6v9Items[32].YSZ10;
                    log.TMT112_b6DEC = Can6v9Items[33].YSZ10;
                    log.TMT112_b5DEC = Can6v9Items[34].YSZ10;
                    log.TMT112_b4DEC = Can6v9Items[35].YSZ10;
                    log.TMT112_b3DEC = Can6v9Items[36].YSZ10;
                    log.TMT112_b2DEC = Can6v9Items[37].YSZ10;
                    log.TMT112_b1DEC = Can6v9Items[38].YSZ10;
                    log.TMT112_b0DEC = Can6v9Items[39].YSZ10;
                    log.TMT113_b7DEC = Can6v9Items[40].YSZ10;
                    log.TMT113_b6DEC = Can6v9Items[41].YSZ10;
                    log.TMT113_b5DEC = Can6v9Items[42].YSZ10;
                    log.TMT113_b4DEC = Can6v9Items[43].YSZ10;
                    log.TMT113_b3DEC = Can6v9Items[44].YSZ10;
                    log.TMT113_b2DEC = Can6v9Items[45].YSZ10;
                    log.TMT113_b1DEC = Can6v9Items[46].YSZ10;
                    log.TMT113_b0DEC = Can6v9Items[47].YSZ10;
                    log.TMT114DEC = Can6v9Items[48].YSZ10;
                    log.TMT115DEC = Can6v9Items[49].YSZ10;
                    log.TMT116_b7DEC = Can6v9Items[50].YSZ10;
                    log.TMT116_b6DEC = Can6v9Items[51].YSZ10;
                    log.TMT116_b5DEC = Can6v9Items[52].YSZ10;
                    log.TMT116_b4DEC = Can6v9Items[53].YSZ10;
                    log.TMT116_b3DEC = Can6v9Items[54].YSZ10;
                    log.TMT116_b2DEC = Can6v9Items[55].YSZ10;
                    log.TMT116_b1DEC = Can6v9Items[56].YSZ10;
                    log.TMT116_b0DEC = Can6v9Items[57].YSZ10;
                    log.TMT117DEC = Can6v9Items[58].YSZ10;
                    log.TMT118DEC = Can6v9Items[59].YSZ10;
                    log.TMT119_b7DEC = Can6v9Items[60].YSZ10;
                    log.TMT119_b6DEC = Can6v9Items[61].YSZ10;
                    log.TMT119_b5DEC = Can6v9Items[62].YSZ10;
                    log.TMT119_b4DEC = Can6v9Items[63].YSZ10;
                    log.TMT119_b3DEC = Can6v9Items[64].YSZ10;
                    log.TMT119_b2DEC = Can6v9Items[65].YSZ10;
                    log.TMT119_b1DEC = Can6v9Items[66].YSZ10;
                    log.TMT119_b0DEC = Can6v9Items[67].YSZ10;
                    log.TMT120DEC = Can6v9Items[68].YSZ10;
                    log.TMT121DEC = Can6v9Items[69].YSZ10;
                    log.TMT122_b7b6b5DEC = Can6v9Items[70].YSZ10;
                    log.TMT122_b4DEC = Can6v9Items[71].YSZ10;
                    log.TMT122_b3DEC = Can6v9Items[72].YSZ10;
                    log.TMT122_b2DEC = Can6v9Items[73].YSZ10;
                    log.TMT122_b1DEC = Can6v9Items[74].YSZ10;
                    log.TMT122_b0DEC = Can6v9Items[75].YSZ10;
                    log.TMT123_b7DEC = Can6v9Items[76].YSZ10;
                    log.TMT123_b6DEC = Can6v9Items[77].YSZ10;
                    log.TMT123_b5DEC = Can6v9Items[78].YSZ10;
                    log.TMT123_b4DEC = Can6v9Items[79].YSZ10;
                    log.TMT123_b3DEC = Can6v9Items[80].YSZ10;
                    log.TMT123_b2DEC = Can6v9Items[81].YSZ10;
                    log.TMT123_b1DEC = Can6v9Items[82].YSZ10;
                    log.TMT123_b0DEC = Can6v9Items[83].YSZ10;
                    log.TMT124DEC = Can6v9Items[84].YSZ10;
                    log.TMT125DEC = Can6v9Items[85].YSZ10;
                    log.TMT126DEC = Can6v9Items[86].YSZ10;
                    log.TMT127DEC = Can6v9Items[87].YSZ10;
                    log.TMT129DEC = Can6v9Items[88].YSZ10;
                    log.TMT130DEC = Can6v9Items[89].YSZ10;
                    log.TMT128DEC = Can6v9Items[90].YSZ10;
                    log.TMT133DEC = Can6v9Items[91].YSZ10;


                    log.Time = DateTime.Now;
                    _canlog2v9Service.SaveAsync(log);
                }
                else if (apidysz == "C7")
                {
                    Can7v9Items = _can7v9Service.GetAll(new PetaPoco.Sql("select * from CANAPIDPQ9"));//Can7v5 解析遥测包 C7
                                                                                                      //获取实时显示C7
                    var can7v9Item = Can7v9Items.Last();

                    if (binDataString.Length < (can7v9Item.bitsLength + can7v9Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can7v9Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        var a2 = "";//判断符号位
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                    log.TMT019 = Can7v9Items[8].GCZ;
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
                    log.TMT023_b7 = Can7v9Items[53].GCZ;
                    log.TMT023_b6 = Can7v9Items[54].GCZ;
                    log.TMT023_b5 = Can7v9Items[55].GCZ;
                    log.TMT023_b4 = Can7v9Items[56].GCZ;
                    log.TMT023_b3 = Can7v9Items[57].GCZ;
                    log.TMT023_b2 = Can7v9Items[58].GCZ;
                    log.TMT023_b1 = Can7v9Items[59].GCZ;
                    log.TMT023_b0 = Can7v9Items[60].GCZ;
                    log.TMT024 = Can7v9Items[61].GCZ;
                    log.TMT0000 = Can7v9Items[62].GCZ;





                    log.Time = DateTime.Now;
                    _canlog3v9Service.SaveAsync(log);
                }
                else if (apidysz == "C8")
                {
                    Can8v9Items = _can8v9Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX2V9"));//Can8v5 遥测查询包2 C8
                                                                                                       //获取实时显示C8
                    var can8v9Item = Can8v9Items.Last();

                    if (binDataString.Length < (can8v9Item.bitsLength + can8v9Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can8v9Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        var a2 = "";//判断符号位
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                    log.TMT399 = Can8v9Items[9].GCZ;
                    log.TMT398 = Can8v9Items[10].GCZ;
                    log.TMT504 = Can8v9Items[11].GCZ;
                    log.TMT505 = Can8v9Items[12].GCZ;
                    log.TMT506 = Can8v9Items[13].GCZ;
                    log.TMT507 = Can8v9Items[14].GCZ;
                    log.TMT508 = Can8v9Items[15].GCZ;
                    log.TMT509 = Can8v9Items[16].GCZ;
                    log.TMT510 = Can8v9Items[17].GCZ;
                    log.TMT511 = Can8v9Items[18].GCZ;
                    log.TMT512 = Can8v9Items[19].GCZ;
                    log.TMT513 = Can8v9Items[20].GCZ;
                    log.TMT514 = Can8v9Items[21].GCZ;
                    log.TMT515 = Can8v9Items[22].GCZ;
                    log.TMT516 = Can8v9Items[23].GCZ;
                    log.TMT517 = Can8v9Items[24].GCZ;
                    log.TMT518 = Can8v9Items[25].GCZ;
                    log.TMT519 = Can8v9Items[26].GCZ;
                    log.TMT520 = Can8v9Items[27].GCZ;
                    log.TMT521 = Can8v9Items[28].GCZ;
                    log.TMT522 = Can8v9Items[29].GCZ;
                    log.TMT523 = Can8v9Items[30].GCZ;
                    log.TMT524 = Can8v9Items[31].GCZ;
                    log.TMT525 = Can8v9Items[32].GCZ;
                    log.TMT526 = Can8v9Items[33].GCZ;
                    log.TMT527 = Can8v9Items[34].GCZ;
                    log.TMT528 = Can8v9Items[35].GCZ;
                    log.TMT529 = Can8v9Items[36].GCZ;
                    log.TMT557 = Can8v9Items[64].GCZ;
                    log.TMT558 = Can8v9Items[65].GCZ;
                    log.TMT559 = Can8v9Items[66].GCZ;
                    log.TMT560 = Can8v9Items[67].GCZ;
                    log.TMT561 = Can8v9Items[68].GCZ;
                    log.TMT562 = Can8v9Items[69].GCZ;
                    log.TMT563 = Can8v9Items[70].GCZ;
                    log.TMT564 = Can8v9Items[71].GCZ;
                    log.TMT565 = Can8v9Items[72].GCZ;
                    log.TMT566 = Can8v9Items[73].GCZ;
                    log.TMT567 = Can8v9Items[74].GCZ;
                    log.TMT568 = Can8v9Items[75].GCZ;
                    log.TMT569 = Can8v9Items[76].GCZ;
                    log.TMT570 = Can8v9Items[77].GCZ;
                    log.TMT571 = Can8v9Items[78].GCZ;
                    log.TMT572 = Can8v9Items[79].GCZ;
                    log.TMT573 = Can8v9Items[80].GCZ;
                    log.TMT574 = Can8v9Items[81].GCZ;
                    log.TMT575 = Can8v9Items[82].GCZ;
                    log.TMT576 = Can8v9Items[83].GCZ;
                    log.TMT577 = Can8v9Items[84].GCZ;
                    log.TMT578 = Can8v9Items[85].GCZ;
                    log.TMT579 = Can8v9Items[86].GCZ;
                    log.TMT580 = Can8v9Items[87].GCZ;
                    log.TMT581 = Can8v9Items[88].GCZ;
                    log.TMT582 = Can8v9Items[89].GCZ;
                    log.TMT583 = Can8v9Items[90].GCZ;
                    log.TMT584 = Can8v9Items[91].GCZ;
                    log.TMT585 = Can8v9Items[92].GCZ;
                    log.TMT586 = Can8v9Items[93].GCZ;
                    log.TMT587 = Can8v9Items[94].GCZ;
                    log.TMT588 = Can8v9Items[95].GCZ;
                    log.TMT589 = Can8v9Items[96].GCZ;
                    log.TMT590 = Can8v9Items[97].GCZ;
                    log.TMT591 = Can8v9Items[98].GCZ;
                    log.TMT592 = Can8v9Items[99].GCZ;
                    log.TMT593 = Can8v9Items[100].GCZ;
                    log.TMT594 = Can8v9Items[101].GCZ;
                    log.TMT595 = Can8v9Items[102].GCZ;
                    log.TMT596 = Can8v9Items[103].GCZ;
                    log.TMT597 = Can8v9Items[104].GCZ;
                    log.TMT598 = Can8v9Items[105].GCZ;
                    log.TMT397 = Can8v9Items[106].GCZ;
                    log.TMT396 = Can8v9Items[107].GCZ;
                    log.TMT395 = Can8v9Items[108].GCZ;
                    log.TMT604 = Can8v9Items[109].GCZ;






                    log.Time = DateTime.Now;
                    _canlog5v9Service.SaveAsync(log);
                }
                else if (apidysz == "CA")
                {
                    Can12v9Items = _can12v9Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX4V9"));//Can12v9 标定包 CA
                                                                                                         //获取实时显示CA
                    var can12v9Item = Can12v9Items.Last();

                    if (binDataString.Length < (can12v9Item.bitsLength + can12v9Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can12v9Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        var a2 = "";//判断符号位
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                else if (apidysz == "CC")
                {
                    Can13v9Items = _can13v9Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX5V9"));//Can13v9 标定包 CC
                                                                                                         //获取实时显示CC
                    var can13v9Item = Can13v9Items.Last();

                    if (binDataString.Length < (can13v9Item.bitsLength + can13v9Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can13v9Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        var a2 = "";//判断符号位
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                    _can13v9Service.Update(Can13v9Items);
                    //存储历史LOG记录

                    Canlog9v9Entity log = new();
                    log.APID_00CC = Can13v9Items[0].GCZ;
                    log.FHZLEN_00CC = Can13v9Items[1].GCZ;
                    log.TAPID_00CC = Can13v9Items[2].GCZ;
                    log.SID_00CC = Can13v9Items[3].GCZ;
                    log.CNT_00CC = Can13v9Items[4].GCZ;
                    log.LEN_00CC = Can13v9Items[5].GCZ;
                    log.TMT532 = Can13v9Items[6].GCZ;
                    log.TMT533 = Can13v9Items[7].GCZ;
                    log.TMT534 = Can13v9Items[8].GCZ;
                    log.TMT535 = Can13v9Items[9].GCZ;
                    log.TMT536 = Can13v9Items[10].GCZ;
                    log.TMT537 = Can13v9Items[11].GCZ;
                    log.TMT538 = Can13v9Items[12].GCZ;
                    log.TMT539 = Can13v9Items[13].GCZ;
                    log.TMT540 = Can13v9Items[14].GCZ;
                    log.TMT541 = Can13v9Items[15].GCZ;
                    log.TMT542 = Can13v9Items[16].GCZ;
                    log.TMT543 = Can13v9Items[17].GCZ;
                    log.TMT544 = Can13v9Items[18].GCZ;
                    log.TMT545 = Can13v9Items[19].GCZ;
                    log.TMT546 = Can13v9Items[20].GCZ;
                    log.TMT547 = Can13v9Items[21].GCZ;
                    log.TMT548 = Can13v9Items[22].GCZ;
                    log.TMT549 = Can13v9Items[23].GCZ;
                    log.TMT550 = Can13v9Items[24].GCZ;
                    log.TMT551 = Can13v9Items[25].GCZ;
                    log.TMT552 = Can13v9Items[26].GCZ;
                    log.TMT553 = Can13v9Items[27].GCZ;
                    log.TMT554 = Can13v9Items[28].GCZ;
                    log.TMT555 = Can13v9Items[29].GCZ;
                    log.TMT556 = Can13v9Items[30].GCZ;
                    log.TMT557 = Can13v9Items[31].GCZ;
                    log.TMT558 = Can13v9Items[32].GCZ;
                    log.TMT605 = Can13v9Items[33].GCZ;



                    log.Time = DateTime.Now;
                    _canlog9v9Service.SaveAsync(log);
                }

            }
            else//C1 巡检包
            {
                Can10v9Items = _can10v9Service.GetAll(new PetaPoco.Sql("select * from CANZE9"));//Can10v9 巡检包 C1
                                                                                                //获取实时显示C1
                var can10v9Item = Can10v9Items.Last();

                if (binDataString.Length < (can10v9Item.bitsLength + can10v9Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can10v9Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");

                    item.YSZ16 = ysz16;

                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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


            apidysz = me2.Substring(16, 2); //用来区分数据包返回值属于APID 单帧

            if (apidysz == "01" || apidysz == "02" || apidysz == "03" || apidysz == "04" || apidysz == "05")
            {
                if (apidysz == "01")
                {

                    Can1v7Items = _can1v7Service.GetAll(new PetaPoco.Sql("select * from CANAPIDQ7"));//Can1v7 常规遥测1(快帧) 01
                                                                                                     //获取实时显示C0 
                    var can1v7Item = Can1v7Items.Last();


                    if (binDataString.Length < (can1v7Item.bitsLength + can1v7Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can1v7Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        var a2 = "";//判断符号位
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                    _can1v7Service.Update(Can1v7Items);

                    //更新阳极点火时间
                    //_canyjdhsjlogService.Update(Can1v7Items);


                    //存储历史LOG记录

                    Canlog1v7Entity log = new();
                    log.APID_0001 = Can1v7Items[0].GCZ;
                    log.D1 = Can1v7Items[1].GCZ;
                    log.D2 = Can1v7Items[2].GCZ;
                    log.D3 = Can1v7Items[3].GCZ;
                    log.D4_1 = Can1v7Items[4].GCZ;
                    log.D4_2 = Can1v7Items[5].GCZ;
                    log.D4_3 = Can1v7Items[6].GCZ;
                    log.D4_4 = Can1v7Items[7].GCZ;
                    log.D4_5 = Can1v7Items[8].GCZ;
                    log.D4_6 = Can1v7Items[9].GCZ;
                    log.D4_7 = Can1v7Items[10].GCZ;
                    log.D4_8 = Can1v7Items[11].GCZ;
                    log.D4_9 = Can1v7Items[12].GCZ;
                    log.D4_10 = Can1v7Items[13].GCZ;
                    log.D4_11 = Can1v7Items[14].GCZ;
                    log.D4_12 = Can1v7Items[15].GCZ;
                    log.D4_13 = Can1v7Items[16].GCZ;
                    log.D4_14 = Can1v7Items[17].GCZ;
                    log.D4_15 = Can1v7Items[18].GCZ;
                    log.D4_16 = Can1v7Items[19].GCZ;
                    log.D4_17 = Can1v7Items[20].GCZ;
                    log.D4_18 = Can1v7Items[21].GCZ;
                    log.D4_19 = Can1v7Items[22].GCZ;
                    log.D4_20_b7 = Can1v7Items[23].GCZ;
                    log.D4_20_b6 = Can1v7Items[24].GCZ;
                    log.D4_20_b5 = Can1v7Items[25].GCZ;
                    log.D4_20_b4 = Can1v7Items[26].GCZ;
                    log.D4_20_b3 = Can1v7Items[27].GCZ;
                    log.D4_20_b2 = Can1v7Items[28].GCZ;
                    log.D4_20_b1 = Can1v7Items[29].GCZ;
                    log.D4_20_b0 = Can1v7Items[30].GCZ;
                    log.D4_21_b7 = Can1v7Items[31].GCZ;
                    log.D4_21_b6 = Can1v7Items[32].GCZ;
                    log.D4_21_b5 = Can1v7Items[33].GCZ;
                    log.D4_21_b4 = Can1v7Items[34].GCZ;
                    log.D4_21_b3 = Can1v7Items[35].GCZ;
                    log.D4_21_b2 = Can1v7Items[36].GCZ;
                    log.D4_21_b1 = Can1v7Items[37].GCZ;
                    log.D4_21_b0 = Can1v7Items[38].GCZ;
                    log.D4_22 = Can1v7Items[39].GCZ;
                    log.D4_23_b7 = Can1v7Items[40].GCZ;
                    log.D4_23_b6 = Can1v7Items[41].GCZ;
                    log.D4_23_b5 = Can1v7Items[42].GCZ;
                    log.D4_23_b4 = Can1v7Items[43].GCZ;
                    log.D4_23_b3 = Can1v7Items[44].GCZ;
                    log.D4_23_b2 = Can1v7Items[45].GCZ;
                    log.D4_23_b1 = Can1v7Items[46].GCZ;
                    log.D4_23_b0 = Can1v7Items[47].GCZ;
                    log.D4_24_b7 = Can1v7Items[48].GCZ;
                    log.D4_24_b6 = Can1v7Items[49].GCZ;
                    log.D4_24_b5 = Can1v7Items[50].GCZ;
                    log.D4_24_b4 = Can1v7Items[51].GCZ;
                    log.D4_24_b3 = Can1v7Items[52].GCZ;
                    log.D4_24_b2 = Can1v7Items[53].GCZ;
                    log.D4_24_b1 = Can1v7Items[54].GCZ;
                    log.D4_24_b0 = Can1v7Items[55].GCZ;
                    log.D4_25_b7 = Can1v7Items[56].GCZ;
                    log.D4_25_b6 = Can1v7Items[57].GCZ;
                    log.D4_25_b5 = Can1v7Items[58].GCZ;
                    log.D4_25_b4 = Can1v7Items[59].GCZ;
                    log.D4_25_b3 = Can1v7Items[60].GCZ;
                    log.D4_25_b2 = Can1v7Items[61].GCZ;
                    log.D4_25_b1 = Can1v7Items[62].GCZ;
                    log.D4_25_b0 = Can1v7Items[63].GCZ;
                    log.D4_26_b7 = Can1v7Items[64].GCZ;
                    log.D4_26_b6 = Can1v7Items[65].GCZ;
                    log.D4_26_b5 = Can1v7Items[66].GCZ;
                    log.D4_26_b4 = Can1v7Items[67].GCZ;
                    log.D4_26_b3b2 = Can1v7Items[68].GCZ;
                    log.D4_26_b2b1 = Can1v7Items[69].GCZ;
                    log.D4_27_b7 = Can1v7Items[70].GCZ;
                    log.D4_27_b6 = Can1v7Items[71].GCZ;
                    log.D4_27_b5 = Can1v7Items[72].GCZ;
                    log.D4_27_b4 = Can1v7Items[73].GCZ;
                    log.D4_27_b3 = Can1v7Items[74].GCZ;
                    log.D4_27_b2 = Can1v7Items[75].GCZ;
                    log.D4_27_b1 = Can1v7Items[76].GCZ;
                    log.D4_27_b0 = Can1v7Items[77].GCZ;
                    log.D4_28_b7 = Can1v7Items[78].GCZ;
                    log.D4_28_b6 = Can1v7Items[79].GCZ;
                    log.D4_28_b5 = Can1v7Items[80].GCZ;
                    log.D4_28_b4b3 = Can1v7Items[81].GCZ;
                    log.D4_28_b2b1b0 = Can1v7Items[82].GCZ;
                    log.D4_29 = Can1v7Items[83].GCZ;
                    log.D4_30 = Can1v7Items[84].GCZ;
                    log.D5 = Can1v7Items[85].GCZ;
                    log.APID_0001DEC = Can1v7Items[0].YSZ10;
                    log.D1DEC = Can1v7Items[1].YSZ10;
                    log.D2DEC = Can1v7Items[2].YSZ10;
                    log.D3DEC = Can1v7Items[3].YSZ10;
                    log.D4_1DEC = Can1v7Items[4].YSZ10;
                    log.D4_2DEC = Can1v7Items[5].YSZ10;
                    log.D4_3DEC = Can1v7Items[6].YSZ10;
                    log.D4_4DEC = Can1v7Items[7].YSZ10;
                    log.D4_5DEC = Can1v7Items[8].YSZ10;
                    log.D4_6DEC = Can1v7Items[9].YSZ10;
                    log.D4_7DEC = Can1v7Items[10].YSZ10;
                    log.D4_8DEC = Can1v7Items[11].YSZ10;
                    log.D4_9DEC = Can1v7Items[12].YSZ10;
                    log.D4_10DEC = Can1v7Items[13].YSZ10;
                    log.D4_11DEC = Can1v7Items[14].YSZ10;
                    log.D4_12DEC = Can1v7Items[15].YSZ10;
                    log.D4_13DEC = Can1v7Items[16].YSZ10;
                    log.D4_14DEC = Can1v7Items[17].YSZ10;
                    log.D4_15DEC = Can1v7Items[18].YSZ10;
                    log.D4_16DEC = Can1v7Items[19].YSZ10;
                    log.D4_17DEC = Can1v7Items[20].YSZ10;
                    log.D4_18DEC = Can1v7Items[21].YSZ10;
                    log.D4_19DEC = Can1v7Items[22].YSZ10;
                    log.D4_20_b7DEC = Can1v7Items[23].YSZ10;
                    log.D4_20_b6DEC = Can1v7Items[24].YSZ10;
                    log.D4_20_b5DEC = Can1v7Items[25].YSZ10;
                    log.D4_20_b4DEC = Can1v7Items[26].YSZ10;
                    log.D4_20_b3DEC = Can1v7Items[27].YSZ10;
                    log.D4_20_b2DEC = Can1v7Items[28].YSZ10;
                    log.D4_20_b1DEC = Can1v7Items[29].YSZ10;
                    log.D4_20_b0DEC = Can1v7Items[30].YSZ10;
                    log.D4_21_b7DEC = Can1v7Items[31].YSZ10;
                    log.D4_21_b6DEC = Can1v7Items[32].YSZ10;
                    log.D4_21_b5DEC = Can1v7Items[33].YSZ10;
                    log.D4_21_b4DEC = Can1v7Items[34].YSZ10;
                    log.D4_21_b3DEC = Can1v7Items[35].YSZ10;
                    log.D4_21_b2DEC = Can1v7Items[36].YSZ10;
                    log.D4_21_b1DEC = Can1v7Items[37].YSZ10;
                    log.D4_21_b0DEC = Can1v7Items[38].YSZ10;
                    log.D4_22DEC = Can1v7Items[39].YSZ10;
                    log.D4_23_b7DEC = Can1v7Items[40].YSZ10;
                    log.D4_23_b6DEC = Can1v7Items[41].YSZ10;
                    log.D4_23_b5DEC = Can1v7Items[42].YSZ10;
                    log.D4_23_b4DEC = Can1v7Items[43].YSZ10;
                    log.D4_23_b3DEC = Can1v7Items[44].YSZ10;
                    log.D4_23_b2DEC = Can1v7Items[45].YSZ10;
                    log.D4_23_b1DEC = Can1v7Items[46].YSZ10;
                    log.D4_23_b0DEC = Can1v7Items[47].YSZ10;
                    log.D4_24_b7DEC = Can1v7Items[48].YSZ10;
                    log.D4_24_b6DEC = Can1v7Items[49].YSZ10;
                    log.D4_24_b5DEC = Can1v7Items[50].YSZ10;
                    log.D4_24_b4DEC = Can1v7Items[51].YSZ10;
                    log.D4_24_b3DEC = Can1v7Items[52].YSZ10;
                    log.D4_24_b2DEC = Can1v7Items[53].YSZ10;
                    log.D4_24_b1DEC = Can1v7Items[54].YSZ10;
                    log.D4_24_b0DEC = Can1v7Items[55].YSZ10;
                    log.D4_25_b7DEC = Can1v7Items[56].YSZ10;
                    log.D4_25_b6DEC = Can1v7Items[57].YSZ10;
                    log.D4_25_b5DEC = Can1v7Items[58].YSZ10;
                    log.D4_25_b4DEC = Can1v7Items[59].YSZ10;
                    log.D4_25_b3DEC = Can1v7Items[60].YSZ10;
                    log.D4_25_b2DEC = Can1v7Items[61].YSZ10;
                    log.D4_25_b1DEC = Can1v7Items[62].YSZ10;
                    log.D4_25_b0DEC = Can1v7Items[63].YSZ10;
                    log.D4_26_b7DEC = Can1v7Items[64].YSZ10;
                    log.D4_26_b6DEC = Can1v7Items[65].YSZ10;
                    log.D4_26_b5DEC = Can1v7Items[66].YSZ10;
                    log.D4_26_b4DEC = Can1v7Items[67].YSZ10;
                    log.D4_26_b3b2DEC = Can1v7Items[68].YSZ10;
                    log.D4_26_b2b1DEC = Can1v7Items[69].YSZ10;
                    log.D4_27_b7DEC = Can1v7Items[70].YSZ10;
                    log.D4_27_b6DEC = Can1v7Items[71].YSZ10;
                    log.D4_27_b5DEC = Can1v7Items[72].YSZ10;
                    log.D4_27_b4DEC = Can1v7Items[73].YSZ10;
                    log.D4_27_b3DEC = Can1v7Items[74].YSZ10;
                    log.D4_27_b2DEC = Can1v7Items[75].YSZ10;
                    log.D4_27_b1DEC = Can1v7Items[76].YSZ10;
                    log.D4_27_b0DEC = Can1v7Items[77].YSZ10;
                    log.D4_28_b7DEC = Can1v7Items[78].YSZ10;
                    log.D4_28_b6DEC = Can1v7Items[79].YSZ10;
                    log.D4_28_b5DEC = Can1v7Items[80].YSZ10;
                    log.D4_28_b4b3DEC = Can1v7Items[81].YSZ10;
                    log.D4_28_b2b1b0DEC = Can1v7Items[82].YSZ10;
                    log.D4_29DEC = Can1v7Items[83].YSZ10;
                    log.D4_30DEC = Can1v7Items[84].YSZ10;
                    log.D5DEC = Can1v7Items[85].YSZ10;



                    log.Time = DateTime.Now;
                    _canlog1v7Service.SaveAsync(log);
                }
                else if (apidysz == "02")
                {
                    Can6v7Items = _can6v7Service.GetAll(new PetaPoco.Sql("select * from CANAPIDS7"));//Can6v7 常规遥测2(慢帧) 02
                                                                                                     //获取实时显示02 
                    var can6v7Item = Can6v7Items.Last();

                    if (binDataString.Length < (can6v7Item.bitsLength + can6v7Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can6v7Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        var a2 = "";//判断符号位
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                    _can6v7Service.Update(Can6v7Items);
                    //存储历史LOG记录

                    Canlog2v7Entity log = new();
                    log.APID_0002 = Can6v7Items[0].GCZ;
                    log.D1 = Can6v7Items[1].GCZ;
                    log.D2 = Can6v7Items[2].GCZ;
                    log.D3 = Can6v7Items[3].GCZ;
                    log.D4_1 = Can6v7Items[4].GCZ;
                    log.D4_2 = Can6v7Items[5].GCZ;
                    log.D4_3 = Can6v7Items[6].GCZ;
                    log.D4_4 = Can6v7Items[7].GCZ;
                    log.D4_5 = Can6v7Items[8].GCZ;
                    log.D4_6 = Can6v7Items[9].GCZ;
                    log.D4_7 = Can6v7Items[10].GCZ;
                    log.D4_8 = Can6v7Items[11].GCZ;
                    log.D4_9_b7 = Can6v7Items[12].GCZ;
                    log.D4_9_b6 = Can6v7Items[13].GCZ;
                    log.D4_9_b5 = Can6v7Items[14].GCZ;
                    log.D4_9_b4 = Can6v7Items[15].GCZ;
                    log.D4_9_b3 = Can6v7Items[16].GCZ;
                    log.D4_9_b2 = Can6v7Items[17].GCZ;
                    log.D4_9_b1 = Can6v7Items[18].GCZ;
                    log.D4_9_b0 = Can6v7Items[19].GCZ;
                    log.D4_10_b7 = Can6v7Items[20].GCZ;
                    log.D4_10_b6 = Can6v7Items[21].GCZ;
                    log.D4_10_b5 = Can6v7Items[22].GCZ;
                    log.D4_10_b4 = Can6v7Items[23].GCZ;
                    log.D4_10_b3 = Can6v7Items[24].GCZ;
                    log.D4_10_b2 = Can6v7Items[25].GCZ;
                    log.D4_10_b1 = Can6v7Items[26].GCZ;
                    log.D4_10_b0 = Can6v7Items[27].GCZ;
                    log.D4_11_b7 = Can6v7Items[28].GCZ;
                    log.D4_11_b6 = Can6v7Items[29].GCZ;
                    log.D4_11_b5 = Can6v7Items[30].GCZ;
                    log.D4_11_b4 = Can6v7Items[31].GCZ;
                    log.D4_11_b3 = Can6v7Items[32].GCZ;
                    log.D4_11_b2 = Can6v7Items[33].GCZ;
                    log.D4_11_b1 = Can6v7Items[34].GCZ;
                    log.D4_11_b0 = Can6v7Items[35].GCZ;
                    log.D4_12 = Can6v7Items[36].GCZ;
                    log.D4_13_b7 = Can6v7Items[37].GCZ;
                    log.D4_13_b6 = Can6v7Items[38].GCZ;
                    log.D4_13_b5 = Can6v7Items[39].GCZ;
                    log.D4_13_b4 = Can6v7Items[40].GCZ;
                    log.D4_13_b3 = Can6v7Items[41].GCZ;
                    log.D4_13_b2 = Can6v7Items[42].GCZ;
                    log.D4_13_b1 = Can6v7Items[43].GCZ;
                    log.D4_13_b0 = Can6v7Items[44].GCZ;
                    log.D4_14_b7 = Can6v7Items[45].GCZ;
                    log.D4_14_b6 = Can6v7Items[46].GCZ;
                    log.D4_14_b5 = Can6v7Items[47].GCZ;
                    log.D4_14_b4 = Can6v7Items[48].GCZ;
                    log.D4_14_b3 = Can6v7Items[49].GCZ;
                    log.D4_14_b2b1b0 = Can6v7Items[50].GCZ;
                    log.D4_15_b7 = Can6v7Items[51].GCZ;
                    log.D4_15_b6 = Can6v7Items[52].GCZ;
                    log.D4_15_b5 = Can6v7Items[53].GCZ;
                    log.D4_15_b4 = Can6v7Items[54].GCZ;
                    log.D4_15_b3 = Can6v7Items[55].GCZ;
                    log.D4_15_b2 = Can6v7Items[56].GCZ;
                    log.D4_15_b1 = Can6v7Items[57].GCZ;
                    log.D4_15_b0 = Can6v7Items[58].GCZ;
                    log.D4_16 = Can6v7Items[59].GCZ;
                    log.D4_17 = Can6v7Items[60].GCZ;
                    log.D4_18 = Can6v7Items[61].GCZ;
                    log.D4_19 = Can6v7Items[62].GCZ;
                    log.D4_20 = Can6v7Items[63].GCZ;
                    log.D4_21 = Can6v7Items[64].GCZ;
                    log.D4_22 = Can6v7Items[65].GCZ;
                    log.D4_23 = Can6v7Items[66].GCZ;
                    log.D4_24 = Can6v7Items[67].GCZ;
                    log.D4_25 = Can6v7Items[68].GCZ;
                    log.D4_26 = Can6v7Items[69].GCZ;
                    log.D4_27 = Can6v7Items[70].GCZ;
                    log.D4_28 = Can6v7Items[71].GCZ;
                    log.D5 = Can6v7Items[72].GCZ;
                    log.APID_0002DEC = Can6v7Items[0].YSZ10;
                    log.D1DEC = Can6v7Items[1].YSZ10;
                    log.D2DEC = Can6v7Items[2].YSZ10;
                    log.D3DEC = Can6v7Items[3].YSZ10;
                    log.D4_1DEC = Can6v7Items[4].YSZ10;
                    log.D4_2DEC = Can6v7Items[5].YSZ10;
                    log.D4_3DEC = Can6v7Items[6].YSZ10;
                    log.D4_4DEC = Can6v7Items[7].YSZ10;
                    log.D4_5DEC = Can6v7Items[8].YSZ10;
                    log.D4_6DEC = Can6v7Items[9].YSZ10;
                    log.D4_7DEC = Can6v7Items[10].YSZ10;
                    log.D4_8DEC = Can6v7Items[11].YSZ10;
                    log.D4_9_b7DEC = Can6v7Items[12].YSZ10;
                    log.D4_9_b6DEC = Can6v7Items[13].YSZ10;
                    log.D4_9_b5DEC = Can6v7Items[14].YSZ10;
                    log.D4_9_b4DEC = Can6v7Items[15].YSZ10;
                    log.D4_9_b3DEC = Can6v7Items[16].YSZ10;
                    log.D4_9_b2DEC = Can6v7Items[17].YSZ10;
                    log.D4_9_b1DEC = Can6v7Items[18].YSZ10;
                    log.D4_9_b0DEC = Can6v7Items[19].YSZ10;
                    log.D4_10_b7DEC = Can6v7Items[20].YSZ10;
                    log.D4_10_b6DEC = Can6v7Items[21].YSZ10;
                    log.D4_10_b5DEC = Can6v7Items[22].YSZ10;
                    log.D4_10_b4DEC = Can6v7Items[23].YSZ10;
                    log.D4_10_b3DEC = Can6v7Items[24].YSZ10;
                    log.D4_10_b2DEC = Can6v7Items[25].YSZ10;
                    log.D4_10_b1DEC = Can6v7Items[26].YSZ10;
                    log.D4_10_b0DEC = Can6v7Items[27].YSZ10;
                    log.D4_11_b7DEC = Can6v7Items[28].YSZ10;
                    log.D4_11_b6DEC = Can6v7Items[29].YSZ10;
                    log.D4_11_b5DEC = Can6v7Items[30].YSZ10;
                    log.D4_11_b4DEC = Can6v7Items[31].YSZ10;
                    log.D4_11_b3DEC = Can6v7Items[32].YSZ10;
                    log.D4_11_b2DEC = Can6v7Items[33].YSZ10;
                    log.D4_11_b1DEC = Can6v7Items[34].YSZ10;
                    log.D4_11_b0DEC = Can6v7Items[35].YSZ10;
                    log.D4_12DEC = Can6v7Items[36].YSZ10;
                    log.D4_13_b7DEC = Can6v7Items[37].YSZ10;
                    log.D4_13_b6DEC = Can6v7Items[38].YSZ10;
                    log.D4_13_b5DEC = Can6v7Items[39].YSZ10;
                    log.D4_13_b4DEC = Can6v7Items[40].YSZ10;
                    log.D4_13_b3DEC = Can6v7Items[41].YSZ10;
                    log.D4_13_b2DEC = Can6v7Items[42].YSZ10;
                    log.D4_13_b1DEC = Can6v7Items[43].YSZ10;
                    log.D4_13_b0DEC = Can6v7Items[44].YSZ10;
                    log.D4_14_b7DEC = Can6v7Items[45].YSZ10;
                    log.D4_14_b6DEC = Can6v7Items[46].YSZ10;
                    log.D4_14_b5DEC = Can6v7Items[47].YSZ10;
                    log.D4_14_b4DEC = Can6v7Items[48].YSZ10;
                    log.D4_14_b3DEC = Can6v7Items[49].YSZ10;
                    log.D4_14_b2b1b0DEC = Can6v7Items[50].YSZ10;
                    log.D4_15_b7DEC = Can6v7Items[51].YSZ10;
                    log.D4_15_b6DEC = Can6v7Items[52].YSZ10;
                    log.D4_15_b5DEC = Can6v7Items[53].YSZ10;
                    log.D4_15_b4DEC = Can6v7Items[54].YSZ10;
                    log.D4_15_b3DEC = Can6v7Items[55].YSZ10;
                    log.D4_15_b2DEC = Can6v7Items[56].YSZ10;
                    log.D4_15_b1DEC = Can6v7Items[57].YSZ10;
                    log.D4_15_b0DEC = Can6v7Items[58].YSZ10;
                    log.D4_16DEC = Can6v7Items[59].YSZ10;
                    log.D4_17DEC = Can6v7Items[60].YSZ10;
                    log.D4_18DEC = Can6v7Items[61].YSZ10;
                    log.D4_19DEC = Can6v7Items[62].YSZ10;
                    log.D4_20DEC = Can6v7Items[63].YSZ10;
                    log.D4_21DEC = Can6v7Items[64].YSZ10;
                    log.D4_22DEC = Can6v7Items[65].YSZ10;
                    log.D4_23DEC = Can6v7Items[66].YSZ10;
                    log.D4_24DEC = Can6v7Items[67].YSZ10;
                    log.D4_25DEC = Can6v7Items[68].YSZ10;
                    log.D4_26DEC = Can6v7Items[69].YSZ10;
                    log.D4_27DEC = Can6v7Items[70].YSZ10;
                    log.D4_28DEC = Can6v7Items[71].YSZ10;
                    log.D5DEC = Can6v7Items[72].YSZ10;



                    log.Time = DateTime.Now;
                    _canlog2v7Service.SaveAsync(log);
                }
                else if (apidysz == "03")
                {
                    Can2v7Items = _can2v7Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX1V7"));//Can2v5 遥测查询包1 C3
                                                                                                       //获取实时显示C3 
                    var can2v7Item = Can2v7Items.Last();



                    if (binDataString.Length < (can2v7Item.bitsLength + can2v7Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can2v7Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        var a2 = "";//判断符号位
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                        item.YSZ16 = ysz16;
                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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

                        item.Time = DateTime.Now;
                    }
                    // 批量更新数据库
                    _can2v7Service.Update(Can2v7Items);
                    //存储历史LOG记录

                    Canlog4v7Entity log = new();

                    log.APID_0003 = Can2v7Items[0].GCZ;
                    log.D1 = Can2v7Items[1].GCZ;
                    log.D2 = Can2v7Items[2].GCZ;
                    log.D3 = Can2v7Items[3].GCZ;
                    log.D4_1 = Can2v7Items[4].GCZ;
                    log.D4_2 = Can2v7Items[5].GCZ;
                    log.D4_3 = Can2v7Items[6].GCZ;
                    log.D4_4 = Can2v7Items[7].GCZ;
                    log.D4_5 = Can2v7Items[8].GCZ;
                    log.D4_6 = Can2v7Items[9].GCZ;
                    log.D4_7 = Can2v7Items[10].GCZ;
                    log.D4_8 = Can2v7Items[11].GCZ;
                    log.D4_9 = Can2v7Items[12].GCZ;
                    log.D4_10 = Can2v7Items[13].GCZ;
                    log.D4_11 = Can2v7Items[14].GCZ;
                    log.D4_12 = Can2v7Items[15].GCZ;
                    log.D4_13 = Can2v7Items[16].GCZ;
                    log.D4_14 = Can2v7Items[17].GCZ;
                    log.D5 = Can2v7Items[18].GCZ;



                    log.Time = DateTime.Now;
                    _canlog4v7Service.SaveAsync(log);
                }
                else if (apidysz == "04")
                {

                    Can8v7Items = _can8v7Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX2V7"));//Can8v5 遥测查询包2 C8
                                                                                                       //获取实时显示C8
                    var can8v7Item = Can8v7Items.Last();
                    if (binDataString.Length < (can8v7Item.bitsLength + can8v7Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can8v7Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        var a2 = "";//判断符号位
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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


                        item.Time = DateTime.Now;
                    }
                    // 批量更新数据库
                    _can8v7Service.Update(Can8v7Items);



                    //存储阳极点火时间
                    CanyjdhsjlogEntity log1 = new();
                    log1.MBZ = Can8v7Items[10].GCZ;
                    log1.XYID = fsid;
                    log1.CSDH = Can8v7Items[10].CSDH;
                    log1.CSMC = Can8v7Items[10].CSMC;

                    log1.Time = DateTime.Now;
                    _canyjdhsjlogService.SaveAsync(log1);


                    //存储历史LOG记录

                    Canlog5v7Entity log = new();

                    log.APID_0004 = Can8v7Items[0].GCZ;
                    log.D1 = Can8v7Items[1].GCZ;
                    log.D2 = Can8v7Items[2].GCZ;
                    log.D3 = Can8v7Items[3].GCZ;
                    log.D4_1 = Can8v7Items[4].GCZ;
                    log.D4_2 = Can8v7Items[5].GCZ;
                    log.D4_3 = Can8v7Items[6].GCZ;
                    log.D4_4 = Can8v7Items[7].GCZ;
                    log.D4_5 = Can8v7Items[8].GCZ;
                    log.D4_6 = Can8v7Items[9].GCZ;
                    log.D4_7 = Can8v7Items[10].GCZ;
                    log.D4_8 = Can8v7Items[11].GCZ;
                    log.D4_9 = Can8v7Items[12].GCZ;
                    log.D4_10 = Can8v7Items[13].GCZ;
                    log.D4_11 = Can8v7Items[14].GCZ;
                    log.D4_12 = Can8v7Items[15].GCZ;
                    log.D4_13 = Can8v7Items[16].GCZ;
                    log.D4_14 = Can8v7Items[17].GCZ;
                    log.D4_15 = Can8v7Items[18].GCZ;
                    log.D4_16 = Can8v7Items[19].GCZ;
                    log.D4_17 = Can8v7Items[20].GCZ;
                    log.D4_18 = Can8v7Items[21].GCZ;
                    log.D4_19 = Can8v7Items[22].GCZ;
                    log.D4_20 = Can8v7Items[23].GCZ;
                    log.D4_21 = Can8v7Items[24].GCZ;
                    log.D4_22 = Can8v7Items[25].GCZ;
                    log.D4_23 = Can8v7Items[26].GCZ;
                    log.D4_24 = Can8v7Items[27].GCZ;
                    log.D4_25 = Can8v7Items[28].GCZ;
                    log.D4_26 = Can8v7Items[29].GCZ;
                    log.D4_27 = Can8v7Items[30].GCZ;
                    log.D4_28 = Can8v7Items[31].GCZ;
                    log.D4_29 = Can8v7Items[32].GCZ;
                    log.D4_30 = Can8v7Items[33].GCZ;
                    log.D4_31 = Can8v7Items[34].GCZ;
                    log.D4_32 = Can8v7Items[35].GCZ;
                    log.D4_33 = Can8v7Items[36].GCZ;
                    log.D4_34 = Can8v7Items[37].GCZ;
                    log.D4_35 = Can8v7Items[38].GCZ;
                    log.D4_36 = Can8v7Items[39].GCZ;
                    log.D4_37 = Can8v7Items[40].GCZ;
                    log.D4_38 = Can8v7Items[41].GCZ;
                    log.D4_39 = Can8v7Items[42].GCZ;
                    log.D4_40 = Can8v7Items[43].GCZ;
                    log.D4_41 = Can8v7Items[44].GCZ;
                    log.D4_42 = Can8v7Items[45].GCZ;
                    log.D4_43 = Can8v7Items[46].GCZ;
                    log.D4_44 = Can8v7Items[47].GCZ;
                    log.D4_45 = Can8v7Items[48].GCZ;
                    log.D4_46 = Can8v7Items[49].GCZ;
                    log.D4_47 = Can8v7Items[50].GCZ;
                    log.D4_48 = Can8v7Items[51].GCZ;
                    log.D4_49 = Can8v7Items[52].GCZ;
                    log.D4_50 = Can8v7Items[53].GCZ;
                    log.D4_51 = Can8v7Items[54].GCZ;
                    log.D4_52 = Can8v7Items[55].GCZ;
                    log.D4_53 = Can8v7Items[56].GCZ;
                    log.D4_54 = Can8v7Items[57].GCZ;
                    log.D4_55 = Can8v7Items[58].GCZ;
                    log.D4_56 = Can8v7Items[59].GCZ;
                    log.D4_57 = Can8v7Items[60].GCZ;
                    log.D4_58 = Can8v7Items[61].GCZ;
                    log.D4_59 = Can8v7Items[62].GCZ;
                    log.D4_60 = Can8v7Items[63].GCZ;
                    log.D4_61 = Can8v7Items[64].GCZ;
                    log.D4_62 = Can8v7Items[65].GCZ;
                    log.D4_63 = Can8v7Items[66].GCZ;
                    log.D4_64 = Can8v7Items[67].GCZ;
                    log.D4_65 = Can8v7Items[68].GCZ;
                    log.D4_66 = Can8v7Items[69].GCZ;
                    log.D5 = Can8v7Items[70].GCZ;




                    log.Time = DateTime.Now;
                    _canlog5v7Service.SaveAsync(log);
                }

                else if (apidysz == "05")
                {
                    Can12v7Items = _can12v7Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX4V7"));//Can12v6 标定包 CA
                                                                                                         //获取实时显示CA
                    var can12v7Item = Can12v7Items.Last();


                    if (binDataString.Length < (can12v7Item.bitsLength + can12v7Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can12v7Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        var a2 = "";//判断符号位
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");

                        item.YSZ16 = ysz16;

                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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



                        item.Time = DateTime.Now;
                    }
                    // 批量更新数据库
                    _can12v7Service.Update(Can12v7Items);
                    //存储历史LOG记录

                    Canlog8v7Entity log = new();
                    log.APID_0005 = Can12v7Items[0].GCZ;
                    log.D1 = Can12v7Items[1].GCZ;
                    log.D2 = Can12v7Items[2].GCZ;
                    log.D3 = Can12v7Items[3].GCZ;
                    log.D4_1 = Can12v7Items[4].GCZ;
                    log.D4_2 = Can12v7Items[5].GCZ;
                    log.D4_3 = Can12v7Items[6].GCZ;
                    log.D4_4 = Can12v7Items[7].GCZ;
                    log.D4_5 = Can12v7Items[8].GCZ;
                    log.D4_6 = Can12v7Items[9].GCZ;
                    log.D4_7 = Can12v7Items[10].GCZ;
                    log.D4_8 = Can12v7Items[11].GCZ;
                    log.D4_9 = Can12v7Items[12].GCZ;
                    log.D4_10 = Can12v7Items[13].GCZ;
                    log.D4_11 = Can12v7Items[14].GCZ;
                    log.D4_12 = Can12v7Items[15].GCZ;
                    log.D4_13 = Can12v7Items[16].GCZ;
                    log.D4_14 = Can12v7Items[17].GCZ;
                    log.D4_15 = Can12v7Items[18].GCZ;
                    log.D4_16 = Can12v7Items[19].GCZ;
                    log.D4_17 = Can12v7Items[20].GCZ;
                    log.D4_18 = Can12v7Items[21].GCZ;
                    log.D4_19 = Can12v7Items[22].GCZ;
                    log.D4_20 = Can12v7Items[23].GCZ;
                    log.D4_21 = Can12v7Items[24].GCZ;
                    log.D4_22 = Can12v7Items[25].GCZ;
                    log.D4_23 = Can12v7Items[26].GCZ;
                    log.D4_24 = Can12v7Items[27].GCZ;
                    log.D4_25 = Can12v7Items[28].GCZ;
                    log.D4_26 = Can12v7Items[29].GCZ;
                    log.D4_27 = Can12v7Items[30].GCZ;
                    log.D4_28 = Can12v7Items[31].GCZ;
                    log.D4_29 = Can12v7Items[32].GCZ;
                    log.D4_30 = Can12v7Items[33].GCZ;
                    log.D4_31 = Can12v7Items[34].GCZ;
                    log.D4_32 = Can12v7Items[35].GCZ;
                    log.D4_33 = Can12v7Items[36].GCZ;
                    log.D4_34 = Can12v7Items[37].GCZ;
                    log.D4_35 = Can12v7Items[38].GCZ;
                    log.D4_36 = Can12v7Items[39].GCZ;
                    log.D4_37 = Can12v7Items[40].GCZ;
                    log.D4_38 = Can12v7Items[41].GCZ;
                    log.D4_39 = Can12v7Items[42].GCZ;
                    log.D4_40 = Can12v7Items[43].GCZ;
                    log.D4_41 = Can12v7Items[44].GCZ;
                    log.D4_42 = Can12v7Items[45].GCZ;
                    log.D5 = Can12v7Items[46].GCZ;




                    log.Time = DateTime.Now;
                    _canlog8v7Service.SaveAsync(log);
                }

            }
            else//C1 巡检包
            {

                Can10v9Items = _can10v9Service.GetAll(new PetaPoco.Sql("select * from CANZE9"));//Can10v9 巡检包 C1
                                                                                                //获取实时显示C1
                var can10v9Item = Can10v9Items.Last();

                if (binDataString.Length < (can10v9Item.bitsLength + can10v9Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can10v9Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");

                    item.YSZ16 = ysz16;

                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
        else if (fsid == "11")//C1 工作APIID 巡检包 C1
        {


            apidysz = me2.Substring(14, 4); //用来区分数据包返回值属于APID 单帧
            var bsw = me2.Substring(8, 2); //用来区分数据包返回值属于APID 单帧

            if (bsw == "D0")

            {
                Can13v11Items = _can13v11Service.GetAll(new PetaPoco.Sql("select * from CANAPIOBC11"));//Can13v11 巡检包 C1 OBC
                                                                                                       //获取实时显示C1
                var can13v11Item = Can13v11Items.Last();

                if (binDataString.Length < (can13v11Item.bitsLength + can13v11Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can13v11Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");

                    item.YSZ16 = ysz16;

                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                _can13v11Service.Update(Can13v11Items);
                //存储历史LOG记录

                Canlog13v11Entity log = new();

                log.APID_0101 = Can13v11Items[0].GCZ;
                log.SID_0101 = Can13v11Items[1].GCZ;
                log.CNT_0101 = Can13v11Items[2].GCZ;
                log.LEN_0101 = Can13v11Items[3].GCZ;
                log.TMT401 = Can13v11Items[4].GCZ;
                log.TMT402 = Can13v11Items[5].GCZ;
                log.TMT403 = Can13v11Items[6].GCZ;
                log.TMT404 = Can13v11Items[7].GCZ;



                log.Time = DateTime.Now;
                _canlog13v11Service.SaveAsync(log);
            }
            else
            {
                if (apidysz == "0100")
                {

                    Can1v11Items = _can1v11Service.GetAll(new PetaPoco.Sql("select * from CANAPIDQ11"));//Can1v11 常规遥测1(快帧) 01
                                                                                                        //获取实时显示C0 
                    var can1v11Item = Can1v11Items.Last();


                    if (binDataString.Length < (can1v11Item.bitsLength + can1v11Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can1v11Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        var a2 = "";//判断符号位
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                    _can1v11Service.Update(Can1v11Items);

                    //更新阳极点火时间
                    //_canyjdhsjlogService.Update(Can1v7Items);


                    //存储历史LOG记录

                    Canlog1v11Entity log = new();
                    log.APID_0100 = Can1v11Items[2].GCZ;
                    log.FRA_LEN_0100 = Can1v11Items[1].GCZ;
                    log.TAPID_0100 = Can1v11Items[2].GCZ;
                    log.SCNTC_0100 = Can1v11Items[3].GCZ;
                    log.SCNT_0100 = Can1v11Items[4].GCZ;
                    log.LEN_0100 = Can1v11Items[5].GCZ;
                    log.TMT001 = Can1v11Items[6].GCZ;
                    log.TMT002 = Can1v11Items[7].GCZ;
                    log.TMT003 = Can1v11Items[8].GCZ;
                    log.TMT004 = Can1v11Items[9].GCZ;
                    log.TMT005 = Can1v11Items[10].GCZ;
                    log.TMT006 = Can1v11Items[11].GCZ;
                    log.TMT007 = Can1v11Items[12].GCZ;
                    log.TMT008 = Can1v11Items[13].GCZ;
                    log.TMT009 = Can1v11Items[14].GCZ;
                    log.TMT010 = Can1v11Items[15].GCZ;
                    log.TMT011 = Can1v11Items[16].GCZ;
                    log.TMT012 = Can1v11Items[17].GCZ;
                    log.TMT013 = Can1v11Items[18].GCZ;
                    log.TMT014 = Can1v11Items[19].GCZ;
                    log.TMT015 = Can1v11Items[20].GCZ;
                    log.TMT016 = Can1v11Items[21].GCZ;
                    log.TMT017 = Can1v11Items[22].GCZ;
                    log.TMT018 = Can1v11Items[23].GCZ;
                    log.TMT019 = Can1v11Items[24].GCZ;
                    log.TMT020 = Can1v11Items[25].GCZ;
                    log.TMT021 = Can1v11Items[26].GCZ;
                    log.TMT022 = Can1v11Items[27].GCZ;
                    log.TMT023 = Can1v11Items[28].GCZ;
                    log.TMT024 = Can1v11Items[29].GCZ;
                    log.TMT025 = Can1v11Items[30].GCZ;
                    log.TMT026 = Can1v11Items[31].GCZ;
                    log.TMT027 = Can1v11Items[32].GCZ;
                    log.TMT028 = Can1v11Items[33].GCZ;
                    log.TMT029 = Can1v11Items[34].GCZ;
                    log.TMT030 = Can1v11Items[35].GCZ;
                    log.TMT031 = Can1v11Items[36].GCZ;
                    log.TMT032 = Can1v11Items[37].GCZ;
                    log.TMT033 = Can1v11Items[38].GCZ;
                    log.TMT034 = Can1v11Items[39].GCZ;
                    log.TMT035 = Can1v11Items[40].GCZ;
                    log.TMT036 = Can1v11Items[41].GCZ;
                    log.TMT037 = Can1v11Items[42].GCZ;
                    log.TMT038 = Can1v11Items[43].GCZ;
                    log.TMT039 = Can1v11Items[44].GCZ;
                    log.TMT040 = Can1v11Items[45].GCZ;
                    log.TMT041 = Can1v11Items[46].GCZ;
                    log.TMT042 = Can1v11Items[47].GCZ;
                    log.TMT043 = Can1v11Items[48].GCZ;
                    log.TMT044 = Can1v11Items[49].GCZ;
                    log.TMT045 = Can1v11Items[50].GCZ;
                    log.TMT046 = Can1v11Items[51].GCZ;
                    log.TMT047 = Can1v11Items[52].GCZ;
                    log.TMT048 = Can1v11Items[53].GCZ;
                    log.TMT049 = Can1v11Items[54].GCZ;
                    log.TMT050 = Can1v11Items[55].GCZ;
                    log.TMT051 = Can1v11Items[56].GCZ;
                    log.TMT052 = Can1v11Items[57].GCZ;
                    log.TMT053 = Can1v11Items[58].GCZ;
                    log.TMT054 = Can1v11Items[59].GCZ;
                    log.TMT055 = Can1v11Items[60].GCZ;
                    log.TMT056 = Can1v11Items[61].GCZ;
                    log.TMT057 = Can1v11Items[62].GCZ;
                    log.TMT058 = Can1v11Items[63].GCZ;
                    log.TMT059 = Can1v11Items[64].GCZ;
                    log.TMT060 = Can1v11Items[65].GCZ;
                    log.TMT061 = Can1v11Items[66].GCZ;
                    log.TMT062 = Can1v11Items[67].GCZ;
                    log.TMT063 = Can1v11Items[68].GCZ;
                    log.TMT064 = Can1v11Items[69].GCZ;
                    log.TMT065 = Can1v11Items[70].GCZ;
                    log.TMT066 = Can1v11Items[71].GCZ;
                    log.TMT067 = Can1v11Items[72].GCZ;
                    log.TMT068 = Can1v11Items[73].GCZ;
                    log.TMT069 = Can1v11Items[74].GCZ;

                    log.APID_0100DEC = Can1v11Items[2].YSZ10;
                    log.FRA_LEN_0100DEC = Can1v11Items[1].YSZ10;
                    log.TAPID_0100DEC = Can1v11Items[2].YSZ10;
                    log.SCNTC_0100DEC = Can1v11Items[3].YSZ10;
                    log.SCNT_0100DEC = Can1v11Items[4].YSZ10;
                    log.LEN_0100DEC = Can1v11Items[5].YSZ10;
                    log.TMT001DEC = Can1v11Items[6].YSZ10;
                    log.TMT002DEC = Can1v11Items[7].YSZ10;
                    log.TMT003DEC = Can1v11Items[8].YSZ10;
                    log.TMT004DEC = Can1v11Items[9].YSZ10;
                    log.TMT005DEC = Can1v11Items[10].YSZ10;
                    log.TMT006DEC = Can1v11Items[11].YSZ10;
                    log.TMT007DEC = Can1v11Items[12].YSZ10;
                    log.TMT008DEC = Can1v11Items[13].YSZ10;
                    log.TMT009DEC = Can1v11Items[14].YSZ10;
                    log.TMT010DEC = Can1v11Items[15].YSZ10;
                    log.TMT011DEC = Can1v11Items[16].YSZ10;
                    log.TMT012DEC = Can1v11Items[17].YSZ10;
                    log.TMT013DEC = Can1v11Items[18].YSZ10;
                    log.TMT014DEC = Can1v11Items[19].YSZ10;
                    log.TMT015DEC = Can1v11Items[20].YSZ10;
                    log.TMT016DEC = Can1v11Items[21].YSZ10;
                    log.TMT017DEC = Can1v11Items[22].YSZ10;
                    log.TMT018DEC = Can1v11Items[23].YSZ10;
                    log.TMT019DEC = Can1v11Items[24].YSZ10;
                    log.TMT020DEC = Can1v11Items[25].YSZ10;
                    log.TMT021DEC = Can1v11Items[26].YSZ10;
                    log.TMT022DEC = Can1v11Items[27].YSZ10;
                    log.TMT023DEC = Can1v11Items[28].YSZ10;
                    log.TMT024DEC = Can1v11Items[29].YSZ10;
                    log.TMT025DEC = Can1v11Items[30].YSZ10;
                    log.TMT026DEC = Can1v11Items[31].YSZ10;
                    log.TMT027DEC = Can1v11Items[32].YSZ10;
                    log.TMT028DEC = Can1v11Items[33].YSZ10;
                    log.TMT029DEC = Can1v11Items[34].YSZ10;
                    log.TMT030DEC = Can1v11Items[35].YSZ10;
                    log.TMT031DEC = Can1v11Items[36].YSZ10;
                    log.TMT032DEC = Can1v11Items[37].YSZ10;
                    log.TMT033DEC = Can1v11Items[38].YSZ10;
                    log.TMT034DEC = Can1v11Items[39].YSZ10;
                    log.TMT035DEC = Can1v11Items[40].YSZ10;
                    log.TMT036DEC = Can1v11Items[41].YSZ10;
                    log.TMT037DEC = Can1v11Items[42].YSZ10;
                    log.TMT038DEC = Can1v11Items[43].YSZ10;
                    log.TMT039DEC = Can1v11Items[44].YSZ10;
                    log.TMT040DEC = Can1v11Items[45].YSZ10;
                    log.TMT041DEC = Can1v11Items[46].YSZ10;
                    log.TMT042DEC = Can1v11Items[47].YSZ10;
                    log.TMT043DEC = Can1v11Items[48].YSZ10;
                    log.TMT044DEC = Can1v11Items[49].YSZ10;
                    log.TMT045DEC = Can1v11Items[50].YSZ10;
                    log.TMT046DEC = Can1v11Items[51].YSZ10;
                    log.TMT047DEC = Can1v11Items[52].YSZ10;
                    log.TMT048DEC = Can1v11Items[53].YSZ10;
                    log.TMT049DEC = Can1v11Items[54].YSZ10;
                    log.TMT050DEC = Can1v11Items[55].YSZ10;
                    log.TMT051DEC = Can1v11Items[56].YSZ10;
                    log.TMT052DEC = Can1v11Items[57].YSZ10;
                    log.TMT053DEC = Can1v11Items[58].YSZ10;
                    log.TMT054DEC = Can1v11Items[59].YSZ10;
                    log.TMT055DEC = Can1v11Items[60].YSZ10;
                    log.TMT056DEC = Can1v11Items[61].YSZ10;
                    log.TMT057DEC = Can1v11Items[62].YSZ10;
                    log.TMT058DEC = Can1v11Items[63].YSZ10;
                    log.TMT059DEC = Can1v11Items[64].YSZ10;
                    log.TMT060DEC = Can1v11Items[65].YSZ10;
                    log.TMT061DEC = Can1v11Items[66].YSZ10;
                    log.TMT062DEC = Can1v11Items[67].YSZ10;
                    log.TMT063DEC = Can1v11Items[68].YSZ10;
                    log.TMT064DEC = Can1v11Items[69].YSZ10;
                    log.TMT065DEC = Can1v11Items[70].YSZ10;
                    log.TMT066DEC = Can1v11Items[71].YSZ10;
                    log.TMT067DEC = Can1v11Items[72].YSZ10;
                    log.TMT068DEC = Can1v11Items[73].YSZ10;
                    log.TMT069DEC = Can1v11Items[74].YSZ10;



                    log.Time = DateTime.Now;
                    _canlog1v11Service.SaveAsync(log);
                }
                else if (apidysz == "0104")
                {
                    Can6v11Items = _can6v11Service.GetAll(new PetaPoco.Sql("select * from CANAPIDS11"));//Can6v7 常规遥测2(慢帧) 02
                                                                                                        //获取实时显示02 
                    var can6v11Item = Can6v11Items.Last();

                    if (binDataString.Length < (can6v11Item.bitsLength + can6v11Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can6v11Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        var a2 = "";//判断符号位
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                    _can6v11Service.Update(Can6v11Items);

                    //存储历史LOG记录

                    Canlog2v11Entity log = new();
                    log.APID_0104 = Can6v11Items[2].GCZ;
                    log.FRA_LEN_0104 = Can6v11Items[1].GCZ;
                    log.TAPID_0104 = Can6v11Items[2].GCZ;
                    log.SCNTC_0104 = Can6v11Items[3].GCZ;
                    log.SCNT_0104 = Can6v11Items[4].GCZ;
                    log.LEN_0104 = Can6v11Items[5].GCZ;
                    log.TMT101 = Can6v11Items[6].GCZ;
                    log.TMT102 = Can6v11Items[7].GCZ;
                    log.TMT103 = Can6v11Items[8].GCZ;
                    log.TMT104 = Can6v11Items[9].GCZ;
                    log.TMT105 = Can6v11Items[10].GCZ;
                    log.TMT106 = Can6v11Items[11].GCZ;
                    log.TMT107A = Can6v11Items[12].GCZ;
                    log.TMT107B = Can6v11Items[13].GCZ;
                    log.TMT108 = Can6v11Items[14].GCZ;
                    log.TMT109 = Can6v11Items[15].GCZ;
                    log.TMT110 = Can6v11Items[16].GCZ;
                    log.TMT111 = Can6v11Items[17].GCZ;
                    log.TMT112 = Can6v11Items[18].GCZ;
                    log.TMT113 = Can6v11Items[19].GCZ;
                    log.TMT114 = Can6v11Items[20].GCZ;
                    log.TMT115 = Can6v11Items[21].GCZ;
                    log.TMT116 = Can6v11Items[22].GCZ;
                    log.TMT117 = Can6v11Items[23].GCZ;
                    log.TMT118 = Can6v11Items[24].GCZ;
                    log.TMT119 = Can6v11Items[25].GCZ;
                    log.TMT120 = Can6v11Items[26].GCZ;
                    log.TMT121 = Can6v11Items[27].GCZ;
                    log.TMT122 = Can6v11Items[28].GCZ;
                    log.TMT123 = Can6v11Items[29].GCZ;
                    log.TMT124 = Can6v11Items[30].GCZ;
                    log.TMT125 = Can6v11Items[31].GCZ;
                    log.TMT126 = Can6v11Items[32].GCZ;
                    log.TMT127 = Can6v11Items[33].GCZ;
                    log.TMT128 = Can6v11Items[34].GCZ;
                    log.TMT129 = Can6v11Items[35].GCZ;
                    log.TMT130 = Can6v11Items[36].GCZ;
                    log.TMT131 = Can6v11Items[37].GCZ;
                    log.TMT132 = Can6v11Items[38].GCZ;
                    log.TMT133 = Can6v11Items[39].GCZ;
                    log.TMT134 = Can6v11Items[40].GCZ;
                    log.TMT135 = Can6v11Items[41].GCZ;
                    log.TMT136 = Can6v11Items[42].GCZ;
                    log.TMT137 = Can6v11Items[43].GCZ;
                    log.TMT138 = Can6v11Items[44].GCZ;
                    log.TMT139 = Can6v11Items[45].GCZ;
                    log.TMT140 = Can6v11Items[46].GCZ;
                    log.TMT141 = Can6v11Items[47].GCZ;
                    log.TMT142 = Can6v11Items[48].GCZ;
                    log.TMT143 = Can6v11Items[49].GCZ;
                    log.TMT144 = Can6v11Items[50].GCZ;
                    log.TMT145 = Can6v11Items[51].GCZ;
                    log.TMT146 = Can6v11Items[52].GCZ;
                    log.TMT147 = Can6v11Items[53].GCZ;
                    log.TMT148 = Can6v11Items[54].GCZ;
                    log.TMT149 = Can6v11Items[55].GCZ;
                    log.TMT150 = Can6v11Items[56].GCZ;
                    log.TMT151 = Can6v11Items[57].GCZ;
                    log.TMT152 = Can6v11Items[58].GCZ;
                    log.TMT153 = Can6v11Items[59].GCZ;
                    log.TMT154 = Can6v11Items[60].GCZ;
                    log.TMT155 = Can6v11Items[61].GCZ;
                    log.TMT156 = Can6v11Items[62].GCZ;
                    log.TMT157 = Can6v11Items[63].GCZ;
                    log.TMT158 = Can6v11Items[64].GCZ;
                    log.TMT159 = Can6v11Items[65].GCZ;
                    log.TMT160 = Can6v11Items[66].GCZ;
                    log.TMT161 = Can6v11Items[67].GCZ;
                    log.TMT162 = Can6v11Items[68].GCZ;
                    log.TMT163 = Can6v11Items[69].GCZ;
                    log.TMT164 = Can6v11Items[70].GCZ;
                    log.TMT165 = Can6v11Items[71].GCZ;
                    log.TMT166 = Can6v11Items[72].GCZ;
                    log.TMT167 = Can6v11Items[73].GCZ;
                    log.TMT168 = Can6v11Items[74].GCZ;

                    log.APID_0104DEC = Can6v11Items[2].YSZ10;
                    log.FRA_LEN_0104DEC = Can6v11Items[1].YSZ10;
                    log.TAPID_0104DEC = Can6v11Items[2].YSZ10;
                    log.SCNTC_0104DEC = Can6v11Items[3].YSZ10;
                    log.SCNT_0104DEC = Can6v11Items[4].YSZ10;
                    log.LEN_0104DEC = Can6v11Items[5].YSZ10;
                    log.TMT101DEC = Can6v11Items[6].YSZ10;
                    log.TMT102DEC = Can6v11Items[7].YSZ10;
                    log.TMT103DEC = Can6v11Items[8].YSZ10;
                    log.TMT104DEC = Can6v11Items[9].YSZ10;
                    log.TMT105DEC = Can6v11Items[10].YSZ10;
                    log.TMT106DEC = Can6v11Items[11].YSZ10;
                    log.TMT107ADEC = Can6v11Items[12].YSZ10;
                    log.TMT107BDEC = Can6v11Items[13].YSZ10;
                    log.TMT108DEC = Can6v11Items[14].YSZ10;
                    log.TMT109DEC = Can6v11Items[15].YSZ10;
                    log.TMT110DEC = Can6v11Items[16].YSZ10;
                    log.TMT111DEC = Can6v11Items[17].YSZ10;
                    log.TMT112DEC = Can6v11Items[18].YSZ10;
                    log.TMT113DEC = Can6v11Items[19].YSZ10;
                    log.TMT114DEC = Can6v11Items[20].YSZ10;
                    log.TMT115DEC = Can6v11Items[21].YSZ10;
                    log.TMT116DEC = Can6v11Items[22].YSZ10;
                    log.TMT117DEC = Can6v11Items[23].YSZ10;
                    log.TMT118DEC = Can6v11Items[24].YSZ10;
                    log.TMT119DEC = Can6v11Items[25].YSZ10;
                    log.TMT120DEC = Can6v11Items[26].YSZ10;
                    log.TMT121DEC = Can6v11Items[27].YSZ10;
                    log.TMT122DEC = Can6v11Items[28].YSZ10;
                    log.TMT123DEC = Can6v11Items[29].YSZ10;
                    log.TMT124DEC = Can6v11Items[30].YSZ10;
                    log.TMT125DEC = Can6v11Items[31].YSZ10;
                    log.TMT126DEC = Can6v11Items[32].YSZ10;
                    log.TMT127DEC = Can6v11Items[33].YSZ10;
                    log.TMT128DEC = Can6v11Items[34].YSZ10;
                    log.TMT129DEC = Can6v11Items[35].YSZ10;
                    log.TMT130DEC = Can6v11Items[36].YSZ10;
                    log.TMT131DEC = Can6v11Items[37].YSZ10;
                    log.TMT132DEC = Can6v11Items[38].YSZ10;
                    log.TMT133DEC = Can6v11Items[39].YSZ10;
                    log.TMT134DEC = Can6v11Items[40].YSZ10;
                    log.TMT135DEC = Can6v11Items[41].YSZ10;
                    log.TMT136DEC = Can6v11Items[42].YSZ10;
                    log.TMT137DEC = Can6v11Items[43].YSZ10;
                    log.TMT138DEC = Can6v11Items[44].YSZ10;
                    log.TMT139DEC = Can6v11Items[45].YSZ10;
                    log.TMT140DEC = Can6v11Items[46].YSZ10;
                    log.TMT141DEC = Can6v11Items[47].YSZ10;
                    log.TMT142DEC = Can6v11Items[48].YSZ10;
                    log.TMT143DEC = Can6v11Items[49].YSZ10;
                    log.TMT144DEC = Can6v11Items[50].YSZ10;
                    log.TMT145DEC = Can6v11Items[51].YSZ10;
                    log.TMT146DEC = Can6v11Items[52].YSZ10;
                    log.TMT147DEC = Can6v11Items[53].YSZ10;
                    log.TMT148DEC = Can6v11Items[54].YSZ10;
                    log.TMT149DEC = Can6v11Items[55].YSZ10;
                    log.TMT150DEC = Can6v11Items[56].YSZ10;
                    log.TMT151DEC = Can6v11Items[57].YSZ10;
                    log.TMT152DEC = Can6v11Items[58].YSZ10;
                    log.TMT153DEC = Can6v11Items[59].YSZ10;
                    log.TMT154DEC = Can6v11Items[60].YSZ10;
                    log.TMT155DEC = Can6v11Items[61].YSZ10;
                    log.TMT156DEC = Can6v11Items[62].YSZ10;
                    log.TMT157DEC = Can6v11Items[63].YSZ10;
                    log.TMT158DEC = Can6v11Items[64].YSZ10;
                    log.TMT159DEC = Can6v11Items[65].YSZ10;
                    log.TMT160DEC = Can6v11Items[66].YSZ10;
                    log.TMT161DEC = Can6v11Items[67].YSZ10;
                    log.TMT162DEC = Can6v11Items[68].YSZ10;
                    log.TMT163DEC = Can6v11Items[69].YSZ10;
                    log.TMT164DEC = Can6v11Items[70].YSZ10;
                    log.TMT165DEC = Can6v11Items[71].YSZ10;
                    log.TMT166DEC = Can6v11Items[72].YSZ10;
                    log.TMT167DEC = Can6v11Items[73].YSZ10;
                    log.TMT168DEC = Can6v11Items[74].YSZ10;


                    log.Time = DateTime.Now;
                    _canlog2v11Service.SaveAsync(log);

                }
                else if (apidysz == "0103")
                {
                    Can2v11Items = _can2v11Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX1V11"));//Can2v5 遥测查询包1 C3
                                                                                                          //获取实时显示C3 
                    var can2v11Item = Can2v11Items.Last();



                    if (binDataString.Length < (can2v11Item.bitsLength + can2v11Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can2v11Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        var a2 = "";//判断符号位
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                        item.YSZ16 = ysz16;
                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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

                        item.Time = DateTime.Now;
                    }
                    // 批量更新数据库
                    _can2v11Service.Update(Can2v11Items);
                    //存储历史LOG记录

                    Canlog4v11Entity log = new();

                    log.APID_0103 = Can2v11Items[2].GCZ;
                    log.FRA_LEN_0103 = Can2v11Items[1].GCZ;
                    log.TAPID_0103 = Can2v11Items[2].GCZ;
                    log.SCNTC_0103 = Can2v11Items[3].GCZ;
                    log.SCNT_0103 = Can2v11Items[4].GCZ;
                    log.LEN_0103 = Can2v11Items[5].GCZ;
                    log.TMT301 = Can2v11Items[6].GCZ;
                    log.TMT302 = Can2v11Items[7].GCZ;
                    log.TMT303 = Can2v11Items[8].GCZ;
                    log.TMT304 = Can2v11Items[9].GCZ;
                    log.TMT305 = Can2v11Items[10].GCZ;
                    log.TMT306 = Can2v11Items[11].GCZ;
                    log.TMT307 = Can2v11Items[12].GCZ;
                    log.TMT308 = Can2v11Items[13].GCZ;
                    log.TMT309 = Can2v11Items[14].GCZ;
                    log.TMT310 = Can2v11Items[15].GCZ;
                    log.TMT311 = Can2v11Items[16].GCZ;
                    log.TMT312 = Can2v11Items[17].GCZ;
                    log.TMT313 = Can2v11Items[18].GCZ;
                    log.TMT314 = Can2v11Items[19].GCZ;
                    log.TMT315 = Can2v11Items[20].GCZ;




                    log.Time = DateTime.Now;
                    _canlog4v11Service.SaveAsync(log);
                }
                else if (apidysz == "0108")
                {

                    Can8v11Items = _can8v11Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX2V11"));//Can8v5 遥测查询包2 C8
                                                                                                          //获取实时显示C8
                    var can8v11Item = Can8v11Items.Last();
                    if (binDataString.Length < (can8v11Item.bitsLength + can8v11Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can8v11Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        var a2 = "";//判断符号位
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                        item.YSZ16 = ysz16;


                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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


                        item.Time = DateTime.Now;
                    }
                    // 批量更新数据库
                    _can8v11Service.Update(Can8v11Items);



                    ////存储阳极点火时间
                    //CanyjdhsjlogEntity log1 = new();
                    //log1.MBZ = Can8v7Items[10].GCZ;
                    //log1.XYID = fsid;
                    //log1.CSDH = Can8v7Items[10].CSDH;
                    //log1.CSMC = Can8v7Items[10].CSMC;

                    //log1.Time = DateTime.Now;
                    //_canyjdhsjlogService.SaveAsync(log1);


                    ////存储历史LOG记录

                    Canlog5v11Entity log = new();

                    log.APID_0108 = Can8v11Items[2].GCZ;
                    log.FRA_LEN_0108 = Can8v11Items[1].GCZ;
                    log.TAPID_0108 = Can8v11Items[2].GCZ;
                    log.SCNTC_0108 = Can8v11Items[3].GCZ;
                    log.SCNT_0108 = Can8v11Items[4].GCZ;
                    log.LEN_0108 = Can8v11Items[5].GCZ;
                    log.TMT501 = Can8v11Items[6].GCZ;
                    log.TMT502 = Can8v11Items[7].GCZ;
                    log.TMT503 = Can8v11Items[8].GCZ;
                    log.TMT504 = Can8v11Items[9].GCZ;
                    log.TMT505 = Can8v11Items[10].GCZ;
                    log.TMT506 = Can8v11Items[11].GCZ;
                    log.TMT507 = Can8v11Items[12].GCZ;
                    log.TMT508 = Can8v11Items[13].GCZ;
                    log.TMT509 = Can8v11Items[14].GCZ;
                    log.TMT510 = Can8v11Items[15].GCZ;
                    log.TMT511 = Can8v11Items[16].GCZ;
                    log.TMT512 = Can8v11Items[17].GCZ;
                    log.TMT513 = Can8v11Items[18].GCZ;
                    log.TMT514 = Can8v11Items[19].GCZ;
                    log.TMT515 = Can8v11Items[20].GCZ;
                    log.TMT516 = Can8v11Items[21].GCZ;
                    log.TMT517 = Can8v11Items[22].GCZ;
                    log.TMT518 = Can8v11Items[23].GCZ;
                    log.TMT519 = Can8v11Items[24].GCZ;
                    log.TMT520 = Can8v11Items[25].GCZ;
                    log.TMT521 = Can8v11Items[26].GCZ;
                    log.TMT522 = Can8v11Items[27].GCZ;
                    log.TMT523 = Can8v11Items[28].GCZ;
                    log.TMT524 = Can8v11Items[29].GCZ;
                    log.TMT525 = Can8v11Items[30].GCZ;
                    log.TMT526 = Can8v11Items[31].GCZ;
                    log.TMT527 = Can8v11Items[32].GCZ;
                    log.TMT528 = Can8v11Items[33].GCZ;
                    log.TMT529 = Can8v11Items[34].GCZ;
                    log.TMT530 = Can8v11Items[35].GCZ;
                    log.TMT531 = Can8v11Items[36].GCZ;
                    log.TMT532 = Can8v11Items[37].GCZ;
                    log.TMT533 = Can8v11Items[38].GCZ;
                    log.TMT534 = Can8v11Items[39].GCZ;
                    log.TMT535 = Can8v11Items[40].GCZ;
                    log.TMT536 = Can8v11Items[41].GCZ;
                    log.TMT537 = Can8v11Items[42].GCZ;
                    log.TMT538 = Can8v11Items[43].GCZ;
                    log.TMT539 = Can8v11Items[44].GCZ;
                    log.TMT540 = Can8v11Items[45].GCZ;
                    log.TMT541 = Can8v11Items[46].GCZ;
                    log.TMT542 = Can8v11Items[47].GCZ;
                    log.TMT543 = Can8v11Items[48].GCZ;
                    log.TMT544 = Can8v11Items[49].GCZ;
                    log.TMT545 = Can8v11Items[50].GCZ;
                    log.TMT546 = Can8v11Items[51].GCZ;
                    log.TMT547 = Can8v11Items[52].GCZ;
                    log.TMT548 = Can8v11Items[53].GCZ;
                    log.TMT549 = Can8v11Items[54].GCZ;
                    log.TMT550 = Can8v11Items[55].GCZ;
                    log.TMT551 = Can8v11Items[56].GCZ;
                    log.TMT552 = Can8v11Items[57].GCZ;
                    log.TMT553 = Can8v11Items[58].GCZ;
                    log.TMT554 = Can8v11Items[59].GCZ;
                    log.TMT555 = Can8v11Items[60].GCZ;
                    log.TMT556 = Can8v11Items[61].GCZ;
                    log.TMT557 = Can8v11Items[62].GCZ;
                    log.TMT558 = Can8v11Items[63].GCZ;
                    log.TMT559 = Can8v11Items[64].GCZ;
                    log.TMT560 = Can8v11Items[65].GCZ;
                    log.TMT561 = Can8v11Items[66].GCZ;
                    log.TMT562 = Can8v11Items[67].GCZ;
                    log.TMT563 = Can8v11Items[68].GCZ;
                    log.TMT564 = Can8v11Items[69].GCZ;
                    log.TMT565 = Can8v11Items[70].GCZ;
                    log.TMT566 = Can8v11Items[71].GCZ;
                    log.TMT567 = Can8v11Items[72].GCZ;
                    log.TMT568 = Can8v11Items[73].GCZ;
                    log.TMT569 = Can8v11Items[74].GCZ;
                    log.TMT570 = Can8v11Items[75].GCZ;
                    log.TMT571 = Can8v11Items[76].GCZ;
                    log.TMT572 = Can8v11Items[77].GCZ;
                    log.TMT573 = Can8v11Items[78].GCZ;
                    log.TMT574 = Can8v11Items[79].GCZ;
                    log.TMT575 = Can8v11Items[80].GCZ;
                    log.TMT576 = Can8v11Items[81].GCZ;
                    log.TMT577 = Can8v11Items[82].GCZ;
                    log.TMT578 = Can8v11Items[83].GCZ;
                    log.TMT579 = Can8v11Items[84].GCZ;
                    log.TMT580 = Can8v11Items[85].GCZ;
                    log.TMT581 = Can8v11Items[86].GCZ;
                    log.TMT582 = Can8v11Items[87].GCZ;
                    log.TMT583 = Can8v11Items[88].GCZ;
                    log.TMT584 = Can8v11Items[89].GCZ;
                    log.TMT585 = Can8v11Items[90].GCZ;
                    log.TMT586 = Can8v11Items[91].GCZ;
                    log.TMT587 = Can8v11Items[92].GCZ;
                    log.TMT588 = Can8v11Items[93].GCZ;
                    log.TMT589 = Can8v11Items[94].GCZ;
                    log.TMT590 = Can8v11Items[95].GCZ;
                    log.TMT591 = Can8v11Items[96].GCZ;
                    log.TMT592 = Can8v11Items[97].GCZ;
                    log.TMT593 = Can8v11Items[98].GCZ;





                    log.Time = DateTime.Now;
                    _canlog5v11Service.SaveAsync(log);
                }
                else if (apidysz == "010A")
                {
                    Can12v11Items = _can12v11Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX4V11"));//Can12v6 标定包 CA
                                                                                                            //获取实时显示CA
                    var can12v11Item = Can12v11Items.Last();


                    if (binDataString.Length < (can12v11Item.bitsLength + can12v11Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can12v11Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        var a2 = "";//判断符号位
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");

                        item.YSZ16 = ysz16;

                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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



                        item.Time = DateTime.Now;
                    }
                    // 批量更新数据库
                    _can12v11Service.Update(Can12v11Items);
                    //存储历史LOG记录

                    Canlog7v11Entity log = new();

                    log.APID_010A = Can12v11Items[2].GCZ;
                    log.FRA_LEN_010A = Can12v11Items[1].GCZ;
                    log.TAPID_010A = Can12v11Items[2].GCZ;
                    log.SCNTC_010A = Can12v11Items[3].GCZ;
                    log.SCNT_010A = Can12v11Items[4].GCZ;
                    log.LEN_010A = Can12v11Items[5].GCZ;
                    log.TMT901 = Can12v11Items[6].GCZ;
                    log.TMT902 = Can12v11Items[7].GCZ;
                    log.TMT903 = Can12v11Items[8].GCZ;
                    log.TMT904 = Can12v11Items[9].GCZ;
                    log.TMT905 = Can12v11Items[10].GCZ;
                    log.TMT906 = Can12v11Items[11].GCZ;
                    log.TMT907 = Can12v11Items[12].GCZ;
                    log.TMT908 = Can12v11Items[13].GCZ;
                    log.TMT909 = Can12v11Items[14].GCZ;
                    log.TMT910 = Can12v11Items[15].GCZ;
                    log.TMT911 = Can12v11Items[16].GCZ;
                    log.TMT912 = Can12v11Items[17].GCZ;
                    log.TMT913 = Can12v11Items[18].GCZ;
                    log.TMT914 = Can12v11Items[19].GCZ;
                    log.TMT915 = Can12v11Items[20].GCZ;
                    log.TMT916 = Can12v11Items[21].GCZ;
                    log.TMT917 = Can12v11Items[22].GCZ;
                    log.TMT918 = Can12v11Items[23].GCZ;
                    log.TMT919 = Can12v11Items[24].GCZ;
                    log.TMT920 = Can12v11Items[25].GCZ;
                    log.TMT921 = Can12v11Items[26].GCZ;
                    log.TMT922 = Can12v11Items[27].GCZ;
                    log.TMT923 = Can12v11Items[28].GCZ;
                    log.TMT924 = Can12v11Items[29].GCZ;
                    log.TMT925 = Can12v11Items[30].GCZ;
                    log.TMT926 = Can12v11Items[31].GCZ;
                    log.TMT927 = Can12v11Items[32].GCZ;
                    log.TMT928 = Can12v11Items[33].GCZ;
                    log.TMT929 = Can12v11Items[34].GCZ;
                    log.TMT930 = Can12v11Items[35].GCZ;
                    log.TMT931 = Can12v11Items[36].GCZ;
                    log.TMT932 = Can12v11Items[37].GCZ;
                    log.TMT933 = Can12v11Items[38].GCZ;
                    log.TMT934 = Can12v11Items[39].GCZ;
                    log.TMT935 = Can12v11Items[40].GCZ;
                    log.TMT936 = Can12v11Items[41].GCZ;
                    log.TMT937 = Can12v11Items[42].GCZ;
                    log.TMT938 = Can12v11Items[43].GCZ;
                    log.TMT939 = Can12v11Items[44].GCZ;



                    log.Time = DateTime.Now;
                    _canlog7v11Service.SaveAsync(log);
                }
                else if (apidysz == "010B")
                {
                    Can9v11Items = _can9v11Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX3V11"));//Can9v11 标定包 CA
                                                                                                          //获取实时显示CA
                    var can9v11Item = Can9v11Items.Last();


                    if (binDataString.Length < (can9v11Item.bitsLength + can9v11Item.bitsStart))
                    {
                        return;
                    }

                    foreach (var item in Can9v11Items)
                    {
                        var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                        var a2 = "";//判断符号位
                        string ysz16 = Convert.ToInt32(a1, 2).ToString("X");

                        item.YSZ16 = ysz16;

                        var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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



                        item.Time = DateTime.Now;
                    }
                    // 批量更新数据库
                    _can9v11Service.Update(Can9v11Items);
                    //存储历史LOG记录

                    Canlog6v11Entity log = new();


                    log.APID_010B = Can9v11Items[2].GCZ;
                    log.FRA_LEN_010B = Can9v11Items[1].GCZ;
                    log.TAPID_010B = Can9v11Items[2].GCZ;
                    log.SCNTC_010B = Can9v11Items[3].GCZ;
                    log.SCNT_010B = Can9v11Items[4].GCZ;
                    log.LEN_010B = Can9v11Items[5].GCZ;
                    log.TMT1001 = Can9v11Items[6].GCZ;
                    log.TMT1002 = Can9v11Items[7].GCZ;
                    log.TMT1003 = Can9v11Items[8].GCZ;
                    log.TMT1004 = Can9v11Items[9].GCZ;
                    log.TMT1005 = Can9v11Items[10].GCZ;
                    log.TMT1006 = Can9v11Items[11].GCZ;
                    log.TMT1007 = Can9v11Items[12].GCZ;
                    log.TMT1008 = Can9v11Items[13].GCZ;
                    log.TMT1009 = Can9v11Items[14].GCZ;
                    log.TMT1010 = Can9v11Items[15].GCZ;
                    log.TMT1011 = Can9v11Items[16].GCZ;
                    log.TMT1012 = Can9v11Items[17].GCZ;
                    log.TMT1013 = Can9v11Items[18].GCZ;
                    log.TMT1014 = Can9v11Items[19].GCZ;
                    log.TMT1015 = Can9v11Items[20].GCZ;
                    log.TMT1016 = Can9v11Items[21].GCZ;
                    log.TMT1017 = Can9v11Items[22].GCZ;
                    log.TMT1018 = Can9v11Items[23].GCZ;
                    log.TMT1019 = Can9v11Items[24].GCZ;
                    log.TMT1020 = Can9v11Items[25].GCZ;
                    log.TMT1021 = Can9v11Items[26].GCZ;
                    log.TMT1022 = Can9v11Items[27].GCZ;
                    log.TMT1023 = Can9v11Items[28].GCZ;
                    log.TMT1024 = Can9v11Items[29].GCZ;
                    log.TMT1025 = Can9v11Items[30].GCZ;
                    log.TMT1026 = Can9v11Items[31].GCZ;
                    log.TMT1027 = Can9v11Items[32].GCZ;
                    log.TMT1028 = Can9v11Items[33].GCZ;
                    log.TMT1029 = Can9v11Items[34].GCZ;
                    log.TMT1030 = Can9v11Items[35].GCZ;
                    log.TMT1031 = Can9v11Items[36].GCZ;
                    log.TMT1032 = Can9v11Items[37].GCZ;
                    log.TMT1033 = Can9v11Items[38].GCZ;
                    log.TMT1034 = Can9v11Items[39].GCZ;
                    log.TMT1035 = Can9v11Items[40].GCZ;
                    log.TMT1036 = Can9v11Items[41].GCZ;
                    log.TMT1037 = Can9v11Items[42].GCZ;
                    log.TMT2001 = Can9v11Items[43].GCZ;
                    log.TMT2002 = Can9v11Items[44].GCZ;
                    log.TMT2003 = Can9v11Items[45].GCZ;
                    log.TMT2004 = Can9v11Items[46].GCZ;
                    log.TMT2005 = Can9v11Items[47].GCZ;
                    log.TMT2006 = Can9v11Items[48].GCZ;
                    log.TMT2007 = Can9v11Items[49].GCZ;
                    log.TMT2008 = Can9v11Items[50].GCZ;
                    log.TMT2009 = Can9v11Items[51].GCZ;
                    log.TMT2010 = Can9v11Items[52].GCZ;
                    log.TMT2011 = Can9v11Items[53].GCZ;
                    log.TMT2012 = Can9v11Items[54].GCZ;
                    log.TMT2013 = Can9v11Items[55].GCZ;
                    log.TMT2014 = Can9v11Items[56].GCZ;
                    log.TMT2015 = Can9v11Items[57].GCZ;
                    log.TMT2016 = Can9v11Items[58].GCZ;
                    log.TMT2017 = Can9v11Items[59].GCZ;
                    log.TMT2018 = Can9v11Items[60].GCZ;
                    log.TMT2019 = Can9v11Items[61].GCZ;
                    log.TMT2020 = Can9v11Items[62].GCZ;
                    log.TMT2021 = Can9v11Items[63].GCZ;
                    log.TMT2022 = Can9v11Items[64].GCZ;
                    log.TMT2023 = Can9v11Items[65].GCZ;
                    log.TMT2024 = Can9v11Items[66].GCZ;
                    log.TMT2025 = Can9v11Items[67].GCZ;
                    log.TMT2026 = Can9v11Items[68].GCZ;
                    log.TMT2027 = Can9v11Items[69].GCZ;
                    log.TMT2028 = Can9v11Items[70].GCZ;
                    log.TMT2029 = Can9v11Items[71].GCZ;
                    log.TMT2030 = Can9v11Items[72].GCZ;
                    log.TMT2031 = Can9v11Items[73].GCZ;
                    log.TMT2032 = Can9v11Items[74].GCZ;
                    log.TMT2033 = Can9v11Items[75].GCZ;
                    log.TMT2034 = Can9v11Items[76].GCZ;
                    log.TMT2035 = Can9v11Items[77].GCZ;
                    log.TMT2036 = Can9v11Items[78].GCZ;
                    log.TMT2037 = Can9v11Items[79].GCZ;
                    log.TMT3001 = Can9v11Items[80].GCZ;
                    log.TMT3002 = Can9v11Items[81].GCZ;
                    log.TMT3003 = Can9v11Items[82].GCZ;
                    log.TMT3004 = Can9v11Items[83].GCZ;
                    log.TMT3005 = Can9v11Items[84].GCZ;
                    log.TMT3006 = Can9v11Items[85].GCZ;
                    log.TMT3007 = Can9v11Items[86].GCZ;
                    log.TMT3008 = Can9v11Items[87].GCZ;
                    log.TMT3009 = Can9v11Items[88].GCZ;
                    log.TMT3010 = Can9v11Items[89].GCZ;
                    log.TMT3011 = Can9v11Items[90].GCZ;
                    log.TMT3012 = Can9v11Items[91].GCZ;
                    log.TMT3013 = Can9v11Items[92].GCZ;
                    log.TMT3014 = Can9v11Items[93].GCZ;
                    log.TMT3015 = Can9v11Items[94].GCZ;
                    log.TMT3016 = Can9v11Items[95].GCZ;
                    log.TMT3017 = Can9v11Items[96].GCZ;
                    log.TMT3018 = Can9v11Items[97].GCZ;
                    log.TMT3019 = Can9v11Items[98].GCZ;
                    log.TMT3020 = Can9v11Items[99].GCZ;
                    log.TMT3021 = Can9v11Items[100].GCZ;
                    log.TMT3022 = Can9v11Items[101].GCZ;
                    log.TMT3023 = Can9v11Items[102].GCZ;
                    log.TMT3024 = Can9v11Items[103].GCZ;
                    log.TMT3025 = Can9v11Items[104].GCZ;
                    log.TMT3026 = Can9v11Items[105].GCZ;
                    log.TMT3027 = Can9v11Items[106].GCZ;
                    log.TMT3028 = Can9v11Items[107].GCZ;
                    log.TMT3029 = Can9v11Items[108].GCZ;
                    log.TMT3030 = Can9v11Items[109].GCZ;
                    log.TMT3031 = Can9v11Items[110].GCZ;
                    log.TMT3032 = Can9v11Items[111].GCZ;
                    log.TMT3033 = Can9v11Items[112].GCZ;
                    log.TMT3034 = Can9v11Items[113].GCZ;
                    log.TMT3035 = Can9v11Items[114].GCZ;
                    log.TMT3036 = Can9v11Items[115].GCZ;
                    log.TMT3037 = Can9v11Items[116].GCZ;
                    log.TMT4001 = Can9v11Items[117].GCZ;
                    log.TMT4002 = Can9v11Items[118].GCZ;
                    log.TMT4003 = Can9v11Items[119].GCZ;
                    log.TMT4004 = Can9v11Items[120].GCZ;
                    log.TMT4005 = Can9v11Items[121].GCZ;
                    log.TMT4006 = Can9v11Items[122].GCZ;
                    log.TMT4007 = Can9v11Items[123].GCZ;
                    log.TMT4008 = Can9v11Items[124].GCZ;
                    log.TMT4009 = Can9v11Items[125].GCZ;
                    log.TMT4010 = Can9v11Items[126].GCZ;
                    log.TMT4011 = Can9v11Items[127].GCZ;
                    log.TMT4012 = Can9v11Items[128].GCZ;
                    log.TMT4013 = Can9v11Items[129].GCZ;
                    log.TMT4014 = Can9v11Items[130].GCZ;
                    log.TMT4015 = Can9v11Items[131].GCZ;
                    log.TMT4016 = Can9v11Items[132].GCZ;
                    log.TMT4017 = Can9v11Items[133].GCZ;
                    log.TMT4018 = Can9v11Items[134].GCZ;
                    log.TMT4019 = Can9v11Items[135].GCZ;
                    log.TMT4020 = Can9v11Items[136].GCZ;
                    log.TMT4021 = Can9v11Items[137].GCZ;
                    log.TMT4022 = Can9v11Items[138].GCZ;
                    log.TMT4023 = Can9v11Items[139].GCZ;
                    log.TMT4024 = Can9v11Items[140].GCZ;
                    log.TMT4025 = Can9v11Items[141].GCZ;
                    log.TMT4026 = Can9v11Items[142].GCZ;
                    log.TMT4027 = Can9v11Items[143].GCZ;
                    log.TMT4028 = Can9v11Items[144].GCZ;
                    log.TMT4029 = Can9v11Items[145].GCZ;
                    log.TMT4030 = Can9v11Items[146].GCZ;
                    log.TMT4031 = Can9v11Items[147].GCZ;
                    log.TMT4032 = Can9v11Items[148].GCZ;
                    log.TMT4033 = Can9v11Items[149].GCZ;
                    log.TMT4034 = Can9v11Items[150].GCZ;
                    log.TMT4035 = Can9v11Items[151].GCZ;
                    log.TMT4036 = Can9v11Items[152].GCZ;
                    log.TMT4037 = Can9v11Items[153].GCZ;
                    log.TMT5001 = Can9v11Items[154].GCZ;
                    log.TMT5002 = Can9v11Items[155].GCZ;
                    log.TMT5003 = Can9v11Items[156].GCZ;
                    log.TMT5004 = Can9v11Items[157].GCZ;
                    log.TMT5005 = Can9v11Items[158].GCZ;
                    log.TMT5006 = Can9v11Items[159].GCZ;
                    log.TMT5007 = Can9v11Items[160].GCZ;
                    log.TMT5008 = Can9v11Items[161].GCZ;
                    log.TMT5009 = Can9v11Items[162].GCZ;
                    log.TMT5010 = Can9v11Items[163].GCZ;
                    log.TMT5011 = Can9v11Items[164].GCZ;
                    log.TMT5012 = Can9v11Items[165].GCZ;
                    log.TMT5013 = Can9v11Items[166].GCZ;
                    log.TMT5014 = Can9v11Items[167].GCZ;
                    log.TMT5015 = Can9v11Items[168].GCZ;
                    log.TMT5016 = Can9v11Items[169].GCZ;
                    log.TMT5017 = Can9v11Items[170].GCZ;
                    log.TMT5018 = Can9v11Items[171].GCZ;
                    log.TMT5019 = Can9v11Items[172].GCZ;
                    log.TMT5020 = Can9v11Items[173].GCZ;
                    log.TMT5021 = Can9v11Items[174].GCZ;
                    log.TMT5022 = Can9v11Items[175].GCZ;
                    log.TMT5023 = Can9v11Items[176].GCZ;
                    log.TMT5024 = Can9v11Items[177].GCZ;
                    log.TMT5025 = Can9v11Items[178].GCZ;
                    log.TMT5026 = Can9v11Items[179].GCZ;
                    log.TMT5027 = Can9v11Items[180].GCZ;
                    log.TMT5028 = Can9v11Items[181].GCZ;
                    log.TMT5029 = Can9v11Items[182].GCZ;
                    log.TMT5030 = Can9v11Items[183].GCZ;
                    log.TMT5031 = Can9v11Items[184].GCZ;
                    log.TMT5032 = Can9v11Items[185].GCZ;
                    log.TMT5033 = Can9v11Items[186].GCZ;
                    log.TMT5034 = Can9v11Items[187].GCZ;
                    log.TMT5035 = Can9v11Items[188].GCZ;
                    log.TMT5036 = Can9v11Items[189].GCZ;
                    log.TMT5037 = Can9v11Items[190].GCZ;
                    log.TMT6001 = Can9v11Items[191].GCZ;
                    log.TMT6002 = Can9v11Items[192].GCZ;
                    log.TMT6003 = Can9v11Items[193].GCZ;
                    log.TMT6004 = Can9v11Items[194].GCZ;
                    log.TMT6005 = Can9v11Items[195].GCZ;
                    log.TMT6006 = Can9v11Items[196].GCZ;
                    log.TMT6007 = Can9v11Items[197].GCZ;
                    log.TMT6008 = Can9v11Items[198].GCZ;
                    log.TMT6009 = Can9v11Items[199].GCZ;
                    log.TMT6010 = Can9v11Items[200].GCZ;
                    log.TMT6011 = Can9v11Items[201].GCZ;
                    log.TMT6012 = Can9v11Items[202].GCZ;
                    log.TMT6013 = Can9v11Items[203].GCZ;
                    log.TMT6014 = Can9v11Items[204].GCZ;
                    log.TMT6015 = Can9v11Items[205].GCZ;
                    log.TMT6016 = Can9v11Items[206].GCZ;
                    log.TMT6017 = Can9v11Items[207].GCZ;
                    log.TMT6018 = Can9v11Items[208].GCZ;
                    log.TMT6019 = Can9v11Items[209].GCZ;
                    log.TMT6020 = Can9v11Items[210].GCZ;
                    log.TMT6021 = Can9v11Items[211].GCZ;
                    log.TMT6022 = Can9v11Items[212].GCZ;
                    log.TMT6023 = Can9v11Items[213].GCZ;
                    log.TMT6024 = Can9v11Items[214].GCZ;
                    log.TMT6025 = Can9v11Items[215].GCZ;
                    log.TMT6026 = Can9v11Items[216].GCZ;
                    log.TMT6027 = Can9v11Items[217].GCZ;
                    log.TMT6028 = Can9v11Items[218].GCZ;
                    log.TMT6029 = Can9v11Items[219].GCZ;
                    log.TMT6030 = Can9v11Items[220].GCZ;
                    log.TMT6031 = Can9v11Items[221].GCZ;
                    log.TMT6032 = Can9v11Items[222].GCZ;
                    log.TMT6033 = Can9v11Items[223].GCZ;
                    log.TMT6034 = Can9v11Items[224].GCZ;
                    log.TMT6035 = Can9v11Items[225].GCZ;
                    log.TMT6036 = Can9v11Items[226].GCZ;
                    log.TMT6037 = Can9v11Items[227].GCZ;
                    log.TMT7001 = Can9v11Items[228].GCZ;
                    log.TMT7002 = Can9v11Items[229].GCZ;
                    log.TMT7003 = Can9v11Items[230].GCZ;
                    log.TMT7004 = Can9v11Items[231].GCZ;
                    log.TMT7005 = Can9v11Items[232].GCZ;
                    log.TMT7006 = Can9v11Items[233].GCZ;
                    log.TMT7007 = Can9v11Items[234].GCZ;
                    log.TMT7008 = Can9v11Items[235].GCZ;
                    log.TMT7009 = Can9v11Items[236].GCZ;
                    log.TMT7010 = Can9v11Items[237].GCZ;
                    log.TMT7011 = Can9v11Items[238].GCZ;
                    log.TMT7012 = Can9v11Items[239].GCZ;
                    log.TMT7013 = Can9v11Items[240].GCZ;
                    log.TMT7014 = Can9v11Items[241].GCZ;
                    log.TMT7015 = Can9v11Items[242].GCZ;
                    log.TMT7016 = Can9v11Items[243].GCZ;
                    log.TMT7017 = Can9v11Items[244].GCZ;
                    log.TMT7018 = Can9v11Items[245].GCZ;
                    log.TMT7019 = Can9v11Items[246].GCZ;
                    log.TMT7020 = Can9v11Items[247].GCZ;
                    log.TMT7021 = Can9v11Items[248].GCZ;
                    log.TMT7022 = Can9v11Items[249].GCZ;
                    log.TMT7023 = Can9v11Items[250].GCZ;
                    log.TMT7024 = Can9v11Items[251].GCZ;
                    log.TMT7025 = Can9v11Items[252].GCZ;
                    log.TMT7026 = Can9v11Items[253].GCZ;
                    log.TMT7027 = Can9v11Items[254].GCZ;
                    log.TMT7028 = Can9v11Items[255].GCZ;
                    log.TMT7029 = Can9v11Items[256].GCZ;
                    log.TMT7030 = Can9v11Items[257].GCZ;
                    log.TMT7031 = Can9v11Items[258].GCZ;
                    log.TMT7032 = Can9v11Items[259].GCZ;
                    log.TMT7033 = Can9v11Items[260].GCZ;
                    log.TMT7034 = Can9v11Items[261].GCZ;
                    log.TMT7035 = Can9v11Items[262].GCZ;
                    log.TMT7036 = Can9v11Items[263].GCZ;
                    log.TMT7037 = Can9v11Items[264].GCZ;
                    log.TMT8001 = Can9v11Items[265].GCZ;
                    log.TMT8002 = Can9v11Items[266].GCZ;
                    log.TMT8003 = Can9v11Items[267].GCZ;
                    log.TMT8004 = Can9v11Items[268].GCZ;
                    log.TMT8005 = Can9v11Items[269].GCZ;
                    log.TMT8006 = Can9v11Items[270].GCZ;
                    log.TMT8007 = Can9v11Items[271].GCZ;
                    log.TMT8008 = Can9v11Items[272].GCZ;
                    log.TMT8009 = Can9v11Items[273].GCZ;
                    log.TMT8010 = Can9v11Items[274].GCZ;
                    log.TMT8011 = Can9v11Items[275].GCZ;
                    log.TMT8012 = Can9v11Items[276].GCZ;
                    log.TMT8013 = Can9v11Items[277].GCZ;
                    log.TMT8014 = Can9v11Items[278].GCZ;
                    log.TMT8015 = Can9v11Items[279].GCZ;
                    log.TMT8016 = Can9v11Items[280].GCZ;
                    log.TMT8017 = Can9v11Items[281].GCZ;
                    log.TMT8018 = Can9v11Items[282].GCZ;
                    log.TMT8019 = Can9v11Items[283].GCZ;
                    log.TMT8020 = Can9v11Items[284].GCZ;
                    log.TMT8021 = Can9v11Items[285].GCZ;
                    log.TMT8022 = Can9v11Items[286].GCZ;
                    log.TMT8023 = Can9v11Items[287].GCZ;
                    log.TMT8024 = Can9v11Items[288].GCZ;
                    log.TMT8025 = Can9v11Items[289].GCZ;
                    log.TMT8026 = Can9v11Items[290].GCZ;
                    log.TMT8027 = Can9v11Items[291].GCZ;
                    log.TMT8028 = Can9v11Items[292].GCZ;
                    log.TMT8029 = Can9v11Items[293].GCZ;
                    log.TMT8030 = Can9v11Items[294].GCZ;
                    log.TMT8031 = Can9v11Items[295].GCZ;
                    log.TMT8032 = Can9v11Items[296].GCZ;
                    log.TMT8033 = Can9v11Items[297].GCZ;
                    log.TMT8034 = Can9v11Items[298].GCZ;
                    log.TMT8035 = Can9v11Items[299].GCZ;
                    log.TMT8036 = Can9v11Items[300].GCZ;
                    log.TMT8037 = Can9v11Items[301].GCZ;
                    log.TMT9001 = Can9v11Items[302].GCZ;
                    log.TMT9002 = Can9v11Items[303].GCZ;
                    log.TMT9003 = Can9v11Items[304].GCZ;
                    log.TMT9004 = Can9v11Items[305].GCZ;
                    log.TMT9005 = Can9v11Items[306].GCZ;
                    log.TMT9006 = Can9v11Items[307].GCZ;
                    log.TMT9007 = Can9v11Items[308].GCZ;
                    log.TMT9008 = Can9v11Items[309].GCZ;
                    log.TMT9009 = Can9v11Items[310].GCZ;
                    log.TMT9010 = Can9v11Items[311].GCZ;
                    log.TMT9011 = Can9v11Items[312].GCZ;
                    log.TMT9012 = Can9v11Items[313].GCZ;
                    log.TMT9013 = Can9v11Items[314].GCZ;
                    log.TMT9014 = Can9v11Items[315].GCZ;
                    log.TMT9015 = Can9v11Items[316].GCZ;
                    log.TMT9016 = Can9v11Items[317].GCZ;
                    log.TMT9017 = Can9v11Items[318].GCZ;
                    log.TMT9018 = Can9v11Items[319].GCZ;
                    log.TMT9019 = Can9v11Items[320].GCZ;
                    log.TMT9020 = Can9v11Items[321].GCZ;
                    log.TMT9021 = Can9v11Items[322].GCZ;
                    log.TMT9022 = Can9v11Items[323].GCZ;
                    log.TMT9023 = Can9v11Items[324].GCZ;
                    log.TMT9024 = Can9v11Items[325].GCZ;
                    log.TMT9025 = Can9v11Items[326].GCZ;
                    log.TMT9026 = Can9v11Items[327].GCZ;
                    log.TMT9027 = Can9v11Items[328].GCZ;
                    log.TMT9028 = Can9v11Items[329].GCZ;
                    log.TMT9029 = Can9v11Items[330].GCZ;
                    log.TMT9030 = Can9v11Items[331].GCZ;
                    log.TMT9031 = Can9v11Items[332].GCZ;
                    log.TMT9032 = Can9v11Items[333].GCZ;
                    log.TMT9033 = Can9v11Items[334].GCZ;
                    log.TMT9034 = Can9v11Items[335].GCZ;
                    log.TMT9035 = Can9v11Items[336].GCZ;
                    log.TMT9036 = Can9v11Items[337].GCZ;
                    log.TMT9037 = Can9v11Items[338].GCZ;
                    log.TMT10001 = Can9v11Items[339].GCZ;
                    log.TMT10002 = Can9v11Items[340].GCZ;
                    log.TMT10003 = Can9v11Items[341].GCZ;
                    log.TMT10004 = Can9v11Items[342].GCZ;
                    log.TMT10005 = Can9v11Items[343].GCZ;
                    log.TMT10006 = Can9v11Items[344].GCZ;
                    log.TMT10007 = Can9v11Items[345].GCZ;
                    log.TMT10008 = Can9v11Items[346].GCZ;
                    log.TMT10009 = Can9v11Items[347].GCZ;
                    log.TMT10010 = Can9v11Items[348].GCZ;
                    log.TMT10011 = Can9v11Items[349].GCZ;
                    log.TMT10012 = Can9v11Items[350].GCZ;
                    log.TMT10013 = Can9v11Items[351].GCZ;
                    log.TMT10014 = Can9v11Items[352].GCZ;
                    log.TMT10015 = Can9v11Items[353].GCZ;
                    log.TMT10016 = Can9v11Items[354].GCZ;
                    log.TMT10017 = Can9v11Items[355].GCZ;
                    log.TMT10018 = Can9v11Items[356].GCZ;
                    log.TMT10019 = Can9v11Items[357].GCZ;
                    log.TMT10020 = Can9v11Items[358].GCZ;
                    log.TMT10021 = Can9v11Items[359].GCZ;
                    log.TMT10022 = Can9v11Items[360].GCZ;
                    log.TMT10023 = Can9v11Items[361].GCZ;
                    log.TMT10024 = Can9v11Items[362].GCZ;
                    log.TMT10025 = Can9v11Items[363].GCZ;
                    log.TMT10026 = Can9v11Items[364].GCZ;
                    log.TMT10027 = Can9v11Items[365].GCZ;
                    log.TMT10028 = Can9v11Items[366].GCZ;
                    log.TMT10029 = Can9v11Items[367].GCZ;
                    log.TMT10030 = Can9v11Items[368].GCZ;
                    log.TMT10031 = Can9v11Items[369].GCZ;
                    log.TMT10032 = Can9v11Items[370].GCZ;
                    log.TMT10033 = Can9v11Items[371].GCZ;
                    log.TMT10034 = Can9v11Items[372].GCZ;
                    log.TMT10035 = Can9v11Items[373].GCZ;
                    log.TMT10036 = Can9v11Items[374].GCZ;
                    log.TMT10037 = Can9v11Items[375].GCZ;
                    log.TMT11001 = Can9v11Items[376].GCZ;
                    log.TMT11002 = Can9v11Items[377].GCZ;
                    log.TMT11003 = Can9v11Items[378].GCZ;
                    log.TMT11004 = Can9v11Items[379].GCZ;
                    log.TMT11005 = Can9v11Items[380].GCZ;
                    log.TMT11006 = Can9v11Items[381].GCZ;
                    log.TMT11007 = Can9v11Items[382].GCZ;
                    log.TMT11008 = Can9v11Items[383].GCZ;
                    log.TMT11009 = Can9v11Items[384].GCZ;
                    log.TMT11010 = Can9v11Items[385].GCZ;
                    log.TMT11011 = Can9v11Items[386].GCZ;
                    log.TMT11012 = Can9v11Items[387].GCZ;
                    log.TMT11013 = Can9v11Items[388].GCZ;
                    log.TMT11014 = Can9v11Items[389].GCZ;
                    log.TMT11015 = Can9v11Items[390].GCZ;
                    log.TMT11016 = Can9v11Items[391].GCZ;
                    log.TMT11017 = Can9v11Items[392].GCZ;
                    log.TMT11018 = Can9v11Items[393].GCZ;
                    log.TMT11019 = Can9v11Items[394].GCZ;
                    log.TMT11020 = Can9v11Items[395].GCZ;
                    log.TMT11021 = Can9v11Items[396].GCZ;
                    log.TMT11022 = Can9v11Items[397].GCZ;
                    log.TMT11023 = Can9v11Items[398].GCZ;
                    log.TMT11024 = Can9v11Items[399].GCZ;
                    log.TMT11025 = Can9v11Items[400].GCZ;
                    log.TMT11026 = Can9v11Items[401].GCZ;
                    log.TMT11027 = Can9v11Items[402].GCZ;
                    log.TMT11028 = Can9v11Items[403].GCZ;
                    log.TMT11029 = Can9v11Items[404].GCZ;
                    log.TMT11030 = Can9v11Items[405].GCZ;
                    log.TMT11031 = Can9v11Items[406].GCZ;
                    log.TMT11032 = Can9v11Items[407].GCZ;
                    log.TMT11033 = Can9v11Items[408].GCZ;
                    log.TMT11034 = Can9v11Items[409].GCZ;
                    log.TMT11035 = Can9v11Items[410].GCZ;
                    log.TMT11036 = Can9v11Items[411].GCZ;
                    log.TMT11037 = Can9v11Items[412].GCZ;
                    log.TMT12001 = Can9v11Items[413].GCZ;
                    log.TMT12002 = Can9v11Items[414].GCZ;
                    log.TMT12003 = Can9v11Items[415].GCZ;
                    log.TMT12004 = Can9v11Items[416].GCZ;
                    log.TMT12005 = Can9v11Items[417].GCZ;
                    log.TMT12006 = Can9v11Items[418].GCZ;
                    log.TMT12007 = Can9v11Items[419].GCZ;
                    log.TMT12008 = Can9v11Items[420].GCZ;
                    log.TMT12009 = Can9v11Items[421].GCZ;
                    log.TMT12010 = Can9v11Items[422].GCZ;
                    log.TMT12011 = Can9v11Items[423].GCZ;
                    log.TMT12012 = Can9v11Items[424].GCZ;
                    log.TMT12013 = Can9v11Items[425].GCZ;
                    log.TMT12014 = Can9v11Items[426].GCZ;
                    log.TMT12015 = Can9v11Items[427].GCZ;
                    log.TMT12016 = Can9v11Items[428].GCZ;
                    log.TMT12017 = Can9v11Items[429].GCZ;
                    log.TMT12018 = Can9v11Items[430].GCZ;
                    log.TMT12019 = Can9v11Items[431].GCZ;
                    log.TMT12020 = Can9v11Items[432].GCZ;
                    log.TMT12021 = Can9v11Items[433].GCZ;
                    log.TMT12022 = Can9v11Items[434].GCZ;
                    log.TMT12023 = Can9v11Items[435].GCZ;
                    log.TMT12024 = Can9v11Items[436].GCZ;
                    log.TMT12025 = Can9v11Items[437].GCZ;
                    log.TMT12026 = Can9v11Items[438].GCZ;
                    log.TMT12027 = Can9v11Items[439].GCZ;
                    log.TMT12028 = Can9v11Items[440].GCZ;
                    log.TMT12029 = Can9v11Items[441].GCZ;
                    log.TMT12030 = Can9v11Items[442].GCZ;
                    log.TMT12031 = Can9v11Items[443].GCZ;
                    log.TMT12032 = Can9v11Items[444].GCZ;
                    log.TMT12033 = Can9v11Items[445].GCZ;
                    log.TMT12034 = Can9v11Items[446].GCZ;
                    log.TMT12035 = Can9v11Items[447].GCZ;
                    log.TMT12036 = Can9v11Items[448].GCZ;
                    log.TMT12037 = Can9v11Items[449].GCZ;
                    log.TMT13001 = Can9v11Items[450].GCZ;
                    log.TMT13002 = Can9v11Items[451].GCZ;
                    log.TMT13003 = Can9v11Items[452].GCZ;
                    log.TMT13004 = Can9v11Items[453].GCZ;
                    log.TMT13005 = Can9v11Items[454].GCZ;
                    log.TMT13006 = Can9v11Items[455].GCZ;
                    log.TMT13007 = Can9v11Items[456].GCZ;
                    log.TMT13008 = Can9v11Items[457].GCZ;
                    log.TMT13009 = Can9v11Items[458].GCZ;
                    log.TMT13010 = Can9v11Items[459].GCZ;
                    log.TMT13011 = Can9v11Items[460].GCZ;
                    log.TMT13012 = Can9v11Items[461].GCZ;
                    log.TMT13013 = Can9v11Items[462].GCZ;
                    log.TMT13014 = Can9v11Items[463].GCZ;
                    log.TMT13015 = Can9v11Items[464].GCZ;
                    log.TMT13016 = Can9v11Items[465].GCZ;
                    log.TMT13017 = Can9v11Items[466].GCZ;
                    log.TMT13018 = Can9v11Items[467].GCZ;
                    log.TMT13019 = Can9v11Items[468].GCZ;
                    log.TMT13020 = Can9v11Items[469].GCZ;
                    log.TMT13021 = Can9v11Items[470].GCZ;
                    log.TMT13022 = Can9v11Items[471].GCZ;
                    log.TMT13023 = Can9v11Items[472].GCZ;
                    log.TMT13024 = Can9v11Items[473].GCZ;
                    log.TMT13025 = Can9v11Items[474].GCZ;
                    log.TMT13026 = Can9v11Items[475].GCZ;
                    log.TMT13027 = Can9v11Items[476].GCZ;
                    log.TMT13028 = Can9v11Items[477].GCZ;
                    log.TMT13029 = Can9v11Items[478].GCZ;
                    log.TMT13030 = Can9v11Items[479].GCZ;
                    log.TMT13031 = Can9v11Items[480].GCZ;
                    log.TMT13032 = Can9v11Items[481].GCZ;
                    log.TMT13033 = Can9v11Items[482].GCZ;
                    log.TMT13034 = Can9v11Items[483].GCZ;
                    log.TMT13035 = Can9v11Items[484].GCZ;
                    log.TMT13036 = Can9v11Items[485].GCZ;
                    log.TMT13037 = Can9v11Items[486].GCZ;
                    log.TMT14001 = Can9v11Items[487].GCZ;
                    log.TMT14002 = Can9v11Items[488].GCZ;
                    log.TMT14003 = Can9v11Items[489].GCZ;
                    log.TMT14004 = Can9v11Items[490].GCZ;
                    log.TMT14005 = Can9v11Items[491].GCZ;
                    log.TMT14006 = Can9v11Items[492].GCZ;
                    log.TMT14007 = Can9v11Items[493].GCZ;
                    log.TMT14008 = Can9v11Items[494].GCZ;
                    log.TMT14009 = Can9v11Items[495].GCZ;
                    log.TMT14010 = Can9v11Items[496].GCZ;
                    log.TMT14011 = Can9v11Items[497].GCZ;
                    log.TMT14012 = Can9v11Items[498].GCZ;
                    log.TMT14013 = Can9v11Items[499].GCZ;
                    log.TMT14014 = Can9v11Items[500].GCZ;
                    log.TMT14015 = Can9v11Items[501].GCZ;
                    log.TMT14016 = Can9v11Items[502].GCZ;
                    log.TMT14017 = Can9v11Items[503].GCZ;
                    log.TMT14018 = Can9v11Items[504].GCZ;
                    log.TMT14019 = Can9v11Items[505].GCZ;
                    log.TMT14020 = Can9v11Items[506].GCZ;
                    log.TMT14021 = Can9v11Items[507].GCZ;
                    log.TMT14022 = Can9v11Items[508].GCZ;
                    log.TMT14023 = Can9v11Items[509].GCZ;
                    log.TMT14024 = Can9v11Items[510].GCZ;
                    log.TMT14025 = Can9v11Items[511].GCZ;
                    log.TMT14026 = Can9v11Items[512].GCZ;
                    log.TMT14027 = Can9v11Items[513].GCZ;
                    log.TMT14028 = Can9v11Items[514].GCZ;
                    log.TMT14029 = Can9v11Items[515].GCZ;
                    log.TMT14030 = Can9v11Items[516].GCZ;
                    log.TMT14031 = Can9v11Items[517].GCZ;
                    log.TMT14032 = Can9v11Items[518].GCZ;
                    log.TMT14033 = Can9v11Items[519].GCZ;
                    log.TMT14034 = Can9v11Items[520].GCZ;
                    log.TMT14035 = Can9v11Items[521].GCZ;
                    log.TMT14036 = Can9v11Items[522].GCZ;
                    log.TMT14037 = Can9v11Items[523].GCZ;
                    log.TMT15001 = Can9v11Items[524].GCZ;
                    log.TMT15002 = Can9v11Items[525].GCZ;
                    log.TMT15003 = Can9v11Items[526].GCZ;
                    log.TMT15004 = Can9v11Items[527].GCZ;
                    log.TMT15005 = Can9v11Items[528].GCZ;
                    log.TMT15006 = Can9v11Items[529].GCZ;
                    log.TMT15007 = Can9v11Items[530].GCZ;
                    log.TMT15008 = Can9v11Items[531].GCZ;
                    log.TMT15009 = Can9v11Items[532].GCZ;
                    log.TMT15010 = Can9v11Items[533].GCZ;
                    log.TMT15011 = Can9v11Items[534].GCZ;
                    log.TMT15012 = Can9v11Items[535].GCZ;
                    log.TMT15013 = Can9v11Items[536].GCZ;
                    log.TMT15014 = Can9v11Items[537].GCZ;
                    log.TMT15015 = Can9v11Items[538].GCZ;
                    log.TMT15016 = Can9v11Items[539].GCZ;
                    log.TMT15017 = Can9v11Items[540].GCZ;
                    log.TMT15018 = Can9v11Items[541].GCZ;
                    log.TMT15019 = Can9v11Items[542].GCZ;
                    log.TMT15020 = Can9v11Items[543].GCZ;
                    log.TMT15021 = Can9v11Items[544].GCZ;
                    log.TMT15022 = Can9v11Items[545].GCZ;
                    log.TMT15023 = Can9v11Items[546].GCZ;
                    log.TMT15024 = Can9v11Items[547].GCZ;
                    log.TMT15025 = Can9v11Items[548].GCZ;
                    log.TMT15026 = Can9v11Items[549].GCZ;
                    log.TMT15027 = Can9v11Items[550].GCZ;
                    log.TMT15028 = Can9v11Items[551].GCZ;
                    log.TMT15029 = Can9v11Items[552].GCZ;
                    log.TMT15030 = Can9v11Items[553].GCZ;
                    log.TMT15031 = Can9v11Items[554].GCZ;
                    log.TMT15032 = Can9v11Items[555].GCZ;
                    log.TMT15033 = Can9v11Items[556].GCZ;
                    log.TMT15034 = Can9v11Items[557].GCZ;
                    log.TMT15035 = Can9v11Items[558].GCZ;
                    log.TMT15036 = Can9v11Items[559].GCZ;
                    log.TMT15037 = Can9v11Items[560].GCZ;
                    log.TMT16001 = Can9v11Items[561].GCZ;
                    log.TMT16002 = Can9v11Items[562].GCZ;
                    log.TMT16003 = Can9v11Items[563].GCZ;
                    log.TMT16004 = Can9v11Items[564].GCZ;
                    log.TMT16005 = Can9v11Items[565].GCZ;
                    log.TMT16006 = Can9v11Items[566].GCZ;
                    log.TMT16007 = Can9v11Items[567].GCZ;
                    log.TMT16008 = Can9v11Items[568].GCZ;
                    log.TMT16009 = Can9v11Items[569].GCZ;
                    log.TMT16010 = Can9v11Items[570].GCZ;
                    log.TMT16011 = Can9v11Items[571].GCZ;
                    log.TMT16012 = Can9v11Items[572].GCZ;
                    log.TMT16013 = Can9v11Items[573].GCZ;
                    log.TMT16014 = Can9v11Items[574].GCZ;
                    log.TMT16015 = Can9v11Items[575].GCZ;
                    log.TMT16016 = Can9v11Items[576].GCZ;
                    log.TMT16017 = Can9v11Items[577].GCZ;
                    log.TMT16018 = Can9v11Items[578].GCZ;
                    log.TMT16019 = Can9v11Items[579].GCZ;
                    log.TMT16020 = Can9v11Items[580].GCZ;
                    log.TMT16021 = Can9v11Items[581].GCZ;
                    log.TMT16022 = Can9v11Items[582].GCZ;
                    log.TMT16023 = Can9v11Items[583].GCZ;
                    log.TMT16024 = Can9v11Items[584].GCZ;
                    log.TMT16025 = Can9v11Items[585].GCZ;
                    log.TMT16026 = Can9v11Items[586].GCZ;
                    log.TMT16027 = Can9v11Items[587].GCZ;
                    log.TMT16028 = Can9v11Items[588].GCZ;
                    log.TMT16029 = Can9v11Items[589].GCZ;
                    log.TMT16030 = Can9v11Items[590].GCZ;
                    log.TMT16031 = Can9v11Items[591].GCZ;
                    log.TMT16032 = Can9v11Items[592].GCZ;
                    log.TMT16033 = Can9v11Items[593].GCZ;
                    log.TMT16034 = Can9v11Items[594].GCZ;
                    log.TMT16035 = Can9v11Items[595].GCZ;
                    log.TMT16036 = Can9v11Items[596].GCZ;
                    log.TMT16037 = Can9v11Items[597].GCZ;
                    log.CRC = Can9v11Items[598].GCZ;


                    log.Time = DateTime.Now;
                    _canlog6v11Service.SaveAsync(log);
                }
            }
        }

        else if (apid16 == "c0" || apid16 == "eb901111")//C0 工作APIID 常规遥测1 C0
        {


            if (fsid == "1" && id == "0000030B")
            {
                Can1v1Items = _can1v1Service.GetAll(new PetaPoco.Sql("select * from CANAPIDQ"));//Can1v1 常规遥测1(快帧) C0
                                                                                                //获取实时显示C0 
                var can1v1Item = Can1v1Items.Last();

                if (binDataString.Length < (can1v1Item.bitsLength + can1v1Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can1v1Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart + 16, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                    item.YSZ16 = ysz16;


                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                Can1v2Items = _can1v2Service.GetAll(new PetaPoco.Sql("select * from CANAPIDQ2"));//Can1v2 常规遥测1(快帧) C0
                                                                                                 //获取实时显示C0 
                var can1v2Item = Can1v2Items.Last();

                if (binDataString.Length < (can1v2Item.bitsLength + can1v2Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can1v2Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;

                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                Can1v3Items = _can1v3Service.GetAll(new PetaPoco.Sql("select * from CANAPIDQ3"));//Can1v3 常规遥测1(快帧) C0

                //获取实时显示C0 
                var can1v3Item = Can1v3Items.Last();


                if (binDataString.Length < (can1v3Item.bitsLength + can1v3Item.bitsStart))
                {
                    return;
                }



                foreach (var item in Can1v3Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");

                    item.YSZ16 = ysz16;


                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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


                log.APID_00C0DEC = Can1v3Items[0].YSZ10;
                log.FRA_LEN_00C0DEC = Can1v3Items[1].YSZ10;
                log.SID_00C0DEC = Can1v3Items[2].YSZ10;
                log.CNT_00C0DEC = Can1v3Items[3].YSZ10;
                log.LEN_00C0DEC = Can1v3Items[4].YSZ10;
                log.TMT001DEC = Can1v3Items[5].YSZ10;
                log.TMT002DEC = Can1v3Items[6].YSZ10;
                log.TMT003DEC = Can1v3Items[7].YSZ10;
                log.TMT004DEC = Can1v3Items[8].YSZ10;
                log.TMT005DEC = Can1v3Items[9].YSZ10;
                log.TMT006DEC = Can1v3Items[10].YSZ10;
                log.TMT007DEC = Can1v3Items[11].YSZ10;
                log.TMT008DEC = Can1v3Items[12].YSZ10;
                log.TMT009DEC = Can1v3Items[13].YSZ10;
                log.TMT010DEC = Can1v3Items[14].YSZ10;
                log.TMT011DEC = Can1v3Items[15].YSZ10;
                log.TMT012DEC = Can1v3Items[16].YSZ10;
                log.TMT013DEC = Can1v3Items[17].YSZ10;
                log.TMT014DEC = Can1v3Items[18].YSZ10;
                log.TMT015DEC = Can1v3Items[19].YSZ10;
                log.TMT016DEC = Can1v3Items[20].YSZ10;
                log.TMT017DEC = Can1v3Items[21].YSZ10;
                log.TMT018DEC = Can1v3Items[22].YSZ10;
                log.TMT019DEC = Can1v3Items[23].YSZ10;
                log.TMT020DEC = Can1v3Items[24].YSZ10;
                log.TMT021DEC = Can1v3Items[25].YSZ10;
                log.TMT022DEC = Can1v3Items[26].YSZ10;
                log.TMT023DEC = Can1v3Items[27].YSZ10;
                log.TMT024DEC = Can1v3Items[28].YSZ10;
                log.TMT025DEC = Can1v3Items[29].YSZ10;
                log.TMT026DEC = Can1v3Items[30].YSZ10;
                log.TMT027DEC = Can1v3Items[31].YSZ10;
                log.TMT028DEC = Can1v3Items[32].YSZ10;
                log.TMT029DEC = Can1v3Items[33].YSZ10;
                log.TMT030DEC = Can1v3Items[34].YSZ10;
                log.TMT031DEC = Can1v3Items[35].YSZ10;
                log.TMT032DEC = Can1v3Items[36].YSZ10;
                log.TMT033DEC = Can1v3Items[37].YSZ10;
                log.TMT034DEC = Can1v3Items[38].YSZ10;
                log.TMT035DEC = Can1v3Items[39].YSZ10;
                log.TMT036DEC = Can1v3Items[40].YSZ10;
                log.TMT037DEC = Can1v3Items[41].YSZ10;
                log.TMT038DEC = Can1v3Items[42].YSZ10;
                log.TMT039DEC = Can1v3Items[43].YSZ10;
                log.TMT040DEC = Can1v3Items[44].YSZ10;
                log.TMT041DEC = Can1v3Items[45].YSZ10;
                log.TMT042DEC = Can1v3Items[46].YSZ10;
                log.TMT043DEC = Can1v3Items[47].YSZ10;
                log.TMT044DEC = Can1v3Items[48].YSZ10;
                log.TMT045DEC = Can1v3Items[49].YSZ10;
                log.TMT046DEC = Can1v3Items[50].YSZ10;
                log.TMT047DEC = Can1v3Items[51].YSZ10;
                log.TMT048DEC = Can1v3Items[52].YSZ10;
                log.TMT049DEC = Can1v3Items[53].YSZ10;
                log.TMT050DEC = Can1v3Items[54].YSZ10;
                log.TMT051DEC = Can1v3Items[55].YSZ10;
                log.TMT052DEC = Can1v3Items[56].YSZ10;
                log.TMT053DEC = Can1v3Items[57].YSZ10;
                log.TMT054DEC = Can1v3Items[58].YSZ10;
                log.TMT055DEC = Can1v3Items[59].YSZ10;
                log.TMT056DEC = Can1v3Items[60].YSZ10;
                log.TMT057DEC = Can1v3Items[61].YSZ10;
                log.TMT058DEC = Can1v3Items[62].YSZ10;
                log.TMT059DEC = Can1v3Items[63].YSZ10;
                log.TMT060DEC = Can1v3Items[64].YSZ10;
                log.TMT061DEC = Can1v3Items[65].YSZ10;
                log.TMT062DEC = Can1v3Items[66].YSZ10;
                log.TMT063DEC = Can1v3Items[67].YSZ10;
                log.TMT064DEC = Can1v3Items[68].YSZ10;
                log.TMT065DEC = Can1v3Items[69].YSZ10;
                log.TMT066DEC = Can1v3Items[70].YSZ10;
                log.TMT067DEC = Can1v3Items[71].YSZ10;
                log.TMT068DEC = Can1v3Items[72].YSZ10;
                log.TMT069DEC = Can1v3Items[73].YSZ10;
                log.TMT070DEC = Can1v3Items[74].YSZ10;




                log.Time = DateTime.Now;
                _canlog1v3Service.SaveAsync(log);
            }
            else if (fsid == "4" && id == "03FF7260")
            {
                Can1v4Items = _can1v4Service.GetAll(new PetaPoco.Sql("select * from CANAPIDQ4"));//Can1v4 常规遥测1(快帧) C0

                //获取实时显示C0 
                var can1v4Item = Can1v4Items.Last();


                if (binDataString.Length < (can1v4Item.bitsLength + can1v4Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can1v4Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;

                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                Can1v5Items = _can1v5Service.GetAll(new PetaPoco.Sql("select * from CANAPIDQ5"));//Can1v5 常规遥测1(快帧) C0

                //获取实时显示C0 
                var can1v5Item = Can1v5Items.Last();

                if (binDataString.Length < (can1v5Item.bitsLength + can1v5Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can1v5Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;

                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                Can1v6Items = _can1v6Service.GetAll(new PetaPoco.Sql("select * from CANAPIDQ6"));//Can1v6 常规遥测1(快帧) C0
                                                                                                 //获取实时显示C0 
                var can1v6Item = Can1v6Items.Last();
                if (binDataString.Length < (can1v6Item.bitsLength + can1v6Item.bitsStart))
                {
                    return;
                }


                foreach (var item in Can1v6Items)//根据实时显示界面 抓取最新数据
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;

                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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

            if (fsid == "1" && id == "00000310")
            {

                Can10v1Items = _can10v1Service.GetAll(new PetaPoco.Sql("select * from CANZE"));//Can10v1 巡检包 C1
                //获取实时显示C0 
                var can10v1Item = Can10v1Items.Last();

                if (binDataString.Length < (can10v1Item.bitsLength + can10v1Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can10v1Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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

        }

        else if (apid16 == "c3" || apid16 == "eb902222")//C3 工作APIID 查询包 C3
        {


            if (fsid == "1" && id == "0000030F")
            {
                Can2v1Items = _can2v1Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX1"));//Can2v1 遥测查询包1 C3
                                                                                                 //获取实时显示C3 
                var can2v1Item = Can2v1Items.Last();


                if (binDataString.Length < (can2v1Item.bitsLength + can2v1Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can2v1Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart + 16, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                Can2v2Items = _can2v2Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX1V2"));//Can2v4 遥测查询包1 C3
                                                                                                   //获取实时显示C3 
                var can2v2Item = Can2v2Items.Last();


                if (binDataString.Length < (can2v2Item.bitsLength + can2v2Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can2v2Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                Can2v3Items = _can2v3Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX1V3"));//Can2v3 遥测查询包1 C3
                                                                                                   //获取实时显示C3 
                var can2v3Item = Can2v3Items.Last();


                if (binDataString.Length < (can2v3Item.bitsLength + can2v3Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can2v3Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                Can2v4Items = _can2v4Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX1V4"));//Can2v4 遥测查询包1 C3
                                                                                                   //获取实时显示C3 
                var can2v4Item = Can2v4Items.Last();


                if (binDataString.Length < (can2v4Item.bitsLength + can2v4Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can2v4Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                Can2v5Items = _can2v5Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX1V5"));//Can2v5 遥测查询包1 C3
                                                                                                   //获取实时显示C3 
                var can2v5Item = Can2v5Items.Last();


                if (binDataString.Length < (can2v5Item.bitsLength + can2v5Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can2v5Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                Can2v6Items = _can2v6Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX1V6"));//Can2v5 遥测查询包1 C3
                                                                                                   //获取实时显示C3 
                var can2v6Item = Can2v6Items.Last();
                if (binDataString.Length < (can2v6Item.bitsLength + can2v6Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can2v6Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                Can6v1Items = _can6v1Service.GetAll(new PetaPoco.Sql("select * from CANAPIDS"));//Can6v1 常规遥测2(慢帧) C4       
                                                                                                //获取实时显示C4 
                var can6v1Item = Can6v1Items.Last();


                if (binDataString.Length < (can6v1Item.bitsLength + can6v1Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can6v1Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                Can6v3Items = _can6v3Service.GetAll(new PetaPoco.Sql("select * from CANAPIDS3"));//Can6v5 常规遥测2(慢帧) C4       
                                                                                                 //获取实时显示C4 
                var can6v3Item = Can6v3Items.Last();


                if (binDataString.Length < (can6v3Item.bitsLength + can6v3Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can6v3Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                    item.YSZ16 = ysz16;


                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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

                log.APID_00C4DEC = Can6v3Items[0].YSZ10;
                log.FRA_LEN_00C4DEC = Can6v3Items[1].YSZ10;
                log.SID_00C4DEC = Can6v3Items[2].YSZ10;
                log.CNT_00C4DEC = Can6v3Items[3].YSZ10;
                log.LEN_00C4DEC = Can6v3Items[4].YSZ10;
                log.TMT101DEC = Can6v3Items[5].YSZ10;
                log.TMT102DEC = Can6v3Items[6].YSZ10;
                log.TMT103DEC = Can6v3Items[7].YSZ10;
                log.TMT104DEC = Can6v3Items[8].YSZ10;
                log.TMT105DEC = Can6v3Items[9].YSZ10;
                log.TMT106DEC = Can6v3Items[10].YSZ10;
                log.TMT107DEC = Can6v3Items[11].YSZ10;
                log.TMT108DEC = Can6v3Items[12].YSZ10;
                log.TMT109DEC = Can6v3Items[13].YSZ10;
                log.TMT110DEC = Can6v3Items[14].YSZ10;
                log.TMT111DEC = Can6v3Items[15].YSZ10;
                log.TMT112DEC = Can6v3Items[16].YSZ10;
                log.TMT113DEC = Can6v3Items[17].YSZ10;
                log.TMT114DEC = Can6v3Items[18].YSZ10;
                log.TMT115DEC = Can6v3Items[19].YSZ10;
                log.TMT116DEC = Can6v3Items[20].YSZ10;
                log.TMT117DEC = Can6v3Items[21].YSZ10;
                log.TMT118DEC = Can6v3Items[22].YSZ10;
                log.TMT119DEC = Can6v3Items[23].YSZ10;
                log.TMT120DEC = Can6v3Items[24].YSZ10;
                log.TMT121DEC = Can6v3Items[25].YSZ10;
                log.TMT122DEC = Can6v3Items[26].YSZ10;
                log.TMT123DEC = Can6v3Items[27].YSZ10;
                log.TMT124DEC = Can6v3Items[28].YSZ10;
                log.TMT125DEC = Can6v3Items[29].YSZ10;
                log.TMT126DEC = Can6v3Items[30].YSZ10;
                log.TMT127DEC = Can6v3Items[31].YSZ10;
                log.TMT128DEC = Can6v3Items[32].YSZ10;
                log.TMT129DEC = Can6v3Items[33].YSZ10;
                log.TMT130DEC = Can6v3Items[34].YSZ10;
                log.TMT131DEC = Can6v3Items[35].YSZ10;
                log.TMT132DEC = Can6v3Items[36].YSZ10;
                log.TMT133DEC = Can6v3Items[37].YSZ10;
                log.TMT134DEC = Can6v3Items[38].YSZ10;
                log.TMT135DEC = Can6v3Items[39].YSZ10;
                log.TMT136DEC = Can6v3Items[40].YSZ10;
                log.TMT137DEC = Can6v3Items[41].YSZ10;
                log.TMT138DEC = Can6v3Items[42].YSZ10;
                log.TMT139DEC = Can6v3Items[43].YSZ10;
                log.TMT140DEC = Can6v3Items[44].YSZ10;
                log.TMT141DEC = Can6v3Items[45].YSZ10;
                log.TMT142DEC = Can6v3Items[46].YSZ10;
                log.TMT143DEC = Can6v3Items[47].YSZ10;
                log.TMT144DEC = Can6v3Items[48].YSZ10;
                log.TMT145DEC = Can6v3Items[49].YSZ10;
                log.TMT146DEC = Can6v3Items[50].YSZ10;
                log.TMT147DEC = Can6v3Items[51].YSZ10;
                log.TMT148DEC = Can6v3Items[52].YSZ10;
                log.TMT149DEC = Can6v3Items[53].YSZ10;
                log.TMT150DEC = Can6v3Items[54].YSZ10;
                log.TMT151DEC = Can6v3Items[55].YSZ10;
                log.TMT152DEC = Can6v3Items[56].YSZ10;
                log.TMT153DEC = Can6v3Items[57].YSZ10;
                log.TMT154DEC = Can6v3Items[58].YSZ10;
                log.TMT155DEC = Can6v3Items[59].YSZ10;
                log.TMT156DEC = Can6v3Items[60].YSZ10;
                log.TMT157DEC = Can6v3Items[61].YSZ10;
                log.TMT158DEC = Can6v3Items[62].YSZ10;
                log.TMT159DEC = Can6v3Items[63].YSZ10;
                log.TMT160DEC = Can6v3Items[64].YSZ10;
                log.TMT161DEC = Can6v3Items[65].YSZ10;
                log.TMT162DEC = Can6v3Items[66].YSZ10;
                log.TMT163DEC = Can6v3Items[67].YSZ10;
                log.TMT164DEC = Can6v3Items[68].YSZ10;
                log.TMT165DEC = Can6v3Items[69].YSZ10;
                log.TMT166DEC = Can6v3Items[70].YSZ10;
                log.TMT167DEC = Can6v3Items[71].YSZ10;
                log.TMT186DEC = Can6v3Items[72].YSZ10;



                log.Time = DateTime.Now;
                _canlog2v3Service.SaveAsync(log);

            }
            else if (fsid == "5" && id == "0000030B")
            {
                Can6v5Items = _can6v5Service.GetAll(new PetaPoco.Sql("select * from CANAPIDS5"));//Can6v5 常规遥测2(慢帧) C4
                                                                                                 //获取实时显示C4 
                var can6v5Item = Can6v5Items.Last();
                if (binDataString.Length < (can6v5Item.bitsLength + can6v5Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can6v5Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                _can6v5Service.Update(Can6v5Items);

                //存储历史LOG记录

                Canlog2v5Entity log = new();

                log.APID_00C4 = Can6v5Items[0].GCZ;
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
                log.TMT107_0 = Can6v5Items[11].GCZ;
                log.TMT107 = Can6v5Items[12].GCZ;
                log.TMT108 = Can6v5Items[13].GCZ;
                log.TMT109 = Can6v5Items[14].GCZ;
                log.TMT110 = Can6v5Items[15].GCZ;
                log.TMT111 = Can6v5Items[16].GCZ;
                log.TMT112 = Can6v5Items[17].GCZ;
                log.TMT113 = Can6v5Items[18].GCZ;
                log.TMT114 = Can6v5Items[19].GCZ;
                log.TMT115 = Can6v5Items[20].GCZ;
                log.TMT116 = Can6v5Items[21].GCZ;
                log.TMT117 = Can6v5Items[22].GCZ;
                log.TMT118 = Can6v5Items[23].GCZ;
                log.TMT119 = Can6v5Items[24].GCZ;
                log.TMT120 = Can6v5Items[25].GCZ;
                log.TMT121 = Can6v5Items[26].GCZ;
                log.TMT122 = Can6v5Items[27].GCZ;
                log.TMT123 = Can6v5Items[28].GCZ;
                log.TMT124 = Can6v5Items[29].GCZ;
                log.TMT125 = Can6v5Items[30].GCZ;
                log.TMT126 = Can6v5Items[31].GCZ;
                log.TMT127 = Can6v5Items[32].GCZ;
                log.TMT128 = Can6v5Items[33].GCZ;
                log.TMT129 = Can6v5Items[34].GCZ;
                log.TMT130 = Can6v5Items[35].GCZ;
                log.TMT131 = Can6v5Items[36].GCZ;
                log.TMT132 = Can6v5Items[37].GCZ;
                log.TMT133 = Can6v5Items[38].GCZ;
                log.TMT134 = Can6v5Items[39].GCZ;
                log.TMT135 = Can6v5Items[40].GCZ;
                log.TMT136 = Can6v5Items[41].GCZ;
                log.TMT137 = Can6v5Items[42].GCZ;
                log.TMT138 = Can6v5Items[43].GCZ;
                log.TMT139 = Can6v5Items[44].GCZ;
                log.TMT140 = Can6v5Items[45].GCZ;
                log.TMT141 = Can6v5Items[46].GCZ;
                log.TMT142 = Can6v5Items[47].GCZ;
                log.TMT143 = Can6v5Items[48].GCZ;
                log.TMT144 = Can6v5Items[49].GCZ;
                log.TMT145 = Can6v5Items[50].GCZ;
                log.TMT146 = Can6v5Items[51].GCZ;
                log.TMT147 = Can6v5Items[52].GCZ;
                log.TMT148 = Can6v5Items[53].GCZ;
                log.TMT149 = Can6v5Items[54].GCZ;
                log.TMT150 = Can6v5Items[55].GCZ;
                log.TMT151 = Can6v5Items[56].GCZ;
                log.TMT152 = Can6v5Items[57].GCZ;
                log.TMT153 = Can6v5Items[58].GCZ;
                log.TMT154 = Can6v5Items[59].GCZ;
                log.TMT155 = Can6v5Items[60].GCZ;
                log.TMT156 = Can6v5Items[61].GCZ;
                log.TMT157 = Can6v5Items[62].GCZ;
                log.TMT158 = Can6v5Items[63].GCZ;
                log.TMT159 = Can6v5Items[64].GCZ;
                log.TMT160 = Can6v5Items[65].GCZ;
                log.TMT161 = Can6v5Items[66].GCZ;
                log.TMT162 = Can6v5Items[67].GCZ;
                log.TMT163 = Can6v5Items[68].GCZ;
                log.TMT164 = Can6v5Items[69].GCZ;
                log.TMT165 = Can6v5Items[70].GCZ;
                log.TMT166 = Can6v5Items[71].GCZ;
                log.TMT167 = Can6v5Items[72].GCZ;
                log.TMT168 = Can6v5Items[73].GCZ;


                log.APID_00C4DEC = Can6v5Items[0].YSZ10;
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
                log.TMT107_0DEC = Can6v5Items[11].YSZ10;
                log.TMT107DEC = Can6v5Items[12].YSZ10;
                log.TMT108DEC = Can6v5Items[13].YSZ10;
                log.TMT109DEC = Can6v5Items[14].YSZ10;
                log.TMT110DEC = Can6v5Items[15].YSZ10;
                log.TMT111DEC = Can6v5Items[16].YSZ10;
                log.TMT112DEC = Can6v5Items[17].YSZ10;
                log.TMT113DEC = Can6v5Items[18].YSZ10;
                log.TMT114DEC = Can6v5Items[19].YSZ10;
                log.TMT115DEC = Can6v5Items[20].YSZ10;
                log.TMT116DEC = Can6v5Items[21].YSZ10;
                log.TMT117DEC = Can6v5Items[22].YSZ10;
                log.TMT118DEC = Can6v5Items[23].YSZ10;
                log.TMT119DEC = Can6v5Items[24].YSZ10;
                log.TMT120DEC = Can6v5Items[25].YSZ10;
                log.TMT121DEC = Can6v5Items[26].YSZ10;
                log.TMT122DEC = Can6v5Items[27].YSZ10;
                log.TMT123DEC = Can6v5Items[28].YSZ10;
                log.TMT124DEC = Can6v5Items[29].YSZ10;
                log.TMT125DEC = Can6v5Items[30].YSZ10;
                log.TMT126DEC = Can6v5Items[31].YSZ10;
                log.TMT127DEC = Can6v5Items[32].YSZ10;
                log.TMT128DEC = Can6v5Items[33].YSZ10;
                log.TMT129DEC = Can6v5Items[34].YSZ10;
                log.TMT130DEC = Can6v5Items[35].YSZ10;
                log.TMT131DEC = Can6v5Items[36].YSZ10;
                log.TMT132DEC = Can6v5Items[37].YSZ10;
                log.TMT133DEC = Can6v5Items[38].YSZ10;
                log.TMT134DEC = Can6v5Items[39].YSZ10;
                log.TMT135DEC = Can6v5Items[40].YSZ10;
                log.TMT136DEC = Can6v5Items[41].YSZ10;
                log.TMT137DEC = Can6v5Items[42].YSZ10;
                log.TMT138DEC = Can6v5Items[43].YSZ10;
                log.TMT139DEC = Can6v5Items[44].YSZ10;
                log.TMT140DEC = Can6v5Items[45].YSZ10;
                log.TMT141DEC = Can6v5Items[46].YSZ10;
                log.TMT142DEC = Can6v5Items[47].YSZ10;
                log.TMT143DEC = Can6v5Items[48].YSZ10;
                log.TMT144DEC = Can6v5Items[49].YSZ10;
                log.TMT145DEC = Can6v5Items[50].YSZ10;
                log.TMT146DEC = Can6v5Items[51].YSZ10;
                log.TMT147DEC = Can6v5Items[52].YSZ10;
                log.TMT148DEC = Can6v5Items[53].YSZ10;
                log.TMT149DEC = Can6v5Items[54].YSZ10;
                log.TMT150DEC = Can6v5Items[55].YSZ10;
                log.TMT151DEC = Can6v5Items[56].YSZ10;
                log.TMT152DEC = Can6v5Items[57].YSZ10;
                log.TMT153DEC = Can6v5Items[58].YSZ10;
                log.TMT154DEC = Can6v5Items[59].YSZ10;
                log.TMT155DEC = Can6v5Items[60].YSZ10;
                log.TMT156DEC = Can6v5Items[61].YSZ10;
                log.TMT157DEC = Can6v5Items[62].YSZ10;
                log.TMT158DEC = Can6v5Items[63].YSZ10;
                log.TMT159DEC = Can6v5Items[64].YSZ10;
                log.TMT160DEC = Can6v5Items[65].YSZ10;
                log.TMT161DEC = Can6v5Items[66].YSZ10;
                log.TMT162DEC = Can6v5Items[67].YSZ10;
                log.TMT163DEC = Can6v5Items[68].YSZ10;
                log.TMT164DEC = Can6v5Items[69].YSZ10;
                log.TMT165DEC = Can6v5Items[70].YSZ10;
                log.TMT166DEC = Can6v5Items[71].YSZ10;
                log.TMT167DEC = Can6v5Items[72].YSZ10;
                log.TMT168DEC = Can6v5Items[73].YSZ10;


                log.Time = DateTime.Now;
                _canlog2v5Service.SaveAsync(log);

            }


        }
        else if (apid16 == "c7")//C7 工作APIID 解析包 C7
        {


            if (fsid == "1" && id == "00000317")
            {
                Can7v1Items = _can7v1Service.GetAll(new PetaPoco.Sql("select * from CANAPIDPQ"));//Can7v1 解析遥测包 C7

                //获取实时显示C7
                var can7v1Item = Can7v1Items.Last();




                if (binDataString.Length < (can7v1Item.bitsLength + can7v1Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can7v1Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart + 16, item.bitsLength);
                    var a2 = "";//判断符号位
                    var time = $"{DateTime.Now}";
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
            else if (fsid == "3" && id == "00000317")
            {
                Can7v3Items = _can7v3Service.GetAll(new PetaPoco.Sql("select * from CANAPIDPQ3"));//Can7v5 解析遥测包 C7
                                                                                                  //获取实时显示C7
                var can7v3Item = Can7v3Items.Last();
                if (binDataString.Length < (can7v3Item.bitsLength + can7v3Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can7v3Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");



                    item.YSZ16 = ysz16;


                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                _can7v3Service.Update(Can7v3Items);
                //存储历史LOG记录

                Canlog3v3Entity log = new();

                log.APID_00C7 = Can7v3Items[0].GCZ;
                log.FRA_LEN_00C7 = Can7v3Items[1].GCZ;
                log.TAPID_00C7 = Can7v3Items[2].GCZ;
                log.SCNT_00C7 = Can7v3Items[3].GCZ;
                log.CNT_00C7 = Can7v3Items[4].GCZ;
                log.LEN_00C7 = Can7v3Items[5].GCZ;
                log.TMT001 = Can7v3Items[6].GCZ;
                log.TMT003 = Can7v3Items[7].GCZ;
                log.TMT005 = Can7v3Items[8].GCZ;
                log.TMT008 = Can7v3Items[9].GCZ;
                log.TMT166 = Can7v3Items[10].GCZ;
                log.TMT013 = Can7v3Items[11].GCZ;
                log.TMT014 = Can7v3Items[12].GCZ;
                log.TMT015 = Can7v3Items[13].GCZ;
                log.TMT016 = Can7v3Items[14].GCZ;
                log.TMT017 = Can7v3Items[15].GCZ;
                log.TMT018 = Can7v3Items[16].GCZ;
                log.TMT019 = Can7v3Items[17].GCZ;
                log.TMT020 = Can7v3Items[18].GCZ;
                log.TMT021 = Can7v3Items[19].GCZ;
                log.TMT022 = Can7v3Items[20].GCZ;
                log.TMT023 = Can7v3Items[21].GCZ;
                log.TMT024 = Can7v3Items[22].GCZ;
                log.TMT025 = Can7v3Items[23].GCZ;
                log.TMT026 = Can7v3Items[24].GCZ;
                log.TMT027 = Can7v3Items[25].GCZ;
                log.TMT028 = Can7v3Items[26].GCZ;
                log.TMT004 = Can7v3Items[27].GCZ;
                log.TMT012 = Can7v3Items[28].GCZ;
                log.TMT062 = Can7v3Items[29].GCZ;
                log.TMT063 = Can7v3Items[30].GCZ;
                log.TMT064 = Can7v3Items[31].GCZ;
                log.TMT065 = Can7v3Items[32].GCZ;
                log.TMT066 = Can7v3Items[33].GCZ;
                log.TMT068 = Can7v3Items[34].GCZ;
                log.TMT009 = Can7v3Items[35].GCZ;
                log.TMT010 = Can7v3Items[36].GCZ;
                log.TMT011 = Can7v3Items[37].GCZ;
                log.TMT17 = Can7v3Items[38].GCZ;
                log.TMT18 = Can7v3Items[39].GCZ;
                log.TMT19 = Can7v3Items[40].GCZ;
                log.TMT20 = Can7v3Items[41].GCZ;
                log.TMT045 = Can7v3Items[42].GCZ;
                log.TMT046 = Can7v3Items[43].GCZ;
                log.TMT047 = Can7v3Items[44].GCZ;
                log.TMT048 = Can7v3Items[45].GCZ;
                log.TMT049 = Can7v3Items[46].GCZ;
                log.TMT050 = Can7v3Items[47].GCZ;
                log.TMT051 = Can7v3Items[48].GCZ;
                log.TMT052 = Can7v3Items[49].GCZ;
                log.TMT053 = Can7v3Items[50].GCZ;
                log.TMT054 = Can7v3Items[51].GCZ;
                log.TMT055 = Can7v3Items[52].GCZ;
                log.TMT056 = Can7v3Items[53].GCZ;


                log.Time = DateTime.Now;
                _canlog3v3Service.SaveAsync(log);
            }
            else if (fsid == "2" && id == "00000783")
            {
                Can7v2Items = _can7v2Service.GetAll(new PetaPoco.Sql("select * from CANAPIDPQ2"));//Can7v1 解析遥测包 C7
                                                                                                  //获取实时显示C7
                var can7v2Item = Can7v2Items.Last();


                if (binDataString.Length < (can7v2Item.bitsLength + can7v2Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can7v2Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                Can7v5Items = _can7v5Service.GetAll(new PetaPoco.Sql("select * from CANAPIDPQ5"));//Can7v5 解析遥测包 C7
                                                                                                  //获取实时显示C7
                var can7v5Item = Can7v5Items.Last();
                if (binDataString.Length < (can7v5Item.bitsLength + can7v5Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can7v5Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                Can8v1Items = _can8v1Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX2"));//Can8v1 遥测查询包2 C8
                                                                                                 //获取实时显示C8
                var can8v1Item = Can8v1Items.Last();



                if (binDataString.Length < (can8v1Item.bitsLength + can8v1Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can8v1Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart + 16, item.bitsLength);
                    var a2 = "";//判断符号位
                    var time = $"{DateTime.Now}";
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                Can8v2Items = _can8v2Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX2V2"));//Can8v1 遥测查询包2 C8
                                                                                                   //获取实时显示C8
                var can8v2Item = Can8v2Items.Last();

                if (binDataString.Length < (can8v2Item.bitsLength + can8v2Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can8v2Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                Can8v3Items = _can8v3Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX2V3"));//Can8v3 遥测查询包2 C8
                                                                                                   //获取实时显示C8
                var can8v3Item = Can8v3Items.Last();


                if (binDataString.Length < (can8v3Item.bitsLength + can8v3Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can8v3Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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




                Can8v5Items = _can8v5Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX2V5"));//Can8v5 遥测查询包2 C8
                                                                                                   //获取实时显示C8
                var can8v5Item = Can8v5Items.Last();

                if (binDataString.Length < (can8v5Item.bitsLength + can8v5Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can8v5Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                Can8v6Items = _can8v6Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX2V6"));//Can8v5 遥测查询包2 C8
                                                                                                   //获取实时显示C8
                var can8v6Item = Can8v6Items.Last();
                if (binDataString.Length < (can8v6Item.bitsLength + can8v6Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can8v6Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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


            if (fsid == "2" && id == "00000783" || id == "00000787")
            {

                Can9v2Items = _can9v2Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX3V2"));//Can9v1 遥测查询包3 C9
                                                                                                   //获取实时显示C9
                var can9v2Item = Can9v2Items.Last();




                if (binDataString.Length < (can9v2Item.bitsLength + can9v2Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can9v2Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart + 16, item.bitsLength);
                    var a2 = "";//判断符号位
                    var time = $"{DateTime.Now}";
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                Can9v5Items = _can9v5Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX3V5"));//Can9v5 遥测查询包3 C9
                                                                                                   //获取实时显示C9
                var can9v5Item = Can9v5Items.Last();
                if (binDataString.Length < (can9v5Item.bitsLength + can9v5Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can9v5Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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


            if (fsid == "2" && id == "00000783" || id == "00000787")
            {
                Can12v2Items = _can12v2Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX4V2"));//Can12v2 标定包 CA
                                                                                                     //获取实时显示CA
                var can12v2Item = Can12v2Items.Last();


                if (binDataString.Length < (can12v2Item.bitsLength + can12v2Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can12v2Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    var time = $"{DateTime.Now}";
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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



                Can12v1Items = _can12v1Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX4"));//Can12v1 标定包 CA
                                                                                                   //获取实时显示CA
                var can12v1Item = Can12v1Items.Last();



                if (binDataString.Length < (can12v1Item.bitsLength + can12v1Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can12v1Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    var time = $"{DateTime.Now}";
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                Can12v5Items = _can12v5Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX4V5"));//Can12v5 标定包 CA
                                                                                                     //获取实时显示CA
                var can12v5Item = Can12v5Items.Last();


                if (binDataString.Length < (can12v5Item.bitsLength + can12v5Item.bitsStart))//832 16 1024
                {
                    return;
                }

                foreach (var item in Can12v5Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    var time = $"{DateTime.Now}";
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                Can12v6Items = _can12v6Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX4V6"));//Can12v6 标定包 CA
                                                                                                     //获取实时显示CA
                var can12v6Item = Can12v6Items.Last();
                if (binDataString.Length < (can12v6Item.bitsLength + can12v6Item.bitsStart))//832 16 1024
                {
                    return;
                }

                foreach (var item in Can12v6Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    var time = $"{DateTime.Now}";
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
        else if (apid16 == "ce")//CE 工作APIID CE
        {


            if (fsid == "3")
            {

                Can14v3Items = _can14v3Service.GetAll(new PetaPoco.Sql("select * from CANAPIDX6V3"));
                //获取实时显示CE
                var can14v3Item = Can14v3Items.Last();




                if (binDataString.Length < (can14v3Item.bitsLength + can14v3Item.bitsStart))
                {
                    return;
                }

                foreach (var item in Can14v3Items)
                {
                    var a1 = binDataString.Substring(item.bitsStart, item.bitsLength);
                    var a2 = "";//判断符号位
                    var time = $"{DateTime.Now}";
                    string ysz16 = Convert.ToInt32(a1, 2).ToString("X");
                    item.YSZ16 = ysz16;
                    var gcz = CalcGCZ(item.CLLX, a1, item.CLBF, item.state_info, item.ID, a2);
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
                _can14v3Service.Update(Can14v3Items);

                //存储历史LOG记录

                //Canlog5Entity log = new();


                //log.Time = DateTime.Now;
                //_canlog5Service.SaveAsync(log);
            }

        }

    }

    private List<Can1v3Entity> FetchData(string key)
    {
        var sql = new Sql("SELECT * from CANAPIDQ3");
        return _can1v3Service.GetAll(sql);
    }

    private string CalcGCZ(int cllx, string a1, string clbf, string state_info, int id, string a2)
    {
        var gcz = "";
        var ysz16 = Convert.ToInt32(a1, 2).ToString("X");
        var ysz10 = Convert.ToInt32(a1, 2);
        var xyid = _xybh;

        int fhw = 0;
        if (a2 == "")
        {
            fhw = 0;
        }
        else
        {
            fhw = Convert.ToInt32(a2, 2);
        }

        var zxid = id;//执行ID

        var fhwz = "";

        if (fhw == 1)
        {

            fhwz = "-";
        }
        else
        {
            fhwz = "";
        }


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
        else if (cllx == 211)//处理类型 10进制  K0; K1
        {
            var zxid28 = zxid;//已经执行的id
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
                gcz = fhwz + jsgcz.ToString();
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
            if (xyid == "5")
            {

                var item = _gzItems.Find(i => i.GZDH == ysz10 && i.XYBH == "5");


                if (item != null)//根据GZDH 参数 对应名称
                {
                    gcz = item.GZMC;//工字模式名称
                }

            }
            else if (xyid == "11")
            {

                var item = _gzItems.Find(i => i.GZDH == ysz10 && i.XYBH == "11");


                if (item != null)//根据GZDH 参数 对应名称
                {
                    gcz = item.GZMC;//工字模式名称
                }

            }
            else
            {

                var item = _gzItems.Find(i => i.GZDH == ysz10 && i.XYBH == "1");


                if (item != null)//根据GZDH 参数 对应名称
                {
                    gcz = item.GZMC;//工字模式名称
                }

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
        else if (cllx == 29)//处理类型 高前低位再后 C 左高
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

















