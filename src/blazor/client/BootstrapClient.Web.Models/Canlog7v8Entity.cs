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
[TableName("CANAPIDX4V8LOG")]
[PrimaryKey("ID")]

public class Canlog7v8Entity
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
    public string? APID_00FD { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DataLen { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "遥测分类号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "遥测请求指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "正确指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D2_1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "错误指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D2_2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最近执行指令码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份数据接收计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压采集斜率b ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W1W2W3W4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压采集截距a ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W5W6W7W8 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压设置斜率b ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W9W10W11W12 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W13W14W15W16 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W17W18W19W20 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W21W22W23W24 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W25W26W27W28 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W29W30W31W32 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流采集斜率b ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W33W34W35W36 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流采集截距a ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W37W38W39W40 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W41W42W43W44 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W45W46W47W48 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W49W50W51W52 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53W54W55W56 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W57W58W59W60 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W61W62W63W64 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W65W66W67W68 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W69W70W71W72 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W73W74W75W76 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W77W78W79W80 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W81W82W83W84 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W85W86W87W88 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W89W90W91W92 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W93W94W95W96 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W97W98W99W100 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W101W102W103W104 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W105W106W107W108 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W109W110W111W112 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压压传电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W113W114W115W116 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压压传电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W117W118W119W120 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压力值斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W121W122W123W124 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压力值截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W125W126W127W128 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压压力值斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W129W130W131W132 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压压力值截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W133W134W135W136 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀电流采集标定斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W137W138W139W140 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀电流采集标定截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W141W142W143W144 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀电流设置标定斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W145W146W147W148 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀电流设置标定截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W149W150W151W152 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "异或校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W153 { get; set; }





}
