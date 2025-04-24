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
[TableName("CANAPIDX2V10LOG")]
[PrimaryKey("ID")]

public class Canlog5v10Entity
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
    public string? APID_00F0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DhDl { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "上注电磁阀开启时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W0W1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "上注阳极开启时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W2W3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "预留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W4W5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "上注阴极开启时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W6W7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "上注阳极电压档位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W8W9 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "上注点火加热电源最大档位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W10W11 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "上注阴极电流阈值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W12W13 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "上注阳极电流阈值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W14W15 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极自持使能开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W16 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流告警上限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W17W18 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极自持时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W19 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 预留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W20_b7654 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W20_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W20_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 加热状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W20_b10 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开环初期阶段流量校正系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W21 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极稳态电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W22W23 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极暂态电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W24W25 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W26W27 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W28W29 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W30W31 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时长上限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W32W33 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀开阀动作电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W34W35 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁步进校正系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W36W37 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "加热电压K")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W38W39W40 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "加热电压B")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W41W42 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "加热电压B符号位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W43 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "加热电流K")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W44W45W46 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "加热电流B")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W47W48 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "加热电流B符号位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W49 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极电压K")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W50W51W52 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极电压B")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53W54 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极电压B符号位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W55 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极电流K")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56W57W58 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极电流B")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W59W60 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极电流B符号位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W61 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压K")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W62W63W64 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压B")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W65W66 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压B符号位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W67 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流K")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W68W69W70 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流B")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W71W72 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流B符号位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W73 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器K")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W74W75W76 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器B")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W77W78 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器B符号位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W79 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器K")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W80W81W82 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器B")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W83W84 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器B符号位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W85 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "加热电源电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W86W87 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "加热电源电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W88W89 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极电源电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W90W91 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极电源电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W92W93 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W94W95 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W96W97 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器(压传P1)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W98W99 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器(压传P2)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W100W101 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极除气时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W102W103 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极切换累计点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W104W105 { get; set; }

   
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "管路排气预处理时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W106W107 { get; set; }

   /// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "比例阀输出电流上限阈值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W108W109 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "阴极激活 - 点火等待时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W110W111 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "备用位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W112W113 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "备用位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W114W115 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "备用位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W116W117 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "备用位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W118W119 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "备用位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W120W121 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "备用位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W122W123 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SUM { get; set; }








}
