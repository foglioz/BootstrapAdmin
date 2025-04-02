// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;
using BootstrapClient.Web.Shared.Utils;
using PetaPoco;
using System;
using System.Linq;
using System.Text;

namespace BootstrapClient.Web.Shared.Pages;
/// <summary>
/// 
/// </summary>
public partial class Can3v3
{
    [Inject]
    [NotNull]
    private ICan3v3? Can3v3Service { get; set; }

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


    [Inject]
    [NotNull]
    private ITableExport? ExcelExport { get; set; }

    [NotNull]
    private ITableSearchModel CustomerSearchModel { get; set; } = new Can3v3SearchModel();

    private IEnumerable<Can3v3Entity>? Data { get; set; }
    [Inject]
    [NotNull]
    private ICanda1? Canda1Service { get; set; }


    [Inject]
    [NotNull]
    private ICanlanpz1? Canlanpz1Service { get; set; }



    [NotNull]
    private Table<Can3v3Entity>? TableCan3v3 { get; set; }

    private List<Can3v3Entity> _items = [];

    private Can3v3Entity? _currentItem;


    private List<SelectedItem> _canpackItems = [];

    private SelectedItem _selectedCanpackItem;

    private List<ConsoleMessageItem> Messages { get; } = new();






    private string? GetItemClassString(Can3v3Entity item) => CssBuilder.Default("can-item")
        .AddClass("active", _currentItem == item)
        .Build();

    private string? _value;


    private List<SelectedItem> _candaItems = [];

    private int _selectedCandaItem;
    private List<ConsoleMessageItem> _queryItems = [];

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



    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        _currentItem = _items.FirstOrDefault();

        var items = Canda1Service.GetAll().Select(i => new SelectedItem(i.XYBH.ToString(), $"{i.XYMC}（{i.XYBH}-{i.DABH}-{i.XYMS}）"));
        if (items.Any())
        {
            _candaItems.AddRange(items);

        }

        var groups = Canlanpz1Service.GetAll().Select(i => new SelectedItem(i.CANPFZ.ToString(), $"{i.CANIP}")).DistinctBy(i => i.Value);

