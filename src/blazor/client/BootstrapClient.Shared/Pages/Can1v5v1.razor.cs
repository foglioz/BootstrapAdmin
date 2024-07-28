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

namespace BootstrapClient.Web.Shared.Pages;
/// <summary>
/// 
/// </summary>
public partial class Can1v5v1
{
    [Inject]
    [NotNull]
    private ICan1v5v1? Can1v5v1Service { get; set; }


    [Inject]
    [NotNull]
    private ICanlog1v5? Canlog1v5Service { get; set; }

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
    private ITableSearchModel CustomerSearchModel { get; set; } = new Can1v5v1SearchModel();

    private IEnumerable<Can1v5v1Entity>? Data { get; set; }

    [NotNull]
    private Table<Can1v5v1Entity>? TableCan1v5v1 { get; set; }

    [Inject]
    [NotNull]
    private ICan11v1? Can11v1Service { get; set; }
    [Inject]
    [NotNull]
    private IWebHostEnvironment? WebHost { get; set; }


    private Can1v5v1Entity? _currentItem;

    private Can1v5v1Entity? _bitsStartItem;

    private string? GetIcon(Can1v5v1Entity row) => row.ID > 0 ? "fa-solid fa-eye" : "fa-solid fa-eye-slash";

    private Task UpdateView(Can1v5v1Entity row)
    {
        return Task.CompletedTask;
    }

    private Task ShowDetail(Can1v5v1Entity row)
    {
        return Task.CompletedTask;
    }

