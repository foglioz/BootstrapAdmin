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
[TableName("BDSBTXLAN1")]
[PrimaryKey("ID")]

public class Bdtxszlan2Entity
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
    [NotNull]
    public string? DEVICENAME { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "IP地址")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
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
    [Display(Name = "有效性(只能开启一个)")]
    [AutoGenerateColumn(Sortable = true)]
    public bool YXX { get; set; }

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
    [AutoGenerateColumn(Sortable = true, Visible = false)]
    [NotNull]
    public string? CS1 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压压传截距")]
    [AutoGenerateColumn(Sortable = true, Visible = false)]
    [NotNull]
    public string? CS2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传1斜率")]
    [AutoGenerateColumn(Sortable = true, Visible = false)]
    [NotNull]
    public string? CS3 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传1截距")]
    [AutoGenerateColumn(Sortable = true, Visible = false)]
    [NotNull]
    public string? CS4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传2斜率")]
    [AutoGenerateColumn(Sortable = true, Visible = false)]
    [NotNull]
    public string? CS5 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传2截距")]
    [AutoGenerateColumn(Sortable = true, Visible = false)]
    [NotNull]
    public string? CS6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源补偿")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? DYBC { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "AD标定Y1K")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? ADGY1K { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "AD标定Y2K")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? ADGY2K { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "AD标定Y3K")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? ADGY3K { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "AD标定Y1B")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? ADGY1B { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "AD标定Y2B")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? ADGY2B { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "AD标定Y3B")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? ADGY3B { get; set; }


}
