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
[TableName("CANAPIDS9LOG")]
[PrimaryKey("ID")]

public class Canlog2v9v1Entity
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
    public string? APID_00C4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "复合帧数据总长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? FHLEN_00C4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TAPID_00C4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序列标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SID_00C4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序列计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CNT_00C4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LEN_00C4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流变化率估计值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT101 { get; set; }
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
    [Display(Name = "APP运行标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT105 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "外部复位引脚复位计数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT106 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极1累计点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT107 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极2累计点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT132 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT108 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT109 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 正常点火 / 二次点火")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 断电复位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 总线指令复位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器连续4s数据采集异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流变化率预警")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 看门狗使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极选择失败")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量支路选择与当前工作主备阴极不匹配")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 微分开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极累计点火超过阈值是否切换")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前工作阴极累计点火时间超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器故障诊断")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 单双阴极除气选择")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀固定开环控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 固定开环控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 允许进入测试模式")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 黑盒数据保存使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 固定地址注入成功标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 开环比例阀电流自主计算")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流自主闭环开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 允许标定参数注入")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 黑盒数据下载完成")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 双CAN不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN数据帧丢包")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通道编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通讯帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU复位次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT114 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 高压自锁阀自主开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 工作子模式字异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀流量调节控制异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量控制超差使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电源允许故障诊断标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 触持电源自主关闭")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT117 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 双压传数据融合")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 允许对当前PCM进行软件上注")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 引入积分控制项")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 允许比例阀控制输出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀允许滤波开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最近一次执行的遥控指令")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT120 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "期望控制流量计算误差")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT121 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 当前模式中立即令执行条数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT122_b7b6b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 自检测电压健康信号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT122_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电源发生过流保护")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT122_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流控制使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT122_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 扩张状态滤波发散")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT122_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流步长加载使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT122_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> SV1使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> SV2使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> SV3使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> SV4使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> SV5使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT124 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流A")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT125 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流B")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT126 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器启动时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT127 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CANA 中断计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT129 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CANB 中断计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT130 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT128 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT133 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? APID_00C4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "复合帧数据总长度")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? FHLEN_00C4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TAPID_00C4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序列标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? SID_00C4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序列计数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? CNT_00C4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包长度")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? LEN_00C4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流变化率估计值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT101DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀增量控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT102DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT103DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT104DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "APP运行标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT105DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "外部复位引脚复位计数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT106DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极1累计点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT107DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极2累计点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT132DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT108DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT109DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 正常点火 / 二次点火")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT110_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 断电复位")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT110_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 总线指令复位")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT110_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器连续4s数据采集异常")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT110_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流变化率预警")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT110_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 看门狗使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT110_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极选择失败")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT110_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量支路选择与当前工作主备阴极不匹配")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT110_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT111_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 微分开关")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT111_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阴极累计点火超过阈值是否切换")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT111_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前工作阴极累计点火时间超时")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT111_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器故障诊断")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT111_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 单双阴极除气选择")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT111_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀固定开环控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT111_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 固定开环控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT111_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 允许进入测试模式")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT112_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 黑盒数据保存使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT112_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 固定地址注入成功标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT112_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 开环比例阀电流自主计算")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT112_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流自主闭环开关")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT112_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 允许标定参数注入")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT112_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 黑盒数据下载完成")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT112_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT112_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 双CAN不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT113_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT113_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT113_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN数据帧丢包")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT113_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT113_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通道编号")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT113_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT113_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> CAN通讯帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT113_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU复位次数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT114DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT115DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 高压自锁阀自主开关")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT116_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 工作子模式字异常")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT116_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT116_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀流量调节控制异常")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT116_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 流量控制超差使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT116_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀状态")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT116_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 电源允许故障诊断标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT116_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 触持电源自主关闭")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT116_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT117DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT118DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT119_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT119_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 低压传感器滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT119_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 双压传数据融合")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT119_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 允许对当前PCM进行软件上注")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT119_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 引入积分控制项")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT119_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 允许比例阀控制输出")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT119_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 比例阀允许滤波开关")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT119_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最近一次执行的遥控指令")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT120DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "期望控制流量计算误差")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT121DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 当前模式中立即令执行条数")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT122_b7b6b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 自检测电压健康信号")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT122_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电源发生过流保护")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT122_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 阳极电流控制使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT122_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> 扩张状态滤波发散")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT122_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流步长加载使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT122_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT123_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT123_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> SV1使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT123_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> SV2使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT123_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> SV3使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT123_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> SV4使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT123_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " >> SV5使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT123_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT123_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT124DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流A")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT125DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流B")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT126DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器启动时间")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT127DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CANA 中断计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT129DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CANB 中断计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public decimal? TMT130DEC { get; set; }




    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT128DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT133DEC { get; set; }







}
