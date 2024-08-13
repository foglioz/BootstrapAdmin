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
public class Dhdypz2SearchModel : ITableSearchModel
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
    [Display(Name = "电源名称")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYMC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源IP地址")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYIP { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源端口")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public int? DYPORT { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源描述0")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? MS000 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源远程指令")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? YCMS { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源描述1")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? MS001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "查询电源打开指令")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CXDYDKZT { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源描述2")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? MS002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "查询电源设置电压指令")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CXDYSZDY { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源描述3")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? MS003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "查询电源设置电流指令")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CXDYSZDL { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源描述4")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? MS004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "查询电源实时电压指令")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CXDYSSDY { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源描述5")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? MS005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "查询电源实时电流指令")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CXDYSSDL { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源描述6")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? MS006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源设置电压指令")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYSZDY { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源描述7")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? MS007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源设置电压指令")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYSZDL { get; set; }




    /// <summary>
    /// 
    /// </summary>
    public Dhdypz2SearchModel()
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
        //    ret.Add(new SearchFilterAction(nameof(Dhdypz2Entity.ID), ID));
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


