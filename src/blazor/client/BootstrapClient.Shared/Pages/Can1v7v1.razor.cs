// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Messages;
using PetaPoco;

namespace BootstrapClient.Web.Shared.Pages;

/// <summary>
/// 
/// </summary>
public partial class Can1v7v1 : IDisposable
{
    private Chart _chart1 = default!;

    private CancellationTokenSource? _cancellationTokenSource;

    [Inject, NotNull]
    private ICanlog1v7v1? Log { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [Parameter, NotNull]
    public Can1v7Entity? Entity { get; set; }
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

        DispatchService.Subscribe(UpdateStartTime);
    }
    private async Task UpdateStartTime(DispatchEntry<SyncTimeEntity> entity)
    {
        if (entity.Name == "SyncChartStartTime" && entity.Entry != null)
        {
            StartTime = entity.Entry.Time;
            await InvokeAsync(StateHasChanged);
        }
    }

    [Inject, NotNull]
    private IDispatchService<SyncTimeEntity>? DispatchService { get; set; }

    private Task OnResetTime()
    {
        StartTime = DateTime.Now;
        DispatchService.Dispatch(new DispatchEntry<SyncTimeEntity>()
        {
            Entry = new SyncTimeEntity()
            {
                Time = StartTime
            },
            Name = "SyncChartStartTime"
        });
        return Task.CompletedTask;
    }
    private Task OnSyncTime()
    {

        DispatchService.Dispatch(new DispatchEntry<SyncTimeEntity>()
        {
            Entry = new SyncTimeEntity()
            {
                Time = StartTime
            },
            Name = "SyncChartStartTime"
        });
        return Task.CompletedTask;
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
        var ds = new ChartDataSource();
        var sql = new Sql("select * from CANAPIDQ7LOG where [time] between @0 and @1 order by [time]", StartTime.ToString("yyyy-MM-dd HH:mm:ss"), EndTime.ToString("yyyy-MM-dd HH:mm:ss"));

        var data = Log.GetAll(sql);

        ds.Options.Title = $"常规遥测包1（快帧）曲线图";
        ds.Options.X.Title = "采集时间区间";
        ds.Options.Y.Title = $"{Entity.CSDH}";
        ds.Options.ShowXScales = true;
        ds.Options.ShowYScales = true;
        ds.Labels = data.Select(i => i.Time.ToString("yyyy-MM-dd HH:mm:ss"));
        var lname = $"{Entity.CSDH}DEC";
        if (lname == "APID_0001DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"D4_9 阴极加热电流",

                Data = data.Select(i => (object)i.D4_9DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
            ds.Data.Add(new ChartDataset()
            {
                Label = $"D4_12 触持输出电流",

                Data = data.Select(i => (object)i.D4_12DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
            ds.Data.Add(new ChartDataset()
            {
                Label = $"D4_7 阳极电源输出电流",

                Data = data.Select(i => (object)i.D4_7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
            ds.Data.Add(new ChartDataset()
            {
                Label = $"D4_14 阳极励磁电流",

                Data = data.Select(i => (object)i.D4_14DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }

        else if (lname == "D1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_8DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_8DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_9DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_9DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_10DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_10DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_11DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_11DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_12DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_12DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_13DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_13DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_14DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_14DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_15DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_15DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_16DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_16DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_17DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_17DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_18DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_18DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_19DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_19DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_20_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_20_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_20_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_20_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_20_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_20_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_20_b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_20_b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_20_b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_20_b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_20_b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_20_b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_20_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_20_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_20_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_20_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_21_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_21_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_21_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_21_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_21_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_21_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_21_b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_21_b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_21_b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_21_b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_21_b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_21_b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_21_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_21_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_21_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_21_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_22DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_22DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_23_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_23_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_23_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_23_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_23_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_23_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_23_b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_23_b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_23_b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_23_b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_23_b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_23_b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_23_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_23_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_23_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_23_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_24_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_24_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_24_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_24_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_24_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_24_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_24_b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_24_b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_24_b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_24_b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_24_b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_24_b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_24_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_24_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_24_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_24_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_25_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_25_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_25_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_25_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_25_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_25_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_25_b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_25_b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_25_b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_25_b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_25_b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_25_b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_25_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_25_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_25_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_25_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_26_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_26_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_26_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_26_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_26_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_26_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_26_b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_26_b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_26_b3b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_26_b3b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_26_b2b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_26_b2b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_27_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_27_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_27_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_27_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_27_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_27_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_27_b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_27_b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_27_b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_27_b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_27_b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_27_b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_27_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_27_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_27_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_27_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_28_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_28_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_28_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_28_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_28_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_28_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_28_b4b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_28_b4b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_28_b2b1b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_28_b2b1b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_29DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_29DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_30DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_30DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.D5DEC),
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
