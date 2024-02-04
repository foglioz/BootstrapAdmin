// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using System.Net.WebSockets;
using System.Text;
//using BootstrapBlazor.Shared.Services;

namespace BootstrapClient.Web.Shared.Pages;
/// <summary>
/// 
/// </summary>
public partial class Zdxxbyda
{
    [Inject]
    [NotNull]
    private IZdxxbyda? ZdxxbydaService { get; set; }

    [Inject]
    [NotNull]
    private ToastService? ToastService { get; set; }

    [Inject]
    [NotNull]
    private DownloadService? DownloadService { get; set; }

    [NotNull]
    private ITableSearchModel CustomerSearchModel { get; set; } = new ZdxxbydaSearchModel();


    private Task<bool> OnSaveAsync(ZdxxbydaEntity itema, ItemChangedType itemChangedType)
    {
        var ret = ZdxxbydaService.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<bool> OnDeleteAsync(IEnumerable<ZdxxbydaEntity> itemsa)
    {
        var ret = ZdxxbydaService.DeleteAsync(itemsa);
        return Task.FromResult(ret);
    }


    //private Task<bool> ExportAsync(IEnumerable<Zdxx1Entity> Items)
    //{
    //    // 生成文件
    //    //var fileName = "20221116.xlsx";
    //    //await DownloadService.down
    //    return Task.FromResult(true);
    //}

    //private Task OnZTValueChanged(Zdxx1Entity model, bool val)
    //{
    //    model.ZT = val ? "1" : "0";
    //    return Task.CompletedTask;
    //}

    //private async Task ExcelExportAsync()
    //{
    //    await ToastService.Success("Excel export", "Export Excel data successfully");
    //}

    //private async Task CsvExportAsync()
    //{
    //    await ToastService.Success("CSV export", "Export CSV data successfully");
    //}
    private IEnumerable<ZdxxbydaEntity>? Data { get; set; }

    private Task<QueryData<ZdxxbydaEntity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("select * from BYD_ZDXX where ZT='TRUE' ORDER BY SXH ASC");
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
        var items = ZdxxbydaService.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);
        // 保存数据用于下载
        Data = items.Items;

        var ret = new QueryData<ZdxxbydaEntity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = true
        };
        return Task.FromResult(ret);
    }

    private Task ExportExcelAsync()
    {
        return Task.CompletedTask;
    }

    private async Task ExportCsvAsync()
    {
        if (Data != null)
        {
            using var stream = new MemoryStream();
            await stream.WriteAsync(Encoding.GetEncoding("GB2312").GetBytes("ID序号,过站站位名称,过站状态开关,日报状态开关,顺序号\r\n"));
            foreach (var item in Data)
            {
                await stream.WriteAsync(Encoding.GetEncoding("GB2312").GetBytes($"{item.ID},{item.Station},{item.ZT},{item.ZLRBZT},{item.SXH}\r\n"));
            }
            stream.Position = 0;
            await DownloadService.DownloadFromStreamAsync($"站点信息-{DateTime.Now:yyyyMMddHHmmss}.csv", stream);
            await ToastService.Information("文件下载", "下载成功");
            stream.Close();
        }
        else
        {
            await ToastService.Information("文件下载", "请先查询数据");
        }
    }
}
