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
public class Jbmbum960v13001SearchModel : ITableSearchModel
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
    [Display(Name = "产品系列")]
    [AutoGenerateColumn(Sortable = true)]
    public string? Product { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TestClass { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试名称")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TestName { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "目标参数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TestInstructions { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "期望返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TargetInstruction { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯接口模式")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CommunicationMethod { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试超时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? Timeout { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试内容")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TestDescription { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "是否影响后续测试")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TestImpact { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "进度参数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ProgressBar { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "错误代码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ErrorCode { get; set; }


    /// <summary>
    /// 
    /// </summary>
    public Jbmbum960v13001SearchModel()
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

        if (!string.IsNullOrEmpty(TestClass))
        {
            ret.Add(new SearchFilterAction(nameof(Jbmbum960v13001Entity.TestClass), TestClass));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Jbmbum960v13001Entity.ID), ID));
        }
        if (!string.IsNullOrEmpty(ErrorCode))
        {
            ret.Add(new SearchFilterAction(nameof(Jbmbum960v13001Entity.ErrorCode), ErrorCode));
        }
        if (!string.IsNullOrEmpty(TestImpact))
        {
            ret.Add(new SearchFilterAction(nameof(Jbmbum960v13001Entity.TestImpact), TestImpact));
        }

        if (!string.IsNullOrEmpty(TestDescription))
        {
            ret.Add(new SearchFilterAction(nameof(Jbmbum960v13001Entity.TestDescription), TestDescription));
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
        TestClass = null;
        ErrorCode = null;
        TestImpact = null;
        TestDescription = null;

    }
}


