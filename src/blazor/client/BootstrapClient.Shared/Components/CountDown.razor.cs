// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

namespace BootstrapClient.Web.Shared.Components;

/// <summary>
/// 
/// </summary>
public partial class CountDown
{
    [Inject, NotNull]
    private WebSpeechService? WebSpeechService { get; set; }

    private int _count;

    private List<string> _words = ["开始单次点火", "一", "二", "三", "四", "五", "六", "七", "八", "九", "十"];

    private WebSpeechSynthesizer? _synthesizer;

    private TaskCompletionSource? _tcs;

    private CancellationTokenSource? _cancellationCountTokenSource;

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task StartAsync()
    {
        if (_synthesizer == null)
        {
            _synthesizer = await WebSpeechService.CreateSynthesizerAsync();
            _synthesizer.OnEndAsync = OnEndAsync;
        }

        _count = 10;
        _tcs = new();
        _cancellationCountTokenSource = new();
        await _synthesizer.SpeakAsync(_words[_count], "zh-CN");
        await InvokeAsync(StateHasChanged);
        await _tcs.Task;
    }

    /// <summary>
    /// 
    /// </summary>
    public void Stop()
    {
        _cancellationCountTokenSource?.Cancel();
        _cancellationCountTokenSource?.Dispose();
        _cancellationCountTokenSource = null;
        _count = 0;
        StateHasChanged();
    }

    private async Task OnEndAsync()
    {
        _count--;

        if (_count >= 0)
        {
            if (_synthesizer != null)
            {
                await _synthesizer.SpeakAsync(_words[_count], "zh-CN");
                StateHasChanged();
            }
            if (_count > 0)
            {
                try
                {
                    await Task.Delay(1000, _cancellationCountTokenSource?.Token ?? CancellationToken.None);
                }
                catch
                {
                    _tcs?.TrySetCanceled();
                }
            }
        }
        else
        {
            _tcs?.TrySetResult();
        }
    }
}
