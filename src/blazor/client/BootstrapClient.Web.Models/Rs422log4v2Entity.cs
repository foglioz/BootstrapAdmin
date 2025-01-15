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
[TableName("RS422APIDX1V2LOG")]
[PrimaryKey("ID")]

public class Rs422log4v2Entity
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
    public string? APID_00C3 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "帧头")]
    [AutoGenerateColumn(Sortable = true)]
    public string? HEAD_00C3 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "数据类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DATA_00C3 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "数据域长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DATAL_00C3 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "包标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT301 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "累计运行时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT302 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "遥测返回帧计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT303 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "遥控命令接收计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT304 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "最近接收遥控命令ID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT305 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "压传前后两拍超差门限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT306 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "阳极电流前后两拍的电流超差极限值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT307 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "比例阀流量调节时间系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT308 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "压传常值故障诊断时间限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT309 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "励磁电流误差阈值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT310 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "比例阀输出控制电流与回采电流误差系阈值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT311 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "低压压力传感器最大测量范围")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT312 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "阳极稳态电压加载节拍数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT313 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "比例阀控制电流上限值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT314 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "压力测量异常误差阈值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT315 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "阴极1默认流量支路")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT316 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "阴极2默认流量支路")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT317 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT318 { get; set; }


}
