// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using Microsoft.VisualBasic;
using System.ComponentModel.DataAnnotations;
using static System.Collections.Specialized.BitVector32;


namespace BootstrapClient.Web.Core;

/// <summary>
/// 
/// </summary>
public class Canda3SearchModel : ITableSearchModel
{
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ID序号")]
    [AutoGenerateColumn(Sortable = true)]
    public int ID { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "档案编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DABH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU名称")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? PPCUMC { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU类型")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? PPCULX { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU编号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? PPCUBH { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU有效性")]
    [AutoGenerateColumn(Sortable = true)]
    public bool PPCUYXX { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "创建时间")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTime TIME { get; set; }




    /// <summary>
    /// 
    /// </summary>
    public Canda3SearchModel()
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



        if (!string.IsNullOrEmpty(DABH))
        {
            ret.Add(new SearchFilterAction(nameof(Canda3Entity.DABH), DABH));
        }
        if (!string.IsNullOrEmpty(PPCULX))
        {
            ret.Add(new SearchFilterAction(nameof(Canda3Entity.PPCULX), PPCULX));
        }
        if (!string.IsNullOrEmpty(PPCUBH))
        {
            ret.Add(new SearchFilterAction(nameof(Canda3Entity.PPCUBH), PPCUBH));
        }

        return ret;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    public void Reset()
    {
        DABH = null;
        PPCULX = null;
        PPCUBH = null;


    }
}


