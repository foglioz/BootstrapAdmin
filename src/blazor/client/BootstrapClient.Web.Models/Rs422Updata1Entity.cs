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
[TableName("RS422GDDZCSZRCD")]
[PrimaryKey("ID")]
public class Rs422Updata1Entity : IRs4227vEntity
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
    [Display(Name = "所属协议ID")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public int XYID { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "是否收藏")]
    [AutoGenerateColumn(Sortable = true)]
    public bool SFSC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "发送数据")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLZB { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public string? XYBH { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public int FHCD { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public string? SIDN { get; set; }


    /// <summary>
    /// 
    /// </summary>
    public string? ZLDH { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public string? ZLMC { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public int ZLLX { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public int ZLLJCS { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public int LXJG { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    public int Delay { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public bool RS422MODE { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [NotNull]
    public string? FHSJ { get; set; }
}
