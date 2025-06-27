// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;
using BootstrapClient.Web.Shared.Utils;
using PetaPoco;
using System.Text;

namespace BootstrapClient.Web.Shared.Pages;
/// <summary>
/// 
/// </summary>
public partial class Can3v2
{
    [Inject]
    [NotNull]
    private ICan3v2? Can3v2Service { get; set; }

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
    private ICangddzcszr1? Cangddzcszr1Service { get; set; }

    [Inject]
    [NotNull]
    private ICangddzcszr2? Cangddzcszr2Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr3? Cangddzcszr3Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr4? Cangddzcszr4Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr5? Cangddzcszr5Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr6? Cangddzcszr6Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr7? Cangddzcszr7Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr8? Cangddzcszr8Service { get; set; }


    [Inject]
    [NotNull]
    private ICangddzcszr1v1? Cangddzcszr1v1Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr2v1? Cangddzcszr2v1Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr3v1? Cangddzcszr3v1Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr4v1? Cangddzcszr4v1Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr5v1? Cangddzcszr5v1Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr6v1? Cangddzcszr6v1Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr7v1? Cangddzcszr7v1Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr8v1? Cangddzcszr8v1Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr9v1? Cangddzcszr9v1Service { get; set; }


    [Inject]
    [NotNull]
    private ICangddzcszr1v2? Cangddzcszr1v2Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr2v2? Cangddzcszr2v2Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr3v2? Cangddzcszr3v2Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr4v2? Cangddzcszr4v2Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr5v2? Cangddzcszr5v2Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr6v2? Cangddzcszr6v2Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr7v2? Cangddzcszr7v2Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr8v2? Cangddzcszr8v2Service { get; set; }


    [Inject]
    [NotNull]
    private ICangddzcszr1v3? Cangddzcszr1v3Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr2v3? Cangddzcszr2v3Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr3v3? Cangddzcszr3v3Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr4v3? Cangddzcszr4v3Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr5v3? Cangddzcszr5v3Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr6v3? Cangddzcszr6v3Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr7v3? Cangddzcszr7v3Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr8v3? Cangddzcszr8v3Service { get; set; }



    [Inject]
    [NotNull]
    private ICangddzcszr1v5? Cangddzcszr1v5Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr2v5? Cangddzcszr2v5Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr3v5? Cangddzcszr3v5Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr4v5? Cangddzcszr4v5Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr5v5? Cangddzcszr5v5Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr6v5? Cangddzcszr6v5Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr7v5? Cangddzcszr7v5Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr8v5? Cangddzcszr8v5Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr9v2? Cangddzcszr9v2Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr9v5? Cangddzcszr9v5Service { get; set; }



    [Inject]
    [NotNull]
    private ICangddzcszr1v6? Cangddzcszr1v6Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr2v6? Cangddzcszr2v6Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr3v6? Cangddzcszr3v6Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr4v6? Cangddzcszr4v6Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr5v6? Cangddzcszr5v6Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr6v6? Cangddzcszr6v6Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr7v6? Cangddzcszr7v6Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr8v6? Cangddzcszr8v6Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr9v6? Cangddzcszr9v6Service { get; set; }

    [Inject]
    [NotNull]
    private ICangddzcszr1v7? Cangddzcszr1v7Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr2v7? Cangddzcszr2v7Service { get; set; }

    [Inject]
    [NotNull]
    private ICangddzcszr6v7? Cangddzcszr6v7Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr7v7? Cangddzcszr7v7Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr8v7? Cangddzcszr8v7Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr9v7? Cangddzcszr9v7Service { get; set; }

    [Inject]
    [NotNull]
    private ICangddzcszr1v9? Cangddzcszr1v9Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr2v9? Cangddzcszr2v9Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr3v9? Cangddzcszr3v9Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr4v9? Cangddzcszr4v9Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr5v9? Cangddzcszr5v9Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr6v9? Cangddzcszr6v9Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr7v9? Cangddzcszr7v9Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr8v9? Cangddzcszr8v9Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr9v9? Cangddzcszr9v9Service { get; set; }



    [Inject]
    [NotNull]
    private ICangddzcszr1v11? Cangddzcszr1v11Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr2v11? Cangddzcszr2v11Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr3v11? Cangddzcszr3v11Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr4v11? Cangddzcszr4v11Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr5v11? Cangddzcszr5v11Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr6v11? Cangddzcszr6v11Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr7v11? Cangddzcszr7v11Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr8v11? Cangddzcszr8v11Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszr9v11? Cangddzcszr9v11Service { get; set; }









    [Inject]
    [NotNull]
    private ICangddzcszrbt1? Cangddzcszrbt1Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszrbt1v1? Cangddzcszrbt1v1Service { get; set; }

    [Inject]
    [NotNull]
    private ICangddzcszrbt1v2? Cangddzcszrbt1v2Service { get; set; }


    [Inject]
    [NotNull]
    private ICangddzcszrbt1v3? Cangddzcszrbt1v3Service { get; set; }

    [Inject]
    [NotNull]
    private ICangddzcszrbt1v5? Cangddzcszrbt1v5Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszrbt1v6? Cangddzcszrbt1v6Service { get; set; }

    [Inject]
    [NotNull]
    private ICangddzcszrbt1v7? Cangddzcszrbt1v7Service { get; set; }

    [Inject]
    [NotNull]
    private ICangddzcszrbt1v9? Cangddzcszrbt1v9Service { get; set; }
    [Inject]
    [NotNull]
    private ICangddzcszrbt1v11? Cangddzcszrbt1v11Service { get; set; }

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
    private ITableSearchModel CustomerSearchModel { get; set; } = new Can3v2SearchModel();

    private IEnumerable<Can3v2Entity>? Data { get; set; }
    [Inject]
    [NotNull]
    private ICanda1? Canda1Service { get; set; }


    [Inject]
    [NotNull]
    private ICanlanpz1? Canlanpz1Service { get; set; }



    [NotNull]
    private Table<Can3v2Entity>? TableCan3v2 { get; set; }

    private List<Can3v2Entity> _items = [];

    private Can3v2Entity? _currentItem;


    private List<SelectedItem> _canpackItems = [];

    private SelectedItem _selectedCanpackItem;






    [NotNull]
    private Table<Cangddzcszr1Entity>? TableCangddzcszr1 { get; set; }

    [NotNull]
    private Table<Cangddzcszr2Entity>? TableCangddzcszr2 { get; set; }
    [NotNull]
    private Table<Cangddzcszr3Entity>? TableCangddzcszr3 { get; set; }
    [NotNull]
    private Table<Cangddzcszr4Entity>? TableCangddzcszr4 { get; set; }
    [NotNull]
    private Table<Cangddzcszr5Entity>? TableCangddzcszr5 { get; set; }
    [NotNull]
    private Table<Cangddzcszr6Entity>? TableCangddzcszr6 { get; set; }
    [NotNull]
    private Table<Cangddzcszr7Entity>? TableCangddzcszr7 { get; set; }
    [NotNull]
    private Table<Cangddzcszr8Entity>? TableCangddzcszr8 { get; set; }

    [NotNull]
    private Table<Cangddzcszr1v1Entity>? TableCangddzcszr1v1 { get; set; }

    [NotNull]
    private Table<Cangddzcszr2v1Entity>? TableCangddzcszr2v1 { get; set; }
    [NotNull]
    private Table<Cangddzcszr3v1Entity>? TableCangddzcszr3v1 { get; set; }
    [NotNull]
    private Table<Cangddzcszr4v1Entity>? TableCangddzcszr4v1 { get; set; }
    [NotNull]
    private Table<Cangddzcszr5v1Entity>? TableCangddzcszr5v1 { get; set; }
    [NotNull]
    private Table<Cangddzcszr6v1Entity>? TableCangddzcszr6v1 { get; set; }
    [NotNull]
    private Table<Cangddzcszr7v1Entity>? TableCangddzcszr7v1 { get; set; }
    [NotNull]
    private Table<Cangddzcszr8v1Entity>? TableCangddzcszr8v1 { get; set; }

    [NotNull]
    private Table<Cangddzcszr9v1Entity>? TableCangddzcszr9v1 { get; set; }


    [NotNull]
    private Table<Cangddzcszr1v2Entity>? TableCangddzcszr1v2 { get; set; }
    [NotNull]
    private Table<Cangddzcszr2v2Entity>? TableCangddzcszr2v2 { get; set; }
    [NotNull]
    private Table<Cangddzcszr3v2Entity>? TableCangddzcszr3v2 { get; set; }
    [NotNull]
    private Table<Cangddzcszr4v2Entity>? TableCangddzcszr4v2 { get; set; }
    [NotNull]
    private Table<Cangddzcszr5v2Entity>? TableCangddzcszr5v2 { get; set; }
    [NotNull]
    private Table<Cangddzcszr6v2Entity>? TableCangddzcszr6v2 { get; set; }
    [NotNull]
    private Table<Cangddzcszr7v2Entity>? TableCangddzcszr7v2 { get; set; }
    [NotNull]
    private Table<Cangddzcszr8v2Entity>? TableCangddzcszr8v2 { get; set; }

    [NotNull]
    private Table<Cangddzcszr1v3Entity>? TableCangddzcszr1v3 { get; set; }

    [NotNull]
    private Table<Cangddzcszr2v3Entity>? TableCangddzcszr2v3 { get; set; }
    [NotNull]
    private Table<Cangddzcszr3v3Entity>? TableCangddzcszr3v3 { get; set; }
    [NotNull]
    private Table<Cangddzcszr4v3Entity>? TableCangddzcszr4v3 { get; set; }
    [NotNull]
    private Table<Cangddzcszr5v3Entity>? TableCangddzcszr5v3 { get; set; }
    [NotNull]
    private Table<Cangddzcszr6v3Entity>? TableCangddzcszr6v3 { get; set; }
    [NotNull]
    private Table<Cangddzcszr7v3Entity>? TableCangddzcszr7v3 { get; set; }
    [NotNull]
    private Table<Cangddzcszr8v3Entity>? TableCangddzcszr8v3 { get; set; }



    [NotNull]
    private Table<Cangddzcszr1v5Entity>? TableCangddzcszr1v5 { get; set; }

    [NotNull]
    private Table<Cangddzcszr2v5Entity>? TableCangddzcszr2v5 { get; set; }
    [NotNull]
    private Table<Cangddzcszr3v5Entity>? TableCangddzcszr3v5 { get; set; }
    [NotNull]
    private Table<Cangddzcszr4v5Entity>? TableCangddzcszr4v5 { get; set; }
    [NotNull]
    private Table<Cangddzcszr5v5Entity>? TableCangddzcszr5v5 { get; set; }
    [NotNull]
    private Table<Cangddzcszr6v5Entity>? TableCangddzcszr6v5 { get; set; }
    [NotNull]
    private Table<Cangddzcszr7v5Entity>? TableCangddzcszr7v5 { get; set; }
    [NotNull]
    private Table<Cangddzcszr8v5Entity>? TableCangddzcszr8v5 { get; set; }
    [NotNull]
    private Table<Cangddzcszr9v2Entity>? TableCangddzcszr9v2 { get; set; }
    [NotNull]
    private Table<Cangddzcszr9v5Entity>? TableCangddzcszr9v5 { get; set; }

