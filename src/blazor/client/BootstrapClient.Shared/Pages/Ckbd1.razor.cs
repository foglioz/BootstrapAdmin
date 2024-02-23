// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;
using BootstrapClient.Web.Shared.Utils;
using Microsoft.AspNetCore.Hosting;
using PetaPoco;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;

namespace BootstrapClient.Web.Shared.Pages;

/// <summary>
/// 
/// </summary>
public partial class Ckbd1
{
    private string? Dataliuliang1 { get; set; }
    private string? Dataliuliang2 { get; set; }

    private string? Datayali1 { get; set; }
    private bool IsDemo { get; set; }

    [NotNull]
    private List<SelectedItem>? Apps { get; set; }

    [NotNull]
    private List<SelectedItem>? Themes { get; set; }

    [Inject]
    [NotNull]
    private Microsoft.Extensions.Configuration.IConfiguration? Configuration { get; set; }

    [Inject]
    [NotNull]
    private ToastService? ToastService { get; set; }

    [Inject]
    [NotNull]
    private ITcpClientFactory? TcpClientFactory { get; set; }

    [Inject]
    [NotNull]
    private IBdtxszlan1? Bdtxszlan1Service { get; set; }

    [Inject]
    [NotNull]
    private IBdyllog1? Bdyllog1Service { get; set; }

    private List<UploadFile> PreviewFileList { get; } = new();

    private string? DefaultLogo { get; set; }

    [NotNull]
    private string? DefaultLogoFolder { get; set; }

    [NotNull]
    private CancellationTokenSource? ReadToken { get; set; }

    [Inject]
    [NotNull]
    private IWebHostEnvironment? WebHost { get; set; }

    [NotNull]
    private List<Bdtxszlan1Entity>? Items { get; set; }


    private List<ConsoleMessageItem> Messages { get; } = new();

    [CascadingParameter]
    [NotNull]
    private Layout? Layout { get; set; }


    private string _receiveData;


    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    //protected override void OnInitialized()
    //{
    //    base.OnInitialized();

    //    Items = Bdtxszlan1Service.GetAll(new Sql("SELECT * from BDSBTXLAN"));
    //}



    private bool _connected;
    private bool _connected2;
    private bool _connected3;


    //private async Task Test()
    //{
    //    int count = 100000;
    //    var liuliang1 = "0";

    //    for (var index = 0; index < count; index++)
    //    {
    //        //await TcpClientService.SendAsync(new byte[] { 0x41, 0x0D }, 0, 2);
    //        //await TcpClientService.SendAsync("A \n");

    //        //await Task.Delay(300);
    //        //var data = await TcpClientService.Receive();
    //        //liuliang1 = Encoding.ASCII.GetString(data.ToArray());
    //        //await Task.Delay(100);
    //        //Messages.Add(new()
    //        //{
    //        //    Message = $"  {DateTime.Now} : 循环采集{count},转换{liuliang1}"
    //        //});
    //    }

    //    Dataliuliang1 = liuliang1;





    //}


    //private async Task OnConnectAsync()
    //{
    //    // 连接命令
    //    //using var tcpClient1 = new TcpClient();
    //    //await TcpClientService.ConnectAsync("192.168.117.7", 20001);   
    //    //_connected = true;

    //    ////Dataliuliang1 = await Test(tcpClient1);

    //    //StateHasChanged();
    //}

    //async Task<string> Check(TcpClient tcpClient1)
    //{
    //    while (tcpClient1.Connected)
    //    {

    //        for (; ; )
    //        {
    //            await TcpClientService.SendAsync(new byte[] { 0x41, 0x0D }, 0, 2);
    //            await TcpClientService.SendAsync("A \n");
    //            await Task.Delay(300);
    //            var data = await TcpClientService.Receive();
    //            Dataliuliang1 = Encoding.ASCII.GetString(data.ToArray());
    //            await Task.Delay(100);
    //            Messages.Add(new()
    //            {
    //                Message = $"  {DateTime.Now} : 循环采集,转换{Dataliuliang1}"
    //            });
    //        }            

    //    }
    //    return Dataliuliang1;
    //}






    private string? _pressureValue;

    private string? _flow1Value;

    private string? _flow2Value;

    private static CancellationTokenSource? _cancellationTokenSource;

