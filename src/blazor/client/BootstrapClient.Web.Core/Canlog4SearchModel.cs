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
public class Canlog4SearchModel : ITableSearchModel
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
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? APID_00C3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序列标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SID_00C3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序列计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CNT_00C3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LEN_00C3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传前后两拍超差门限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT301 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流前后两拍的电流超差极限值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT302 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT303 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀流量调节时间系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT304 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传常值故障诊断时间限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT305 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流误差阈值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT306 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀开环控制电流增量值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT307 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT308 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀输出控制电流与回采电流误差系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT309 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压力传感器最大测量范围")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT310 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压力测量误差阈值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT311 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "心跳信号周期时间(整秒)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT312 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT313 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "黑盒存放最大帧数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT314 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "剩余点火时长门限设定")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT315 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT316 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT317 { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "时间戳")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTime Time { get; set; }






    /// <summary>
    /// 
    /// </summary>
    public Canlog4SearchModel()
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

        if (!string.IsNullOrEmpty(APID_00C3))
        {
            ret.Add(new SearchFilterAction(nameof(Canlog4Entity.APID_00C3), APID_00C3));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Canlog4Entity.ID), ID));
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
        APID_00C3 = null;




    }
}


