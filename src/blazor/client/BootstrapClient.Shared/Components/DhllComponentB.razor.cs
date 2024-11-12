// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;

namespace BootstrapClient.Web.Shared.Components;

/// <summary>
/// 
/// </summary>
public partial class DhllComponentB : IDisposable
{
    [Inject]
    [NotNull]
    private ISampleTcpClientService3? SampleTcpClientService { get; set; }

    [Inject]
    [NotNull]
    private IDhzkjlan3? Dhzkjlan3Service { get; set; }


    private CancellationTokenSource? _loolToken;

    private SampleItem2 _sampleItem = new();

    private Color LightColor => SampleTcpClientService.IsRunning ? Color.Success : Color.None;

    private string? _ip;
    private string? _xh;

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
            _loolToken ??= new();
            while (_loolToken is { IsCancellationRequested: false })
            {
                try
                {
                    _sampleItem = SampleTcpClientService.GetValue();
                    StateHasChanged();
                    await Task.Delay(1000);
                }
                catch (Exception) { }
            }
        }
    }

    private void OnClickStartButton()
    {
        var items = Dhzkjlan3Service.GetAll(new PetaPoco.Sql("select * from Dhzkjlan3"));
        var item = items.FirstOrDefault();
        if (item != null)
        {
            _ip = $"{item.IPADD}:{item.PORT}";
            _xh = $"{item.MODEL}";

            SampleTcpClientService.Start(item);
        }
    }

    private void OnClickStopButton()
    {
        SampleTcpClientService.Stop();
    }

    private void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_loolToken != null)
            {
                _loolToken.Cancel();
                _loolToken.Dispose();
                _loolToken = null;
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
