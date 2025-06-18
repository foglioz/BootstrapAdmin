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
public class Cangddzcszrbt1v11SearchModel : ITableSearchModel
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
    [Display(Name = "包头1字节")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SJB1 { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包头2字节")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SJB2 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包头3字节")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SJB3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包头4字节")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SJB4 { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包头5字节")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SJB5 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包头6字节")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SJB6 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包头7字节")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SJB7 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "所属协议ID")]
    [AutoGenerateColumn(Sortable = true)]
    public int XYID { get; set; }





    /// <summary>
    /// 
    /// </summary>
    public Cangddzcszrbt1v11SearchModel()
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
            ret.Add(new SearchFilterAction(nameof(Cangddzcszrbt1v11Entity.ID), ID));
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



    }
}


