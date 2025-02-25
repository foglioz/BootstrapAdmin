// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.PetaPoco.Services;
using Microsoft.Extensions.Options;
using PetaPoco;
using System.Globalization;

namespace BootstrapClient.Web.Shared.Shared;

/// <summary>
/// 
/// </summary>
public partial class CultureChooser
{
    [Inject]
    [NotNull]
    private IOptionsMonitor<BootstrapBlazorOptions>? BootstrapOptions { get; set; }

    [Inject]
    [NotNull]
    private NavigationManager? NavigationManager { get; set; }

    [Inject]
    private DatabaseConfigurationContext Context { get; set; }

    private string? ClassString => CssBuilder.Default("culture-selector")
        .AddClassFromAttributes(AdditionalAttributes)
        .Build();

    private string SelectedCulture { get; set; } = CultureInfo.CurrentCulture.Name;

    [NotNull]
    private string? Label { get; set; }

    private Task SetCulture(SelectedItem item)
    {
        // 使用 api 方式 适用于 Server-Side 模式
        if (SelectedCulture != item.Value)
        {
            var culture = item.Value;
            var uri = new Uri(NavigationManager.Uri).GetComponents(UriComponents.PathAndQuery, UriFormat.SafeUnescaped);
            var query = $"?culture={Uri.EscapeDataString(culture)}&redirectUri={Uri.EscapeDataString(uri)}";

            Context.Name = GetDatabaseName(culture);

            // use a path that matches your culture redirect controller from the previous steps
            NavigationManager.NavigateTo("/Culture/SetCulture" + query, forceLoad: true);
        }
        return Task.CompletedTask;
    }

    private string GetDisplayName(CultureInfo culture)
    {
        return culture.NativeName;
    }

    private static string GetDatabaseName(string culture)
    {
        var ret = "zxrh";
        if (culture == "en-US")
        {
            ret = "zxrhen";
        }
        else if (culture == "fa-IR")
        {
            ret = "zxrhfa";
        }
        return ret;
    }
}
