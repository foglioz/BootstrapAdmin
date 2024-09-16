// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;
using BootstrapClient.Web.Shared.Utils;
using System.Collections.Concurrent;

namespace BootstrapClient.Web.Shared.Components;

/// <summary>
/// 
/// </summary>
public partial class ValveList3 : IDisposable
{
    [NotNull]
    private List<Dhkzkg3Entity>? Valves { get; set; }

    [Inject]
    [NotNull]
    private IDhkzkg3? Dhkzkg3Service { get; set; }

    [Inject]
    [NotNull]
    private IValveService3? ValveService3 { get; set; }

    private CancellationTokenSource? _valveCancellationTokenSource;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        Valves = Dhkzkg3Service.GetAll();
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="firstRender"></param>
    protected override void OnAfterRender(bool firstRender)
    {
        base.OnAfterRender(firstRender);

        if (firstRender)
        {
            ScanValves();
        }
    }

    private async Task OnStatusChanged()
    {
        await OnReadAllValue();
        StateHasChanged();
    }

    private async Task OnConnectAsync()
    {
        await ValveService3.ConnectAsync("192.168.117.18", 50000);

        await OnReadAllValue();
    }

    private async Task OnCloseAsync()
    {
        ValveService3.Close();

        await Task.Delay(100);
        await OnReadAllValue();
    }

    private async Task OnReadAllValue()
    {
        if (ValveService3.IsConnected)
        {
            // 获得读取所有设备状态电文
            var message = Valves.FirstOrDefault(i => i.KGLX == 3)?.KGDKZL;
            if (!string.IsNullOrEmpty(message))
            {
                var data = await ValveService3.SendAsync(MessageHelper.ConvertFromString(message), ProcessReadAllValue);
                var str = MessageHelper.ConvertToString(data);

                // 返回 AABBB3010000000000000D 需要解码
                ValveService3.ParseValvesState(data);
            }
        }
    }

    private async Task OnStopAll()
    {
        var message = Valves.FirstOrDefault(i => i.KGLX == 0)?.KGDKZL;
        if (!string.IsNullOrEmpty(message))
        {
            var data = await ValveService3.SendAsync(MessageHelper.ConvertFromString(message), ProcessStopAllValue);
            await Task.Delay(100);

            ValveService3.AddOrUpdate(-1, false);
            ValveService3.AddOrUpdate(-2, false);
            ValveService3.AddOrUpdate(-2, false);

            await OnReadAllValue();
        }
    }

    private int ProcessReadAllValue(byte[] data) => 11;

    private int ProcessStopAllValue(byte[] data) => 6;

    private void ScanValves()
    {
        _valveCancellationTokenSource ??= new();
        _ = Task.Run(async () =>
        {
            while (_valveCancellationTokenSource is { IsCancellationRequested: false })
            {
                try
                {
                    await OnReadAllValue();
                    await InvokeAsync(StateHasChanged);
                    await Task.Delay(2000, _valveCancellationTokenSource.Token);
                }
                catch (OperationCanceledException) { }
            }
        });
    }

    private void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_valveCancellationTokenSource != null)
            {
                _valveCancellationTokenSource.Cancel();
                _valveCancellationTokenSource.Dispose();
                _valveCancellationTokenSource = null;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
