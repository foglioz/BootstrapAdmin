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
[TableName("CANAPIDX4LOG")]
[PrimaryKey("ID")]

public class Canlog8Entity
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
    [Display(Name = "包序列标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SID_00CA { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序列计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CNT_00CA { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LEN_00CA { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阳极电压采集斜率b ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT901 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阳极电压采集截距a ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT902 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阳极电压设置斜率b ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT903 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阳极电源设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT904 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阳极电流A采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT905 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阳极电流A采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT906 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阳极电流B采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT907 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阳极电流B采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT908 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份励磁电流采集斜率b ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT909 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份励磁电流采集截距a ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT910 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份励磁电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT911 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份励磁电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT912 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极加热采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT913 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极加热采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT914 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极加热电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT915 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极加热电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT916 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极加热电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT917 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极加热电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT918 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极点火电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT919 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极点火电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT920 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极触持电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT921 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极触持电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT922 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极触持电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT923 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极触持电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT924 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份低压传感器1电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT925 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份低压传感器1电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT926 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份低压传感器2电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT927 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份低压传感器2电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT928 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份高压传感器电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT929 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份高压传感器电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT930 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阳极电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT931 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阳极电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT932 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阳极电压设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT933 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阳极电源设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT934 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阳极电流A采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT935 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阳极电流A采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT936 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阳极电流B采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT937 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阳极电流B采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT938 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份励磁电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT939 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份励磁电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT940 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份励磁电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT941 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份励磁电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT942 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极加热采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT943 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极加热采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT944 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极加热电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT945 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极加热电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT946 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极加热电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT947 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极加热电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT948 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极点火电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT949 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极点火电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT950 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极触持电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT951 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极触持电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT952 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极触持电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT953 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极触持电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT954 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份低压传感器1电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT955 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份低压传感器1电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT956 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份低压传感器2电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT957 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份低压传感器2电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT958 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份高压传感器电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT959 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份高压传感器电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT960 { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压1滤波值斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT961 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压1滤波值截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT962 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压2滤波值斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT963 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压2滤波值截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT964 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压滤波值斜率b ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT965 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压滤波值截距a ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT966 { get; set; }














    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT967 { get; set; }






}
