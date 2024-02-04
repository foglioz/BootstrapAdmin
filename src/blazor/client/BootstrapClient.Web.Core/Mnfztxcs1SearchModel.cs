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
public class Mnfztxcs1SearchModel : ITableSearchModel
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
    [Display(Name = "所属组别")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZBBH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯设备名称")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TXMC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯设备ID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TXBMID { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯协议")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TypeCommunication { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯串口接口")]
    [AutoGenerateColumn(Sortable = true)]
    public string? JKID { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "串口波特率")]
    [AutoGenerateColumn(Sortable = true)]
    public string? BAUD { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "串口波特位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? bit { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "串口停止位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? Stopbit { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "Parity")]
    [AutoGenerateColumn(Sortable = true)]
    public string? Parity { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TypeXY { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验开始位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? JYKSW { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验结束位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? JYJSW { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "超时ms")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CS { get; set; }



    /// <summary>
    /// 
    /// </summary>
    public Mnfztxcs1SearchModel()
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

        if (!string.IsNullOrEmpty(TXMC))
        {
            ret.Add(new SearchFilterAction(nameof(Mnfztxcs1Entity.TXMC), TXMC));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Mnfztxcs1Entity.ID), ID));
        }
        if (!string.IsNullOrEmpty(TXBMID))
        {
            ret.Add(new SearchFilterAction(nameof(Mnfztxcs1Entity.TXBMID), TXBMID));
        }
        if (!string.IsNullOrEmpty(TypeCommunication))
        {
            ret.Add(new SearchFilterAction(nameof(Mnfztxcs1Entity.TypeCommunication), TypeCommunication));
        }

        if (!string.IsNullOrEmpty(JKID))
        {
            ret.Add(new SearchFilterAction(nameof(Mnfztxcs1Entity.JKID), JKID));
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
        TXMC = null;
        TXBMID = null;
        TypeCommunication = null;
        JKID = null;
       

    }
}


