// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Components;
using BootstrapClient.Web.Shared.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiniExcelLibs;
using PetaPoco;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BootstrapClient.Web.Shared.Pages;
/// <summary>
/// 
/// </summary>
public partial class Ckbd1 : IDisposable
{
    [Inject]
    [NotNull]
    private ISampleTcpClientService? SampleTcpClientService { get; set; }

    [Inject]
    [NotNull]
    private Microsoft.Extensions.Configuration.IConfiguration? Configuration { get; set; }

    [Inject]
    [NotNull]
    private ICkbd1? Ckbd1Service { get; set; }

    [Inject]
    [NotNull]
    private IPIDService? PIDService { get; set; }

    [Inject]
    [NotNull]
    private IPidcjlog1? Pidcjlog1 { get; set; }

    [Inject]
    [NotNull]
    private IBdyllog1? Bdyllog1Service { get; set; }

    [Inject]
    [NotNull]
    private IPiddyyclog1? Piddyyclog1Service { get; set; }

    [Inject]
    [NotNull]
    private IPiddyyclog2? Piddyyclog2Service { get; set; }

    [Inject]
    [NotNull]
    private ITableExport? ExcelExport { get; set; }

    [Inject]
    [NotNull]
    private ToastService? ToastService { get; set; }

    [NotNull]
    private ITableSearchModel CustomerSearchModel { get; set; } = new Ckbd1SearchModel();

    [Inject]
    [NotNull]
    private IWebHostEnvironment? WebHost { get; set; }

    [Inject]
    [NotNull]
    private IBdtxszlan1? Bdtxszlan1Service { get; set; }

    [Inject]
    [NotNull]
    private IBdkzkgsb2? Bdkzkgsb2Service { get; set; }

    [Inject]
    [NotNull]
    private IBdda1? Bdda1Service { get; set; }
    [Inject]
    [NotNull]
    private IBdcgq1? Bdcgq1Service { get; set; }

    [Inject]
    [NotNull]
    private IPiddyyclog2? logService2 { get; set; }

    [Inject]
    [NotNull]
    private IPIDAlgorithmService? PIDAlgorithmService { get; set; }

    [NotNull]
    private Table<Ckbd1Entity>? TableCkbd1 { get; set; }

    [NotNull]
    private List<Bdtxszlan1Entity>? Items { get; set; }

    [Inject]
    [NotNull]
    private DownloadService? DownloadService { get; set; }

    [NotNull]
    private List<Bdkzkgsb2Entity>? Items2 { get; set; }

    [Inject]
    [NotNull]
    private IPidcjlog1? Pidcjlog1Service { get; set; }

    private bool _autoRefreshProgress = false;

    private SampleItem _sampleValue = new();

    private CancellationTokenSource? _cancellationTokenSource;

    private string SelectedSensor { get; set; } = "低压传感器1";

    private int SelectedBdItem { get; set; }

    [NotNull]
    private string? SelectedCgq { get; set; }

    private readonly SelectedItem[] Sensors =
    [
        //new("低压传感器1", "低压传感器1"),
        //new("低压传感器2", "低压传感器2"),
        //new("低压1与低压2的平均值", "低压1与低压2的平均值")
    ];

    private bool CalibrationButtonStatus => string.IsNullOrEmpty(SelectedSensor);

    private List<SelectedItem> BddaItems { get; set; } = new();

