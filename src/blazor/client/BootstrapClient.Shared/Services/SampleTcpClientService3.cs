// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Utils;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// 压力流量计采集服务
/// </summary>
class SamplesTcpClientService3(ILogger<SamplesTcpClientService3> logger, IDhlllog2 log) : ISampleTcpClientService3, IDisposable
{
    private CancellationTokenSource? _cancellationTokenSource;

    private CancellationTokenSource? _reConnectTokenSource;

    private SampleItem2 _sampleItem = new();

    public bool IsRunning { get; private set; }

    private readonly ConcurrentDictionary<string, ITcpClientService> _clientCache = new();

    /// <summary>
    /// 
    /// </summary>
    public int ReceiveInterval { get; set; } = 3000;

    public void Start(Dhzkjlan3Entity entity)
    {
        if (IsRunning)
        {
            return;
        }

        IsRunning = true;

        var client = new DefaultTcpClientService(logger);

        string key = $"{entity.IPADD}:{entity.PORT}";
        _clientCache.TryAdd(key, client);

        _ = Task.Run(async () =>
        {
            // 重连逻辑
            _reConnectTokenSource = new CancellationTokenSource();
            while (_reConnectTokenSource is { IsCancellationRequested: false })
            {
                _cancellationTokenSource = new();
                try
                {
                    await ConnectAsync(client, entity.IPADD, entity.PORT, _cancellationTokenSource.Token);

                    if (client.IsConnected)
                    {
                        await LoopFetchAsync(client, entity, _cancellationTokenSource.Token);
                    }
                    else
                    {
                        // 2 秒后重试链接
                        await Task.Delay(2000, _reConnectTokenSource.Token);
                    }
                }
                catch (OperationCanceledException) { }
            }
        });
    }

    private async Task ConnectAsync(ITcpClientService client, string host, int port, CancellationToken token)
    {
        using var tokenSource = new CancellationTokenSource(600);
        var connectTokenSource = CancellationTokenSource.CreateLinkedTokenSource(token, tokenSource.Token);
        try
        {
            await client.ConnectAsync(host, port, connectTokenSource.Token);
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            logger.LogError(ex, "ConnectAsync");
        }
    }

    private Stopwatch? watch;

    private List<Dhlllog2Entity> _logs = new();

    private async Task LoopFetchAsync(ITcpClientService client, Dhzkjlan3Entity entity, CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            await client.SendAsync(MessageHelper.ConvertFromHexString($"{entity.CXZZL}"), token);

            var receiveData = await client.Receive(d => Check(d), token);
            if (receiveData.Any())
            {
                UpdateValue([.. receiveData]);
                if (_startLog || _logs.Count > 0)
                {
                    watch ??= Stopwatch.StartNew();
                    if (watch.ElapsedMilliseconds > 1000)
                    {
                        // 保存数据库
                        log.Log(_logs);
                        _logs.Clear();
                        watch.Restart();
                    }
                    else
                    {
                        _logs.Add(new()
                        {
                            llz = _sampleItem.Value1,
                            qtz = _sampleItem.Name,
                            Time = DateTime.Now
                        });
                    }
                }
                else if (watch != null)
                {
                    watch.Stop();
                    watch = null;
                }
                await Task.Delay(ReceiveInterval, token);
            }
            else
            {
                logger.LogError($"{DateTime.Now} 未收到任何数据");
                await Task.Delay(3000);
            }
        }
    }

    private static int Check(byte[] data)
    {
        //var index = data.ToList().IndexOf(0x0D);
        var index = data.Length >= 21? 21 : -1;

        return index;
    }

    private void UpdateValue(byte[] data)
    {
        //返回数据包
        //var segs = Encoding.ASCII.GetString(data).Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var segs = MessageHelper.ConvertToString(data);
        var binary = String.Join(String.Empty, segs.Select(c => Convert.ToString(Convert.ToInt32(c.ToString(), 16), 2).PadLeft(4, '0')));
        string segs1 = binary.Substring(24, 16);
        string segs2 = binary.Substring(40, 16);
        int segs1binary32 = Convert.ToInt32(segs1.ToString(), 2);
        int segs2binary32 = Convert.ToInt32(segs2.ToString(), 2);
       
        float zkjdyz1;
        zkjdyz1 = (segs1binary32/1024f) * 10f;
        float zkjcs1;
        zkjcs1 = 3.5721f;
        float zkjcs2;
        zkjcs2 = 1.286f;
        double zkjcs3;
        zkjcs3 =(zkjdyz1- zkjcs1)/ zkjcs2;       
        double zkjcs4;
        zkjcs4 = Math.Pow(10, zkjcs3);

        float zkjdyz10;
        zkjdyz10 = (segs2binary32 / 1024f) * 10f;


        float zkjcs6;
        zkjcs6 = 7.75f;
        float zkjcs9;
        zkjcs9 = 0.75f;
        float zkjcs7;
        zkjcs7 = 2f;

        double zkjdyz5;
        zkjdyz5 = (zkjdyz10 - zkjcs6) / zkjcs9 + zkjcs7;
        double zkjcs8;
        zkjcs8 = Math.Pow(10, zkjdyz5);

        _sampleItem.Value1 = $"{zkjcs4}";
        _sampleItem.Value2 = $"{zkjcs8}";
        
    }

    public void Stop()
    {
        IsRunning = false;
        Dispose(true);
        _sampleItem = new();
    }

    public SampleItem2 GetValue() => _sampleItem;

    private bool _startLog;

    /// <summary>
    /// 
    /// </summary>
    public void StartLog()
    {
        _startLog = true;
        log.Reset();
    }

    /// <summary>
    /// 
    /// </summary>
    public void StopLog()
    {
        _startLog = false;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="disposing"></param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_reConnectTokenSource != null)
            {
                _reConnectTokenSource.Cancel();
                _reConnectTokenSource.Dispose();
                _reConnectTokenSource = null;
            }

            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
                _cancellationTokenSource.Dispose();
                _cancellationTokenSource = null;
            }

            foreach (var client in _clientCache.Values)
            {
                client.Close();
                client.Dispose();
            }
        }
    }

    /// <summary>
    /// 销毁资源
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
