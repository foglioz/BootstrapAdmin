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
public class Bdtxszlan2SearchModel : ITableSearchModel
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
    [Display(Name = "通讯设备名称")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DEVICENAME { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "IP地址")]
    [AutoGenerateColumn(Sortable = true)]
    public string? IPADD { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯端口号")]
    [AutoGenerateColumn(Sortable = true)]
    public int PORT { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯设备型号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? MODEL { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯设备类型")]
    [AutoGenerateColumn(Sortable = true)]
    public int SBLX { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯设备查询指令")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CXZZL { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯设备默认参数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? MRCS { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压压传斜率")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CS1 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压压传截距")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CS2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传1斜率")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CS3 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传1截距")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CS4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传2斜率")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CS5 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传2截距")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CS6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源补偿")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYBC { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public Bdtxszlan2SearchModel()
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
            ret.Add(new SearchFilterAction(nameof(Bdtxszlan2Entity.ID), ID));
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


