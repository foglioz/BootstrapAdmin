// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;
using PetaPoco;

namespace BootstrapClient.Web.Shared.Components;

/// <summary>
/// 
/// </summary>
public partial class Ignition2Process : IDisposable
{
    [Inject]
    [NotNull]
    private IIgnitionService? IgnitionService { get; set; }

    [Inject]
    [NotNull]
    private ToastService? ToastService { get; set; }

    [Inject]
    [NotNull]
    private IDhlc2? Dhlc2Service { get; set; }

    private CancellationTokenSource? _tokenSource;

    private List<ConsoleMessageItem> _messages = new();

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();


        // 获得排序指令
        var sql = new Sql("select A.ID,A.DYBH,B.DYMC,A.ZLMC,A.LCPX,A.DYZL,A.DYCS,A.DYYS,A.PDTJ1,A.CLLX,A.YXX from Dhlc2 A  LEFT join DHDYPZ2 B on A.DYBH=B.DYBH");
        var items = Dhlc2Service.GetAll(sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="firstRender"></param>
    /// <returns></returns>
    protected override void OnAfterRender(bool firstRender)
    {
        base.OnAfterRender(firstRender);

        if (firstRender)
        {
            Task.Run(async () =>
            {
                _tokenSource ??= new();
                while (_tokenSource is { IsCancellationRequested: false })
                {
                    await Task.Delay(1000);
                    await ReadMessage();
                    await InvokeAsync(StateHasChanged);
                }
            });
        }
    }

    private async Task ReadMessage()
    {
        while (true)
        {
            var message = IgnitionService.Take();
            if (message.HasValue)
            {
                // 报警
                if (message.Value.Message == "异常报警")
                {
                    await ToastService.Show(new ToastOption()
                    {
                        Title = "异常报警",
                        IsAutoHide = false,
                        Category = ToastCategory.Error,
                        PreventDuplicates = true,
                        ChildContent = BootstrapDynamicComponent.CreateComponent<Audio>().Render()
                    });
                }
                else
                {
                    _messages.Add(new ConsoleMessageItem()
                    {
                        IsHtml = true,
                        Message = $"{message.Value.Timestamp:yyyy-MM-dd HH:mm:ss}: {message.Value.Message}"
                    });
                }
            }
            else
            {
                break;
            }
        }
    }

    private void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_tokenSource != null)
            {
                _tokenSource.Cancel();
                _tokenSource.Dispose();
                _tokenSource = null;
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
