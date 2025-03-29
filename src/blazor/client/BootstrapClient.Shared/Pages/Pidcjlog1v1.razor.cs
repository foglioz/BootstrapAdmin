// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;

namespace BootstrapClient.Web.Shared.Pages;

/// <summary>
/// 
/// </summary>
public partial class Pidcjlog1v1 : IDisposable
{
    private Chart _chart1 = default!;

    private CancellationTokenSource? _cancellationTokenSource;

    [Inject, NotNull]
    private IPidcjlog1? Log { get; set; }

    [Inject]
    [NotNull]
    private IBdda1? Bdda1Service { get; set; }
    [Inject]
    [NotNull]
    private IBdms? BdmsService { get; set; }


    private List<SelectedItem> _bddaItems = [];
    private List<SelectedItem> _bdmsItems = [];

    private string SelectedBdItem = "";
    private string SelectedMsItem = "";

    /// <summary>
    /// 
    /// </summary>
    [Parameter, NotNull]
    public Pidcjlog1Entity? Entity { get; set; }

    private List<SelectedItem> Items { get; } = new List<SelectedItem>
    {
        new("query", "历史查询模式"),
        new("loop", "实时刷新模式"),
        new("loop10s", "实时刷新模式10s"),
        new("loop20s", "实时刷新模式20s"),
        new("loop30s", "实时刷新模式30s"),
        new("loop60s", "实时刷新模式60s")
    };

    private string CurrentMode { get; set; } = "loop";

    private DateTime StartTime { get; set; } = DateTime.Now;

