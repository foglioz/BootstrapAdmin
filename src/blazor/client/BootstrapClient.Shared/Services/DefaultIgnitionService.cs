// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Utils;
using System.Collections.Concurrent;

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// 
/// </summary>
/// <param name="dhdypz1Service"></param>
/// <param name="dhlc1Service"></param>
/// <param name="tcpClientFactory"></param>
class DefaultIgnitionService(IDhdypz1 dhdypz1Service, IDhlc1 dhlc1Service, ITcpClientFactory tcpClientFactory) : IIgnitionService, IDisposable
{
    public string? Value1 { get; set; }

    public string? Value2 { get; set; }

    public string? Value3 { get; set; }

    public string? Value4 { get; set; }

    public bool IsConnected => _client.Count == 4 && _client.All(i => i.Value.IsConnected);

    public Dictionary<Dhdypz1Entity, ITcpClientService> _client = [];

    private readonly CancellationTokenSource _cts = new();

    private BlockingCollection<LogMessage>? _messageQueue;

    private ManualResetEvent _runningEvent = new(true);

    public async Task ConnectAsync()
    {
        // 连接后轮询读取电流值
        var items = dhdypz1Service.GetAll();
        foreach (var item in items)
        {
            var client = await tcpClientFactory.GetService(item.DYIP, item.DYPORT);
            _client.Add(item, client);
        }
        await Task.Delay(500);

        _ = Task.Run(async () =>
        {
            while (!_cts.IsCancellationRequested)
            {
                _runningEvent.WaitOne();
                await ReadCurrentValue();
                await Task.Delay(1000);
            }
        });
    }

    private async Task ReadCurrentValue()
    {
        foreach (var item in _client)
        {
            var data = MessageHelper.GetBytes($"{item.Key.CXDYSSDL}\n");
            await item.Value.SendAsync(data);

            // 读取电流值
            var cur = await item.Value.Receive(b => b.ToList().IndexOf(0x0A));
            if (item.Key.DYBH == "001")
            {
                Value1 = MessageHelper.GetString(cur);
            }
            else if (item.Key.DYBH == "002")
            {
                Value2 = MessageHelper.GetString(cur);
            }
            else if (item.Key.DYBH == "003")
            {
                Value3 = MessageHelper.GetString(cur);
            }
            else if (item.Key.DYBH == "004")
            {
                Value4 = MessageHelper.GetString(cur);
            }
        }
    }

    public Task DisconnectAsync()
    {
        foreach (var item in _client)
        {
            if (item.Value.IsConnected)
            {
                item.Value.Close();
            }
        }
        Value1 = "";
        Value2 = "";
        Value3 = "";
        Value4 = "";
        _client.Clear();
        return Task.CompletedTask;
    }