    [NotNull]
    private Table<Cangddzcszr1v6Entity>? TableCangddzcszr1v6 { get; set; }

    [NotNull]
    private Table<Cangddzcszr2v6Entity>? TableCangddzcszr2v6 { get; set; }
    [NotNull]
    private Table<Cangddzcszr3v6Entity>? TableCangddzcszr3v6 { get; set; }
    [NotNull]
    private Table<Cangddzcszr4v6Entity>? TableCangddzcszr4v6 { get; set; }
    [NotNull]
    private Table<Cangddzcszr5v6Entity>? TableCangddzcszr5v6 { get; set; }
    [NotNull]
    private Table<Cangddzcszr6v6Entity>? TableCangddzcszr6v6 { get; set; }
    [NotNull]
    private Table<Cangddzcszr7v6Entity>? TableCangddzcszr7v6 { get; set; }
    [NotNull]
    private Table<Cangddzcszr8v6Entity>? TableCangddzcszr8v6 { get; set; }
    [NotNull]
    private Table<Cangddzcszr9v6Entity>? TableCangddzcszr9v6 { get; set; }

    [NotNull]
    private Table<Cangddzcszr1v7Entity>? TableCangddzcszr1v7 { get; set; }

    [NotNull]
    private Table<Cangddzcszr2v7Entity>? TableCangddzcszr2v7 { get; set; }

    [NotNull]
    private Table<Cangddzcszr6v7Entity>? TableCangddzcszr6v7 { get; set; }
    [NotNull]
    private Table<Cangddzcszr7v7Entity>? TableCangddzcszr7v7 { get; set; }
    [NotNull]
    private Table<Cangddzcszr8v7Entity>? TableCangddzcszr8v7 { get; set; }
    [NotNull]
    private Table<Cangddzcszr9v7Entity>? TableCangddzcszr9v7 { get; set; }


    [NotNull]
    private Table<Cangddzcszr1v9Entity>? TableCangddzcszr1v9 { get; set; }

    [NotNull]
    private Table<Cangddzcszr2v9Entity>? TableCangddzcszr2v9 { get; set; }
    [NotNull]
    private Table<Cangddzcszr3v9Entity>? TableCangddzcszr3v9 { get; set; }
    [NotNull]
    private Table<Cangddzcszr4v9Entity>? TableCangddzcszr4v9 { get; set; }
    [NotNull]
    private Table<Cangddzcszr5v9Entity>? TableCangddzcszr5v9 { get; set; }
    [NotNull]
    private Table<Cangddzcszr6v9Entity>? TableCangddzcszr6v9 { get; set; }
    [NotNull]
    private Table<Cangddzcszr7v9Entity>? TableCangddzcszr7v9 { get; set; }
    [NotNull]
    private Table<Cangddzcszr8v9Entity>? TableCangddzcszr8v9 { get; set; }
    [NotNull]
    private Table<Cangddzcszr9v9Entity>? TableCangddzcszr9v9 { get; set; }


    [NotNull]
    private Table<Cangddzcszr1v11Entity>? TableCangddzcszr1v11 { get; set; }

    [NotNull]
    private Table<Cangddzcszr2v11Entity>? TableCangddzcszr2v11 { get; set; }
    [NotNull]
    private Table<Cangddzcszr3v11Entity>? TableCangddzcszr3v11 { get; set; }
    [NotNull]
    private Table<Cangddzcszr4v11Entity>? TableCangddzcszr4v11 { get; set; }
    [NotNull]
    private Table<Cangddzcszr5v11Entity>? TableCangddzcszr5v11 { get; set; }
    [NotNull]
    private Table<Cangddzcszr6v11Entity>? TableCangddzcszr6v11 { get; set; }
    [NotNull]
    private Table<Cangddzcszr7v11Entity>? TableCangddzcszr7v11 { get; set; }
    [NotNull]
    private Table<Cangddzcszr8v11Entity>? TableCangddzcszr8v11 { get; set; }
    [NotNull]
    private Table<Cangddzcszr9v11Entity>? TableCangddzcszr9v11 { get; set; }


    [NotNull]
    private Table<Cangddzcszrbt1Entity>? TableCangddzcszrbt1 { get; set; }
    [NotNull]
    private Table<Cangddzcszrbt1v1Entity>? TableCangddzcszrbt1v1 { get; set; }

    [NotNull]
    private Table<Cangddzcszrbt1v2Entity>? TableCangddzcszrbt1v2 { get; set; }
    [NotNull]
    private Table<Cangddzcszrbt1v3Entity>? TableCangddzcszrbt1v3 { get; set; }

    [NotNull]
    private Table<Cangddzcszrbt1v5Entity>? TableCangddzcszrbt1v5 { get; set; }
    [NotNull]
    private Table<Cangddzcszrbt1v6Entity>? TableCangddzcszrbt1v6 { get; set; }
    [NotNull]
    private Table<Cangddzcszrbt1v7Entity>? TableCangddzcszrbt1v7 { get; set; }
    [NotNull]
    private Table<Cangddzcszrbt1v9Entity>? TableCangddzcszrbt1v9 { get; set; }
    [NotNull]
    private Table<Cangddzcszrbt1v11Entity>? TableCangddzcszrbt1v11 { get; set; }



    private string? GetItemClassString(Can3v2Entity item) => CssBuilder.Default("can-item")
        .AddClass("active", _currentItem == item)
        .Build();

    private string? _value;

    private void OnClickClean() => CanService.Clear();
    private void OnResetTimeout() => CanService.ResetTimeout();

    private List<SelectedItem> _candaItems = [];

    private int _selectedCandaItem;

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
                        var items = Can11v1Service.GetItemsById(_currentItem.ID, _currentItem.ZLMC, _currentItem.XYBH);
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

    private Task OnGroupSelectedItemChanged(SelectedItem item)
    {
        _selectedCanpackItem = item;
        StateHasChanged();
        return Task.CompletedTask;
    }

    private Task OnSelectedItemChanged(SelectedItem item)
    {
        //_selectedCandaItem = item;
        StateHasChanged();
        return Task.CompletedTask;
    }


    private Task<QueryData<Cangddzcszr1v1Entity>> OnQueryAsync1v1(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR1V1");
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
        var items = Cangddzcszr1v1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr1v1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }


