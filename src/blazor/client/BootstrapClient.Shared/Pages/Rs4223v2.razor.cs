// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Extensions;
using BootstrapClient.Web.Shared.Services;
using BootstrapClient.Web.Shared.Utils;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using MiniExcelLibs;
using PetaPoco;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.JSInterop;
using BootstrapClient.Web.Shared.Components;
using Microsoft.Extensions.Configuration;

namespace BootstrapClient.Web.Shared.Pages;
/// <summary>
/// 
/// </summary>
public partial class Rs4223v2
{
    [Inject]
    [NotNull]
    private IRs4223v2? Rs4223v2Service { get; set; }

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
    private ITableSearchModel CustomerSearchModel { get; set; } = new Rs4223v2SearchModel();

    private IEnumerable<Rs4223v2Entity>? Data { get; set; }

    [NotNull]
    private Table<Rs4223v2Entity>? TableRs4223v2 { get; set; }

    [Inject]
    [NotNull]
    private IRs42211v1? Rs42211v1Service { get; set; }
    [Inject]
    [NotNull]
    private IWebHostEnvironment? WebHost { get; set; }

    [Inject]
    [NotNull]
    private IJSRuntime? JSRuntime { get; set; }

    private JSModule? _utilityModule;

    private Rs4223v2Entity? _currentItem;

    private Rs4223v2Entity? _bitsStartItem;

    private string? GetIcon(Rs4223v2Entity row) => row.SFGZ ? "fa-solid fa-eye-slash" : "fa-solid fa-eye";

    private Color GetColor(Rs4223v2Entity row) => row.SFGZ ? Color.Secondary : Color.Primary;

    private string GetText(Rs4223v2Entity row) => row.SFGZ ? "忽略" : "关注";

    private Task UpdateView(Rs4223v2Entity row)
    {
        var gz = !row.SFGZ;
        var gzz = row.GCZ;
        Rs4223v2Service.UpdateGZById(row.ID, gz, gzz);
        return Task.CompletedTask;
    }

    private async Task ShowDetail(Rs4223v2Entity row)
    {
        if (_utilityModule == null)
        {
            _utilityModule = await JSRuntime.LoadUtility();
        }

        await _utilityModule.OpenUrl("./Rs4223v2v1");
    }

