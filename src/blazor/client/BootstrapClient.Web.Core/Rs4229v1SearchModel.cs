// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using System.ComponentModel.DataAnnotations;
using static System.Collections.Specialized.BitVector32;


namespace BootstrapClient.Web.Core;

/// <summary>
/// 
/// </summary>
public class Rs4229v1SearchModel : ITableSearchModel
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
    public string? Delay { get; set; }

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
    public bool ZLLX { get; set; }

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
    [Display(Name = "协议编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? XYBH { get; set; }



    /// <summary>
    /// 
    /// </summary>
    public Rs4229v1SearchModel()
    {
        Reset();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public IEnumerable<IFilterAction> GetSearches()
    {
        var ret = new List<IFilterAction>();

        if (!string.IsNullOrEmpty(SIDN))
        {
            ret.Add(new SearchFilterAction(nameof(Rs4229v1Entity.SIDN), SIDN));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Rs4229v1Entity.ID), ID));
        }
        if (!string.IsNullOrEmpty(ZLMC))
        {
            ret.Add(new SearchFilterAction(nameof(Rs4229v1Entity.ZLMC), ZLMC));
        }
        if (!string.IsNullOrEmpty(TypeH))
        {
            ret.Add(new SearchFilterAction(nameof(Rs4229v1Entity.TypeH), TypeH));
        }
        if (!string.IsNullOrEmpty(TypeD))
        {
            ret.Add(new SearchFilterAction(nameof(Rs4229v1Entity.TypeD), TypeD));
        }
        if (!string.IsNullOrEmpty(XYBH))
        {
            ret.Add(new SearchFilterAction(nameof(Can4v1Entity.XYBH), XYBH));
        }

        return ret;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    public void Reset()
    {
        ID = null;
        SIDN = null;
        ZLMC = null;
        TypeH = null;
        TypeD = null;
        XYBH = null;

    }
}


