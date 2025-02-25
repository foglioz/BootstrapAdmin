// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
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
public partial class Can1v3
{
    [Inject]
    [NotNull]
    private ICan1v3? Can1v3Service { get; set; }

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
    private DefaultGZService<Can1v3Entity>? GZService { get; set; }

    private ITableSearchModel CustomerSearchModel { get; set; } = new Can1v3SearchModel();

    private IEnumerable<Can1v3Entity>? Data { get; set; }

    [NotNull]
    private Table<Can1v3Entity>? TableCan1v3 { get; set; }

    [Inject]
    [NotNull]
    private ICan11v1? Can11v1Service { get; set; }
    [Inject]
    [NotNull]
    private IWebHostEnvironment? WebHost { get; set; }
    [Inject, NotNull]
    private WinBoxService? WinBoxService { get; set; }

    [Inject]
    [NotNull]
    private IJSRuntime? JSRuntime { get; set; }

    private JSModule? _utilityModule;

    private Can1v3Entity? _currentItem;

    private Can1v3Entity? _bitsStartItem;

    private string? GetIcon(Can1v3Entity row) => row.SFGZ ? "fa-solid fa-eye-slash" : "fa-solid fa-eye";

    private Color GetColor(Can1v3Entity row) => row.SFGZ ? Color.Secondary : Color.Primary;

    private string GetText(Can1v3Entity row) => row.SFGZ ? Localizer["忽略"] : Localizer["关注"];

    private Task UpdateView(Can1v3Entity row)
    {
        var gz = !row.SFGZ;
        var gzz = row.GCZ;
        Can1v3Service.UpdateGZById(row.ID, gz, gzz);
        return Task.CompletedTask;
    }

    private async Task ShowDetail(Can1v3Entity row)
    {
        // $"曲线查看器{row.ID} 参数代号：{row.CSDH} 参数名称：{row.CSMC} 转换关系：{row.state_info}"
        //await WinBoxService.Show<Can1v3v1>($"曲线查看器{row.ID} 参数代号：{row.CSDH} 参数名称：{row.CSMC} 转换关系：{row.state_info}", new Dictionary<string, object?>()

        await WinBoxService.Show<Can1v3v1>(Localizer["ShowDetailInfo1", row.ID, row.CSDH, row.CSMC!, row.state_info], new Dictionary<string, object?>()
        {
            { "Entity", row }
        },
        new WinBoxOption()
        {
            Top = "50px"
        });
    }

    private Task<bool> OnSaveAsync(Can1v3Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Can1v3Service.SaveAsync(itema);
        GZService.AddOrUpdate("CANAPIDQ3", FetchData);
        return Task.FromResult(ret);
    }

    private bool File1Clear { get; set; }

