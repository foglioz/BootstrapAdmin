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
[TableName("APIDQ_Script")]
[PrimaryKey("ID")]

public class Cssc1v1Entity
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
    [Display(Name = "参数代号")]
    [AutoGenerateColumn(Sortable = true, Width = 150)]
    public string? DQSIDN { get; set; }

   

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数名称")]
    [AutoGenerateColumn(Sortable = true, Width = 300)]
    public string? DQCSMC { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数偏移")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQCSPY { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数掩码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQCSYM { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "长度 bit")]
    [AutoGenerateColumn(Sortable = true)]
    public string? bit { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "处理类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQCLTYPES { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "处理方法")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQCLBF { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "计算参数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQJSCS { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工程值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQGCZ { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "原始值2进制")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQYSZ { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "原始值16进制")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQYSZ16 { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最大值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQMAX { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最小值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQMIN { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQBBS { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "报警指示灯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQBJ { get; set; }




}
