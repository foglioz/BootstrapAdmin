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
[TableName("DHSYDA3")]
[PrimaryKey("ID")]

public class Dhsyda3Entity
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
    [Display(Name = "试验编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SYBH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "试验阴极型号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? SYYJXH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "试验阴极编号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? SYYJBH { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "试验预计开始时间")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTime SYKSTIME { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "试验主任设计师")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? SYFZR { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "试验参与人员")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? SYZBRY { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "试验描述")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SYMS { get; set; }

    

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "试验预计点火次数")]
    [AutoGenerateColumn(Sortable = true)]
    public int DHYJCS { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "试验间隔时间(毫秒)")]
    [AutoGenerateColumn(Sortable = true)]
    public int MCDHJG { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "试验累计次数")]
    [AutoGenerateColumn(Sortable = true)]
    public int? SYLJCS { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "试验大纲")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SYDG { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "是否生效")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public bool YXX { get; set; }


}
