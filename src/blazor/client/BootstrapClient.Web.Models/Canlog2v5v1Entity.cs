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
[TableName("CANAPIDS5LOG")]
[PrimaryKey("ID")]

public class Canlog2v5v1Entity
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
    public string? TAPID_00C4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "复合帧数据总长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? FRA_LEN_00C4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? APID_00C4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "标志包序列计数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? SCNT_00C4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包长度")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? LEN_00C4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流变化率估计值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT101 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀增量控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT102 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT103 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT104 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT105 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT106 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "外部复位引脚复位计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT107_0 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "app运行标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT107 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 正常点火 / 二次点火")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 断电复位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 总线指令复位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器连续4s数据采集异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 自锁阀自主开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 看门狗使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT114 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 允许对当前下位机软件更新")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 允许标定参数注入")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT117 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 自主控制模式切换")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀固定开环控制使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 固定控制固定开环控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT120 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 固定地址注入成功标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT121 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀自主诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT122 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流自主闭环开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 微分开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT124 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 分支切换与否")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT125 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN_A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT126 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN_B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT127 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN数据帧丢包")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT128 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT129 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量控制异常退出使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT130 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT131 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通讯帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT132 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU复位次数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT133 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软EDAC故障计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT134 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 自锁阀自主开关序号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT135 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀回采电流误差异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT136 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀流量调节控制异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT137 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT138 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 触持电源自主关闭")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT139 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电源发生过流保护")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT140 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT141 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT142 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通道编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT143 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 引入积分控制项")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT144 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 允许比例阀控制输出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT145 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀允许滤波开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT146 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 双CAN不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT147 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 当前模式中立即令执行条数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT148 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流控制使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT149 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 扩张状态滤波发散")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT150 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀1使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT151 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀2使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT152 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀3使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT153 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀1驱动主备状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT154 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀2驱动主备状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT155 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀3驱动主备状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT156 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CANB复位计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT157 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "内部数据1")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT158 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "内部数据2")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT159 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器启动时间")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT160 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "期望控制流量计算误差")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT161 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最近一次执行的遥控指令")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT162 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CANA复位计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT163 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT164 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT165 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT166 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT167 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT168 { get; set; }






    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "复合帧数据总长度")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal FRA_LEN_00C4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal APID_00C4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "标志包序列计数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal SCNT_00C4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包长度")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal LEN_00C4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流变化率估计值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT101DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀增量控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT102DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT103DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT104DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT105DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT106DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "外部复位引脚复位计数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT107_0DEC { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "app运行标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT107DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT108DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 正常点火 / 二次点火")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT109DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 断电复位")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT110DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 总线指令复位")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT111DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器连续4s数据采集异常")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT112DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 自锁阀自主开关")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT113DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 看门狗使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT114DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 允许对当前下位机软件更新")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT115DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 允许标定参数注入")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT116DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT117DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 自主控制模式切换")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT118DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀固定开环控制使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT119DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 固定控制固定开环控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT120DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 固定地址注入成功标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT121DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀自主诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT122DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流自主闭环开关")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT123DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 微分开关")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT124DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 分支切换与否")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT125DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN_A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT126DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN_B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT127DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN数据帧丢包")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT128DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT129DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量控制异常退出使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT130DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT131DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通讯帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT132DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU复位次数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT133DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软EDAC故障计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT134DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 自锁阀自主开关序号")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT135DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀回采电流误差异常")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT136DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀流量调节控制异常")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT137DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀状态")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT138DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 触持电源自主关闭")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT139DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电源发生过流保护")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT140DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT141DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT142DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通道编号")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT143DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 引入积分控制项")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT144DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 允许比例阀控制输出")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT145DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀允许滤波开关")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT146DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 双CAN不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT147DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 当前模式中立即令执行条数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT148DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流控制使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT149DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 扩张状态滤波发散")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT150DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀1使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT151DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀2使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT152DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀3使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT153DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀1驱动主备状态")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT154DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀2驱动主备状态")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT155DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电磁阀3驱动主备状态")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT156DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CANB复位计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT157DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "内部数据1")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT158DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "内部数据2")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT159DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器启动时间")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT160DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "期望控制流量计算误差")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT161DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最近一次执行的遥控指令")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT162DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CANA复位计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT163DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT164DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT165DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT166DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本号")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT167DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal TMT168DEC { get; set; }




}
