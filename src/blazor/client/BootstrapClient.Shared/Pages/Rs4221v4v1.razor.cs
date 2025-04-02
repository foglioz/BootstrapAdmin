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
public partial class Rs4221v4v1 : IDisposable
{
    private Chart _chart1 = default!;

    private CancellationTokenSource? _cancellationTokenSource;

    [Inject, NotNull]
    private IRs422log1v4? Log { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [Parameter, NotNull]
    public Rs4221v4Entity? Entity { get; set; }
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
        var sql = new Sql("select * from RS422APIDQ4LOG where [time] between @0 and @1 order by [time]", StartTime.ToString("yyyy-MM-dd HH:mm:ss"), EndTime.ToString("yyyy-MM-dd HH:mm:ss"));

        var data = Log.GetAll(sql);

        ds.Options.Title = $"常规遥测包1（快帧）曲线图";
        ds.Options.X.Title = "采集时间区间";
        ds.Options.Y.Title = $"{Entity.CSDH}";
        ds.Options.ShowXScales = true;
        ds.Options.ShowYScales = true;
        ds.Labels = data.Select(i => i.Time.ToString("yyyy-MM-dd HH:mm:ss"));
        var lname = $"{Entity.CSDH}DEC";
        if (lname == "APID_00C0DEC")
        {

            ds.Data.Add(new ChartDataset()
            {
                Label = $"TMT013 阴极加热电流",

                Data = data.Select(i => (object)i.TMT013DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
            ds.Data.Add(new ChartDataset()
            {
                Label = $"TMT011 触持输出电流",

                Data = data.Select(i => (object)i.TMT011DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
            ds.Data.Add(new ChartDataset()
            {
                Label = $"TMT008 阳极电源输出电流",

                Data = data.Select(i => (object)i.TMT008DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
            ds.Data.Add(new ChartDataset()
            {
                Label = $"TMT015 阳极励磁电流",

                Data = data.Select(i => (object)i.TMT015DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }



        else if (lname == "APID_00C0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.APID_00C0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }

        else if (lname == "TB001DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH} &{Entity.CSMC}",

                Data = data.Select(i => (object)i.TB001DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TB002DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TB002DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TB003DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TB003DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TB004DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TB004DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TB005DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TB005DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TB006DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TB006DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TB007DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TB007DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TB008DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TB008DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT001DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT001DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT002DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT002DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT003DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT003DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT004DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT004DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT005DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT005DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT006DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT006DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT007DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT007DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT008DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT008DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT009DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT009DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT010DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT010DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT011DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT011DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT012DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT012DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT013DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT013DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT014DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT014DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT015DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT015DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT016DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT016DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT017DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT017DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT018DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT018DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT019DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT019DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT020DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT020DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT021_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT021_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT021_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT021_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT021_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT021_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT021_b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT021_b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT021_b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT021_b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT021_b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT021_b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT021_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT021_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT021_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT021_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT022_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT022_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT022_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT022_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT022_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT022_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT022_b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT022_b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT022_b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT022_b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT022_b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT022_b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT022_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT022_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT022_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT022_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT023_b7b6b5b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT023_b7b6b5b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT023_b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT023_b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT023_b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT023_b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT023_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT023_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT023_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT023_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT024DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT024DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT025DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT025DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT026_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT026_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT026_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT026_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT026_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT026_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT026_b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT026_b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT026_b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT026_b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT026_b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT026_b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT026_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT026_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT026_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT026_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT027_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT027_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT027_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT027_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT027_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT027_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT027_b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT027_b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT027_b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT027_b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT027_b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT027_b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT027_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT027_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT027_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT027_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT028_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT028_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT028_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT028_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT028_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT028_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT028_b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT028_b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT028_b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT028_b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT028_b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT028_b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT028_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT028_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT028_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT028_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT029_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT029_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT029_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT029_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT029_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT029_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT029_b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT029_b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT029_b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT029_b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT029_b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT029_b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT029_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT029_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT029_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT029_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT030_b7b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT030_b7b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT030_b5b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT030_b5b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT030_b3b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT030_b3b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT030_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT030_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT030_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT030_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT031DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT031DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT032DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT032DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT033_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT033_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT033_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT033_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT033_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT033_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT033_b4b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT033_b4b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT033_b2b1b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT033_b2b1b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT034_b7DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT034_b7DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT034_b6DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT034_b6DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT034_b5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT034_b5DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT034_b4DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT034_b4DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT034_b3DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT034_b3DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT034_b2DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT034_b2DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT034_b1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT034_b1DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT034_b0DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT034_b0DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "TMT10000DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.TMT10000DEC),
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
