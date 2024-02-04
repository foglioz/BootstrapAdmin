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
[TableName("APIDQ_LOG_EX2")]
[PrimaryKey("ID")]

public class Cxapidqlog1v1Entity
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
    [Display(Name = "原单ID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? YSID { get; set; }
     /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "遥测代号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQSIDN { get; set; }
     /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "单据标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQBBS { get; set; }
     /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "原始值2进制")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQYSZ { get; set; }
     /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工程值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQGCZ { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "原始值16进制")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQYSZ16 { get; set; }




}
