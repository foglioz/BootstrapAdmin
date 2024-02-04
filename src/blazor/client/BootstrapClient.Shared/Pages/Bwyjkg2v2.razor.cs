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
public partial class Bwyjkg2v2
{
    [Inject]
    [NotNull]
    private IBwyjkg2v2? Bwyjkg2v2Service { get; set; }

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
    private ITableSearchModel CustomerSearchModel { get; set; } = new Bwyjkg2v2SearchModel();

    private IEnumerable<Bwyjkg2v2Entity>? Data { get; set; }

    [NotNull]
    private Table<Bwyjkg2v2Entity>? TableBwyjkg2v2 { get; set; }

    private Task<bool> OnSaveAsync(Bwyjkg2v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Bwyjkg2v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Bwyjkg2v2Entity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from BWYJKGDH_Script");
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
        var items = Bwyjkg2v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        Data = items.Items;

        var ret = new QueryData<Bwyjkg2v2Entity>()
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


    private async Task ExportExcelAsync(ITableExportContext<Bwyjkg2v2Entity> context)
    {
        var sql = new Sql(" SELECT * from BWYJKGDH_Script ");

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

        var data = Bwyjkg2v2Service.GetAll(sql);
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

            var ret = await ExcelExport.ExportAsync(data, TableBwyjkg2v2.Columns, $"BWYJKGDH_Script-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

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





    private async Task ExportCsvAsync()
    {
        if (Data != null)
        {
            using var stream = new MemoryStream();
            //await stream.WriteAsync(Encoding.GetEncoding("GB2312").GetBytes("序号 ,HZX工单号,真芯工单号,真芯单别,金蝶工单状态,真芯产品编码,真芯产品名称,HZX过站名称,HZX过站顺序,真芯采购单号,真芯工单数量,真芯采购数量,金蝶良品数,金蝶不良品数,金蝶良品率,金蝶不良品率,HZX实际投产数,HZX实际工单良品数,HZX实际工单良品率,HZX实际投产数ID,HZX实际投良品ID\r\n"));
            foreach (var item in Data)


            {
                //await stream.WriteAsync(Encoding.GetEncoding("GB2312").GetBytes($" {item.ID},{item.HZXOrderNO},{item.SUB11},{item.SUB3},{item.FSTATUS},{item.ItemCode},{item.ItemName},{item.Station},{item.SXH},{item.CGDH1},{item.JHGDSL},{item.CGSL},{item.JDHGS},{item.JDBHGS},{item.JDHGRKLPL},{item.JDBHGRKLPL},{item.TCS},{item.GDLPS},{item.HZXHGL},{item.YGDIDTCS},{item.YGDIDLPS}\r\n"));
            }
            stream.Position = 0;
            await DownloadService.DownloadFromStreamAsync($"BWYJKGDH_Script-{DateTime.Now:yyyyMMddHHmmss}.csv", stream);
            await ToastService.Information("文件下载", "下载成功");
            stream.Close();
        }
        else
        {
            await ToastService.Information("文件下载", "请先查询数据");
        }
    }
    private string FileName => $"BWYJKGDH_Script-{DateTime.Now:yyyyMMddHHmmss}.xlsx";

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
//public partial class Bwyjkg2v2
//{
//    [Inject]
//    [NotNull]
//    private IBwyjkg2v2? Bwyjkg2v2Service { get; set; }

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
//    private ITableSearchModel CustomerSearchModel { get; set; } = new Bwyjkg2v2SearchModel();


//    [NotNull]
//    private Table<Bwyjkg2v2Entity>? TableBwyjkg2v2 { get; set; }


//    private Task<bool> OnSaveAsync(Bwyjkg2v2Entity itema, ItemChangedType itemChangedType)
//    {
//        var ret = Bwyjkg2v2Service.SaveAsync(itema);
//        return Task.FromResult(ret);
//    }

//    private Task<bool> OnDeleteAsync(IEnumerable<Bwyjkg2v2Entity> itemsa)
//    {
//        var ret = Bwyjkg2v2Service.DeleteAsync(itemsa);
//        return Task.FromResult(ret);
//    }


//    //private Task<bool> ExportAsync(IEnumerable<Bwyjkg2v2Entity> Items)
//    //{
//    //    // 生成文件
//    //    //var fileName = "20221116.xlsx";
//    //    //await DownloadService.down
//    //    return Task.FromResult(true);
//    //}

//    //private Task OnZTValueChanged(Bwyjkg2v2Entity model, bool val)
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
//    private IEnumerable<Bwyjkg2v2Entity>? Data { get; set; }

//    private Task<QueryData<Bwyjkg2v2Entity>> OnQueryAsync(QueryPageOptions options)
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
//        var items = Bwyjkg2v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);
//        // 保存数据用于下载
//        Data = items.Items;

//        var ret = new QueryData<Bwyjkg2v2Entity>()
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
