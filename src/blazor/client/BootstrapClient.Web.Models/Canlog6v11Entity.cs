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
[TableName("CANAPIDX3V11LOG")]
[PrimaryKey("ID")]

public class Canlog6v11Entity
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
    public string? APID_010B { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "复合帧数据总长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? FRA_LEN_010B { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TAPID_010B { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SCNTC_010B { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序列计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SCNT_010B { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LEN_010B { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量调节异常超时退出  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极熄弧退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电流异常退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN不通信退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出             ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN 不通信")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A 中断计数异常    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通道编号  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B中断计数异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据类型不对    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通讯帧超时        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分区序号0 - 3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "常规遥测包1请求计数低14bit")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序号       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量调节异常超时退出  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极熄弧退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电流异常退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN不通信退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出             ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN 不通信")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A 中断计数异常    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通道编号  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B中断计数异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据类型不对    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通讯帧超时        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分区序号0 - 3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "常规遥测包1请求计数低14bit")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序号       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT2037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量调节异常超时退出  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极熄弧退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电流异常退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN不通信退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出             ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN 不通信")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A 中断计数异常    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通道编号  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B中断计数异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据类型不对    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通讯帧超时        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分区序号0 - 3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "常规遥测包1请求计数低14bit")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序号       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT3037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量调节异常超时退出  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极熄弧退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电流异常退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN不通信退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出             ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN 不通信")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A 中断计数异常    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通道编号  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B中断计数异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据类型不对    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通讯帧超时        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分区序号0 - 3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "常规遥测包1请求计数低14bit")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序号       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT4037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量调节异常超时退出  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极熄弧退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电流异常退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN不通信退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出             ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN 不通信")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A 中断计数异常    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通道编号  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B中断计数异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据类型不对    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通讯帧超时        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分区序号0 - 3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "常规遥测包1请求计数低14bit")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序号       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT5037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量调节异常超时退出  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极熄弧退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电流异常退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN不通信退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出             ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN 不通信")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A 中断计数异常    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通道编号  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B中断计数异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据类型不对    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通讯帧超时        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分区序号0 - 3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "常规遥测包1请求计数低14bit")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序号       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT6037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量调节异常超时退出  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极熄弧退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电流异常退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN不通信退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出             ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN 不通信")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A 中断计数异常    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通道编号  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B中断计数异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据类型不对    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通讯帧超时        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分区序号0 - 3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "常规遥测包1请求计数低14bit")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序号       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT7037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量调节异常超时退出  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极熄弧退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电流异常退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN不通信退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出             ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN 不通信")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A 中断计数异常    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通道编号  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B中断计数异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据类型不对    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通讯帧超时        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分区序号0 - 3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "常规遥测包1请求计数低14bit")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序号       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT8037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量调节异常超时退出  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极熄弧退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电流异常退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN不通信退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出             ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN 不通信")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A 中断计数异常    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通道编号  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B中断计数异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据类型不对    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通讯帧超时        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分区序号0 - 3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "常规遥测包1请求计数低14bit")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序号       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT9037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量调节异常超时退出  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极熄弧退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电流异常退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN不通信退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出             ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN 不通信")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A 中断计数异常    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通道编号  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B中断计数异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据类型不对    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通讯帧超时        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分区序号0 - 3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "常规遥测包1请求计数低14bit")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序号       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量调节异常超时退出  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极熄弧退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电流异常退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN不通信退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出             ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN 不通信")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A 中断计数异常    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通道编号  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B中断计数异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据类型不对    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通讯帧超时        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分区序号0 - 3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "常规遥测包1请求计数低14bit")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序号       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT11037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量调节异常超时退出  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极熄弧退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电流异常退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN不通信退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出             ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN 不通信")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A 中断计数异常    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通道编号  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B中断计数异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据类型不对    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通讯帧超时        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分区序号0 - 3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "常规遥测包1请求计数低14bit")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序号       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT12037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量调节异常超时退出  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极熄弧退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电流异常退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN不通信退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出             ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN 不通信")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A 中断计数异常    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通道编号  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B中断计数异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据类型不对    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通讯帧超时        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分区序号0 - 3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "常规遥测包1请求计数低14bit")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序号       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT13037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量调节异常超时退出  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极熄弧退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电流异常退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN不通信退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出             ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN 不通信")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A 中断计数异常    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通道编号  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B中断计数异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据类型不对    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通讯帧超时        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分区序号0 - 3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "常规遥测包1请求计数低14bit")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序号       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT14037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量调节异常超时退出  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极熄弧退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电流异常退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN不通信退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出             ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN 不通信")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A 中断计数异常    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通道编号  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B中断计数异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据类型不对    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通讯帧超时        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分区序号0 - 3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "常规遥测包1请求计数低14bit")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序号       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT15037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量调节异常超时退出  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极熄弧退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电流异常退出        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN不通信退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出           ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出             ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN 不通信")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A 中断计数异常    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通道编号  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B中断计数异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据类型不对    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通讯帧超时        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分区序号0 - 3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "常规遥测包1请求计数低14bit")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序号       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT16037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "差错域")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CRC { get; set; }




}
