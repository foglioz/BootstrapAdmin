// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Utils;

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// 
/// </summary>
/// <param name="dhdypz2Service"></param>
/// <param name="tcpClientFactory"></param>
class DefaultIgnition3Service(IDhdypz2 dhdypz2Service, ITcpClientFactory tcpClientFactory) : IIgnition3Service, IDisposable
{
    public string? Value1 { get; set; }


    public string? Vol1 { get; set; }


    public bool IsConnected => _client?.IsConnected ?? false;

    private ITcpClientService? _client;

    public int ReceiveInterval { get; set; } = 3000;

    private readonly CancellationTokenSource _cts = new();

    public string? Ip { get; private set; }
    public string? Xh { get; private set; }

    private Dhdypz2Entity item = default!;

    public async Task ConnectAsync()
    {
        // 连接后轮询读取电流值
        var items = dhdypz2Service.GetAll();
        item = items.First(i => i.DYBH == "002");
        Ip = $"{item.DYIP}:{item.DYPORT}";
        Xh = $"{item.DYXH}";
        _client = await tcpClientFactory.GetService(item.DYIP, item.DYPORT);

        _ = Task.Run(async () =>
        {
            while (!_cts.IsCancellationRequested)
            {
                while (_stopList.TryDequeue(out var stop))
                {
                    await _client!.SendAsync(stop);
                    await Task.Delay(50);
                }

                if (_data != null)
                {
                    await _client.SendAsync(_data);
                    _data = null;
                }

                await ReadValue(item);
                await Task.Delay(ReceiveInterval);
            }
        });
    }

    private async Task ReadValue(Dhdypz2Entity item)
    {
        var data = MessageHelper.GetBytes($"{item.CXDYSSDL}\n");
        await _client!.SendAsync(data);

        // 读取电流值
        var cur = await _client!.Receive(b => b.ToList().IndexOf(0x0A));
        var d = MessageHelper.GetString(cur);
        var segs = d.Split(',', StringSplitOptions.RemoveEmptyEntries);
        if (segs.Length > 1)
        {
            Vol1 = segs[0];
        }
        if (segs.Length > 2)
        {
            Value1 = segs[1];
        }
    }

    private async Task ReadVoltValue(Dhdypz2Entity item)
    {
        var data = MessageHelper.GetBytes($"{item.CXDYSSDY}\n");
        await _client!.SendAsync(data);

        // 读取电流值
        var vol = await _client!.Receive(b => b.ToList().IndexOf(0x0A));
        var d = MessageHelper.GetString(vol);
        var segs = d.Split(',', StringSplitOptions.RemoveEmptyEntries);
        if (segs.Length > 1)
        {
            Vol1 = segs[0];
        }
    }

    public Task DisconnectAsync()
    {
        if (_client?.IsConnected ?? false)
        {
            _client.Close();
        }
        Value1 = "";
        Vol1 = "";
        return Task.CompletedTask;
    }

    private byte[]? _data;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    public Task SendAsync(byte[] data)
    {
        _data = data;
        return Task.CompletedTask;
    }

    private Queue<byte[]> _stopList = [];
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Task StopAsync()
    {
        _stopList.Enqueue(MessageHelper.GetBytes($"{item.DYGB}\r"));
        Task.Delay(600);
        _stopList.Enqueue(MessageHelper.GetBytes($"{item.DYSZDY0}\r"));
        Task.Delay(600);
        _stopList.Enqueue(MessageHelper.GetBytes($"{item.DYSZDL0}\r"));
        Task.Delay(600);
        return Task.CompletedTask;
    }

    private void Dispose(bool disposing)
    {
        if (disposing)
        {
            _cts.Cancel();
            _cts.Dispose();
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
