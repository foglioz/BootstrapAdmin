// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using System;
using System.ComponentModel.DataAnnotations;
using static System.Collections.Specialized.BitVector32;


namespace BootstrapClient.Web.Core;

/// <summary>
/// 
/// </summary>
public class Cxapidqlog1v1SearchModel : ITableSearchModel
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
    [Display(Name = "原单ID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? YSID { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "遥测代号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQSIDN { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "单据标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQBBS { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "原始值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQYSZ { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工程值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQGCZ { get; set; }


    /// <summary>
    /// 
    /// </summary>
    public Cxapidqlog1v1SearchModel()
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
            ret.Add(new SearchFilterAction(nameof(Cxapidqlog1v1Entity.DQSIDN), DQSIDN));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Cxapidqlog1v1Entity.ID), ID));
        }
        if (!string.IsNullOrEmpty(DQBBS))
        {
            ret.Add(new SearchFilterAction(nameof(Cxapidqlog1v1Entity.DQBBS), DQBBS));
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
        DQBBS = null;
        
         

    }
}


