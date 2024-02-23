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
[TableName("APIDX1_LOG_EX2")]
[PrimaryKey("ID")]

public class Cxapidqlog3v1Entity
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
    public string? DX1SIDN { get; set; }
     /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "单据标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DX1BBS { get; set; }
     /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "原始值2进制")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DX1YSZ { get; set; }
     /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工程值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DX1GCZ { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "原始值16进制")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DX1YSZ16 { get; set; }



}
