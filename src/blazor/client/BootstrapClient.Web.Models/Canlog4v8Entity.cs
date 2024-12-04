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
[TableName("CANAPIDX1V8LOG")]
[PrimaryKey("ID")]

public class Canlog4v8Entity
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
    public string? APID_00FE { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DataLen { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "遥测分类号")]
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
    [Display(Name = "备份数据接收计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时长上限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W1W2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时长上限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W3W4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活点火长上限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W5W6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器启动固定时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W7W8 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量固定开环输出稳定时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W9W10 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极除气时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W11W12 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活1阶段加热时间(阴极激活0.8A加热时间)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W13W14 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活2阶段加热时间(阴极激活1.5A加热时间)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W15W16 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活3阶段加热时间(阴极激活2.0A加热时间)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W17W18 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活4阶段加热时间(阴极激活2.5A加热时间)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W19W20 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活5阶段加热时间(阴极激活2.9A加热时间)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W21W22 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活6阶段加热时间(阴极激活3.2A加热时间)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W23W24 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火 / 触持电源加电时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W25W26 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流闭环前的开环时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W27W28 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双极减压调整时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W29W30 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火完毕阴极除气整秒计时器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W31W32 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流熄弧时间阈值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W33W34 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火误差时间阈值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W35W36 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火最大点火次数值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W37W38 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PID比例常数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W39W40 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PID积分常数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W41W42 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PID微分常数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W43W44 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PID流量控制死区门限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W45W46 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ADRC观测器极点配置距离")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W47W48 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ADRC扰动补偿")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W49W50 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PID动态控制误差限幅")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W51W52 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PID稳态控制误差限幅")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53W54 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流闭环的控制量修正系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W55W56 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极流量控制时延周期数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W57W58 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量 - 电压标定斜率b（低压传感器）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W59W60 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量 - 电压标定截距a （低压传感器）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W61W62 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量 - 开环控制电流标定斜率b(比例阀)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W63W64 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量 - 开环控制电流标定截距a(比例阀)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W65W66 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流 - 流量标定斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W67W68 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流 - 流量标定截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W69W70 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电流维持误差门限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W71W72 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电压维持误差门限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W73W74 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火成功后触持电流判读误差门限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W75W76 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开环初期阶段流量校正系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W77W78 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀控制压力稳态误差系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W79W80 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传失配阈值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W81W82 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火电流异常下限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W83W84 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "系统总功率上限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W85W86 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压故障电压判据")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W87W88 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W89W90 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火成功电流有效值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W91W92 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活1阶段加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W93W94 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活2阶段加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W95W96 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活3阶段加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W97W98 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活4阶段加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W99W100 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活5阶段加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W101W102 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活6阶段加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W103W104 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W105W106 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极稳态电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W107W108 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极暂态电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W109W110 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极冲洗流量值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W111W112 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀开阀动作电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W113W114 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀控制限幅电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W115W116 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W117W118 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W119W120 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "异或和校验")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SUM { get; set; }











}