    private Task<bool> OnSaveAsync1v1(Cangddzcszr1v1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr1v1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr2v1Entity>> OnQueryAsync2v1(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR2V1");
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
        var items = Cangddzcszr2v1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr2v1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }


    private Task<bool> OnSaveAsync2v1(Cangddzcszr2v1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr2v1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr3v1Entity>> OnQueryAsync3v1(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR3V1");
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
        var items = Cangddzcszr3v1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr3v1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }


    private Task<bool> OnSaveAsync3v1(Cangddzcszr3v1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr3v1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Cangddzcszr4v1Entity>> OnQueryAsync4v1(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR4V1");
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
        var items = Cangddzcszr4v1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr4v1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }


    private Task<bool> OnSaveAsync4v1(Cangddzcszr4v1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr4v1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr5v1Entity>> OnQueryAsync5v1(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR5V1");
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
        var items = Cangddzcszr5v1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr5v1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }


    private Task<bool> OnSaveAsync5v1(Cangddzcszr5v1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr5v1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr6v1Entity>> OnQueryAsync6v1(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR6V1");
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
        var items = Cangddzcszr6v1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr6v1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }


    private Task<bool> OnSaveAsync6v1(Cangddzcszr6v1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr6v1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr7v1Entity>> OnQueryAsync7v1(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR7V1");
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
        var items = Cangddzcszr7v1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr7v1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }


    private Task<bool> OnSaveAsync7v1(Cangddzcszr7v1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr7v1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr8v1Entity>> OnQueryAsync8v1(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR8V1");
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
        var items = Cangddzcszr8v1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr8v1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }


    private Task<bool> OnSaveAsync8v1(Cangddzcszr8v1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr8v1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr9v1Entity>> OnQueryAsync9v1(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR9V1");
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
        var items = Cangddzcszr9v1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr9v1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }


    private Task<bool> OnSaveAsync9v1(Cangddzcszr9v1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr9v1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr1v2Entity>> OnQueryAsync1v2(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR1V2");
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
        var items = Cangddzcszr1v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr1v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }


    private Task<bool> OnSaveAsync1v2(Cangddzcszr1v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr1v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }






    private Task<QueryData<Cangddzcszr2v2Entity>> OnQueryAsync2v2(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR2V2");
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
        var items = Cangddzcszr2v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr2v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync2v2(Cangddzcszr2v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr2v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }



    private Task<QueryData<Cangddzcszr3v2Entity>> OnQueryAsync3v2(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR3V2");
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
        var items = Cangddzcszr3v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr3v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync3v2(Cangddzcszr3v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr3v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr4v2Entity>> OnQueryAsync4v2(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR4V2");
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
        var items = Cangddzcszr4v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr4v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync4v2(Cangddzcszr4v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr4v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr5v2Entity>> OnQueryAsync5v2(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR5V2");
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
        var items = Cangddzcszr5v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr5v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync5v2(Cangddzcszr5v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr5v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Cangddzcszr6v2Entity>> OnQueryAsync6v2(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR6V2");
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
        var items = Cangddzcszr6v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr6v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync6v2(Cangddzcszr6v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr6v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr7v2Entity>> OnQueryAsync7v2(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR7V2");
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
        var items = Cangddzcszr7v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr7v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync7v2(Cangddzcszr7v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr7v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr8v2Entity>> OnQueryAsync8v2(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR8V2");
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
        var items = Cangddzcszr8v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr8v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync8v2(Cangddzcszr8v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr8v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }




    private Task<QueryData<Cangddzcszr1v3Entity>> OnQueryAsync1v3(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR1V3");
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
        var items = Cangddzcszr1v3Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr1v3Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }


    private Task<bool> OnSaveAsync1v3(Cangddzcszr1v3Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr1v3Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }






    private Task<QueryData<Cangddzcszr2v3Entity>> OnQueryAsync2v3(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR2V3");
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
        var items = Cangddzcszr2v3Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr2v3Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync2v3(Cangddzcszr2v3Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr2v3Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }



    private Task<QueryData<Cangddzcszr3v3Entity>> OnQueryAsync3v3(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR3V3");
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
        var items = Cangddzcszr3v3Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr3v3Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync3v3(Cangddzcszr3v3Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr3v3Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr4v3Entity>> OnQueryAsync4v3(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR4V3");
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
        var items = Cangddzcszr4v3Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr4v3Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync4v3(Cangddzcszr4v3Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr4v3Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr5v3Entity>> OnQueryAsync5v3(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR5V3");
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
        var items = Cangddzcszr5v3Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr5v3Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync5v3(Cangddzcszr5v3Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr5v3Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Cangddzcszr6v3Entity>> OnQueryAsync6v3(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR6V3");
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
        var items = Cangddzcszr6v3Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr6v3Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync6v3(Cangddzcszr6v3Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr6v3Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr7v3Entity>> OnQueryAsync7v3(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR7V3");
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
        var items = Cangddzcszr7v3Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr7v3Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync7v3(Cangddzcszr7v3Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr7v3Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr8v3Entity>> OnQueryAsync8v3(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR8V3");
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
        var items = Cangddzcszr8v3Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr8v3Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync8v3(Cangddzcszr8v3Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr8v3Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }






    private Task<QueryData<Cangddzcszr1Entity>> OnQueryAsync1v4(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR1");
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
        var items = Cangddzcszr1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync1v4(Cangddzcszr1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr2Entity>> OnQueryAsync2v4(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR2");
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
        var items = Cangddzcszr2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync2v4(Cangddzcszr2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr3Entity>> OnQueryAsync3v4(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR3");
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
        var items = Cangddzcszr3Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr3Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync3v4(Cangddzcszr3Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr3Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr4Entity>> OnQueryAsync4v4(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR4");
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
        var items = Cangddzcszr4Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr4Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync4v4(Cangddzcszr4Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr4Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr5Entity>> OnQueryAsync5v4(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR5");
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
        var items = Cangddzcszr5Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr5Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync5v4(Cangddzcszr5Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr5Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr6Entity>> OnQueryAsync6v4(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR6");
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
        var items = Cangddzcszr6Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr6Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync6v4(Cangddzcszr6Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr6Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr7Entity>> OnQueryAsync7v4(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR7");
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
        var items = Cangddzcszr7Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr7Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync7v4(Cangddzcszr7Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr7Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr8Entity>> OnQueryAsync8v4(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR8");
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
        var items = Cangddzcszr8Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr8Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync8v4(Cangddzcszr8Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr8Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Cangddzcszrbt1v5Entity? _currentItem2;

    private Task<QueryData<Cangddzcszrbt1Entity>> OnQueryAsyncbt1(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Cangddzcszrbt");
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
        var items = Cangddzcszrbt1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszrbt1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszrbt1v1Entity>> OnQueryAsyncbt1v1(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Cangddzcszrbt1");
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
        var items = Cangddzcszrbt1v1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszrbt1v1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszrbt1v2Entity>> OnQueryAsyncbt1v2(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Cangddzcszrbt2");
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
        var items = Cangddzcszrbt1v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszrbt1v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszrbt1v3Entity>> OnQueryAsyncbt1v3(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Cangddzcszrbt3");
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
        var items = Cangddzcszrbt1v3Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszrbt1v3Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszrbt1v5Entity>> OnQueryAsyncbt1v5(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Cangddzcszrbt5");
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
        var items = Cangddzcszrbt1v5Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszrbt1v5Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszrbt1v6Entity>> OnQueryAsyncbt1v6(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Cangddzcszrbt6");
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
        var items = Cangddzcszrbt1v6Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszrbt1v6Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszrbt1v7Entity>> OnQueryAsyncbt1v7(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Cangddzcszrbt7");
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
        var items = Cangddzcszrbt1v7Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);



        var ret = new QueryData<Cangddzcszrbt1v7Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszrbt1v9Entity>> OnQueryAsyncbt1v9(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Cangddzcszrbt9");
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
        var items = Cangddzcszrbt1v9Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszrbt1v9Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszrbt1v11Entity>> OnQueryAsyncbt1v11(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from Cangddzcszrbt11");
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
        var items = Cangddzcszrbt1v11Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszrbt1v11Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }


    private Task<QueryData<Cangddzcszr1v5Entity>> OnQueryAsync1v5(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR1v5");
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
        var items = Cangddzcszr1v5Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr1v5Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync1v5(Cangddzcszr1v5Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr1v5Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr2v5Entity>> OnQueryAsync2v5(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR2v5");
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
        var items = Cangddzcszr2v5Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr2v5Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync2v5(Cangddzcszr2v5Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr2v5Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr3v5Entity>> OnQueryAsync3v5(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR3v5");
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
        var items = Cangddzcszr3v5Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr3v5Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync3v5(Cangddzcszr3v5Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr3v5Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr4v5Entity>> OnQueryAsync4v5(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR4v5");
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
        var items = Cangddzcszr4v5Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr4v5Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync4v5(Cangddzcszr4v5Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr4v5Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr5v5Entity>> OnQueryAsync5v5(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR5v5");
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
        var items = Cangddzcszr5v5Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr5v5Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync5v5(Cangddzcszr5v5Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr5v5Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr6v5Entity>> OnQueryAsync6v5(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR6v5");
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
        var items = Cangddzcszr6v5Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr6v5Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync6v5(Cangddzcszr6v5Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr6v5Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr7v5Entity>> OnQueryAsync7v5(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR7v5");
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
        var items = Cangddzcszr7v5Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr7v5Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync7v5(Cangddzcszr7v5Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr7v5Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr8v5Entity>> OnQueryAsync8v5(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR8v5");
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
        var items = Cangddzcszr8v5Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr8v5Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync8v5(Cangddzcszr8v5Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr8v5Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Cangddzcszr9v2Entity>> OnQueryAsync9v2(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR9v2");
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
        var items = Cangddzcszr9v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr9v2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync9v2(Cangddzcszr9v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr9v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Cangddzcszr9v5Entity>> OnQueryAsync9v5(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR9v5");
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
        var items = Cangddzcszr9v5Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr9v5Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync9v5(Cangddzcszr9v5Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr9v5Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }












    //通信6

    private Task<QueryData<Cangddzcszr1v6Entity>> OnQueryAsync1v6(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR1v6");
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
        var items = Cangddzcszr1v6Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr1v6Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync1v6(Cangddzcszr1v6Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr1v6Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr2v6Entity>> OnQueryAsync2v6(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR2V6");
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
        var items = Cangddzcszr2v6Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr2v6Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync2v6(Cangddzcszr2v6Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr2v6Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr3v6Entity>> OnQueryAsync3v6(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR3v6");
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
        var items = Cangddzcszr3v6Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr3v6Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync3v6(Cangddzcszr3v6Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr3v6Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr4v6Entity>> OnQueryAsync4v6(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR4v6");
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
        var items = Cangddzcszr4v6Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr4v6Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync4v6(Cangddzcszr4v6Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr4v6Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr5v6Entity>> OnQueryAsync5v6(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR5v6");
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
        var items = Cangddzcszr5v6Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr5v6Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync5v6(Cangddzcszr5v6Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr5v6Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr6v6Entity>> OnQueryAsync6v6(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR6v6");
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
        var items = Cangddzcszr6v6Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr6v6Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync6v6(Cangddzcszr6v6Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr6v6Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr7v6Entity>> OnQueryAsync7v6(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR7v6");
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
        var items = Cangddzcszr7v6Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr7v6Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync7v6(Cangddzcszr7v6Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr7v6Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr8v6Entity>> OnQueryAsync8v6(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR8v6");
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
        var items = Cangddzcszr8v6Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr8v6Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync8v6(Cangddzcszr8v6Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr8v6Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Cangddzcszr9v6Entity>> OnQueryAsync9v6(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR9v6");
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
        var items = Cangddzcszr9v6Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr9v6Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync9v6(Cangddzcszr9v6Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr9v6Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr1v9Entity>> OnQueryAsync1v9(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR1v9");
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
        var items = Cangddzcszr1v9Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr1v9Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync1v9(Cangddzcszr1v9Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr1v9Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr2v9Entity>> OnQueryAsync2v9(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR2v9");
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
        var items = Cangddzcszr2v9Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr2v9Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync2v9(Cangddzcszr2v9Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr2v9Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr3v9Entity>> OnQueryAsync3v9(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR3v9");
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
        var items = Cangddzcszr3v9Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr3v9Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync3v9(Cangddzcszr3v9Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr3v9Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr4v9Entity>> OnQueryAsync4v9(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR4v9");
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
        var items = Cangddzcszr4v9Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr4v9Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync4v9(Cangddzcszr4v9Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr4v9Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr5v9Entity>> OnQueryAsync5v9(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR5v9");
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
        var items = Cangddzcszr5v9Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);



        var ret = new QueryData<Cangddzcszr5v9Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync5v9(Cangddzcszr5v9Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr5v9Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr6v9Entity>> OnQueryAsync6v9(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR6v9");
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
        var items = Cangddzcszr6v9Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);



        var ret = new QueryData<Cangddzcszr6v9Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync6v9(Cangddzcszr6v9Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr6v9Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr7v9Entity>> OnQueryAsync7v9(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR7v9");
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
        var items = Cangddzcszr7v9Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);



        var ret = new QueryData<Cangddzcszr7v9Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync7v9(Cangddzcszr7v9Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr7v9Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr8v9Entity>> OnQueryAsync8v9(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR8v9");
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
        var items = Cangddzcszr8v9Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);



        var ret = new QueryData<Cangddzcszr8v9Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync8v9(Cangddzcszr8v9Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr8v9Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr9v9Entity>> OnQueryAsync9v9(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR9v9");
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
        var items = Cangddzcszr9v9Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);



        var ret = new QueryData<Cangddzcszr9v9Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync9v9(Cangddzcszr9v9Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr9v9Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Cangddzcszr1v7Entity>> OnQueryAsync1v7(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR1v7");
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
        var items = Cangddzcszr1v7Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr1v7Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync1v7(Cangddzcszr1v7Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr1v7Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr2v7Entity>> OnQueryAsync2v7(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR2v7");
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
        var items = Cangddzcszr2v7Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        //// 保存数据用于下载
        //Data = items.Items;

        var ret = new QueryData<Cangddzcszr2v7Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync2v7(Cangddzcszr2v7Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr2v7Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr6v7Entity>> OnQueryAsync6v7(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR6v7");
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
        var items = Cangddzcszr6v7Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);



        var ret = new QueryData<Cangddzcszr6v7Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync6v7(Cangddzcszr6v7Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr6v7Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Cangddzcszr7v7Entity>> OnQueryAsync7v7(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR7v7");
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
        var items = Cangddzcszr7v7Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);



        var ret = new QueryData<Cangddzcszr7v7Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync7v7(Cangddzcszr7v7Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr7v7Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr8v7Entity>> OnQueryAsync8v7(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR8v7");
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
        var items = Cangddzcszr8v7Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);



        var ret = new QueryData<Cangddzcszr8v7Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync8v7(Cangddzcszr8v7Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr8v7Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Cangddzcszr9v7Entity>> OnQueryAsync9v7(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR9v7");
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
        var items = Cangddzcszr9v7Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);



        var ret = new QueryData<Cangddzcszr9v7Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync9v7(Cangddzcszr9v7Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr9v7Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }






    private Task<QueryData<Cangddzcszr1v11Entity>> OnQueryAsync1v11(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR1v11");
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
        var items = Cangddzcszr1v11Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);



        var ret = new QueryData<Cangddzcszr1v11Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync1v11(Cangddzcszr1v11Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr1v11Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }




    private Task<QueryData<Cangddzcszr2v11Entity>> OnQueryAsync2v11(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR2v11");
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
        var items = Cangddzcszr2v11Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);



        var ret = new QueryData<Cangddzcszr2v11Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync2v11(Cangddzcszr2v11Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr2v11Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Cangddzcszr3v11Entity>> OnQueryAsync3v11(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR3v11");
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
        var items = Cangddzcszr3v11Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);



        var ret = new QueryData<Cangddzcszr3v11Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync3v11(Cangddzcszr3v11Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr3v11Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }




    private Task<QueryData<Cangddzcszr4v11Entity>> OnQueryAsync4v11(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR4v11");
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
        var items = Cangddzcszr4v11Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);



        var ret = new QueryData<Cangddzcszr4v11Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync4v11(Cangddzcszr4v11Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr4v11Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Cangddzcszr5v11Entity>> OnQueryAsync5v11(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR5v11");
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
        var items = Cangddzcszr5v11Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);



        var ret = new QueryData<Cangddzcszr5v11Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync5v11(Cangddzcszr5v11Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr5v11Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }



    private Task<QueryData<Cangddzcszr6v11Entity>> OnQueryAsync6v11(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR6v11");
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
        var items = Cangddzcszr6v11Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);



        var ret = new QueryData<Cangddzcszr6v11Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync6v11(Cangddzcszr6v11Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr6v11Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Cangddzcszr7v11Entity>> OnQueryAsync7v11(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR7v11");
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
        var items = Cangddzcszr7v11Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);



        var ret = new QueryData<Cangddzcszr7v11Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync7v11(Cangddzcszr7v11Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr7v11Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Cangddzcszr8v11Entity>> OnQueryAsync8v11(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR8v11");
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
        var items = Cangddzcszr8v11Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);



        var ret = new QueryData<Cangddzcszr8v11Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync8v11(Cangddzcszr8v11Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr8v11Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Cangddzcszr9v11Entity>> OnQueryAsync9v11(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZR9v11");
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
        var items = Cangddzcszr9v11Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);



        var ret = new QueryData<Cangddzcszr9v11Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnSaveAsync9v11(Cangddzcszr9v11Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Cangddzcszr9v11Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }










    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        _items = Can3v2Service.GetAll(new Sql(" SELECT * from CANGDDZCSZRCD "));
        _currentItem = _items.FirstOrDefault();
        //_candaItems.AddRange(Canda1Service.GetAll().Select(i => new SelectedItem(i.XYBH.ToString(), $"{i.XYMC}（{i.XYBH}-{i.DABH}）")));

        //_zlsj = _currentItem?.ZLSJ;
        var items = Canda1Service.GetAllYX(new Sql(" SELECT *  FROM CANDA  where XYYXX=1")).Select(i => new SelectedItem(i.XYBH.ToString(), $"{i.XYMC}（{i.XYBH}-{i.DABH}-{i.XYMS}）"));
        if (items.Any())
        {
            _candaItems.AddRange(items);
            //_selectedCandaItem = items.First();
        }

        var groups = Canlanpz1Service.GetAll().Select(i => new SelectedItem(i.CANPFZ.ToString(), $"{i.CANIP}")).DistinctBy(i => i.Value);

        if (groups.Any())
        {
            _canpackItems.AddRange(groups);//获取can分组
            _selectedCanpackItem = groups.First();
        }
        _canLanConfigs.AddRange(Canlanpz1.GetAll());
    }

    private bool _canRunning;

    private async Task OnClickStartButton(Canlanpz1Entity item) //连接串口
    {
        await CanService.ConnectAsync(item, _selectedCandaItem.ToString());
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

    private Color GetStatus(Can3v2Entity item)
    {
        return CanService.IsLoopSend(item) ? Color.Success : Color.Danger;
    }

    private void Package(Can3v2Entity item)
    {
        OnClickCompound();
        item.ZLZB = _value;
    }

    private async Task OnClickSend(Can3v2Entity item)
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
            //Can3v1Service.UpdateCount(item.ID, item.ZLLJCS);

            if (!string.IsNullOrEmpty(item.ZLZB))//发送数据值
            {
                CanService.Send(item);
            }
            await ToastService.Success("单发指令", "指令已发送");
        }
    }

    private async Task OnClickLoopSend(Can3v2Entity item)
    {
        var ret = await CheckConnected();
        if (ret)
        {
            Package(item);
            if (!string.IsNullOrEmpty(item.ZLZB))
            {
                //CanService.LoopSend(item);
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

    private List<Can3v2Entity> GetFilterItems(bool bookmark)
    {
        var items = _items.Where(i => i.XYID == _selectedCandaItem && (i.ID.ToString().Contains(searchText, StringComparison.OrdinalIgnoreCase) || (i.ZLMC != null && i.ZLMC.Contains(searchText, StringComparison.OrdinalIgnoreCase))));

        if (bookmark)
        {
            items = items.Where(i => i.SFSC);
        }
        return items.ToList();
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

    private void OnClickStopLoopSend(Can3v2Entity item)
    {
        CanService.StopLoopSend(item);
    }

    private string _showValue = "";



    private string? _zlsj;

    private void OnClickCompound()
    {
        if (_currentItem == null)
        {
            return;
        }

        Data = null;

        if (_selectedCandaItem == 4 && _currentItem.ID == 10)
        {

            var data = Cangddzcszr1Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR1]"));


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


            var header = Cangddzcszrbt1Service.GetAll(new Sql("select * from CANGDDZCSZRBT")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            var cd = (data.Count * 4 + header.SJB4).ToString("X2");

            if (header != null)
            {
                var data1 = $"{header.SJB1}{header.SJB2}{header.SJB3}{cd}{header.SJB5}{header.SJB6}{builder}";
                var data2 = $"{header.SJB3}{cd}{header.SJB5}{header.SJB6}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum ^= Convert.ToInt16(arrayElement, 16);
                }

                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(2, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割

                _currentItem.ZLZB = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (seg1 == 8)
                    {
                        xlid = index.ToString("X2");
                    }
                    else
                    {
                        xlid = $"FF";
                    }

                    _currentItem.ZLZB += $"{header.CANS}{seg1}{header.KSZT}{xlid}{header.DZ}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(_currentItem.ZLZB, 2);
                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }
        }
        else if (_selectedCandaItem == 4 && _currentItem.ID == 11)
        {
            var data = Cangddzcszr2Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR2]"));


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


            var header = Cangddzcszrbt1Service.GetAll(new Sql("select * from CANGDDZCSZRBT")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);



            if (header != null)
            {
                var cd = (data.Count * 4 + header.SJB4).ToString("X2");
                var data1 = $"{header.SJB1}{header.SJB2}{header.SJB3}{cd}{header.SJB5}{header.SJB6}{builder}";
                var data2 = $"{header.SJB3}{cd}{header.SJB5}{header.SJB6}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum ^= Convert.ToInt16(arrayElement, 16);
                }

                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(2, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割

                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (seg1 == 8)
                    {
                        xlid = index.ToString("X2");
                    }
                    else
                    {
                        xlid = $"FF";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{header.DZ}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 4 && _currentItem.ID == 12)
        {
            var data = Cangddzcszr3Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR3]"));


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


            var header = Cangddzcszrbt1Service.GetAll(new Sql("select * from CANGDDZCSZRBT")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);



            if (header != null)
            {
                var cd = (data.Count * 4 + header.SJB4).ToString("X2");
                var data1 = $"{header.SJB1}{header.SJB2}{header.SJB3}{cd}{header.SJB5}{header.SJB6}{builder}";
                var data2 = $"{header.SJB3}{cd}{header.SJB5}{header.SJB6}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum ^= Convert.ToInt16(arrayElement, 16);
                }

                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(2, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割

                _currentItem.ZLZB = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (seg1 == 8)
                    {
                        xlid = index.ToString("X2");
                    }
                    else
                    {
                        xlid = $"FF";
                    }

                    _currentItem.ZLZB += $"{header.CANS}{seg1}{header.KSZT}{xlid}{header.DZ}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(_currentItem.ZLZB, 2);
                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 4 && _currentItem.ID == 13)
        {
            var data = Cangddzcszr4Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR4]"));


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


            var header = Cangddzcszrbt1Service.GetAll(new Sql("select * from CANGDDZCSZRBT")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);



            if (header != null)
            {
                var cd = (data.Count * 4 + header.SJB4).ToString("X2");
                var data1 = $"{header.SJB1}{header.SJB2}{header.SJB3}{cd}{header.SJB5}{header.SJB6}{builder}";
                var data2 = $"{header.SJB3}{cd}{header.SJB5}{header.SJB6}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum ^= Convert.ToInt16(arrayElement, 16);
                }

                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(2, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割

                _currentItem.ZLZB = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (seg1 == 8)
                    {
                        xlid = index.ToString("X2");
                    }
                    else
                    {
                        xlid = $"FF";
                    }

                    _currentItem.ZLZB += $"{header.CANS}{seg1}{header.KSZT}{xlid}{header.DZ}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(_currentItem.ZLZB, 2);
                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 4 && _currentItem.ID == 14)
        {
            var data = Cangddzcszr5Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR5]"));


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


            var header = Cangddzcszrbt1Service.GetAll(new Sql("select * from CANGDDZCSZRBT")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);



            if (header != null)
            {
                var cd = (data.Count * 4 + header.SJB4).ToString("X2");
                var data1 = $"{header.SJB1}{header.SJB2}{header.SJB3}{cd}{header.SJB5}{header.SJB6}{builder}";
                var data2 = $"{header.SJB3}{cd}{header.SJB5}{header.SJB6}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum ^= Convert.ToInt16(arrayElement, 16);
                }

                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(2, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割

                _currentItem.ZLZB = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (seg1 == 8)
                    {
                        xlid = index.ToString("X2");
                    }
                    else
                    {
                        xlid = $"FF";
                    }

                    _currentItem.ZLZB += $"{header.CANS}{seg1}{header.KSZT}{xlid}{header.DZ}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(_currentItem.ZLZB, 2);
                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 4 && _currentItem.ID == 15)
        {
            var data = Cangddzcszr6Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR6]"));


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


            var header = Cangddzcszrbt1Service.GetAll(new Sql("select * from CANGDDZCSZRBT")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);



            if (header != null)
            {
                var cd = (data.Count * 4 + header.SJB4).ToString("X2");
                var data1 = $"{header.SJB1}{header.SJB2}{header.SJB3}{cd}{header.SJB5}{header.SJB6}{builder}";
                var data2 = $"{header.SJB3}{cd}{header.SJB5}{header.SJB6}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum ^= Convert.ToInt16(arrayElement, 16);
                }

                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(2, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割

                _currentItem.ZLZB = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (seg1 == 8)
                    {
                        xlid = index.ToString("X2");
                    }
                    else
                    {
                        xlid = $"FF";
                    }

                    _currentItem.ZLZB += $"{header.CANS}{seg1}{header.KSZT}{xlid}{header.DZ}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(_currentItem.ZLZB, 2);
                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 4 && _currentItem.ID == 16)
        {
            var data = Cangddzcszr7Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR7]"));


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


            var header = Cangddzcszrbt1Service.GetAll(new Sql("select * from CANGDDZCSZRBT")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);



            if (header != null)
            {
                var cd = (data.Count * 4 + header.SJB4).ToString("X2");
                var data1 = $"{header.SJB1}{header.SJB2}{header.SJB3}{cd}{header.SJB5}{header.SJB6}{builder}";
                var data2 = $"{header.SJB3}{cd}{header.SJB5}{header.SJB6}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum ^= Convert.ToInt16(arrayElement, 16);
                }

                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(2, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割

                _currentItem.ZLZB = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (seg1 == 8)
                    {
                        xlid = index.ToString("X2");
                    }
                    else
                    {
                        xlid = $"FF";
                    }

                    _currentItem.ZLZB += $"{header.CANS}{seg1}{header.KSZT}{xlid}{header.DZ}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(_currentItem.ZLZB, 2);
                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 4 && _currentItem.ID == 17)
        {
            var data = Cangddzcszr8Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR8]"));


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


            var header = Cangddzcszrbt1Service.GetAll(new Sql("select * from CANGDDZCSZRBT")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);



            if (header != null)
            {
                var cd = (data.Count * 4 + header.SJB4).ToString("X2");
                var data1 = $"{header.SJB1}{header.SJB2}{header.SJB3}{cd}{header.SJB5}{header.SJB6}{builder}";
                var data2 = $"{header.SJB3}{cd}{header.SJB5}{header.SJB6}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum ^= Convert.ToInt16(arrayElement, 16);
                }

                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(2, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);

                var data3 = data1 + sumstring[0].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割

                _currentItem.ZLZB = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (seg1 == 8)
                    {
                        xlid = index.ToString("X2");
                    }
                    else
                    {
                        xlid = $"FF";
                    }

                    _currentItem.ZLZB += $"{header.CANS}{seg1}{header.KSZT}{xlid}{header.DZ}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(_currentItem.ZLZB, 2);
                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 5 && _currentItem.ID == 19)
        {
            var data = Cangddzcszr1v5Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR1V5]"));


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


            var header = Cangddzcszrbt1v5Service.GetAll(new Sql("select * from CANGDDZCSZRBT5")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 6 * 2).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }

                //sum &= 0xFFFF;
                //string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                //List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 5 && _currentItem.ID == 20)
        {
            var data = Cangddzcszr2v5Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR2V5]"));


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


            var header = Cangddzcszrbt1v5Service.GetAll(new Sql("select * from CANGDDZCSZRBT5")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 6 * 2).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }

                //sum &= 0xFFFF;
                //string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                //List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 5 && _currentItem.ID == 21)
        {
            var data = Cangddzcszr3v5Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR3V5]"));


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


            var header = Cangddzcszrbt1v5Service.GetAll(new Sql("select * from CANGDDZCSZRBT5")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 6 * 2).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }

                //sum &= 0xFFFF;
                //string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                //List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 5 && _currentItem.ID == 22)
        {
            var data = Cangddzcszr4v5Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR4V5]"));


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


            var header = Cangddzcszrbt1v5Service.GetAll(new Sql("select * from CANGDDZCSZRBT5")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 6 * 2).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 5 && _currentItem.ID == 23)
        {
            var data = Cangddzcszr5v5Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR5V5]"));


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


            var header = Cangddzcszrbt1v5Service.GetAll(new Sql("select * from CANGDDZCSZRBT5")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 6 * 2).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 5 && _currentItem.ID == 24)
        {
            var data = Cangddzcszr6v5Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR6V5]"));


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


            var header = Cangddzcszrbt1v5Service.GetAll(new Sql("select * from CANGDDZCSZRBT5")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 6 * 2).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 5 && _currentItem.ID == 25)
        {
            var data = Cangddzcszr7v5Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR7V5]"));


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


            var header = Cangddzcszrbt1v5Service.GetAll(new Sql("select * from CANGDDZCSZRBT5")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 6 * 2).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 5 && _currentItem.ID == 26)
        {
            var data = Cangddzcszr8v5Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR8V5]"));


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


            var header = Cangddzcszrbt1v5Service.GetAll(new Sql("select * from CANGDDZCSZRBT5")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 6 * 2).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 5 && _currentItem.ID == 27)
        {
            var data = Cangddzcszr9v5Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR9V5]"));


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


            var header = Cangddzcszrbt1v5Service.GetAll(new Sql("select * from CANGDDZCSZRBT5")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 6 * 2).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 2 && _currentItem.ID == 1)
        {
            var data = Cangddzcszr1v2Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR1V2]"));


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


            var header = Cangddzcszrbt1v2Service.GetAll(new Sql("select * from CANGDDZCSZRBT2")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = 0000;
            List<string> segs3 = MessageHelper.SplitHexString($"{ljcs}", 2);//计算指令循环次数

            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB1}{header.SJB2}{header.SJB5}{header.SJB6}{builder}";
                //var data2 = $"{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data1.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                //sum = ~sum;
                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 2 && _currentItem.ID == 2)
        {
            var data = Cangddzcszr2v2Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR2V2]"));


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


            var header = Cangddzcszrbt1v2Service.GetAll(new Sql("select * from CANGDDZCSZRBT2")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = 0000;
            List<string> segs3 = MessageHelper.SplitHexString($"{ljcs}", 2);//计算指令循环次数

            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB1}{header.SJB2}{header.SJB5}{header.SJB6}{builder}";
                //var data2 = $"{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data1.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                //sum = ~sum;
                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 2 && _currentItem.ID == 3)
        {
            var data = Cangddzcszr3v2Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR3V2]"));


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


            var header = Cangddzcszrbt1v2Service.GetAll(new Sql("select * from CANGDDZCSZRBT2")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = 0000;
            List<string> segs3 = MessageHelper.SplitHexString($"{ljcs}", 2);//计算指令循环次数

            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB1}{header.SJB2}{header.SJB5}{header.SJB6}{builder}";
                //var data2 = $"{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data1.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                //sum = ~sum;
                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 2 && _currentItem.ID == 4)
        {
            var data = Cangddzcszr4v2Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR4V2]"));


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


            var header = Cangddzcszrbt1v2Service.GetAll(new Sql("select * from CANGDDZCSZRBT2")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = 0000;
            List<string> segs3 = MessageHelper.SplitHexString($"{ljcs}", 2);//计算指令循环次数

            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB1}{header.SJB2}{header.SJB5}{header.SJB6}{builder}";
                //var data2 = $"{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data1.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                //sum = ~sum;
                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 2 && _currentItem.ID == 5)
        {
            var data = Cangddzcszr5v2Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR5V2]"));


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


            var header = Cangddzcszrbt1v2Service.GetAll(new Sql("select * from CANGDDZCSZRBT2")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = 0000;
            List<string> segs3 = MessageHelper.SplitHexString($"{ljcs}", 2);//计算指令循环次数

            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB1}{header.SJB2}{header.SJB5}{header.SJB6}{builder}";
                //var data2 = $"{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data1.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                //sum = ~sum;
                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 2 && _currentItem.ID == 6)
        {
            var data = Cangddzcszr6v2Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR6V2]"));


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


            var header = Cangddzcszrbt1v2Service.GetAll(new Sql("select * from CANGDDZCSZRBT2")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = 0000;
            List<string> segs3 = MessageHelper.SplitHexString($"{ljcs}", 2);//计算指令循环次数

            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB1}{header.SJB2}{header.SJB5}{header.SJB6}{builder}";
                //var data2 = $"{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data1.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                //sum = ~sum;
                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 2 && _currentItem.ID == 7)
        {
            var data = Cangddzcszr7v2Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR7V2]"));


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


            var header = Cangddzcszrbt1v2Service.GetAll(new Sql("select * from CANGDDZCSZRBT2")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = 0000;
            List<string> segs3 = MessageHelper.SplitHexString($"{ljcs}", 2);//计算指令循环次数

            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB1}{header.SJB2}{header.SJB5}{header.SJB6}{builder}";
                //var data2 = $"{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data1.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                //sum = ~sum;
                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 2 && _currentItem.ID == 8)
        {
            var data = Cangddzcszr8v2Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR8V2]"));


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


            var header = Cangddzcszrbt1v2Service.GetAll(new Sql("select * from CANGDDZCSZRBT2")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = 0000;
            List<string> segs3 = MessageHelper.SplitHexString($"{ljcs}", 2);//计算指令循环次数

            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB1}{header.SJB2}{header.SJB5}{header.SJB6}{builder}";
                //var data2 = $"{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data1.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                //sum = ~sum;
                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 2 && _currentItem.ID == 9)
        {
            var data = Cangddzcszr9v2Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR9V2]"));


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


            var header = Cangddzcszrbt1v2Service.GetAll(new Sql("select * from CANGDDZCSZRBT2")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = 0000;
            List<string> segs3 = MessageHelper.SplitHexString($"{ljcs}", 2);//计算指令循环次数

            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB1}{header.SJB2}{header.SJB5}{header.SJB6}{builder}";
                //var data2 = $"{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data1.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                //sum = ~sum;
                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 1 && _currentItem.ID == 28)
        {
            var data = Cangddzcszr1v1Service.GetAll(new Sql("select * from CANGDDZCSZR1V1"));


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


            var header = Cangddzcszrbt1v2Service.GetAll(new Sql("select * from CANGDDZCSZRBT1")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);

            var csfhzcd = (datasegs.Count + 12).ToString("X2").PadLeft(4, '0');
            var zlbcd = (datasegs.Count + 6 - 1).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 1 && _currentItem.ID == 29)
        {
            var data = Cangddzcszr2v1Service.GetAll(new Sql("select * from CANGDDZCSZR2V1"));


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


            var header = Cangddzcszrbt1v2Service.GetAll(new Sql("select * from CANGDDZCSZRBT1")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);

            var csfhzcd = (datasegs.Count + 12).ToString("X2").PadLeft(4, '0');
            var zlbcd = (datasegs.Count + 6 - 1).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 1 && _currentItem.ID == 30)
        {
            var data = Cangddzcszr3v1Service.GetAll(new Sql("select * from CANGDDZCSZR3V1"));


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


            var header = Cangddzcszrbt1v2Service.GetAll(new Sql("select * from CANGDDZCSZRBT1")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);

            var csfhzcd = (datasegs.Count + 12).ToString("X2").PadLeft(4, '0');
            var zlbcd = (datasegs.Count + 6 - 1).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 1 && _currentItem.ID == 31)
        {
            var data = Cangddzcszr4v1Service.GetAll(new Sql("select * from CANGDDZCSZR4V1"));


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


            var header = Cangddzcszrbt1v2Service.GetAll(new Sql("select * from CANGDDZCSZRBT1")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);

            var csfhzcd = (datasegs.Count + 12).ToString("X2").PadLeft(4, '0');
            var zlbcd = (datasegs.Count + 6 - 1).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 1 && _currentItem.ID == 32)
        {
            var data = Cangddzcszr5v1Service.GetAll(new Sql("select * from CANGDDZCSZR5V1"));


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


            var header = Cangddzcszrbt1v2Service.GetAll(new Sql("select * from CANGDDZCSZRBT1")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);

            var csfhzcd = (datasegs.Count + 12).ToString("X2").PadLeft(4, '0');
            var zlbcd = (datasegs.Count + 6 - 1).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 1 && _currentItem.ID == 33)
        {
            var data = Cangddzcszr6v1Service.GetAll(new Sql("select * from CANGDDZCSZR6V1"));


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


            var header = Cangddzcszrbt1v2Service.GetAll(new Sql("select * from CANGDDZCSZRBT1")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);

            var csfhzcd = (datasegs.Count + 12).ToString("X2").PadLeft(4, '0');
            var zlbcd = (datasegs.Count + 6 - 1).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 1 && _currentItem.ID == 34)
        {
            var data = Cangddzcszr7v1Service.GetAll(new Sql("select * from CANGDDZCSZR7V1"));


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


            var header = Cangddzcszrbt1v2Service.GetAll(new Sql("select * from CANGDDZCSZRBT1")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);

            var csfhzcd = (datasegs.Count + 12).ToString("X2").PadLeft(4, '0');
            var zlbcd = (datasegs.Count + 6 - 1).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 1 && _currentItem.ID == 35)
        {
            var data = Cangddzcszr8v1Service.GetAll(new Sql("select * from CANGDDZCSZR8V1"));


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


            var header = Cangddzcszrbt1v2Service.GetAll(new Sql("select * from CANGDDZCSZRBT1")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);

            var csfhzcd = (datasegs.Count + 12).ToString("X2").PadLeft(4, '0');
            var zlbcd = (datasegs.Count + 6 - 1).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 1 && _currentItem.ID == 36)
        {
            var data = Cangddzcszr9v1Service.GetAll(new Sql("select * from CANGDDZCSZR9V1"));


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


            var header = Cangddzcszrbt1v2Service.GetAll(new Sql("select * from CANGDDZCSZRBT1")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);

            var csfhzcd = (datasegs.Count + 12).ToString("X2").PadLeft(4, '0');
            var zlbcd = (datasegs.Count + 6 - 1).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 3 && _currentItem.ID == 37)
        {
            var data = Cangddzcszr1v3Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR1V3]"));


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


            var header = Cangddzcszrbt1v3Service.GetAll(new Sql("select * from CANGDDZCSZRBT3")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 5 * 2).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                //var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var cd = (data.Count * 4 + 2 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }

                //sum &= 0xFFFF;
                //string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                //List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 3 && _currentItem.ID == 38)
        {
            var data = Cangddzcszr2v3Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR2V3]"));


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


            var header = Cangddzcszrbt1v3Service.GetAll(new Sql("select * from CANGDDZCSZRBT3")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 5 * 2).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                //var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var cd = (data.Count * 4 + 2 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }

                //sum &= 0xFFFF;
                //string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                //List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 3 && _currentItem.ID == 39)
        {
            var data = Cangddzcszr3v3Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR3V3]"));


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


            var header = Cangddzcszrbt1v3Service.GetAll(new Sql("select * from CANGDDZCSZRBT3")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 5 * 2).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                //var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var cd = (data.Count * 4 + 2 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }

                //sum &= 0xFFFF;
                //string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                //List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 3 && _currentItem.ID == 40)
        {
            var data = Cangddzcszr4v3Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR4V3]"));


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


            var header = Cangddzcszrbt1v3Service.GetAll(new Sql("select * from CANGDDZCSZRBT3")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 5 * 2).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                //var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var cd = (data.Count * 4 + 2 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }

                //sum &= 0xFFFF;
                //string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                //List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 3 && _currentItem.ID == 41)
        {
            var data = Cangddzcszr5v3Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR5V3]"));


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


            var header = Cangddzcszrbt1v3Service.GetAll(new Sql("select * from CANGDDZCSZRBT3")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 5 * 2).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                //var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var cd = (data.Count * 4 + 2 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }

                //sum &= 0xFFFF;
                //string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                //List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 3 && _currentItem.ID == 42)
        {
            var data = Cangddzcszr6v3Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR6V3]"));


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


            var header = Cangddzcszrbt1v3Service.GetAll(new Sql("select * from CANGDDZCSZRBT3")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 5 * 2).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                //var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var cd = (data.Count * 4 + 2 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }

                //sum &= 0xFFFF;
                //string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                //List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 3 && _currentItem.ID == 43)
        {
            var data = Cangddzcszr7v3Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR7V3]"));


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


            var header = Cangddzcszrbt1v3Service.GetAll(new Sql("select * from CANGDDZCSZRBT3")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 5 * 2).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                //var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var cd = (data.Count * 4 + 2 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }

                //sum &= 0xFFFF;
                //string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                //List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 3 && _currentItem.ID == 44)
        {
            var data = Cangddzcszr8v3Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR8V3]"));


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


            var header = Cangddzcszrbt1v3Service.GetAll(new Sql("select * from CANGDDZCSZRBT3")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 5 * 2).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                //var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var cd = (data.Count * 4 + 2 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }

                //sum &= 0xFFFF;
                //string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                //List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 6 && _currentItem.ID == 45)
        {


            var data = Cangddzcszr1v6Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR1V6]"));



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


            var header = Cangddzcszrbt1v6Service.GetAll(new Sql("select * from CANGDDZCSZRBT6")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = 0000;
            List<string> segs3 = MessageHelper.SplitHexString($"{ljcs}", 2);//计算指令循环次数

            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB1}{header.SJB2}{header.SJB5}{header.SJB6}{builder}";
                //var data2 = $"{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data1.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                //sum = ~sum;
                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 6 && _currentItem.ID == 46)
        {


            var data = Cangddzcszr2v6Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR2V6]"));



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


            var header = Cangddzcszrbt1v6Service.GetAll(new Sql("select * from CANGDDZCSZRBT6")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = 0000;
            List<string> segs3 = MessageHelper.SplitHexString($"{ljcs}", 2);//计算指令循环次数

            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB1}{header.SJB2}{header.SJB5}{header.SJB6}{builder}";
                //var data2 = $"{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data1.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                //sum = ~sum;
                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 6 && _currentItem.ID == 47)
        {

            var data = Cangddzcszr3v6Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR3V6]"));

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


            var header = Cangddzcszrbt1v6Service.GetAll(new Sql("select * from CANGDDZCSZRBT6")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = 0000;
            List<string> segs3 = MessageHelper.SplitHexString($"{ljcs}", 2);//计算指令循环次数

            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB1}{header.SJB2}{header.SJB5}{header.SJB6}{builder}";
                //var data2 = $"{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data1.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                //sum = ~sum;
                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 6 && _currentItem.ID == 48)
        {

            var data = Cangddzcszr4v6Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR4V6]"));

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


            var header = Cangddzcszrbt1v6Service.GetAll(new Sql("select * from CANGDDZCSZRBT6")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = 0000;
            List<string> segs3 = MessageHelper.SplitHexString($"{ljcs}", 2);//计算指令循环次数

            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB1}{header.SJB2}{header.SJB5}{header.SJB6}{builder}";
                //var data2 = $"{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data1.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                //sum = ~sum;
                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 6 && _currentItem.ID == 49)
        {

            var data = Cangddzcszr5v6Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR5V6]"));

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


            var header = Cangddzcszrbt1v6Service.GetAll(new Sql("select * from CANGDDZCSZRBT6")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = 0000;
            List<string> segs3 = MessageHelper.SplitHexString($"{ljcs}", 2);//计算指令循环次数

            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB1}{header.SJB2}{header.SJB5}{header.SJB6}{builder}";
                //var data2 = $"{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data1.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                //sum = ~sum;
                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 6 && _currentItem.ID == 50)
        {

            var data = Cangddzcszr6v6Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR6V6]"));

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


            var header = Cangddzcszrbt1v6Service.GetAll(new Sql("select * from CANGDDZCSZRBT6")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = 0000;
            List<string> segs3 = MessageHelper.SplitHexString($"{ljcs}", 2);//计算指令循环次数

            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB1}{header.SJB2}{header.SJB5}{header.SJB6}{builder}";
                //var data2 = $"{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data1.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                //sum = ~sum;
                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 6 && _currentItem.ID == 51)
        {

            var data = Cangddzcszr7v6Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR7V6]"));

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


            var header = Cangddzcszrbt1v6Service.GetAll(new Sql("select * from CANGDDZCSZRBT6")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = 0000;
            List<string> segs3 = MessageHelper.SplitHexString($"{ljcs}", 2);//计算指令循环次数

            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB1}{header.SJB2}{header.SJB5}{header.SJB6}{builder}";
                //var data2 = $"{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data1.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                //sum = ~sum;
                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 6 && _currentItem.ID == 52)
        {

            var data = Cangddzcszr8v6Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR8V6]"));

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


            var header = Cangddzcszrbt1v6Service.GetAll(new Sql("select * from CANGDDZCSZRBT6")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = 0000;
            List<string> segs3 = MessageHelper.SplitHexString($"{ljcs}", 2);//计算指令循环次数

            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB1}{header.SJB2}{header.SJB5}{header.SJB6}{builder}";
                //var data2 = $"{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data1.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                //sum = ~sum;
                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 6 && _currentItem.ID == 53)
        {

            var data = Cangddzcszr9v6Service.GetAll(new Sql("select * from [dbo].[CANGDDZCSZR9V6]"));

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


            var header = Cangddzcszrbt1v6Service.GetAll(new Sql("select * from CANGDDZCSZRBT6")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = 0000;
            List<string> segs3 = MessageHelper.SplitHexString($"{ljcs}", 2);//计算指令循环次数

            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {
                var cd = (data.Count * 4 + 3 * 2 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB1}{header.SJB2}{header.SJB5}{header.SJB6}{builder}";
                //var data2 = $"{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data1.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                //sum = ~sum;
                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);





                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 9 && _currentItem.ID == 54)
        {
            var data = Cangddzcszr1v9Service.GetAll(new Sql("select * from CANGDDZCSZR1V9"));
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

            var header = Cangddzcszrbt1v9Service.GetAll(new Sql("select * from CANGDDZCSZRBT9")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);

            var csfhzcd = (datasegs.Count + 12).ToString("X2").PadLeft(4, '0');
            var zlbcd = (datasegs.Count + 6 - 1).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);


                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 9 && _currentItem.ID == 55)
        {
            var data = Cangddzcszr2v9Service.GetAll(new Sql("select * from CANGDDZCSZR2V9"));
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

            var header = Cangddzcszrbt1v9Service.GetAll(new Sql("select * from CANGDDZCSZRBT9")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);

            var csfhzcd = (datasegs.Count + 12).ToString("X2").PadLeft(4, '0');
            var zlbcd = (datasegs.Count + 6 - 1).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);


                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 9 && _currentItem.ID == 56)
        {
            var data = Cangddzcszr3v9Service.GetAll(new Sql("select * from CANGDDZCSZR3V9"));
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

            var header = Cangddzcszrbt1v9Service.GetAll(new Sql("select * from CANGDDZCSZRBT9")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);

            var csfhzcd = (datasegs.Count + 12).ToString("X2").PadLeft(4, '0');
            var zlbcd = (datasegs.Count + 6 - 1).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);


                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 9 && _currentItem.ID == 57)
        {
            var data = Cangddzcszr4v9Service.GetAll(new Sql("select * from CANGDDZCSZR4V9"));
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

            var header = Cangddzcszrbt1v9Service.GetAll(new Sql("select * from CANGDDZCSZRBT9")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);

            var csfhzcd = (datasegs.Count + 12).ToString("X2").PadLeft(4, '0');
            var zlbcd = (datasegs.Count + 6 - 1).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);


                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 9 && _currentItem.ID == 58)
        {
            var data = Cangddzcszr5v9Service.GetAll(new Sql("select * from CANGDDZCSZR5V9"));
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

            var header = Cangddzcszrbt1v9Service.GetAll(new Sql("select * from CANGDDZCSZRBT9")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);

            var csfhzcd = (datasegs.Count + 12).ToString("X2").PadLeft(4, '0');
            var zlbcd = (datasegs.Count + 6 - 1).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);


                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 9 && _currentItem.ID == 59)
        {
            var data = Cangddzcszr6v9Service.GetAll(new Sql("select * from CANGDDZCSZR6V9"));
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

            var header = Cangddzcszrbt1v9Service.GetAll(new Sql("select * from CANGDDZCSZRBT9")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);

            var csfhzcd = (datasegs.Count + 12).ToString("X2").PadLeft(4, '0');
            var zlbcd = (datasegs.Count + 6 - 1).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);


                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 9 && _currentItem.ID == 60)
        {
            var data = Cangddzcszr7v9Service.GetAll(new Sql("select * from CANGDDZCSZR7V9"));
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

            var header = Cangddzcszrbt1v9Service.GetAll(new Sql("select * from CANGDDZCSZRBT9")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);

            var csfhzcd = (datasegs.Count + 12).ToString("X2").PadLeft(4, '0');
            var zlbcd = (datasegs.Count + 6 - 1).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);


                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 9 && _currentItem.ID == 61)
        {
            var data = Cangddzcszr8v9Service.GetAll(new Sql("select * from CANGDDZCSZR8V9"));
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

            var header = Cangddzcszrbt1v9Service.GetAll(new Sql("select * from CANGDDZCSZRBT9")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);

            var csfhzcd = (datasegs.Count + 12).ToString("X2").PadLeft(4, '0');
            var zlbcd = (datasegs.Count + 6 - 1).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);


                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 9 && _currentItem.ID == 62)
        {
            var data = Cangddzcszr9v9Service.GetAll(new Sql("select * from CANGDDZCSZR9V9"));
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

            var header = Cangddzcszrbt1v9Service.GetAll(new Sql("select * from CANGDDZCSZRBT9")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);

            var csfhzcd = (datasegs.Count + 12).ToString("X2").PadLeft(4, '0');
            var zlbcd = (datasegs.Count + 6 - 1).ToString("X2").PadLeft(4, '0');
            var zlcd = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');


            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{zlbcd}{header.SJB5}{header.SJB6}{zlcd}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }


                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);


                var data3 = data1 + sumstring[0].ToUpper() + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 7 && _currentItem.ID == 63)
        {
            var data = Cangddzcszr1v7Service.GetAll(new Sql("select * from CANGDDZCSZR1V7"));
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

            var header = Cangddzcszrbt1v7Service.GetAll(new Sql("select * from CANGDDZCSZRBT7")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');

            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB2}{header.SJB3}{header.SJB4}{header.SJB5}{header.SJB6}{header.SJB7}{builder}";
                var data2 = $"{csfhzcd}{header.SJB2}{header.SJB3}{header.SJB4}{header.SJB5}{header.SJB6}{header.SJB7}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }

                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);


                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}00{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 7 && _currentItem.ID == 64)
        {
            var data = Cangddzcszr2v7Service.GetAll(new Sql("select * from CANGDDZCSZR2V7"));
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

            var header = Cangddzcszrbt1v7Service.GetAll(new Sql("select * from CANGDDZCSZRBT7")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');

            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB2}{header.SJB3}{header.SJB4}{header.SJB5}{header.SJB6}{header.SJB7}{builder}";
                var data2 = $"{csfhzcd}{header.SJB2}{header.SJB3}{header.SJB4}{header.SJB5}{header.SJB6}{header.SJB7}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }

                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);


                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}00{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 7 && _currentItem.ID == 68)
        {
            var data = Cangddzcszr6v7Service.GetAll(new Sql("select * from CANGDDZCSZR6V7"));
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

            var header = Cangddzcszrbt1v7Service.GetAll(new Sql("select * from CANGDDZCSZRBT7")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');

            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB2}{header.SJB3}{header.SJB4}{header.SJB5}{header.SJB6}{header.SJB7}{builder}";
                var data2 = $"{csfhzcd}{header.SJB2}{header.SJB3}{header.SJB4}{header.SJB5}{header.SJB6}{header.SJB7}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }

                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);


                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}00{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 7 && _currentItem.ID == 69)
        {
            var data = Cangddzcszr7v7Service.GetAll(new Sql("select * from CANGDDZCSZR7V7"));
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

            var header = Cangddzcszrbt1v7Service.GetAll(new Sql("select * from CANGDDZCSZRBT7")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');

            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB2}{header.SJB3}{header.SJB4}{header.SJB5}{header.SJB6}{header.SJB7}{builder}";
                var data2 = $"{csfhzcd}{header.SJB2}{header.SJB3}{header.SJB4}{header.SJB5}{header.SJB6}{header.SJB7}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }

                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);


                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}00{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 7 && _currentItem.ID == 70)
        {
            var data = Cangddzcszr8v7Service.GetAll(new Sql("select * from CANGDDZCSZR8V7"));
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

            var header = Cangddzcszrbt1v7Service.GetAll(new Sql("select * from CANGDDZCSZRBT7")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');

            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB2}{header.SJB3}{header.SJB4}{header.SJB5}{header.SJB6}{header.SJB7}{builder}";
                var data2 = $"{csfhzcd}{header.SJB2}{header.SJB3}{header.SJB4}{header.SJB5}{header.SJB6}{header.SJB7}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }

                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);


                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}00{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 7 && _currentItem.ID == 71)
        {
            var data = Cangddzcszr9v7Service.GetAll(new Sql("select * from CANGDDZCSZR9V7"));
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

            var header = Cangddzcszrbt1v7Service.GetAll(new Sql("select * from CANGDDZCSZRBT7")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 6).ToString("X2").PadLeft(4, '0');

            if (header != null)
            {

                var cd = (data.Count * 4 - 1).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.SJB2}{header.SJB3}{header.SJB4}{header.SJB5}{header.SJB6}{header.SJB7}{builder}";
                var data2 = $"{csfhzcd}{header.SJB2}{header.SJB3}{header.SJB4}{header.SJB5}{header.SJB6}{header.SJB7}{builder}";
                List<string> stringarry3 = MessageHelper.SplitHexString(data2.Replace(" ", ""), 2);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }

                sum &= 0xFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);


                var data3 = data1 + sumstring[1].ToUpper();
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}00{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }


        else if (_selectedCandaItem == 11 && _currentItem.ID == 72)
        {
            var data = Cangddzcszr1v11Service.GetAll(new Sql("select * from CANGDDZCSZR1V11"));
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

            var header = Cangddzcszrbt1v11Service.GetAll(new Sql("select * from CANGDDZCSZRBT11")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 14).ToString("X2").PadLeft(4, '0');

            if (header != null)
            {

                var cd = (data.Count * 4 + 6 - 1).ToString("X2").PadLeft(4, '0');
                var cscd = (data.Count * 4).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{cscd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{cscd}{builder}";
                // 计算 messagejyh 的 CRC16 值
                var data4 = MessageHelper.ConvertFromString(data2);
                var crc = MessageHelper.CRC16(data4, data4.Length);

                // 10 进制 crc 转换成 hex 字符串
                var sum = string.Join("", MessageHelper.SplitHexString(crc.ToString("X2"), 2));


                var data3 = data1 + sum;
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 11 && _currentItem.ID == 73)
        {
            var data = Cangddzcszr2v11Service.GetAll(new Sql("select * from CANGDDZCSZR2V11"));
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

            var header = Cangddzcszrbt1v11Service.GetAll(new Sql("select * from CANGDDZCSZRBT11")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 14).ToString("X2").PadLeft(4, '0');

            if (header != null)
            {

                var cd = (data.Count * 4 + 6 - 1).ToString("X2").PadLeft(4, '0');
                var cscd = (data.Count * 4).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{cscd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{cscd}{builder}";
                // 计算 messagejyh 的 CRC16 值
                var data4 = MessageHelper.ConvertFromString(data2);
                var crc = MessageHelper.CRC16(data4, data4.Length);

                // 10 进制 crc 转换成 hex 字符串
                var sum = string.Join("", MessageHelper.SplitHexString(crc.ToString("X2"), 2));


                var data3 = data1 + sum;
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 11 && _currentItem.ID == 74)
        {
            var data = Cangddzcszr3v11Service.GetAll(new Sql("select * from CANGDDZCSZR3V11"));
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

            var header = Cangddzcszrbt1v11Service.GetAll(new Sql("select * from CANGDDZCSZRBT11")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 14).ToString("X2").PadLeft(4, '0');

            if (header != null)
            {

                var cd = (data.Count * 4 + 6 - 1).ToString("X2").PadLeft(4, '0');
                var cscd = (data.Count * 4).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{cscd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{cscd}{builder}";
                // 计算 messagejyh 的 CRC16 值
                var data4 = MessageHelper.ConvertFromString(data2);
                var crc = MessageHelper.CRC16(data4, data4.Length);

                // 10 进制 crc 转换成 hex 字符串
                var sum = string.Join("", MessageHelper.SplitHexString(crc.ToString("X2"), 2));


                var data3 = data1 + sum;
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 11 && _currentItem.ID == 75)
        {
            var data = Cangddzcszr4v11Service.GetAll(new Sql("select * from CANGDDZCSZR4V11"));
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

            var header = Cangddzcszrbt1v11Service.GetAll(new Sql("select * from CANGDDZCSZRBT11")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 14).ToString("X2").PadLeft(4, '0');

            if (header != null)
            {

                var cd = (data.Count * 4 + 6 - 1).ToString("X2").PadLeft(4, '0');
                var cscd = (data.Count * 4).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{cscd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{cscd}{builder}";
                // 计算 messagejyh 的 CRC16 值
                var data4 = MessageHelper.ConvertFromString(data2);
                var crc = MessageHelper.CRC16(data4, data4.Length);

                // 10 进制 crc 转换成 hex 字符串
                var sum = string.Join("", MessageHelper.SplitHexString(crc.ToString("X2"), 2));


                var data3 = data1 + sum;
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 11 && _currentItem.ID == 76)
        {
            var data = Cangddzcszr5v11Service.GetAll(new Sql("select * from CANGDDZCSZR5V11"));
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

            var header = Cangddzcszrbt1v11Service.GetAll(new Sql("select * from CANGDDZCSZRBT11")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 14).ToString("X2").PadLeft(4, '0');

            if (header != null)
            {

                var cd = (data.Count * 4 + 6 - 1).ToString("X2").PadLeft(4, '0');
                var cscd = (data.Count * 4).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{cscd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{cscd}{builder}";
                // 计算 messagejyh 的 CRC16 值
                var data4 = MessageHelper.ConvertFromString(data2);
                var crc = MessageHelper.CRC16(data4, data4.Length);

                // 10 进制 crc 转换成 hex 字符串
                var sum = string.Join("", MessageHelper.SplitHexString(crc.ToString("X2"), 2));


                var data3 = data1 + sum;
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 11 && _currentItem.ID == 77)
        {
            var data = Cangddzcszr6v11Service.GetAll(new Sql("select * from CANGDDZCSZR6V11"));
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

            var header = Cangddzcszrbt1v11Service.GetAll(new Sql("select * from CANGDDZCSZRBT11")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 14).ToString("X2").PadLeft(4, '0');

            if (header != null)
            {

                var cd = (data.Count * 4 + 6 - 1).ToString("X2").PadLeft(4, '0');
                var cscd = (data.Count * 4).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{cscd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{cscd}{builder}";
                // 计算 messagejyh 的 CRC16 值
                var data4 = MessageHelper.ConvertFromString(data2);
                var crc = MessageHelper.CRC16(data4, data4.Length);

                // 10 进制 crc 转换成 hex 字符串
                var sum = string.Join("", MessageHelper.SplitHexString(crc.ToString("X2"), 2));


                var data3 = data1 + sum;
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 11 && _currentItem.ID == 78)
        {
            var data = Cangddzcszr7v11Service.GetAll(new Sql("select * from CANGDDZCSZR7V11"));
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

            var header = Cangddzcszrbt1v11Service.GetAll(new Sql("select * from CANGDDZCSZRBT11")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 14).ToString("X2").PadLeft(4, '0');

            if (header != null)
            {

                var cd = (data.Count * 4 + 6 - 1).ToString("X2").PadLeft(4, '0');
                var cscd = (data.Count * 4).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{cscd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{cscd}{builder}";
                // 计算 messagejyh 的 CRC16 值
                var data4 = MessageHelper.ConvertFromString(data2);
                var crc = MessageHelper.CRC16(data4, data4.Length);

                // 10 进制 crc 转换成 hex 字符串
                var sum = string.Join("", MessageHelper.SplitHexString(crc.ToString("X2"), 2));


                var data3 = data1 + sum;
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 11 && _currentItem.ID == 79)
        {
            var data = Cangddzcszr8v11Service.GetAll(new Sql("select * from CANGDDZCSZR8V11"));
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

            var header = Cangddzcszrbt1v11Service.GetAll(new Sql("select * from CANGDDZCSZRBT11")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 14).ToString("X2").PadLeft(4, '0');

            if (header != null)
            {

                var cd = (data.Count * 4 + 6 - 1).ToString("X2").PadLeft(4, '0');
                var cscd = (data.Count * 4).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{cscd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{cscd}{builder}";
                // 计算 messagejyh 的 CRC16 值
                var data4 = MessageHelper.ConvertFromString(data2);
                var crc = MessageHelper.CRC16(data4, data4.Length);

                // 10 进制 crc 转换成 hex 字符串
                var sum = string.Join("", MessageHelper.SplitHexString(crc.ToString("X2"), 2));


                var data3 = data1 + sum;
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }
        else if (_selectedCandaItem == 11 && _currentItem.ID == 80)
        {
            var data = Cangddzcszr9v11Service.GetAll(new Sql("select * from CANGDDZCSZR9V11"));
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

            var header = Cangddzcszrbt1v11Service.GetAll(new Sql("select * from CANGDDZCSZRBT11")).FirstOrDefault(i => i.XYID == _selectedCandaItem && i.XXID == _currentItem.ID);

            List<string> datasegs = MessageHelper.SplitHexString($"{builder}", 2);//计算指令数据个数


            var ljcs = Convert.ToString(header.LJJS).PadLeft(3, '0');
            List<string> segs3 = MessageHelper.SplitHexString($"{header.JSBS}{ljcs}", 2);//计算指令循环次数
            ljcs = string.Join("", segs3);
            var csfhzcd = (datasegs.Count + 14).ToString("X2").PadLeft(4, '0');

            if (header != null)
            {

                var cd = (data.Count * 4 + 6 - 1).ToString("X2").PadLeft(4, '0');
                var cscd = (data.Count * 4).ToString("X2").PadLeft(4, '0');
                var data1 = $"{csfhzcd}{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{cscd}{builder}";
                var data2 = $"{header.YYBS}{ljcs}{cd}{header.SJB5}{header.SJB6}{cscd}{builder}";
                // 计算 messagejyh 的 CRC16 值
                var data4 = MessageHelper.ConvertFromString(data2);
                var crc = MessageHelper.CRC16(data4, data4.Length);

                // 10 进制 crc 转换成 hex 字符串
                var sum = string.Join("", MessageHelper.SplitHexString(crc.ToString("X2"), 2));


                var data3 = data1 + sum;
                var t = data3.Length % 16;

                var segs = MessageHelper.SplitHexString(data3, 16);// 按照16个字符切割
                int segs1 = segs.Count;//
                _currentItem.ZLZB = "";
                var zlzbysz = "";

                for (var index = 0; index < segs.Count; index++)
                {

                    var seg = segs[index].PadRight(16, '0');
                    var seg1 = segs[index].Length / 2;
                    var xlid = "";
                    if (index == 0)
                    {
                        xlid = $"{header.ID1}";
                    }

                    else if (index + 1 == segs1)
                    {
                        xlid = $"{header.ID3}";

                    }
                    else
                    {
                        xlid = $"{header.ID2}";
                    }

                    zlzbysz += $"{header.CANS}{seg1}{header.KSZT}{xlid}{seg}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(zlzbysz, 2);

                _value = string.Join(" ", sumstring2);
                _currentItem.ZLZB = _value;
            }

        }


        if (!string.IsNullOrEmpty(_value))
        {
            var data = _value;
            var segs = new List<string>();
            while (data.Length >= 38)
            {
                segs.Add(data[..38]);

                data = data[38..].Trim();
            }
            _showValue = string.Join('\n', segs);
        }
    }

    private void OnToggleMark(Can3v2Entity entity)
    {
        entity.SFSC = !entity.SFSC;
        //Can3v2Service.UpdateMark(entity.ID, entity.SFSC);
        StateHasChanged();
    }

    private void ActiveEntity(Can3v2Entity entity)
    {
        _currentItem = entity;
        _value = string.Empty;
        _showValue = string.Empty;
    }

    private Task<bool> OnSaveAsync(Can3v2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Can3v2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Can3v2Entity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from CANGDDZCSZRCD");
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
        var items = Can3v2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        Data = items.Items;

        var ret = new QueryData<Can3v2Entity>()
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


    private async Task ExportExcelAsync(ITableExportContext<Can3v2Entity> context)
    {
        var sql = new Sql(" SELECT * from CANGDDZCSZRCD ");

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

        var data = Can3v2Service.GetAll(sql);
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

            var ret = await ExcelExport.ExportAsync(data, TableCan3v2.Columns, $"CANGDDZCSZRCD-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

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
            await DownloadService.DownloadFromStreamAsync($"CANGDDZCSZRCD-{DateTime.Now:yyyyMMddHHmmss}.csv", stream);
            await ToastService.Information("文件下载", "下载成功");
            stream.Close();
        }
        else
        {
            await ToastService.Information("文件下载", "请先查询数据");
        }
    }
    private string FileName => $"CANGDDZCSZRCD-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
}






