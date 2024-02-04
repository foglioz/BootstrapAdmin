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
public partial class Um960v13001SampleEX
{
    [Inject]
    [NotNull]
    private IUm960v13001SampleEX? Um960v13001SampleEXService { get; set; }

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
    private ITableSearchModel CustomerSearchModel { get; set; } = new Um960v13001SampleEXSearchModel();

    private IEnumerable<Um960v13001SampleEXEntity>? Data { get; set; }

    [NotNull]
    private Table<Um960v13001SampleEXEntity>? TableUm960v13001SampleEX { get; set; }

    private Task<bool> OnSaveAsync(Um960v13001SampleEXEntity itema, ItemChangedType itemChangedType)
    {
        var ret = Um960v13001SampleEXService.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Um960v13001SampleEXEntity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from UM960_V_1_3_001_FCT_LOG_Sample_EX ");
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
        var items = Um960v13001SampleEXService.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        Data = items.Items;

        var ret = new QueryData<Um960v13001SampleEXEntity>()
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


    private async Task ExportExcelAsync(ITableExportContext<Um960v13001SampleEXEntity> context)
    {
        var sql = new Sql(" SELECT * from UM960_V_1_3_001_FCT_LOG_Sample_EX ");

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

        var data = Um960v13001SampleEXService.GetAll(sql);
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

            var ret = await ExcelExport.ExportAsync(data, TableUm960v13001SampleEX.Columns, $"UM960_V_1_3_001_FCT_LOG_Sample_EX-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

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
            await DownloadService.DownloadFromStreamAsync($"UM960_V_1_3_001_FCT_LOG_Sample_EX-{DateTime.Now:yyyyMMddHHmmss}.csv", stream);
            await ToastService.Information("文件下载", "下载成功");
            stream.Close();
        }
        else
        {
            await ToastService.Information("文件下载", "请先查询数据");
        }
    }
    private string FileName => $"UM960_V_1_3_001_FCT_LOG_Sample_EX-{DateTime.Now:yyyyMMddHHmmss}.xlsx";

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
//public partial class Um960v13001SampleEX
//{
//    [Inject]
//    [NotNull]
//    private IUm960v13001SampleEX? Um960v13001SampleEXService { get; set; }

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
//    private ITableSearchModel CustomerSearchModel { get; set; } = new Um960v13001SampleEXSearchModel();


//    [NotNull]
//    private Table<Um960v13001SampleEXEntity>? TableUm960v13001SampleEX { get; set; }


//    private Task<bool> OnSaveAsync(Um960v13001SampleEXEntity itema, ItemChangedType itemChangedType)
//    {
//        var ret = Um960v13001SampleEXService.SaveAsync(itema);
//        return Task.FromResult(ret);
//    }

//    private Task<bool> OnDeleteAsync(IEnumerable<Um960v13001SampleEXEntity> itemsa)
//    {
//        var ret = Um960v13001SampleEXService.DeleteAsync(itemsa);
//        return Task.FromResult(ret);
//    }


//    //private Task<bool> ExportAsync(IEnumerable<Um960v13001SampleEXEntity> Items)
//    //{
//    //    // 生成文件
//    //    //var fileName = "20221116.xlsx";
//    //    //await DownloadService.down
//    //    return Task.FromResult(true);
//    //}

//    //private Task OnZTValueChanged(Um960v13001SampleEXEntity model, bool val)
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
//    private IEnumerable<Um960v13001SampleEXEntity>? Data { get; set; }

//    private Task<QueryData<Um960v13001SampleEXEntity>> OnQueryAsync(QueryPageOptions options)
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
//        var items = Um960v13001SampleEXService.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);
//        // 保存数据用于下载
//        Data = items.Items;

//        var ret = new QueryData<Um960v13001SampleEXEntity>()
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
