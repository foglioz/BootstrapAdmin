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
[TableName("PIDCJLOG")]
[PrimaryKey("ID")]

public class Pidcjlog1Entity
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
    [Display(Name = "高压（Kpa）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? GYKP { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压1（Kpa）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYKP1 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压2（Kpa）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYKP2 { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压（mV）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? GYMV { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压1（mV）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYMV1 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压2（mV）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYMV2 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压1（mA）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYMA1 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压2（mA）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYMA2 { get; set; }











}
