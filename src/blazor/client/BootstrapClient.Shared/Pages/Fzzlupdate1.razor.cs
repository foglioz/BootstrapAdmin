// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Messages;
using BootstrapClient.Web.Shared.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using System.Data.SqlClient;
using System.Data;
using PetaPoco;
using RJCP.IO.Ports;
using System.Collections.Concurrent;

namespace BootstrapClient.Web.Shared.Pages;
/// <summary>
/// 
/// </summary>
public partial class Fzzlupdate1
{
    [Inject]
    [NotNull]
    private IFzzlupdate1? Fzzlupdate1Service { get; set; }

    [Inject]
    [NotNull]
    private ToastService? ToastService { get; set; }

    [Inject]
    [NotNull]
    private DownloadService? DownloadService { get; set; }

    [Inject]
    [NotNull]
    private ITableExcelExport? ExcelExport { get; set; }
    [Inject]
    [NotNull]
    private ISerialPortFactory? SerialPortFactory { get; set; }
    [Inject]
    [NotNull]
    private Microsoft.Extensions.Configuration.IConfiguration? Configuration { get; set; }

    [NotNull]
    private ITableSearchModel CustomerSearchModel { get; set; } = new Fzzlupdate1SearchModel();

    private IEnumerable<Fzzlupdate1Entity>? Data { get; set; }

    [NotNull]
    private Table<Fzzlupdate1Entity>? TableFzzlupdate1 { get; set; }



    [NotNull]
    private Fzzlupdate1v1Entity? Fzzlupdate1v1 { get; set; }
    private List<UploadFile> PreviewFileList { get; } = new();
    [NotNull]
    private string? DefaultLogoFolder { get; set; }

    [Inject]
    [NotNull]
    private IWebHostEnvironment? WebHost { get; set; }

    private List<byte> _data = new();

    //private ClientInfo? ClientInfo { get; set; }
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
        UInt32 id = 0x031D;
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

    //private Task ImportFile(string fileName) => Task.Run(() =>
    //{
    //    using var fs = File.OpenRead(fileName);
    //}




    private Task<bool> OnSaveAsync(Fzzlupdate1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Fzzlupdate1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private List<ConsoleMessageItem> Messages { get; } = new();

    private Task<QueryData<Fzzlupdate1Entity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from MNFZTXCSRS422");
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
        var items = Fzzlupdate1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        Data = items.Items;

        var ret = new QueryData<Fzzlupdate1Entity>()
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


    private async Task ExportExcelAsync(ITableExportContext<Fzzlupdate1Entity> context)
    {
        var sql = new Sql(" SELECT * from MNFZTXCSRS422 ");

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

        var data = Fzzlupdate1Service.GetAll(sql);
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

            var ret = await ExcelExport.ExportAsync(data, TableFzzlupdate1.Columns, $"MNFZTXCSRS422-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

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
            await DownloadService.DownloadFromStreamAsync($"MNFZTXCS-{DateTime.Now:yyyyMMddHHmmss}.csv", stream);
            await ToastService.Information("文件下载", "下载成功");
            stream.Close();
        }
        else
        {
            await ToastService.Information("文件下载", "请先查询数据");
        }
    }
    private string FileName => $"MNFZTXCSRS422-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
    //停止
    private CancellationTokenSource? _sendCancellationToekSource;
    //初始化按钮状态参数
    private bool _connected;

    private Task OnConnectAsync(Fzzlupdate1Entity entity)
    {
        //await TcpClientService.ConnectAsync("192.168.117.195", 2268);

        //获取通讯波特率
        var BTL = entity.BAUD;
        //获取物理串口ID
        var JK = entity.JKID;
        //获取物理Parity
        var parity = Parity.None;
        if (Enum.TryParse<Parity>(entity.Parity, out var p))
        {
            parity = p;
        }
        //SerialPortService.Open(JK, BTL, parity);
        Messages.Add(new()
        {
            Message = $"  {DateTime.Now} : 链接打开成功 ，接口ID: {JK}, 接口波特率：{BTL}，校验类型：{parity}"
        });
        _sendCancellationToekSource = new();
        _connected = true;
        StateHasChanged();

        return Task.CompletedTask;
    }

    private Task OnCloseAsync()
    {
        //TcpClientService.Close();

        //关闭串口通讯链接
        //SerialPortService.Close();
        // 关闭串口链接
        Messages.Add(new()
        {
            Message = $"  {DateTime.Now} : 关闭串口链接"
        });

        _connected = false;
        StateHasChanged();
        return Task.CompletedTask;
    }
    private async Task Test()
    {
        //foreach (var searchs in options.CustomerSearches)

        //{
        //    await TcpClientService.SendAsync(TestInstructions);
        //    await Task.Delay(3000);
        //}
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
}






