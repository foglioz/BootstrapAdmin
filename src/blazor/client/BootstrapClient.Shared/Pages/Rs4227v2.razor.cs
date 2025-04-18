// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;
using BootstrapClient.Web.Shared.Utils;
using PetaPoco;
using System.Collections.Concurrent;
using System.Text;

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
    [NotNull]
    private Table<Rs422gddzcszr1v3Entity>? TableCangddzcszr1v3 { get; set; }

    [NotNull]
    private Table<Rs422gddzcszr2v3Entity>? TableCangddzcszr2v3 { get; set; }

    [NotNull]
    private Table<Rs422gddzcszr1v2Entity>? TableCangddzcszr1v2 { get; set; }

    [NotNull]
    private Table<Rs422gddzcszr2v2Entity>? TableCangddzcszr2v2 { get; set; }
    [NotNull]
    private Table<Rs422gddzcszr3v2Entity>? TableCangddzcszr3v2 { get; set; }
    [NotNull]
    private Table<Rs422gddzcszr3v3Entity>? TableCangddzcszr3v3 { get; set; }


    [NotNull]
    private Table<Rs422gddzcszr4v2Entity>? TableCangddzcszr4v2 { get; set; }

    [NotNull]
    private Table<Rs422gddzcszr5v2Entity>? TableCangddzcszr5v2 { get; set; }

    [NotNull]
    private Table<Rs422gddzcszr6v2Entity>? TableCangddzcszr6v2 { get; set; }
    [NotNull]
    private Table<Rs422gddzcszr7v2Entity>? TableCangddzcszr7v2 { get; set; }

    [NotNull]
    private Table<Rs422gddzcszr8v2Entity>? TableCangddzcszr8v2 { get; set; }

    [NotNull]
    private Table<Rs422gddzcszr9v2Entity>? TableCangddzcszr9v2 { get; set; }

    [NotNull]
    private Table<Rs422gddzcszr10v2Entity>? TableCangddzcszr10v2 { get; set; }

    //协议4

    [NotNull]
    private Table<Rs422gddzcszr1v4Entity>? TableCangddzcszr1v4 { get; set; }
    [Inject]
    [NotNull]
    private IRs422gddzcszr1v4? Rs422gddzcszr1v4Service { get; set; }

    [NotNull]
    private Table<Rs422gddzcszr2v4Entity>? TableCangddzcszr2v4 { get; set; }
    [Inject]
    [NotNull]
    private IRs422gddzcszr2v4? Rs422gddzcszr2v4Service { get; set; }
    [Inject]
    [NotNull]
    private IRs422gddzcszr3v3? Rs422gddzcszr3v3Service { get; set; }

    [NotNull]
    private Table<Rs422gddzcszr3v4Entity>? TableCangddzcszr3v4 { get; set; }
    [Inject]
    [NotNull]
    private IRs422gddzcszr3v4? Rs422gddzcszr3v4Service { get; set; }

    [NotNull]
    private Table<Rs422gddzcszr4v4Entity>? TableCangddzcszr4v4 { get; set; }
    [Inject]
    [NotNull]
    private IRs422gddzcszr4v4? Rs422gddzcszr4v4Service { get; set; }

    [NotNull]
    private Table<Rs422gddzcszr5v4Entity>? TableCangddzcszr5v4 { get; set; }
    [Inject]
    [NotNull]
    private IRs422gddzcszr5v4? Rs422gddzcszr5v4Service { get; set; }

    [NotNull]
    private Table<Rs422gddzcszr6v4Entity>? TableCangddzcszr6v4 { get; set; }
    [Inject]
    [NotNull]
    private IRs422gddzcszr6v4? Rs422gddzcszr6v4Service { get; set; }

    [NotNull]
    private Table<Rs422gddzcszr7v4Entity>? TableCangddzcszr7v4 { get; set; }
    [Inject]
    [NotNull]
    private IRs422gddzcszr7v4? Rs422gddzcszr7v4Service { get; set; }

    [NotNull]
    private Table<Rs422gddzcszr8v4Entity>? TableCangddzcszr8v4 { get; set; }
    [Inject]
    [NotNull]
    private IRs422gddzcszr8v4? Rs422gddzcszr8v4Service { get; set; }

    [NotNull]
    private Table<Rs422gddzcszr9v4Entity>? TableCangddzcszr9v4 { get; set; }
    [Inject]
    [NotNull]
    private IRs422gddzcszr9v4? Rs422gddzcszr9v4Service { get; set; }






    [Inject]
    [NotNull]
    private IRs422gddzcszr1v1? Rs422gddzcszr1v1Service { get; set; }

    [Inject]
    [NotNull]
    private IRs422gddzcszr2v1? Rs422gddzcszr2v1Service { get; set; }

    [Inject]
    [NotNull]
    private IRs422gddzcszr1v3? Rs422gddzcszr1v3Service { get; set; }

    [Inject]
    [NotNull]
    private IRs422gddzcszr2v3? Rs422gddzcszr2v3Service { get; set; }


    [Inject]
    [NotNull]
    private IRs422gddzcszr1v2? Rs422gddzcszr1v2Service { get; set; }

    [Inject]
    [NotNull]
    private IRs422gddzcszr2v2? Rs422gddzcszr2v2Service { get; set; }

    [Inject]
    [NotNull]
    private IRs422gddzcszr3v2? Rs422gddzcszr3v2Service { get; set; }

    [Inject]
    [NotNull]
    private IRs422gddzcszr4v2? Rs422gddzcszr4v2Service { get; set; }


    [Inject]
    [NotNull]
    private IRs422gddzcszr5v2? Rs422gddzcszr5v2Service { get; set; }

    [Inject]
    [NotNull]
    private IRs422gddzcszr6v2? Rs422gddzcszr6v2Service { get; set; }


    [Inject]
    [NotNull]
    private IRs422gddzcszr7v2? Rs422gddzcszr7v2Service { get; set; }

    [Inject]
    [NotNull]
    private IRs422gddzcszr8v2? Rs422gddzcszr8v2Service { get; set; }

    [Inject]
    [NotNull]
    private IRs422gddzcszr9v2? Rs422gddzcszr9v2Service { get; set; }

    [Inject]
    [NotNull]
    private IRs422gddzcszr10v2? Rs422gddzcszr10v2Service { get; set; }













    [NotNull]
    private Table<Rs422gddzcszrbt1v1Entity>? TableRs422gddzcszrbt1v1 { get; set; }

    [NotNull]
    private Table<Rs422gddzcszrbt1v2Entity>? TableRs422gddzcszrbt1v2 { get; set; }

    [NotNull]
    private Table<Rs422gddzcszrbt1v3Entity>? TableRs422gddzcszrbt1v3 { get; set; }
    [NotNull]
    private Table<Rs422gddzcszrbt1v4Entity>? TableRs422gddzcszrbt1v4 { get; set; }


    [Inject]
    [NotNull]
    private IRs422gddzcszrbt1v1? Rs422gddzcszrbt1v1Service { get; set; }
    [Inject]
    [NotNull]
    private IRs422gddzcszrbt1v2? Rs422gddzcszrbt1v2Service { get; set; }

    [Inject]
    [NotNull]
    private IRs422gddzcszrbt1v3? Rs422gddzcszrbt1v3Service { get; set; }

    [Inject]
    [NotNull]
    private IRs422gddzcszrbt1v4? Rs422gddzcszrbt1v4Service { get; set; }

    [Inject]
    [NotNull]
    private IRs422lanpz1? Rs422lanpz1Service { get; set; }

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


    private List<SelectedItem> _rs422packItems = [];

    private SelectedItem _selectedRs422packItem;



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
                        var items = Rs42211v1Service.GetItemsById(_currentItem.ID, _currentItem.ZLMC, _currentItem.XYBH);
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
        //var items = Rs422da1Service.GetAll().Select(i => new SelectedItem(i.XYBH.ToString(), $"{i.XYMC}（{i.XYBH}-{i.DABH}）"));

        //if (items.Any())
        //{
        //    _rs422daItems.AddRange(items);
        //    //_selectedRs422daItem = items.First();
        //}
        //_rs422daItems.AddRange(Rs422da1Service.GetAll().Select(i => new SelectedItem(i.XYBH.ToString(), $"{i.XYMC}（{i.XYBH}-{i.DABH}-{i.XYMS}）")));


        //if (_rs422daItems.Any())
        //{
        //    var v = _rs422daItems.First().Value;
        //    if (int.TryParse(v, out var d))
        //    {
        //        _selectedRs422daItem = d;
        //    }
        //}

        var items = Rs422da1Service.GetAllYX(new Sql(" SELECT *  FROM Rs422da  where XYYXX=1")).Select(i => new SelectedItem(i.XYBH.ToString(), $"{i.XYMC}（{i.XYBH}-{i.DABH}-{i.XYMS}）"));

        if (items.Any())
        {
            _rs422daItems.AddRange(items);
            //_selectedRs422daItem = items.First();
        }


        var groups = Rs422lanpz1Service.GetAll().Select(i => new SelectedItem(i.RS422PFZ.ToString(), $"{i.RS422IP}")).DistinctBy(i => i.Value);

        if (groups.Any())
        {
            _rs422packItems.AddRange(groups);//获取Rs422分组
            _selectedRs422packItem = groups.First();
        }

        _rs422LanConfigs.AddRange(Rs422lanpz1.GetAll());
    }


    private Task OnSelectedItemChanged(SelectedItem item)
    {
        //_selectedRs422daItem = item;
        StateHasChanged();
        return Task.CompletedTask;
    }


    private Task OnGroupSelectedItemChanged(SelectedItem item)
    {
        _selectedRs422packItem = item;
        StateHasChanged();
        return Task.CompletedTask;
    }



    private bool _rs422Running;

    private async Task OnClickStartButton(Rs422lanpz1Entity item) //连接串口
    {
        await Rs422Service.ConnectAsync(item, _selectedRs422daItem.ToString(), _currentItem?.FHSJ ?? "0");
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
    private Task<QueryData<Rs422gddzcszrbt1v2Entity>> OnQueryAsyncbt1v2(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422gddzcszrbt2");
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
        var items = Rs422gddzcszrbt1v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszrbt1v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<QueryData<Rs422gddzcszrbt1v3Entity>> OnQueryAsyncbt1v3(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422gddzcszrbt3");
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
        var items = Rs422gddzcszrbt1v3Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszrbt1v3Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<QueryData<Rs422gddzcszrbt1v4Entity>> OnQueryAsyncbt1v4(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422gddzcszrbt4");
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
        var items = Rs422gddzcszrbt1v4Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszrbt1v4Entity>()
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
    private Task<QueryData<Rs422gddzcszr1v3Entity>> OnQueryAsync1v3(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR1V3");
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
        var items = Rs422gddzcszr1v3Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr1v3Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync1v3(Rs422gddzcszr1v3Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr1v3Service.SaveAsync(itema);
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

    private Task<QueryData<Rs422gddzcszr2v3Entity>> OnQueryAsync2v3(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR2V3");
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
        var items = Rs422gddzcszr2v3Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr2v3Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync2v3(Rs422gddzcszr2v3Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr2v3Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }




    private Task<QueryData<Rs422gddzcszr1v2Entity>> OnQueryAsync1v2(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR1V2");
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
        var items = Rs422gddzcszr1v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr1v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync1v2(Rs422gddzcszr1v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr1v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Rs422gddzcszr2v2Entity>> OnQueryAsync2v2(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR2V2");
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
        var items = Rs422gddzcszr2v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr2v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync2v2(Rs422gddzcszr2v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr2v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Rs422gddzcszr3v2Entity>> OnQueryAsync3v2(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR3V2");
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
        var items = Rs422gddzcszr3v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr3v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync3v2(Rs422gddzcszr3v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr3v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Rs422gddzcszr3v3Entity>> OnQueryAsync3v3(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR3V3");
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
        var items = Rs422gddzcszr3v3Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr3v3Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync3v3(Rs422gddzcszr3v3Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr3v3Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Rs422gddzcszr4v2Entity>> OnQueryAsync4v2(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR4V2");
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
        var items = Rs422gddzcszr4v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr4v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync4v2(Rs422gddzcszr4v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr4v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Rs422gddzcszr5v2Entity>> OnQueryAsync5v2(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR5V2");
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
        var items = Rs422gddzcszr5v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr5v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync5v2(Rs422gddzcszr5v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr5v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Rs422gddzcszr6v2Entity>> OnQueryAsync6v2(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR6V2");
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
        var items = Rs422gddzcszr6v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr6v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync6v2(Rs422gddzcszr6v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr6v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Rs422gddzcszr7v2Entity>> OnQueryAsync7v2(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR7V2");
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
        var items = Rs422gddzcszr7v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr7v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync7v2(Rs422gddzcszr7v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr7v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Rs422gddzcszr8v2Entity>> OnQueryAsync8v2(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR8V2");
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
        var items = Rs422gddzcszr8v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr8v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync8v2(Rs422gddzcszr8v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr8v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Rs422gddzcszr9v2Entity>> OnQueryAsync9v2(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR9V2");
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
        var items = Rs422gddzcszr9v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr9v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync9v2(Rs422gddzcszr9v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr9v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Rs422gddzcszr10v2Entity>> OnQueryAsync10v2(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR10V2");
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
        var items = Rs422gddzcszr10v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr10v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync10v2(Rs422gddzcszr10v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr10v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Rs422gddzcszr1v4Entity>> OnQueryAsync1v4(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR1V4");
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
        var items = Rs422gddzcszr1v4Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr1v4Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync1v4(Rs422gddzcszr1v4Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr1v4Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Rs422gddzcszr2v4Entity>> OnQueryAsync2v4(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR2V4");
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
        var items = Rs422gddzcszr2v4Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr2v4Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync2v4(Rs422gddzcszr2v4Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr2v4Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Rs422gddzcszr3v4Entity>> OnQueryAsync3v4(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR3V4");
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
        var items = Rs422gddzcszr3v4Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr3v4Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync3v4(Rs422gddzcszr3v4Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr3v4Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Rs422gddzcszr4v4Entity>> OnQueryAsync4v4(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR4V4");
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
        var items = Rs422gddzcszr4v4Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr4v4Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync4v4(Rs422gddzcszr4v4Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr4v4Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Rs422gddzcszr5v4Entity>> OnQueryAsync5v4(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR5V4");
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
        var items = Rs422gddzcszr5v4Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr5v4Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync5v4(Rs422gddzcszr5v4Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr5v4Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Rs422gddzcszr6v4Entity>> OnQueryAsync6v4(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR6V4");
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
        var items = Rs422gddzcszr6v4Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr6v4Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync6v4(Rs422gddzcszr6v4Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr6v4Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Rs422gddzcszr7v4Entity>> OnQueryAsync7v4(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR7V4");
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
        var items = Rs422gddzcszr7v4Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr7v4Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync7v4(Rs422gddzcszr7v4Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr7v4Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Rs422gddzcszr8v4Entity>> OnQueryAsync8v4(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR8V4");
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
        var items = Rs422gddzcszr8v4Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr8v4Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync8v4(Rs422gddzcszr8v4Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr8v4Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Rs422gddzcszr9v4Entity>> OnQueryAsync9v4(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Rs422GDDZCSZR9V4");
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
        var items = Rs422gddzcszr9v4Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Rs422gddzcszr9v4Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync9v4(Rs422gddzcszr9v4Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Rs422gddzcszr9v4Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }



    //private Color GetStatus(Rs4227v2Entity item)
    //{
    //    return Rs422Service.IsLoopSend(item) ? Color.Success : Color.Danger;
    //}

    private void Package(Rs4227v2Entity item)
    {
        OnClickCompound();
        item.ZLZB = _value;
    }

    private async Task OnClickSend(Rs4227v2Entity item)
    {
        var ret = await CheckConnected();
        if (ret)
        {
            Package(item);

            // 计数器加一
            if (item.ZLLJCS <= 0xFFF)
            {
                item.ZLLJCS += 1;
            }
            else
            {
                item.ZLLJCS = 0;
            }
            Rs4227v2Service.UpdateCount(item.ID, item.ZLLJCS);

            if (!string.IsNullOrEmpty(item.ZLZB))
            {
                Rs422Service.Send(item);
            }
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
    private void OnClickClean() => Rs422Service.Clear();

    private void OnResetTimeout() => Rs422Service.ResetTimeout();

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

        Data = null;

        if (_selectedRs422daItem == 1 && _currentItem.ID == 1)
        {

            var data = Rs422gddzcszr1v1Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR1V1]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//高字节在前
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v1Service.GetAll(new Sql("select * from RS422GDDZCSZRBT1")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2 - 1).ToString("X2").PadLeft(4, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{cd}", 2);//计算指令循环次数
            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                var data2 = $"{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                sum1 = ~sum1;
                sum1 &= 0xFFFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }

        else if (_selectedRs422daItem == 1 && _currentItem.ID == 2)
        {

            var data = Rs422gddzcszr2v1Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR2V1]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//高字节在前
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v1Service.GetAll(new Sql("select * from RS422GDDZCSZRBT1")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2 - 1).ToString("X2").PadLeft(4, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{cd}", 2);//计算指令循环次数
            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                var data2 = $"{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                sum1 = ~sum1;
                sum1 &= 0xFFFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }

        else if (_selectedRs422daItem == 3 && _currentItem.ID == 5)
        {

            var data = Rs422gddzcszr1v3Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR1V3]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//高字节在前
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v3Service.GetAll(new Sql("select * from RS422GDDZCSZRBT3")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2 - 1).ToString("X2").PadLeft(4, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{cd}", 2);//计算指令循环次数
            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                var data2 = $"{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                sum1 = ~sum1;
                sum1 &= 0xFFFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }
        else if (_selectedRs422daItem == 3 && _currentItem.ID == 6)
        {

            var data = Rs422gddzcszr2v3Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR2V3]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//高字节在前
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v3Service.GetAll(new Sql("select * from RS422GDDZCSZRBT3")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2 - 1).ToString("X2").PadLeft(4, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{cd}", 2);//计算指令循环次数
            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                var data2 = $"{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                sum1 = ~sum1;
                sum1 &= 0xFFFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }
        else if (_selectedRs422daItem == 3 && _currentItem.ID == 24)
        {

            var data = Rs422gddzcszr3v3Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR3V3]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//高字节在前
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v3Service.GetAll(new Sql("select * from RS422GDDZCSZRBT3")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2 - 1).ToString("X2").PadLeft(4, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{cd}", 2);//计算指令循环次数
            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                var data2 = $"{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                sum1 = ~sum1;
                sum1 &= 0xFFFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }

        else if (_selectedRs422daItem == 2 && _currentItem.ID == 3)
        {

            var data = Rs422gddzcszr1v2Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR1V2]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//高字节在前
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v2Service.GetAll(new Sql("select * from RS422GDDZCSZRBT2")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2).ToString("X2").PadLeft(3, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{header.JSBS}{cd}", 2);//计算指令循环次数


            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{cd}{header.ID3}{header.ID4}{builder}";
                var data2 = $"{cd}{header.ID3}{header.ID4}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                //sum1 = ~sum1;
                sum1 &= 0xFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(2, '0');
                //List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + stringsum;


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }
        else if (_selectedRs422daItem == 2 && _currentItem.ID == 4)
        {

            var data = Rs422gddzcszr2v2Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR2V2]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//高字节在前
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v2Service.GetAll(new Sql("select * from RS422GDDZCSZRBT2")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2).ToString("X2").PadLeft(3, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{header.JSBS}{cd}", 2);//计算指令循环次数


            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{cd}{header.ID3}{header.ID4}{builder}";
                var data2 = $"{cd}{header.ID3}{header.ID4}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                //sum1 = ~sum1;
                sum1 &= 0xFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(2, '0');
                //List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + stringsum;


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }
        else if (_selectedRs422daItem == 2 && _currentItem.ID == 7)
        {

            var data = Rs422gddzcszr3v2Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR3V2]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//高字节在前
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v2Service.GetAll(new Sql("select * from RS422GDDZCSZRBT2")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2).ToString("X2").PadLeft(3, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{header.JSBS}{cd}", 2);//计算指令循环次数


            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{cd}{header.ID3}{header.ID4}{builder}";
                var data2 = $"{cd}{header.ID3}{header.ID4}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                //sum1 = ~sum1;
                sum1 &= 0xFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(2, '0');
                //List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + stringsum;


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }
        else if (_selectedRs422daItem == 2 && _currentItem.ID == 8)
        {

            var data = Rs422gddzcszr4v2Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR4V2]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//高字节在前
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v2Service.GetAll(new Sql("select * from RS422GDDZCSZRBT2")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2).ToString("X2").PadLeft(3, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{header.JSBS}{cd}", 2);//计算指令循环次数


            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{cd}{header.ID3}{header.ID4}{builder}";
                var data2 = $"{cd}{header.ID3}{header.ID4}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                //sum1 = ~sum1;
                sum1 &= 0xFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(2, '0');
                //List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + stringsum;


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }
        else if (_selectedRs422daItem == 2 && _currentItem.ID == 9)
        {

            var data = Rs422gddzcszr5v2Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR5V2]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//高字节在前
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v2Service.GetAll(new Sql("select * from RS422GDDZCSZRBT2")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2).ToString("X2").PadLeft(3, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{header.JSBS}{cd}", 2);//计算指令循环次数


            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{cd}{header.ID3}{header.ID4}{builder}";
                var data2 = $"{cd}{header.ID3}{header.ID4}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                //sum1 = ~sum1;
                sum1 &= 0xFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(2, '0');
                //List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + stringsum;


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }
        else if (_selectedRs422daItem == 2 && _currentItem.ID == 10)
        {

            var data = Rs422gddzcszr6v2Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR6V2]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//高字节在前
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v2Service.GetAll(new Sql("select * from RS422GDDZCSZRBT2")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2).ToString("X2").PadLeft(3, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{header.JSBS}{cd}", 2);//计算指令循环次数


            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{cd}{header.ID3}{header.ID4}{builder}";
                var data2 = $"{cd}{header.ID3}{header.ID4}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                //sum1 = ~sum1;
                sum1 &= 0xFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(2, '0');
                //List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + stringsum;


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }
        else if (_selectedRs422daItem == 2 && _currentItem.ID == 11)
        {

            var data = Rs422gddzcszr7v2Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR7V2]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//高字节在前
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v2Service.GetAll(new Sql("select * from RS422GDDZCSZRBT2")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2).ToString("X2").PadLeft(3, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{header.JSBS}{cd}", 2);//计算指令循环次数


            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{cd}{header.ID3}{header.ID4}{builder}";
                var data2 = $"{cd}{header.ID3}{header.ID4}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                //sum1 = ~sum1;
                sum1 &= 0xFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(2, '0');
                //List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + stringsum;


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }
        else if (_selectedRs422daItem == 2 && _currentItem.ID == 12)
        {

            var data = Rs422gddzcszr8v2Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR8V2]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//高字节在前
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v2Service.GetAll(new Sql("select * from RS422GDDZCSZRBT2")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2).ToString("X2").PadLeft(3, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{header.JSBS}{cd}", 2);//计算指令循环次数


            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{cd}{header.ID3}{header.ID4}{builder}";
                var data2 = $"{cd}{header.ID3}{header.ID4}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                //sum1 = ~sum1;
                sum1 &= 0xFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(2, '0');
                //List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + stringsum;


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }
        else if (_selectedRs422daItem == 2 && _currentItem.ID == 13)
        {

            var data = Rs422gddzcszr9v2Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR9V2]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//高字节在前
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v2Service.GetAll(new Sql("select * from RS422GDDZCSZRBT2")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2).ToString("X2").PadLeft(3, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{header.JSBS}{cd}", 2);//计算指令循环次数


            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{cd}{header.ID3}{header.ID4}{builder}";
                var data2 = $"{cd}{header.ID3}{header.ID4}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                //sum1 = ~sum1;
                sum1 &= 0xFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(2, '0');
                //List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + stringsum;


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }
        else if (_selectedRs422daItem == 2 && _currentItem.ID == 14)
        {

            var data = Rs422gddzcszr10v2Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR10V2]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//float 高字节在前
                }
                else if (d.ZLFL == 1)
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();//uint32
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt16(d.ZLCS)).Reverse().ToArray();//uint16 
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v2Service.GetAll(new Sql("select * from RS422GDDZCSZRBT2")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 2 + 2).ToString("X2").PadLeft(3, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{header.JSBS}{cd}", 2);//计算指令循环次数


            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{cd}{header.ID3}{header.ID4}{builder}";
                var data2 = $"{cd}{header.ID3}{header.ID4}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                //sum1 = ~sum1;
                sum1 &= 0xFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(2, '0');
                //List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + stringsum;


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }
        else if (_selectedRs422daItem == 4 && _currentItem.ID == 15)
        {

            var data = Rs422gddzcszr1v4Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR1V4]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//float 高字节在前
                }
                else if (d.ZLFL == 1)
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();//uint32
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt16(d.ZLCS)).Reverse().ToArray();//uint16 
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v4Service.GetAll(new Sql("select * from RS422GDDZCSZRBT4")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2 - 1).ToString("X2").PadLeft(4, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{cd}", 2);//计算指令循环次数
            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                var data2 = $"{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                sum1 = ~sum1;
                sum1 &= 0xFFFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }
        else if (_selectedRs422daItem == 4 && _currentItem.ID == 16)
        {

            var data = Rs422gddzcszr2v4Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR2V4]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//float 高字节在前
                }
                else if (d.ZLFL == 1)
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();//uint32
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt16(d.ZLCS)).Reverse().ToArray();//uint16 
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v4Service.GetAll(new Sql("select * from RS422GDDZCSZRBT4")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2 - 1).ToString("X2").PadLeft(4, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{cd}", 2);//计算指令循环次数
            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                var data2 = $"{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                sum1 = ~sum1;
                sum1 &= 0xFFFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }
        else if (_selectedRs422daItem == 4 && _currentItem.ID == 17)
        {

            var data = Rs422gddzcszr3v4Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR3V4]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//float 高字节在前
                }
                else if (d.ZLFL == 1)
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();//uint32
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt16(d.ZLCS)).Reverse().ToArray();//uint16 
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v4Service.GetAll(new Sql("select * from RS422GDDZCSZRBT4")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2 - 1).ToString("X2").PadLeft(4, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{cd}", 2);//计算指令循环次数
            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                var data2 = $"{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                sum1 = ~sum1;
                sum1 &= 0xFFFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }
        else if (_selectedRs422daItem == 4 && _currentItem.ID == 18)
        {

            var data = Rs422gddzcszr4v4Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR4V4]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//float 高字节在前
                }
                else if (d.ZLFL == 1)
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();//uint32
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt16(d.ZLCS)).Reverse().ToArray();//uint16 
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v4Service.GetAll(new Sql("select * from RS422GDDZCSZRBT4")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2 - 1).ToString("X2").PadLeft(4, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{cd}", 2);//计算指令循环次数
            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                var data2 = $"{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                sum1 = ~sum1;
                sum1 &= 0xFFFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }
        else if (_selectedRs422daItem == 4 && _currentItem.ID == 19)
        {

            var data = Rs422gddzcszr5v4Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR5V4]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//float 高字节在前
                }
                else if (d.ZLFL == 1)
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();//uint32
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt16(d.ZLCS)).Reverse().ToArray();//uint16 
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v4Service.GetAll(new Sql("select * from RS422GDDZCSZRBT4")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2 - 1).ToString("X2").PadLeft(4, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{cd}", 2);//计算指令循环次数
            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                var data2 = $"{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                sum1 = ~sum1;
                sum1 &= 0xFFFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }
        else if (_selectedRs422daItem == 4 && _currentItem.ID == 20)
        {

            var data = Rs422gddzcszr6v4Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR6V4]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//float 高字节在前
                }
                else if (d.ZLFL == 1)
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();//uint32
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt16(d.ZLCS)).Reverse().ToArray();//uint16 
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v4Service.GetAll(new Sql("select * from RS422GDDZCSZRBT4")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2 - 1).ToString("X2").PadLeft(4, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{cd}", 2);//计算指令循环次数
            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                var data2 = $"{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                sum1 = ~sum1;
                sum1 &= 0xFFFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }
        else if (_selectedRs422daItem == 4 && _currentItem.ID == 21)
        {

            var data = Rs422gddzcszr7v4Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR7V4]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//float 高字节在前
                }
                else if (d.ZLFL == 1)
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();//uint32
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt16(d.ZLCS)).Reverse().ToArray();//uint16 
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v4Service.GetAll(new Sql("select * from RS422GDDZCSZRBT4")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2 - 1).ToString("X2").PadLeft(4, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{cd}", 2);//计算指令循环次数
            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                var data2 = $"{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                sum1 = ~sum1;
                sum1 &= 0xFFFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }
        else if (_selectedRs422daItem == 4 && _currentItem.ID == 22)
        {

            var data = Rs422gddzcszr8v4Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR8V4]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//float 高字节在前
                }
                else if (d.ZLFL == 1)
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();//uint32
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt16(d.ZLCS)).Reverse().ToArray();//uint16 
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v4Service.GetAll(new Sql("select * from RS422GDDZCSZRBT4")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2 - 1).ToString("X2").PadLeft(4, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{cd}", 2);//计算指令循环次数
            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                var data2 = $"{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                sum1 = ~sum1;
                sum1 &= 0xFFFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }
        else if (_selectedRs422daItem == 4 && _currentItem.ID == 23)
        {

            var data = Rs422gddzcszr9v4Service.GetAll(new Sql("select * from [dbo].[RS422GDDZCSZR9V4]"));//


            var builder = new StringBuilder();
            foreach (var d in data)
            {
                byte[] b1;
                if (d.ZLFL == 0)
                {
                    b1 = BitConverter.GetBytes(Convert.ToSingle(d.ZLCS)).Reverse().ToArray();//float 高字节在前
                }
                else if (d.ZLFL == 1)
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt32(d.ZLCS)).Reverse().ToArray();//uint32
                }
                else
                {
                    b1 = BitConverter.GetBytes(Convert.ToInt16(d.ZLCS)).Reverse().ToArray();//uint16 
                }
                for (int j = 0; j < b1.Length; j++)
                {
                    builder.Append(string.Format("{0:X2}", b1[j]));
                }
            }


            var header = Rs422gddzcszrbt1v4Service.GetAll(new Sql("select * from RS422GDDZCSZRBT4")).FirstOrDefault(i => i.XYID == _selectedRs422daItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + 2 - 1).ToString("X2").PadLeft(4, '0');
            List<string> segs1 = MessageHelper.SplitHexString($"{cd}", 2);//计算指令循环次数
            cd = string.Join("", segs1);
            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);



            if (header != null)
            {
                var data1 = $"{header.ID1}{header.ID2}{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                var data2 = $"{header.ID3}{header.ID4}{ljcs}{cd}{header.ZL1}{header.ZL2}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum1 = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum1 += Convert.ToInt16(arrayElement, 16);
                }

                sum1 = ~sum1;
                sum1 &= 0xFFFF;
                string stringsum = Convert.ToString(sum1, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();


                var segs = MessageHelper.SplitHexString(data3, 2);// 按照16个字符切割


                _value = string.Join(" ", segs);
                _currentItem.ZLZB = _value;
            }
        }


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






