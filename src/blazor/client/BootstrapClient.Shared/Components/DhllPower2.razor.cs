// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;

namespace BootstrapClient.Web.Shared.Components;

/// <summary>
/// 
/// </summary>
public partial class DhllPower2 : IDisposable
{
    [Inject]
    [NotNull]
    private IIgnition3Service? Ignition3Service { get; set; }

    [Inject]
    [NotNull]
    private ToastService? ToastService { get; set; }

    private CancellationTokenSource? _loopToken;

    private Color LightColor => Ignition3Service.IsConnected ? Color.Success : Color.None;

    private string? _ip;

    private string? _port;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="firstRender"></param>
    /// <returns></returns>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);

        if (firstRender)
        {
            _loopToken ??= new();
            while (_loopToken is { IsCancellationRequested: false })
            {
                try
                {
                    StateHasChanged();
                    await Task.Delay(1000);
                }
                catch (Exception) { }
            }
        }
    }


    private async Task OnClickStartButton()
    {
        await Ignition3Service.ConnectAsync();

        _ip = Ignition3Service.Ip;
        _port = Ignition3Service.Port;

        var result = Ignition3Service.IsConnected ? "成功" : "失败";
        await ToastService.Information("连接电源", $"连接电源{result}");
    }







    private async Task OnClickStopButton()
    {
        await Ignition3Service.DisconnectAsync();
        await ToastService.Information("断开电源", $"已成功断开所有电源");
    }

    private void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (disposing)
            {
                if (_loopToken != null)
                {
                    _loopToken.Cancel();
                    _loopToken.Dispose();
                    _loopToken = null;
                }
            }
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
