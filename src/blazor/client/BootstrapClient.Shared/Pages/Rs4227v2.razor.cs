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
public partial class Rs4227v2
{
    [Inject]
    [NotNull]
    private IRs4227v2? Rs4227v2Service { get; set; }

    [Inject]
    [NotNull]
    private IRs422lanpz1? Rs422lanpz1 { get; set; }

    [Inject]
    [NotNull]
    private IRs422Service? Rs422Service { get; set; }

    [Inject]
    [NotNull]
    private IRs42211v1? Rs42211v1Service { get; set; }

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
    private ITableSearchModel CustomerSearchModel { get; set; } = new Rs4227v2SearchModel();

    private IEnumerable<Rs4227v2Entity>? Data { get; set; }

    [Inject]
    [NotNull]
    private IRs422da1? Rs422da1Service { get; set; }


    [NotNull]
    private Table<Rs422gddzcszr1v1Entity>? TableCangddzcszr1v1 { get; set; }

    [NotNull]
    private Table<Rs422gddzcszr2v1Entity>? TableCangddzcszr2v1 { get; set; }
    [Inject]
    [NotNull]
    private IRs422gddzcszr1v1? Rs422gddzcszr1v1Service { get; set; }

    [Inject]
    [NotNull]
    private IRs422gddzcszr2v1? Rs422gddzcszr2v1Service { get; set; }

    [NotNull]
    private Table<Rs422gddzcszrbt1v1Entity>? TableRs422gddzcszrbt1v1 { get; set; }


    [Inject]
    [NotNull]
    private IRs422gddzcszrbt1v1? Rs422gddzcszrbt1v1Service { get; set; }


    [NotNull]
    private Table<Rs4227v2Entity>? TableRs4227v2 { get; set; }

    private List<Rs4227v2Entity> _items = [];

    private Rs4227v2Entity? _currentItem;

    private string? GetItemClassString(Rs4227v2Entity item) => CssBuilder.Default("can-item")
        .AddClass("active", _currentItem == item)
        .Build();

    private string? _value;

    private List<SelectedItem> _rs422daItems = [];

    private int _selectedRs422daItem;


