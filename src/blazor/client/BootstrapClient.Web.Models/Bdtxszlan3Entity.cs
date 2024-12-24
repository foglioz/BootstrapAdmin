// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using PetaPoco;
using System.ComponentModel.DataAnnotations;

namespace BootstrapClient.DataAccess.Models;

/// <summary>
/// 数据库实体类
/// </summary>
[TableName("BDSBTXLAN1")]
[PrimaryKey("ID")]

public class Bdtxszlan3Entity
{
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ID序号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ID { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "AD标定Y1K")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? ADGY1K { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "AD标定Y2K")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? ADGY2K { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "AD标定Y3K")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? ADGY3K { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "AD标定Y1B")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? ADGY1B { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "AD标定Y2B")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? ADGY2B { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "AD标定Y3B")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? ADGY3B { get; set; }


}
