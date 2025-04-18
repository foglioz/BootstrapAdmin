// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Messages;
using PetaPoco;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Reflection.Emit;

namespace BootstrapClient.Web.Shared.Pages;

/// <summary>
/// 
/// </summary>
public partial class Rs4221v3v1 : IDisposable
{
    private Chart _chart1 = default!;

    private CancellationTokenSource? _cancellationTokenSource;

    [Inject, NotNull]
    private IRs422log1v3? Log { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [Parameter, NotNull]
    public Rs4221v3Entity? Entity { get; set; }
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
        var sql = new Sql("select * from RS422APIDQ3LOG where [time] between @0 and @1 order by [time]", StartTime.ToString("yyyy-MM-dd HH:mm:ss"), EndTime.ToString("yyyy-MM-dd HH:mm:ss"));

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
                Label = $"TMHEDTT1011 阴极加热电流",

                Data = data.Select(i => (object)i.TMHEDTT1011),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
            ds.Data.Add(new ChartDataset()
            {
                Label = $"TMHEDTT1013 触持输出电流",

                Data = data.Select(i => (object)i.TMHEDTT1013),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
            ds.Data.Add(new ChartDataset()
            {
                Label = $"TMHEDTT1009 阳极电源输出电流",

                Data = data.Select(i => (object)i.TMHEDTT1009),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
            ds.Data.Add(new ChartDataset()
            {
                Label = $"TMHEDTT1015 阳极励磁电流",

                Data = data.Select(i => (object)i.TMHEDTT1015),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }



       
    
else if (lname =="TB001DEC")
        {
            ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH}&{ Entity.CSMC}",

                Data = data.Select(i => (object)i.TB001DEC),
                PointRadius = 1,
                BorderWidth = 1,
                ShowPointStyle = false
            });
        }
else if (lname =="TB002DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TB002DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TB003DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TB003DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TB004DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TB004DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TB005DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TB005DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TB006DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TB006DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TB007DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TB007DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TB008DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TB008DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1001DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1001DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1002DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1002DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1003DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1003DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1004DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1004DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1005DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1005DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1006DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1006DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1007DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1007DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1008DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1008DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1009DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1009DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1010DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1010DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1011DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1011DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1012DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1012DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1013DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1013DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1014DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1014DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1015DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1015DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1016DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1016DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1017DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1017DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1018DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1018DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1019DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1019DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1020DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1020DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1021DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1021DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1022DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1022DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1023DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1023DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1024DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1024DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1025DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1025DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1026DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1026DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1027DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1027DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1028DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1028DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1029DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1029DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1030DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1030DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1031DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1031DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1032DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1032DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1033DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1033DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1034DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1034DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1035DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1035DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1036DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1036DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1037DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1037DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1038DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1038DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1039DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1039DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1040DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1040DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1041DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1041DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1042DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1042DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1043DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1043DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1044DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1044DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1045DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1045DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1046DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1046DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1047DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1047DEC),
        PointRadius = 1,
        BorderWidth = 1,
        ShowPointStyle = false
    });
}
else if (lname =="TMHEDTT1048DEC")
        {
    ds.Data.Add(new ChartDataset()
    {
        Label = $"{ Entity.CSDH }&{ Entity.CSMC }",

        Data = data.Select(i => (object)i.TMHEDTT1048DEC),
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
