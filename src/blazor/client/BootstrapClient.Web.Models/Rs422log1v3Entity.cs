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
[TableName("RS422APIDQ1V3LOG")]
[PrimaryKey("ID")]

public class Rs422log1v3Entity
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
    public string? APID_00C0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "标识符")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "版本号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "副导头标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识（APID）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分组标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "源包序列计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据域长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "遥测请求指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "正确接收指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "错误接收指令计数")]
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
    [Display(Name = "工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自检状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "中压传感器采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器1")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器2采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV1状态遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV2状态遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV3状态遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV4状态遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV5状态遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀2加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPU阳极电源开关机状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPU阴极加热电源开关机状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电源开机状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电源开机状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极异常1（过流保护退出）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极异常2（点火超时退出）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压力异常1（数值异常）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压力异常2（常值故障）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "温度异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量调节异常超时退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT038 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出   ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT039 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT040 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT041 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT042 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT043 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT044 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT045 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT046 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT047 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "和校验")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT048 { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? APID_00C0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "标识符")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB001DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "版本号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB002DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "类型")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB003DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "副导头标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB004DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识（APID）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB005DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "分组标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB006DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "源包序列计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB007DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据域长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TB008DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "遥测请求指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT001DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "正确接收指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT002DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "错误接收指令计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT003DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最近执行指令码")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT004DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT005DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT006DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自检状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT007DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT008DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT009DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电源输出电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT010DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电源输出电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT011DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT012DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT013DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT014DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT015DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT016DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "中压传感器采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT017DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器1")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT018DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器2采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT019DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT020DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV1状态遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT021DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV2状态遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT022DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV3状态遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT023DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV4状态遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT024DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电磁阀SV5状态遥测")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT025DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀1加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT026DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀2加电状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT027DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPU阳极电源开关机状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT028DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPU阴极加热电源开关机状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT029DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极触持电源开机状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT030DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电源开机状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT031DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极异常1（过流保护退出）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT032DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极异常2（点火超时退出）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT033DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压力异常1（数值异常）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT034DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压力异常2（常值故障）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT035DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "温度异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT036DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量调节异常超时退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT037DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差异常退出    ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT038DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流异常退出   ")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT039DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT040DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时间超时异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT041DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流限流长时间维持退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT042DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极低功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT043DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极高功率退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT044DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电压异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT045DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流异常退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT046DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "指令 / 时间到退出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT047DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "和校验")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT048DEC { get; set; }





}
