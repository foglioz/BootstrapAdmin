// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using PetaPoco;
using System.ComponentModel.DataAnnotations;

namespace BootstrapClient.DataAccess.Models;

/// <summary>
/// 数据库实体类
/// </summary>
[TableName("PIDDYCGQ1")]
[PrimaryKey("ID")]

public class Ckbd1Entity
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
    [NotNull]
    public float TarKpa { get; set; }
    ///// <summary>
    ///// 获得/设置 Name
    ///// </summary>
    //[Display(Name = "目标压力补偿值（Kpa）")]
    //[AutoGenerateColumn(Sortable = true)]
    //[NotNull]
    //public float TarPreComKpa { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "  PID-Kp比例  ")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public float PIDKP { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " PID-Ki积分  ")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public float PIDKI { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = " PID-Kd微分  ")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public float PIDKD { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "稳定时间（min）")]
    [AutoGenerateColumn(Sortable = true)]
    public int StaTime { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "稳定误差（4%-8%）")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public int StaError { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "标定开始时间")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTime? StartTime { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "标定结束时间")]
    // [AutoGenerateColumn(Ignore = true)]
    [AutoGenerateColumn(Sortable = true)]
    public DateTime? EndTime { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "标定稳定时间进度")]

    public DateTime? StableTime { get; set; }
}
