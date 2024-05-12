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
[TableName("PIDDYYCLOG1")]
[PrimaryKey("ID")]

public class Piddyyclog1Entity
{
    /// <summary>
    /// 标定项 ID
    /// </summary>
    [Display(Name = "标定项 ID")]
    [AutoGenerateColumn(Ignore = true)]
    public int YID { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ID序号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ID { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "标定次数")]
    [AutoGenerateColumn(Sortable = true)]
    public int Statistics1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传1目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public float DYYCMBZ1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传1回踩值")]
    [AutoGenerateColumn(Sortable = true)]
    public float DYYCHCZ1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "上限值")]
    [AutoGenerateColumn(Sortable = true)]
    public float WDMAX { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "下限值")]
    [AutoGenerateColumn(Sortable = true)]
    public float WDMIN { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "生成时间")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTime TIME { get; set; }
}
