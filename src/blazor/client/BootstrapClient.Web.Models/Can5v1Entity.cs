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
[TableName("CANSJZ2")]
[PrimaryKey("ID")]
public class Can5v1Entity
{
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ID序号")]
    [AutoGenerateColumn(Sortable = true, Width = 60)]
    public string? ID { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN帧类型")]
    [AutoGenerateColumn(Sortable = true, Width = 150)]
    public string? CANZLX { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN帧类型名称")]
    [AutoGenerateColumn(Sortable = true, Width = 300)]
    public string? CANZLXMC { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN帧单帧ID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CANID1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN帧复合帧中间帧ID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CANID2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN帧复合帧结束帧ID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CANID3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ID10ID6")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ID10ID6 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ID5ID2")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ID5ID2 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ID1ID0")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ID1ID0 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RTR")]
    [AutoGenerateColumn(Sortable = true)]
    public string? RTR { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "KZBS")]
    [AutoGenerateColumn(Sortable = true)]
    public string? KZBS { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ZGS")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZGS { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? BLW { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DLC { get; set; }




}
