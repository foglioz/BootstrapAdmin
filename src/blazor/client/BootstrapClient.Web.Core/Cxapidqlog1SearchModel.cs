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
public class Cxapidqlog1SearchModel : ITableSearchModel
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
    [Display(Name = "遥测请求指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422总线正确接收指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "RS422总线错误帧计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最近执行指令码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "贮供高压传感器（HP）遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "贮供低压传感器2（LP2）遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV1状态遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV2状态遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV3状态遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV4状态遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV5状态遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "截止阀1状态遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "截止阀2状态遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPU待机准备标志位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前点火有效次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPU母线欠压保护状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPU母线过流保护状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极输出电流异常标志位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极输出电流超限标志位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压区压力过高状态遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压区压力过低状态遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPU阳极电源开关机状态量")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPU阴极加热电源开关机状态量")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPU阴极点火电源开关机状态量")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源开机状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电源开机状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀调压控制异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极过流保护退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU电源断电退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "预留1")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电推进工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT038 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT039 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT040 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT041 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT042 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT043 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT044 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT045 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT046 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极励磁电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT047 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "本次阳极点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT048 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀回采控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT049 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀 / 稳压器控制误差")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT050 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器点火累计时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT051 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制模式")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT052 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "控制策略类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT053 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀序号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT054 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT055 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT056 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀加电状态遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT057 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火电源电压有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT058 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电源电流有效性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT059 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀控制稳态标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT060 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源可用性标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT061 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀1")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT062 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀2")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT063 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT064 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留2")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT065 { get; set; }


    /// <summary>
    /// 
    /// </summary>
    public Cxapidqlog1SearchModel()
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
            ret.Add(new SearchFilterAction(nameof(Cxapidqlog1Entity.ZLDM), ZLDM));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Cxapidqlog1Entity.ID), ID));
        }
        if (!string.IsNullOrEmpty(ZLDH))
        {
            ret.Add(new SearchFilterAction(nameof(Cxapidqlog1Entity.ZLDH), ZLDH));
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


