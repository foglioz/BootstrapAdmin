// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Components;
using BootstrapClient.Web.Shared.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.JSInterop;
using MiniExcelLibs;
using PetaPoco;
using System.Data;
using System.Data.SqlClient;

namespace BootstrapClient.Web.Shared.Pages;
/// <summary>
/// 
/// </summary>
public partial class Rs422gjsjpz
{
    [Inject]
    [NotNull]
    private IRs422gjsjpz? Rs422gjsjpzService { get; set; }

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
    [Inject, NotNull]
    private DefaultGZService<Rs422gjsjpzEntity>? GZService { get; set; }

    private ITableSearchModel CustomerSearchModel { get; set; } = new Rs422gjsjpzSearchModel();

    private IEnumerable<Rs422gjsjpzEntity>? Data { get; set; }

    [NotNull]
    private Table<Rs422gjsjpzEntity>? TableRs422gjsjpz { get; set; }

    [Inject]
    [NotNull]
    private ICan11v1? Can11v1Service { get; set; }
    [Inject]
    [NotNull]
    private IWebHostEnvironment? WebHost { get; set; }

    [Inject]
    [NotNull]
    private IJSRuntime? JSRuntime { get; set; }

    private JSModule? _utilityModule;

    private Rs422gjsjpzEntity? _currentItem;

    private Rs422gjsjpzEntity? _bitsStartItem;



    private async Task ShowDetail(Rs422gjsjpzEntity row)
    {
        if (_utilityModule == null)
        {
            _utilityModule = await JSRuntime.LoadUtility();
        }

        await _utilityModule.OpenUrl("./Rs422gjsjpz");
    }

    private Task<bool> OnSaveAsync(Rs422gjsjpzEntity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gjsjpzService.SaveAsync(itema);
        GZService.AddOrUpdate("RS422GJSJPZ", FetchData);
        return Task.FromResult(ret);
    }

    private bool File1Clear { get; set; }

    private async Task OnClickImportButton(UploadFile file)
    {
        if (File1Clear)
        {

            Rs422gjsjpzService.Truncate();
        }
        else
        {

            Rs422gjsjpzService.Truncate();

        }

        var fileName = Path.Combine(WebHost.WebRootPath, $"upload\\RS422GJSJPZ\\{DateTimeOffset.Now:yyyyMMdd}", $"RS422GJSJPZ-{file.OriginFileName}");
        var ret = await file.SaveToFileAsync(fileName, file.Size);

        if (ret)
        {
            await ToastService.Success("上传文件", "文件保存成功");
            await ToastService.Success("导入文件", "开始导入文件 ...");
            await ImportFile(fileName);
        }
        else
        {
            await ToastService.Error("上传文件", "文件保存失败");
        }
    }

    private Task ImportFile(string fileName) => Task.Run(() =>
    {
        using var fs = File.OpenRead(fileName);
        var rows = fs.Query(startCell: "A2").ToList();
        // 构造 DataTable
        var dt = new DataTable();
        dt.Columns.Add(new DataColumn("CSMC", typeof(string)));
        dt.Columns.Add(new DataColumn("CSDH", typeof(string)));
        dt.Columns.Add(new DataColumn("CLLX", typeof(string)));
        dt.Columns.Add(new DataColumn("CLBF", typeof(string)));
        dt.Columns.Add(new DataColumn("bitsStart", typeof(string)));
        dt.Columns.Add(new DataColumn("bitsLength", typeof(string)));
        dt.Columns.Add(new DataColumn("state_info", typeof(string)));
        dt.Columns.Add(new DataColumn("digits", typeof(string)));
        dt.Columns.Add(new DataColumn("unit", typeof(string)));
        dt.Columns.Add(new DataColumn("alarm_setting", typeof(string)));
        dt.Columns.Add(new DataColumn("description", typeof(string)));
        dt.Columns.Add(new DataColumn("FileName", typeof(string)));

        var url1 = fileName.Replace(WebHost.WebRootPath, "").Replace("\\", "/");


        for (var index = 0; index < rows.Count; index += 1)
        {
            dt.Rows.Add(rows[index].A, rows[index].B, rows[index].C, rows[index].D, rows[index].E, rows[index].F, rows[index].G, rows[index].H, rows[index].I, rows[index].J, rows[index].K, url1);
        }
        dt.AcceptChanges();

        if (dt.Rows.Count > 0)
        {
            // 插入数据库
            var connString = Configuration.GetConnectionString("zxrh");
            if (!string.IsNullOrEmpty(connString))
            {
                using var bulkCopy = new SqlBulkCopy(connString);
                bulkCopy.DestinationTableName = "RS422GJSJPZ";
                bulkCopy.WriteToServer(dt);
            }
        }
    });




    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        GZService.GetOrAdd("RS422GJSJPZ", FetchData);
    }

    private List<Rs422gjsjpzEntity> FetchData(string key)
    {
        var sql = new Sql("SELECT * from RS422GJSJPZ");
        return Rs422gjsjpzService.GetAll(sql);
    }

    private IEnumerable<ConsoleMessageItem> _logMessages = [];

    private CancellationTokenSource? _cancellationTokenSource;

    private int _maxMessageCount = 1;






    private static RenderFragment RenderItem(ConsoleMessageItem item) => builder =>
    {
        builder.OpenElement(0, "div");
        builder.AddContent(1, new MarkupString(item.Message!));
        builder.CloseElement();
    };

    private Task<bool> OnDeleteAsync(IEnumerable<Rs422gjsjpzEntity> items)
    {
        var ret = Rs422gjsjpzService.DeleteAsync(items);
        GZService.AddOrUpdate("RS422GJSJPZ", FetchData);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Rs422gjsjpzEntity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from RS422GJSJPZ");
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
        var items = Rs422gjsjpzService.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        Data = items.Items;

        _currentItem = items.Items.FirstOrDefault();
        _bitsStartItem = items.Items.FirstOrDefault();


        var ret = new QueryData<Rs422gjsjpzEntity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }


    private async Task ExportExcelAsync(ITableExportContext<Rs422gjsjpzEntity> context)
    {
        var sql = new Sql(" SELECT * from RS422GJSJPZ ");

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

        var data = Rs422gjsjpzService.GetAll(sql);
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

            var ret = await ExcelExport.ExportExcelAsync(data, TableRs422gjsjpz.Columns, $"RS422GJSJPZ-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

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
            await DownloadService.DownloadFromStreamAsync($"RS422GJSJPZ-{DateTime.Now:yyyyMMddHHmmss}.csv", stream);
            await ToastService.Information("文件下载", "下载成功");
            stream.Close();
        }
        else
        {
            await ToastService.Information("文件下载", "请先查询数据");
        }
    }
    private string FileName => $"RS422GJSJPZ-{DateTime.Now:yyyyMMddHHmmss}.xlsx";

}






