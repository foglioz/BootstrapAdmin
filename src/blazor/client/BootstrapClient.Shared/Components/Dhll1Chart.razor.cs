// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;
using PetaPoco;

namespace BootstrapClient.Web.Shared.Components;

/// <summary>
/// 
/// </summary>
public partial class Dhll1Chart : IDisposable
{
    [Inject]
    [NotNull]
    private IPiddyyclog1? Piddyyclog1Service { get; set; }

    [Inject]
    [NotNull]
    private IPiddyyclog2? Piddyyclog2Service { get; set; }

    [Inject]
    [NotNull]
    private IBdyllog1? Bdyllog1Service { get; set; }

    [Inject, NotNull]
    private IPIDService? PIDService { get; set; }

    private Chart _chart1 = default!;

    private CancellationTokenSource _cancellationTokenSource = new();

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="firstRender"></param>
    protected override void OnAfterRender(bool firstRender)
    {
        base.OnAfterRender(firstRender);

        if (firstRender)
        {
            Task.Run(async () =>
            {
                while (_cancellationTokenSource is { IsCancellationRequested: false })
                {
                    if (PIDService.IsRunning)
                    {
                        await _chart1.Update(ChartAction.Reload);

                        try
                        {
                            await Task.Delay(2000, _cancellationTokenSource.Token);
                        }
                        catch (OperationCanceledException) { }
                    }
                }
            });
        }
    }

    //曲线表
    private Task<ChartDataSource> OnInit1()
    {
        var ds = new ChartDataSource();
        var sql = new Sql("SELECT max(Id) as ID ,max(DYYCMBZ1) as DYYCMBZ1, max(DYYCHCZ1) as DYYCHCZ1, max(TIME) as TIME, max(WDMIN )as WDMIN ,max(WDMAX )as WDMAX from PIDDYYCLOG1 where TIME > DateAdd(minute, -5, getdate()) group by format(TIME, 'yyyyMMddHHmmss')");
        var data = Piddyyclog1Service.GetAll(sql);

        ds.Options.Title = "低压压传1表曲线图";
        ds.Options.X.Title = "采集时间区间";
        ds.Options.Y.Title = "压力值（Kpa）";
        ds.Options.ShowXScales = true;
        ds.Options.ShowYScales = true;
        ds.Labels = data.Select(i => i.TIME.ToString("mm:ss"));
        ds.Options.Colors = new Dictionary<string, string>
        {
            { "blue", "rgb(54, 162, 235)" },
            { "green", "rgb(71, 190, 125)" },
            { "red1", "rgb(217, 33, 78)" },
            { "red2", "rgb(217, 33, 78)" }
        };

        ds.Data.Add(new ChartDataset()
        {
            Label = "设点压力",
            Data = data.Select(i => (object)i.DYYCMBZ1),
            PointRadius = 1,
            BorderWidth = 1,
            ShowPointStyle = false
        });
        ds.Data.Add(new ChartDataset()
        {
            Label = "反馈压力",
            Data = data.Select(i => (object)i.DYYCHCZ1),
            PointRadius = 1,
            BorderWidth = 1,
            ShowPointStyle = false
        });
        ds.Data.Add(new ChartDataset()
        {
            Label = "上限",
            Data = data.Select(i => (object)(i.WDMAX)),
            PointRadius = 1,
            BorderWidth = 1,
            ShowPointStyle = false
        });
        ds.Data.Add(new ChartDataset()
        {
            Label = "下限",
            Data = data.Select(i => (object)(i.WDMIN)),
            PointRadius = 1,
            BorderWidth = 1,
            ShowPointStyle = false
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

    private void Dispose(bool disposing)
    {
        if (disposing)
        {
            _cancellationTokenSource.Cancel();
            _cancellationTokenSource.Dispose();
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
