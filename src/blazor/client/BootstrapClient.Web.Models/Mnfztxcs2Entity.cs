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
[TableName("MNFZTXCAN")]
[PrimaryKey("ID")]

public class Mnfztxcs2Entity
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
    [Display(Name = "通讯设备名称")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TXMC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯设备ID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TXBMID { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯协议")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TypeCommunication { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通道ID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TDID { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CANID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CANID { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "串口波特率")]
    [AutoGenerateColumn(Sortable = true)]
    public string? bit { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "过滤类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CanFlowControl { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "过滤验收码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? FilterAcceptanceCode { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "过滤屏蔽码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? FilterMaskCode { get; set; }

   

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "超时ms")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CS { get; set; }











}