    private Task<bool> OnSaveAsync(Can1v5v1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Can1v5v1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private bool File1Clear { get; set; }

    private async Task OnClickImportButton(UploadFile file)
    {
        if (File1Clear)
        {

            Can1v5v1Service.Truncate();
        }
        else
        {

            Can1v5v1Service.Truncate();

        }
        // Server Side 使用
        // Web Assembly 模式下必须使用 webapi 方式去保存文件到服务器或者数据库中
        // 生成写入文件名称
        //var fileName = Path.Combine(WebHost.WebRootPath, $"upload\\PIDDYCGQ1\\{DateTimeOffset.Now:yyyyMMdd}", $"PIDDYCGQ1-{file.OriginFileName}");
        //var ret = await file.SaveToFileAsync(fileName, file.Size);
        var fileName = Path.Combine(WebHost.WebRootPath, $"upload\\CANAPIDQ5\\{DateTimeOffset.Now:yyyyMMdd}", $"CANAPIDQ5-{file.OriginFileName}");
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
            var connString = "Data Source=192.168.117.116;Initial Catalog=HZXLOGDATA;User ID=sa;Password=Xckj@2024";
            if (!string.IsNullOrEmpty(connString))
            {
                using var bulkCopy = new SqlBulkCopy(connString);
                bulkCopy.DestinationTableName = "CANAPIDQ5";
                bulkCopy.WriteToServer(dt);
            }
        }
    });











    //曲线表
    //private Task<ChartDataSource> OnInit1()
    //{
    //    var ds = new ChartDataSource();
    //    var sql = new Sql("SELECT max(Id) as ID ,max(DYYCMBZ1) as DYYCMBZ1, max(DYYCHCZ1) as DYYCHCZ1, max(TIME) as TIME, max(WDMIN )as WDMIN ,max(WDMAX )as WDMAX from CANAPIDQ5LOG where TIME > DateAdd(minute, -5, getdate()) group by format(TIME, 'yyyyMMddHHmmss')");
    //    var data = Canlog1v5Service.GetAll(sql);

    //    ds.Options.Title = "低压压传1表曲线图";
    //    ds.Options.X.Title = "采集时间区间";
    //    ds.Options.Y.Title = "压力值（Kpa）";
    //    ds.Options.ShowXScales = true;
    //    ds.Options.ShowYScales = true;
    //    ds.Labels = data.Select(i => i.TIME.ToString("mm:ss"));
    //    ds.Options.Colors = new Dictionary<string, string>
    //    {
    //        { "blue", "rgb(54, 162, 235)" },
    //        { "green", "rgb(71, 190, 125)" },
    //        { "red1", "rgb(217, 33, 78)" },
    //        { "red2", "rgb(217, 33, 78)" }
    //    };

    //    ds.Data.Add(new ChartDataset()
    //    {
    //        Label = "设点压力",
    //        Data = data.Select(i => (object)i.DYYCMBZ1),
    //        PointRadius = 1,
    //        BorderWidth = 1,
    //        ShowPointStyle = false
    //    });
    //    ds.Data.Add(new ChartDataset()
    //    {
    //        Label = "反馈压力",
    //        Data = data.Select(i => (object)i.DYYCHCZ1),
    //        PointRadius = 1,
    //        BorderWidth = 1,
    //        ShowPointStyle = false
    //    });
    //    ds.Data.Add(new ChartDataset()
    //    {
    //        Label = "上限",
    //        Data = data.Select(i => (object)(i.WDMAX)),
    //        PointRadius = 1,
    //        BorderWidth = 1,
    //        ShowPointStyle = false
    //    });
    //    ds.Data.Add(new ChartDataset()
    //    {
    //        Label = "下限",
    //        Data = data.Select(i => (object)(i.WDMIN)),
    //        PointRadius = 1,
    //        BorderWidth = 1,
    //        ShowPointStyle = false
    //    });
    //    return Task.FromResult(ds);

    //}






















    private async Task ResetGcz(IEnumerable<Can1v5v1Entity> items) //重置参数
    {
        Can1v5v1Service.UpdateResetGcz();

        await ToastService.Information("重置设置", $"工程值重置完成 原始值重置完成");
        return;
    }



    private async Task ResetGzzAll(IEnumerable<Can1v5v1Entity> items)
    {
        Can1v5v1Service.UpdateResetGzzAll();

        await ToastService.Information("已经取消全部关注", $"参数值重置完成");
        return;
    }
    private async Task GzzAll(IEnumerable<Can1v5v1Entity> items)
    {
        Can1v5v1Service.UpdateGzzAll();

        await ToastService.Information("已经关注全部数据", $"参数值锁定完成");
        return;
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
                            var message = $"<div class=\"msg-send\"><span class=\"text-success\">{item.TIME}</span> </div><div class=\"msg-send\"><span class=\"text-success\">CAN接口： {item.CANJK} </span> </div><div class=\"msg-send\"><span>指令名称： {item.ZLMC} </span>   <span>指令代号： {item.ZLDH}</span></div><div class=\"msg-send\"><span>返回数据： {fhzall} </span>   </div><div class=\"msg-send\"><span>按照CAN通讯解包帧： </span>   </div>";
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
                                message += $"<div class=\"msg-send\">第 {fb + 1} 帧  数据长度：{len}  CANID：{id}  数据位：{data}</div>";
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

    private Task<bool> OnDeleteAsync(IEnumerable<Can1v5v1Entity> items)
    {
        var ret = Can1v5v1Service.DeleteAsync(items);
        return Task.FromResult(ret);
    }




    private Task<QueryData<Can1v5v1Entity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANAPIDQ5");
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
        var items = Can1v5v1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        Data = items.Items;

        _currentItem = items.Items.FirstOrDefault();
        _bitsStartItem = items.Items.FirstOrDefault();


        var ret = new QueryData<Can1v5v1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }


    private async Task ExportExcelAsync(ITableExportContext<Can1v5v1Entity> context)
    {
        var sql = new Sql(" SELECT * from CANAPIDQ5 ");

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

        var data = Can1v5v1Service.GetAll(sql);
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

            var ret = await ExcelExport.ExportExcelAsync(data, TableCan1v5v1.Columns, $"CANAPIDQ5-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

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
            await DownloadService.DownloadFromStreamAsync($"CANAPIDQ5-{DateTime.Now:yyyyMMddHHmmss}.csv", stream);
            await ToastService.Information("文件下载", "下载成功");
            stream.Close();
        }
        else
        {
            await ToastService.Information("文件下载", "请先查询数据");
        }
    }
    private string FileName => $"CANAPIDQ5-{DateTime.Now:yyyyMMddHHmmss}.xlsx";

}






