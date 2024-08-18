// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.Web.Shared.Components;

namespace BootstrapClient.Web.Shared.Extensions;

internal static class DialogServiceExtensions
{
    public static async Task ShowIgnitionDialog(this DialogService dialogService) => await dialogService.Show(new DialogOption()
    {
        Title = "点火进度",
        IsDraggable = true,
        ShowMaximizeButton = true,
        Component = BootstrapDynamicComponent.CreateComponent<IgnitionProcess>()
    });

    public static async Task ShowIgnition2Dialog(this DialogService dialogService) => await dialogService.Show(new DialogOption()
    {
        Title = "点火进度",
        IsDraggable = true,
        ShowMaximizeButton = true,
        Component = BootstrapDynamicComponent.CreateComponent<IgnitionProcess>()
    });

    public static async Task ShowIgnition3Dialog(this DialogService dialogService) => await dialogService.Show(new DialogOption()
    {
        Title = "点火进度",
        IsDraggable = true,
        ShowMaximizeButton = true,
        Component = BootstrapDynamicComponent.CreateComponent<Ignition2Process>()
    });
}
