// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;
using BootstrapClient.Web.Shared.Utils;
using PetaPoco;
using System.Text;

namespace BootstrapClient.Web.Shared.Components;

/// <summary>
/// 
/// </summary>
public partial class Device2 : IDisposable
{
    [Inject]
    [NotNull]
    private ISampleTcpClientService? SampleTcpClientService { get; set; }

    [Inject, NotNull]
    private IUdpClientFactory? UdpClientFactory { get; set; }

    [Inject]
    [NotNull]
    private IBdtxszlan1? Bdtxszlan1Service { get; set; }

    private SampleItem _sampleValue = new();

    private CancellationTokenSource? _cancellationTokenSource;

    private int _loopInterval = 1000;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="firstRender"></param>
    protected override void OnAfterRender(bool firstRender)
    {
        base.OnAfterRender(firstRender);

        if (firstRender)
        {
            Task.Run(async () =>
            {
                _cancellationTokenSource ??= new();
                while (_cancellationTokenSource is { IsCancellationRequested: false })
                {
                    try
                    {
                        _sampleValue = SampleTcpClientService.GetValue();
                        await InvokeAsync(StateHasChanged);
                        await Task.Delay(_loopInterval, _cancellationTokenSource.Token);
                    }
                    catch (OperationCanceledException) { }
                }
            });
        }
    }

    private void OnClickStartButton()
    {
        if (!SampleTcpClientService.IsRunning)
        {
            var _items = Bdtxszlan1Service.GetAll(new Sql("SELECT * from BDSBTXLAN1"));
            SampleTcpClientService.Start(_items);
        }
    }

    private void OnClickStopButton()
    {
        if (SampleTcpClientService.IsRunning)
        {
            SampleTcpClientService.Stop();
        }
    }

    private string _presetValuePressure = "";

    /// <summary>
    /// 设置压力
    /// </summary>
    /// <returns></returns>
    private Task OnConfirmSet()
    {
        if (SampleTcpClientService.IsRunning)
        {
            SampleTcpClientService.SetPressure(_presetValuePressure);
        }
        return Task.CompletedTask;
    }

    private CancellationTokenSource? _udpCancellationTokenSource;

    private Task ConnectUdp() => Task.Run(async () =>
    {
        var client = UdpClientFactory.GetService("192.168.117.114", 50200);
        client.Bind("192.168.117.114", 50200);

        _udpCancellationTokenSource ??= new();
        while (_udpCancellationTokenSource is { IsCancellationRequested: false })
        {
            try
            {
                var data = await client.ReceiveAsync(b =>
                {
                    return b.Count();
                });
                var payload = MessageHelper.ConvertToHexString([.. data]);
                await InvokeAsync(StateHasChanged);

                await Task.Delay(200, _udpCancellationTokenSource.Token);
            }
            catch (OperationCanceledException)
            {

            }
        }
    });

    private Task CloseUdp()
    {
        if (_udpCancellationTokenSource is { IsCancellationRequested: false })
        {
            _udpCancellationTokenSource.Cancel();
            _udpCancellationTokenSource.Dispose();
            _udpCancellationTokenSource = null;

            var client = UdpClientFactory.GetService("192.168.117.114", 50200);
            client.Close();
        }
        return Task.CompletedTask;
    }

    private void Dispose(bool disposing)
    {
        if (disposing)
        {
            CloseUdp();
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
