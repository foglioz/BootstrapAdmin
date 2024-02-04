// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;

namespace BootstrapClient.Web.Shared.Pages;
/// <summary>
/// 
/// </summary>
public partial class Djxx
{
    [Inject]
    [NotNull]
    private IDjxx? DjxxService { get; set; }

    [Inject]
    [NotNull]
    private ToastService? ToastService { get; set; }

    [Inject]
    [NotNull]
    private DownloadService? DownloadService { get; set; }

    [Inject]
    [NotNull]
    private ITableExcelExport? ExcelExport { get; set; }

    [NotNull]
    private ITableSearchModel CustomerSearchModel { get; set; } = new DjxxSearchModel();

    private IEnumerable<DjxxEntity>? Data { get; set; }

    [NotNull]
    private Table<DjxxEntity>? TableDjxx { get; set; }

    private Task<bool> OnSaveAsync(DjxxEntity itema, ItemChangedType itemChangedType)
    {
        var ret = DjxxService.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<bool> OnDeleteAsync(IEnumerable<DjxxEntity> items)
    {
        var ret = DjxxService.DeleteAsync(items);
        return Task.FromResult(ret);
    }


    private Task<QueryData<DjxxEntity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from DJXX ");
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
        var items = DjxxService.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        Data = items.Items;

        var ret = new QueryData<DjxxEntity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task ExportExcelAsync()
    {
        return Task.CompletedTask;
    }


    private async Task ExportExcelAsync(ITableExportContext<DjxxEntity> context)
    {
        var sql = new Sql(" SELECT * from DJXX ");

        var options = context.BuildQueryPageOptions();
        foreach (var searchs in options.CustomerSearches)
        {
            var filter = searchs.GetFilterConditions();
            if (filter.Filters != null)
            {
                foreach (var f in filter.Filters)
                {
                    if (f.FilterAction == FilterAction.GreaterThanOrEqual)
                    {
                        sql.Where($"{f.FieldKey} >= @0", f.FieldValue);
                    }
                    else if (f.FilterAction == FilterAction.Contains)
                    {
                        sql.Where($"{f.FieldKey} like @0", $"%{f.FieldValue}%");
                    }
                    else if (f.FilterAction == FilterAction.LessThanOrEqual)
                    {
                        sql.Where($"{f.FieldKey} <= @0", f.FieldValue);
                    }
                    else
                    {
                        sql.Where($"{f.FieldKey} = @0", f.FieldValue);
                    }
                }
            }
        }

        var data = DjxxService.GetAll(sql);
        if (data != null)
        {
            var exportTitle = "导出 Excel 操作";
            var option = new ToastOption
            {
                Title = exportTitle,
                Category = ToastCategory.Information,
                Content = "正在导出 Excel 请稍等"
            };
            await ToastService.Show(option);

            var ret = await ExcelExport.ExportAsync(data, TableDjxx.Columns, $"单据信息-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

            option = new ToastOption
            {
                Title = exportTitle,
                Category = ret ? ToastCategory.Success : ToastCategory.Error,
                Content = ret ? "文件下载成功" : "文件下载失败"
            };
            await ToastService.Show(option);
        }
        else
        {
            await ToastService.Information("文件下载", "请先查询数据");
        }
    }


    private string FileName => $"单据信息-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
}













//// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
//// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
//// Website: https://admin.blazor.zone

//using BootstrapClient.DataAccess.Models;
//using BootstrapClient.Web.Core;
//using PetaPoco;
//using System.Text;
////using BootstrapBlazor.Shared.Services;

//namespace BootstrapClient.Web.Shared.Pages;
///// <summary>
///// 
///// </summary>
//public partial class Djxx
//{
//    [Inject]
//    [NotNull]
//    private IDjxx? DjxxService { get; set; }

//    [Inject]
//    [NotNull]
//    private ToastService? ToastService { get; set; }


//    [Inject]
//    [NotNull]
//    private DownloadService? DownloadService { get; set; }

//    [Inject]
//    [NotNull]
//    private ITableExcelExport? ExcelExport { get; set; }

//    [NotNull]
//    private ITableSearchModel CustomerSearchModel { get; set; } = new DjxxSearchModel();


//    [NotNull]
//    private Table<DjxxEntity>? TableDjxx { get; set; }


//    private Task<bool> OnSaveAsync(DjxxEntity itema, ItemChangedType itemChangedType)
//    {
//        var ret = DjxxService.SaveAsync(itema);
//        return Task.FromResult(ret);
//    }

//    private Task<bool> OnDeleteAsync(IEnumerable<DjxxEntity> itemsa)
//    {
//        var ret = DjxxService.DeleteAsync(itemsa);
//        return Task.FromResult(ret);
//    }


//    //private Task<bool> ExportAsync(IEnumerable<DjxxEntity> Items)
//    //{
//    //    // 生成文件
//    //    //var fileName = "20221116.xlsx";
//    //    //await DownloadService.down
//    //    return Task.FromResult(true);
//    //}

//    //private Task OnZTValueChanged(DjxxEntity model, bool val)
//    //{
//    //    model.ZT = val ? "1" : "0";
//    //    return Task.CompletedTask;
//    //}

//    //private async Task ExcelExportAsync()
//    //{
//    //    await ToastService.Success("Excel export", "Export Excel data successfully");
//    //}

//    //private async Task CsvExportAsync()
//    //{
//    //    await ToastService.Success("CSV export", "Export CSV data successfully");
//    //}
//    private IEnumerable<DjxxEntity>? Data { get; set; }

//    private Task<QueryData<DjxxEntity>> OnQueryAsync(QueryPageOptions options)
//    {
//        // 拼接数据库查询条件
//        var sql = new Sql("select * from HZX_ZDXX");
//        foreach (var searchs in options.CustomerSearches)
//        {
//            var filter = searchs.GetFilterConditions();
//            if (filter.Filters != null)
//            {
//                foreach (var f in filter.Filters)
//                {
//                    if (f.FilterAction == FilterAction.GreaterThanOrEqual)
//                    {
//                        sql.Where($"{f.FieldKey} >= @0", f.FieldValue);
//                    }
//                    else if (f.FilterAction == FilterAction.LessThanOrEqual)
//                    {
//                        sql.Where($"{f.FieldKey} <= @0", f.FieldValue);
//                    }
//                    else
//                    {
//                        sql.Where($"{f.FieldKey} = @0", f.FieldValue);
//                    }
//                }
//            }
//        }
//        var items = DjxxService.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);
//        // 保存数据用于下载
//        Data = items.Items;

//        var ret = new QueryData<DjxxEntity>()
//        {
//            Items = items.Items,
//            TotalCount = int.Parse(items.TotalItems.ToString()),
//            IsAdvanceSearch = true
//        };
//        return Task.FromResult(ret);
//    }

//    private Task ExportExcelAsync()
//    {
//        return Task.CompletedTask;
//    }

//    private async Task ExportCsvAsync()
//    {
//        if (Data != null)
//        {
//            using var stream = new MemoryStream();
//            await stream.WriteAsync(Encoding.GetEncoding("GB2312").GetBytes("ID序号,过站站位名称,过站状态,顺序号\r\n"));
//            foreach (var item in Data)
//            {
//                await stream.WriteAsync(Encoding.GetEncoding("GB2312").GetBytes($"{item.ID},{item.Station},{item.ZT},{item.SXH}\r\n"));
//            }
//            stream.Position = 0;
//            await DownloadService.DownloadFromStreamAsync($"站点信息-{DateTime.Now:yyyyMMddHHmmss}.csv", stream);
//            await ToastService.Information("文件下载", "下载成功");
//            stream.Close();
//        }
//        else
//        {
//            await ToastService.Information("文件下载", "请先查询数据");
//        }
//    }
//}
