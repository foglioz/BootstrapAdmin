// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using System;
using System.ComponentModel.DataAnnotations;
using static System.Collections.Specialized.BitVector32;


namespace BootstrapClient.Web.Core;

/// <summary>
/// 
/// </summary>
public class Cxapidqlog2SearchModel : ITableSearchModel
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
    [Display(Name = "已发送次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CS { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令发送单号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLDH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令发送代码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ZLDM { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "标识符")]
    [AutoGenerateColumn(Sortable = true)]
    public string? T001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "版本号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? T002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? T003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "副导头标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? T004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识（APID）7位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? T005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识（APID）4位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? T006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分组标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? T007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "原包序列计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? T008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据域长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? T009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT101 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "母线电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT102 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT103 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT104 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT105 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT106 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT107 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前有效点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "复位次数计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制模式")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前工作模式")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT114 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极在轨除气激活软件自主流程")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPU待机准备软件自主流程")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进点火软件自主流程")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT117 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPU关机软件自主流程")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPU自检结果")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流变化率估计值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT120 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀增量控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT121 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT122 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器启动时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流自主闭环开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT124 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀自主开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT125 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT126 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "断电复位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT127 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "看门狗使能/屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT128 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器固定启动时间超时与否")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT129 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀固定开环控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT130 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀自主关闭使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT131 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT132 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流滤波")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT133 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器点火累计开机次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT134 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀1主备切换")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT135 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀2主备切换")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT136 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀3主备切换")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT137 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀1使能/禁止")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT138 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀2使能/禁止")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT139 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀3使能/禁止")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT140 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "贮供单元使能/禁止")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT141 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU使能/禁止")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT142 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀输出固定输出使能/禁止")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT143 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许比例阀控制输出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT144 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "看门狗使能/禁止")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT145 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流滤波使能/禁止")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT146 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备用1")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT147 { get; set; }
    

    /// <summary>
    /// 
    /// </summary>
    public Cxapidqlog2SearchModel()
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

        if (!string.IsNullOrEmpty(ZLDM))
        {
            ret.Add(new SearchFilterAction(nameof(Cxapidqlog2Entity.ZLDM), ZLDM));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Cxapidqlog2Entity.ID), ID));
        }
        if (!string.IsNullOrEmpty(ZLDH))
        {
            ret.Add(new SearchFilterAction(nameof(Cxapidqlog2Entity.ZLDH), ZLDH));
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
        ZLDM = null;
        ZLDH = null;
        
         

    }
}


