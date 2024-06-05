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
public class Canlog3SearchModel : ITableSearchModel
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
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? APID_00C7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序列标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SID_00C7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序列计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CNT_00C7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LEN_00C7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT117 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火过程退出原因1 - 流量调节异常超时退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT014_7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火过程退出原因1 - 阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT014_6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火过程退出原因1 - 阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT014_5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火过程退出原因1 - 阴极加热电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT014_4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火过程退出原因1 - 阴极点火电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT014_3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火过程退出原因1 - PPCU电源断电退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT014_2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火过程退出原因1 - 阳极电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT014_1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火过程退出原因1 - 指令 / 时间到异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT014_0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火过程退出原因2 - 阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT015_7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火过程退出原因2 - 阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT015_6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火过程退出原因2 - 流量控制超差异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT015_5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火过程退出原因2 - 自锁阀未开退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT015_4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火过程退出原因2 - 励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT015_3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火过程退出原因2 - 阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT015_2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火过程退出原因2 - 阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT015_1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火过程退出原因2 - 工作子模式字异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT015_0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火状态 - 二次点火使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT028_7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火状态 - 压传与阳极电流失配")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT028_6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火状态 - 流量控制模式切换使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT028_5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火状态 - 进入二次点火故障类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT028_43 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火状态 - 二次点火次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT028_20 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火剩余时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "本次阳极点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT105 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "功率模块加电状态 - 阳极电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022_7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "功率模块加电状态 - 阴极点火电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022_6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "功率模块加电状态 - 加热电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022_5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "功率模块加电状态 - 励磁电源加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022_4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "功率模块加电状态 - 主份功率母线")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022_3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "功率模块加电状态 - 备份功率母线")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022_2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "功率模块加电状态 - PPU单元主备使用")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022_1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "功率模块加电状态 - 主备阴极使用")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022_0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制阀部件加电状态 - 比例阀P1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021_7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制阀部件加电状态 - SV1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021_6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制阀部件加电状态 - SV2加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021_5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制阀部件加电状态 - SV3加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021_4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制阀部件加电状态 - SV4加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021_3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制阀部件加电状态 - SV5加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021_2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制阀部件加电状态 - 高压自锁阀2开 / 关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021_1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制阀部件加电状态 - 高压自锁阀1开 / 关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021_0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT0000 { get; set; }







    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "时间戳")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTime Time { get; set; }






    /// <summary>
    /// 
    /// </summary>
    public Canlog3SearchModel()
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

        if (!string.IsNullOrEmpty(APID_00C7))
        {
            ret.Add(new SearchFilterAction(nameof(Canlog3Entity.APID_00C7), APID_00C7));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Canlog3Entity.ID), ID));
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
        APID_00C7 = null;




    }
}


