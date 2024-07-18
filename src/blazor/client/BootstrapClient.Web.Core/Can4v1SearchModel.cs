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
public class Can4v1SearchModel : ITableSearchModel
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
    [Display(Name = "指令代号")]
    [AutoGenerateColumn(Sortable = true, Width = 150)]
    public string? ZLDH { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数名称")]
    [AutoGenerateColumn(Sortable = true, Width = 300)]
    public string? ZLMC { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数偏移")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLDM { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数掩码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLCD { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "处理类型")]
    [AutoGenerateColumn(Sortable = true)]
    public int? ZLSJ { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "处理方法")]
    [AutoGenerateColumn(Sortable = true)]
    public string? APID { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工程值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CANID { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "协议编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? XYBH { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public Can4v1SearchModel()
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

        if (!string.IsNullOrEmpty(ZLDH))
        {
            ret.Add(new SearchFilterAction(nameof(Can4v1Entity.ZLDH), ZLDH));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Can4v1Entity.ID), ID));
        }
        if (!string.IsNullOrEmpty(ZLMC))
        {
            ret.Add(new SearchFilterAction(nameof(Can4v1Entity.ZLMC), ZLMC));
        }
        if (!string.IsNullOrEmpty(APID))
        {
            ret.Add(new SearchFilterAction(nameof(Can4v1Entity.APID), APID));
        }
        if (!string.IsNullOrEmpty(CANID))
        {
            ret.Add(new SearchFilterAction(nameof(Can4v1Entity.CANID), CANID));
        }
        if (!string.IsNullOrEmpty(XYBH))
        {
            ret.Add(new SearchFilterAction(nameof(Can4v1Entity.XYBH), XYBH));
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
        ZLDH = null;
        ZLMC = null;
        APID = null;
        CANID = null;
        XYBH = null;


    }
}


