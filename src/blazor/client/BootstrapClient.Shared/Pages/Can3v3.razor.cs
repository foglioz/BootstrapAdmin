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


    private List<byte> _data = new();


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

        // Server Side 使用
        // Web Assembly 模式下必须使用 webapi 方式去保存文件到服务器或者数据库中
        // 生成写入文件名称
        // var fileName = Path.Combine(WebHost.WebRootPath, $"upload\\Fzzlupdate1\\{DateTimeOffset.Now:yyyyMMdd}", $"Fzzlupdate1-{file.OriginFileName}");

        //var ret = await file.SaveToFileAsync(fileName, file.Size);

        //if (ret)
        //{
        //    await ToastService.Success("上传文件", "文件保存成功");

        //    await ToastService.Success("导入文件", "开始导入文件 ...");

        //    //await ImportFile(fileName);
        //}
        //else
        //{
        //    await ToastService.Error("上传文件", "文件保存失败");    
        //}

    }



    private async Task OnFlashAsync()
    {
        string[] array = new string[] { "001010C800000009", "00A0000400000000" };

        int sum = 0;
        byte[] sumdata = new byte[2];
        //UInt32 id = 0x031D;
        UInt32 id;
        Int32 TotalPackagesNumber = _data.Count / 32;
        if ((_data.Count % 256) != 0)
        {
            TotalPackagesNumber += 1;
        }
        byte[] data = new byte[8];

        data = ToByteArray(array[0]);
        //sumdata[0] = data[1];
        //sumdata[1] = data[0];
        //sum += BitConverter.ToUInt16(sumdata, 0);
        sumdata[0] = data[3];
        sumdata[1] = data[2];
        sum += BitConverter.ToUInt16(sumdata, 0);
        sumdata[0] = data[5];
        sumdata[1] = data[4];
        sum += BitConverter.ToUInt16(sumdata, 0);
        sumdata[0] = data[7];
        sumdata[1] = data[6];
        sum += BitConverter.ToUInt16(sumdata, 0);
        //SendCanData(new SendObj(id, data));

        id = 0x031E;
        data = ToByteArray(array[1]);
        data[4] = (byte)((TotalPackagesNumber & 0xFF000000) >> 24);//取地址高24位
        data[5] = (byte)((TotalPackagesNumber & 0x00FF0000) >> 16);//取地址高16位
        data[6] = (byte)((TotalPackagesNumber & 0x0000FF00) >> 8);//取地址高8位
        data[7] = (byte)(TotalPackagesNumber & 0x000000FF);
        sumdata[0] = data[1];
        sumdata[1] = data[0];
        sum += BitConverter.ToUInt16(sumdata, 0);
        sumdata[0] = data[3];
        sumdata[1] = data[2];
        sum += BitConverter.ToUInt16(sumdata, 0);
        sumdata[0] = data[5];
        sumdata[1] = data[4];
        sum += BitConverter.ToUInt16(sumdata, 0);
        sumdata[0] = data[7];
        sumdata[1] = data[6];
        sum += BitConverter.ToUInt16(sumdata, 0);
        //SendCanData(new SendObj(id, data));

        id = 0x031F;
        sum = ~sum;
        sumdata[0] = (byte)((sum & 0xFF00) >> 8);//取校验和高8位
        sumdata[1] = (byte)(sum & 0xFF);//低8位
        //SendCanData(new SendObj(id, sumdata));

        id = 0x0304;
        sumdata[0] = 0x00;
        sumdata[1] = 0xCE;
        await Task.Delay(10);
        //SendCanData(new SendObj(id, sumdata));
    }
    private static byte[] ToByteArray(String HexString)
    {
        int NumberChars = HexString.Length;
        byte[] bytes = new byte[NumberChars / 2];
        for (int i = 0; i < NumberChars; i += 2)
        {
            bytes[i / 2] = Convert.ToByte(HexString.Substring(i, 2), 16);
        }
        return bytes;
    }
}

