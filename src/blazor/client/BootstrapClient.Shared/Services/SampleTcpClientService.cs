// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Shared.Utils;
using System.Text;

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// 压力流量计采集服务
/// </summary>
class SamplesTcpClientService : ISampleTcpClientService, IDisposable
{
    private CancellationTokenSource? _cancellationTokenSource;

    private CancellationTokenSource? _reConnectTokenSource;

    private SampleItem _sampleItem = new();

    public bool IsRunning { get; private set; }

    public void Start(List<Bdtxszlan1Entity> entities)
    {
        if (IsRunning)
        {
            return;
        }

        IsRunning = true;
        _cancellationTokenSource = new();
        foreach (var entity in entities)
        {
            var data = entity.CXZZL;
            if (!string.IsNullOrEmpty(data))
            {
                _ = Task.Run(async () =>
                {
                    var buffer = MessageHelper.ConvertFromHexString(data);
                    var key = entity.DEVICENAME;
                    var client = new DefaultTcpClientService();

                    // 重连逻辑
                    _reConnectTokenSource = new CancellationTokenSource();
                    while (_reConnectTokenSource is { IsCancellationRequested: false })
                    {
                        try
                        {
                            await ConnectAsync(client, entity.IPADD, entity.PORT, _cancellationTokenSource.Token);

                            if (client.IsConnected)
                            {
                                await LoopFetchAsync(client, buffer, key, _cancellationTokenSource.Token);
                            }
                            else
                            {
                                // 10 秒后重试链接
                                await Task.Delay(10000, _reConnectTokenSource.Token);
                            }
                        }
                        catch (OperationCanceledException) { }
                    }
                });
            }
        }
    }

    private static async Task ConnectAsync(ITcpClientService client, string host, int port, CancellationToken token)
    {
        using var tokenSource = new CancellationTokenSource(2000);
        var connectTokenSource = CancellationTokenSource.CreateLinkedTokenSource(token, tokenSource.Token);
        try
        {
            await client.ConnectAsync(host, port, connectTokenSource.Token);
        }
        catch (OperationCanceledException) { }
        catch (Exception) { }
    }

    private async Task LoopFetchAsync(ITcpClientService client, byte[] buffer, string key, CancellationToken token)
    {
        await client.SendAsync(buffer, token);

        while (!token.IsCancellationRequested)
        {
            try
            {
                await client.SendAsync(buffer, token);
                var receiveData = await client.Receive(cancellationToken: token);
                UpdateValue(key, [.. receiveData]);
                await Task.Delay(2000, token);
            }
            catch (OperationCanceledException) { }
        }
    }

    private void UpdateValue(string deviceName, byte[] data)
    {
        //返回数据包
        var zkbsq1 =  data.Skip(8).ToArray();

        var segs = Encoding.ASCII.GetString(data).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (deviceName == "流量计1" && segs.Length > 3)
        {
            _sampleItem.Flow1 = segs[4];
        }
        else if (deviceName == "流量计2" && segs.Length > 3)
        {
            _sampleItem.Flow2 = segs[4];
        }
        else if (deviceName == "压力传感器" && segs.Length > 1)
        {
            _sampleItem.Pressure = segs[1];
        }
        else if (deviceName == "真空变送器" && segs.Length > 4)
        {
            var zkz = Encoding.ASCII.GetString(data).Split(' ', StringSplitOptions.RemoveEmptyEntries);

            _sampleItem.Pump = segs[6];
        }
        else if (deviceName == "压传值" && segs.Length > 4)
        {
            var zkz = Encoding.ASCII.GetString(data).Split(' ', StringSplitOptions.RemoveEmptyEntries);

            _sampleItem.Pressure1 = segs[6];
        }
    }

    public void Stop()
    {
        IsRunning = false;
        Dispose(true);
        _sampleItem = new();
    }

    public SampleItem GetValue() => _sampleItem;

    /// <summary>
    /// 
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
