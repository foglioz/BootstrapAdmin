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
public class Canlog7v2SearchModel : ITableSearchModel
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
    [Display(Name = "时间戳")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTimeRangeValue Time { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? APID_00C5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据总长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "遥测请求指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "正确指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "错误指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最近执行指令码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阳极电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT601 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阳极电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT602 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阳极电压设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT603 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阳极电压设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT604 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阳极电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT605 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阳极电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT606 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份励磁电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT607 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份励磁电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT608 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份励磁电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT609 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份励磁电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT610 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份励磁电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT611 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份励磁电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT612 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极加热电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT613 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极加热电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT614 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极加热电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT615 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极加热电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT616 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极加热电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT617 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极加热电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT618 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极点火电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT619 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极点火电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT620 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极触持电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT621 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极触持电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT622 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极触持电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT623 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极触持电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT624 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极触持电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT625 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阴极触持电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT626 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份低压压传电压1采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT627 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份低压压传电压1采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT628 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份低压压传电压2采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT629 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份低压压传电压2采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT630 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份高压压传电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT631 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份高压压传电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT632 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阳极电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT633 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阳极电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT634 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阳极电压设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT635 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阳极电压设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT636 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阳极电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT637 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阳极电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT638 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份励磁电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT639 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份励磁电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT640 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份励磁电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT641 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份励磁电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT642 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份励磁电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT643 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份励磁电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT644 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极加热电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT645 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极加热电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT646 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极加热电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT647 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极加热电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT648 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极加热电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT649 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极加热电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT650 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极点火电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT651 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极点火电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT652 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极触持电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT653 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极触持电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT654 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极触持电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT655 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极触持电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT656 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极触持电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT657 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阴极触持电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT658 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份低压压传电压1采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT659 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份低压压传电压1采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT660 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份低压压传电压2采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT661 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份低压压传电压2采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT662 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份高压压传电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT663 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份高压压传电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT664 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT665 { get; set; }






    /// <summary>
    /// 
    /// </summary>
    public Canlog7v2SearchModel()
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
            ret.Add(new SearchFilterAction(nameof(Canlog7v2Entity.ID), ID));
        }


        if (Time.Start > DateTime.MinValue)
        {
            ret.Add(new SearchFilterAction(nameof(Canlog7v2Entity.Time), Time.Start, FilterAction.GreaterThanOrEqual));
        }

        if (Time.End > DateTime.MinValue)
        {
            ret.Add(new SearchFilterAction(nameof(Canlog7v2Entity.Time), Time.End, FilterAction.LessThanOrEqual));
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


        Time = new DateTimeRangeValue
        {
            Start = DateTime.Now.AddDays(-1),
            End = DateTime.Now
        };


    }
}


