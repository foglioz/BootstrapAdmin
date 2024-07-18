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
[TableName("CANLANPZ")]
[PrimaryKey("ID")]

public class Canlanpz1Entity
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
    [Display(Name = "CAN分组包")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CANPFZ { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN发送模式")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CANMODE { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN分组")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CANFZ { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN名称")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CANMC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN型号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CANXH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CANIP地址")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CANIP { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源端口")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public int CANPORT { get; set; }
   







}