    private DateTime EndTime { get; set; } = DateTime.Now;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        _bddaItems.AddRange(Bdda1Service.GetAll().Select(i => new SelectedItem($"{i.CPDH}|{i.CPBM}", $"{i.CPDH}-{i.CPBM}")));
        _bdmsItems.AddRange(BdmsService.GetAll().Select(i => new SelectedItem($"{i.MSMC}|{i.MSMC}", $"{i.MSMC}")));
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
            Task.Run(async () =>
            {
                _cancellationTokenSource ??= new();
                while (_cancellationTokenSource is { IsCancellationRequested: false })
                {
                    var time1 = "";
                    if (CurrentMode == "loop")
                    {
                        EndTime = DateTime.Now;
                        await _chart1.Update(ChartAction.Reload);
                    }

                    else if (CurrentMode == "loop10s")
                    {
                        EndTime = DateTime.Now;

                        if (EndTime.Second >= 10)
                        {
                            time1 = $"{EndTime.Year}/{EndTime.Month}/{EndTime.Day} {EndTime.Hour}:{EndTime.Minute}:{EndTime.Second - 10}";
                        }
                        else
                        {
                            time1 = $"{EndTime.Year}/{EndTime.Month}/{EndTime.Day} {EndTime.Hour}:{EndTime.Minute - 1}:{EndTime.Second + 50}";

                        }
                        StartTime = DateTime.Parse(time1);
                        await _chart1.Update(ChartAction.Reload);
                    }
                    else if (CurrentMode == "loop20s")
                    {
                        EndTime = DateTime.Now;

                        if (EndTime.Second >= 20)
                        {
                            time1 = $"{EndTime.Year}/{EndTime.Month}/{EndTime.Day} {EndTime.Hour}:{EndTime.Minute}:{EndTime.Second - 20}";
                        }
                        else
                        {
                            time1 = $"{EndTime.Year}/{EndTime.Month}/{EndTime.Day} {EndTime.Hour}:{EndTime.Minute - 1}:{EndTime.Second + 40}";

                        }
                        StartTime = DateTime.Parse(time1);
                        await _chart1.Update(ChartAction.Reload);
                    }
                    else if (CurrentMode == "loop30s")
                    {
                        EndTime = DateTime.Now;

                        if (EndTime.Second >= 30)
                        {
                            time1 = $"{EndTime.Year}/{EndTime.Month}/{EndTime.Day} {EndTime.Hour}:{EndTime.Minute}:{EndTime.Second - 30}";
                        }
                        else
                        {
                            time1 = $"{EndTime.Year}/{EndTime.Month}/{EndTime.Day} {EndTime.Hour}:{EndTime.Minute - 1}:{EndTime.Second + 30}";


                        }
                        StartTime = DateTime.Parse(time1);
                        await _chart1.Update(ChartAction.Reload);
                    }
                    else if (CurrentMode == "loop60s")
                    {
                        EndTime = DateTime.Now;

                        if (EndTime.Minute >= 1)
                        {
                            time1 = $"{EndTime.Year}/{EndTime.Month}/{EndTime.Day} {EndTime.Hour}:{EndTime.Minute - 1}:{EndTime.Second}";
                        }
                        else
                        {
                            time1 = $"{EndTime.Year}/{EndTime.Month}/{EndTime.Day} {EndTime.Hour}:{EndTime.Minute}:{EndTime.Second - 59}";


                        }
                        StartTime = DateTime.Parse(time1);
                        await _chart1.Update(ChartAction.Reload);
                    }

                    try
                    {
                        await Task.Delay(1000, _cancellationTokenSource.Token);
                    }
                    catch (OperationCanceledException) { }
                }
            });
        }
    }

    private async Task OnClick()
    {
        await _chart1.Update(ChartAction.Reload);
    }

    private Task<ChartDataSource> OnInit1()
    {
        var cpdh = "";
        var cpbm = "";


        if (!string.IsNullOrEmpty(SelectedBdItem))
        {
            var segs = SelectedBdItem.Split('|');
            if (segs.Length == 2)
            {
                cpdh = segs[0];
                cpbm = segs[1];
            }
        }
        var msmc = "";

        if (!string.IsNullOrEmpty(SelectedMsItem))
        {
            var segs = SelectedMsItem.Split('|');
            if (segs.Length == 2)
            {
                msmc = segs[0];
                msmc = segs[1];
            }
        }




        var ds = new ChartDataSource();
        var sql = new Sql("select * from PIDCJLOG");
        sql.Where("[CJTIME] between @0 and @1", StartTime.ToString("yyyy-MM-dd HH:mm:ss"), EndTime.ToString("yyyy-MM-dd HH:mm:ss"));
        if (!string.IsNullOrEmpty(cpdh))
        {
            sql.Where("cpdh = @0", cpdh);
        }
        if (!string.IsNullOrEmpty(cpbm))
        {
            sql.Where("cpbm = @0", cpbm);
        }
        if (!string.IsNullOrEmpty(msmc))
        {
            sql.Where("msmc = @0", msmc);
        }


        sql.OrderBy("[CJTIME]");

        var data = Log.GetAll(sql);

        ds.Options.Title = $" 动态曲线图 低压压传1 标定模式：{Entity.MSMC} 误差范围:{Entity.BDMBYLWC}%";
        ds.Options.X.Title = $"采集时间区间 ";
        ds.Options.Y.Title = $"低压压传1(Kpa) ";
        ds.Options.ShowXScales = true;
        ds.Options.ShowYScales = true;
        ds.Labels = data.Select(i => i.CJTIME.ToString("yyyy-MM-dd HH:mm:ss"));
        var lname = $"低压压传1";
        if (lname == "低压压传1")
        {
            ds.Options.Colors = new Dictionary<string, string>
        {
            { "blue", "rgb(54, 162, 235)" },
            { "green", "rgb(71, 190, 125)" },
            { "red1", "rgb(217, 33, 78)" },
            { "red2", "rgb(217, 33, 78)" }
        };
            ds.Data.Add(new ChartDataset()
            {
                Label = $"设点压力:{Entity.BDMBYL}",
                Data = data.Select(i => (object)i.BDMBYL),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
            ds.Data.Add(new ChartDataset()
            {
                Label = $"低压压传1反馈压力:{Entity.DYKP1}",
                Data = data.Select(i => (object)i.DYKP1),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
            ds.Data.Add(new ChartDataset()
            {
                Label = $"上限:{Entity.BDMBYLMAX}",
                Data = data.Select(i => (object)(i.BDMBYLMAX)),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
            ds.Data.Add(new ChartDataset()
            {
                Label = $"下限:{Entity.BDMBYLMIN}",
                Data = data.Select(i => (object)(i.BDMBYLMIN)),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });


        }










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
