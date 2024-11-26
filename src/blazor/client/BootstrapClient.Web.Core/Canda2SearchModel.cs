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
public class Canda2SearchModel : ITableSearchModel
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
    [Display(Name = "推进器名称")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? TLQMC { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推进器类型")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? TLQLX { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推进器编号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? TLQBH { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推进器有效性")]
    [AutoGenerateColumn(Sortable = true)]
    public bool TLQYXX { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "创建时间")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTime TIME { get; set; }





    /// <summary>
    /// 
    /// </summary>
    public Canda2SearchModel()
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
            ret.Add(new SearchFilterAction(nameof(Canda2Entity.DABH), DABH));
        }
        if (!string.IsNullOrEmpty(TLQLX))
        {
            ret.Add(new SearchFilterAction(nameof(Canda2Entity.TLQLX), TLQLX));
        }
        if (!string.IsNullOrEmpty(TLQBH))
        {
            ret.Add(new SearchFilterAction(nameof(Canda2Entity.TLQBH), TLQBH));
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
        TLQBH = null;
        TLQLX = null;


    }
}


