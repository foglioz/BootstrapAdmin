// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Shared.Services;
using BootstrapClient.Web.Shared.Utils;

namespace BootstrapClient.Web.Shared.Components;
/// <summary>
/// 
/// </summary>
public partial class Valve
{
    /// <summary>
    /// 
    /// </summary>
    [Parameter]
    [EditorRequired]
    [NotNull]
    public Bdkzkg1Entity? Item { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [Parameter]
    public Func<Task>? OnStatusChanged { get; set; }

    [Inject]
    [NotNull]
    private IValveService? ValveService { get; set; }

    private Color GetStatus()
    {
        var color = Color.Secondary;
        if (ValveService.Status.TryGetValue(Item.KGID, out var v) && v)
        {
            color = Color.Success;
        }
        return color;
    }

    private async Task OnClickOpenAsync()
    {
        await ValveService.SendAsync(MessageHelper.ConvertFromString(Item.KGDKZL), b => 3);
        if (Item.KGID < 0)
        {
            ValveService.AddOrUpdate(Item.KGID, true);
        }
        await TriggerStatusChanged();
    }

    private async Task OnClickCloseAsync()
    {
        await ValveService.SendAsync(MessageHelper.ConvertFromString(Item.KGGBZL), b => 3);
        if (Item.KGID < 0)
        {
            ValveService.AddOrUpdate(Item.KGID, false);
        }
        await TriggerStatusChanged();
    }

    private async Task TriggerStatusChanged()
    {
        if (OnStatusChanged != null)
        {
            await OnStatusChanged();
        }
    }

    private bool GetOpenStatus()
    {
        var ret = true;
        if (!ValveService.IsConnected)
        {
            return true;
        }
        else if (ValveService.Status.TryGetValue(Item.KGID, out var v) && !v)
        {
            ret = false;
        }
        return ret;
    }

    private bool GetCloseStatus()
    {
        var ret = true;
        if (!ValveService.IsConnected)
        {
            return true;
        }
        else if (ValveService.Status.TryGetValue(Item.KGID, out var v) && v)
        {
            ret = false;
        }
        return ret;
    }
}
