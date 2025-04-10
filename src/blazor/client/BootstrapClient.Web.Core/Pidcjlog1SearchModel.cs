// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using System.ComponentModel.DataAnnotations;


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
    [NotNull]
    public string? ID { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "已检测次数")]
    [NotNull]

    public string? Statistics1 { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "选择比例阀方案")]

    public string? PIDOption { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采电流（mA）")]

    public string? PIDOptionCurrentValue { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "产品标定目标压力(Kpa)")]

    public float? BDMBYL { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "档案ID")]

    public string? YID { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "标定模式")]

    public string? MSMC { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "产品编号")]


    public string? CPDH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "产品编码")]


    public string? CPBM { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传高压（Mpa）")]

    public string? GYKP { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传低压1（Kpa）")]

    public string? DYKP1 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传低压2（Kpa）")]

    public string? DYKP2 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传高压（mV）")]

    public string? GYMV { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传低压1（mV）")]

    public string? DYMV1 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传低压2（mV）")]

    public string? DYMV2 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量计1（Kpa）")]

    public string? LLJ1 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量计1流量（mg/s）")]

    public string? LLJ1LL { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量计1气体")]

    public string? LLJ1AIR { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量计2（Kpa）")]

    public string? LLJ2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量计2流量（mg/s）")]

    public string? LLJ2LL { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量计2气体")]

    public string? LLJ2AIR { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀1（A）")]

    public string? BLFMA1 { get; set; }

    ///// <summary>
    ///// 获得/设置 Name
    ///// </summary>
    //[Display(Name = "数据写入时间")]
    // 
    //public DateTime TIME { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "采集时间")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTimeRangeValue CJTIME { get; set; }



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

        if (!string.IsNullOrEmpty(Statistics1))
        {
            ret.Add(new SearchFilterAction(nameof(Pidcjlog1Entity.Statistics1), Statistics1) { Action = FilterAction.Equal });
        }
        if (!string.IsNullOrEmpty(MSMC))
        {
            ret.Add(new SearchFilterAction(nameof(Pidcjlog1Entity.MSMC), MSMC) { Action = FilterAction.Equal });
        }
        if (!string.IsNullOrEmpty(YID))
        {
            ret.Add(new SearchFilterAction(nameof(Pidcjlog1Entity.YID), YID) { Action = FilterAction.Equal });
        }
        if (CJTIME.Start > DateTime.MinValue)
        {
            ret.Add(new SearchFilterAction(nameof(Pidcjlog1Entity.CJTIME), CJTIME.Start, FilterAction.GreaterThanOrEqual));
        }

        if (CJTIME.End > DateTime.MinValue)
        {
            ret.Add(new SearchFilterAction(nameof(Pidcjlog1Entity.CJTIME), CJTIME.End, FilterAction.LessThanOrEqual));
        }

        return ret;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    public void Reset()
    {
        Statistics1 = "";
        YID = "";
        MSMC = "";

        CJTIME = new DateTimeRangeValue
        {
            Start = DateTime.Now.AddDays(-1),
            End = DateTime.Now
        };
    }
}


