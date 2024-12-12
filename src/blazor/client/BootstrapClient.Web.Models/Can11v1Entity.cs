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
[TableName("CANLOG")]
[PrimaryKey("ID")]

public class Can11v1Entity
{
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ID序号")]
    [AutoGenerateColumn(Sortable = true, Width = 60)]
    [NotNull]
    public int ID { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "原指令ID")]
    [AutoGenerateColumn(Sortable = true, Width = 60)]
    [NotNull]
    public int YID { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通信接口")]
    [AutoGenerateColumn(Sortable = true, Width = 300)]
    public string? CANJK { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令代号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLDH { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令名称")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLMC { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "发送数据")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLZB { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "返回数据")]
    [AutoGenerateColumn(Sortable = true)]
    public string? FHZ { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "通讯协议ID")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? XYID { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "用户ID")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? YHID { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "时间")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTime TIME { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "返回数据长度")]
    [AutoGenerateColumn(Sortable = true, Width = 60)]
    [NotNull]
    public int FHCD { get; set; }


}
