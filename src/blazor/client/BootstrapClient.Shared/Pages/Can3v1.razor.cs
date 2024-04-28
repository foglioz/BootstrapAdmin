// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;
using BootstrapClient.Web.Shared.Utils;
using PetaPoco;
using System.Collections.Concurrent;

namespace BootstrapClient.Web.Shared.Pages;
/// <summary>
/// 
/// </summary>
public partial class Can3v1
{
    [Inject]
    [NotNull]
    private ICan3v1? Can3v1Service { get; set; }

    [Inject]
    [NotNull]
    private ICanlanpz1? Canlanpz1 { get; set; }

    [Inject]
    [NotNull]
    private ICanService? CanService { get; set; }

    [Inject]
    [NotNull]
    private ICan11v1? Can11v1Service { get; set; }

    [Inject]
    [NotNull]
    private ToastService? ToastService { get; set; }

    [Inject]
    [NotNull]
    private DownloadService? DownloadService { get; set; }
    //private List<ConsoleMessageItem> Messages { get; } = new();

    [Inject]
    [NotNull]
    private ITableExport? ExcelExport { get; set; }

    [NotNull]
    private ITableSearchModel CustomerSearchModel { get; set; } = new Can3v1SearchModel();

    private IEnumerable<Can3v1Entity>? Data { get; set; }

    [NotNull]
    private Table<Can3v1Entity>? TableCan3v1 { get; set; }

    private List<Can3v1Entity> _items = new();

    private Can3v1Entity? _currentItem;

    private string? GetItemClassString(Can3v1Entity item) => CssBuilder.Default("can-item")
        .AddClass("active", _currentItem == item)
        .Build();

    private string? _value;

    private List<Canlanpz1Entity> _canLanConfigs = [];

    private IEnumerable<ConsoleMessageItem> _logMessages = [];


    private CancellationTokenSource? _cancellationTokenSource;

    private int _maxMessageCount = 50;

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
                        var items = Can11v1Service.GetItemsById(_currentItem.ID);
                        if (items != null)
                        {
                            items.Reverse();
                            _logMessages = items.Select(i => new ConsoleMessageItem()
                            {
                                Message = $"<div class=\"msg-send\"><span class=\"text-success\">{i.TIME} </span> : <span>CAN接口： {i.CANJK} <span> <span>指令名称： {i.ZLMC} <span>   <span>指令代号： {i.ZLDH}<span>  <span > {i.ZLZB} <span> <span class=\"text-success\"> {i.FHZ} <span></div>",
                                IsHtml = true
                            });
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

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        _items = Can3v1Service.GetAll(new Sql(" SELECT * from CANZLPZ "));
        _currentItem = _items.FirstOrDefault();

        _canLanConfigs.AddRange(Canlanpz1.GetAll());
    }
    private bool _canRunning;

    private async Task OnClickStartButton(Canlanpz1Entity item) //连接串口
    {
        await CanService.ConnectAsync(item);
        _canRunning = true;
    }

    private void OnClickStopButton(Canlanpz1Entity item)
    {
        CanService.Disconnect(item);
        _canRunning = false;
    }

    private Color GetColor(Canlanpz1Entity item)
    {
        var color = Color.None;
        var client = CanService.GetClient(item);
        if (client != null)
        {
            color = client.IsConnected ? Color.Success : Color.None;
        }
        return color;
    }

    private Color GetStatus(Can3v1Entity item)
    {
        return CanService.IsLoopSend(item) ? Color.Success : Color.Danger;
    }

    private void Package(Can3v1Entity item)
    {
        if (string.IsNullOrEmpty(_value))
        {
            OnClickCompound();
        }
        item.ZLZB ??= _value;
    }

    private async Task OnClickSend(Can3v1Entity item)
    {
        var ret = await CheckConnected();
        if (ret)
        {
            Package(item);
            if (!string.IsNullOrEmpty(item.ZLZB))
            {
                CanService.Send(item);
            }
            await ToastService.Success("单发指令", "指令已发送");
        }
    }

    private async Task OnClickLoopSend(Can3v1Entity item)
    {
        var ret = await CheckConnected();
        if (ret)
        {
            Package(item);
            if (!string.IsNullOrEmpty(item.ZLZB))
            {
                CanService.LoopSend(item);
            }
            await ToastService.Success("轮询指令", "指令轮询已开启");
        }
    }

    private async Task<bool> CheckConnected()
    {
        bool ret = CanService.IsConnected;
        if (!ret)
        {
            await ToastService.Information("CAN未连接", "请先创建连接 CAN接口 再运行");
        }
        return ret;
    }

    private void OnClickStopLoopSend(Can3v1Entity item)
    {
        CanService.StopLoopSend(item);
    }

    private void OnClickCompound()
    {
        if (_currentItem == null)
        {
            return;
        }

        var message = _currentItem.ZLCD + " 00 00 " + _currentItem.CANID + " " + _currentItem.ZLDM;

        if (!string.IsNullOrEmpty(_currentItem.ZLSJ))
        {
            message = $"{message} {_currentItem.ZLSJ}";
        }

        if (int.TryParse(_currentItem.ZLCD, out var length) && length < 8)
        {
            var padding = new List<string>();
            for (int i = 0; i < 8 - length; i++)
            {
                padding.Add("00");
            }
            message = $"{message} {string.Join(" ", padding)}";
        }

        List<string> stringarry2 = MessageHelper.SplitHexString(message.Replace(" ", ""), 4);

        int sum = 0;
        foreach (string arrayElement in stringarry2)
        {
            sum += Convert.ToInt32(arrayElement, 16);
        }
        sum = ~sum;
        sum &= 0xFFFF;
        string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
        List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
        //_value = "00 0E " + message + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper();
        _value = message + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper();
    }

    private void ActiveEntity(Can3v1Entity entity)
    {
        _currentItem = entity;
        _value = string.Empty;
    }

    private Task<bool> OnSaveAsync(Can3v1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Can3v1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Can3v1Entity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANZLPZ");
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
        var items = Can3v1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        Data = items.Items;

        var ret = new QueryData<Can3v1Entity>()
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


    private async Task ExportExcelAsync(ITableExportContext<Can3v1Entity> context)
    {
        var sql = new Sql(" SELECT * from CANZLPZ ");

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

        var data = Can3v1Service.GetAll(sql);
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

            var ret = await ExcelExport.ExportAsync(data, TableCan3v1.Columns, $"CANZLPZ-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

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
            await DownloadService.DownloadFromStreamAsync($"CANZLPZ-{DateTime.Now:yyyyMMddHHmmss}.csv", stream);
            await ToastService.Information("文件下载", "下载成功");
            stream.Close();
        }
        else
        {
            await ToastService.Information("文件下载", "请先查询数据");
        }
    }
    private string FileName => $"CANZLPZ-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
}






