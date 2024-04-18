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
public class Canlanpz1SearchModel : ITableSearchModel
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
    [Display(Name = "CAN分组")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CANFZ { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN名称")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CANMC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN型号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CANXH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CANIP地址")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CANIP { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源端口")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public int CANPORT { get; set; }


    /// <summary>
    /// 
    /// </summary>
    public Canlanpz1SearchModel()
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
        //    ret.Add(new SearchFilterAction(nameof(Canlanpz1Entity.ID), ID));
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


