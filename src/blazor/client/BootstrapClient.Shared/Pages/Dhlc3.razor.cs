// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.Web.Core;

namespace BootstrapClient.Web.Shared.Pages;

/// <summary>
/// 
/// </summary>
public partial class Dhlc3
{
    private int SelectedBdItem { get; set; }

    private List<SelectedItem> DhsydaItems { get; set; } = new();

    [Inject]
    [NotNull]
    private IDhsyda3? Dhsyda3Service { get; set; }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        DhsydaItems.AddRange(Dhsyda3Service.GetAll().Where(i => i.YXX).Select(i => new SelectedItem(i.ID.ToString(), $"{i.SYBH}（{i.SYYJXH}-{i.SYYJBH}-{i.SYFZR}-{i.SYMS} 预计：{i.DHYJCS} 次 每次间隔：{i.MCDHJG} ms 累计第 {i.SYLJCS} 次）")));
    }
}