    private async Task OnClickStartButton()
    {
        _cancellationTokenSource = new();
        foreach (var item in Items)
        {
            try
            {
                var client = TcpClientFactory.GetService(item.IPADD, item.PORT);
                await client.ConnectAsync(item.IPADD, item.PORT, _cancellationTokenSource.Token);

                var data = item.CXZZL;
                if (!string.IsNullOrEmpty(data))
                {
                    var buffer = MessageHelper.ConvertFromHexString(data);

                    // 首次查询无反馈
                    await client.SendAsync(buffer, _cancellationTokenSource.Token);

                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await Task.Delay(200, _cancellationTokenSource.Token);
                            // 轮询查询
                            while (_cancellationTokenSource is { IsCancellationRequested: false })
                            {
                                await client.SendAsync(buffer, _cancellationTokenSource.Token);
                                var receiveData = await client.Receive(cancellationToken: _cancellationTokenSource.Token);
                                // 处理接受到的电文
                                await ParseMessage(item.DEVICENAME, [.. receiveData]);
                                await Task.Delay(2000, _cancellationTokenSource.Token);
                            }
                        }
                        catch (TaskCanceledException) { }
                        catch (OperationCanceledException) { }
                    });
                }
            }
            catch (TaskCanceledException) { }
            catch (OperationCanceledException) { }
        }
    }

    private async Task ParseMessage(string deviceName, byte[] data)
    {
        var segs = Encoding.ASCII.GetString(data).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (deviceName == "流量计1" && segs.Length > 2)
        {
            _flow1Value = segs[2];
        }
        else if (deviceName == "流量计2" && segs.Length > 2)
        {
            _flow2Value = segs[2];
        }
        else if (deviceName == "压力传感器" && segs.Length > 1)
        {
            _pressureValue = segs[1];
        }
        await InvokeAsync(StateHasChanged);
    }

    private void OnClickStopButton()
    {
        _flow1Value = "0";
        _flow2Value = "0";
        _pressureValue = "0";

        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource?.Dispose();
        _cancellationTokenSource = null;
    }

    private static bool GetStarButtonState() => _cancellationTokenSource is { IsCancellationRequested: false };

    private static bool GetStopButtonState() => _cancellationTokenSource is not { IsCancellationRequested: false };


    private Task OnConnectAsync2()
    {
        //using var tcpClient2 = new TcpClient();
        //await TcpClientService.ConnectAsync("192.168.117.7", 20002);
        //_connected2 = true;
        //StateHasChanged();
        return Task.CompletedTask;
    }
    private async Task OnConnectAsync3()
    {
        using var tcpClient3 = new TcpClient();
        tcpClient3.Connect("192.168.117.7", 20003);
        await tcpClient3.GetStream().WriteAsync(Encoding.ASCII.GetBytes("41 0D"));


        _connected3 = true;
        StateHasChanged();
    }


    private Task OnCloseAsync()
    {
        //TcpClientService.Close();
        //_connected = false;
        //StateHasChanged();
        return Task.CompletedTask;
    }


    private Task OnCloseAsync2()
    {
        //TcpClientService.Close();
        //_connected2 = false;
        //StateHasChanged();
        return Task.CompletedTask;
    }

    private Task OnCloseAsync3()
    {
        //TcpClientService.Close();
        //_connected3 = false;
        //StateHasChanged();
        return Task.CompletedTask;
    }


    private async Task OnSendAsync(string command, bool receive = false)
    {
        //await TcpClientService.SendAsync(command);

        //if (receive)
        //{
        //    var buffer = await TcpClientService.Receive();
        //    if (buffer.Any())
        //    {
        //        _receiveData = Encoding.ASCII.GetString(buffer.ToArray());
        //        StateHasChanged();
        //    }
        //}
    }


    //曲线表
    private Task<ChartDataSource> OnInit2()
    {
        var ds = new ChartDataSource();
        var sql = new Sql("SELECT * from BDYLLOG ");
        var data = Bdyllog1Service.GetAll(sql);

        ds.Options.Title = "压力板压力表曲线图";
        ds.Options.X.Title = "采集时间区间";
        ds.Options.Y.Title = "压力值（Kpa）";
        ds.Options.X.Stacked = true;
        ds.Options.Y.Stacked = true;
        //ds.Labels = data.Select(i => i.TIME.ToString("dd"));

        ds.Data.Add(new ChartDataset()
        {
            Label = "设点压力",
            Data = data.Select(i => i.MBYLZ).Cast<object>()
        });
        ds.Data.Add(new ChartDataset()
        {
            Label = "反馈压力",
            Data = data.Select(i => i.FKYLZ).Cast<object>()
        });


        return Task.FromResult(ds);
    }

    private Task<ChartDataSource> OnInit3()
    {
        var ds = new ChartDataSource();
        var sql = new Sql("SELECT * from BDLLLOG1 ");
        var data = Bdyllog1Service.GetAll(sql);

        ds.Options.Title = "压力板流量计1曲线图";
        ds.Options.X.Title = "采集时间区间";
        ds.Options.Y.Title = "电流（mA）";
        ds.Options.X.Stacked = true;
        ds.Options.Y.Stacked = true;
        //ds.Labels = data.Select(i => i.TIME.ToString("dd"));

        ds.Data.Add(new ChartDataset()
        {
            Label = "设定电流",
            Data = data.Select(i => i.MBYLZ).Cast<object>()
        });
        ds.Data.Add(new ChartDataset()
        {
            Label = "反馈电流",
            Data = data.Select(i => i.FKYLZ).Cast<object>()
        });


        return Task.FromResult(ds);
    }
    private Task<ChartDataSource> OnInit4()
    {
        var ds = new ChartDataSource();
        var sql = new Sql("SELECT * from BDLLLOG2 ");
        var data = Bdyllog1Service.GetAll(sql);

        ds.Options.Title = "压力板流量计2曲线图";
        ds.Options.X.Title = "采集时间区间";
        ds.Options.Y.Title = "电流（mA）";
        ds.Options.X.Stacked = true;
        ds.Options.Y.Stacked = true;
        //ds.Labels = data.Select(i => i.TIME.ToString("dd"));

        ds.Data.Add(new ChartDataset()
        {
            Label = "设定电流",
            Data = data.Select(i => i.MBYLZ).Cast<object>()
        });
        ds.Data.Add(new ChartDataset()
        {
            Label = "反馈电流",
            Data = data.Select(i => i.FKYLZ).Cast<object>()
        });


        return Task.FromResult(ds);
    }


    async Task<string> Receive(TcpClient tcpClient1)
    {
        NetworkStream? stream = null;

        var buffer = new byte[1024];
        var data = new List<byte>();
        var receiveData = "";

        while (tcpClient1.Connected)
        {
            stream ??= tcpClient1.GetStream();
            var len = await stream.ReadAsync(buffer, 0, buffer.Length);


            var payload = new byte[len];
            Buffer.BlockCopy(buffer, 0, payload, 0, len);
            data.AddRange(payload);

            var index = data.IndexOf(0x0A);
            if (index > -1)
            {

                receiveData = Encoding.ASCII.GetString(data.Take(index).ToArray());
                break;
            }
        }
        return receiveData;
    }




}
