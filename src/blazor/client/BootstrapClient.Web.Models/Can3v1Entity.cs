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
[TableName("CANZLPZ")]
[PrimaryKey("ID")]
public class Can3v1Entity : ICan3vEntity
{
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令代码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLDM { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLCD { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令数据")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string ZLSJ { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令复合帧总长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLFHZCD { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令计数标识位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLBBS { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令包长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLBCD { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "复合帧开始ID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CANFHID1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "复合帧中间ID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CANFHID2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "复合帧结束ID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CANFHID3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令累计发送次数")]
    [AutoGenerateColumn(Sortable = true)]
    public int ZLLJCS { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "是否开启累计计数")]
    [AutoGenerateColumn(Sortable = true)]
    public bool SFKQLJ { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "是否收藏")]
    [AutoGenerateColumn(Sortable = true)]
    public bool SFSC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "APID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? APID { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CANID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CANID { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令是否轮询 0 表示不轮询")]
    [AutoGenerateColumn(Sortable = true)]
    public int ZLLX { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令轮询 间隔")]
    [AutoGenerateColumn(Sortable = true)]
    public int LXJG { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令是否有返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public bool? FHLX { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "是否开启并发模式")]
    [AutoGenerateColumn(Sortable = true)]
    public bool CANMODE { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "同步字")]
    [AutoGenerateColumn(Sortable = true)]

    public string? CANTBZ { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "方式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CANFSZ { get; set; }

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
    [Display(Name = "协议编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? XYBH { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "返回值长度")]
    [AutoGenerateColumn(Sortable = true)]
    public int FHCD { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令代号")]
    [AutoGenerateColumn(Sortable = true, Width = 150)]
    public string? ZLDH { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令名称")]
    [AutoGenerateColumn(Sortable = true, Width = 300)]
    public string? ZLMC { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令组包")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLZB { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令AB通道")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ABCHANNEL { get; set; }
}

/// <summary>
/// 
/// </summary>
public interface ICan3vEntity
{
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    int ID { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    string? XYBH { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    int FHCD { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    string? ZLDH { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    string? ZLMC { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    string? ZLZB { get; set; }

    /// <summary>
    /// 
    /// </summary>
    int ZLLX { get; set; }

    /// <summary>
    /// 
    /// </summary>
    int LXJG { get; set; }

    /// <summary>
    /// 
    /// </summary>
    bool CANMODE { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    string? APID { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    string? ABCHANNEL { get; set; }

}
