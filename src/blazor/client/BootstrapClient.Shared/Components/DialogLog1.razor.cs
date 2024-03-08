// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using System.Collections.Concurrent;

namespace BootstrapClient.Web.Shared.Components;

/// <summary>
/// 
/// </summary>
public partial class DialogLog1 : IDisposable
{
    [Inject]
    [NotNull]
    private IZllog1? Zllog1Service { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [Parameter]
    [NotNull]
    [EditorRequired]
    public Fzzl1v1Entity? Entity { get; set; }

    private ConcurrentQueue<ConsoleMessageItem> Messages { get; set; } = new();

    private CancellationTokenSource? _cancellationTokenSource;

    private int _maxMessageCount = 50;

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
            _cancellationTokenSource = new();
            while (_cancellationTokenSource is { IsCancellationRequested: false })
            {
                try
                {
                    var item = Zllog1Service.FetchOne(Entity.ID);
                    if (item != null)
                    {
                        _locker.WaitOne();
                        Messages.Enqueue(new ConsoleMessageItem()
                        {
                            Message = $"<div class=\"msg-send\"><span>{DateTime.Now}</span>: <span>指令名称： {item.SNAME}<span>  <span>发送指令： {item.SEND}<span></div><div class=\"msg-receive\">接收指令： {item.PARSE}</div>"
                        });

                        if (Messages.Count > _maxMessageCount)
                        {
                            Messages.TryDequeue(out var _);
                        }
                        _locker.Set();
                        StateHasChanged();
                    }
                    await Task.Delay(2000, _cancellationTokenSource.Token);
                }
                catch (OperationCanceledException) { }
            }
        }
    }

    private static RenderFragment RenderItem(ConsoleMessageItem item) => builder =>
    {
        builder.OpenElement(0, "div");
        builder.AddContent(1, new MarkupString(item.Message!));
        builder.CloseElement();
    };

    private readonly AutoResetEvent _locker = new(true);

    private void OnClear()
    {
        _locker.WaitOne();
        while (!Messages.IsEmpty)
        {
            Messages.TryDequeue(out var _);
        }
        _locker.Set();
    }

    private void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
                _cancellationTokenSource.Dispose();
                _cancellationTokenSource = null;
            }
        }
    }

    /// <summary>
    /// 取消循环释放资源
    /// </summary>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
