// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;
using PetaPoco;
using static System.Runtime.InteropServices.JavaScript.JSType;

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

    private List<SelectedItem> _bddaItems = [];
    [Inject]
    [NotNull]
    private IBdda1? Bdda1Service { get; set; }


    private bool IsRunning => client?.IsRunning ?? false;

    private string _danganId = "";

    /// <summary>
    /// 
    /// </summary>
    [Parameter]
    public Func<string, Task>? OnChanged { get; set; }

    private async Task OnSelectedItemChanged(SelectedItem entity)
    {
        _danganId = entity.Value;
        //var da = Bdda1Service.GetAll().Find(i => i.ID.ToString() == _danganId);
        var da = Bdda1Service.GetAll().Find(i => $"{i.CPDH}-{i.CPBM}" == _danganId);
        if (da != null && item != null)
        {
            item.CS1 = da.CS1;
            item.CS2 = da.CS2;
            item.CS3 = da.CS3;
            item.CS4 = da.CS4;
            item.CS5 = da.CS5;
            item.CS6 = da.CS6;
            item.DYBC = da.DYBC;
        }

        if (OnChanged != null)
        {
            await OnChanged(entity.Value);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="val"></param>
    public void UpdateDA(string val)
    {
        _danganId = val;
        StateHasChanged();
    }


    private string _deviceInfo = "";

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        var _items = Bdtxszlan2Service.GetAll();
        item = _items.FirstOrDefault(i => i.YXX);

        if (item != null)
        {
            _deviceInfo = $"{item.DEVICENAME}-{item.ID}({item.IPADD}:{item.PORT})";

            client = UdpClientFactory.GetService(item.IPADD, item.PORT);
        }
        //_bddaItems.AddRange(Bdda1Service.GetAll().Select(i => new SelectedItem(i.ID.ToString(), $"{i.CPMC}（{i.CPBM}-{i.DABH}）")));

        //var _itemsda = Bdda1Service.GetAll();  //i.SYYXX 

        _bddaItems.AddRange(Bdda1Service.GetAll().Where(i => i.SYYXX).Select(i => new SelectedItem($"{i.CPDH}-{i.CPBM}", $"{i.CPMC}（{i.CPDH}-{i.CPBM}HK1: {Math.Round(decimal.Parse(i.CS1), 3)}HB1: {Math.Round(decimal.Parse(i.CS2), 3)}LK1: {Math.Round(decimal.Parse(i.CS3), 3)}LB1: {Math.Round(decimal.Parse(i.CS4), 3)}LK2: {Math.Round(decimal.Parse(i.CS5), 3)}LB2: {Math.Round(decimal.Parse(i.CS6), 3)}）")));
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
