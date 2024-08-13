// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using System;
using System.ComponentModel.DataAnnotations;
using static System.Collections.Specialized.BitVector32;


namespace BootstrapClient.Web.Core;

/// <summary>
/// 
/// </summary>
public class Canlog1v2v1SearchModel : ITableSearchModel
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
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? APID_00C0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "时间戳")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTimeRangeValue Time { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据总长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "遥测请求指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "正确指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "错误指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最近执行指令码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字[1]")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "本次阳极点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器点火累计时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量调节异常超时退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU电源断电退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极 / 母线过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双低压压传数据融合使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份功率模块")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT038 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份功率模块")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT039 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPU功率单元主备使用")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT040 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极主备使用")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT041 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制稳态标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT042 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源允许故障诊断标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT043 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源可用性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT044 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀 / 双极减压控制误差")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT045 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT046 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "稳态下压力标定流量误差值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT047 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1数据有效标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT048 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1数值异常跳动")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT049 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1数值异常故障")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT050 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1常值故障")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT051 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2数据有效标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT052 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2数值异常跳动")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT053 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2数值异常故障")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT054 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2常值故障")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT055 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀P1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT056 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT057 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV2加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT058 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV3加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT059 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV4加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT060 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV5加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT061 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀1开 / 关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT062 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀2开 / 关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT063 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极点火 / 触持电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT064 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份励磁电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT065 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阳极电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT066 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极加热电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT067 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极点火 / 触持电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT068 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份励磁电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT069 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阳极电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT070 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极加热电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT071 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "贮供流量单元使能 / 屏蔽状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT072 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀P1使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT073 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀P1有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT074 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT075 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT076 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器固定启动时间超时与否")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT077 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1使用")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT078 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2使用")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT079 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制模式（3种）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT080 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制策略类型（3种）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT081 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量支路")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT082 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT083 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传与阳极电流失配")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT084 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制模式切换使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT085 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "进入二次点火故障类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT086 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT087 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器点火累计时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT088 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火剩余时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT089 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前模式下立即令应答计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT090 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份励磁电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT091 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份点火电源电压有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT092 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阳极电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT093 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极加热电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT094 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份励磁电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT095 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份点火电源电压有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT096 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阳极电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT097 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极加热电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT098 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备用")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT099 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流变化率估计值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT100 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀增量控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT101 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT102 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT103 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT104 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT105 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT106 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许进入测试模式")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT107 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许对当前下位机软件更新")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PCM控制单元主备使用")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份功率母线加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份功率母线加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "立即令执行标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许标定参数注入")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT114 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "正常点火 / 二次点火")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PCM复位类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "总线指令复位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT117 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器连续4s数据采集异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀自主开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "看门狗使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT120 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁比例阀压传组合错误")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT121 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "黑盒数据保存使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT122 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自主控制模式切换")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT124 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀固定开环控制使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT125 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "固定开环控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT126 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "固定地址注入成功标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT127 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀自主诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT128 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流自主闭环开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT129 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "微分开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT130 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分支切换与否")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT131 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT132 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT133 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据帧丢包")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT134 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT135 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制异常退出使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT136 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT137 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通讯帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT138 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU复位次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT139 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软EDAC故障计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT140 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀自主开关序号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT141 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采电流误差异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT142 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀流量调节控制异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT143 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT144 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源自主关闭")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT145 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源发生过流保护")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT146 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT147 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT148 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通道编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT149 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "引入积分控制项")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT150 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许比例阀控制输出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT151 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀允许滤波开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT152 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT153 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前模式中立即令执行条数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT154 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流控制使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT155 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "扩张状态滤波发散")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT156 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀1使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT157 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀2使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT158 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀3使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT159 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀4使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT160 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀5使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT161 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "黑盒数据下载完成")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT162 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CANB复位计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT163 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "内部数据1")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT164 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "内部数据2")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT165 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器启动时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT166 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "期望控制流量计算误差")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT167 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最近一次执行的遥控指令")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT168 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CANA复位计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT169 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT170 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT171 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT172 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT173 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "外部复位引脚复位计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT174 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "app运行标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT175 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT176 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT177 { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public Canlog1v2v1SearchModel()
    {
        Reset();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public IEnumerable<IFilterAction> GetSearches()
    {
        var ret = new List<IFilterAction>();

        if (!string.IsNullOrEmpty(APID_00C0))
        {
            ret.Add(new SearchFilterAction(nameof(Canlog1v2v1Entity.APID_00C0), APID_00C0));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Canlog1v2v1Entity.ID), ID));
        }
      

        if (Time.Start > DateTime.MinValue)
        {
            ret.Add(new SearchFilterAction(nameof(Canlog1v2v1Entity.Time), Time.Start, FilterAction.GreaterThanOrEqual));
        }

        if (Time.End > DateTime.MinValue)
        {
            ret.Add(new SearchFilterAction(nameof(Canlog1v2v1Entity.Time), Time.End, FilterAction.LessThanOrEqual));
        }

        return ret;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    public void Reset()
    {
        ID = null;
        APID_00C0 = null;
        
        Time = new DateTimeRangeValue
        {
            Start = DateTime.Now.AddDays(-1),
            End = DateTime.Now
        };


    }
}


