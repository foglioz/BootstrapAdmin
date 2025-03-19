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
[TableName("RS422APIDX4V4LOG")]
[PrimaryKey("ID")]

public class Rs422log6v4Entity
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
    public string? APID_00CA { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "标识符")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "版本号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "副导头标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识（APID）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分组标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "源包序列计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据域长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB008 { get; set; }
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
    [Display(Name = "阳极电流A采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT905 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流A采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT906 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流B采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT907 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流B采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT908 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT909 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT910 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT911 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT912 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT913 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT914 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT915 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT916 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT917 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT918 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT919 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT920 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT921 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT922 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT923 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT924 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT925 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT926 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT927 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT928 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传1电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT929 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传1电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT930 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传2电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT931 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传2电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT932 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压压传电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT933 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压压传电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT934 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压1电压 - 压力映射值斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT935 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压1电压 - 压力映射值截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT936 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压2电压 - 压力映射值斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT937 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压2电压 - 压力映射值截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT938 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压电压 - 压力映射值斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT939 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压电压 - 压力映射值截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT940 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PCM比例阀电流采集标定斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT941 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PCM比例阀电流采集标定斜率a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT942 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PCM比例阀电流设置标定斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT943 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PCM比例阀电流设置标定斜率a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT944 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10000 { get; set; }





}
