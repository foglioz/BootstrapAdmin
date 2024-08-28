// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using PetaPoco;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace BootstrapClient.DataAccess.Models;

/// <summary>
/// 数据库实体类
/// </summary>
[TableName("DHSYLOG2")]
[PrimaryKey("ID")]

public class Dhsylog2Entity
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
    [Display(Name = "档案ID")]
    [AutoGenerateColumn(Sortable = true)]
    public int? YID { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "实验档案编码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SYBH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "实验累计次数")]
    [AutoGenerateColumn(Sortable = true)]
    public int? LJCS { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "本次实验累计次数")]
    [AutoGenerateColumn(Sortable = true)]
    public int? BCLJCS { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火流程排序号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LCPX { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火执行电源编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQZXDYBH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火执行电源名称")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQZXDYMC { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火指令名称")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLMC { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火指令参数值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYCS { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火指令判断值")]
    [AutoGenerateColumn(Sortable = true)]
    public float PDTJ1 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源编号001")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYBH001 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源名称001")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYMC001 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源实时电压001")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYSSDY001 { get; set; }

    // <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源实时电流001")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYSSDL001 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源编号002")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYBH002 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源名称002")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYMC002 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源实时电压002")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYSSDY002 { get; set; }
    // <summary>
    /// 获得/设置 Name
    ///</summary>
    [Display(Name = "电源实时电流002")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYSSDL002 { get; set; }
    // <summary>
    /// 获得/设置 Name
    ///</summary>
    [Display(Name = "实时流量值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LLZ1 { get; set; }
    // <summary>
    /// 获得/设置 Name
    ///</summary>
    [Display(Name = "流量计气体类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LLQTLX1 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "生成时间")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTime TIME { get; set; }
}
