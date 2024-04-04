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
public class Cllxsz2SearchModel : ITableSearchModel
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
    public string? BM { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数名称")]
    [AutoGenerateColumn(Sortable = true)]
    public string? MS { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数公式")]
    [AutoGenerateColumn(Sortable = true)]
    public string? JSGS { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LX { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备注")]
    [AutoGenerateColumn(Sortable = true)]
    public string? BZ { get; set; }




    /// <summary>
    /// 
    /// </summary>
    public Cllxsz2SearchModel()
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
            ret.Add(new SearchFilterAction(nameof(Cllxsz2Entity.BM), BM));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Cllxsz2Entity.ID), ID));
        }
        if (!string.IsNullOrEmpty(MS))
        {
            ret.Add(new SearchFilterAction(nameof(Cllxsz2Entity.MS), MS));
        }
        if (!string.IsNullOrEmpty(LX))
        {
            ret.Add(new SearchFilterAction(nameof(Cllxsz2Entity.LX), LX));
        }

        if (!string.IsNullOrEmpty(JSGS))
        {
            ret.Add(new SearchFilterAction(nameof(Cllxsz2Entity.JSGS), JSGS));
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
        BM = null;
        MS = null;
        LX = null;
        JSGS = null;

    }
}


