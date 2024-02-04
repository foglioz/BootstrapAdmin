// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using System;
using System.ComponentModel.DataAnnotations;
using static System.Collections.Specialized.BitVector32;


namespace BootstrapClient.Web.Core;

/// <summary>
/// 
/// </summary>
public class Fzzlupdate1v1SearchModel : ITableSearchModel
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
    [Display(Name = "BOOT版本")]
    [AutoGenerateColumn(Sortable = true)]
    public string? BOOTBB { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件大小")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SOFTDX { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯串口接口")]
    [AutoGenerateColumn(Sortable = true)]
    public string? JKID { get; set; }





    /// <summary>
    /// 
    /// </summary>
    public Fzzlupdate1v1SearchModel()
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

        if (!string.IsNullOrEmpty(BOOTBB))
        {
            ret.Add(new SearchFilterAction(nameof(Fzzlupdate1v1Entity.BOOTBB), BOOTBB));
        }
        if (!string.IsNullOrEmpty(SOFTDX))
        {
            ret.Add(new SearchFilterAction(nameof(Fzzlupdate1v1Entity.SOFTDX), SOFTDX));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Fzzlupdate1v1Entity.ID), ID));
        }
        if (!string.IsNullOrEmpty(JKID))
        {
            ret.Add(new SearchFilterAction(nameof(Fzzlupdate1v1Entity.JKID), JKID));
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
        JKID = null;
        BOOTBB = null;
        SOFTDX = null;


    }
}


