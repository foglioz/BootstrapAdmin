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
[TableName("BDKG")]
[PrimaryKey("ID")]
public class Bdkzkg1Entity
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
    [Display(Name = "开关名称")]
    [AutoGenerateColumn(Sortable = true)]
    public string KGMC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开关数量")]
    [AutoGenerateColumn(Sortable = true)]
    public int KGSL { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开关类型")]
    [AutoGenerateColumn(Sortable = true)]
    public int KGLX { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开关通道编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string KGBH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开关ID")]
    [AutoGenerateColumn(Sortable = true)]
    public int KGID { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开关状态")]
    [AutoGenerateColumn(Sortable = true)]
    public bool KGZT { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开关打开指令")]
    [AutoGenerateColumn(Sortable = true)]
    public string KGDKZL { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开关关闭指令")]
    [AutoGenerateColumn(Sortable = true)]
    public string KGGBZL { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开关服务器IP")]
    [AutoGenerateColumn(Sortable = true)]
    public string KGIP { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开关服务器端口号")]
    [AutoGenerateColumn(Sortable = true)]
    public int KGPORT { get; set; }
}
