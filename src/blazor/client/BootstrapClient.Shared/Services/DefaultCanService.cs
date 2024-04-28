// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Utils;
using System.Collections.Concurrent;

namespace BootstrapClient.Web.Shared.Services;

class DefaultCanService : ICanService, IDisposable
{
    private readonly ConcurrentDictionary<string, (ITcpClientService Client, Canlanpz1Entity Item)> _clients = new();

    private readonly BlockingCollection<Can3v1Entity> _messageQueue = new(new ConcurrentQueue<Can3v1Entity>());

    private readonly ICan11v1 _log1;

    private readonly CancellationTokenSource _cancellationTokenSource = new();

    private readonly ConcurrentDictionary<int, LoopSendTask> _loopCache = new();

    public bool IsConnected => _clients.Count > 0 && _clients.Values.Any(i => i.Client.IsConnected);

    public DefaultCanService(ICan11v1 log)
    {
        _log1 = log;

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
        var (Client, Item) = _clients.GetOrAdd($"{item.CANIP}:{item.CANPORT}", key => (new DefaultTcpClientService(), item));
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
                    _log1.SaveAsync(new Can11v1Entity()
                    {
                        TIME = DateTime.Now,
                        YID = item.ID,
                        ZLDH = item.ZLDH,
                        ZLMC = item.ZLMC,
                        CANJK = $"{v.Item.CANMC} {v.Item.CANIP}:{v.Item.CANPORT}",
                        ZLZB = $"返回指令：",
                        FHZ = $"{MessageHelper.ConvertToHexString(receiveData.ToArray())}"
                    });
                }
            }
        }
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
