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
    [Inject, NotNull]
    private IDhlllog2? Log { get; set; }

    private Chart _chart1 = default!;

    private CancellationTokenSource? _cancellationTokenSource;

    /// <summary>
    /// 
    /// </summary>
    public void Start()
    {
        Task.Run(async () =>
        {
            _cancellationTokenSource ??= new();
            while (_cancellationTokenSource is { IsCancellationRequested: false })
            {
                await _chart1.Update(ChartAction.Reload);

                try
                {
                    await Task.Delay(500, _cancellationTokenSource.Token);
                }
                catch (OperationCanceledException) { }
            }
        });
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task Stop()
    {
        await Task.Delay(1000);
        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource?.Dispose();
        _cancellationTokenSource = null;
    }

    //曲线表
    private Task<ChartDataSource> OnInit1()
    {
        var ds = new ChartDataSource();
        var sql = new Sql("select llz, qtz, [time] from DHLLLOG2 order by [time]");
        var data = Log.GetAll(sql);

        ds.Options.Title = "流量计数据-曲线图";
        ds.Options.X.Title = "采集时间区间";
        ds.Options.Y.Title = "流量值";
        ds.Options.ShowXScales = true;
        ds.Options.ShowYScales = true;
        ds.Labels = data.Select(i => i.Time.ToString("mm:ss:fff"));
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
            Data = data.Select(i => ParseValue(i.llz)),
            PointRadius = 1,
            BorderWidth = 1,
            ShowPointStyle = false
        });
        return Task.FromResult(ds);
    }

    private static object ParseValue(string? value)
    {
        var ret = 0f;
        if (float.TryParse(value, out var v))
        {
            ret = v;
        }
        return (object)ret;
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
