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
[TableName("RS422APIDX3V4LOG")]
[PrimaryKey("ID")]

public class Rs422log5v4Entity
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
    public string? APID_00CC { get; set; }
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
  [Display(Name = "阳极电流IIR滤波器系数a1")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT401 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "阳极电流IIR滤波器系数a2")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT402 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "阳极电流IIR滤波器系数a3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT403 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "阳极电流IIR滤波器系数a4")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT404 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "阳极电流IIR滤波器系数a5")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT405 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "阳极电流IIR滤波器系数a6")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT406 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "阳极电流IIR滤波器系数a7")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT407 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "阳极电流IIR滤波器系数a8")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT408 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "阳极电流IIR滤波器系数a9")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT409 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "压传 IIR滤波器系数a1")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT410 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "压传 IIR滤波器系数a2")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT411 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "压传 IIR滤波器系数a3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT412 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "压传 IIR滤波器系数a4")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT413 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "压传 IIR滤波器系数a5")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT414 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "压传 IIR滤波器系数a6")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT415 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "压传 IIR滤波器系数a7")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT416 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "压传 IIR滤波器系数a8")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT417 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "压传 IIR滤波器系数a9")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT418 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "比例阀IIR滤波器系数a1")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT419 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "比例阀IIR滤波器系数a2")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT420 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "比例阀IIR滤波器系数a3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT421 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "比例阀IIR滤波器系数a4")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT422 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "比例阀IIR滤波器系数a5")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT423 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "比例阀IIR滤波器系数a6")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT424 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "比例阀IIR滤波器系数a7")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT425 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "比例阀IIR滤波器系数a8")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT426 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "比例阀IIR滤波器系数a9")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT427 { get; set; }
/// <summary>
  /// 获得/设置 Name
  /// </summary>
  [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10000 { get; set; }




}
