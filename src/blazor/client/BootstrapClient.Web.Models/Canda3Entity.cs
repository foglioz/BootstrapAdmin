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
[TableName("CANDA3")]
[PrimaryKey("ID")]

public class Canda3Entity
{
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ID序号")]
    [AutoGenerateColumn(Sortable = true)]
    public int ID { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "档案编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DABH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU名称")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? PPCUMC { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU类型")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? PPCULX { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU编号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? PPCUBH { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU有效性")]
    [AutoGenerateColumn(Sortable = true)]
    public bool PPCUYXX { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "创建时间")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTime TIME { get; set; }















}
