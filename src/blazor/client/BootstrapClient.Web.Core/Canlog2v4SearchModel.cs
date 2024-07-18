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
public class Canlog2v4SearchModel : ITableSearchModel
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
    public string? APID_00C3 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包头")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W01W02 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "包类型识别字")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W03W04 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火时长上限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W05W06W07W08 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火时长上限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W09W10W11W12 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极激活点火长上限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W13W14W15W16 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "推力器启动固定时长")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W17W18W19W20 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量固定开环输出稳定时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W21W22W23W24 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极除气时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W25W26W27W28 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极0.8A加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W29W30W31W32 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极1.5A加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W33W34W35W36 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极2.0A加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W37W38W39W40 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极2.5A加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W41W42W43W44 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极2.9A加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W45W46W47W48 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极3.2A加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W49W50W51W52 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极3.5A加热时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W53W54W55W56 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流闭环前的开环时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W57W58W59W60 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "双极减压调整时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W61W62W63W64 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火误差时间阈值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W65W66W67W68 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火完毕阴极除气整秒计时器")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W69W70W71W72 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "二次点火最大点火次数值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W73W74W75W76 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流熄弧时间阈值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W77W78W79W80 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PID比例常数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W81W82W83W84 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PID积分常数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W85W86W87W88 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PID微分常数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W89W90W91W92 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PID流量控制死区门限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W93W94W95W96 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ADRC观测器极点配置距离")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W97W98W99W100 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ADRC扰动补偿")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W101W102W103W104 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PID动态控制误差限幅")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W105W106W107W108 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "PID稳态控制误差限幅")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W109W110W111W112 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流闭环的控制量修正系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W113W114W115W116 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极流量控制时延周期数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W117W118W119W120 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流IIR滤波器系数a1")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W121W122W123W124 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流IIR滤波器系数a2")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W125W126W127W128 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流IIR滤波器系数a3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W129W130W131W132 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流IIR滤波器系数a4")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W133W134W135W136 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流IIR滤波器系数a5")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W137W138W139W140 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流IIR滤波器系数a6")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W141W142W143W144 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流IIR滤波器系数a7")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W145W146W147W148 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流IIR滤波器系数a8")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W149W150W151W152 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流IIR滤波器系数a9")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W153W154W155W156 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传IIR滤波器系数a1")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W157W158W159W160 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传IIR滤波器系数a2")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W161W162W163W164 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传IIR滤波器系数a3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W165W166W167W168 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传IIR滤波器系数a4")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W169W170W171W172 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传IIR滤波器系数a5")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W173W174W175W176 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传IIR滤波器系数a6")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W177W178W179W180 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传IIR滤波器系数a7")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W181W182W183W184 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传IIR滤波器系数a8")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W185W186W187W188 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传IIR滤波器系数a9")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W189W190W191W192 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀IIR滤波器系数a1")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W193W194W195W196 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀IIR滤波器系数a2")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W197W198W199W200 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀IIR滤波器系数a3")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W201W202W203W204 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀IIR滤波器系数a4")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W205W206W207W208 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀IIR滤波器系数a5")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W209W210W211W212 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀IIR滤波器系数a6")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W213W214W215W216 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀IIR滤波器系数a7")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W217W218W219W220 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀IIR滤波器系数a8")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W221W222W223W224 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀IIR滤波器系数a9")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W225W226W227W228 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量 - 电压标定斜率b（低压传感器1）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W229W230W231W232 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量 - 电压标定截距a（低压传感器1）")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W233W234W235W236 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量 - 开环控制电流标定斜率b(比例阀)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W237W238W239W240 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量 - 开环控制电流标定截距a(比例阀)")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W241W242W243W244 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流 - 流量标定斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W245W246W247W248 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流 - 流量标定截距a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W249W250W251W252 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀电流采集标定斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W253W254W255W256 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀电流采集标定斜率a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W257W258W259W260 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀电流设置标定斜率b")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W261W262W263W264 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀电流设置标定斜率a")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W265W266W267W268 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "低压压传校正系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W269W270W271W272 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电流维持误差门限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W273W274W275W276 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "电压维持误差门限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W277W278W279W280 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "点火成功后触持电流判读误差门限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W281W282W283W284 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开环阶段流量校正系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W285W286W287W288 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀控制压力稳态误差系数")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W289W290W291W292 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "压传失配阈值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W293W294W295W296 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火电流异常下限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W297W298W299W300 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "系统总功率上限")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W301W302W303W304 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极点火电压故障电压判据")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W305W306W307W308 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "流量控制目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W309W310W311W312 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极点火成功电流有效值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W313W314W315W316 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流0.8A")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W317W318W319W320 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流1.5A")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W321W322W323W324 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流2.0A")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W325W326W327W328 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流2.5A")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W329W330W331W332 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流2.9A")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W333W334W335W336 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流3.2A")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W337W338W339W340 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极加热电流3.5A")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W341W342W343W344 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极稳态电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W345W346W347W348 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极暂态电压")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W349W350W351W352 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W353W354W355W356 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阴极冲洗流量值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W357W358W359W360 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀开阀动作电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W361W362W363W364 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "比例阀控制限幅电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W365W366W367W368 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "阳极电流上限值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W369W370W371W372 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "目标流量控制误差值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W373W374W375W376 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "励磁电流下限值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W377W378W379W380 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "触持电流")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W381W382W383W384 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "异或和校验")]
    [AutoGenerateColumn(Sortable = true)]
    public string? W385W386 { get; set; }








    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "时间戳")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTimeRangeValue Time { get; set; }






    /// <summary>
    /// 
    /// </summary>
    public Canlog2v4SearchModel()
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

        if (!string.IsNullOrEmpty(APID_00C3))
        {
            ret.Add(new SearchFilterAction(nameof(Canlog2v4Entity.APID_00C3), APID_00C3));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Canlog2v4Entity.ID), ID));
        }


        if (Time.Start > DateTime.MinValue)
        {
            ret.Add(new SearchFilterAction(nameof(Canlog2v4Entity.Time), Time.Start, FilterAction.GreaterThanOrEqual));
        }

        if (Time.End > DateTime.MinValue)
        {
            ret.Add(new SearchFilterAction(nameof(Canlog2v4Entity.Time), Time.End, FilterAction.LessThanOrEqual));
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
        APID_00C3 = null;

        Time = new DateTimeRangeValue
        {
            Start = DateTime.Now.AddDays(-1),
            End = DateTime.Now
        };


    }
}


