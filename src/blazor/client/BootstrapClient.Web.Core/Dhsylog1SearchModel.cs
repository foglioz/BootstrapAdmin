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
public class Dhsylog1SearchModel : ITableSearchModel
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
    [Display(Name = "档案ID")]
    [AutoGenerateColumn(Sortable = true)]
    public int? YID { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "实验档案编码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SYBH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "累计次数")]
    [AutoGenerateColumn(Sortable = true)]
    public int? LJCS { get; set; }

  

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源编号001")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYBH001 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源名称001")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYMC001 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源实时电压001")]
    [AutoGenerateColumn(Sortable = true)]
    public float? DYSSDY001 { get; set; }
    // <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源实时电流001")]
    [AutoGenerateColumn(Sortable = true)]
    public float? DYSSDL001 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源编号002")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYBH002 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源名称002")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYMC002 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源实时电压002")]
    [AutoGenerateColumn(Sortable = true)]
    public float? DYSSDY002 { get; set; }
    // <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源实时电流002")]
    [AutoGenerateColumn(Sortable = true)]
    public float? DYSSDL002 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源编号003")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYBH003 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源名称003")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYMC003 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源实时电压003")]
    [AutoGenerateColumn(Sortable = true)]
    public float? DYSSDY003 { get; set; }
    // <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源实时电流003")]
    [AutoGenerateColumn(Sortable = true)]
    public float? DYSSDL003 { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源编号004")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYBH004 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源名称004")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYMC004 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源实时电压004")]
    [AutoGenerateColumn(Sortable = true)]
    public float? DYSSDY004 { get; set; }
    // <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源实时电流004")]
    [AutoGenerateColumn(Sortable = true)]
    public float? DYSSDL004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "生成时间")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTime TIME { get; set; }


    /// <summary>
    /// 
    /// </summary>
    public Dhsylog1SearchModel()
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
            ret.Add(new SearchFilterAction(nameof(Dhsylog1Entity.ID), ID));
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


