// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;
using BootstrapClient.Web.Shared.Utils;
using PetaPoco;
using System.Data;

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
    [Inject]
    [NotNull]
    private ICanda1? Canda1Service { get; set; }
    [Inject]
    [NotNull]
    private ICanda2? Canda2Service { get; set; }
    [Inject]
    [NotNull]
    private ICanda3? Canda3Service { get; set; }



    [Inject]
    [NotNull]
    private IBdda1? Bdda1Service { get; set; }




    [Inject]
    [NotNull]
    private ICanlanpz1? Canlanpz1Service { get; set; }





    [NotNull]
    private Table<Can3v1Entity>? TableCan3v1 { get; set; }

    private List<Can3v1Entity> _items = new();

    private Can3v1Entity? _currentItem;

    private string? GetItemClassString(Can3v1Entity item) => CssBuilder.Default("can-item")
        .AddClass("active", _currentItem == item)
        .Build();

    private string? _value;


    private List<SelectedItem> _candaItems = [];

    private SelectedItem _selectedCandaItem;

    private List<SelectedItem> _canda2Items = [];

    private SelectedItem _selectedCanda2Item;

    private List<SelectedItem> _canda3Items = [];

    private SelectedItem _selectedCanda3Item;


    private List<SelectedItem> _ssdaItems = [];

    private SelectedItem _selectedSsdaItem;


    private List<SelectedItem> _canpackItems = [];

    private SelectedItem _selectedCanpackItem;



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

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        _items = Can3v1Service.GetAll(new Sql(" SELECT * from CANZLPZ "));
        _currentItem = _items.FirstOrDefault();
        _zlsj = _currentItem?.ZLSJ;
        var items = Canda1Service.GetAllYX(new Sql(" SELECT *  FROM CANDA  where XYYXX=1")).Select(i => new SelectedItem(i.XYBH.ToString(), $"{i.XYMC}（{i.XYBH}-{i.DABH}-{i.XYMS}）"));
        if (items.Any())
        {
            _candaItems.AddRange(items);
            _selectedCandaItem = items.First();
        }

        var ssitems = Bdda1Service.GetAll().Select(i => new SelectedItem(i.DABH.ToString(), $"{i.CPMC}（{i.CPDH}-{i.CPBM}）"));
        if (ssitems.Any())
        {
            _ssdaItems.AddRange(ssitems);
            _selectedSsdaItem = ssitems.First();
        }
        var tlqitems = Canda2Service.GetAll().Select(i => new SelectedItem(i.DABH.ToString(), $"{i.TLQMC}（{i.TLQLX}-{i.TLQBH}）"));
        if (tlqitems.Any())
        {
            _canda2Items.AddRange(tlqitems);
            _selectedCanda2Item = tlqitems.First();
        }
        var ppcuitems = Canda3Service.GetAll().Select(i => new SelectedItem(i.DABH.ToString(), $"{i.PPCUMC}（{i.PPCULX}-{i.PPCUBH}）"));
        if (tlqitems.Any())
        {
            _canda3Items.AddRange(ppcuitems);
            _selectedCanda3Item = ppcuitems.First();
        }



        var groups = Canlanpz1Service.GetAll().Select(i => new SelectedItem(i.CANPFZ.ToString(), $"{i.CANIP}")).DistinctBy(i => i.Value);

        if (groups.Any())
        {
            _canpackItems.AddRange(groups);//获取can分组
            _selectedCanpackItem = groups.First();
        }

        _canLanConfigs.AddRange(Canlanpz1.GetAll());
    }

    private Task OnGroupSelectedItemChanged(SelectedItem item)
    {
        _selectedCanpackItem = item;
        StateHasChanged();
        return Task.CompletedTask;
    }

    private Task OnSelectedItemChanged(SelectedItem item)
    {
        _selectedCandaItem = item;
        StateHasChanged();
        return Task.CompletedTask;
    }

    private bool _canRunning;

    private async Task OnClickStartButton(Canlanpz1Entity item) //连接串口
    {
        await CanService.ConnectAsync(item, _selectedCandaItem.Value);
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
        OnClickCompound();
        item.ZLZB = _value;
    }

    private async Task OnClickSend(Can3v1Entity item)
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
            Can3v1Service.UpdateCount(item.ID, item.ZLLJCS);

            if (!string.IsNullOrEmpty(item.ZLZB))//发送数据值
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

    private string searchText = "";
    private string searchText8v1 = "";
    private string searchText8v2 = "";

    private void OnReset()
    {
        searchText = "";
        StateHasChanged();
    }

    private void OnSearch()
    {
        StateHasChanged();
    }
    private void OnReset8v1()
    {
        searchText8v1 = "";
        StateHasChanged();
    }

    private void OnSearch8v1()
    {
        StateHasChanged();
    }

    private void OnReset8v2()
    {
        searchText8v2 = "";
        StateHasChanged();
    }

    private void OnSearch8v2()
    {
        StateHasChanged();
    }


    private static string? GetMarkClassString(bool bookMark) => CssBuilder.Default("fa-star")
        .AddClass("fa-solid text-warning", bookMark)
        .AddClass("fa-regular", !bookMark)
        .Build();

    private List<Can3v1Entity> GetFilterItems()
    {
        var items = _items.Where(i => i.XYBH == _selectedCandaItem.Value);
        if (!string.IsNullOrEmpty(searchText))
        {
            items = items.Where(i => (i.ZLDH?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false) || (i.ZLMC?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false) || (i.ABCHANNEL?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false));
        }
        return items.ToList();
    }

    private List<Can3v1Entity> GetFilterItemsC()
    {
        var items = _items.Where(i => i.XYBH == _selectedCandaItem.Value && i.SFSC);
        return items.ToList();
    }

    private List<Can3v1Entity> GetFilterItemsA()
    {
        var items = _items.Where(i => i.XYBH == _selectedCandaItem.Value && i.ABCHANNEL == "A");

        if (!string.IsNullOrEmpty(searchText8v1))
        {
            items = items.Where(i => (i.ZLDH?.Contains(searchText8v1, StringComparison.OrdinalIgnoreCase) ?? false) || (i.ZLMC?.Contains(searchText8v1, StringComparison.OrdinalIgnoreCase) ?? false));
        }
        return items.ToList();
    }

    private List<Can3v1Entity> GetFilterItemsB()
    {
        var items = _items.Where(i => i.XYBH == _selectedCandaItem.Value && i.ABCHANNEL == "B");

        if (!string.IsNullOrEmpty(searchText8v2))
        {
            items = items.Where(i => (i.ZLDH?.Contains(searchText8v2, StringComparison.OrdinalIgnoreCase) ?? false) || (i.ZLMC?.Contains(searchText8v2, StringComparison.OrdinalIgnoreCase) ?? false));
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

    private void OnClickStopLoopSend(Can3v1Entity item)
    {
        CanService.StopLoopSend(item);
    }

    private void OnClickClean() => CanService.Clear();

    private void OnResetTimeout() => CanService.ResetTimeout();

    private string _showValue = "";

    private Task UpdateLJ(bool v)
    {
        if (_currentItem == null)
        {
            return Task.CompletedTask;
        }

        if (v)
        {
            _currentItem.SFKQLJ = true;
        }
        else
        {
            _currentItem.SFKQLJ = false;
        }
        Can3v1Service.UpdateLJ(_currentItem.ID, _currentItem.SFKQLJ);
        return Task.CompletedTask;
    }

    private Task UpdateMode(bool v)
    {
        if (_currentItem == null)
        {
            return Task.CompletedTask;
        }

        if (v)
        {
            _currentItem.CANMODE = true;
        }
        else
        {
            _currentItem.CANMODE = false;
        }
        Can3v1Service.UpdateMode(_currentItem.ID, _currentItem.CANMODE);
        return Task.CompletedTask;
    }



    private string? _zlsj;

    private void OnClickCompound()
    {
        if (_currentItem == null)
        {
            return;
        }


        var zlcd = _currentItem.ZLCD;
        var kqjs = _currentItem.SFKQLJ;
        var xybh = _currentItem.XYBH;
        var canfhid1 = _currentItem.CANFHID1;

        //var zlsjz = _currentItem.ZLSJ.Substring(3, 1);
        var zlsj = _zlsj ?? "0";
        if (!zlsj.Contains(" "))
        {
            if (zlcd == "08")
            {
                int d = Convert.ToInt32(zlsj);
                zlsj = d.ToString("X2").ToUpper().PadLeft(8, '0');
                List<string> segs1 = MessageHelper.SplitHexString($"{zlsj}", 2);
                zlsj = string.Join(" ", segs1);
            }
            else
            {
                int d = Convert.ToInt32(zlsj);
                zlsj = d.ToString("X2").ToUpper().PadLeft(4, '0');
                List<string> segs1 = MessageHelper.SplitHexString($"{zlsj}", 2);
                zlsj = string.Join(" ", segs1);
            }

        }






        if (zlcd == "02")
        {
            if (xybh == "7")
            {
                var message = "82" + " 00 " + _currentItem.CANID + " 00 " + _currentItem.ZLDM;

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
                //_value = message + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper();
                _value = message;
            }
            else if (xybh == "11")
            {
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





                _value = message;
            }
            else
            {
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
                //_value = message + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper();
                _value = message;
            }

        }

        else if (zlcd == "88")
        {
            if (xybh == "8")
            {

                var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(2, '0');
                var message = _currentItem.ZLCD + " " + _currentItem.CANID + " " + _currentItem.ZLDM + " " + zlsj;

                if (!string.IsNullOrEmpty(_currentItem.ZLSJ))
                {
                    message = $"{message}";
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
                _value = message;

            }
            else if (xybh == "10")
            {

                var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(2, '0');
                var message = _currentItem.ZLCD + " " + _currentItem.CANID + " " + _currentItem.ZLDM + " " + zlsj;

                if (!string.IsNullOrEmpty(_currentItem.ZLSJ))
                {
                    message = $"{message}";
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
                _value = message;

            }





        }

        else if (zlcd == "03")
        {
            if (xybh == "2" || xybh == "6")
            {
                if (!zlsj.Contains(' ') && int.TryParse(zlsj, out var d))
                {
                    zlsj = d.ToString("X2");
                }
                zlsj = string.Join(' ', MessageHelper.SplitHexString(zlsj.Replace(" ", "").PadLeft(4, '0'), 2));

                var message = "04 00 00 " + _currentItem.CANID + " " + _currentItem.APID + " " + _currentItem.ZLDM + " " + zlsj + " 00 00 00 00";

                _value = message;
            }
            else if (xybh == "7")
            {
                if (!zlsj.Contains(' ') && int.TryParse(zlsj, out var d))
                {
                    zlsj = d.ToString("X2");
                }
                zlsj = string.Join(' ', MessageHelper.SplitHexString(zlsj.Replace(" ", "").PadLeft(4, '0'), 2));


                var message = "83" + " 00 " + _currentItem.CANID + " 00 " + _currentItem.APID + " " + _currentItem.ZLDM + " " + zlsj;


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
                //_value = message + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper();
                _value = message;
            }

        }
        else if (zlcd == "04")
        {
            if (xybh == "3")
            {

                if (!zlsj.Contains(' ') && int.TryParse(zlsj, out var d))
                {
                    zlsj = d.ToString("X2");
                }
                zlsj = string.Join(' ', MessageHelper.SplitHexString(zlsj.Replace(" ", "").PadLeft(4, '0'), 2));

                var message = "06 00 00 " + _currentItem.CANID + " " + _currentItem.APID + " " + _currentItem.ZLDM + " " + zlsj + " 00 00 00 00 ";


                _value = message;

            }
            else if (xybh == "7")
            {
                if (!zlsj.Contains(' ') && int.TryParse(zlsj, out var d))
                {
                    zlsj = d.ToString("X2");
                }
                zlsj = string.Join(' ', MessageHelper.SplitHexString(zlsj.Replace(" ", "").PadLeft(4, '0'), 2));


                var message = "84" + " 00 " + _currentItem.CANID + " 00 " + _currentItem.APID + " " + _currentItem.ZLDM + " " + zlsj;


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
                //_value = message + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper();
                _value = message;
            }
        }
        else if (zlcd == "05")
        {
            if (xybh == "2" || xybh == "6")
            {

                if (!zlsj.Contains(' ') && int.TryParse(zlsj, out var d))
                {
                    zlsj = d.ToString("X2");
                }
                zlsj = string.Join(' ', MessageHelper.SplitHexString(zlsj.Replace(" ", "").PadLeft(4, '0'), 2));

                var message = "06 00 00 " + _currentItem.CANID + " " + _currentItem.APID + " " + _currentItem.ZLDM + " 00 00 " + zlsj + " 00 00";


                _value = message;

            }
            else if (xybh == "7")
            {
                if (!zlsj.Contains(' ') && int.TryParse(zlsj, out var d))
                {
                    zlsj = d.ToString("X2");
                }
                zlsj = string.Join(' ', MessageHelper.SplitHexString(zlsj.Replace(" ", "").PadLeft(4, '0'), 2));


                var message = "85" + " 00 " + _currentItem.CANID + " 00 " + _currentItem.APID + " " + _currentItem.ZLDM + " " + zlsj;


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
                //_value = message + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper();
                _value = message;
            }

        }

        else if (zlcd == "06")
        {
            if (kqjs)
            {

                if (canfhid1 == "84 00 00 60 72")
                {
                    var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(3, '0');
                    List<string> segs = MessageHelper.SplitHexString($"{_currentItem.ZLBBS}{ljcs}", 2);
                    ljcs = string.Join(" ", segs);
                    var message = _currentItem.CANFHID1 + " " + _currentItem.CANTBZ + " " + _currentItem.CANFSZ + " " + zlsj + " 00 00 00";


                    _value = message;


                }
                else if (canfhid1 == "88 0F 00 60 72")
                {
                    var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(3, '0');
                    List<string> segs = MessageHelper.SplitHexString($"{_currentItem.ZLBBS}{ljcs}", 2);
                    ljcs = string.Join(" ", segs);


                    if (!zlsj.Contains(' ') && int.TryParse(zlsj, out var d))
                    {
                        zlsj = d.ToString("X2");
                    }
                    zlsj = string.Join(' ', MessageHelper.SplitHexString(zlsj.Replace(" ", "").PadLeft(4, '0'), 2));
                    var message = _currentItem.CANFHID1 + " " + _currentItem.CANTBZ + " " + _currentItem.CANFSZ + " " + _currentItem.ZLCD + " " + _currentItem.ZLDM + " 00 00" + " " + _currentItem.CANFHID3 + " " + zlsj;

                    var messagejyh = _currentItem.CANFSZ + " " + _currentItem.ZLCD + " " + _currentItem.ZLDM + " " + zlsj;
                    List<string> stringarry3 = MessageHelper.SplitHexString(messagejyh.Replace(" ", ""), 2);

                    int sum = 0;
                    foreach (string arrayElement in stringarry3)
                    {
                        sum ^= Convert.ToInt16(arrayElement, 16);
                    }

                    sum &= 0xFF;
                    string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(2, '0');
                    List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);


                    _value = message + " " + sumstring[0].ToUpper() + " 00 00 00 00 00";
                }



                else if (xybh == "5")
                {
                    var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(3, '0');
                    List<string> segs = MessageHelper.SplitHexString($"{_currentItem.ZLBBS}{ljcs}", 2);
                    ljcs = string.Join(" ", segs);
                    var csfhzcd = (14).ToString("X2").PadLeft(4, '0');


                    //var zlcd1 = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');
                    List<string> stringarrycsfhzcd = MessageHelper.SplitHexString(csfhzcd.Replace(" ", ""), 2);
                    var stringarrycsfhzcd1 = string.Join(" ", stringarrycsfhzcd);

                    var message = "08" + " 00 00 " + _currentItem.CANFHID1 + " " + stringarrycsfhzcd1 + _currentItem.ZLFHZCD + " " + _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " 08" + " 00 00 " + _currentItem.CANFHID3 + " " + _currentItem.ZLDM + " " + zlsj;
                    var messagejyh = _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " " + _currentItem.ZLDM + " " + zlsj;
                    List<string> stringarry3 = MessageHelper.SplitHexString(messagejyh.Replace(" ", ""), 4);
                    int sum = 0;
                    foreach (string arrayElement in stringarry3)
                    {
                        sum += Convert.ToInt16(arrayElement, 16);
                    }
                    sum = ~sum;
                    sum &= 0xFFFF;
                    string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                    List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                    _value = message + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper();
                }


                else if (xybh == "3")
                {
                    var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(3, '0');
                    List<string> segs = MessageHelper.SplitHexString($"{_currentItem.ZLBBS}{ljcs}", 2);
                    ljcs = string.Join(" ", segs);
                    var csfhzcd = (14).ToString("X2").PadLeft(4, '0');


                    //var zlcd1 = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');
                    List<string> stringarrycsfhzcd = MessageHelper.SplitHexString(csfhzcd.Replace(" ", ""), 2);
                    var stringarrycsfhzcd1 = string.Join(" ", stringarrycsfhzcd);
                    //var message = "08" + " 00 00 " + _currentItem.CANFHID1 + " " + stringarrycsfhzcd1 + _currentItem.ZLFHZCD + " " + _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " 08" + " 00 00 " + _currentItem.CANFHID3 + " " + _currentItem.ZLDM + " " + zlsj;
                    var message = "08" + " 00 00 " + _currentItem.CANFHID1 + " " + _currentItem.ZLFHZCD + " " + _currentItem.APID + " " + "00 00" + " " + _currentItem.ZLBCD + " 06" + " 00 00 " + _currentItem.CANFHID3 + " " + _currentItem.ZLDM + " " + zlsj;
                    var messagejyh = _currentItem.APID + " " + "00 00" + " " + _currentItem.ZLBCD + " " + _currentItem.ZLDM + " " + zlsj;
                    List<string> stringarry3 = MessageHelper.SplitHexString(messagejyh.Replace(" ", ""), 4);
                    int sum = 0;
                    foreach (string arrayElement in stringarry3)
                    {
                        sum += Convert.ToInt16(arrayElement, 16);
                    }
                    sum = ~sum;
                    sum &= 0xFFFF;
                    string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                    List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                    _value = message + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper() + " 00 00";
                }
                else if (xybh == "7")
                {
                    if (!zlsj.Contains(' ') && int.TryParse(zlsj, out var d))
                    {
                        zlsj = d.ToString("X2");
                    }
                    zlsj = string.Join(' ', MessageHelper.SplitHexString(zlsj.Replace(" ", "").PadLeft(4, '0'), 2));


                    var message = "86" + " 00 " + _currentItem.CANID + " 00 " + _currentItem.APID + " " + _currentItem.ZLDM + " " + zlsj;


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
                    //_value = message + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper();
                    _value = message;
                }
                else if (xybh == "11")
                {


                    if (!zlsj.Contains(' ') && int.TryParse(zlsj, out var d))
                    {
                        zlsj = d.ToString("X2");
                    }
                    zlsj = string.Join(' ', MessageHelper.SplitHexString(zlsj.Replace(" ", "").PadLeft(8, '0'), 2));

                    var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(3, '0');
                    List<string> segs = MessageHelper.SplitHexString($"{_currentItem.ZLBBS}{ljcs}", 2);
                    ljcs = string.Join(" ", segs);
                    var message = "08" + " 00 00 " + _currentItem.CANFHID1 + " " + _currentItem.ZLFHZCD + " " + _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " 08" + " 00 00 " + _currentItem.CANFHID3 + " " + _currentItem.ZLDM + " " + zlsj;
                    //需要检验的字符串
                    var messagejyh = _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " " + _currentItem.ZLDM + " " + zlsj;

                    // 计算 messagejyh 的 CRC16 值
                    var data = MessageHelper.ConvertFromHexString(messagejyh);
                    var crc = MessageHelper.CRC16(data, data.Length);

                    // 10 进制 crc 转换成 hex 字符串
                    var sum = string.Join(" ", MessageHelper.SplitHexString(crc.ToString("X2"), 2));

                    _value = message + " " + sum;
                }


                else
                {
                    var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(3, '0');
                    List<string> segs = MessageHelper.SplitHexString($"{_currentItem.ZLBBS}{ljcs}", 2);
                    ljcs = string.Join(" ", segs);
                    var message = "08" + " 00 00 " + _currentItem.CANFHID1 + " " + _currentItem.ZLFHZCD + " " + _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " 08" + " 00 00 " + _currentItem.CANFHID3 + " " + _currentItem.ZLDM + " " + zlsj;
                    var messagejyh = _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " " + _currentItem.ZLDM + " " + zlsj;
                    List<string> stringarry3 = MessageHelper.SplitHexString(messagejyh.Replace(" ", ""), 4);
                    int sum = 0;
                    foreach (string arrayElement in stringarry3)
                    {
                        sum += Convert.ToInt16(arrayElement, 16);
                    }
                    sum = ~sum;
                    sum &= 0xFFFF;
                    string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                    List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                    _value = message + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper();
                }




            }

            else
            {
                var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(3, '0');
                List<string> segs = MessageHelper.SplitHexString($"{_currentItem.ZLBBS}{ljcs}", 2);
                ljcs = string.Join(" ", segs);
                var message = "08" + " 00 00 " + _currentItem.CANFHID1 + " " + _currentItem.ZLFHZCD + " " + _currentItem.APID + " " + "00 00" + " " + _currentItem.ZLBCD + " 08" + " 00 00 " + _currentItem.CANFHID3 + " " + _currentItem.ZLDM + " " + zlsj;
                var messagejyh = _currentItem.APID + " " + "00 00" + " " + _currentItem.ZLBCD + " " + _currentItem.ZLDM + " " + zlsj;
                List<string> stringarry3 = MessageHelper.SplitHexString(messagejyh.Replace(" ", ""), 4);
                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }
                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                _value = message + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper();
            }

        }
        else if (zlcd == "07")
        {
            if (kqjs)
            {

                if (canfhid1 == "84 00 00 60 72")
                {
                    var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(3, '0');
                    List<string> segs = MessageHelper.SplitHexString($"{_currentItem.ZLBBS}{ljcs}", 2);
                    ljcs = string.Join(" ", segs);
                    var message = _currentItem.CANFHID1 + " " + _currentItem.CANTBZ + " " + _currentItem.CANFSZ + " " + zlsj + " 00 00 00";


                    _value = message;


                }
                else if (canfhid1 == "88 0F 00 60 72")
                {
                    var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(3, '0');
                    List<string> segs = MessageHelper.SplitHexString($"{_currentItem.ZLBBS}{ljcs}", 2);
                    ljcs = string.Join(" ", segs);


                    if (!zlsj.Contains(' ') && int.TryParse(zlsj, out var d))
                    {
                        zlsj = d.ToString("X2");
                    }
                    zlsj = string.Join(' ', MessageHelper.SplitHexString(zlsj.Replace(" ", "").PadLeft(4, '0'), 2));
                    var message = _currentItem.CANFHID1 + " " + _currentItem.CANTBZ + " " + _currentItem.CANFSZ + " " + _currentItem.ZLCD + " " + _currentItem.ZLDM + " 00 00" + " " + _currentItem.CANFHID3 + " " + zlsj;

                    var messagejyh = _currentItem.CANFSZ + " " + _currentItem.ZLCD + " " + _currentItem.ZLDM + " " + zlsj;
                    List<string> stringarry3 = MessageHelper.SplitHexString(messagejyh.Replace(" ", ""), 2);

                    int sum = 0;
                    foreach (string arrayElement in stringarry3)
                    {
                        sum ^= Convert.ToInt16(arrayElement, 16);
                    }

                    sum &= 0xFF;
                    string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(2, '0');
                    List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);


                    _value = message + " " + sumstring[0].ToUpper() + " 00 00 00 00 00";
                }

                else if (xybh == "1")
                {
                    var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(3, '0');
                    List<string> segs = MessageHelper.SplitHexString($"{_currentItem.ZLBBS}{ljcs}", 2);
                    ljcs = string.Join(" ", segs);
                    var csfhzcd = (14).ToString("X2").PadLeft(4, '0');


                    //var zlcd1 = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');
                    List<string> stringarrycsfhzcd = MessageHelper.SplitHexString(csfhzcd.Replace(" ", ""), 2);
                    var stringarrycsfhzcd1 = string.Join(" ", stringarrycsfhzcd);

                    var message = "08" + " 00 00 " + _currentItem.CANFHID1 + " " + stringarrycsfhzcd1 + _currentItem.ZLFHZCD + " " + _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " 08" + " 00 00 " + _currentItem.CANFHID3 + " " + _currentItem.ZLDM + " " + zlsj;
                    var messagejyh = _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " " + _currentItem.ZLDM + " " + zlsj;
                    List<string> stringarry3 = MessageHelper.SplitHexString(messagejyh.Replace(" ", ""), 4);
                    int sum = 0;
                    foreach (string arrayElement in stringarry3)
                    {
                        sum += Convert.ToInt16(arrayElement, 16);
                    }
                    sum = ~sum;
                    sum &= 0xFFFF;
                    string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                    List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                    _value = message + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper();
                }


                else if (xybh == "3")
                {
                    var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(3, '0');
                    List<string> segs = MessageHelper.SplitHexString($"{_currentItem.ZLBBS}{ljcs}", 2);
                    ljcs = string.Join(" ", segs);
                    var csfhzcd = (14).ToString("X2").PadLeft(4, '0');


                    //var zlcd1 = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');
                    List<string> stringarrycsfhzcd = MessageHelper.SplitHexString(csfhzcd.Replace(" ", ""), 2);
                    var stringarrycsfhzcd1 = string.Join(" ", stringarrycsfhzcd);
                    //var message = "08" + " 00 00 " + _currentItem.CANFHID1 + " " + stringarrycsfhzcd1 + _currentItem.ZLFHZCD + " " + _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " 08" + " 00 00 " + _currentItem.CANFHID3 + " " + _currentItem.ZLDM + " " + zlsj;
                    var message = "08" + " 00 00 " + _currentItem.CANFHID1 + " " + _currentItem.ZLFHZCD + " " + _currentItem.APID + " " + "00 00" + " " + _currentItem.ZLBCD + " 08" + " 00 00 " + _currentItem.CANFHID3 + " " + _currentItem.ZLDM + " " + zlsj;
                    var messagejyh = _currentItem.APID + " " + "00 00" + " " + _currentItem.ZLBCD + " " + _currentItem.ZLDM + " " + zlsj;
                    List<string> stringarry3 = MessageHelper.SplitHexString(messagejyh.Replace(" ", ""), 4);
                    int sum = 0;
                    foreach (string arrayElement in stringarry3)
                    {
                        sum += Convert.ToInt16(arrayElement, 16);
                    }
                    sum = ~sum;
                    sum &= 0xFFFF;
                    string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                    List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                    _value = message + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper();
                }

                else if (xybh == "7")
                {
                    if (!zlsj.Contains(' ') && int.TryParse(zlsj, out var d))
                    {
                        zlsj = d.ToString("X2");
                    }
                    zlsj = string.Join(' ', MessageHelper.SplitHexString(zlsj.Replace(" ", "").PadLeft(4, '0'), 2));


                    var message = "87" + " 00 " + _currentItem.CANID + " 00 " + _currentItem.APID + " " + _currentItem.ZLDM + " " + zlsj;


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
                    //_value = message + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper();
                    _value = message;
                }

                else
                {
                    var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(3, '0');
                    List<string> segs = MessageHelper.SplitHexString($"{_currentItem.ZLBBS}{ljcs}", 2);
                    ljcs = string.Join(" ", segs);
                    var message = "08" + " 00 00 " + _currentItem.CANFHID1 + " " + _currentItem.ZLFHZCD + " " + _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " 08" + " 00 00 " + _currentItem.CANFHID3 + " " + _currentItem.ZLDM + " " + zlsj;
                    var messagejyh = _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " " + _currentItem.ZLDM + " " + zlsj;
                    List<string> stringarry3 = MessageHelper.SplitHexString(messagejyh.Replace(" ", ""), 4);
                    int sum = 0;
                    foreach (string arrayElement in stringarry3)
                    {
                        sum += Convert.ToInt16(arrayElement, 16);
                    }
                    sum = ~sum;
                    sum &= 0xFFFF;
                    string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                    List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                    _value = message + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper();
                }




            }
            else
            {
                var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(3, '0');
                List<string> segs = MessageHelper.SplitHexString($"{_currentItem.ZLBBS}{ljcs}", 2);
                ljcs = string.Join(" ", segs);
                var message = "08" + " 00 00 " + _currentItem.CANFHID1 + " " + _currentItem.ZLFHZCD + " " + _currentItem.APID + " " + "00 00" + " " + _currentItem.ZLBCD + " 08" + " 00 00 " + _currentItem.CANFHID3 + " " + _currentItem.ZLDM + " " + zlsj;
                var messagejyh = _currentItem.APID + " " + "00 00" + " " + _currentItem.ZLBCD + " " + _currentItem.ZLDM + " " + zlsj;
                List<string> stringarry3 = MessageHelper.SplitHexString(messagejyh.Replace(" ", ""), 4);
                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt16(arrayElement, 16);
                }
                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                _value = message + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper();
            }
        }
        else if (zlcd == "08")
        {
            if (kqjs)
            {

                if (xybh == "1")
                {
                    var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(3, '0');
                    List<string> segs = MessageHelper.SplitHexString($"{_currentItem.ZLBBS}{ljcs}", 2);
                    ljcs = string.Join(" ", segs);

                    var message = "08" + " 00 00 " + _currentItem.CANFHID1 + " " + _currentItem.ZLFHZCD + " " + _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " 08" + " 00 00 " + _currentItem.CANFHID2 + " " + _currentItem.ZLDM + " " + zlsj + " 02" + " 00 00 " + _currentItem.CANFHID3;

                    var messagejyh = _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " " + _currentItem.ZLDM + " " + zlsj;

                    List<string> stringarry3 = MessageHelper.SplitHexString(messagejyh.Replace(" ", ""), 4);

                    int sum = 0;
                    foreach (string arrayElement in stringarry3)
                    {
                        sum += Convert.ToInt32(arrayElement, 16);
                    }
                    sum = ~sum;
                    sum &= 0xFFFF;
                    string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                    List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                    _value = message + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper() + " 00 00 00 00 00 00";

                }
                else if (xybh == "3")
                {


                    var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(3, '0');
                    List<string> segs = MessageHelper.SplitHexString($"{_currentItem.ZLBBS}{ljcs}", 2);
                    ljcs = string.Join(" ", segs);
                    var csfhzcd = (16).ToString("X2").PadLeft(4, '0');


                    //var zlcd1 = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');
                    List<string> stringarrycsfhzcd = MessageHelper.SplitHexString(csfhzcd.Replace(" ", ""), 2);
                    var stringarrycsfhzcd1 = string.Join(" ", stringarrycsfhzcd);

                    var message = "08" + " 00 00 " + _currentItem.CANFHID1 + " " + stringarrycsfhzcd1 + " " + _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " 08" + " 00 00 " + _currentItem.CANFHID2 + " " + _currentItem.ZLDM + " " + zlsj;
                    var messagejyh = _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " " + _currentItem.ZLDM + " " + zlsj;
                    List<string> stringarry3 = MessageHelper.SplitHexString(messagejyh.Replace(" ", ""), 4);
                    int sum = 0;
                    foreach (string arrayElement in stringarry3)
                    {
                        sum += Convert.ToInt16(arrayElement, 16);
                    }
                    sum = ~sum;
                    sum &= 0xFFFF;
                    string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                    List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                    _value = message + " 02" + " 00 00 " + _currentItem.CANFHID3 + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper() + " 00 00 00 00 00 00";

                }


                else if (xybh == "5")
                {


                    var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(3, '0');
                    List<string> segs = MessageHelper.SplitHexString($"{_currentItem.ZLBBS}{ljcs}", 2);
                    ljcs = string.Join(" ", segs);
                    var csfhzcd = (16).ToString("X2").PadLeft(4, '0');


                    //var zlcd1 = (datasegs.Count / 2 + 2).ToString("X2").PadLeft(4, '0');
                    List<string> stringarrycsfhzcd = MessageHelper.SplitHexString(csfhzcd.Replace(" ", ""), 2);
                    var stringarrycsfhzcd1 = string.Join(" ", stringarrycsfhzcd);

                    var message = "08" + " 00 00 " + _currentItem.CANFHID1 + " " + stringarrycsfhzcd1 + " " + _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " 08" + " 00 00 " + _currentItem.CANFHID2 + " " + _currentItem.ZLDM + " " + zlsj;
                    var messagejyh = _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " " + _currentItem.ZLDM + " " + zlsj;
                    List<string> stringarry3 = MessageHelper.SplitHexString(messagejyh.Replace(" ", ""), 4);
                    int sum = 0;
                    foreach (string arrayElement in stringarry3)
                    {
                        sum += Convert.ToInt16(arrayElement, 16);
                    }
                    sum = ~sum;
                    sum &= 0xFFFF;
                    string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                    List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                    _value = message + " 02" + " 00 00 " + _currentItem.CANFHID3 + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper() + " 00 00 00 00 00 00";

                }
                else if (xybh == "9")
                {
                    var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(3, '0');
                    List<string> segs = MessageHelper.SplitHexString($"{_currentItem.ZLBBS}{ljcs}", 2);
                    ljcs = string.Join(" ", segs);

                    var message = "08" + " 00 00 " + _currentItem.CANFHID1 + " " + _currentItem.ZLFHZCD + " " + _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " 08" + " 00 00 " + _currentItem.CANFHID2 + " " + _currentItem.ZLDM + " " + zlsj + " 02" + " 00 00 " + _currentItem.CANFHID3;

                    var messagejyh = _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " " + _currentItem.ZLDM + " " + zlsj;

                    List<string> stringarry3 = MessageHelper.SplitHexString(messagejyh.Replace(" ", ""), 4);

                    int sum = 0;
                    foreach (string arrayElement in stringarry3)
                    {
                        sum += Convert.ToInt32(arrayElement, 16);
                    }
                    sum = ~sum;
                    sum &= 0xFFFF;
                    string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                    List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                    _value = message + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper() + " 00 00 00 00 00 00";

                }

                else
                {
                    var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(3, '0');
                    List<string> segs = MessageHelper.SplitHexString($"{_currentItem.ZLBBS}{ljcs}", 2);
                    ljcs = string.Join(" ", segs);

                    var message = "08" + " 00 00 " + _currentItem.CANFHID1 + " " + _currentItem.ZLFHZCD + " " + _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " 08" + " 00 00 " + _currentItem.CANFHID2 + " " + _currentItem.ZLDM + " " + _currentItem.ZLSJ + " 02" + " 00 00 " + _currentItem.CANFHID3;

                    var messagejyh = _currentItem.APID + " " + ljcs + " " + _currentItem.ZLBCD + " " + _currentItem.ZLDM + " " + _currentItem.ZLSJ;

                    List<string> stringarry3 = MessageHelper.SplitHexString(messagejyh.Replace(" ", ""), 4);

                    int sum = 0;
                    foreach (string arrayElement in stringarry3)
                    {
                        sum += Convert.ToInt32(arrayElement, 16);
                    }
                    sum = ~sum;
                    sum &= 0xFFFF;
                    string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                    List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                    _value = message + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper() + " 00 00 00 00 00 00";

                }





            }

            else
            {
                var ljcs = Convert.ToString(_currentItem.ZLLJCS, 16).PadLeft(3, '0');
                List<string> segs = MessageHelper.SplitHexString($"{_currentItem.ZLBBS}{ljcs}", 2);
                ljcs = string.Join(" ", segs);

                var message = "08" + " 00 00 " + _currentItem.CANFHID1 + " " + _currentItem.ZLFHZCD + " " + _currentItem.APID + " " + "00 00" + " " + _currentItem.ZLBCD + " 08" + " 00 00 " + _currentItem.CANFHID2 + " " + _currentItem.ZLDM + " " + _currentItem.ZLSJ + " 02" + " 00 00 " + _currentItem.CANFHID3;

                var messagejyh = _currentItem.APID + " " + "00 00" + " " + _currentItem.ZLBCD + " " + _currentItem.ZLDM + " " + _currentItem.ZLSJ;

                List<string> stringarry3 = MessageHelper.SplitHexString(messagejyh.Replace(" ", ""), 4);

                int sum = 0;
                foreach (string arrayElement in stringarry3)
                {
                    sum += Convert.ToInt32(arrayElement, 16);
                }
                sum = ~sum;
                sum &= 0xFFFF;
                string stringsum = Convert.ToString(sum, 16).ToUpper().PadLeft(4, '0');
                List<string> sumstring = MessageHelper.SplitHexString(stringsum, 2);
                _value = message + " " + sumstring[0].ToUpper() + " " + sumstring[1].ToUpper() + " 00 00 00 00 00 00";

            }
        }


        if (!string.IsNullOrEmpty(_value))
        {

            if (xybh == "84 00 00 60 72")
            {

                _showValue = _value;

            }

            else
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





    }

    private void OnToggleMark(Can3v1Entity entity)
    {
        entity.SFSC = !entity.SFSC;
        Can3v1Service.UpdateMark(entity.ID, entity.SFSC);
        StateHasChanged();
    }

    private void ActiveEntity(Can3v1Entity entity)
    {
        _currentItem = entity;
        _value = string.Empty;
        _showValue = string.Empty;
        _zlsj = _currentItem.ZLSJ;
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

            var ret = await ExcelExport.ExportExcelAsync(data, TableCan3v1.Columns, $"CANZLPZ-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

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



    private string FileName => $"CANZLPZ-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
}






