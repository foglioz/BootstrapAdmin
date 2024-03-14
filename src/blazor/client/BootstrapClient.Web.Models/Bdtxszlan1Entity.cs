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
[TableName("BDSBTXLAN")]
[PrimaryKey("ID")]

public class Bdtxszlan1Entity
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
    [NotNull]
    public string? DEVICENAME { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "IP地址")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? IPADD { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯端口号")]
    [AutoGenerateColumn(Sortable = true)]
    public int PORT { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯设备型号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? MODEL { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯设备类型")]
    [AutoGenerateColumn(Sortable = true)]
    public int SBLX { get; set; }   

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯设备查询指令")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CXZZL { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯设备默认参数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? MRCS { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数1")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CS1 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数2")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CS2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CS3 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数4")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CS4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源补偿")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYBC { get; set; }
}
