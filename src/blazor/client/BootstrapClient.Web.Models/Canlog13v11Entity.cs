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
[TableName("CANAPIOBC11LOG")]
[PrimaryKey("ID")]

public class Canlog13v11Entity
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
    public string? APID_0101 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "包序列标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SID_0101 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "包序列计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CNT_0101 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "包长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LEN_0101 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "主备工作标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT401 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "CAN总线状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT402 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "设备工作状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT403 { get; set; }
/// <summary>
 /// 获得/设置 Name
 /// </summary>
 [Display(Name = "巡检包发送计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT404 { get; set; }











}
