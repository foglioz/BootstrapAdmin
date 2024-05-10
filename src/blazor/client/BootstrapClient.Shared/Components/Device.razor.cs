// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;
using PetaPoco;

namespace BootstrapClient.Web.Shared.Components;

public partial class Device
{
    [Inject]
    [NotNull]
    private ISampleTcpClientService? SampleTcpClientService { get; set; }

    [Inject]
    [NotNull]
    private IBdtxszlan1? Bdtxszlan1Service { get; set; }

    /// <summary>
    /// 采样数据
    /// </summary>
    [Parameter]

    public SampleItem Value { get; set; } = new();

    /// <summary>
    /// 采样数据回调方法
    /// </summary>
    [Parameter]
    public EventCallback<SampleItem> ValueChanged { get; set; }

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
                        Value = SampleTcpClientService.GetValue();

                        if (ValueChanged.HasDelegate)
                        {
                            await InvokeAsync(() => ValueChanged.InvokeAsync(Value));
                        }
                        else
                        {
                            await InvokeAsync(StateHasChanged);
                        }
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
            var _items = Bdtxszlan1Service.GetAll(new Sql("SELECT * from BDSBTXLAN"));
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
}
