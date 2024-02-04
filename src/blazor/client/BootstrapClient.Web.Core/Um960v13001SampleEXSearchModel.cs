// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using System.ComponentModel.DataAnnotations;
using static System.Collections.Specialized.BitVector32;


namespace BootstrapClient.Web.Core;

/// <summary>
/// 
/// </summary>
public class Um960v13001SampleEXSearchModel : ITableSearchModel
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
    [Display(Name = "预检测单单头ID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? YJCDHID { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "预检测单单号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? YJCDDH { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "预检测单单身ID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? YJCDSID { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "预检测单单别")]
    [AutoGenerateColumn(Sortable = true)]
    public string? YJCDDB { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "芯片ID")]
    [AutoGenerateColumn(Sortable = true)]
    public string? ChipID { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "MES产品SN号")]
    [AutoGenerateColumn(Sortable = true)]
    public string? MESSN { get; set; }
    //// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D001 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D002 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D003 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D004 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D005 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D006 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D007 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D008 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D009 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D010 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D011 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D012 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D013 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D014 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D015 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D016 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D017 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D018 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D019 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D020 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D021 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D022 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D023 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D024 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D025 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D026 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D027 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D028 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D029 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D030 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D031 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D032 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D033 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D034 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D035 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D036 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D037 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A038 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B038 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C038 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D038 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A039 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B039 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C039 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D039 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A040 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B040 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C040 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D040 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A041 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B041 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C041 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D041 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A042 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B042 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C042 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D042 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A043 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B043 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C043 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D043 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A044 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B044 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C044 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D044 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A045 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B045 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C045 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D045 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A046 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B046 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C046 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D046 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A047 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B047 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C047 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D047 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A048 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B048 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C048 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D048 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A049 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B049 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C049 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D049 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A050 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B050 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C050 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D050 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A051 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B051 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C051 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D051 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A052 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B052 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C052 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D052 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A053 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B053 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C053 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D053 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A054 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B054 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C054 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D054 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A055 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B055 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C055 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D055 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A056 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B056 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C056 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D056 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A057 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B057 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C057 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D057 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A058 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B058 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C058 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D058 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A059 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B059 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C059 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D059 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A060 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B060 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C060 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D060 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A061 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B061 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C061 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D061 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A062 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B062 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C062 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D062 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A063 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B063 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C063 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D063 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A064 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B064 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C064 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D064 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A065 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B065 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C065 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D065 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A066 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B066 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C066 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D066 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A067 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B067 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C067 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D067 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A068 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B068 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C068 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D068 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A069 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B069 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C069 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D069 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A070 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B070 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C070 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D070 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A071 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B071 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C071 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D071 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A072 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B072 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C072 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D072 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A073 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B073 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C073 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D073 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A074 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B074 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C074 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D074 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A075 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B075 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C075 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D075 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A076 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B076 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C076 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D076 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A077 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B077 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C077 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D077 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A078 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B078 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C078 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D078 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A079 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B079 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C079 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D079 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A080 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B080 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C080 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D080 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A081 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B081 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C081 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D081 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A082 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B082 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C082 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D082 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A083 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B083 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C083 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D083 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A084 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B084 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C084 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D084 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A085 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B085 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C085 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D085 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A086 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B086 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C086 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D086 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A087 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B087 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C087 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D087 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A088 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B088 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C088 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D088 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A089 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B089 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C089 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D089 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A090 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B090 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C090 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D090 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A091 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B091 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C091 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D091 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A092 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B092 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C092 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D092 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A093 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B093 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C093 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D093 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A094 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B094 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C094 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D094 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A095 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B095 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C095 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D095 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A096 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B096 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C096 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D096 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A097 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B097 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C097 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D097 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A098 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B098 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C098 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D098 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A099 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B099 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C099 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D099 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "脚本目标值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? A100 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具发送值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? B100 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "TCM工具返回值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? C100 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "测试消耗时间")]
    [AutoGenerateColumn(Sortable = true)]
    public string? D100 { get; set; }


    /// <summary>
    /// 
    /// </summary>
    public Um960v13001SampleEXSearchModel()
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

        if (!string.IsNullOrEmpty(YJCDDH))
        {
            ret.Add(new SearchFilterAction(nameof(Um960v13001SampleEXEntity.YJCDDH), YJCDDH));
        }

        if (!string.IsNullOrEmpty(ID))
        {
            ret.Add(new SearchFilterAction(nameof(Um960v13001SampleEXEntity.ID), ID));
        }
        if (!string.IsNullOrEmpty(YJCDDB))
        {
            ret.Add(new SearchFilterAction(nameof(Um960v13001SampleEXEntity.YJCDDB), YJCDDB));
        }
        if (!string.IsNullOrEmpty(ChipID))
        {
            ret.Add(new SearchFilterAction(nameof(Um960v13001SampleEXEntity.ChipID), ChipID));
        }

        if (!string.IsNullOrEmpty(MESSN))
        {
            ret.Add(new SearchFilterAction(nameof(Um960v13001SampleEXEntity.MESSN), MESSN));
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
        YJCDDH = null;
        YJCDDB = null;
        ChipID = null;
        MESSN = null;

    }
}