    private async Task OnClickImportButton(UploadFile file)
    {
        if (File1Clear)
        {

            Can1v3Service.Truncate();
        }
        else
        {

            Can1v3Service.Truncate();

        }

        var fileName = Path.Combine(WebHost.WebRootPath, $"upload\\CANAPIDQ3\\{DateTimeOffset.Now:yyyyMMdd}", $"CANAPIDQ3-{file.OriginFileName}");
        var ret = await file.SaveToFileAsync(fileName, file.Size);

        if (ret)
        {
            await ToastService.Success(Localizer["上传文件"], Localizer["文件保存成功"]);
            await ToastService.Success(Localizer["导入文件"], Localizer["开始导入文件 ..."]);
            await ImportFile(fileName);
        }
        else
        {
            await ToastService.Error(Localizer["上传文件"], Localizer["文件保存失败"]);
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
                bulkCopy.DestinationTableName = "CANAPIDQ3";
                bulkCopy.WriteToServer(dt);
            }
        }
    });


    private async Task ResetGcz(IEnumerable<Can1v3Entity> items) //重置参数
    {
        Can1v3Service.UpdateResetGcz();

        await ToastService.Information(Localizer["重置设置"], Localizer["工程值重置完成 原始值重置完成"]);
        return;
    }



    private async Task ResetGzzAll(IEnumerable<Can1v3Entity> items)
    {
        Can1v3Service.UpdateResetGzzAll();

        await ToastService.Information(Localizer["已经取消全部关注"], Localizer["参数值重置完成"]);
        return;
    }
    private async Task GzzAll(IEnumerable<Can1v3Entity> items)
    {
        Can1v3Service.UpdateGzzAll();

        await ToastService.Information(Localizer["已经关注全部数据"], Localizer["参数值锁定完成"]);
        return;
    }

    private async Task TestAlertAsync(IEnumerable<Can1v3Entity> items)
    {
        await ToastService.Show(new ToastOption()
        {
            Title = Localizer["异常报警"],
            //IsAutoHide = false,
            Category = ToastCategory.Error,
            PreventDuplicates = true,
            ChildContent = BootstrapDynamicComponent.CreateComponent<Audio>().Render()
        });
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        GZService.GetOrAdd("CANAPIDQ3", FetchData);
    }

    private List<Can1v3Entity> FetchData(string key)
    {
        var sql = new Sql("SELECT * from CANAPIDQ3");
        return Can1v3Service.GetAll(sql);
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
                        var item = Can11v1Service.GetItemsByZldh(_currentItem.CSDH, _currentItem.XYID);
                        if (item != null)
                        {
                            var fhzall = item.FHZ;//带空格
                            var fhzall3 = item.FHZ!.Replace(" ", "");
                            // var message = $"<div class=\"msg-send\"><span class=\"text-success\">{item.TIME}</span> </div><div class=\"msg-send\"><span class=\"text-success\">CAN接口： {item.CANJK} </span> </div><div class=\"msg-send\"><span>指令名称： {item.ZLMC} </span>   <span>指令代号： {item.ZLDH}</span></div><div class=\"msg-send\"><span>返回数据： {fhzall} </span>   </div><div class=\"msg-send\"><span>按照CAN通讯解包帧： </span>   </div>";
                            var message = "Default";
                            message = Localizer["ShowDetailInfo2", item.TIME, item.CANJK!, item.ZLMC!, item.ZLDH!, fhzall!];
                            var fhz2 = fhzall3.Substring(0, 2); ;

                            var fhzbin = "";

                            var dataString = Convert.ToString(Convert.ToInt16(fhzall3.Substring(0, 2)), 2);//测试取数据2进制
                            var dataString1 = Convert.ToInt32(dataString, 2);//测试2进制转换16进制

                            //按照can帧 分组
                            for (int i = 0; i < fhzall3.Length; i += 26)
                            {
                                var segs = fhzall3.Substring(i, 26);
                                var len = segs[0..2];
                                var id = segs[2..10];
                                var data = segs[10..];
                                //根据分组继续拆分

                                //data 提取所有数据位组合
                                fhzbin += data;

                                var fb = i / 26;//获取帧的序列个数
                                //message += $"<div class=\"msg-send\">第 {fb + 1} 帧  数据长度：{len}  CANID：{id}  数据位：{data}</div>";
                                message += Localizer["ShowDetailInfo3", fb + 1, len, id, data];
                            }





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

    private Task<bool> OnDeleteAsync(IEnumerable<Can1v3Entity> items)
    {
        var ret = Can1v3Service.DeleteAsync(items);
        GZService.AddOrUpdate("CANAPIDQ3", FetchData);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Can1v3Entity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANAPIDQ3");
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
        var items = Can1v3Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        Data = items.Items;

        _currentItem = items.Items.FirstOrDefault();
        _bitsStartItem = items.Items.FirstOrDefault();


        var ret = new QueryData<Can1v3Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }


    private async Task ExportExcelAsync(ITableExportContext<Can1v3Entity> context)
    {
        var sql = new Sql(" SELECT * from CANAPIDQ3 ");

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

        var data = Can1v3Service.GetAll(sql);
        if (data != null)
        {
            var exportTitle = Localizer["导出 Excel 操作"];
            var option = new ToastOption
            {
                Title = exportTitle,
                Category = ToastCategory.Information,
                Content = Localizer["正在导出 Excel 请稍等"]
            };
            await ToastService.Show(option);

            var ret = await ExcelExport.ExportExcelAsync(data, TableCan1v3.Columns, $"CANAPIDQ3-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

            option = new ToastOption
            {
                Title = exportTitle,
                Category = ret ? ToastCategory.Success : ToastCategory.Error,
                Content = ret ? Localizer["文件下载成功"] : Localizer["文件下载失败"]
            };
            await ToastService.Show(option);
        }
        else
        {
            await ToastService.Information(Localizer["文件下载"], Localizer["请先查询数据"]);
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
            await DownloadService.DownloadFromStreamAsync($"CANAPIDQ3-{DateTime.Now:yyyyMMddHHmmss}.csv", stream);
            await ToastService.Information("文件下载", "下载成功");
            stream.Close();
        }
        else
        {
            await ToastService.Information("文件下载", "请先查询数据");
        }
    }
    private string FileName => $"CANAPIDQ3-{DateTime.Now:yyyyMMddHHmmss}.xlsx";

}






