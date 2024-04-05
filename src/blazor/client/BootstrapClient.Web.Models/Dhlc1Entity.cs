// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using Microsoft.VisualBasic;
using PetaPoco;
using System.ComponentModel.DataAnnotations;

namespace BootstrapClient.DataAccess.Models;

/// <summary>
/// 数据库实体类
/// </summary>
[TableName("DHLC1")]
[PrimaryKey("ID")]

public class Dhlc1Entity
{
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ID序号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public int ID { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源编号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYBH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源名称")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYMC{ get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令名称")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? ZLMC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源指令")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYZL { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源指令排序")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? LCPX { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数值")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYCS { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "判断值")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public float PDTJ1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源延时")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public int DYYS { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "算法模式")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public int? CLLX { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "是否生效")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public bool YXX { get; set; }
}
