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
public partial class Can9v9
{
    [Inject]
    [NotNull]
    private ICan9v9? Can9v9Service { get; set; }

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
    private ITableSearchModel CustomerSearchModel { get; set; } = new Can9v9SearchModel();

    private IEnumerable<Can9v9Entity>? Data { get; set; }

    [NotNull]
    private Table<Can9v9Entity>? TableCan9v9 { get; set; }
    [Inject]
    [NotNull]
    private ICan11v1? Can11v1Service { get; set; }

    private Can9v9Entity? _currentItem;

    private Can9v9Entity? _bitsStartItem;

    private Task<bool> OnSaveAsync(Can9v9Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Can9v9Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<bool> OnDeleteAsync(IEnumerable<Can9v9Entity> items)
    {
        var ret = Can9v9Service.DeleteAsync(items);
        return Task.FromResult(ret);
    }

    private IEnumerable<ConsoleMessageItem> _logMessages = [];

    private CancellationTokenSource? _cancellationTokenSource;

    private int _maxMessageCount = 1;

    private async Task ResetGcz(IEnumerable<Can9v9Entity> items)
    {
        Can9v9Service.UpdateResetGcz();

        await ToastService.Information("重置设置", $"工程值重置完成 原始值重置完成");
        return;
    }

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
                                message += $"<div class=\"msg-send\">第 {fb} 帧  数据长度：{len}  CANID：{id}  数据位：{data}</div>";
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

    private Task<QueryData<Can9v9Entity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANAPIDX3V9");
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
        var items = Can9v9Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        Data = items.Items;


        _currentItem = items.Items.FirstOrDefault();
        _bitsStartItem = items.Items.FirstOrDefault();

        var ret = new QueryData<Can9v9Entity>()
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


    private async Task ExportExcelAsync(ITableExportContext<Can9v9Entity> context)
    {
        var sql = new Sql(" SELECT * from CANAPIDX3V9 ");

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

        var data = Can9v9Service.GetAll(sql);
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

            var ret = await ExcelExport.ExportAsync(data, TableCan9v9.Columns, $"CANAPIDX3V9-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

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
            await DownloadService.DownloadFromStreamAsync($"CANAPIDX3V9-{DateTime.Now:yyyyMMddHHmmss}.csv", stream);
            await ToastService.Information("文件下载", "下载成功");
            stream.Close();
        }
        else
        {
            await ToastService.Information("文件下载", "请先查询数据");
        }
    }
    private string FileName => $"CANAPIDX3V9-{DateTime.Now:yyyyMMddHHmmss}.xlsx";

}