    private Task<bool> OnSaveAsync(Rs4223v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs4223v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private bool File1Clear { get; set; }

    private async Task OnClickImportButton(UploadFile file)
    {
        if (File1Clear)
        {

            Rs4223v2Service.Truncate();
        }
        else
        {

            Rs4223v2Service.Truncate();

        }
        // Server Side 使用
        // Web Assembly 模式下必须使用 webapi 方式去保存文件到服务器或者数据库中
        // 生成写入文件名称
        //var fileName = Path.Combine(WebHost.WebRootPath, $"upload\\PIDDYCGQ1\\{DateTimeOffset.Now:yyyyMMdd}", $"PIDDYCGQ1-{file.OriginFileName}");
        //var ret = await file.SaveToFileAsync(fileName, file.Size);
        var fileName = Path.Combine(WebHost.WebRootPath, $"upload\\RS422APIDX1V2\\{DateTimeOffset.Now:yyyyMMdd}", $"RS422APIDX1V2-{file.OriginFileName}");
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
                bulkCopy.DestinationTableName = "RS422APIDX1V2";
                bulkCopy.WriteToServer(dt);
            }
        }
    });


    private async Task ResetGcz(IEnumerable<Rs4223v2Entity> items) //重置参数
    {
        Rs4223v2Service.UpdateResetGcz();

        await ToastService.Information("重置设置", $"工程值重置完成 原始值重置完成");
        return;
    }



    private async Task ResetGzzAll(IEnumerable<Rs4223v2Entity> items)
    {
        Rs4223v2Service.UpdateResetGzzAll();

        await ToastService.Information("已经取消全部关注", $"参数值重置完成");
        return;
    }
    private async Task GzzAll(IEnumerable<Rs4223v2Entity> items)
    {
        Rs4223v2Service.UpdateGzzAll();

        await ToastService.Information("已经关注全部数据", $"参数值锁定完成");
        return;
    }

    private async Task TestAlertAsync(IEnumerable<Rs4223v2Entity> items)
    {
        await ToastService.Show(new ToastOption()
        {
            Title = "异常报警",
            //IsAutoHide = false,
            Category = ToastCategory.Error,
            PreventDuplicates = true,
            ChildContent = BootstrapDynamicComponent.CreateComponent<Audio>().Render()
        });
    }



    private IEnumerable<ConsoleMessageItem> _logMessages = [];

    private CancellationTokenSource? _cancellationTokenSource;

    private int _maxMessageCount = 1;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="firstRender"></param>
    /// <returns></returns>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);

        if (firstRender)
        {
            _cancellationTokenSource = new();
            while (_cancellationTokenSource is { IsCancellationRequested: false })
            {
                try
                {

                    if (_currentItem != null)
                    {
                        var item = Rs42211v1Service.GetItemsByZldh(_currentItem.CSDH, _currentItem.XYID);
                        if (item != null)
                        {
                            var fhzall = item.FHZ;//带空格
                            var fhzall3 = item.FHZ!.Replace(" ", "");//去掉空格
                            var message = $"<div class=\"msg-send\"><span class=\"text-success\">{item.TIME}</span> </div><div class=\"msg-send\"><span class=\"text-success\">RS422接口： {item.RS422JK} </span> </div><div class=\"msg-send\"><span>指令名称： {item.ZLMC} </span>   <span>指令代号： {item.ZLDH}</span></div><div class=\"msg-send\"><span>返回数据： {fhzall} </span>   </div><div class=\"msg-send\"><span class=\"text-success\">按照RS422通讯解包帧： </span>   </div>";
                            var fhz2 = fhzall3.Substring(0, 2); ;

                            var fhzbin = "";

                            //按照Rs422 分组

                            var topdata = fhzall[0..11];
                            var len = fhzall[11..17];
                            var appid = fhzall[18..23];
                            var data = fhzall[23..120];
                            var jyh = fhzall[120..];
                            ////根据分组继续拆分

                            message += $"<div class=\"msg-send\">包主导头：{topdata}  </div>  <div class=\"msg-send\"> 包数据位长度：{len}</div> <div class=\"msg-send\"> 数据包标识：{appid}</div>   <div class=\"msg-send\">  数据位：{data} </div>   <div class=\"msg-send\"> 包校验和：{jyh} </div>";






                            //控制台显示
                            _logMessages = [ new ConsoleMessageItem()
                        {
                            Message = message,
                            IsHtml = true
                        }];



                            StateHasChanged();
                        }
                    }
                    await Task.Delay(1000, _cancellationTokenSource.Token);
                }
                catch (OperationCanceledException) { }
            }
        }
    }





    private static RenderFragment RenderItem(ConsoleMessageItem item) => builder =>
    {
        builder.OpenElement(0, "div");
        builder.AddContent(1, new MarkupString(item.Message!));
        builder.CloseElement();
    };

    private Task<bool> OnDeleteAsync(IEnumerable<Rs4223v2Entity> items)
    {
        var ret = Rs4223v2Service.DeleteAsync(items);
        return Task.FromResult(ret);
    }




    private Task<QueryData<Rs4223v2Entity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from RS422APIDX1V2");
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
        var items = Rs4223v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        Data = items.Items;

        _currentItem = items.Items.FirstOrDefault();
        _bitsStartItem = items.Items.FirstOrDefault();


        var ret = new QueryData<Rs4223v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }


    private async Task ExportExcelAsync(ITableExportContext<Rs4223v2Entity> context)
    {
        var sql = new Sql(" SELECT * from RS422APIDX1V2 ");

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

        var data = Rs4223v2Service.GetAll(sql);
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

            var ret = await ExcelExport.ExportExcelAsync(data, TableRs4223v2.Columns, $"RS422APIDX1V2-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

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
            await DownloadService.DownloadFromStreamAsync($"RS422APIDX1V2-{DateTime.Now:yyyyMMddHHmmss}.csv", stream);
            await ToastService.Information("文件下载", "下载成功");
            stream.Close();
        }
        else
        {
            await ToastService.Information("文件下载", "请先查询数据");
        }
    }
    private string FileName => $"RS422APIDX1V2-{DateTime.Now:yyyyMMddHHmmss}.xlsx";

    [Inject, NotNull]
    private DialogService? DialogService { get; set; }

    private async Task OnDebug()
    {
        await DialogService.Show(new DialogOption()
        {
            Title = "源码编译",
            ShowFooter = false,
            IsScrolling = true,
            Component = BootstrapDynamicComponent.CreateComponent<Rs4223v2Dialog>(new Dictionary<string, object?> {
                { nameof(Rs4223v2Dialog.OnDataAsync),  new Func<string, Task>(ProcessData) }
            })
        });
    }

    private Task ProcessData(string data)
    {
        return Task.CompletedTask;
    }
}
