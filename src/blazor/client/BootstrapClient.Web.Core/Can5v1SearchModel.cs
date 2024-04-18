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
public class Can5v1SearchModel : ITableSearchModel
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
    [Display(Name = "CAN帧类型")]
    [AutoGenerateColumn(Sortable = true, Width = 150)]
    public string? CANZLX { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN帧类型名称")]
    [AutoGenerateColumn(Sortable = true, Width = 300)]
    public string? CANZLXMC { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ID10ID6")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ID10ID6 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ID5ID2")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ID5ID2 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ID1ID0")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ID1ID0 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RTR")]
    [AutoGenerateColumn(Sortable = true)]
    public string? RTR { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "KZBS")]
    [AutoGenerateColumn(Sortable = true)]
    public string? KZBS { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ZGS")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZGS { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? BLW { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DLC { get; set; }




    /// <summary>
    /// 
    /// </summary>
    public Can5v1SearchModel()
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

        if (!string.IsNullOrEmpty(CANZLX))
        {
            ret.Add(new SearchFilterAction(nameof(Can5v1Entity.CANZLX), CANZLX));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Can5v1Entity.ID), ID));
        }
        if (!string.IsNullOrEmpty(CANZLXMC))
        {
            ret.Add(new SearchFilterAction(nameof(Can5v1Entity.CANZLXMC), CANZLXMC));
        }
        
        if (!string.IsNullOrEmpty(DLC))
        {
            ret.Add(new SearchFilterAction(nameof(Can5v1Entity.DLC), DLC));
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
        CANZLX = null;
        CANZLXMC = null;    
        CANZLX  = null;
        DLC = null;


    }
}


