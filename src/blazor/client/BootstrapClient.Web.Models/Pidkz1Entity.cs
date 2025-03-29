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
[TableName("PIDDYCGQ1")]
[PrimaryKey("ID")]

public class Pidkz1Entity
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
    [Display(Name = "档案ID")]
    [AutoGenerateColumn(Sortable = true)]
    public string DAID { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "目标压力（Kpa）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TarKpa { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "Kp")]
    [AutoGenerateColumn(Sortable = true)]
    public string? PIDKP { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "Ki")]
    [AutoGenerateColumn(Sortable = true)]
    public string? PIDKI { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "Kd")]
    [AutoGenerateColumn(Sortable = true)]
    public string? PIDKD { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "稳定时间（min）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? StaTime { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "稳定误差（8%）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? StaError { get; set; }









}
