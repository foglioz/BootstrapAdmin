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
[TableName("BDKGDY")]
[PrimaryKey("ID")]

public class Bdkzkgsb2Entity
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
    [Display(Name = "设备名称")]
    [AutoGenerateColumn(Sortable = true)]
    public string SBMC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "设备IP")]
    [AutoGenerateColumn(Sortable = true)]
    public string KGIP { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "设备端口")]
    [AutoGenerateColumn(Sortable = true)]
    public int KGPORT { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令命令")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CXZZL { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令命令描述")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLMS { get; set; }















}
