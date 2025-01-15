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
public class Rs422gddzcszrbt1v2SearchModel : ITableSearchModel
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
    [Display(Name = "注入项目ID")]
    [AutoGenerateColumn(Sortable = true)]
    public int XXID { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "注入项目名称")]
    [AutoGenerateColumn(Sortable = true)]
    public string? XXMC { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "计数标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? JSBS { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "累计计数")]
    [AutoGenerateColumn(Sortable = true)]
    public int? LJJS { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包第一帧")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ID1 { get; set; }




    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包第二帧")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ID2 { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包第三帧")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ID3 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包第四帧")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ID4 { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令1")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZL1 { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令2")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZL2 { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "所属协议ID")]
    [AutoGenerateColumn(Sortable = true)]
    public int? XYID { get; set; }








    /// <summary>
    /// 
    /// </summary>
    public Rs422gddzcszrbt1v2SearchModel()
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
            ret.Add(new SearchFilterAction(nameof(Rs422gddzcszrbt1v2Entity.ID), ID));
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


