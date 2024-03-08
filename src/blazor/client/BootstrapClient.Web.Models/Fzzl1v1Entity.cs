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
[TableName("ZL_Script")]
[PrimaryKey("ID")]

public class Fzzl1v1Entity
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
    [Display(Name = "指令所属类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TypeS { get; set; }
 


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令代号")]
    [AutoGenerateColumn(Sortable = true, Searchable = true)]
    public string? SIDN { get; set; }

   

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令名称")]
    [AutoGenerateColumn(Sortable = true, Searchable = true)]
    public string? SNAME { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "延时(ms)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? Delay { get; set; }

 

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "定义类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TypeD { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令代码")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? ZLC { get; set; }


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
    public int JYKSW { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验结束位")]
    [AutoGenerateColumn(Sortable = true)]
    public int JYJSW { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? PriceXY { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "发送次数")]
    [AutoGenerateColumn(Sortable = true)]
    public int Count { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "连续发送间隔时间ms")]
    [AutoGenerateColumn(Sortable = true)]
    public int Interval { get; set; }

 
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "预计返回长度")]
    [AutoGenerateColumn(Sortable = true)]
    public int MessageLength { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验扣减补偿")]
    [AutoGenerateColumn(Sortable = true)]
    public int MessageLengthkjz { get; set; }

 















}
