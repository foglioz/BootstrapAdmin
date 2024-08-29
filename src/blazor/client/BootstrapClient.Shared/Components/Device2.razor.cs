// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;
using BootstrapClient.Web.Shared.Utils;
using PetaPoco;

namespace BootstrapClient.Web.Shared.Components;

/// <summary>
/// 
/// </summary>
public partial class Device2
{
    [Inject, NotNull]
    private IUdpClientFactory? UdpClientFactory { get; set; }

    [Inject]
    [NotNull]
    private IBdtxszlan1? Bdtxszlan1Service { get; set; }

    private Bdtxszlan1Entity? item;

    private IUdpClientService? client;

    private CancellationTokenSource? _udpCancellationTokenSource;

    private bool IsRunning => client?.IsRunning ?? false;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        var _items = Bdtxszlan1Service.GetAll(new Sql("SELECT * from BDSBTXLAN1"));
        item = _items.FirstOrDefault();

        if (item != null)
        {
            client = UdpClientFactory.GetService(item.IPADD, item.PORT);
        }
    }

    private void OnClickStartButton()
    {
        if (item != null && client != null)
        {
            Task.Run(async () =>
            {
                client.Bind(item.IPADD, item.PORT);

                _udpCancellationTokenSource ??= new();
                while (_udpCancellationTokenSource is { IsCancellationRequested: false })
                {
                    try
                    {
                        if (client.IsRunning)
                        {
                            var data = await client.ReceiveAsync(CheckData);
                            var payload = MessageHelper.ConvertToHexString([.. data]);
                            ParseData(payload);
                            await InvokeAsync(StateHasChanged);
                            await Task.Delay(200, _udpCancellationTokenSource.Token);
                        }
                        else
                        {
                            OnClickStopButton();
                            break;
                        }
                    }
                    catch (OperationCanceledException)
                    {

                    }
                }
            });
        }
    }

    private void OnClickStopButton()
    {
        if (_udpCancellationTokenSource is { IsCancellationRequested: false })
        {
            _udpCancellationTokenSource.Cancel();
            _udpCancellationTokenSource.Dispose();
            _udpCancellationTokenSource = null;
        }

        if (client != null)
        {
            client.Close();
        }
    }

    private int CheckData(ArraySegment<byte> data, int len)
    {
        var ret = len;
        if (data[len - 1] != 0xFF)
        {
            ret = 0;
        }
        return ret;
    }

    private void ParseData(string payload)
    {
        System.Console.WriteLine(payload);
    }
}
