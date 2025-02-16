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

public class Rs4227v1Entity : IRs4227vEntity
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
    public string? ZLMC { get; set; }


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
    [Display(Name = "包头表示位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? BTBBSW { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包头固定值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? BTGDZ { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包头指令长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? BTZLCD { get; set; }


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
    [Display(Name = "指令长度标识")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? ZLBBS { get; set; }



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
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "协议编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? XYBH { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    public int FHCD { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [NotNull]
    public string? FHSJ { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public int LXJG { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public bool RS422MODE { get; set; }
}

/// <summary>
/// 
/// </summary>
public interface IRs4227vEntity
{
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    int ID { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    string? XYBH { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    int FHCD { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [NotNull]
    string? FHSJ { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    string? SIDN { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    string? ZLMC { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    string? ZLZB { get; set; }

    /// <summary>
    /// 
    /// </summary>
    int ZLLX { get; set; }

    /// <summary>
    /// 
    /// </summary>
    int ZLLJCS { get; set; }
    /// <summary>
    /// 
    /// </summary>
    int LXJG { get; set; }

    /// <summary>
    /// 
    /// </summary>
    int Delay { get; set; }

    /// <summary>
    /// 
    /// </summary>
    bool RS422MODE { get; set; }
}
