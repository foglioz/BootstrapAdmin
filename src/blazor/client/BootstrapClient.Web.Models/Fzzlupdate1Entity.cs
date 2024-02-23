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
[TableName("MNFZTXCSRS422")]
[PrimaryKey("ID")]

public class Fzzlupdate1Entity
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
    [Display(Name = "通讯设备组别")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZBBH { get; set; }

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
    public int TXBMID { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯协议")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TypeCommunication { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯串口接口")]
    [AutoGenerateColumn(Sortable = true)]
    public string? JKID { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "串口波特率")]
    [AutoGenerateColumn(Sortable = true)]
    public int BAUD { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "串口波特位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? bit { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "串口停止位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? Stopbit { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "Parity")]
    [AutoGenerateColumn(Sortable = true)]
    public string? Parity { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TypeXY { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验开始位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? JYKSW { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验结束位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? JYJSW { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "超时ms")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CS { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "查询状态指令")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CXZTZL { get; set; }











}
