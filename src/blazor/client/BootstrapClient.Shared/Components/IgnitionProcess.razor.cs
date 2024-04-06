// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.Web.Shared.Services;

namespace BootstrapClient.Web.Shared.Components;

public partial class IgnitionProcess : IDisposable
{
    [Inject]
    [NotNull]
    private IIgnitionService? IgnitionService { get; set; }

    private CancellationTokenSource? _tokenSource;

    private List<ConsoleMessageItem> _messages = new();

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    protected override void OnParametersSet()
    {
        base.OnParametersSet();

        while (true)
        {
            var message = IgnitionService.Take();
            if (message.HasValue)
            {
                _messages.Add(new ConsoleMessageItem()
                {
                    Message = message.Value.Message
                });
            }
            else
            {
                break;
            }
        }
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
                    await InvokeAsync(StateHasChanged);
                }
            });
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
