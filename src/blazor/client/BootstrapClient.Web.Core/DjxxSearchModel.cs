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
public class DjxxSearchModel : ITableSearchModel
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
    [Display(Name = "编码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? BM { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "名称")]
    public string? MC { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "日期时间")]
    [AutoGenerateColumn(FormatString = "yyyy-MM-dd" )]
    public DateTime TIMESTAMP { get; set; }
    

    /// <summary>
    /// 
    /// </summary>
    public DjxxSearchModel()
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

        if (!string.IsNullOrEmpty(BM))
        {
            ret.Add(new SearchFilterAction(nameof(DjxxEntity.BM), BM));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(DjxxEntity.ID), ID));
        }
        if (!string.IsNullOrEmpty(MC))
        {
            ret.Add(new SearchFilterAction(nameof(DjxxEntity.MC), MC));
        }
        

        return ret;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    public void Reset()
    {
        MC = null;
        BM = null;
        ID = null;
        

    }
}


