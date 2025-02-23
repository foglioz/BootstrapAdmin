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
[TableName("RS422APIDS3LOG")]
[PrimaryKey("ID")]

public class Rs422log2v3Entity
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
    public string? APID_00C1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "标识符")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "版本号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "副导头标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识（APID）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分组标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "源包序列计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据域长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT101 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件启动区")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT102 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "本次点火有效点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT103 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "总有效点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT104 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT105 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀P1回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT106 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT107 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器HP压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀 / 双极减压控制误差")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流变化率估计值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀增量控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "稳态下压力标定流量误差值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "期望控制流量计算误差")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT114 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU复位次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软EDAC故障计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器启动时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT117 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最近一次执行的遥控指令")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器点火累计开机次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火剩余时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT120 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前模式下立即令应答计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT121 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制稳态标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT122 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制模式")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制策略类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT124 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT125 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火电源电压有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT126 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT127 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT128 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU电源断电退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT129 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源允许故障诊断标志 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT130 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源可用性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT131 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器数据有效标志     ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT132 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "贮供流量单元使能 / 屏蔽状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT133 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀使能状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT134 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT135 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器使能状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT136 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器固定启动时间超时与否")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT137 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火使能状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT138 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传与阳极电流失配")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT139 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制模式切换使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT140 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "进入二次点火故障类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT141 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "正常点火 / 二次点火          ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT142 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT143 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT144 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀自主开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT145 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "看门狗使能状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT146 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许对当前下位机软件更新")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT147 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT148 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自主控制模式切换")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT149 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀固定开环控制使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT150 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "固定控制固定开环控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT151 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "固定地址注入成功标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT152 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀自主诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT153 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流自主闭环开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT154 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "微分开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT155 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT156 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀自主开关序号  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT157 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采电流误差异常 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT158 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀流量调节控制异常 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT159 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀工作状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT160 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源自主关闭")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT161 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源发生过流保护")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT162 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT163 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT164 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "引入积分控制项")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT165 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许比例阀控制输出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT166 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀允许滤波开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT167 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前模式中立即令执行条数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT168 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流控制使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT169 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "扩张状态滤波发散")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT170 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀1使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT171 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀2使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT172 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀3使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT173 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀1驱动主备状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT174 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀2驱动主备状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT175 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀3驱动主备状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT176 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT177 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流步长加载使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT178 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "本次阳极点火设置时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT179 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT180 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "暂态点火励磁电流校正系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT181 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极稳态电压加载节拍数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT182 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活 - 点火等待时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT183 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT184 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT185 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT186 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT187 { get; set; }





    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? APID_00C1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "标识符")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB001DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "版本号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB002DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB003DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "副导头标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB004DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识（APID）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB005DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分组标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB006DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "源包序列计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB007DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据域长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB008DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT101DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件启动区")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT102DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "本次点火有效点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT103DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "总有效点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT104DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT105DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀P1回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT106DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT107DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器HP压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀 / 双极减压控制误差")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流变化率估计值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀增量控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "稳态下压力标定流量误差值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "期望控制流量计算误差")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT114DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU复位次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软EDAC故障计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器启动时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT117DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最近一次执行的遥控指令")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器点火累计开机次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火剩余时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT120DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前模式下立即令应答计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT121DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制稳态标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT122DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制模式")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制策略类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT124DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT125DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火电源电压有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT126DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT127DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT128DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU电源断电退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT129DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源允许故障诊断标志 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT130DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源可用性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT131DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器数据有效标志     ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT132DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "贮供流量单元使能 / 屏蔽状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT133DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀使能状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT134DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT135DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器使能状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT136DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器固定启动时间超时与否")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT137DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火使能状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT138DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传与阳极电流失配")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT139DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制模式切换使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT140DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "进入二次点火故障类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT141DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "正常点火 / 二次点火")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT142DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT143DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT144DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀自主开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT145DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "看门狗使能状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT146DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许对当前下位机软件更新")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT147DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT148DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自主控制模式切换")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT149DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀固定开环控制使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT150DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "固定控制固定开环控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT151DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "固定地址注入成功标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT152DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀自主诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT153DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流自主闭环开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT154DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "微分开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT155DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT156DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀自主开关序号  ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT157DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采电流误差异常 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT158DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀流量调节控制异常 ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT159DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀工作状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT160DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源自主关闭")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT161DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源发生过流保护")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT162DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT163DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT164DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "引入积分控制项")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT165DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许比例阀控制输出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT166DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀允许滤波开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT167DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前模式中立即令执行条数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT168DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流控制使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT169DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "扩张状态滤波发散")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT170DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀1使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT171DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀2使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT172DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀3使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT173DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀1驱动主备状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT174DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀2驱动主备状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT175DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀3驱动主备状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT176DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT177DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流步长加载使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT178DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "本次阳极点火设置时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT179DEC { get; set; }




    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT180DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "暂态点火励磁电流校正系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT181DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极稳态电压加载节拍数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT182DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活 - 点火等待时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT183DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT184DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT185DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT186DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT187DEC { get; set; }




}