    private List<SelectedItem> BdcgqItems { get; set; } = new();

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        BddaItems.AddRange(Bdda1Service.GetAll().Select(i => new SelectedItem(i.ID.ToString(), $"{i.CPMC}（{i.CPBM}-{i.DABH}）")));
        BdcgqItems.AddRange(Bdcgq1Service.GetAll().Select(i => new SelectedItem(i.CGQMC.ToString(), $"{i.CGQMC}")));
    }



    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="firstRender"></param>
    protected override void OnAfterRender(bool firstRender)
    {
        base.OnAfterRender(firstRender);

        if (firstRender)
        {
            UpdateValue();
        }
    }

    private void UpdateValue()
    {
        _cancellationTokenSource ??= new();
        _ = Task.Run(async () =>
        {
            while (_cancellationTokenSource is { IsCancellationRequested: false })
            {
                try
                {
                    _sampleValue = SampleTcpClientService.GetValue();
                    if (string.IsNullOrEmpty(_presetValuePressure) && _sampleValue.SettingPressure != "0")
                    {
                        _presetValuePressure = _sampleValue.SettingPressure;
                    }

                    else if (string.IsNullOrEmpty(_presetValueCurrent) && _sampleValue.SettingProportionalCurrent != "0")
                    {
                        _presetValueCurrent = _sampleValue.SettingProportionalCurrent;
                    }
                    else if (string.IsNullOrEmpty(_presetValueVoltage) && _sampleValue.SettingProportionalVoltage != "0")
                    {
                        _presetValueVoltage = _sampleValue.SettingProportionalVoltage;
                    }

                    await InvokeAsync(StateHasChanged);

                    await Task.Delay(200, _cancellationTokenSource.Token);
                }
                catch (TaskCanceledException) { }
            }
        });
    }

    private void OnClickStartButton()
    {
        if (!SampleTcpClientService.IsRunning)
        {
            Items = Bdtxszlan1Service.GetAll(new Sql("SELECT * from BDSBTXLAN"));
            SampleTcpClientService.Start(Items);
        }
    }

    private Task OnClickConnectButton()
    {
        if (!SampleTcpClientService.IsRunning)
        {
            Items2 = Bdkzkgsb2Service.GetAll(new Sql("SELECT * from BDKGDY "));

            SampleTcpClientService.Start(Items);
        }
        return Task.CompletedTask;
    }

    private void OnClickStopButton()
    {
        if (SampleTcpClientService.IsRunning)
        {
            SampleTcpClientService.Stop();
        }
    }

    private async Task OnClickPIDConnectButton()
    {
        //创建连接电源
        await PIDService.ConnectAsync("192.168.117.7", 20006);


    }

    private void OnClickPIDDisconnectButton()
    {
        PIDService.Disconnect();
    }

    private async Task OnClickOpenPIDButton()
    {
        await PIDService.Open();
    }

    private async Task OnClickClosePIDButton()
    {
        await PIDService.Close();
    }



    private string _presetValuePressure = "";
    private string _presetValueCurrent = "";
    private string _presetValueVoltage = "";

    /// <summary>
    /// 设置压力
    /// </summary>
    /// <returns></returns>
    private Task OnConfirmSet()
    {
        if (SampleTcpClientService.IsRunning)
        {
            SampleTcpClientService.SetPressure(_presetValuePressure);
        }
        return Task.CompletedTask;
    }

    /// <summary>
    /// 设置电流
    /// </summary>
    /// <returns></returns>
    private async Task OnSetCurrent()
    {
        await PIDService.SetCurrent(_presetValueCurrent);

        //if (SampleTcpClientService.IsRunning)
        //{
        //    SampleTcpClientService.SetCurrent(_presetValueCurrent);
        //}
        //return Task.CompletedTask;
    }

    /// <summary>
    /// 设置电压
    /// </summary>
    /// <returns></returns>
    private async Task OnSetVol()
    {
        await PIDService.SetVol(_presetValueVoltage);
        //if (SampleTcpClientService.IsRunning)
        //{
        //    SampleTcpClientService.SetVoltage(_presetValueVoltage);
        //}
        //return Task.CompletedTask;
    }

    //曲线表
    private Task<ChartDataSource> OnInit2()
    {
        var ds = new ChartDataSource();
        var sql = new Sql("SELECT * from PIDDYYCLOG1");
        var data = Piddyyclog1Service.GetAll(sql);

        ds.Options.Title = "低压压传1表曲线图";
        ds.Options.X.Title = "采集时间区间";
        ds.Options.Y.Title = "压力值（Kpa）";
        ds.Options.X.Stacked = true;
        ds.Options.Y.Stacked = true;
        //ds.Labels = data.Select(i => i.TIME.ToString("dd"));

        ds.Data.Add(new ChartDataset()
        {
            Label = "设点压力",
            Data = data.Select(i => i.DYYCMBZ1).Cast<object>()
        });
        ds.Data.Add(new ChartDataset()
        {
            Label = "反馈压力",
            Data = data.Select(i => i.DYYCHCZ1).Cast<object>()
        });


        return Task.FromResult(ds);
    }

    private Task<ChartDataSource> OnInit3()
    {
        var ds = new ChartDataSource();
        var sql = new Sql("SELECT * from PIDDYYCLOG2 ");
        var data = Piddyyclog2Service.GetAll(sql);

        ds.Options.Title = "低压压传2表曲线图";
        ds.Options.X.Title = "采集时间区间";
        ds.Options.Y.Title = "电流（mA）";
        ds.Options.X.Stacked = true;
        ds.Options.Y.Stacked = true;
        //ds.Labels = data.Select(i => i.TIME.ToString("dd"));

        ds.Data.Add(new ChartDataset()
        {
            Label = "设点压力",
            Data = data.Select(i => i.DYYCMBZ2).Cast<object>()
        });
        ds.Data.Add(new ChartDataset()
        {
            Label = "反馈压力",
            Data = data.Select(i => i.DYYCHCZ2).Cast<object>()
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

    private int CalibrationId { get; set; }

    private int CalibrationSyyccs { get; set; }

    private string? CalibrationCpdh { get; set; }

    private string? CalibrationCpbm { get; set; }

    private static double GetProgress(Ckbd1Entity item)
    {
        var ret = 0d;
        if (item.EndTime.HasValue && item.StableTime.HasValue)
        {
            var ts = item.EndTime.Value - item.StableTime.Value;
            double ret1 = ts.TotalMinutes * 100 / item.StaTime;
            ret = Math.Round(ret1, 2);
        }
        return ret;
    }

    private static string GetInterval(Ckbd1Entity item)
    {
        var ret = "0 分";
        if (item.StableTime.HasValue)
        {
            var ts = (item.EndTime ?? DateTime.Now) - item.StableTime.Value;
            ret = $"{ts.Minutes} 分 {ts.Seconds} 秒";
        }
        return ret;
    }

    /// <summary>
    /// PID控制选择
    /// </summary>
    /// <returns></returns>
    private async Task OnClickPIDStartButton()
    {
        await ToastService.Information("PID控制", "已经开始运行");
        _autoRefreshProgress = true;
        await PIDService.Run(SelectedBdItem, SelectedCgq);
    }

    private async Task OnClickPIDStopButton()
    {
        await PIDService.Stop();
        _autoRefreshProgress = false;
    }

    private Task<bool> OnSaveAsync(Ckbd1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Ckbd1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Ckbd1Entity>> OnQueryAsync(QueryPageOptions options)
    {
        var items = Ckbd1Service.GetAll();

        var ret = new QueryData<Ckbd1Entity>()
        {
            Items = items,
            TotalCount = items.Count
        };
        return Task.FromResult(ret);
    }

    private Task<QueryData<Pidcjlog1Entity>> OnQueryDetailAsync(QueryPageOptions options)
    {
        var items = Pidcjlog1Service.GetTop();
        var ret = new QueryData<Pidcjlog1Entity>()
        {
            Items = items
        };
        return Task.FromResult(ret);
    }

    private bool File1Clear { get; set; }

    private async Task OnClickImportButton(UploadFile file)
    {
        if (File1Clear)
        {
            // File1Clear 为真时需要先删除所有数据再插入
            //File1Clear = false;
            Ckbd1Service.Truncate();
        }
        else
        {

            Ckbd1Service.Truncate();

        }
        // Server Side 使用
        // Web Assembly 模式下必须使用 webapi 方式去保存文件到服务器或者数据库中
        // 生成写入文件名称
        //var fileName = Path.Combine(WebHost.WebRootPath, $"upload\\PIDDYCGQ1\\{DateTimeOffset.Now:yyyyMMdd}", $"PIDDYCGQ1-{file.OriginFileName}");
        //var ret = await file.SaveToFileAsync(fileName, file.Size);
        var fileName = Path.Combine(WebHost.WebRootPath, $"upload\\PIDDYCGQ1\\{DateTimeOffset.Now:yyyyMMdd}", $"PIDDYCGQ1-{file.OriginFileName}");
        var ret = await file.SaveToFileAsync(fileName, file.Size);

        if (ret)
        {
            await ToastService.Success("上传文件", "文件保存成功");
            await ToastService.Success("导入文件", "开始导入文件 ...");
            await ImportFile(fileName);
        }
        else
        {
            await ToastService.Error("上传文件", "文件保存失败");
        }
    }

    private async Task OnClickExportButton()
    {
        var data = Ckbd1Service.GetAll();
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

            var ret = await ExcelExport.ExportAsync(data, TableCkbd1.Columns, $"PIDDYCGQ1-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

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

    private Task ImportFile(string fileName) => Task.Run(() =>
    {
        using var fs = File.OpenRead(fileName);
        var rows = fs.Query(startCell: "A2").ToList();
        // 构造 DataTable
        var dt = new DataTable();
        dt.Columns.Add(new DataColumn("TarKpa", typeof(string)));
        dt.Columns.Add(new DataColumn("PIDKP", typeof(string)));
        dt.Columns.Add(new DataColumn("PIDKI", typeof(string)));
        dt.Columns.Add(new DataColumn("PIDKD", typeof(string)));
        dt.Columns.Add(new DataColumn("StaTime", typeof(string)));
        dt.Columns.Add(new DataColumn("StaError", typeof(string)));
        dt.Columns.Add(new DataColumn("TypeD", typeof(string)));
        dt.Columns.Add(new DataColumn("FileName", typeof(string)));
        var url1 = fileName.Replace(WebHost.WebRootPath, "").Replace("\\", "/");

        for (var index = 0; index < rows.Count; index += 1)
        {
            dt.Rows.Add(rows[index].B, rows[index].C, rows[index].D, rows[index].E, rows[index].F, rows[index].G, url1);
        }
        dt.AcceptChanges();

        if (dt.Rows.Count > 0)
        {
            // 插入数据库
            var connString = "Data Source=192.168.117.116;Initial Catalog=HZXLOGDATA;User ID=sa;Password=Xckj@2024";
            if (!string.IsNullOrEmpty(connString))
            {
                using var bulkCopy = new SqlBulkCopy(connString);
                bulkCopy.DestinationTableName = "PIDDYCGQ1";
                bulkCopy.WriteToServer(dt);
            }
        }
    });

    private void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
                _cancellationTokenSource.Dispose();
                _cancellationTokenSource = null;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
