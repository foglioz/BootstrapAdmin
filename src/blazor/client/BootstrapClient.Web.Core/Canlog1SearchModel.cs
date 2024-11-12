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
public class Canlog1SearchModel : ITableSearchModel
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
    public DateTime TIME { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? APID_00C0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序列标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SID_00C0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序列计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CNT_00C0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LEN_00C0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作子模式字[1]")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT002 { get; set; }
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
    [Display(Name = "触持输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "本次阳极点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器点火累计时长（整秒）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT012 { get; set; }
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
    [Display(Name = "点火过程退出原因1 - 指令 / 时间到退出")]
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
    [Display(Name = "PPCU电源有效字 - 流量支路组合情况")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT016_74 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU电源有效字 - 阳极电流均流超差退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT016_3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU电源有效字 - 控制稳态标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT016_2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU电源有效字 - 电源允许故障诊断标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT016_1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU电源有效字 - 电源可用性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT016_0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀 / 稳压器控制误差")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀P1回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器故障标志 - 低压传感器LP1数据有效标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT020_7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器故障标志 - 低压传感器LP1数值异常跳动")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT020_6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器故障标志 - 低压传感器LP1数值异常故障")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT020_5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器故障标志 - 低压传感器LP1常值故障")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT020_4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器故障标志 - 低压传感器LP2数据有效标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT020_3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器故障标志 - 低压传感器LP2数值异常跳动")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT020_2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器故障标志 - 低压传感器LP2数值异常故障")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT020_1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器故障标志 - 低压传感器LP2常值故障")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT020_0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制阀部件加电状态 - 比例阀P1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021_7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制阀部件加电状态 - 电磁阀SV1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021_6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制阀部件加电状态 - 电磁阀SV2加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021_5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制阀部件加电状态 - 电磁阀SV3加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021_4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制阀部件加电状态 - 电磁阀SV4加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021_3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制阀部件加电状态 - 电磁阀SV5加电状态")]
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
    [Display(Name = "功率模块加电状态 - 主备阴极使用保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022_0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部组件地面屏蔽 - 贮供流量单元使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023_7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部组件地面屏蔽 - 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023_6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部组件地面屏蔽 - 比例阀P1使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023_5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部组件地面屏蔽 - 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023_4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部组件地面屏蔽 - 比例阀有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023_3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部组件地面屏蔽 - 低压传感器LP1使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023_2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部组件地面屏蔽 - 低压传感器LP2使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023_1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部组件地面屏蔽 - 推力器固定启动时间超时与否")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023_0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部组件档位切换情况 - 流量控制模式")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT024_76 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部组件档位切换情况 - 控制策略类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT024_54 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部组件档位切换情况 - 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT024_32 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部组件档位切换情况 - 低压传感器LP1使用")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT024_1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部组件档位切换情况 - 低压传感器LP2使用")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT024_0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器点火累计开机次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前模式下立即令应答计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火剩余时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT027 { get; set; }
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
    [Display(Name = "主备电源有效性 - 主份励磁电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT029_7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主备电源有效性 - 主份点火电源电压有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT029_6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主备电源有效性 - 主份阳极电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT029_5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主备电源有效性 - 主份阴极加热电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT029_4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主备电源有效性 - 备份励磁电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT029_3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主备电源有效性 - 备份点火电源电压有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT029_2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主备电源有效性 - 备份阳极电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT029_1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主备电源有效性 - 备份阴极加热电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT029_0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT030 { get; set; }



    /// <summary>
    /// 
    /// </summary>
    public Canlog1SearchModel()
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

        if (!string.IsNullOrEmpty(APID_00C0))
        {
            ret.Add(new SearchFilterAction(nameof(Canlog1Entity.APID_00C0), APID_00C0));
        }

  


        return ret;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    public void Reset()
    {
        
        APID_00C0 = null;
      
       

    }
}


