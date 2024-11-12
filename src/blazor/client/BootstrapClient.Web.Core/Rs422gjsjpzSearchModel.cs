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
public class Rs422gjsjpzSearchModel : ITableSearchModel
{
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ID序号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public int ID { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "协议ID")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? XYID { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "状态查询指令")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZTCXZL { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "设置使能开指令")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SZSNKZL { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "设置使能关指令")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SZSNGZL { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "设置维护模式指令")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SZWHMSZL { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "重构指令头部")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CGZL { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "重构指令头部长度标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CGCDBSZL { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "文件传输包头指令")]
    [AutoGenerateColumn(Sortable = true)]
    public string? WJFSBTZL { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "文件传输结束指令")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? WJFSJSZL { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "重构状态查询")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CGZTCXZL { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "启动区选择指令")]
    [AutoGenerateColumn(Sortable = true)]
    public string? QDQZL { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "遥测查询指令")]
    [AutoGenerateColumn(Sortable = true, Visible = false)]
    public string? YCJCZL { get; set; }



  



    /// <summary>
    /// 
    /// </summary>
    public Rs422gjsjpzSearchModel()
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

        if (!string.IsNullOrEmpty(XYID))
        {
            ret.Add(new SearchFilterAction(nameof(Rs422gjsjpzEntity.XYID), XYID));
        }

       


        return ret;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    public void Reset()
    {
        
        XYID = null;
      
    }
}


