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
public class Rs422gzzmspz1SearchModel : ITableSearchModel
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
    [Display(Name = "电推进工作子模式字代号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? GZDH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字名称")]
    [AutoGenerateColumn(Sortable = true)]
    public string? GZMC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "有效性")]
    [AutoGenerateColumn(Sortable = true)]
    public bool YXX { get; set; }


    /// <summary>
    /// 
    /// </summary>
    public Rs422gzzmspz1SearchModel()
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



        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Rs422gzzmspz1Entity.ID), ID));
        }
        if (!string.IsNullOrEmpty(GZDH))
        {
            ret.Add(new SearchFilterAction(nameof(Rs422gzzmspz1Entity.GZDH), GZDH));
        }
        if (!string.IsNullOrEmpty(GZMC))
        {
            ret.Add(new SearchFilterAction(nameof(Rs422gzzmspz1Entity.GZMC), GZMC));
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
        GZDH = null;
        GZMC = null;



    }
}


