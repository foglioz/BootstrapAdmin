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
[TableName("RS422LANPZ")]
[PrimaryKey("ID")]

public class Rs422lanpz1Entity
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
    [Display(Name = "串口分组包")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public int RS422PFZ { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "串口分组")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? RS422FZ { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "串口名称")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? RS422MC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "串口型号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? RS422XH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "串口IP地址")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? RS422IP { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "串口端口")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public int RS422PORT { get; set; }








}
