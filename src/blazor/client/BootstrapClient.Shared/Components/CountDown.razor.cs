// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

namespace BootstrapClient.Web.Shared.Components;

/// <summary>
/// 
/// </summary>
public partial class CountDown
{
    private int _count;

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task StartAsync()
    {
        _count = 10;
        _ = Task.Run(() => InvokeAsync(StateHasChanged));
        while (_count > 0)
        {
            await Task.Delay(1000);
            _count--;
            StateHasChanged();
        }
    }
}
