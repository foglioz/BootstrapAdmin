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
public class Rs422lanpz1SearchModel : ITableSearchModel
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
    [Display(Name = "串口分组")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? RS422FZ { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "串口名称")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? RS422MC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "串口型号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? RS422XH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "串口IP地址")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? RS422IP { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "串口端口")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public int RS422PORT { get; set; }




    /// <summary>
    /// 
    /// </summary>
    public Rs422lanpz1SearchModel()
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
        //    ret.Add(new SearchFilterAction(nameof(Rs422lanpz1Entity.ID), ID));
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


