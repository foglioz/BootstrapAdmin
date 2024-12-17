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
[TableName("CANAPIDX2V9LOG")]
[PrimaryKey("ID")]

public class Canlog5v9Entity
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
    public string? APID_00C8 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "复合帧数据总长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? FHZLEN_00C8 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TAPID_00C8 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序列标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SID_00C8 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序列计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CNT_00C8 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LEN_00C8 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时长上限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT501 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时长上限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT502 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活点火时长上限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT503 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主备阴极累计工作时间切换阈值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT504 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "下游管路除气预处理时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT505 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器启动固定时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT506 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量固定开环输出稳定时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT507 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极除气时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT508 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活1阶段加热时间(阴极0.8A加热时间)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT509 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活2阶段加热时间(阴极1.5A加热时间)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT510 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活3阶段加热时间(阴极2.0A加热时间)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT511 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活4阶段加热时间(阴极2.5A加热时间)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT512 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活5阶段加热时间(阴极2.9A加热时间)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT513 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活6阶段加热时间(阴极3.2A加热时间)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT514 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火加电时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT515 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流闭环前的开环时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT516 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双极减压调整时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT517 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火误差时间阈值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT518 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火完毕阴极除气整秒计时器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT519 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火最大点火次数值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT520 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流熄弧时间阈值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT521 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PID比例常数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT522 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PID积分常数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT523 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PID微分常数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT524 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PID流量控制死区门限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT525 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ADRC观测器极点配置距离")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT526 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ADRC扰动补偿")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT527 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PID动态控制误差限幅")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT528 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PID稳态控制误差限幅")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT529 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流闭环的控制量修正系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT530 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极流量控制时延周期数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT531 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流IIR滤波器系数a1")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT532 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流IIR滤波器系数a2")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT533 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流IIR滤波器系数a3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT534 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流IIR滤波器系数a4")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT535 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流IIR滤波器系数a5")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT536 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流IIR滤波器系数a6")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT537 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流IIR滤波器系数a7")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT538 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流IIR滤波器系数a8")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT539 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流IIR滤波器系数a9")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT540 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传IIR滤波器系数a1")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT541 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传IIR滤波器系数a2")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT542 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传IIR滤波器系数a3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT543 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传IIR滤波器系数a4")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT544 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传IIR滤波器系数a5")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT545 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传IIR滤波器系数a6")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT546 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传IIR滤波器系数a7")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT547 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传IIR滤波器系数a8")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT548 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传IIR滤波器系数a9")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT549 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀IIR滤波器系数a1")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT550 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀IIR滤波器系数a2")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT551 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀IIR滤波器系数a3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT552 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀IIR滤波器系数a4")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT553 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀IIR滤波器系数a5")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT554 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀IIR滤波器系数a6")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT555 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀IIR滤波器系数a7")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT556 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀IIR滤波器系数a8")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT557 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀IIR滤波器系数a9")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT558 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份流量-电压标定斜率b（低压传感器1）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT559 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份流量-电压标定截距a （低压传感器1）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT560 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份流量-电压标定斜率b（低压传感器2）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT561 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份流量-电压标定截距a （低压传感器2）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT562 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份流量 - 电压标定斜率b（低压传感器1）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT563 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份流量 - 电压标定截距a （低压传感器1）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT564 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份流量 - 电压标定斜率b（低压传感器2）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT565 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份流量 - 电压标定截距a （低压传感器2）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT566 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量 - 开环控制电流标定斜率b(比例阀)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT567 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量 - 开环控制电流标定截距a(比例阀)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT568 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流 - 流量标定斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT569 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流 - 流量标定截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT570 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传校正系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT571 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电流维持误差门限系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT572 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电压维持误差门限系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT573 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火成功后触持电流判读误差门限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT574 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开环阶段流量校正系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT575 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀控制压力稳态误差系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT576 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传失配阈值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT577 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火电流异常下限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT578 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "系统总功率上限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT579 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压故障电压判据")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT580 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT581 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火成功电流有效值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT582 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活1阶段加热电流(阴极加热电流0.8A)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT583 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活2阶段加热电流(阴极加热电流1.5A)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT584 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活3阶段加热电流(阴极加热电流2.0A)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT585 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活4阶段加热电流(阴极加热电流2.5A)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT586 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活5阶段加热电流(阴极加热电流2.9A)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT587 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活6阶段加热电流(阴极加热电流3.2A)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT588 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火加热电流(阴极加热电流3.5A)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT589 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极稳态电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT590 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极暂态电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT591 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT592 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极冲洗流量值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT593 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀开阀动作电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT594 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀控制限幅电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT595 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流上限值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT596 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "目标流量控制误差值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT597 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流下限值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT598 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流均超差报警阈值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT599 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流均流超差故障退出阈值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT600 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "目标流量阶梯步长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT601 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁校正系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT602 { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压故障阈值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT603 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT604 { get; set; }







}
