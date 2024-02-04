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
public class Cssc1v1SearchModel : ITableSearchModel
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
    public string? DQSIDN { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数名称")]
    [AutoGenerateColumn(Sortable = true)]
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
    [Display(Name = "原始值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQYSZ { get; set; }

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
    /// 
    /// </summary>
    public Cssc1v1SearchModel()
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

        if (!string.IsNullOrEmpty(DQSIDN))
        {
            ret.Add(new SearchFilterAction(nameof(Cssc1v1Entity.DQSIDN), DQSIDN));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Cssc1v1Entity.ID), ID));
        }
        if (!string.IsNullOrEmpty(DQCSMC))
        {
            ret.Add(new SearchFilterAction(nameof(Cssc1v1Entity.DQCSMC), DQCSMC));
        }
        if (!string.IsNullOrEmpty(DQCLTYPES))
        {
            ret.Add(new SearchFilterAction(nameof(Cssc1v1Entity.DQCLTYPES), DQCLTYPES));
        }

        if (!string.IsNullOrEmpty(DQCSPY))
        {
            ret.Add(new SearchFilterAction(nameof(Cssc1v1Entity.DQCSPY), DQCSPY));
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
        DQSIDN = null;
        DQCSMC = null;
        DQCLTYPES = null;
        DQCSPY = null;

    }
}


