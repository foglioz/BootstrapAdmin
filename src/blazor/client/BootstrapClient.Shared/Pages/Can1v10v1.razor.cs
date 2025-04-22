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
public partial class Can1v10v1 : IDisposable
{
    private Chart _chart1 = default!;

    private CancellationTokenSource? _cancellationTokenSource;

    [Inject, NotNull]
    private ICanlog1v10v1? Log { get; set; }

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

    /// <summary>
    /// 
    /// </summary>
    [Parameter, NotNull]
    public Can1v10Entity? Entity { get; set; }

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
        var sql = new Sql("select * from CANAPIDQ10LOG where [time] between @0 and @1 order by [time]", StartTime.ToString("yyyy-MM-dd HH:mm:ss"), EndTime.ToString("yyyy-MM-dd HH:mm:ss"));

        var data = Log.GetAll(sql);

        ds.Options.Title = $"常规遥测包1（快帧）曲线图";
        ds.Options.X.Title = "采集时间区间";
        ds.Options.Y.Title = $"{Entity.CSDH}";
        ds.Options.ShowXScales = true;
        ds.Options.ShowYScales = true;
        ds.Labels = data.Select(i => i.Time.ToString("yyyy-MM-dd HH:mm:ss"));
        var lname = $"{Entity.CSDH}DEC";
        if (lname == "APID_00FFDEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"W7W8 阴极加热电流",

                Data = data.Select(i => (object)i.W7W8DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
            ds.Data.Add(new ChartDataset()
            {
                Label = $"W11W12 触持输出电流",

                Data = data.Select(i => (object)i.W11W12DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
            ds.Data.Add(new ChartDataset()
            {
                Label = $"W15W16 阳极电源输出电流",

                Data = data.Select(i => (object)i.W15W16DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
            ds.Data.Add(new ChartDataset()
            {
                Label = $"W50W51 阳极励磁电流",

                Data = data.Select(i => (object)i.W50W51DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "DhDlDEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.DhDlDEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W2_b7654DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W2_b7654DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W2_b3210DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W2_b3210DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W5W6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W5W6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W7W8DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W7W8DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W9W10DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W9W10DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W11W12DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W11W12DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W13W14DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W13W14DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W15W16DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W15W16DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W17W18DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W17W18DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W19W20DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W19W20DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W21DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W21DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W22DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W22DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W23DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W23DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W24DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W24DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W25DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W25DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W26DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W26DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W27_b7654DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W27_b7654DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W27_b3210DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W27_b3210DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W28_b7654DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W28_b7654DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W28_b3210DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W28_b3210DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W29_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W29_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W29_b6543DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W29_b6543DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W29_b210DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W29_b210DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W30DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W30DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W31_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W31_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W31_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W31_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W31_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W31_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W31_b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W31_b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W31_b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W31_b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W31_b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W31_b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W31_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W31_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W31_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W31_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W32_b76DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W32_b76DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W32_b54DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W32_b54DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W32_b32DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W32_b32DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W32_b10DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W32_b10DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W33W34W35DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W33W34W35DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W36DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W36DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W37_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W37_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W37_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W37_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W37_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W37_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W37_b43DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W37_b43DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W37_b210DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W37_b210DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W38_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W38_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W38_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W38_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W38_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W38_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W38_b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W38_b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W38_b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W38_b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W38_b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W38_b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W38_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W38_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W38_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W38_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W39_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W39_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W39_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W39_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W39_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W39_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W39_b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W39_b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W39_b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W39_b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W39_b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W39_b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W39_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W39_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W39_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W39_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W40_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W40_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W40_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W40_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W40_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W40_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W40_b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W40_b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W40_b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W40_b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W40_b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W40_b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W40_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W40_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W40_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W40_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W41_b76DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W41_b76DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W41_b54DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W41_b54DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W41_b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W41_b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W41_b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W41_b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W41_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W41_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W41_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W41_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W42_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W42_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W42_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W42_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W42_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W42_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W42_b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W42_b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W42_b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W42_b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W42_b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W42_b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W42_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W42_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W42_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W42_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W43_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W43_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W43_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W43_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W43_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W43_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W43_b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W43_b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W43_b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W43_b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W43_b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W43_b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W43_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W43_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W43_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W43_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W44W45DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W44W45DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W46W47DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W46W47DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W48W49DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W48W49DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W50W51DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W50W51DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W52W53DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W52W53DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W54W55DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W54W55DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W56W57DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W56W57DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W58DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W58DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W59_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W59_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W59_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W59_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W59_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W59_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W59_b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W59_b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W59_b3210DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W59_b3210DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "W60DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.W60DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "SUMDEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.SUMDEC),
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
