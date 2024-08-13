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
public class Dhlc2SearchModel : ITableSearchModel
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
    [Display(Name = "电源编号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYBH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令名称")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? ZLMC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源指令")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYZL { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数值")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYCS { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源延时")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYYS { get; set; }


    /// <summary>
    /// 
    /// </summary>
    public Dhlc2SearchModel()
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

        

        //if (!string.IsNullOrEmpty(ID))
        //{
        //    ret.Add(new SearchFilterAction(nameof(Dhlc2Entity.ID), ID));
        //}
       
      
        return ret;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    public void Reset()
    {
        //ID = null;
       
       

    }
}


