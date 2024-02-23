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
public class Pidkz1SearchModel : ITableSearchModel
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
    [Display(Name = "目标压力（Kpa）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TarKpa { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "Kp")]
    [AutoGenerateColumn(Sortable = true)]
    public string? PIDKP { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "Ki")]
    [AutoGenerateColumn(Sortable = true)]
    public string? PIDKI { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "Kd")]
    [AutoGenerateColumn(Sortable = true)]
    public string? PIDKD { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "稳定时间（min）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? StaTime { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "稳定误差（8%）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? StaError { get; set; }




    /// <summary>
    /// 
    /// </summary>
    public Pidkz1SearchModel()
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

        

        if (!string.IsNullOrEmpty(PIDKP))
        {
            ret.Add(new SearchFilterAction(nameof(Pidkz1Entity.PIDKP), PIDKP));
        }
       
      
        return ret;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    public void Reset()
    {
        PIDKP = null;
       
       

    }
}


