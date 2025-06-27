// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Components;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using PetaPoco;

namespace BootstrapClient.Web.Shared.Pages;
/// <summary>
/// 
/// </summary>
public partial class Canda1
{
    [Inject]
    [NotNull]
    private ICanda1? Canda1Service { get; set; }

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
    private DialogService? DialogService { get; set; }

    [NotNull]
    private ITableSearchModel CustomerSearchModel { get; set; } = new Canda1SearchModel();

    private IEnumerable<Canda1Entity>? Data { get; set; }

    [NotNull]
    private Table<Canda1Entity>? TableCanda1 { get; set; }

    private Task<bool> OnSaveAsync(Canda1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Canda1Service.Save(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Canda1Entity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANDA order by ID desc");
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
        var items = Canda1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        Data = items.Items;

        var ret = new QueryData<Canda1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }



    private async Task ExportExcelAsync(ITableExportContext<Canda1Entity> context)
    {
        var sql = new Sql(" SELECT * from CANDA order by ID desc");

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

        var data = Canda1Service.GetAll();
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

            var ret = await ExcelExport.ExportAsync(data, TableCanda1.Columns, $"CANDA-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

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

    private string FileName => $"CANDA-{DateTime.Now:yyyyMMddHHmmss}.xlsx";

    private async Task OnUploadFile(UploadFile file, Canda1Entity entity)
    {
        var subFolderName = $"{DateTime.Now:yyyyMM}";
        var uploaderFolder = Path.Combine(WebHost.WebRootPath, $"upload{Path.DirectorySeparatorChar}CANDA{Path.DirectorySeparatorChar}{subFolderName}");
        if (!Directory.Exists(uploaderFolder))
        {
            Directory.CreateDirectory(uploaderFolder);
        }
        var fileName = Path.Combine(uploaderFolder, file.OriginFileName!);
        await file.SaveToFileAsync(fileName, file.Size);
        entity.TXXY = $"{subFolderName}/{file.OriginFileName}";
        Canda1Service.Save(entity);
    }

    private Task OnDeleteFile(Canda1Entity entity)
    {
        //entity.SYDG = "";
        Canda1Service.Save(entity);
        return Task.CompletedTask;
    }

    private Task OnUpdateValue(Canda1Entity row, bool v)
    {
        row.XYYXX = v;
        Canda1Service.Save(row);
        return Task.CompletedTask;
    }


    [Inject]
    [NotNull]
    private NavigationManager? NavigationManager { get; set; }

    [Inject]
    [NotNull]
    private IWebHostEnvironment? WebHost { get; set; }

    private string GetUrl(string fileName) => $"{NavigationManager.BaseUri}upload/CANDA/{fileName}";

    private string GetText(string fileName) => Path.GetFileName(fileName);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="fileName"></param>
    /// <returns></returns>
    private bool IsValid(string fileName)
    {
        var ret = false;
        if (!string.IsNullOrEmpty(fileName))
        {
            var filePath = Path.Combine(WebHost.WebRootPath, "upload", "CANDA", fileName);
            ret = File.Exists(filePath);
        }
        return ret;
    }
}
