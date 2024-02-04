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
[TableName("BWYJSBZT")]
[PrimaryKey("ID")]

public class BwyjsbztaEntity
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
    [Display(Name = "元件编码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? YJBM { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "元件名称")]
    public string? YJMC { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "元件型号")]
    public string? YJXH { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "元件ID")]
    public string? YJID { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "元件功能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? YJGN { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "接口类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? MODE { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通信协议")]
    [AutoGenerateColumn(Sortable = true)]
    public string? COMPRO { get; set; }




    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "接口地址")]
    [AutoGenerateColumn(Sortable = true)]
    public string? IP { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "端口号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? PORT { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "是否在线")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LINE { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "是否打开")]
    [AutoGenerateColumn(Sortable = true)]
    public string? WORKS { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "查询指令")]
    [AutoGenerateColumn(Sortable = true)]
    public string? COM { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最后返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? RETURNVALUE { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备注")]
    [AutoGenerateColumn(Sortable = true)]
    public string? NOTES { get; set; }
    ///// <summary>
    ///// 获得/设置 Name
    ///// </summary>
    //[Display(Name = "时间戳")]
    //[AutoGenerateColumn(Sortable = true)]
    //public string? TIMES { get; set; }


}