    private List<Rs422lanpz1Entity> _rs422LanConfigs = [];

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
                        var items = Rs42211v1Service.GetItemsById(_currentItem.ID);// _currentItem.ZLMC, _currentItem.XYBH
                        items.Reverse();
                        _logMessages = items.Select(i => new ConsoleMessageItem()
                        {
                            Message = $"<div class=\"msg-send\"><span class=\"text-success\">{i.TIME} </span> : <span>RS422接口： {i.RS422JK} <span> <span>指令名称： {i.ZLMC} <span>   <span>指令代号： {i.ZLDH}<span>  <span > {i.ZLZB} <span> <span class=\"text-success\"> {i.FHZ} <span></div>",
                            IsHtml = true
                        });
                        StateHasChanged();
                        await Task.Delay(1000, _cancellationTokenSource.Token);
                    }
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

        _items = Rs4227v2Service.GetAll(new Sql(" SELECT * from RS422GDDZCSZRCD "));
        _currentItem = _items.FirstOrDefault();
        //_zlsj = _currentItem?.ZLSJ;
        _rs422daItems.AddRange(Rs422da1Service.GetAll().Select(i => new SelectedItem(i.XYBH.ToString(), $"{i.XYMC}（{i.XYBH}-{i.DABH}）")));

        if (_rs422daItems.Any())
        {
            var v = _rs422daItems.First().Value;
            if (int.TryParse(v, out var d))
            {
                _selectedRs422daItem = d;
            }
        }

        _rs422LanConfigs.AddRange(Rs422lanpz1.GetAll());
    }


    private Task OnSelectedItemChanged(SelectedItem item)
    {
        StateHasChanged();
        return Task.CompletedTask;
    }



    private bool _rs422Running;

    private async Task OnClickStartButton(Rs422lanpz1Entity item) //连接串口
    {
        await Rs422Service.ConnectAsync(item);
        _rs422Running = true;
    }

    private void OnClickStopButton(Rs422lanpz1Entity item)
    {
        Rs422Service.Disconnect(item);
        _rs422Running = false;
    }

    private Color GetColor(Rs422lanpz1Entity item)
    {
        var color = Color.None;
        var client = Rs422Service.GetClient(item);
        if (client != null)
        {
            color = client.IsConnected ? Color.Success : Color.None;
        }
        return color;
    }



    private Task<QueryData<Rs422gddzcszrbt1v1Entity>> OnQueryAsyncbt1v1(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422gddzcszrbt1");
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
        var items = Rs422gddzcszrbt1v1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszrbt1v1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }







    private Task<QueryData<Rs422gddzcszr1v1Entity>> OnQueryAsync1v1(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR1V1");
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
        var items = Rs422gddzcszr1v1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr1v1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync1v1(Rs422gddzcszr1v1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr1v1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Rs422gddzcszr2v1Entity>> OnQueryAsync2v1(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR2V1");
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
        var items = Rs422gddzcszr2v1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr2v1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync2v1(Rs422gddzcszr2v1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr2v1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    //private Color GetStatus(Rs4227v2Entity item)
    //{
    //    return Rs422Service.IsLoopSend(item) ? Color.Success : Color.Danger;
    //}

    private void Package(Rs4227v2Entity item)
    {
        OnClickCompound();
        item.ZLZB ??= _value;
    }

    private async Task OnClickSend(Rs4227v2Entity item)
    {
        var ret = await CheckConnected();
        if (ret)
        {
            Package(item);

            //// 计数器加一
            //if (item.ZLLJCS <= 0xFFF)
            //{
            //    item.ZLLJCS += 1;
            //}
            //else
            //{
            //    item.ZLLJCS = 0;
            //}
            //Rs4227v2Service.UpdateCount(item.ID, item.ZLLJCS);

            //if (!string.IsNullOrEmpty(item.ZLZB))
            //{
            //    Rs422Service.Send(item);
            //}
            await ToastService.Success("单发指令", "指令已发送");
        }
    }

    private async Task OnClickLoopSend(Rs4227v2Entity item)
    {
        var ret = await CheckConnected();
        if (ret)
        {
            Package(item);
            if (!string.IsNullOrEmpty(item.ZLZB))
            {
                //Rs422Service.LoopSend(item);
            }
            await ToastService.Success("轮询指令", "指令轮询已开启");
        }
    }

    private string searchText = "";

    private void OnReset()
    {
        searchText = "";
        StateHasChanged();
    }

    private void OnSearch()
    {
        StateHasChanged();
    }

    private static string? GetMarkClassString(bool bookMark) => CssBuilder.Default("fa-star")
        .AddClass("fa-solid text-warning", bookMark)
        .AddClass("fa-regular", !bookMark)
        .Build();

    private List<Rs4227v2Entity> GetFilterItems(bool bookmark)
    {
        var items = _items.Where(i => i.XYID == _selectedRs422daItem && (i.ID.ToString().Contains(searchText, StringComparison.OrdinalIgnoreCase) || (i.ZLMC != null && i.ZLMC.Contains(searchText, StringComparison.OrdinalIgnoreCase))));

        if (bookmark)
        {
            items = items.Where(i => i.SFSC);
        }
        return items.ToList();
    }

    private async Task<bool> CheckConnected()
    {
        bool ret = Rs422Service.IsConnected;
        if (!ret)
        {
            await ToastService.Information("RS422未连接", "请先创建连 串口接口 再运行");
        }
        return ret;
    }

    private void OnClickStopLoopSend(Rs4227v2Entity item)
    {
        //Rs422Service.StopLoopSend(item);
    }

    private string _showValue = "";

    private Task UpdateLJ(bool v)
    {
        if (_currentItem == null)
        {
            return Task.CompletedTask;
        }

        //if (v)
        //{
        //    _currentItem.SFKQLJ = true;
        //}
        //else
        //{
        //    _currentItem.SFKQLJ = false;
        //}
        //Rs4227v2Service.UpdateLJ(_currentItem.ID, _currentItem.SFKQLJ);
        return Task.CompletedTask;
    }



    private void OnClickCompound()
    {
        if (_currentItem == null)
        {
            return;
        }

        ////获取数据库中每次发送的命令间隔ms 默认1000ms
        //int interval = _currentItem.Delay;
        ////获取命令长度
        //var messageLength = _currentItem.MessageLength;
        //var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(3, '0');
        //List<string> ljcssegs = MessageHelper.SplitHexString($"{_currentItem.ZLBBS}{ljcs}", 2);
        //ljcs = string.Join(" ", ljcssegs);
        ////获取指令数据
        //var message = _currentItem.BTBBSW + " " + _currentItem.BTGDZ + " " + ljcs + " " + _currentItem.BTZLCD + " " + _currentItem.ZLC;
        ////获取指令数据
        //var messagejs = _currentItem.BTGDZ + " " + ljcs + " " + _currentItem.BTZLCD + " " + _currentItem.ZLC;
        ////计算校验和累加
        //var total = messagejs.Split(' ').Skip(0).Sum(i => Convert.ToInt32(i, 16));
        ////计算校验和值取反
        //int result = ~total;
        ////计算校验和保留后4位                
        //string crc = result.ToString("X2").PadLeft(4, '0');
        //string k = crc.Substring(crc.Length - 4, 4);
        ////指令数据+校验和
        //var dataString = $"{message} {k[..2]} {k[2..]}";
        //message = $"{dataString}";






        //_value = message;
        if (!string.IsNullOrEmpty(_value))
        {

            _showValue = _value;
        }

    }

    private void OnToggleMark(Rs4227v2Entity entity)
    {
        entity.SFSC = !entity.SFSC;
        Rs4227v2Service.UpdateMark(entity.ID, entity.SFSC);
        StateHasChanged();
    }

    private void ActiveEntity(Rs4227v2Entity entity)
    {
        _currentItem = entity;
        _value = string.Empty;
        _showValue = string.Empty;
        //_zlsj = _currentItem.ZLSJ;
    }

    private Task<bool> OnSaveAsync(Rs4227v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs4227v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Rs4227v2Entity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from RS422GDDZCSZRCD");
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
        var items = Rs4227v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        Data = items.Items;

        var ret = new QueryData<Rs4227v2Entity>()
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


    private async Task ExportExcelAsync(ITableExportContext<Rs4227v2Entity> context)
    {
        var sql = new Sql(" SELECT * from RS422GDDZCSZRCD ");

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

        var data = Rs4227v2Service.GetAll(sql);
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

            var ret = await ExcelExport.ExportAsync(data, TableRs4227v2.Columns, $"RS422GDDZCSZRCD-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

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
            await DownloadService.DownloadFromStreamAsync($"RS422GDDZCSZRCD-{DateTime.Now:yyyyMMddHHmmss}.csv", stream);
            await ToastService.Information("文件下载", "下载成功");
            stream.Close();
        }
        else
        {
            await ToastService.Information("文件下载", "请先查询数据");
        }
    }
    private string FileName => $"RS422GDDZCSZRCD-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
}






