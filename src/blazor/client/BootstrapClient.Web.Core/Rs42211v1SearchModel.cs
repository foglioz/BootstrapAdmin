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
public class Rs42211v1SearchModel : ITableSearchModel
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
    [Display(Name = "原指令ID")]
    [AutoGenerateColumn(Sortable = true, Width = 60)]
    public string? YID { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通信接口")]
    [AutoGenerateColumn(Sortable = true, Width = 300)]
    public string? RS422JK { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令代号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLDH { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令名称")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLMC { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "发送数据")]
    [AutoGenerateColumn(Sortable = true)]
    public int? ZLZB { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "返回数据")]
    [AutoGenerateColumn(Sortable = true)]
    public string? FHZ { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "时间")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTime TIME { get; set; }




    /// <summary>
    /// 
    /// </summary>
    public Rs42211v1SearchModel()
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
            ret.Add(new SearchFilterAction(nameof(Rs42211v1Entity.ZLDH), ZLDH));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Rs42211v1Entity.ID), ID));
        }
        if (!string.IsNullOrEmpty(ZLMC))
        {
            ret.Add(new SearchFilterAction(nameof(Rs42211v1Entity.ZLMC), ZLMC));
        }
        if (!string.IsNullOrEmpty(FHZ))
        {
            ret.Add(new SearchFilterAction(nameof(Rs42211v1Entity.FHZ), FHZ));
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
        FHZ = null;


    }
}


