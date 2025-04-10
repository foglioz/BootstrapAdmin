// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using PetaPoco;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace BootstrapClient.DataAccess.Models;

/// <summary>
/// 数据库实体类
/// </summary>
[TableName("PIDCJLOG")]
[PrimaryKey("ID")]

public class Pidcjlog1Entity
{
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ID序号")]

    public int ID { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "已检测次数")]

    public int Statistics1 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "采集时间")]

    public DateTime CJTIME { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传低压1（mV）")]

    public string? DYMV1 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传低压2（mV）")]

    public string? DYMV2 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "1SCCM流量计流量(SCCM)（mg/s）")]

    public string? LLJ1LL { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采电流（mA）")]

    public string? PIDOptionCurrentValue { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "选择比例阀方案")]

    public string? PIDOption { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "标定模式")]

    public string? MSMC { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "标定误差范围（4%-8%）")]
    [NotNull]
    public string BDMBYLWC { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "标定误差范围（上限）")]
    [NotNull]
    public string BDMBYLMAX { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "标定误差范围（下限）")]
    [NotNull]
    public string BDMBYLMIN { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "产品标定目标压力(Kpa)")]

    public float? BDMBYL { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PID-KP比例")]

    public float? KP { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PID-TI积分")]

    public float? KI { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PID-TD微分")]

    public float? KD { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "产品信息ID")]

    public string YID { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "产品编号")]


    public string? CPDH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "产品编码")]


    public string? CPBM { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传高压（Mpa）")]

    public string? GYKP { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传低压1（Kpa）")]

    public string? DYKP1 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传低压2（Kpa）")]

    public string? DYKP2 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传高压（V）")]

    public string? GYMV { get; set; }


   

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量计1（Kpa）")]

    public string? LLJ1 { get; set; }

   
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量计1气体")]

    public string? LLJ1AIR { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量计2（Kpa）")]

    public string? LLJ2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量计2流量（mg/s）")]

    public string? LLJ2LL { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量计2气体")]

    public string? LLJ2AIR { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀1（A）")]

    public string? BLFMA1 { get; set; }

    ///// <summary>
    ///// 获得/设置 Name
    ///// </summary>
    //[Display(Name = "数据写入时间")]
    // 
    //public DateTime TIME { get; set; }











}
