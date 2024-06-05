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
public class Canlog2SearchModel : ITableSearchModel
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
    public string? APID_00C4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序列标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? SID_00C4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包序列计数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CNT_00C4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包长度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? LEN_00C4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流变化率估计值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT101 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀增量控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT102 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT103 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT104 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备用")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT105 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT106 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "三取二内存读取异常计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT107 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "计算机复位原因标志 - 正常点火 / 二次点火")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "计算机复位原因标志 - 断电复位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "计算机复位原因标志 - 总线指令复位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "计算机复位原因标志 - 低压传感器连续4s数据采集异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "计算机复位原因标志 - 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "计算机复位原因标志 - 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "计算机复位原因标志 - 看门狗使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "计算机复位原因标志 - 流量支路选择与当前工作主备阴极不匹配")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部件故障诊断使能标志 - 比例阀诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111_7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部件故障诊断使能标志 - 微分开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111_6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部件故障诊断使能标志 - 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111_5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部件故障诊断使能标志 - 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111_4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部件故障诊断使能标志 - 低压传感器故障诊断")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111_3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部件故障诊断使能标志 - 自主控制模式切换")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111_2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部件故障诊断使能标志 - 比例阀固定开环控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111_1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部件故障诊断使能标志 - 固定开环控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111_0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部件档位切换标志 - 允许进入测试模式")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部件档位切换标志 - 黑盒数据保存使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部件档位切换标志 - 固定地址注入成功标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部件档位切换标志 - 开环比例阀电流自主计算")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部件档位切换标志 - 阳极电流自主闭环开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部件档位切换标志 - 低压传感器自主切换")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部件档位切换标志 - 黑盒数据下载完成(周期1min)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部件档位切换标志 - 流量控制异常退出使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通信故障类型 - 双CAN不通讯标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113_7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通信故障类型 - CAN A连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113_6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通信故障类型 - CAN B连续5sec不通讯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113_5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通信故障类型 - CAN数据帧丢包")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113_4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通信故障类型 - CAN通信校验和不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113_3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通信故障类型 - CAN通道编号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113_2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通信故障类型 - CAN数据类型不对")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113_1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "CAN通信故障类型 - CAN通讯帧超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113_0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU复位次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT114 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软EDAC故障计数器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "贮供流量控制单元错误标识 - 高压自锁阀自主开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116_7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "贮供流量控制单元错误标识 - 比例阀回采电流误差异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116_6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "贮供流量控制单元错误标识 - 自锁阀自主开关序号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116_5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "贮供流量控制单元错误标识 - 比例阀流量调节控制异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116_4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "贮供流量控制单元错误标识 - 流量控制超差使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116_3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "贮供流量控制单元错误标识 - 比例阀状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116_2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "贮供流量控制单元错误标识 - 电源允许故障诊断标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116_1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "贮供流量控制单元错误标识 - 触持电源自主关闭")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116_0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT117 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "滤波有效标志 - 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119_7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "滤波有效标志 - 阳极电流滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119_6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "滤波有效标志 - 低压传感器压力滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119_5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "滤波有效标志 - 双压传数据融合")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119_4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "滤波有效标志 - 允许对当前PCM进行软件上注")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119_3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "滤波有效标志 - 引入积分控制项")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119_2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "滤波有效标志 - 允许比例阀控制输出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119_1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "滤波有效标志 - 比例阀允许滤波开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119_0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "最近一次执行的遥控指令")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT120 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "期望控制流量计算误差")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT121 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "其他标志位 - 当前模式中立即令执行条数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT122_75 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "其他标志位 - 自检测电压健康信号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT122_4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "其他标志位 - 阳极电源发生过流保护")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT122_3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "其他标志位 - 阳极电流控制使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT122_2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "其他标志位 - 扩张状态滤波发散")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT122_1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "其他标志位 - 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT122_0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部组件主备份选用及电磁阀使能情况 - 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123_7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部组件主备份选用及电磁阀使能情况 - 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123_6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部组件主备份选用及电磁阀使能情况 - SV1使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123_5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部组件主备份选用及电磁阀使能情况 - SV2使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123_4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部组件主备份选用及电磁阀使能情况 - SV3使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123_3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部组件主备份选用及电磁阀使能情况 - SV4使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123_2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部组件主备份选用及电磁阀使能情况 - SV5使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123_1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "部组件主备份选用及电磁阀使能情况 - 保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123_0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT124 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阳极电流A")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT125 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "主份阳极电流B")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT126 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器启动时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT127 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本号 - 年")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT128_1512 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本号 - 月份")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT128_118 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本号 - 日期")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT128_73 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本号 - 序号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT128_20 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阳极电流A")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT129 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "备份阳极电流B")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT130 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT131 { get; set; }




    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "时间戳")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTime Time { get; set; }






    /// <summary>
    /// 
    /// </summary>
    public Canlog2SearchModel()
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

        if (!string.IsNullOrEmpty(APID_00C4))
        {
            ret.Add(new SearchFilterAction(nameof(Canlog2Entity.APID_00C4), APID_00C4));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Canlog2Entity.ID), ID));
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
        APID_00C4 = null;




    }
}


