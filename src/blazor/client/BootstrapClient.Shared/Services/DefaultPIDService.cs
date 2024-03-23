// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.Web.Shared.Components;
using BootstrapClient.Web.Shared.Utils;
using Microsoft.VisualBasic;
using System.Text;
using System.Threading;

namespace BootstrapClient.Web.Shared.Services;

class DefaultPIDService : IPIDService
{
    private readonly ITcpClientService _client = new DefaultTcpClientService();

    /// <summary>
    /// 
    /// </summary>
    public bool IsConnected => _client.IsConnected;

    public bool? IsOpen { get; private set; }

    public string? CurrentValue { get; set; }

    public string? VoltageValue { get; set; }

    public string? CurrentSetValue { get; set; }

    public string? VoltageSetValue { get; set; }
    public string? SetCycleValue { get; set; }

    private CancellationTokenSource? _cancellationTokenSource;

    /// <summary>
    /// 异步连接主机方法
    /// </summary>
    /// <param name="host"></param>
    /// <param name="port"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task ConnectAsync(string host, int port, CancellationToken cancellationToken = default)
    {
        Dispose(true);
        await _client.ConnectAsync(host, port, cancellationToken);        

        // Loop
        _ = Task.Run(async () =>
        {
            _cancellationTokenSource = new();
            while (_cancellationTokenSource is { IsCancellationRequested: false })
            {
                // 查询是否打开
                await ReadStatus();
                // 避免命令发送过快冲突
                await Task.Delay(200);
                // 查询电压电流设置参数
                await ReadValues();
                await Task.Delay(200);
            }
        }, cancellationToken);
    }

    private async Task ReadStatus()
    {
        await _client.SendAsync(MessageHelper.GetBytes("OUTP?\n"));
        //读取电源是否打开输出
        var buffer = await Read();
        if (buffer == "ON")
        {
            IsOpen = true;
            await ReadValues();
        }
        else if (buffer == "OFF")
        {
            IsOpen = false;
        }
    

    }

    private async Task ReadValues()
    {
        // 读取设置值
        await _client.SendAsync(MessageHelper.GetBytes("APPLy?\n"));
        var result = await Read();

        if (!string.IsNullOrEmpty(result))
        {
            var segs = result.Split(',');
            if (segs.Length == 2)
            {
                VoltageSetValue = segs[0];
                CurrentSetValue = segs[1];
            }
        }
        // 避免命令发送过快冲突
        await Task.Delay(200);
        // 读取实时值电流
        await _client.SendAsync(MessageHelper.GetBytes("MEAS:CURR?\n"));
        CurrentValue = await Read();
    // 避免命令发送过快冲突
                await Task.Delay(200);
        // 读取实时值电压
        await _client.SendAsync(MessageHelper.GetBytes("MEAS?\n"));
        VoltageValue = await Read();
    
    }

    private async Task<string> Read()
    {
        var buffer = await _client.Receive(d =>
        {
            return d.ToList().IndexOf(0x0A);
        });
        return MessageHelper.GetString(buffer).TrimEnd('\n');
    }

    public async Task Open()
    {
        await _client.SendAsync(MessageHelper.GetBytes("OUTPut:STATe ON\n"));
        await ReadValues();
        SetCycleValue = "200";
        IsOpen = true;
    }

    public async Task Close()
    {
        await _client.SendAsync(MessageHelper.GetBytes("OUTPut:STATe OFF\n"));
        CurrentValue = "0";
        VoltageValue = "0";
        CurrentSetValue = "0";
        VoltageSetValue = "0";
      
        IsOpen = false;
    }

    public async Task SetCurrent(string presetValueCurrent)
    {
        if (float.TryParse(presetValueCurrent, out var value))
        {
            if (value >= 0 && value < 0.081)
            {
                await _client.SendAsync(MessageHelper.GetBytes($"CURR {presetValueCurrent}\n"));
                await Task.Delay(50);
                //await ReadValues();
            }
        }
    }

    public async Task SetVol(string presetValueVoltage)
    {
        if (float.TryParse(presetValueVoltage, out var vol))
        {
            if (vol >= 0 && vol < 24.1)
            {
                await _client.SendAsync(MessageHelper.GetBytes($"VOLT {presetValueVoltage}\n"));
                await Task.Delay(50);
                //await ReadValues();
            }
        }
    }

    public void Disconnect()
    {
        VoltageValue = "";
        CurrentValue = "";
        CurrentSetValue = "";
        VoltageSetValue = "";
        SetCycleValue = "200";
        IsOpen = false;
        _client.Close();
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    /// <param name="disposing"></param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = null;
            CurrentValue = "0";
            VoltageValue = "0";
            CurrentSetValue = "0";
            VoltageSetValue = "0";
            SetCycleValue = "200";
            _client.Close();
            _client.Dispose();
        }
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
