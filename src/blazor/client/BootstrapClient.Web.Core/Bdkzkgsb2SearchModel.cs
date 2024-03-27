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
public class Bdkzkgsb2SearchModel : ITableSearchModel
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
    [Display(Name = "设备名称")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string SBMC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "设备IP")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string KGIP { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "设备端口")]
    [AutoGenerateColumn(Sortable = true)]
    public int KGPORT { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "设备编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SBBM { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令命令描述1")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLMS1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "查询电源开关状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CXDYKG { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令命令描述2")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLMS2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "查询电源设置电压电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CXDYSZDYDL { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令命令描述3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLMS3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "查询电源实时电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CXDYSSDY { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令命令描述4")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLMS4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "查询电源实时电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CXDYSSDL { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令命令描述5")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLMS5 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "设置电压(V)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SZDY { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "设置电压参数(V)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SZDYCS { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令命令描述6")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLMS6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "设置电流(mA)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SZDL { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "设置电流参数(mA)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SZDLCS { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令命令描述7")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLMS7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "打开电源输出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYDK { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令命令描述8")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLMS8 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "关闭电源输出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DYGB { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制时间周期(ms)")]
    [AutoGenerateColumn(Sortable = true)]
    public int KZZQ { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public Bdkzkgsb2SearchModel()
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
        //    ret.Add(new SearchFilterAction(nameof(Bdkzkgsb2Entity.ID), ID));
        //}
       
      
        return ret;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    public void Reset()
    {
        
       
       

    }
}


