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
public partial class PIDChart2 : IDisposable
{
    [Inject]
    [NotNull]
    private IBdlllog1? Bdlllog1Service { get; set; }

   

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
        var sql = new Sql("SELECT max(Id) as ID ,max(LLJZ) as LLJZ , max(TIME) as TIME from Bdlllog1 where TIME > DateAdd(minute, -1, getdate()) group by format(TIME, 'yyyyMMddHHmmss')");
        var data = Bdlllog1Service.GetAll(sql);

        ds.Options.Title = "流量计表1 曲线图";
        ds.Options.X.Title = "采集时间区间";
        ds.Options.Y.Title = "流量（mg/s）";
        ds.Options.ShowXScales = true;
        ds.Options.ShowYScales = true;
        ds.Labels = data.Select(i => i.TIME.ToString("mm:ss"));
        ds.Options.Colors = new Dictionary<string, string>
        {          
            
            { "red1", "rgb(217, 33, 78)" }
            
        };

        
        ds.Data.Add(new ChartDataset()
        {
            Label = "实时采集流量值",
            Data = data.Select(i => (object)i.LLJZ),
            PointRadius = 1,
            BorderWidth = 1,
            ShowPointStyle = false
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
