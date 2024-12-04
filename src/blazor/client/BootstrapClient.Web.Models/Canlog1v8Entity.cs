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
[TableName("CANAPIDQ8LOG")]
[PrimaryKey("ID")]

public class Canlog1v8Entity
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
    public string? APID_00FF { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本号")]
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
    [Display(Name = "备份数据接收计数（保留）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W1W2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W3W4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W5W6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W7W8 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W9W10 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W11W12 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W13W14 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W15W16 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN复位原因")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W17 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 励磁电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W18_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 点火电源电压有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W18_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W18_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W18_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极加热电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W18_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀控制稳态标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W18_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电源允许故障诊断标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W18_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电源可用性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W18_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN发送错误计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W19_b7b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN接受错误计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W19_b3b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W20 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN持续丢失时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W21 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 复位次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W22_b7b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN丢帧次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W22_b3b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN发送超过90的次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W23_b7b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN接收超过90的次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W23_b3b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作模式")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W24 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W25 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀调压控制异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W26_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W26_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W26_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极加热电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W26_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极点火电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W26_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> PPCU电源断电退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W26_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W26_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 指令 / 时间到退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W26_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 母线过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W27_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流长时间限流维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W27_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 触持电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W27_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W27_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W27_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 双CAN不通讯退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W27_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W27_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W27_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W28W29 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀 / 稳压器控制误差")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W30W31 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W32W33 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W34W35 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W36W37 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W38W39 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流变化率估计值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W40W41 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀增量控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W42W43 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极点火电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W44_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极加热电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W44_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W44_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 励磁电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W44_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 触持电源自主关闭")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W44_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W44_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W44_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W44_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W45_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W45_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀2加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W45_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀3加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W45_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 高压自锁阀1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W45_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 高压自锁阀2加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W45_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 高压自锁阀自主开关序号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W45_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 高压自锁阀自主开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W45_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器数据有效标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W46_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器数值异常跳动")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W46_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器数值异常故障")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W46_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器常值故障")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W46_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀回采电流误差异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W46_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀流量调节控制异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W46_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W46_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W46_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W47_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W47_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W47_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W47_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通道编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W47_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 断电复位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W47_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 双CAN不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W47_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 看门狗使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W47_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量控制模式（3种）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W48_b7b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 控制策略类型（3种）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W48_b5b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W48_b3b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W48_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W48_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 二次点火使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W49_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 压传与阳极电流失配")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W49_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W49_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 进入二次点火故障类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W49_b4b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 二次点火次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W49_b2b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W50_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 允许标定参数注入（内部标志）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W50_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 正常点火 | 二次点火")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W50_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W50_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W50_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 微分开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W50_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀固定开环控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W50_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 固定控制稳态控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W50_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电源发生过流保护")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 固定地址注入成功标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 校准参数注入成功标志（内部标志）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流自主闭环开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 推力器阳极启动超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 允许对当前下位机软件更新")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器压力滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 扩张状态滤波发散")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流控制使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 引入积分控制项")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 允许比例阀控制输出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀允许滤波开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀1使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀2使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀3使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀1驱动主份 / 备份")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀2驱动主份 / 备份")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀3驱动主份 / 备份")]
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
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W54 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 固件版本")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W55_b7b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 看门狗使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W55_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通信校验和错误")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W55_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通讯数据类型错误")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W55_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 固件更新")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> FALSH写入地址")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> flash读写状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN接收帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 长时间未接收到数据")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 启动指令是否发送")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> boot当前状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "异或和校验")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SUM { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? APID_00FFDEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMTDEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "遥测请求指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "正确指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D2_1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "错误指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D2_2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最近执行指令码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份数据接收计数（保留）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W1W2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W3W4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W5W6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W7W8DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W9W10DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W11W12DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W13W14DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W15W16DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN复位原因")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W17DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 励磁电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W18_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 点火电源电压有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W18_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W18_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W18_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极加热电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W18_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀控制稳态标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W18_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电源允许故障诊断标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W18_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电源可用性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W18_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN发送错误计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W19_b7b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN接受错误计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W19_b3b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W20DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN持续丢失时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W21DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 复位次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W22_b7b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN丢帧次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W22_b3b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN发送超过90的次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W23_b7b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN接收超过90的次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W23_b3b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作模式")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W24DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W25DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀调压控制异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W26_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W26_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W26_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极加热电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W26_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极点火电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W26_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> PPCU电源断电退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W26_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W26_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 指令 / 时间到退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W26_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 母线过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W27_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流长时间限流维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W27_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 触持电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W27_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W27_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W27_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 双CAN不通讯退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W27_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W27_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W27_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W28W29DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀 / 稳压器控制误差")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W30W31DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W32W33DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W34W35DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W36W37DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W38W39DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流变化率估计值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W40W41DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀增量控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W42W43DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极点火电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W44_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极加热电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W44_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W44_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 励磁电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W44_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 触持电源自主关闭")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W44_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W44_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W44_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W44_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W45_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W45_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀2加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W45_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀3加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W45_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 高压自锁阀1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W45_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 高压自锁阀2加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W45_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 高压自锁阀自主开关序号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W45_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 高压自锁阀自主开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W45_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器数据有效标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W46_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器数值异常跳动")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W46_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器数值异常故障")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W46_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器常值故障")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W46_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀回采电流误差异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W46_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀流量调节控制异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W46_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W46_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W46_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W47_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W47_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W47_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W47_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通道编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W47_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 断电复位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W47_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 双CAN不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W47_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 看门狗使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W47_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量控制模式（3种）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W48_b7b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 控制策略类型（3种）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W48_b5b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W48_b3b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W48_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W48_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 二次点火使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W49_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 压传与阳极电流失配")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W49_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W49_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 进入二次点火故障类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W49_b4b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 二次点火次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W49_b2b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W50_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 允许标定参数注入（内部标志）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W50_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 正常点火 | 二次点火")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W50_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W50_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W50_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 微分开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W50_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀固定开环控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W50_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 固定控制稳态控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W50_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电源发生过流保护")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 固定地址注入成功标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 校准参数注入成功标志（内部标志）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流自主闭环开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 推力器阳极启动超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 允许对当前下位机软件更新")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器压力滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 扩张状态滤波发散")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流控制使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 引入积分控制项")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 允许比例阀控制输出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀允许滤波开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W52_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀1使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀2使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀3使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀1驱动主份 / 备份")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀2驱动主份 / 备份")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀3驱动主份 / 备份")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W54DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 固件版本")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W55_b7b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 看门狗使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W55_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通信校验和错误")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W55_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通讯数据类型错误")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W55_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 固件更新")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> FALSH写入地址")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> flash读写状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN接收帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 长时间未接收到数据")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 启动指令是否发送")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> boot当前状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W56_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "异或和校验")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SUMDEC { get; set; }





}
