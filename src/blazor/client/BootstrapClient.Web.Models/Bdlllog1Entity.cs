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
[TableName("BDLLLOG1")]
[PrimaryKey("ID")]

public class Bdlllog1Entity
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
    [Display(Name = "设置电流值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? MBYLZ { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "反馈电流值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? FKYLZ { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "生成时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TIME { get; set; }

     













}
