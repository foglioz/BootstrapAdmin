// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;
using PetaPoco;

namespace BootstrapClient.Web.Shared.Components;

/// <summary>
/// 
/// </summary>
public partial class Device2 : IDisposable
{
    [Inject, NotNull]
    private IUdpClientFactory? UdpClientFactory { get; set; }

    [Inject]
    [NotNull]
    private IBdtxszlan2? Bdtxszlan2Service { get; set; }

    private Bdtxszlan2Entity? item;

    private IUdpClientService? client;

    private CancellationTokenSource? _udpCancellationTokenSource;

    private UdpDeviceItem _deviceItem = new();

    private bool IsRunning => client?.IsRunning ?? false;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        var _items = Bdtxszlan2Service.GetAll();
        item = _items.FirstOrDefault();

        if (item != null)
        {
            client = UdpClientFactory.GetService(item.IPADD, item.PORT);
        }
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
            Task.Run(async () =>
            {
                _udpCancellationTokenSource ??= new();
                while (_udpCancellationTokenSource is { IsCancellationRequested: false })
                {
                    try
                    {
                        if (client is { IsRunning: true })
                        {
                            if (item != null)
                            {
                                _deviceItem = client.GetData(item);
                            }
                        }
                        else
                        {
                            _deviceItem = new();
                        }
                        await InvokeAsync(StateHasChanged);
                        await Task.Delay(500);
                    }
                    catch (OperationCanceledException)
                    {

                    }
                }
            });
        }
    }

    private void OnClickStartButton()
    {
        if (item != null && client != null)
        {
            client.Start(item.IPADD, item.PORT);
        }
    }

    private void OnClickStopButton()
    {
        if (client != null)
        {
            client.Stop();
        }
    }

    private void Dispose(bool disposing)
    {
        if (disposing)
        {
            _udpCancellationTokenSource?.Cancel();
            _udpCancellationTokenSource?.Dispose();
            _udpCancellationTokenSource = null;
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
