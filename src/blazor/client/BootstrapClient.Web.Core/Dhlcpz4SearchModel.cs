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
public class Dhlcpz4SearchModel : ITableSearchModel
{
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ID序号")]

    [NotNull]
    public int ID { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源编号")]

    [NotNull]
    public string? DYBH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源名称")]

    [NotNull]
    public string? DYMC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令名称")]

    [NotNull]
    public string? ZLMC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源指令")]

    [NotNull]
    public string? DYZL { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源指令排序")]

    [NotNull]
    public string? LCPX { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数值")]

    [NotNull]
    public string? DYCS { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "判断值")]

    [NotNull]
    public float PDTJ1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源延时")]

    [NotNull]
    public int DYYS { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "算法模式")]

    [NotNull]
    public int? CLLX { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "是否生效")]

    [NotNull]
    public bool YXX { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开始时间")]

    public DateTime? StartTime { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "完成时间")]


    public DateTime? EndTime { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "完成状态")]

    [NotNull]
    public bool WCZT { get; set; }






    /// <summary>
    /// 
    /// </summary>
    public Dhlcpz4SearchModel()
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
        //    ret.Add(new SearchFilterAction(nameof(Dhlcpz4Entity.ID), ID));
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


