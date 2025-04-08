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
    [Display(Name = "通讯设备名称")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DEVICENAME { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "IP地址")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? IPADD { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯端口号")]
    [AutoGenerateColumn(Sortable = true)]
    public int PORT { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯设备型号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? MODEL { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯设备类型")]
    [AutoGenerateColumn(Sortable = true)]
    public int SBLX { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "有效性(只能开启一个)")]
    [AutoGenerateColumn(Sortable = true)]
    public bool YXX { get; set; }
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
