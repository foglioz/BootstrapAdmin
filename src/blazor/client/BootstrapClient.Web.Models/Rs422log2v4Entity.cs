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
[TableName("RS422APIDS4LOG")]
[PrimaryKey("ID")]

public class Rs422log2v4Entity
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
    public string? APID_00C4 { get; set; }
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
    [Display(Name = "阴极加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT103 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "app运行标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT104 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极1累计点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT105 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极2累计点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT132 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT106 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT107 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "正常点火 / 二次点火")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "断电复位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "总线指令复位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器连续4s数据采集异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流变化率预警")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "看门狗使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极选择失败")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量支路组合选择与当前工作主备阴极不匹配")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "微分开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极累计点火超过阈值是否自主切换")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前工作阴极累计点火时间超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器故障诊断")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "单双阴极出气选择")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀固定开环控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "固定开环控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许进入测试模式")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "黑盒数据保存使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "固定地址注入成功标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开环比例阀电流自主计算")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流闭环开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许标定参数注入")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "黑盒数据下载完成（周期1min）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU复位次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压自锁阀自主开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀自主开关序号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀流量调节控制异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源允许故障诊断标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源自主关闭")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT114 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双压传数据融合")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许对当前PCM进行软件上注")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "引入积分控制项")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许比例阀控制输出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀允许滤波开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "期望控制流量计算误差")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前模式中立即令执行条数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT117_b7b6b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自检测电压健康信号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT117_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源发生过流保护")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT117_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流控制使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT117_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "扩张状态滤波发散")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT117_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流步长加载使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT117_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118_b7 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118_b6 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "SV1使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118_b5 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "SV2使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118_b4 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "SV3使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118_b3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "SV4使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118_b2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "SV5使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118_b1 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118_b0 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流A")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流B")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT120 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器启动时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT121 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU内部温度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT122 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT124 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT125 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10000 { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "应用过程标识")]
    [AutoGenerateColumn(Sortable = true)]
    public string? APID_00C4DEC { get; set; }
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
    [Display(Name = "阳极电流变化率估计值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT101DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀增量控制电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT102DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT103DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "app运行标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT104DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极1累计点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT105DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极2累计点火时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT132DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力采样值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT106DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压传感器压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT107DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "正常点火 / 二次点火")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "断电复位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "总线指令复位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器连续4s数据采集异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流变化率预警")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "看门狗使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极选择失败")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量支路组合选择与当前工作主备阴极不匹配")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT108_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀诊断使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "微分开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极累计点火超过阈值是否自主切换")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前工作阴极累计点火时间超时")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器故障诊断")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "单双阴极出气选择")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀固定开环控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "固定开环控制标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT109_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许进入测试模式")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "黑盒数据保存使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "固定地址注入成功标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开环比例阀电流自主计算")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流闭环开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许标定参数注入")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "黑盒数据下载完成（周期1min）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT110_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU复位次数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT111DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "高压自锁阀自主开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工作子模式字异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自锁阀自主开关序号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀流量调节控制异常")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制超差使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀状态")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电源允许故障诊断标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电源自主关闭")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT112_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP1压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT113DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器LP2压力滤波值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT114DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压传感器滤波使能")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双压传数据融合")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许对当前PCM进行软件上注")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "引入积分控制项")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "允许比例阀控制输出")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀允许滤波开关")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT115_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "期望控制流量计算误差")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT116DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "当前模式中立即令执行条数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT117_b7b6b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "自检测电压健康信号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT117_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电源发生过流保护")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT117_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流控制使能标志")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT117_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "扩张状态滤波发散")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT117_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流步长加载使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT117_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118_b7DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118_b6DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "SV1使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118_b5DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "SV2使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118_b4DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "SV3使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118_b3DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "SV4使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118_b2DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "SV5使能 / 屏蔽")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118_b1DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT118_b0DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流A")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT119DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流B")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT120DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器启动时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT121DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PPCU内部温度")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT122DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT123DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "保留")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT124DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "软件版本号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT125DEC { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "校验和")]
    [AutoGenerateColumn(Sortable = true)]
    public string? TMT10000DEC { get; set; }





}
