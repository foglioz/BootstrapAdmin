// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using Microsoft.AspNetCore.Hosting;
using MiniExcelLibs;
using PetaPoco;
using System.Data;
using System.Data.SqlClient;

namespace BootstrapClient.Web.Shared.Pages;
/// <summary>
/// 
/// </summary>
public partial class Can1v5v1
{
    [Inject]
    [NotNull]
    private ICan1v5v1? Can1v5v1Service { get; set; }


    [Inject]
    [NotNull]
    private ICanlog1v5? Canlog1v5Service { get; set; }
    [Inject]
    [NotNull]
    private ICanlog1v5v1? Canlog1v5v1Service { get; set; }

    [Inject]
    [NotNull]
    private ToastService? ToastService { get; set; }

    [Inject]
    [NotNull]
    private DownloadService? DownloadService { get; set; }

    [Inject]
    [NotNull]
    private ITableExport? ExcelExport { get; set; }

    [NotNull]
    private ITableSearchModel CustomerSearchModel { get; set; } = new Can1v5v1SearchModel();

    private IEnumerable<Can1v5v1Entity>? Data { get; set; }

    [NotNull]
    private Table<Canlog1v5v1Entity>? TableCanlog1v5v1 { get; set; }

    [Inject]
    [NotNull]
    private ICan11v1? Can11v1Service { get; set; }

    [Inject]
    [NotNull]
    private IWebHostEnvironment? WebHost { get; set; }


    private Can1v5v1Entity? _currentItem;

    private Can1v5v1Entity? _bitsStartItem;



    private Task<QueryData<Canlog1v5v1Entity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANAPIDQ5LOG");
        foreach (var searchs in options.CustomerSearches)
        {
            var f = searchs.GetFilterConditions();
            if (f.FilterAction == FilterAction.GreaterThanOrEqual)
            {
                sql.Where($"{f.FieldKey} >= @0", f.FieldValue);
            }
            else if (f.FilterAction == FilterAction.LessThanOrEqual)
            {
                sql.Where($"{f.FieldKey} <= @0", f.FieldValue);
            }
            else if (f.FilterAction == FilterAction.Contains)
            {
                sql.Where($"{f.FieldKey} like @0", $"%{f.FieldValue}%");
            }
            else
            {
                sql.Where($"{f.FieldKey} = @0", f.FieldValue);
            }
        }
        if (!string.IsNullOrEmpty(options.SortName))
        {
            sql.OrderBy($"{options.SortName} {options.SortOrder}");
        }
        var items = Canlog1v5v1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);



        var ret = new QueryData<Canlog1v5v1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }
}














//曲线表
//private Task<ChartDataSource> OnInit1()
//{
//    var ds = new ChartDataSource();
//    var sql = new Sql("SELECT max(Id) as ID ,max(DYYCMBZ1) as DYYCMBZ1, max(DYYCHCZ1) as DYYCHCZ1, max(TIME) as TIME, max(WDMIN )as WDMIN ,max(WDMAX )as WDMAX from CANAPIDQ5LOG where TIME > DateAdd(minute, -5, getdate()) group by format(TIME, 'yyyyMMddHHmmss')");
//    var data = Canlog1v5Service.GetAll(sql);

//    ds.Options.Title = "低压压传1表曲线图";
//    ds.Options.X.Title = "采集时间区间";
//    ds.Options.Y.Title = "压力值（Kpa）";
//    ds.Options.ShowXScales = true;
//    ds.Options.ShowYScales = true;
//    ds.Labels = data.Select(i => i.TIME.ToString("mm:ss"));
//    ds.Options.Colors = new Dictionary<string, string>
//    {
//        { "blue", "rgb(54, 162, 235)" },
//        { "green", "rgb(71, 190, 125)" },
//        { "red1", "rgb(217, 33, 78)" },
//        { "red2", "rgb(217, 33, 78)" }
//    };

//    ds.Data.Add(new ChartDataset()
//    {
//        Label = "设点压力",
//        Data = data.Select(i => (object)i.DYYCMBZ1),
//        PointRadius = 1,
//        BorderWidth = 1,
//        ShowPointStyle = false
//    });
//    ds.Data.Add(new ChartDataset()
//    {
//        Label = "反馈压力",
//        Data = data.Select(i => (object)i.DYYCHCZ1),
//        PointRadius = 1,
//        BorderWidth = 1,
//        ShowPointStyle = false
//    });
//    ds.Data.Add(new ChartDataset()
//    {
//        Label = "上限",
//        Data = data.Select(i => (object)(i.WDMAX)),
//        PointRadius = 1,
//        BorderWidth = 1,
//        ShowPointStyle = false
//    });
//    ds.Data.Add(new ChartDataset()
//    {
//        Label = "下限",
//        Data = data.Select(i => (object)(i.WDMIN)),
//        PointRadius = 1,
//        BorderWidth = 1,
//        ShowPointStyle = false
//    });
//    return Task.FromResult(ds);

//}

