    public async Task RunAsync()
    {
        _runningEvent.Reset();

        if (_messageQueue != null)
        {
            _messageQueue.CompleteAdding();
            _messageQueue.Dispose();
        }
        _messageQueue = new(new ConcurrentQueue<LogMessage>());

        var items = dhlc1Service.GetAll().Where(i => i.YXX).OrderBy(i => i.LCPX);
        foreach (var item in items)
        {
            var client = _client.FirstOrDefault(i => i.Key.DYBH == item.DYBH);
            if (client.Value != null)
            {
                var message = item.DYZL;
                if (!string.IsNullOrEmpty(item.DYCS))
                {
                    message = $"{item.DYZL} {item.DYCS}";
                }
                var data = MessageHelper.GetBytes($"{message}\n");
                await client.Value.SendAsync(data);
                await Task.Delay(200);
                await ReadCurrentValue();

                if (!_messageQueue.IsAddingCompleted)
                {
                    _messageQueue.Add(new($"执行电源 <span class=\"text-success\">{item.DYBH}</span> 顺序号 {item.LCPX} {item.ZLMC} 参数 {item.DYCS} 判定值 {item.PDTJ1} 当前电流 {GetCurrentByDevice(item.DYBH)}"));
                }

                if (item.CLLX == 1)
                {
                    await CheckCurrent1(item);
                }
                else if (item.CLLX == 2)
                {
                    await CheckCurrent2(item);
                }
            }
        }
        _runningEvent.Set();
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="number"></param>
    /// <returns></returns>
    public bool GetStatus(string number)
    {
        var ret = false;
        var v = _client.FirstOrDefault(i => i.Key.DYBH == number);
        if (v.Value != null)
        {
            ret = v.Value.IsConnected;
        }
        return ret;
    }

    public LogMessage? Take()
    {
        LogMessage? ret = null;
        if (_messageQueue != null && _messageQueue.TryTake(out var message))
        {
            ret = message;
        }
        return ret;
    }

    private async Task CheckCurrent1(Dhlc1Entity item)
    {
        var valid = false;
        var interval = Math.Max(0, item.DYYS);
        if (interval > 0)
        {
            var timeout = DateTime.Now.AddMilliseconds(interval);
            while (DateTime.Now < timeout)
            {
                var current = GetCurrentByDevice(item.DYBH);
                if (_messageQueue is { IsAddingCompleted: false })
                {
                    _messageQueue.Add(new($"执行电源 {item.DYBH} 顺序号 {item.LCPX} {item.ZLMC} 参数 {item.DYCS} 判定值 {item.PDTJ1} 当前电流 Value1 {Value1} Value2 {Value2} Value3 {Value3} Value4 {Value4}"));
                }
                if (current >= item.PDTJ1)
                {
                    await Task.Delay(1000);
                    valid = true;
                    break;
                }
                else
                {
                    await Task.Delay(200);
                    await ReadCurrentValue();
                }
            }
            if (!valid)
            {
                // 报警
                TriggerAlert();
                await CloseAll();
            }
        }
    }

    private async Task CheckCurrent2(Dhlc1Entity item)
    {
        var valid = false;
        var interval = Math.Max(0, item.DYYS);
        if (interval > 0)
        {
            var timeout = DateTime.Now.AddMilliseconds(interval);
            var count = 0;
            while (DateTime.Now < timeout && count < 10)
            {
                count++;
                var current = GetCurrentByDevice(item.DYBH);
                if (_messageQueue is { IsAddingCompleted: false })
                {
                    _messageQueue.Add(new($"执行电源 {item.DYBH} 顺序号 {item.LCPX} {item.ZLMC} 参数 {item.DYCS} 判定值 {item.PDTJ1} 当前电流 Value1 {Value1} Value2 {Value2} Value3 {Value3} Value4 {Value4}"));
                }
                if (current > item.PDTJ1)
                {
                    count++;
                }
                else
                {
                    count = 0;
                }
                await Task.Delay(200);
                await ReadCurrentValue();
            }
            if (count < 10)
            {
                valid = true;
            }
            if (!valid)
            {
                // 报警
                TriggerAlert();
                await CloseAll();
            }
        }
    }

    private void TriggerAlert()
    {
        if (_messageQueue is { IsAddingCompleted: false })
        {
            _messageQueue.Add(new("异常报警"));
        }
    }

    public async Task StopAsync()
    {
        await CloseAll();
        _runningEvent.Set();
    }

    private async Task CloseAll()
    {
        var devices = dhdypz1Service.GetAll();
        //关闭 加热电源
        var client = _client.FirstOrDefault(i => i.Key.DYBH == "001");
        if (client.Value != null)
        {
            var device = devices.Find(i => i.DYBH == client.Key.DYBH);
            if (device != null)
            {
                await client.Value.SendAsync(MessageHelper.GetBytes($"{device.YCMS}\n"));
                await Task.Delay(100);
                await client.Value.SendAsync(MessageHelper.GetBytes($"{device.DYSZDY0}\n"));
                await Task.Delay(200);
                await client.Value.SendAsync(MessageHelper.GetBytes($"{device.DYSZDL0}\n"));
                await Task.Delay(200);
                await client.Value.SendAsync(MessageHelper.GetBytes($"{device.DYGB}\n"));
            }
        }

        client = _client.FirstOrDefault(i => i.Key.DYBH == "003");
        if (client.Value != null)
        {
            var device = devices.Find(i => i.DYBH == client.Key.DYBH);
            if (device != null)
            {
                await client.Value.SendAsync(MessageHelper.GetBytes($"{device.YCMS}\n"));
                await Task.Delay(100);
                await client.Value.SendAsync(MessageHelper.GetBytes($"{device.DYSZDY0}\n"));
                await Task.Delay(200);
                await client.Value.SendAsync(MessageHelper.GetBytes($"{device.DYSZDL0}\n"));
                await Task.Delay(200);
                await client.Value.SendAsync(MessageHelper.GetBytes($"{device.DYGB}\n"));
            }
        }

        client = _client.FirstOrDefault(i => i.Key.DYBH == "002");
        if (client.Value != null)
        {
            var device = devices.Find(i => i.DYBH == client.Key.DYBH);
            if (device != null)
            {
                await client.Value.SendAsync(MessageHelper.GetBytes($"{device.YCMS}\n"));
                await Task.Delay(100);
                await client.Value.SendAsync(MessageHelper.GetBytes($"{device.DYSZDY0}\n"));
                await Task.Delay(200);
                await client.Value.SendAsync(MessageHelper.GetBytes($"{device.DYSZDL0}\n"));
                await Task.Delay(200);
                await client.Value.SendAsync(MessageHelper.GetBytes($"{device.DYGB}\n"));
            }
        }

        client = _client.FirstOrDefault(i => i.Key.DYBH == "004");
        if (client.Value != null)
        {
            var device = devices.Find(i => i.DYBH == client.Key.DYBH);
            if (device != null)
            {
                await client.Value.SendAsync(MessageHelper.GetBytes($"{device.YCMS}\n"));
                await Task.Delay(100);
                await client.Value.SendAsync(MessageHelper.GetBytes($"{device.DYSZDY0}\n"));
                await Task.Delay(200);
                await client.Value.SendAsync(MessageHelper.GetBytes($"{device.DYSZDL0}\n"));
                await Task.Delay(200);
                await client.Value.SendAsync(MessageHelper.GetBytes($"{device.DYGB}\n"));
            }
        }
    }

    private float GetCurrentByDevice(string number)
    {
        var current = "";
        if (number == "001")
        {
            current = Value1;
        }
        else if (number == "002")
        {
            current = Value2;
        }
        else if (number == "003")
        {
            current = Value3;
        }
        else if (number == "004")
        {
            current = Value4;
        }

        var val = 0f;
        if (float.TryParse(current, out var v))
        {
            val = v;
        }
        return val;
    }

    private void Dispose(bool disposing)
    {
        if (disposing)
        {
            _cts.Cancel();
            _cts.Dispose();

            _runningEvent.Close();
            _runningEvent.Dispose();

            if (_messageQueue != null)
            {
                _messageQueue.CompleteAdding();
                _messageQueue.Dispose();
                _messageQueue = null;
            }
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}

public struct LogMessage
{
    public LogMessage(string message)
    {
        Timestamp = DateTimeOffset.Now;
        Message = message;
    }

    /// <summary>
    /// 时间戳
    /// </summary>
    public DateTimeOffset Timestamp { get; set; }

    /// <summary>
    /// 消息体
    /// </summary>
    public string Message { get; set; }
}
