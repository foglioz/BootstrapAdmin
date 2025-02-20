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
[TableName("RS422GZZMSPZ")]
[PrimaryKey("ID")]

public class Rs422gzzmspz1Entity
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
    [Display(Name = "电推进工作子模式字代号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? GZDH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字名称")]
    [AutoGenerateColumn(Sortable = true)]
    public string? GZMC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "有效性")]
    [AutoGenerateColumn(Sortable = true)]
    public bool YXX { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "协议特征码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? XYBH { get; set; }




}
