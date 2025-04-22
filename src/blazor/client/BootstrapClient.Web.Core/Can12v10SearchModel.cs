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
public class Can12v10SearchModel : ITableSearchModel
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
    [Display(Name = "参数代号")]
    [AutoGenerateColumn(Sortable = true, Width = 150)]
    public string? CSDH { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数名称")]
    [AutoGenerateColumn(Sortable = true, Width = 300)]
    public string? CSMC { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "处理类型")]
    [AutoGenerateColumn(Sortable = true)]
    public int? CLLX { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "处理方法")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CLBF { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开始位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? bitsStart { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? bitsLength { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? state_info { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? digits { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "单位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? unit { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "警告信息值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? alarm_setting { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "描述")]
    [AutoGenerateColumn(Sortable = true)]
    public string? description { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工程值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? GCZ { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "原始值2进制")]
    [AutoGenerateColumn(Sortable = true)]
    public string? YSZ2 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "原始值16进制")]
    [AutoGenerateColumn(Sortable = true)]
    public string? YSZ16 { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "报警指示灯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DQBJ { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "时间戳")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public DateTimeRangeValue Time { get; set; }



    /// <summary>
    /// 
    /// </summary>
    public Can12v10SearchModel()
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

        if (!string.IsNullOrEmpty(CSDH))
        {
            ret.Add(new SearchFilterAction(nameof(Can12v10Entity.CSDH), CSDH));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Can12v10Entity.ID), ID));
        }
        if (!string.IsNullOrEmpty(CSMC))
        {
            ret.Add(new SearchFilterAction(nameof(Can12v10Entity.CSMC), CSMC));
        }

        if (!string.IsNullOrEmpty(state_info))
        {
            ret.Add(new SearchFilterAction(nameof(Can12v10Entity.state_info), state_info));
        }
        //if (Time != null)
        //{
        //    ret.Add(new SearchFilterAction(nameof(Can12v10Entity.Time), Time.Start, FilterAction.GreaterThanOrEqual));
        //    ret.Add(new SearchFilterAction(nameof(Can12v10Entity.Time), Time.End, FilterAction.LessThanOrEqual));
        //}


        return ret;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    public void Reset()
    {
        ID = null;
        CSDH = null;
        CSMC = null;
        state_info = null;
        //Time = new DateTimeRangeValue
        //{
        //    Start = DateTime.Now.AddDays(-1),
        //    End = DateTime.Now
        //};


    }
}


