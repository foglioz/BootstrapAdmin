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
public class ZdxxbydSearchModel : ITableSearchModel
{
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ID序号")]
    public string? ID { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "过站站位名称")]
    public string? Station { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "过站状态开关")]
    public string? ZT { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "日报状态开关")]
    public string? ZLRBZT { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "顺序号")]
    public string? SXH { get; set; }


    /// <summary>
    /// 
    /// </summary>
    public ZdxxbydSearchModel()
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

        if (!string.IsNullOrEmpty(Station))
        {
            ret.Add(new SearchFilterAction(nameof(ZdxxbydEntity.Station), Station));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(ZdxxbydEntity.ID), ID));
        }
        if (!string.IsNullOrEmpty(ZT))
        {
            ret.Add(new SearchFilterAction(nameof(ZdxxbydEntity.ZT), ZT));
        }
        if (!string.IsNullOrEmpty(ZLRBZT))
        {
            ret.Add(new SearchFilterAction(nameof(ZdxxbydEntity.ZLRBZT), ZLRBZT));
        }

        if (!string.IsNullOrEmpty(SXH))
        {
            ret.Add(new SearchFilterAction(nameof(ZdxxbydEntity.SXH), SXH));
        }


        return ret;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    public void Reset()
    {
        Station = null;
        ZT = null;
        ZLRBZT = null;
        SXH = null;

    }
}


