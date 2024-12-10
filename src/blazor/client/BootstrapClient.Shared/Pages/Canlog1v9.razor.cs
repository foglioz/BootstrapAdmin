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
public partial class Canlog1v9
{
    [Inject]
    [NotNull]
    private ICanlog1v9? Canlog1v9Service { get; set; }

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
    private ITableSearchModel CustomerSearchModel { get; set; } = new Canlog1v9SearchModel();

    private IEnumerable<Canlog1v9Entity>? Data { get; set; }

    [NotNull]
    private Table<Canlog1v9Entity>? TableCanlog1v9 { get; set; }

    private Task<bool> OnSaveAsync(Canlog1v9Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Canlog1v9Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Canlog1v9Entity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANAPIDQ9LOG");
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
        var items = Canlog1v9Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        Data = items.Items;

        var ret = new QueryData<Canlog1v9Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }




    private async Task ExportExcelAsync(ITableExportContext<Canlog1v9Entity> context)
    {
        var sql = new Sql(" SELECT * from CANAPIDQ9LOG");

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

        sql.OrderBy($"TIME ASC");

        var data = Canlog1v9Service.GetAll(sql);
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

            var ret = await ExcelExport.ExportAsync(data, TableCanlog1v9.Columns, $"CANAPIDQ9LOG-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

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





    private string FileName => $"CANAPIDQ9LOG-{DateTime.Now:yyyyMMddHHmmss}.xlsx";

}






