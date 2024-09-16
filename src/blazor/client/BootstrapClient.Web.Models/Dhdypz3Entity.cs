// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using Microsoft.VisualBasic;
using PetaPoco;
using System.ComponentModel.DataAnnotations;

namespace BootstrapClient.DataAccess.Models;

/// <summary>
/// 数据库实体类
/// </summary>
[TableName("DHDYPZ3")]
[PrimaryKey("ID")]

public class Dhdypz3Entity
{
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ID序号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public int ID { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源编号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYBH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源名称")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYMC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源型号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYXH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源IP地址")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYIP { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源端口")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public int DYPORT { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源描述0")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? MS000 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源远程指令")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? YCMS { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源描述1")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? MS001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "查询电源打开指令")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CXDYDKZT { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源描述2")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? MS002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "查询电源设置电压指令")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CXDYSZDY { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源描述3")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? MS003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "查询电源设置电流指令")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CXDYSZDL { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源描述4")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? MS004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "查询电源实时电压指令")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CXDYSSDY { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源描述5")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? MS005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "查询电源实时电流指令")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CXDYSSDL { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源描述6")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? MS006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源设置电压指令")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYSZDY { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源描述7")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? MS007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源设置电流指令")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYSZDL { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源描述8")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? MS008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源设置电压0V")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYSZDY0 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源描述9")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? MS009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源设置电流0A")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYSZDL0 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源描述10")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? MS010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "关闭电源输出")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYGB { get; set; }










}
