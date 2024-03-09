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
public class Bdkzkg1SearchModel : ITableSearchModel
{
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ID序号")]
    [AutoGenerateColumn(Sortable = true)]
    public string ID { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开关名称")]
    [AutoGenerateColumn(Sortable = true)]
    public string KGMC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开关数量")]
    [AutoGenerateColumn(Sortable = true)]
    public int KGSL { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开关类型")]
    [AutoGenerateColumn(Sortable = true)]
    public int KGLX { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开关通道编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string KGBH { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开关ID")]
    [AutoGenerateColumn(Sortable = true)]
    public int KGID { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开关状态")]
    [AutoGenerateColumn(Sortable = true)]
    public bool KGZT { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开关打开指令")]
    [AutoGenerateColumn(Sortable = true)]
    public string KGDKZL { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开关关闭指令")]
    [AutoGenerateColumn(Sortable = true)]
    public string KGGBZL { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开关服务器IP")]
    [AutoGenerateColumn(Sortable = true)]
    public string KGIP { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开关服务器端口号")]
    [AutoGenerateColumn(Sortable = true)]
    public int KGPORT { get; set; }


    /// <summary>
    /// 
    /// </summary>
    public Bdkzkg1SearchModel()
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
            ret.Add(new SearchFilterAction(nameof(Bdkzkg1Entity.ID), ID));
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


