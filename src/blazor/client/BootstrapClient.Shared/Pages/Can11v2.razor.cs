// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Components;
using PetaPoco;

namespace BootstrapClient.Web.Shared.Pages;
/// <summary>
/// 
/// </summary>
public partial class Can11v2
{
    [Inject]
    [NotNull]
    private ICan11v2? Can11v2Service { get; set; }

    [Inject]
    [NotNull]
    private ToastService? ToastService { get; set; }

    [Inject]
    [NotNull]
    private DownloadService? DownloadService { get; set; }

    [Inject]
    [NotNull]
    private ITableExport? ExcelExport { get; set; }
    [Inject]
    [NotNull]
    private Microsoft.Extensions.Configuration.IConfiguration? Configuration { get; set; }

    [NotNull]
    private ITableSearchModel CustomerSearchModel { get; set; } = new Can11v2SearchModel();

    private IEnumerable<Can11v2Entity>? Data { get; set; }

    [NotNull]
    private Table<Can11v2Entity>? TableCan11v2 { get; set; }

    private Task<bool> OnSaveAsync(Can11v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Can11v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<bool> OnDeleteAsync(IEnumerable<Can11v2Entity> items)
    {
        var ret = Can11v2Service.DeleteAsync(items);
        return Task.FromResult(ret);
    }

    private Task OnDeleteAsyncAll(IEnumerable<Can11v2Entity> items)
    {
        Can11v2Service.DeleteAll();
        return Task.CompletedTask;
    }

    private Task<QueryData<Can11v2Entity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANZRLOG order by ID desc");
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
        var items = Can11v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        Data = items.Items;

        var ret = new QueryData<Can11v2Entity>()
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


    private async Task ExportExcelAsync(ITableExportContext<Can11v2Entity> context)
    {
        var sql = new Sql(" SELECT * from CANZRLOG order by ID desc ");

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

        var data = Can11v2Service.GetAll(sql);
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

            var ret = await ExcelExport.ExportAsync(data, TableCan11v2.Columns, $"CANZRLOG-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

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
            await DownloadService.DownloadFromStreamAsync($"CANZRLOG-{DateTime.Now:yyyyMMddHHmmss}.csv", stream);
            await ToastService.Information("文件下载", "下载成功");
            stream.Close();
        }
        else
        {
            await ToastService.Information("文件下载", "请先查询数据");
        }
    }
    private string FileName => $"CANZRLOG-{DateTime.Now:yyyyMMddHHmmss}.xlsx";

}






