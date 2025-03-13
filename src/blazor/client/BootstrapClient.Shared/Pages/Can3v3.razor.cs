// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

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


    private async Task OnClickStartButton(Canlanpz1Entity item) //连接串口
    {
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
        }
        return Task.CompletedTask;
    }

    private Color GetColor(Canlanpz1Entity item)
    {
        return _canRunning ? Color.Success : Color.None;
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


    private List<byte> _data = [];

    private bool CheckStep1() => _client == null;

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
        }
    }


    private async Task OnUpdate()
    {
        _braek = false;
        dqjsjs = 0;
        var bincountl = (int)Math.Ceiling(_data.Count / 256d);
        for (var index = 0; index < bincountl; index++)
        {
            if (_braek)
            {
                break;
            }

            var flagdata = MessageHelper.ConvertToHexString(_data.Skip(index * 256).Take(256).ToArray());
            var flag3 = string.Join(" ", flagdata);

            int bcd = (flagdata.Length + 1) / 3 + 18;//总长度//每包总长度
            string bcdl = Convert.ToString(bcd, 16).ToUpper().PadLeft(4, '0');
            List<string> bcd2 = MessageHelper.SplitHexString(bcdl, 2);
            var messagebcdl = bcd2[0].ToUpper() + bcd2[1].ToUpper();

            //包计数
            var flagjs = Convert.ToString(index + 1, 16).ToUpper().PadLeft(3, '0');
            List<string> segs = MessageHelper.SplitHexString($"C{flagjs}", 2);
            var flagjs1 = segs[0].ToUpper() + segs[1].ToUpper();


            string indexxlh = Convert.ToString(index + 1, 16).ToUpper().PadLeft(4, '0');//包序号
            List<string> indexxlh2 = MessageHelper.SplitHexString(indexxlh, 2);
            var messageindexxlh = indexxlh2[0].ToUpper() + indexxlh2[1].ToUpper();


            int zlcd1 = (flagdata.Length + 1) / 3 + 6;//指令长度
            string zlcdl = Convert.ToString(zlcd1, 16).ToUpper().PadLeft(4, '0');
            List<string> zlcdl2 = MessageHelper.SplitHexString(zlcdl, 2);
            var messagezlcdl = zlcdl2[0].ToUpper() + zlcdl2[1].ToUpper();


            int pydzjs = index * (flagdata.Length + 1) / 3;//偏移地址
            string pydzjsl = Convert.ToString(pydzjs, 16).ToUpper().PadLeft(8, '0');
            List<string> pydzjsl2 = MessageHelper.SplitHexString(pydzjsl, 2);
            var messagepydzl = pydzjsl2[0].ToUpper() + pydzjsl2[1].ToUpper() + pydzjsl2[2].ToUpper() + pydzjsl2[3].ToUpper();



            var datacd = messagebcdl;//总长度//每包总长度
            var appbs = "10 C8";//标识
            var binjs = flagjs1;//包计数
            var bincd = "01 0B";//包长度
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
            //await Task.Delay(700);
            await OnQuery6();//查询一次CE

            //if (index > 0 && dqjsjs != index)
            //{
            //    // 如果不等于
            //    // 重发
            //    index--;
            //}

            if (dqjsjs != index)
            {
                // 如果不等于
                // 重发
                index = dqjsjs;
            }
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 升级包序列数比对值 总共{bincountl}包 已经传输第{index}包  CE返回序列数：{dqjsjs} " });
            StateHasChanged();
        }
    }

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


            await _client.SendAsync(MessageHelper.ConvertFromHexString(buffer));//发送

            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 启动更新 总共1包 第1包 第{i + 1}帧 发送指令：{buffer}" });

            if (_client != null)
            {


                // await _client.SendAsync(buffer)
                // await CE
                // 
            }


            StateHasChanged();



        }
    }





    private async Task OnReset1() //跳转APP区
    {
        if (_client != null)
        {

            var sendmess1 = "08 00 00 03 1D 00 10 10 C8 00 00 00 09";
            await _client.SendAsync(MessageHelper.ConvertFromHexString(sendmess1));
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 跳转APP区 发送指令1：{sendmess1}" });

            var sendmess2 = "08 00 00 03 1E 00 A2 00 04 AA AA AA AA";
            await _client.SendAsync(MessageHelper.ConvertFromHexString(sendmess2));
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 跳转APP区 发送指令2：{sendmess2}" });

            var sendmess3 = "02 00 00 03 1F 99 34 00 00 00 00 00 00";
            await _client.SendAsync(MessageHelper.ConvertFromHexString(sendmess3));
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 跳转APP区 发送指令3：{sendmess3}" });
            StateHasChanged();


        }
    }

    private async Task OnYunxu() //允许进行软件上注
    {
        if (_client != null)
        {

            var sendmess1 = "08 00 00 03 1D 00 0C 10 C3 00 00 00 05";
            await _client.SendAsync(MessageHelper.ConvertFromHexString(sendmess1));
            var sendmess2 = "06 00 00 03 1F 00 88 AA AA 44 05 00 00";
            await _client.SendAsync(MessageHelper.ConvertFromHexString(sendmess2));
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 允许进行软件上注 发送指令1：{sendmess1}" });
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 允许进行软件上注 发送指令2：{sendmess2}" });
            await Task.Delay(500);

            var index = 0;
            while (index < 3)
            {
                await OnYaoCe();
                index++;
                await Task.Delay(500);
            }
            StateHasChanged();

        }
    }

    private async Task OnJinru() //进入软件上注模式
    {
        if (_client != null)
        {

            var sendmess1 = "08 00 00 03 1D 00 0C 10 C3 00 00 00 05";
            await _client.SendAsync(MessageHelper.ConvertFromHexString(sendmess1));

            var sendmess2 = "06 00 00 03 1F 00 87 AA AA 44 06 00 00";
            await _client.SendAsync(MessageHelper.ConvertFromHexString(sendmess2));
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 进入软件上注模式 发送指令1：{sendmess1}" });
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 进入软件上注模式 发送指令2：{sendmess2}" });
            await Task.Delay(500);

            var index = 0;
            while (index < 3)
            {
                await OnQuery6();
                index++;
                await Task.Delay(500);
            }
        }
    }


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
            StateHasChanged();
        }
    }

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
            StateHasChanged();
        }
    }

    private async Task OnQuery3()//查询1
    {
        if (_client != null)
        {
            var sendmess = "02 00 00 03 04 00 C38 00 00 00 00 00 00";
            await _client.SendAsync(MessageHelper.ConvertFromHexString(sendmess));
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 查询遥测1 发送指令：{sendmess}" });
            var result = await _client.Receive(i =>
            {
                return i.Length == 65 ? 65 : -1;
            });
            var resultString = MessageHelper.ConvertToString(result.ToArray());
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 查询遥测1 接收指令：{resultString}" });
            StateHasChanged();
        }
    }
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
            StateHasChanged();
        }
    }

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
            StateHasChanged();
        }
    }

    private bool _braek = false;
    private void OnBreak()
    {
        _braek = true;
    }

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

            var gjbbh = " ";
            var flashzt = " ";
            var flashxrzt = " ";
            var gjjsjs = " ";//固件接收包计数
            var sffsqd = " ";//启动指令是否发送
            var sfqdgx = " ";//启动更新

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
                var ysz10 = Convert.ToInt32(flag, 2);
                flag = ysz10.ToString();
                gjjsjs = flag;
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

            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 遥测请求CE 接收指令：FALSH读写状态：{flashzt}" });
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 遥测请求CE 接收指令：FALSH写入地址：{flashxrzt}" });
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 遥测请求CE 接收指令：启动指令是否发送：{sffsqd}" });
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 遥测请求CE 接收指令：启动更新：{sfqdgx}" });
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 遥测请求CE 接收指令：固件版本：{gjbbh}" });
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 遥测请求CE 接收指令：固件接收包计数：{gjjsjs}" });
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 遥测请求CE 接收指令：当前包序列计数：{dqjsjs}" });

        }
    }

    private int dqjsjs = 0;



    private int CheckLength(byte[] data, int length) => data.Length == length ? length : -1;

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

            var result = await _client.Receive(d => CheckLength(d, 91));
            var binString = MessageHelper.ConvertToBinString(result.ToArray());
            var rjgxzt = " ";
            var rjbbh = " ";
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

            }

           
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 常规遥测2 接收指令：>>允许软件更新：{rjgxzt}" });
            _queryItems.Add(new ConsoleMessageItem() { Message = $"{DateTime.Now:HH:mm:ss} 常规遥测2 接收指令：>>软件版本号：{rjbbh}" });
        }
    }
}

