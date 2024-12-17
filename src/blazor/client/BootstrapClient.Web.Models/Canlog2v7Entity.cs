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
[TableName("CANAPIDS7LOG")]
[PrimaryKey("ID")]

public class Canlog2v7Entity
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
    public string? APID_0002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据总长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "遥测请求指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "正确指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最近执行指令码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流变化率估计值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀增量控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_8 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_9 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "外部复位引脚复位计")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_10 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "app运行标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_11 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_12 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "正常点火 / 二次点火            ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_13 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "断电复位                    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_14 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "总线指令复位                ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_15 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器连续4s数据采集异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_16 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀自主开关 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_17 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "看门狗使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_18 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许对当前下位机软件更新")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_19 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许标定参数注入")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_20 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器诊断使能标志  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_21 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自主控制模式切换")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_22 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀固定开环控制使能标志  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_23 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "固定控制固定开环控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_24 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "固定地址注入成功标志  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_25 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀自主诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_26 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流自主闭环开关  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_27 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "微分开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_28 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分支切换与否")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_29 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_30 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_31 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据帧丢包      ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_32 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通信校验和不对  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_33 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制异常退出使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_34 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据类型不对    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_35 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通讯帧超时        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_36 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU复位次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_37 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软EDAC故障计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_38 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀自主开关序号       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_39 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采电流误差异常 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_40 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀流量调节控制异常 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_41 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀状态             ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_42 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源自主关闭       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_43 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源发生过流保护")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_44 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流滤波使能       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_45 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力滤波使能 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_46 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通道编号            ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_47 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "引入积分控制项         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_48 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许比例阀控制输出     ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_49 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀允许滤波开关     ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_50 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_51 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前模式中立即令执行条数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_52 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流控制使能标志   ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_53 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "扩张状态滤波发散      ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_54 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀1使能 / 屏蔽   ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_55 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀2使能 / 屏蔽   ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_56 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀3使能 / 屏蔽   ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_57 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀1驱动主备状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_58 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀2驱动主备状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_59 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀3驱动主备状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_60 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CANB复位计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_61 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "内部数据1")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_62 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "内部数据2")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_63 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器点火累计开机次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_64 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "期望控制流量计算误差")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_65 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_66 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CANA复位计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_67 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_68 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_69 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_70 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU外壳温度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_71 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_72 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D5 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? APID_0002DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据总长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "遥测请求指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "正确指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最近执行指令码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流变化率估计值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀增量控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_8DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_9DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "外部复位引脚复位计")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_10DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "app运行标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_11DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_12DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "正常点火 / 二次点火            ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_13DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "断电复位                    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_14DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "总线指令复位                ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_15DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器连续4s数据采集异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_16DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀自主开关 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_17DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "看门狗使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_18DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许对当前下位机软件更新")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_19DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许标定参数注入")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_20DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器诊断使能标志  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_21DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自主控制模式切换")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_22DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀固定开环控制使能标志  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_23DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "固定控制固定开环控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_24DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "固定地址注入成功标志  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_25DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀自主诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_26DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流自主闭环开关  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_27DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "微分开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_28DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分支切换与否")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_29DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_30DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_31DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据帧丢包      ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_32DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通信校验和不对  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_33DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制异常退出使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_34DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN数据类型不对    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_35DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通讯帧超时        ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_36DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU复位次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_37DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软EDAC故障计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_38DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀自主开关序号       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_39DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采电流误差异常 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_40DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀流量调节控制异常 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_41DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀状态             ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_42DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源自主关闭       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_43DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源发生过流保护")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_44DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流滤波使能       ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_45DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力滤波使能 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_46DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通道编号            ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_47DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "引入积分控制项         ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_48DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许比例阀控制输出     ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_49DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀允许滤波开关     ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_50DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双CAN不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_51DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前模式中立即令执行条数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_52DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流控制使能标志   ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_53DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "扩张状态滤波发散      ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_54DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀1使能 / 屏蔽   ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_55DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀2使能 / 屏蔽   ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_56DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀3使能 / 屏蔽   ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_57DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀1驱动主备状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_58DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀2驱动主备状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_59DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀3驱动主备状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_60DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CANB复位计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_61DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "内部数据1")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_62DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "内部数据2")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_63DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器点火累计开机次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_64DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "期望控制流量计算误差")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_65DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_66DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CANA复位计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_67DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_68DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_69DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_70DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU外壳温度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_71DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4_72DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D5DEC { get; set; }











}
