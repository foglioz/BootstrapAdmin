// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;
using PetaPoco;

namespace BootstrapClient.Web.Shared.Pages;

/// <summary>
/// 
/// </summary>
public partial class Ckbd1 : IDisposable
{
    [Inject]
    [NotNull]
    private ToastService? ToastService { get; set; }

    [Inject]
    [NotNull]
    private ISampleTcpClientService? SampleTcpClientService { get; set; }



    [Inject]
    [NotNull]
    private IBdyllog1? Bdyllog1Service { get; set; }

    [Inject]
    [NotNull]
    private IBdtxszlan1? Bdtxszlan1Service { get; set; }

    [Inject]
    [NotNull]
    private IBdkzkgsb2? Bdkzkgsb2Service { get; set; }

    [NotNull]
    private List<Bdtxszlan1Entity>? Items { get; set; }

    [NotNull]
    private List<Bdkzkgsb2Entity>? Items2 { get; set; }

    private SampleItem _sampleValue = new();

    private CancellationTokenSource? _cancellationTokenSource;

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
                    await InvokeAsync(StateHasChanged);
                    await Task.Delay(2000, _cancellationTokenSource.Token);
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
            //SampleTcpClientService.Start(Items.Where(i => i.DEVICENAME == "AD1高压压传采集").ToList());
            SampleTcpClientService.Start(Items);
        }
    }

    private void OnClickStartBLFButton()
    {
        if (!SampleTcpClientService.IsRunning)
        {
            Items2 = Bdkzkgsb2Service.GetAll(new Sql("SELECT * from BDKGDY "));
            
            SampleTcpClientService.Start(Items);
        }
    }

    private void OnClickStopButton()
    {
        if (SampleTcpClientService.IsRunning)
        {
            SampleTcpClientService.Stop();
        }
    }

    private string _presetValuePressure = "";
    private string _presetValueProportional1 = "";
    private string _presetValueProportional2 = "";

    private Task OnConfirmSet()
    {
        if (SampleTcpClientService.IsRunning)
        {
            SampleTcpClientService.SetPressure(_presetValuePressure);
        }
        return Task.CompletedTask;
    }

    private Task OnConfirmSetBLF1()
    {
        if (SampleTcpClientService.IsRunning)
        {
            SampleTcpClientService.SetPressure(_presetValueProportional1);
        }
        return Task.CompletedTask;
    }

    private Task OnConfirmSetBLF2()
    {
        if (SampleTcpClientService.IsRunning)
        {
            SampleTcpClientService.SetPressure(_presetValueProportional2);
        }
        return Task.CompletedTask;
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
