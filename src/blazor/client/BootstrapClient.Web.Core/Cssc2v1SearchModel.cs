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
public class Cssc2v1SearchModel : ITableSearchModel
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
    public string? DSSIDN { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数名称")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DSCSMC { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数偏移")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DSCSPY { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数掩码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DSCSYM { get; set; }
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
    public string? DSCLTYPES { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "处理方法")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DSCLBF { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "计算参数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DSJSCS { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工程值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DSGCZ { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "原始值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DSYSZ { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最大值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DSMAX { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最小值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DSMIN { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DSBBS { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public Cssc2v1SearchModel()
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

        if (!string.IsNullOrEmpty(DSSIDN))
        {
            ret.Add(new SearchFilterAction(nameof(Cssc2v1Entity.DSSIDN), DSSIDN));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Cssc2v1Entity.ID), ID));
        }
        if (!string.IsNullOrEmpty(DSCSMC))
        {
            ret.Add(new SearchFilterAction(nameof(Cssc2v1Entity.DSCSMC), DSCSMC));
        }
        if (!string.IsNullOrEmpty(DSCLTYPES))
        {
            ret.Add(new SearchFilterAction(nameof(Cssc2v1Entity.DSCLTYPES), DSCLTYPES));
        }

        if (!string.IsNullOrEmpty(DSCSPY))
        {
            ret.Add(new SearchFilterAction(nameof(Cssc2v1Entity.DSCSPY), DSCSPY));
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
        DSSIDN = null;
        DSCSMC = null;
        DSCLTYPES = null;
        DSCSPY = null;

    }
}


