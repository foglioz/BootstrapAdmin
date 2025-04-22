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
[TableName("CANAPIDQ10LOG")]
[PrimaryKey("ID")]

public class Canlog1v10v1Entity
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
    [Display(Name = "数据长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DhDl { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "遥测请求指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "正确指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W2_b7654 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "错误指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W2_b3210 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令执行状态码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "预留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "加热电源电压")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W5W6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "加热电源电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W7W8 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极电源电压")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W9W10 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极电源电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W11W12 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源电压")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W13W14 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W15W16 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器（压传P1）")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W17W18 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器（压传P2）")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W19W20 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN复位原因")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W21 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火成功标志位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W22 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN发送错误计数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W23 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN接收错误计数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W24 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "接收指令代号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W25 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN持续丢失时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W26 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 复位次数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W27_b7654 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN丢帧次数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W27_b3210 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN发送超过90的次数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W28_b7654 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN接收超过90的次数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W28_b3210 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 预留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W29_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 激活流程")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W29_b6543 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 除气流程")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W29_b210 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "系统当前工作模式")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W30 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流过高")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W31_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流过低")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W31_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压区压力过高")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W31_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压区压力过低")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W31_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 预留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W31_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极延时未点着")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W31_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电压异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W31_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极延时未点着")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W31_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电源IO状态量")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W32_b76 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 加热电源1的IO状态量")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W32_b54 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极电源1的IO状态量")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W32_b32 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀的IO状态量")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W32_b10 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W33W34W35 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火时长使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W36 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 二次点火使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W37_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 压传与阳极电流失配")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W37_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W37_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 进入二次点火故障类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W37_b43 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 二次点火次数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W37_b210 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量调节异常超时退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W38_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W38_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W38_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极加热电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W38_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极点火电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W38_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> PPCU电源断电退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W38_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W38_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 指令 / 时间到退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W38_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W39_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W39_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W39_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W39_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W39_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W39_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W39_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W39_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀P1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W40_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀SV1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W40_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀SV2加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W40_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀SV3加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W40_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀SV5加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W40_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 高压自锁阀1开 / 关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W40_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 高压自锁阀2开 / 关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W40_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 高压自锁阀自主开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W40_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量控制模式（3种）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W41_b76 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 控制策略类型（3种）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W41_b54 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通道编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W41_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 双CAN不通讯退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W41_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 看门狗使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W41_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流自主闭环开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W41_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀1使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W42_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀2使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W42_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀3使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W42_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀1驱动主份 / 备份")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W42_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀2驱动主份 / 备份")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W42_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀3驱动主份 / 备份")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W42_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通道编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W42_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 双CAN不通讯退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W42_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 励磁电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W43_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W43_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W43_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极加热电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W43_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极1、阴极2是否自主切换")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W43_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀控制稳态标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W43_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电源允许故障诊断标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W43_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电源可用性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W43_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W44W45 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀 / 稳压器控制误差")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W46W47 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电压")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W48W49 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W50W51 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W52W53 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀增量控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W54W55 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器启动时间")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W56W57 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W58 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 当前工作阴极序号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W59_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 微分开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W59_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 引入积分控制项")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W59_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 单 / 双阴极除气选择")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W59_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 当前的点火方式")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W59_b3210 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令错误原因")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W60 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SUM { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? APID_00FFDEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据长度")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? DhDlDEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本号")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "遥测请求指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "正确指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W2_b7654DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "错误指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W2_b3210DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令执行状态码")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "预留")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "加热电源电压")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W5W6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "加热电源电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W7W8DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极电源电压")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W9W10DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极电源电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W11W12DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源电压")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W13W14DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W15W16DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器（压传P1）")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W17W18DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器（压传P2）")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W19W20DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN复位原因")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W21DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火成功标志位")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W22DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN发送错误计数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W23DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN接收错误计数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W24DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "接收指令代号")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W25DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN持续丢失时间")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W26DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 复位次数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W27_b7654DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN丢帧次数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W27_b3210DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN发送超过90的次数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W28_b7654DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN接收超过90的次数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W28_b3210DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 预留")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W29_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 激活流程")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W29_b6543DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 除气流程")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W29_b210DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "系统当前工作模式")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W30DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流过高")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W31_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流过低")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W31_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压区压力过高")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W31_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压区压力过低")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W31_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 预留")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W31_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极延时未点着")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W31_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电压异常")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W31_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极延时未点着")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W31_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电源IO状态量")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W32_b76DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 加热电源1的IO状态量")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W32_b54DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极电源1的IO状态量")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W32_b32DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀的IO状态量")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W32_b10DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W33W34W35DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火时长使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W36DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 二次点火使能")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W37_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 压传与阳极电流失配")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W37_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W37_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 进入二次点火故障类型")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W37_b43DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 二次点火次数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W37_b210DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量调节异常超时退出")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W38_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W38_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W38_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极加热电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W38_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极点火电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W38_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> PPCU电源断电退出")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W38_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W38_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 指令 / 时间到退出")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W38_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W39_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W39_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W39_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W39_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W39_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W39_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W39_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W39_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀P1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W40_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀SV1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W40_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀SV2加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W40_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀SV3加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W40_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀SV5加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W40_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 高压自锁阀1开 / 关")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W40_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 高压自锁阀2开 / 关")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W40_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 高压自锁阀自主开关")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W40_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量控制模式（3种）")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W41_b76DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 控制策略类型（3种）")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W41_b54DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通道编号")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W41_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 双CAN不通讯退出")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W41_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 看门狗使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W41_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流自主闭环开关")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W41_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀1使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W42_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀2使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W42_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀3使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W42_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀1驱动主份 / 备份")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W42_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀2驱动主份 / 备份")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W42_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀3驱动主份 / 备份")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W42_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通道编号")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W42_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 双CAN不通讯退出")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W42_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 励磁电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W43_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W43_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W43_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极加热电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W43_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极1、阴极2是否自主切换")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W43_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀控制稳态标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W43_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电源允许故障诊断标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W43_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电源可用性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W43_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W44W45DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀 / 稳压器控制误差")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W46W47DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电压")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W48W49DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W50W51DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W52W53DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀增量控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W54W55DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器启动时间")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W56W57DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W58DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 当前工作阴极序号")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W59_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 微分开关")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W59_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 引入积分控制项")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W59_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 单 / 双阴极除气选择")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W59_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 当前的点火方式")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W59_b3210DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令错误原因")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? W60DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? SUMDEC { get; set; }




}
