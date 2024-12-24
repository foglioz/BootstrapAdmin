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
[TableName("CANGDDZCSZRBT7")]
[PrimaryKey("ID")]

public class Cangddzcszrbt1v7Entity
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
    [Display(Name = "CAN卡特殊字符")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CANS { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开始帧头信息")]
    [AutoGenerateColumn(Sortable = true)]
    public string? KSZT { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "注入项目ID")]
    [AutoGenerateColumn(Sortable = true)]
    public int XXID { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "注入项目名称")]
    [AutoGenerateColumn(Sortable = true)]
    public string? XXMC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "中间帧头信息")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZJZT { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "末尾帧头信息")]
    [AutoGenerateColumn(Sortable = true)]
    public string? JSZT { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN地址编码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DZ { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "计数标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? JSBS { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "累计计数")]
    [AutoGenerateColumn(Sortable = true)]
    public int? LJJS { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包第一帧")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ID1 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? YYBS { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包中间帧")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ID2 { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包结束帧")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ID3 { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包头1字节")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SJB1 { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包头2字节")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SJB2 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包头3字节")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SJB3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包头4字节补偿值")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? SJB4 { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包头5字节")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SJB5 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包头6字节")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SJB6 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包头7字节")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SJB7 { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "所属协议ID")]
    [AutoGenerateColumn(Sortable = true)]
    public int? XYID { get; set; }







}
