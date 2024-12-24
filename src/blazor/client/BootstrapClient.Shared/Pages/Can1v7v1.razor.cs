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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.APID_0001DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }

        else if (lname == "D1DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_19DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_20DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_20DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_21DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_21DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_22DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_22DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_23DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_23DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_24DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_24DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_25DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_25DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_26DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_26DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_27DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_27DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_28DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_28DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_29DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_30DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_31DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_31DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_32DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_32DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_33DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_33DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_34DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_34DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_35DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_35DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_36DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_36DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_37DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_37DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_38DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_38DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_39DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_39DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_40DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_40DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_41DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_41DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_42DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_42DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_43DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_43DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_44DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_44DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_45DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_45DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_46DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_46DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_47DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_47DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_48DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_48DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_49DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_49DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_50DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_50DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_51DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_51DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_52DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_52DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_53DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_53DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_54DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_54DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_55DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_55DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_56DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_56DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_57DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_57DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_58DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_58DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_59DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_59DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_60DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_60DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_61DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_61DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_62DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_62DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_63DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_63DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_64DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_64DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_65DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_65DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_66DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_66DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_67DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_67DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_68DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_68DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_69DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_69DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_70DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_70DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_71DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_71DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_72DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_72DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D4_73DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

                Data = data.Select(i => (object)i.D4_73DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
        else if (lname == "D5DEC")
        {
            ds.Data.Add(new ChartDataset()
            {
                Label = $"{Entity.CSDH}&{Entity.CSMC}",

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
