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
public class Cssc3v1SearchModel : ITableSearchModel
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
    [Display(Name = "参数代号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DX1SIDN { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数名称")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DX1CSMC { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数偏移")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DX1CSPY { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数掩码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DX1CSYM { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "处理类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DX1CLTYPES { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "处理方法")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DX1CLBF { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "计算参数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DX1JSCS { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工程值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DX1GCZ { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "原始值2进制")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DX1YSZ { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "原始值16进制")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DX1YSZ16 { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最大值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DX1MAX { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最小值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DX1MIN { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DX1BBS { get; set; }

     

    /// <summary>
    /// 
    /// </summary>
    public Cssc3v1SearchModel()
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

        if (!string.IsNullOrEmpty(DX1SIDN))
        {
            ret.Add(new SearchFilterAction(nameof(Cssc3v1Entity.DX1SIDN), DX1SIDN));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Cssc3v1Entity.ID), ID));
        }
        if (!string.IsNullOrEmpty(DX1CSMC))
        {
            ret.Add(new SearchFilterAction(nameof(Cssc3v1Entity.DX1CSMC), DX1CSMC));
        }
        if (!string.IsNullOrEmpty(DX1CLTYPES))
        {
            ret.Add(new SearchFilterAction(nameof(Cssc3v1Entity.DX1CLTYPES), DX1CLTYPES));
        }

        if (!string.IsNullOrEmpty(DX1CSPY))
        {
            ret.Add(new SearchFilterAction(nameof(Cssc3v1Entity.DX1CSPY), DX1CSPY));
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
        DX1SIDN = null;
        DX1CSMC = null;
        DX1CLTYPES = null;
        DX1CSPY = null;

    }
}


