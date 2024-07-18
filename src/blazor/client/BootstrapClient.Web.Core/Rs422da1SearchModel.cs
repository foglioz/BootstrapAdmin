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
public class Rs422da1SearchModel : ITableSearchModel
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
    [Display(Name = "项目编号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? XMBH { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "协议编号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? XYBH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "协议名称")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? XYMC { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "协议描述")]
    [AutoGenerateColumn(Sortable = true)]
    public string? XYMS { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "创建时间")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTime TIME { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "协议有效性")]
    [AutoGenerateColumn(Sortable = true)]
    public bool XYYXX { get; set; }





    /// <summary>
    /// 
    /// </summary>
    public Rs422da1SearchModel()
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
            ret.Add(new SearchFilterAction(nameof(Rs422da1Entity.DABH), DABH));
        }
        if (!string.IsNullOrEmpty(XYMC))
        {
            ret.Add(new SearchFilterAction(nameof(Rs422da1Entity.XYMC), XYMC));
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
        XYMC = null;


    }
}


