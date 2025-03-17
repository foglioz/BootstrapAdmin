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
[TableName("CANAPIDX4V7LOG")]
[PrimaryKey("ID")]

public class Canlog8v7Entity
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
    [Display(Name = "时间戳")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTime Time { get; set; }


  /// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? APID_0005 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "数据总长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D1 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "数据类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D2 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "数据编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D3 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "阳极电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_1 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "阳极电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_2 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "阳极电压设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_3 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "阳极电压设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_4 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "阳极电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_5 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "阳极电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_6 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "励磁电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_7 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "励磁电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_8 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "励磁电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_9 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "励磁电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_10 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "励磁电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_11 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "励磁电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_12 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "阴极加热电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_13 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "阴极加热电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_14 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "阴极加热电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_15 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "阴极加热电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_16 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "阴极加热电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_17 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "阴极加热电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_18 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "阴极点火电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_19 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "阴极点火电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_20 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "阴极触持电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_21 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "阴极触持电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_22 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "阴极触持电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_23 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "阴极触持电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_24 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "阴极触持电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_25 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "阴极触持电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_26 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "低压压传电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_27 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "低压压传电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_28 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "高压压传电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_29 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "高压压传电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_30 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "比例阀电流采集标定斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_31 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "比例阀电流采集标定截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_32 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "比例阀电流设置标定斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_33 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "比例阀电流设置标定截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_34 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "低压压传电压 - 压力映射计算斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_35 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "低压压传电压 - 压力映射计算截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_36 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "高压压传电压 - 压力映射计算斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_37 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "高压压传电压 - 压力映射计算斜率a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_38 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "母线电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_39 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "母线电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_40 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "母线电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_41 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "母线电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_42 { get; set; }
/// <summary>
/// 获得/设置 Name
/// </summary>
[Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D5 { get; set; }




}
