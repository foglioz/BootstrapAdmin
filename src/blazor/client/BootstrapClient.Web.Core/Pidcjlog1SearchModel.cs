// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using System.ComponentModel.DataAnnotations;
using System.Data;
using static System.Collections.Specialized.BitVector32;


namespace BootstrapClient.Web.Core;

/// <summary>
/// 
/// </summary>
public class Pidcjlog1SearchModel : ITableSearchModel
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
    [Display(Name = "选择比例阀方案")]
    [AutoGenerateColumn(Sortable = true)]

    public string? PIDOption { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采电流（mA）")]
    [AutoGenerateColumn(Sortable = true)]

    public string? PIDOptionCurrentValue { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "产品标定目标压力(Kpa)")]
    [AutoGenerateColumn(Sortable = true)]

     public float? BDMBYL { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "档案ID")]
    [AutoGenerateColumn(Sortable = true)]
    public int YID { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "产品编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CPDH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "产品编码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CPBM { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传高压（Mpa）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? GYKP { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传低压1（Kpa）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYKP1 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传低压2（Kpa）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYKP2 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传高压（mV）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? GYMV { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传低压1（mV）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYMV1 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传低压2（mV）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYMV2 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量计1（Kpa）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LLJ1 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量计1流量（mg/s）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LLJ1LL { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量计1气体")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LLJ1AIR { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量计2（Kpa）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LLJ2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量计2流量（mg/s）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LLJ2LL { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量计2气体")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LLJ2AIR { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀1（A）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? BLFMA1 { get; set; }

    ///// <summary>
    ///// 获得/设置 Name
    ///// </summary>
    //[Display(Name = "采集时间")]
    //[AutoGenerateColumn(Sortable = true)]
    //public DateTime? TIME { get; set; }

    ///// <summary>
    ///// 获得/设置 Name
    ///// </summary>
    //[Display(Name = "采集时间")]
    //[AutoGenerateColumn(Sortable = true)]
    //public DateTime CJTIME { get; set; }


    /// <summary>
    /// 
    /// </summary>

    public Pidcjlog1SearchModel()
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
        //    ret.Add(new SearchFilterAction(nameof(Pidcjlog1Entity.ID), ID));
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


