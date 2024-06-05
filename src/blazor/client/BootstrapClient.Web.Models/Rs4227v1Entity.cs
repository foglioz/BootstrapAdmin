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
[TableName("RS422ZLPZ")]
[PrimaryKey("ID")]

public class Rs4227v1Entity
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
    [Display(Name = "指令序号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SXH { get; set; }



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
    [NotNull]
    public int Delay { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "H定义类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TypeH { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "05定义类型")]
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
    [Display(Name = "RSID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? RSID { get; set; }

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
    [Display(Name = "是否轮询")]
    [AutoGenerateColumn(Sortable = true)]
    public int ZLLX { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "是否累计计数")]
    [AutoGenerateColumn(Sortable = true)]
    public bool SFKQLJ { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "累计发送次数")]
    [AutoGenerateColumn(Sortable = true)]
    public int ZLLJCS { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "是否收藏")]
    [AutoGenerateColumn(Sortable = true)]
    public bool SFSC { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令组包")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLZB { get; set; }





}