        if (groups.Any())
        {
            _canpackItems.AddRange(groups);//获取can分组
            _selectedCanpackItem = groups.First();
        }
        _canLanConfigs.AddRange(Canlanpz1.GetAll());
    }



    [Inject]
    [NotNull]
    private ITcpClientFactory? TcpClientFactory { get; set; }



    private bool _canRunning;
    private ITcpClientService? _client = null;
    private string? _clientIP;

    private async Task OnClickStartButton(Canlanpz1Entity item) //连接串口
    {
        _clientIP = $"{item.CANIP}:{item.CANPORT}";
        _client = await TcpClientFactory.GetService(item.CANIP, item.CANPORT);
        _canRunning = _client.IsConnected;
    }

    private Task OnClickStopButton(Canlanpz1Entity item)
    {
        if (_client != null)
        {
            _client.Close();
            _canRunning = _client.IsConnected;
            _client = null;
            _clientIP = null;
        }
        return Task.CompletedTask;
    }

    private Color GetColor(Canlanpz1Entity item)
    {
        var ret = Color.None;
        if (_client != null && _clientIP == $"{item.CANIP}:{item.CANPORT}")
        {
            ret = Color.Success;
        }
        return ret;
    }

    [NotNull]
    private Step? Step { get; set; }

    private Task OnClickNext()
    {
        Step.Next();
        return Task.CompletedTask;
    }
    private Task OnClickPrev()
    {
        Step.Prev();
        return Task.CompletedTask;
    }

    private bool CheckStep2() => false;

    private bool CheckStep3() => false;


    private List<byte> _data = [];

    private bool CheckStep1() => _client == null;

    private Color Getycaoce2zt1Color()
    {
        if (yaoce2zt1 == "正常")
        {
            return Color.Success;
        }
        else if (yaoce2zt1 == "无数据")
        {
            return Color.Danger;
        }
        return Color.Secondary;
    }

    private Color Getycaoce2zt1sendColor()
    {
        if (yaoce2zt1send == "正常")
        {
            return Color.Success;
        }
        else if (yaoce2zt1send == "无数据")
        {
            return Color.Danger;
        }
        return Color.Secondary;
    }


    private Color GetUpdateColor()
    {
        if (rjgxzt == "允许")
        {
            return Color.Success;
        }
        else if (rjgxzt == "不允许")
        {
            return Color.Danger;
        }
        return Color.Secondary;
    }

    private Color GetFlashStateColor()
    {
        if (flashzt == "使能")
        {
            return Color.Success;
        }
        else if (flashzt == "无/屏蔽")
        {
            return Color.Danger;
        }
        return Color.Secondary;
    }

    private Color GetFlashWriteColor()
    {
        if (flashxrzt == "正常")
        {
            return Color.Success;
        }
        else if (flashxrzt == "故障")
        {
            return Color.Danger;
        }
        return Color.Secondary;
    }
    private Color GetStarSendColor()
    {
        if (sffsqd == "进入更新")
        {
            return Color.Success;
        }
        else if (sffsqd == "未发启动更新")
        {
            return Color.Danger;
        }
        return Color.Secondary;
    }

    private Color GetStarUpdateColor()
    {
        if (sfqdgx == "是")
        {
            return Color.Success;
        }
        else if (sfqdgx == "否")
        {
            return Color.Danger;
        }
        return Color.Secondary;
    }

    private Color GetCanChColor()
    {
        if (canchzt == "正常")
        {
            return Color.Success;
        }
        else if (canchzt == "故障")
        {
            return Color.Danger;
        }
        return Color.Secondary;
    }

    private Color GetCanDateColor()
    {
        if (candatelxzt == "正常")
        {
            return Color.Success;
        }
        else if (candatelxzt == "故障")
        {
            return Color.Danger;
        }
        return Color.Secondary;
    }
    private Color GetBootztColor()
    {
        if (bootzt == "正在更新中")
        {
            return Color.Success;
        }
        else if (bootzt == "空闲中")
        {
            return Color.Danger;
        }
        return Color.Secondary;
    }

    private Color GetUpdateztColor()
    {
        if (updatezt == "更新完成")
        {
            return Color.Success;
        }
        else if (updatezt == "更新中")
        {
            return Color.Danger;
        }
        return Color.Secondary;
    }

    private Color Getonquery1ztColor() //验证遥测1
    {
        if (onquery1zt == "正常")
        {
            return Color.Success;
        }
        else if (onquery1zt == "待验证")
        {
            return Color.Danger;
        }
        return Color.Secondary;
    }

    private Color Getonquery2ztColor() //验证遥测1
    {
        if (onquery2zt == "正常")
        {
            return Color.Success;
        }
        else if (onquery2zt == "待验证")
        {
            return Color.Danger;
        }
        return Color.Secondary;
    }


    private Color Getonquery3ztColor() //验证遥测1
    {
        if (onquery3zt == "正常")
        {
            return Color.Success;
        }
        else if (onquery3zt == "待验证")
        {
            return Color.Danger;
        }
        return Color.Secondary;
    }


    private Color Getonquery4ztColor() //验证遥测1
    {
        if (onquery4zt == "正常")
        {
            return Color.Success;
        }
        else if (onquery4zt == "待验证")
        {
            return Color.Danger;
        }
        return Color.Secondary;
    }


    private Color Getonquery5ztColor() //验证遥测1
    {
        if (onquery5zt == "正常")
        {
            return Color.Success;
        }
        else if (onquery5zt == "待验证")
        {
            return Color.Danger;
        }
        return Color.Secondary;
    }

    /// <summary>
    /// 保存bin文件
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    private async Task SaveToFile(UploadFile file)
    {
        if (file.File != null)
        {
            _data.Clear();
            using var buffer = new MemoryStream();
            using var stream = file.File.OpenReadStream();
            await stream.CopyToAsync(buffer);
            _data.AddRange(buffer.ToArray());
            stream.Close();
            StateHasChanged();
        }
    }


    private async Task OnUpdate()
    {
        _braek = false;
        dqjsjs = 0;
        _showProgress = true;
        await Task.Yield();

        var bincountl = (int)Math.Ceiling(_data.Count / 256d);
        for (var index = 1; index < bincountl + 1; index++)
        {
            if (_braek)
            {
                break;
            }

            await OnQuery6();//查询第一次CE
            await Task.Delay(200);
            await OnQuery6();//查询第二次CE
            await Task.Delay(200);

            //if (gjjsjs - 1 != index)
            //{
            //    // 如果不等于
            //    // 重发
            //    await Task.Delay(400);
            if (gjjsjs != index)
            {
                index = index - 1;

            }
            else
            {
                index = gjjsjs;
            }




            //}

            int qsw = 0;
            if (index == 1)
            {
                qsw = 0;

            }
            else
            {
                qsw = index - 1;

            }

            var flagdata = MessageHelper.ConvertToHexString(_data.Skip(qsw * 256).Take(256).ToArray());
            var flag3 = string.Join("", flagdata);
            var flag3kg = flag3.Replace(" ", "");


            int bcd = (flag3kg.Length) / 2 + 18;//总长度//每包总长度
            string bcdl = Convert.ToString(bcd, 16).ToUpper().PadLeft(4, '0');
            List<string> bcd2 = MessageHelper.SplitHexString(bcdl, 2);
            var messagebcdl = bcd2[0].ToUpper() + bcd2[1].ToUpper();

            //包计数
            var flagjs = Convert.ToString(index, 16).ToUpper().PadLeft(3, '0');
            List<string> segs = MessageHelper.SplitHexString($"C{flagjs}", 2);
            var flagjs1 = segs[0].ToUpper() + segs[1].ToUpper();


            string indexxlh = Convert.ToString(index, 16).ToUpper().PadLeft(4, '0');//包序号
            List<string> indexxlh2 = MessageHelper.SplitHexString(indexxlh, 2);
            var messageindexxlh = indexxlh2[0].ToUpper() + indexxlh2[1].ToUpper();


            int zlcd1 = (flag3kg.Length) / 2 + 6;//指令长度
            string zlcdl = Convert.ToString(zlcd1, 16).ToUpper().PadLeft(4, '0');
            List<string> zlcdl2 = MessageHelper.SplitHexString(zlcdl, 2);
            var messagezlcdl = zlcdl2[0].ToUpper() + zlcdl2[1].ToUpper();


            int pydzjs = qsw * 256;//偏移地址
            string pydzjsl = Convert.ToString(pydzjs, 16).ToUpper().PadLeft(8, '0');
            List<string> pydzjsl2 = MessageHelper.SplitHexString(pydzjsl, 2);
            var messagepydzl = pydzjsl2[0].ToUpper() + pydzjsl2[1].ToUpper() + pydzjsl2[2].ToUpper() + pydzjsl2[3].ToUpper();

            int bincd1 = (flag3kg.Length) / 2 + 11;//总长度//包总长度
            string bincd12 = Convert.ToString(bincd1, 16).ToUpper().PadLeft(4, '0');
            List<string> bincd122 = MessageHelper.SplitHexString(bincd12, 2);
            var messagebcdl2 = bincd122[0].ToUpper() + bincd122[1].ToUpper();

            var datacd = messagebcdl;//总长度//每包总长度
            var appbs = "10 C8";//标识
            var binjs = flagjs1;//包计数
            var bincd = messagebcdl2;//包长度
            var zlbs = "00 A1";//指令
            var zlcd = messagezlcdl;//指令长度
            var pydz = messagepydzl;//偏移地址
            var binxlh = messageindexxlh;//包序号
            var databin = flag3;

            var message = appbs + " " + binjs + " " + bincd + " " + zlbs + " " + zlcd + " " + pydz + " " + binxlh + " " + databin;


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

            var data = (datacd + message + sumstring[0].ToUpper() + sumstring[1].ToUpper()).Replace(" ", "");
            var length = (int)Math.Ceiling(data.Length / 16d);
            for (int i = 0; i < length; i++)
            {
                var start = i * 16;
                var count = Math.Min(16, data.Length - start);
                int bincount = count / 2;
                var buffer = data.Substring(start, count);
                if (i == 0)
                {
                    buffer = $"0{bincount}0000031D{buffer}";
                }
                else if (i == length - 1)
                {


                    buffer = $"0{bincount}0000031F{buffer.PadRight(16, '0')}";
                }
                else
                {
                    buffer = $"0{bincount}0000031E{buffer}";
                }
                List<string> sumstring2 = MessageHelper.SplitHexString(buffer, 2);
                buffer = string.Join(" ", sumstring2);
                await _client.SendAsync(MessageHelper.ConvertFromHexString(buffer));//发送

                _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 升级包 总共{bincountl}包 第{index + 1}包 第{i + 1}帧 发送指令：{buffer}" });
            }





            await Task.Delay(300);

            await OnQuery6();//查询第三次CE

            //if (index > 0 && dqjsjs != index)
            //{
            //    // 如果不等于
            //    // 重发
            //    index--;
            //}
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 升级包序列数比对值 总共{bincountl}包 已经传输第{index}包 CE传输收到第{gjjsjs}包  CE返回序列数：{dqjsjs} " });
            //if (dqjsjs + 1 != gjjsjs)
            //{
            //    // 如果不等于
            //    // 重发
            //    break;
            //}

            _progressValue = Math.Round(index * 100d / bincountl, 0);

            //await Task.Delay(200);
            StateHasChanged();
        }
    }

    private bool _showProgress = false;
    private double _progressValue = 0d;

    private async Task OnUpdateOne()
    {
        var bincountl = (int)Math.Ceiling(_data.Count / 256d);
        string bcdl = Convert.ToString(bincountl, 16).ToUpper().PadLeft(8, '0');
        List<string> bcd2 = MessageHelper.SplitHexString(bcdl, 2);
        var messagebcdl = bcd2[0].ToUpper() + bcd2[1].ToUpper() + bcd2[2].ToUpper() + bcd2[3].ToUpper();
        var datacd = "00 10";
        var appbs = "10 C8";//标识
        var binjs = "00 00";//包计数
        var bincd = "00 09";//包长度
        var zlbs = "00 A0";//指令
        var zlcd = "00 04";//指令长度        
        var binzbs = messagebcdl;//zhongshujubao
        var message = appbs + " " + binjs + " " + bincd + " " + zlbs + " " + zlcd + " " + binzbs;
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
        var data = (datacd + message + sumstring[0].ToUpper() + sumstring[1].ToUpper()).Replace(" ", "");
        var length = (int)Math.Ceiling(data.Length / 16d);
        for (int i = 0; i < length; i++)
        {
            var start = i * 16;
            var count = Math.Min(16, data.Length - start);
            int bincount = count / 2;
            var buffer = data.Substring(start, count);
            if (i == 0)
            {
                buffer = $"0{bincount}0000031D{buffer}";
            }
            else if (i == length - 1)
            {
                buffer = $"0{bincount}0000031F{buffer.PadRight(16, '0')}";
            }
            else
            {
                buffer = $"0{bincount}0000031E{buffer}";
            }


            List<string> sumstring2 = MessageHelper.SplitHexString(buffer, 2);

            buffer = string.Join(" ", sumstring2);

            if (_client != null)
            {
                await _client.SendAsync(MessageHelper.ConvertFromHexString(buffer));//发送

                _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 启动更新 总共1包 第1包 第{i + 1}帧 发送指令：{buffer}" });
                StateHasChanged();
            }
            await Task.Delay(200);
            await OnQuery6();//查询第一次CE


        }
    }

    private bool CheckBin() => _data.Count == 0;



    private async Task OnReset1() //跳转APP区
    {
        if (_client != null)
        {

            var sendmess1 = "08 00 00 03 1D 00 10 10 C8 00 00 00 09 08 00 00 03 1E 00 A2 00 04 AA AA AA AA 02 00 00 03 1F 99 34 00 00 00 00 00 00";

            await _client.SendAsync(MessageHelper.ConvertFromHexString(sendmess1));

            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 跳转APP区 发送指令1：{sendmess1}" });

            StateHasChanged();


        }
    }

    private async Task OnYunxu() //允许进行软件上注
    {
        if (_client != null)
        {

            var sendmess1 = "08 00 00 03 1D 00 0C 10 C3 00 00 00 05 06 00 00 03 1F 00 88 AA AA 44 05 00 00";

            await _client.SendAsync(MessageHelper.ConvertFromHexString(sendmess1));

            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 允许进行软件上注 发送指令1：{sendmess1}" });

            await Task.Delay(200);

            var index = 0;
            while (index < 3)
            {
                await OnYaoCe();
                index++;
                await Task.Delay(200);
            }
            StateHasChanged();

        }
    }

    private async Task OnJinru() //进入软件上注模式
    {
        if (_client != null)
        {

            var sendmess1 = "08 00 00 03 1D 00 0C 10 C3 00 00 00 05 06 00 00 03 1F 00 87 AA AA 44 06 00 00";
            await _client.SendAsync(MessageHelper.ConvertFromHexString(sendmess1));
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 进入软件上注模式 发送指令1：{sendmess1}" });
            await Task.Delay(500);

            var index = 0;
            while (index < 3)
            {
                await OnQuery6();
                index++;
                await Task.Delay(200);
            }
        }
    }

    private string onquery1zt = "待验证";//常规遥测1信号状态

    private async Task OnQuery1()//常规遥测1
    {
        if (_client != null)
        {
            var sendmess = "02 00 00 03 04 00 C0 00 00 00 00 00 00";
            await _client.SendAsync(MessageHelper.ConvertFromHexString(sendmess));
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 常规遥测1 发送指令：{sendmess}" });
            var result = await _client.Receive(i =>
            {
                return i.Length == 91 ? 91 : -1;
            });
            var resultString = MessageHelper.ConvertToString(result.ToArray());
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 常规遥测1 接收指令：{resultString}" });
            var fhzall3 = resultString.Replace(" ", "");
            var fhzbin = "";
            var message2 = "";
            if (fhzall3.Length > 0)
            {
                onquery1zt = "正常";
            }
            else
            {
                onquery1zt = "待验证";
            }
            //按照can帧 分组
            for (int i = 0; i < fhzall3.Length; i += 26)
            {
                var segs = fhzall3.Substring(i, 26);
                var len = segs[0..2];
                var id1 = segs[2..10];
                var data2 = segs[10..];
                //根据分组继续拆分

                //data 提取所有数据位组合
                fhzbin += data2;

                var fb = i / 26;//获取帧的序列个数
                message2 = $"第 {fb + 1} 帧  数据长度：{len}  CANID：{id1}  数据位：{data2} ";
                _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 常规遥测1 按照CAN协议分组 {message2}" });



                StateHasChanged();
            }
        }
    }
    private string onquery2zt = "待验证";//常规遥测1信号状态

    private async Task OnQuery2()//常规遥测2
    {
        if (_client != null)
        {
            var sendmess = "02 00 00 03 04 00 C4 00 00 00 00 00 00";
            await _client.SendAsync(MessageHelper.ConvertFromHexString(sendmess));
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 常规遥测2 发送指令：{sendmess}" });
            var result = await _client.Receive(i =>
            {
                return i.Length == 91 ? 91 : -1;
            });
            var resultString = MessageHelper.ConvertToString(result.ToArray());
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 常规遥测2 接收指令：{resultString}" });
            var fhzall3 = resultString.Replace(" ", "");
            var fhzbin = "";
            var message2 = "";
            if (fhzall3.Length > 0)
            {
                onquery2zt = "正常";
            }
            else
            {
                onquery2zt = "待验证";
            }
            //按照can帧 分组
            for (int i = 0; i < fhzall3.Length; i += 26)
            {
                var segs = fhzall3.Substring(i, 26);
                var len = segs[0..2];
                var id1 = segs[2..10];
                var data2 = segs[10..];
                //根据分组继续拆分

                //data 提取所有数据位组合
                fhzbin += data2;

                var fb = i / 26;//获取帧的序列个数
                message2 = $"第 {fb + 1} 帧  数据长度：{len}  CANID：{id1}  数据位：{data2} ";
                _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 常规遥测2 按照CAN协议分组 {message2}" });

            }

            StateHasChanged();
        }
    }
    private string onquery3zt = "待验证";//常规遥测1信号状态

    private async Task OnQuery3()//查询1
    {
        if (_client != null)
        {
            var sendmess = "02 00 00 03 04 00 C3 00 00 00 00 00 00";
            await _client.SendAsync(MessageHelper.ConvertFromHexString(sendmess));
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 查询遥测1 发送指令：{sendmess}" });
            var result = await _client.Receive(i =>
            {
                return i.Length == 65 ? 65 : -1;
            });
            var resultString = MessageHelper.ConvertToString(result.ToArray());
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 查询遥测1 接收指令：{resultString}" });
            var fhzall3 = resultString.Replace(" ", "");
            var fhzbin = "";
            var message2 = "";
            if (fhzall3.Length > 0)
            {
                onquery3zt = "正常";
            }
            else
            {
                onquery3zt = "待验证";
            }
            //按照can帧 分组
            for (int i = 0; i < fhzall3.Length; i += 26)
            {
                var segs = fhzall3.Substring(i, 26);
                var len = segs[0..2];
                var id1 = segs[2..10];
                var data2 = segs[10..];
                //根据分组继续拆分

                //data 提取所有数据位组合
                fhzbin += data2;

                var fb = i / 26;//获取帧的序列个数
                message2 = $"第 {fb + 1} 帧  数据长度：{len}  CANID：{id1}  数据位：{data2} ";
                _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 查询遥测1 按照CAN协议分组 {message2}" });

            }

            StateHasChanged();
        }
    }
    private string onquery4zt = "待验证";//常规遥测1信号状态
    private async Task OnQuery4()//查询2
    {
        if (_client != null)
        {
            var sendmess = "02 00 00 03 04 00 C8 00 00 00 00 00 00";
            await _client.SendAsync(MessageHelper.ConvertFromHexString(sendmess));
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 查询遥测2 发送指令：{sendmess}" });
            var result = await _client.Receive(i =>
            {
                return i.Length == 637 ? 637 : -1;
            });
            var resultString = MessageHelper.ConvertToString(result.ToArray());
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 查询遥测2 接收指令：{resultString}" });
            var fhzall3 = resultString.Replace(" ", "");
            var fhzbin = "";
            var message2 = "";
            if (fhzall3.Length > 0)
            {
                onquery4zt = "正常";
            }
            else
            {
                onquery4zt = "待验证";
            }
            //按照can帧 分组
            for (int i = 0; i < fhzall3.Length; i += 26)
            {
                var segs = fhzall3.Substring(i, 26);
                var len = segs[0..2];
                var id1 = segs[2..10];
                var data2 = segs[10..];
                //根据分组继续拆分

                //data 提取所有数据位组合
                fhzbin += data2;

                var fb = i / 26;//获取帧的序列个数
                message2 = $"第 {fb + 1} 帧  数据长度：{len}  CANID：{id1}  数据位：{data2} ";
                _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 查询遥测2 按照CAN协议分组 {message2}" });

            }

            StateHasChanged();
        }
    }
    private string onquery5zt = "待验证";//常规遥测1信号状态
    private async Task OnQuery5()//解析1
    {
        if (_client != null)
        {
            var sendmess = "02 00 00 03 04 00 C7 00 00 00 00 00 00";
            await _client.SendAsync(MessageHelper.ConvertFromHexString(sendmess));
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 解析遥测 发送指令：{sendmess}" });
            var result = await _client.Receive(i =>
            {
                return i.Length == 65 ? 65 : -1;
            });
            var resultString = MessageHelper.ConvertToString(result.ToArray());
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 解析遥测 接收指令：{resultString}" });
            var fhzall3 = resultString.Replace(" ", "");
            var fhzbin = "";
            var message2 = "";
            if (fhzall3.Length > 0)
            {
                onquery5zt = "正常";
            }
            else
            {
                onquery5zt = "待验证";
            }
            //按照can帧 分组
            for (int i = 0; i < fhzall3.Length; i += 26)
            {
                var segs = fhzall3.Substring(i, 26);
                var len = segs[0..2];
                var id1 = segs[2..10];
                var data2 = segs[10..];
                //根据分组继续拆分

                //data 提取所有数据位组合
                fhzbin += data2;

                var fb = i / 26;//获取帧的序列个数
                message2 = $"第 {fb + 1} 帧  数据长度：{len}  CANID：{id1}  数据位：{data2} ";
                _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 解析遥测 按照CAN协议分组 {message2}" });

            }
            StateHasChanged();
        }
    }

    private bool _braek = false;
    private void OnBreak()
    {
        _braek = true;
    }

    private string flashzt = "";
    private string flashxrzt = "";

    private string gjbbh = "";
    private int gjjsjs = 0;//固件接收包计数
    private string sffsqd = "";//启动指令是否发送
    private string sfqdgx = "";//启动更新

    private string canchzt = "";//CAN通信校验和错误
    private string candatelxzt = "";//CAN通讯数据类型错误
    private string bootzt = "";//boot当前状态
    private string updatezt = "";//固件更新


    private async Task OnQuery6()//请求1
    {
        if (_client != null)
        {
            var sendmess = "02 00 00 03 04 00 CE 00 00 00 00 00 00";
            await _client.SendAsync(MessageHelper.ConvertFromHexString(sendmess));
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 遥测请求CE 发送指令：{sendmess}" });
            await Task.Delay(10);

            var result = await _client.Receive(i =>
            {
                return i.Length == 39 ? 39 : -1;
            });

            var resultString = MessageHelper.ConvertToString(result.ToArray());
            var message = MessageHelper.ConvertToHexString(result.ToArray());
            //把接收到的数据保存到数据库中
            var me2 = message.Replace(" ", "");

            // 先解析数据包，再解包
            // 转换 2 进制
            var data1 = new StringBuilder();
            var id = "";
            for (int i = 0; i < me2.Length; i += 26)
            {
                var segs = me2.Substring(i, 26);
                var segString = segs[10..];
                id = segs[2..10];
                for (int index = 0; index < segString.Length; index += 2)
                {
                    data1.Append(Convert.ToString(Convert.ToInt32(segString.Substring(index, 2), 16), 2).PadLeft(8, '0'));
                }
            }

            var binDataString = data1.ToString();



            if (binDataString.Length > 88)
            {
                var flag = binDataString.Substring(88, 5);
                var ysz10 = Convert.ToInt32(flag, 2);
                gjbbh = ysz10.ToString();
            }

            if (binDataString.Length > 83)
            {
                var flag = binDataString.Substring(83, 1);

                if (flag == "1")
                {
                    flashzt = "故障";
                }
                else
                {
                    flashzt = "正常";
                }
            }
            if (binDataString.Length > 96)
            {
                var flag = binDataString.Substring(96, 8);
                var ysz10 = Convert.ToInt32(flag, 2);
                flag = ysz10.ToString();
                if (flag == "153")
                {
                    flashzt = "使能";
                }
                else
                {
                    flashzt = "无/屏蔽";
                }
            }
            if (binDataString.Length > 80)
            {
                var flag = binDataString.Substring(80, 1);
                var ysz10 = Convert.ToInt32(flag, 2);
                flag = ysz10.ToString();
                if (flag == "1")
                {
                    flashxrzt = "故障";
                }
                else
                {
                    flashxrzt = "正常";
                }
            }
            if (binDataString.Length > 104)
            {
                var flag = binDataString.Substring(104, 16);

                gjjsjs = Convert.ToInt32(flag, 2);
            }
            if (binDataString.Length > 104)
            {
                var flag = binDataString.Substring(120, 16);
                dqjsjs = Convert.ToInt32(flag, 2);
            }

            if (binDataString.Length > 86)
            {
                var flag = binDataString.Substring(86, 1);
                var ysz10 = Convert.ToInt32(flag, 2);
                flag = ysz10.ToString();
                if (flag == "1")
                {
                    sffsqd = "进入更新";
                }
                else
                {
                    sffsqd = "未发启动更新";
                }
            }
            if (binDataString.Length > 95)
            {
                var flag = binDataString.Substring(95, 1);
                var ysz10 = Convert.ToInt32(flag, 2);
                flag = ysz10.ToString();
                if (flag == "1")
                {
                    sfqdgx = "是";
                }
                else
                {
                    sfqdgx = "否";
                }
            }

            if (binDataString.Length > 76) //CAN通信校验和错误
            {
                var flag = binDataString.Substring(76, 1);
                var ysz10 = Convert.ToInt32(flag, 2);
                flag = ysz10.ToString();
                if (flag == "1")
                {
                    canchzt = "故障";
                }
                else
                {
                    canchzt = "正常";
                }
            }

            if (binDataString.Length > 78) //CAN通讯数据类型错误
            {
                var flag = binDataString.Substring(78, 1);
                var ysz10 = Convert.ToInt32(flag, 2);
                flag = ysz10.ToString();
                if (flag == "1")
                {
                    candatelxzt = "故障";
                }
                else
                {
                    candatelxzt = "正常";
                }
            }
            if (binDataString.Length > 87) //boot当前状态
            {
                var flag = binDataString.Substring(87, 1);
                var ysz10 = Convert.ToInt32(flag, 2);
                flag = ysz10.ToString();
                if (flag == "1")
                {
                    bootzt = "正在更新中";
                }
                else
                {
                    bootzt = "空闲中";
                }
            }
            if (binDataString.Length > 94) //固件更新
            {
                var flag = binDataString.Substring(94, 1);
                var ysz10 = Convert.ToInt32(flag, 2);
                flag = ysz10.ToString();
                if (flag == "1")
                {
                    updatezt = "更新中";
                }
                else
                {
                    updatezt = "更新完成";
                }
            }

            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 遥测请求CE 接收指令：{message}" });
            var fhzall3 = message.Replace(" ", "");
            var fhzbin = "";
            var message2 = "";
            //按照can帧 分组
            for (int i = 0; i < fhzall3.Length; i += 26)
            {
                var segs = fhzall3.Substring(i, 26);
                var len = segs[0..2];
                var id1 = segs[2..10];
                var data2 = segs[10..];
                //根据分组继续拆分

                //data 提取所有数据位组合
                fhzbin += data2;

                var fb = i / 26;//获取帧的序列个数
                message2 = $"第 {fb + 1} 帧  数据长度：{len}  CANID：{id1}  数据位：{data2} ";
                _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 常规遥测2 按照CAN协议分组 {message2}" });

            }
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 遥测请求CE 接收指令：CAN通信校验和错误：{canchzt}" });
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 遥测请求CE 接收指令：CAN通讯数据类型错误：{candatelxzt}" });

            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 遥测请求CE 接收指令：FALSH读写状态：{flashzt}" });
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 遥测请求CE 接收指令：FALSH写入地址：{flashxrzt}" });
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 遥测请求CE 接收指令：启动指令是否发送：{sffsqd}" });
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 遥测请求CE 接收指令：启动更新：{sfqdgx}" });
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 遥测请求CE 接收指令：固件版本：{gjbbh}" });
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 遥测请求CE 接收指令：固件接收包计数：{gjjsjs}" });
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 遥测请求CE 接收指令：当前包序列计数：{dqjsjs}" });
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 遥测请求CE 接收指令：Boot当前状态：{bootzt}" });
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 遥测请求CE 接收指令：固件更新：{updatezt}" });

        }
    }

    private int dqjsjs = 0;



    private int CheckLength(byte[] data, int length) => data.Length == length ? length : -1;

    private string rjgxzt = "";

    private string rjbbh = "";

    private string yaoce2zt1 = "无数据";
    private string yaoce2zt1send = "无数据";

    private async Task OnYaoCe()
    {
        // 遥测指令
        if (_client != null)
        {
            //TODO: 发送检查指令
            var data = "02 00 00 03 04 00 C4 00 00 00 00 00 00";
            var buffer = MessageHelper.ConvertFromHexString(data);

            await _client.SendAsync(buffer);
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 常规遥测2 发送指令：{data}" });
            yaoce2zt1send = "正常";
            var result = await _client.Receive(d => CheckLength(d, 91));
            var binString = MessageHelper.ConvertToBinString(result.ToArray());
            await Task.Delay(100);


            var message = MessageHelper.ConvertToHexString(result.ToArray());
            //把接收到的数据保存到数据库中
            var me2 = message.Replace(" ", "");



            // 先解析数据包，再解包
            // 转换 2 进制
            var data1 = new StringBuilder();
            var id = "";
            for (int i = 0; i < me2.Length; i += 26)
            {
                var segs = me2.Substring(i, 26);
                var segString = segs[10..];
                id = segs[2..10];
                for (int index = 0; index < segString.Length; index += 2)
                {
                    data1.Append(Convert.ToString(Convert.ToInt32(segString.Substring(index, 2), 16), 2).PadLeft(8, '0'));
                }
            }

            var binDataString = data1.ToString();



            if (binDataString.Length > 190)
            {
                var flag = binDataString.Substring(190, 1);

                if (flag == "1")
                {
                    rjgxzt = "允许";
                }
                else
                {
                    rjgxzt = "不允许";
                }
            }
            if (binDataString.Length > 384)
            {
                var flag = binDataString.Substring(384, 16);
                var ysz16 = Convert.ToInt32(flag, 2).ToString("X");
                var r = Convert.ToInt32(flag, 2);
                var a = ((r >> 12) & 0x000F) + 2020; var b = (r >> 8) & 0x000F; var c = (r >> 3) & 0x001F; var d = r & 0x0007;

                rjbbh = a + "  - " + b + "  - " + c + "  - " + d;

            }

            var resultString = MessageHelper.ConvertToString(result.ToArray());
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 常规遥测2 接收指令：{message}" });

            var fhzall3 = message.Replace(" ", "");
            var fhzbin = "";
            var message2 = "";
            //按照can帧 分组
            for (int i = 0; i < fhzall3.Length; i += 26)
            {
                var segs = fhzall3.Substring(i, 26);
                var len = segs[0..2];
                var id1 = segs[2..10];
                var data2 = segs[10..];
                //根据分组继续拆分

                //data 提取所有数据位组合
                fhzbin += data2;

                var fb = i / 26;//获取帧的序列个数
                message2 = $"第 {fb + 1} 帧  数据长度：{len}  CANID：{id1}  数据位：{data2} ";
                _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 常规遥测2 按照CAN协议分组 {message2}" });
                yaoce2zt1 = "正常";

            }


            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 常规遥测2 接收指令：>>允许软件更新：{rjgxzt}" });
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 常规遥测2 接收指令：>>软件版本号：{rjbbh}" });
        }
    }
}

