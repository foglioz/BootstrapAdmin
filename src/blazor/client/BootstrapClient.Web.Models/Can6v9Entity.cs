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
[TableName("CANAPIDS9")]
[PrimaryKey("ID")]

public class Can6v9Entity
{



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数代号")]
    [AutoGenerateColumn(Sortable = true, Visible = false)]
    [NotNull]
    public string? CSDH { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数代号")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? CSDH2 { get; set; }


    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "时间戳")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTime Time { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数名称")]
    [AutoGenerateColumn(Sortable = true)]
    public string? CSMC { get; set; }





    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "工程值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? GCZ { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "原始值16进制")]
    [AutoGenerateColumn(Sortable = true)]
    public string? YSZ16 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "10进制数据量")]
    [AutoGenerateColumn(Sortable = true, Visible = false)]
    public string? YSZ10 { get; set; }




    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "参数值")]
    [AutoGenerateColumn(Sortable = true)]
    [NotNull]
    public string? state_info { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "锁定关注值")]
    [AutoGenerateColumn(Sortable = true)]
    public string? GZZ { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "是否被关注")]
    [AutoGenerateColumn(Sortable = true)]
    public bool SFGZ { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "锁定时间")]
    [AutoGenerateColumn(Sortable = true)]
    public DateTime SDTime { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数位")]
    [AutoGenerateColumn(Sortable = true, Visible = false)]
    public string? digits { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "变化状态")]
    [AutoGenerateColumn(Sortable = true, Visible = false)]
    public int GCZ2 { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "单位")]
    [AutoGenerateColumn(Sortable = true)]
    public string? unit { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "警告信息值")]
    [AutoGenerateColumn(Sortable = true, Visible = false)]
    public string? alarm_setting { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "描述")]
    [AutoGenerateColumn(Sortable = true, Visible = false)]
    public string? description { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "协议ID")]
    [AutoGenerateColumn(Sortable = true, Visible = false)]
    [NotNull]
    public string? XYID { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "原始值2进制")]
    [AutoGenerateColumn(Sortable = true, Visible = false)]
    public string? YSZ2 { get; set; }



    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "报警指示灯")]
    [AutoGenerateColumn(Sortable = true)]
    public string? BJD { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "ID序号")]
    [AutoGenerateColumn(Sortable = true, Visible = false)]
    [NotNull]
    public int ID { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "处理类型")]
    [AutoGenerateColumn(Sortable = true, Visible = false)]
    [NotNull]
    public int CLLX { get; set; }
    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "处理方法")]
    [AutoGenerateColumn(Sortable = true, Visible = false)]
    [NotNull]
    public string? CLBF { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "开始位")]
    [AutoGenerateColumn(Sortable = true, Visible = false)]
    [NotNull]
    public int bitsStart { get; set; }

    /// <summary>
    /// 获得/设置 Name
    /// </summary>
    [Display(Name = "数据长度")]
    [AutoGenerateColumn(Sortable = true, Visible = false)]
    [NotNull]
    public int bitsLength { get; set; }


}
