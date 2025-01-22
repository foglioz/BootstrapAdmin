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
[TableName("RS422APIDX4V2LOG")]
[PrimaryKey("ID")]

public class Rs422log7v2Entity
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
    public string? APID_00C9 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "帧头")]
    [AutoGenerateColumn(Sortable = true)]
    public string? HEAD_00C9 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DATA_00C9 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据域长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DATAL_00C9 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令标识字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT610 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT611 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT612 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT613 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT614 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT615 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀P1回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT616 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT617 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT618 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT619 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT620 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT621 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT622 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT623 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT624 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT625 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT626 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT627 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT628 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT629 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT630 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT631 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT632 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT633 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT634 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT635 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT636 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT637 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT638 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT639 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT640 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT641 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT642 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通讯帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT643 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT644 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT645 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU内部自检温度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT646 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT647 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT648 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT649 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT650 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT651 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀P1回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT652 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT653 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT654 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT655 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT656 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT657 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT658 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT659 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT660 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT661 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT662 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT663 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT664 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT665 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT666 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT667 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT668 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT669 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT670 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT671 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT672 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT673 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT674 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT675 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT676 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT677 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT678 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通讯帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT679 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT680 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT681 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU内部自检温度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT682 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT683 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT684 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT685 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT686 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT687 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀P1回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT688 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT689 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT690 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT691 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT692 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT693 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT694 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT695 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT696 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT697 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT698 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT699 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT700 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT701 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT702 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT703 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT704 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT705 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT706 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT707 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT708 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT709 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT710 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT711 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT712 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT713 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT714 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通讯帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT715 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT716 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT717 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU内部自检温度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT718 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT719 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT720 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT721 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT722 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT723 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀P1回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT724 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT725 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT726 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT727 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT728 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT729 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT730 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT731 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT732 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT733 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT734 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT735 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT736 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT737 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT738 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT739 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT740 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT741 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT742 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT743 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT744 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT745 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT746 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT747 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT748 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT749 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT750 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通讯帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT751 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT752 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT753 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU内部自检温度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT754 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT755 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT756 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT757 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT758 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT759 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀P1回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT760 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT761 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT762 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT763 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT764 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT765 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT766 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT767 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT768 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT769 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT770 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT771 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT772 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT773 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT774 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT775 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT776 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT777 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT778 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT779 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT780 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT781 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT782 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT783 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT784 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT785 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT786 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通讯帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT787 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT788 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT789 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU内部自检温度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT790 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT791 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT792 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT793 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT794 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT795 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀P1回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT796 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT797 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT798 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT799 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT800 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT801 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT802 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT803 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT804 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT805 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT806 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT807 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT808 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT809 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT810 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT811 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT812 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT813 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT814 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT815 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT816 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT817 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT818 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT819 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT820 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT821 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT822 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通讯帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT823 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT824 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT825 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU内部自检温度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT826 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT827 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT828 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT829 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT830 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT831 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀P1回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT832 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT833 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT834 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT835 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT836 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT837 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT838 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT839 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT840 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT841 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT842 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT843 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT844 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT845 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT846 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT847 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT848 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT849 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT850 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT851 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT852 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT853 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT854 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT855 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT856 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT857 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT858 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通讯帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT859 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT860 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT861 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU内部自检温度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT862 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT863 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT864 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT865 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT866 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT867 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀P1回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT868 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT869 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT870 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT871 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT872 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT873 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT874 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT875 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT876 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT877 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT878 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT879 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT880 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT881 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT882 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT883 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT884 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT885 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT886 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT887 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT888 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT889 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT890 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT891 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT892 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT893 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT894 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通讯帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT895 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT896 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT897 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU内部自检温度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT898 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT899 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT900 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT901 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT902 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT903 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀P1回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT904 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT905 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT906 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT907 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT908 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT909 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT910 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT911 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT912 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT913 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT914 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT915 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT916 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT917 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT918 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT919 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT920 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT921 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT922 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT923 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT924 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT925 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT926 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT927 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT928 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT929 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT930 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通讯帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT931 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT932 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT933 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU内部自检温度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT934 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT935 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT936 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT937 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT938 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT939 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀P1回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT940 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT941 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT942 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT943 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT944 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT945 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT946 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT947 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT948 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT949 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT950 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT951 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT952 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT953 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT954 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT955 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT956 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT957 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT958 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT959 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT960 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT961 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT962 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT963 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT964 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT965 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT966 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通讯帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT967 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT968 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT969 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU内部自检温度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT970 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT971 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT972 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT973 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT974 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT975 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀P1回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT976 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT977 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT978 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT979 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT980 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT981 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT982 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT983 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT984 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT985 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT986 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT987 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT988 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT989 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT990 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT991 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT992 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT993 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT994 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT995 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT996 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT997 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT998 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT999 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1000 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通讯帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU内部自检温度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀P1回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1038 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通讯帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1039 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1040 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1041 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU内部自检温度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1042 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1043 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1044 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1045 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1046 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1047 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀P1回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1048 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1049 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1050 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1051 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1052 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1053 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1054 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1055 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1056 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1057 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1058 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1059 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1060 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1061 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1062 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1063 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1064 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1065 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1066 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1067 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1068 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1069 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1070 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1071 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1072 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1073 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1074 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通讯帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1075 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1076 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1077 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU内部自检温度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1078 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1079 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1080 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1081 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1082 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1083 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀P1回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1084 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1085 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1086 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1087 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1088 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1089 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1090 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1091 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1092 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1093 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1094 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1095 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1096 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1097 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1098 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1099 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1100 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1101 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1102 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1103 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1104 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1105 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1106 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1107 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1108 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1109 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1110 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通讯帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1111 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1112 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1113 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU内部自检温度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1114 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1115 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1116 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1117 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1118 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1119 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀P1回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1120 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1121 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1122 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1123 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1124 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1125 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1126 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1127 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1128 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1129 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1130 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1131 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1132 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1133 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1134 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1135 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1136 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1137 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1138 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1139 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1140 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1141 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1142 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1143 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1144 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1145 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1146 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通讯帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1147 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1148 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1149 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU内部自检温度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT1150 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT0000 { get; set; }





}
