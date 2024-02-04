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
public class Cxapidqlog2v1SearchModel : ITableSearchModel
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
    public string? DSSIDN { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "单据标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DSBBS { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "原始值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DSYSZ { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工程值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DSGCZ { get; set; }


    /// <summary>
    /// 
    /// </summary>
    public Cxapidqlog2v1SearchModel()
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
            ret.Add(new SearchFilterAction(nameof(Cxapidqlog2v1Entity.DSSIDN), DSSIDN));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Cxapidqlog2v1Entity.ID), ID));
        }
        if (!string.IsNullOrEmpty(DSBBS))
        {
            ret.Add(new SearchFilterAction(nameof(Cxapidqlog2v1Entity.DSBBS), DSBBS));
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
        DSBBS = null;
        
         

    }
}


