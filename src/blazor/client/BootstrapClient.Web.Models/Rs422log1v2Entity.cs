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
[TableName("RS422APIDQ2V2LOG")]
[PrimaryKey("ID")]

public class Rs422log1v2Entity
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
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? APID_00C0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "帧头")]
    [AutoGenerateColumn(Sortable = true)]
    public string? HEAD_00C0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DATA_00C0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据域长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DATAL_00C0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据包标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "累计运行时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "遥测返回帧计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "遥控命令接收计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最近接收遥控命令ID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "本次阳极点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀 / 双级减压控制误差")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源电流滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量调节异常超时退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU电源断电退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT038 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT039 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火电源电压有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT040 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT041 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT042 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电源电流有效性标志 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT043 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀控制稳态标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT044 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源允许故障诊断标志 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT045 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU电源可用性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT046 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "稳态下压力标定流量误差值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT047 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器数据有效标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT048 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器数值异常跳动")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT049 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器数值异常故障")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT050 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器常值故障")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT051 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU内部温度高温警告")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT052 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "贮供流量单元使能 / 屏蔽状态 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT053 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "功率通路过流保护状态量")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT054 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "功率通路开通状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT055 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀加电状态")]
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
    [Display(Name = "电磁阀SV5加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT060 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀1开 / 关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT061 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀2开 / 关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT062 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "黑盒使能/屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT063 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主备阴极使用")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT064 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火 / 触持电源加电状态 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT065 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT066 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT067 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT068 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热输出开通状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT069 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火 / 触持输出开通状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT070 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极输出开通状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT071 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT072 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT073 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT074 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器固定启动时间超时与否")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT075 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制模式（3种）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT076 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制策略类型（3种）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT077 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT078 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传与阳极电流失配")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT079 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制模式切换使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT080 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "进入二次点火故障类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT081 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT082 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器点火累计开机次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT083 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT084 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT085 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量支路组合情况")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT086 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "支路与阴极组合不匹配")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT087 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流步长加载使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT088 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前工作阴极累计点火时间超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT089 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU母线过流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT090 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT091 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT092 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT093 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? APID_00C0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "帧头")]
    [AutoGenerateColumn(Sortable = true)]
    public string? HEAD_00C0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DATA_00C0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据域长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DATAL_00C0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据包标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT001DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "累计运行时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT002DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "遥测返回帧计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT003DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "遥控命令接收计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT004DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最近接收遥控命令ID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT005DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT006DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT007DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT008DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT009DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT010DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT011DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT012DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT013DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT014DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT015DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT016DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "本次阳极点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT017DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT018DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀 / 双级减压控制误差")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT019DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT020DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源电流滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量调节异常超时退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT024DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT025DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT026DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT027DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU电源断电退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT028DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT029DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT030DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT031DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT032DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT033DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT034DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT035DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT036DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT037DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT038DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT039DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火电源电压有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT040DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT041DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT042DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电源电流有效性标志 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT043DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀控制稳态标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT044DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源允许故障诊断标志 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT045DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU电源可用性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT046DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "稳态下压力标定流量误差值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT047DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器数据有效标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT048DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器数值异常跳动")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT049DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器数值异常故障")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT050DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器常值故障")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT051DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU内部温度高温警告")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT052DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "贮供流量单元使能 / 屏蔽状态 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT053DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "功率通路过流保护状态量")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT054DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "功率通路开通状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT055DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT056DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT057DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV2加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT058DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV3加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT059DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV5加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT060DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀1开 / 关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT061DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀2开 / 关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT062DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "黑盒使能/屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT063DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主备阴极使用")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT064DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火 / 触持电源加电状态 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT065DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT066DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT067DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT068DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热输出开通状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT069DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火 / 触持输出开通状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT070DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极输出开通状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT071DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT072DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT073DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT074DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器固定启动时间超时与否")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT075DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制模式（3种）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT076DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制策略类型（3种）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT077DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT078DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传与阳极电流失配")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT079DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制模式切换使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT080DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "进入二次点火故障类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT081DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT082DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器点火累计开机次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT083DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT084DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT085DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量支路组合情况")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT086DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "支路与阴极组合不匹配")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT087DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流步长加载使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT088DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前工作阴极累计点火时间超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT089DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU母线过流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT090DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT091DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT092DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT093DEC { get; set; }






}
