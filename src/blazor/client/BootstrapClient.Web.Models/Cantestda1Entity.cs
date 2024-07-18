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
[TableName("CANTESTDA")]
[PrimaryKey("ID")]

public class Cantestda1Entity
{
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ID序号")]
    [AutoGenerateColumn(Sortable = true)]
    public int ID { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "档案编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DABH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "项目编号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? XMBH { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "产品编号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CPDH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "产品编码")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CPBM { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "产品名称")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CPMC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "实验编码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SYBM { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "实验最大次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SYZDCS { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "实验已测次数")]
    [AutoGenerateColumn(Sortable = true)]
    public int SYYCCS { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "实验预计开始时间")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTime SYKSSJ { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "实验预计结束时间")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTime SYJSSJ { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "实验有效性")]
    [AutoGenerateColumn(Sortable = true)]
    public bool SYYXX { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "实验大纲")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SYDG { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "实验人员")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SYCSRY { get; set; }









}
