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
[TableName("RS422GDDZCSZR10V2")]
[PrimaryKey("ID")]

public class Rs422gddzcszr10v2Entity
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
    [Display(Name = "指令代码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLDM { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令名称")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLMC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令原始参数")]
    [AutoGenerateColumn(Sortable = true)]
    public float ZLYSCS { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令当前参数")]
    [AutoGenerateColumn(Sortable = true)]
    public float ZLCS { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLLX { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令分类")]
    [AutoGenerateColumn(Sortable = true)]
    public int ZLFL { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备注说明")]
    [AutoGenerateColumn(Sortable = true)]
    public string ZLBZ { get; set; }









}
