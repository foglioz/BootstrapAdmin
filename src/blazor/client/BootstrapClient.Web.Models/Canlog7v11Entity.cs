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
[TableName("CANAPIDX4V11LOG")]
[PrimaryKey("ID")]

public class Canlog7v11Entity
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
    public string? APID_010A { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "复合帧数据总长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? FRA_LEN_010A { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TAPID_010A { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SCNTC_010A { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序列计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SCNT_010A { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LEN_010A { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT901 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT902 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT903 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT904 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT905 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT906 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT907 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT908 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT909 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT910 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT911 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT912 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT913 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT914 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT915 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT916 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT917 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT918 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT919 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT920 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT921 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT922 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT923 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT924 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT925 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT926 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT927 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT928 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压压传电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT929 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压压传电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT930 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀电流采集标定斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT931 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀电流采集标定截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT932 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀电流设置标定斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT933 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀电流设置标定截距a ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT934 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传电压 - 压力映射计算斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT935 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传电压 - 压力映射计算截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT936 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压压传电压 - 压力映射计算斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT937 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压压传电压 - 压力映射计算截距a ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT938 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "差错域")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT939 { get; set; }





}
