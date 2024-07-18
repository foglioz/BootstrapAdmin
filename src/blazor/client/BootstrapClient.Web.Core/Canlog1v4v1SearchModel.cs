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
public class Canlog1v4v1SearchModel : ITableSearchModel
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
    [Display(Name = "包头")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W01W02 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包类型识别字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W03W04 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W05 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W06 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W07W08 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W09W10 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W11W12 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W13W14 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W15W16 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W17W18 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W19W20 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W21W22 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W23W24 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W25W26 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W27W28 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W29W30 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W31W32 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W33W34 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W35W36 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀 / 双极减压控制误差")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W37W38 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器启动时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W39W40 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量调节异常超时退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W41_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W41_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W41_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极加热电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W41_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极点火电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W41_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> PPCU电源断电退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W41_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W41_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 指令 / 时间到退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W41_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W42_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W42_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W42_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W42_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W42_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W42_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W42_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W42_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "本次阳极点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W43W44W45W56 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器点火累计时长（整秒）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W47W48W49W50 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 励磁电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 点火电源电压有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极加热电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 控制稳态标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电源允许故障诊断标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电源可用性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器数据有效标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器数值异常跳动")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器数值异常故障")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器常值故障")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀2加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀3加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 高压自锁阀1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 高压自锁阀2加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极点火电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W54_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极加热电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W54_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W54_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 励磁电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W54_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W54_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W54_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W54_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W54_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 贮供流量单元使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W55_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W55_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W55_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W55_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W55_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 推力器固定启动时间超时与否")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W55_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W55_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W55_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量控制模式")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56_b7b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 控制策略类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56_b5b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56_b3b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器使用")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器点火累计开机次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W57W58 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前模式下立即令应答计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W59W60 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流变化率估计值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W61W62 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀增量控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W63W64 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "三取二内存读取异常计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W65W66 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU复位次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W67W68 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软EDAC故障计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W69W70 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 断电复位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W71_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器连续4s数据采集异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W71_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 看门狗使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W71_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 正常点火 / 二次点火")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W71_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 自锁阀自主开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W71_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W71_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W71_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W71_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W72_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 自主控制模式切换")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W72_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 微分开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W72_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 分支切换与否")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W72_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W72_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀固定开环控制使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W72_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 固定控制固定开环控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W72_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 12V自检测电压健康信号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W72_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 高压自锁阀自主开关序号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W73_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W73_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 固定地址注入成功标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W73_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 开环比例阀电流自主计算")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W73_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流自主闭环开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W73_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W73_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W73_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W73_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前模式中立即令执行条数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W74 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W75_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W75_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W75_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W75_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量控制异常退出使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W75_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 双CAN不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W75_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通道编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W75_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W75_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W76_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀回采电流误差异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W76_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀流量调节控制异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W76_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W76_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 触持电源自主关闭")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W76_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀允许滤波开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W76_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W76_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W76_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电源发生过流保护")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W77_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W77_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器压力滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W77_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W77_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流控制使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W77_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 引入积分控制项")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W77_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 允许比例阀控制输出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W77_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 扩张状态滤波发散")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W77_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 二次点火使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W78_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 压传与阳极电流失配")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W78_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量控制模式切换使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W78_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 进入二次点火故障类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W78_b4b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 二次点火次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W78_b2b1b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀1使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W79_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀2使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W79_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀3使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W79_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀1驱动主份 / 备份")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W79_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀2驱动主份 / 备份")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W79_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀3驱动主份 / 备份")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W79_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W79_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W79_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CANB复位计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W80 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CANA复位计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W81 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火剩余时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W82 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "期望控制流量计算误差")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W83 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W84W85 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W86_b7b6b5b4b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "看门狗使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W86_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通信校验和错误")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W86_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通讯数据类型错误")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W86_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许最小模式运行")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W87_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "固件更新")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W87_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "FALSH写入地址")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W87_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "flash读写状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W87_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN接收帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W87_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "长时间未接收到数据")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W87_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "启动指令是否发送")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W87_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "boot当前状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W87_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "异或和校验")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W88W89 { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "时间戳")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTimeRangeValue Time { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public Canlog1v4v1SearchModel()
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
            ret.Add(new SearchFilterAction(nameof(Canlog1v4v1Entity.APID_00C0), APID_00C0));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Canlog1v4v1Entity.ID), ID));
        }
        if (!string.IsNullOrEmpty(W05))
        {
            ret.Add(new SearchFilterAction(nameof(Canlog1v4v1Entity.W05), W05));
        }
        if (!string.IsNullOrEmpty(W06))
        {
            ret.Add(new SearchFilterAction(nameof(Canlog1v4v1Entity.W06), W06));
        }

        if (Time.Start > DateTime.MinValue)
        {
            ret.Add(new SearchFilterAction(nameof(Canlog1v4v1Entity.Time), Time.Start, FilterAction.GreaterThanOrEqual));
        }

        if (Time.End > DateTime.MinValue)
        {
            ret.Add(new SearchFilterAction(nameof(Canlog1v4v1Entity.Time), Time.End, FilterAction.LessThanOrEqual));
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
        W05 = null;
        W06 = null;
        Time = new DateTimeRangeValue
        {
            Start = DateTime.Now.AddDays(-1),
            End = DateTime.Now
        };


    }
}


