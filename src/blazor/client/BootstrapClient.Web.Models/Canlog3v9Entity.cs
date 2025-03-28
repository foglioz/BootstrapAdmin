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
[TableName("CANAPIDPQ9LOG")]
[PrimaryKey("ID")]

public class Canlog3v9Entity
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
    public string? APID_00C7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "复合帧数据总长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? FHZLEN_00C7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TAPID_00C7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序列标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SID_00C7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序列计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CNT_00C7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LEN_00C7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量调节异常超时退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT014_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT014_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT014_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极加热电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT014_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极点火电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT014_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> PPCU电源断电退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT014_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT014_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 指令 / 时间到退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT014_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT015_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT015_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT015_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT015_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT015_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT015_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT015_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT015_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 二次点火使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT028_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 压传与阳极电流失配")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT028_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量控制模式切换使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT028_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 进入二次点火故障类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT028_b4b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 二次点火次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT028_b2b1b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火剩余时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "本次阳极点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极点火电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 加热电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 励磁电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 主份功率母线")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 备份功率母线")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> PPU单元主备使用")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 主备阴极使用保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀P1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀SV1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀SV2加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀SV3加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀SV4加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀SV5加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 高压自锁阀2开 / 关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 高压自锁阀1开 / 关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021_b0 { get; set; }



  /// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "贮供流量单元使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023_b7 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "母线过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023_b6 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "比例阀P1使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023_b5 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023_b4 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "比例阀有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023_b3 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "低压传感器LP1使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023_b2 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "低压传感器LP2使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023_b1 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "推力器固定启动时间超时与否")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023_b0 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT024 { get; set; }

















    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT0000 { get; set; }







}
