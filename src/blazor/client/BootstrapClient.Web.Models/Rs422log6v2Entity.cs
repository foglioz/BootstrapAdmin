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
[TableName("RS422APIDX2V2LOG")]
[PrimaryKey("ID")]

public class Rs422log6v2Entity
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
    [Display(Name = "时间戳")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTime Time { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? APID_00C5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "帧头")]
    [AutoGenerateColumn(Sortable = true)]
    public string? HEAD_00C5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DATA_00C5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据域长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DATAL_00C5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据包标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DATA1_00C5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "累计运行时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DATAT_00C5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "遥测返回帧计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DATAC_00C5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "遥控命令接收计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DATAJ_00C5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最近接收遥控命令ID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? DATAID_00C5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT801 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT802 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT803 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT804 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT805 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT806 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT807 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT808 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT809 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT810 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT811 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT812 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT813 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT814 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT815 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT816 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT817 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT818 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT819 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT820 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT821 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT822 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT823 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT824 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT825 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT826 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT827 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT828 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT829 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT830 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流设置斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT831 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流设置截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT832 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT833 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT834 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压压传电压采集斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT835 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压压传电压采集截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT836 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压力标定斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT837 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压力标定截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT838 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压压力标定斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT839 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压压力标定截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT840 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀主份电流采集标定斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT841 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀主份电流采集标定截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT842 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀主份电流设置标定斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT843 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀主份电流设置标定截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT844 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀备份电流采集标定斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT845 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀备份电流采集标定斜截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT846 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀备份电流设置标定斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT847 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀备份电流设置标定截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT848 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT849 { get; set; }




}
