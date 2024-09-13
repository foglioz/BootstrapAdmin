// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Pages;
using BootstrapClient.Web.Shared.Services;
using PetaPoco;
using System.Text;

namespace BootstrapClient.Web.Shared.Components;

/// <summary>
/// 
/// </summary>
public partial class DhTable : IDisposable
{
    [Inject]
    [NotNull]
    private ToastService? ToastService { get; set; }

    [Inject]
    [NotNull]
    private IIgnition2Service? Ignition2Service { get; set; }

    [Inject]
    [NotNull]
    private IIgnition3Service? Ignition3Service { get; set; }

    [Inject]
    [NotNull]
    private ISampleTcpClientService2? SampleTcpClientService { get; set; }

    [Inject, NotNull]
    private IDhsylog2? DhsyLog2 { get; set; }

    [Inject]
    [NotNull]
    private IDhlc2? Dhlc2Service { get; set; }

    private Dhll1Chart _dhll1Chart1 = default!;

    private List<SelectedItem> _fireModes = new List<SelectedItem>
    {
        new("0", "倒计时"),
        new("1", "不倒计时")
    };

    private List<SelectedItem> _fireTimes = new List<SelectedItem>
    {
        new("200", "测试实验低延时200ms"),
        new("500", "测试实验低延时500ms"),
        new("1000", "寿命实验高延时1S"),
        new("2000", "寿命实验高延时2S"),
        new("3000", "寿命实验高延时3S"),
        new("5000", "寿命实验高延时5S"),
        new("10000", "寿命实验高延时10S")
    };

    private int _fireTime = 3000;
    private string _fireMode = "0";

    private async Task TestAlertAsync(IEnumerable<Dhlc2Entity> items)
    {
        await ToastService.Show(new ToastOption()
        {
            Title = "异常报警",
            IsAutoHide = false,
            Category = ToastCategory.Error,
            PreventDuplicates = true,
            ChildContent = BootstrapDynamicComponent.CreateComponent<Audio>().Render()
        });
    }


    private Task<QueryData<Dhlc2Entity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("select A.ID,A.DYBH,B.DYMC,A.ZLMC,A.LCPX,A.DYZL,A.DYCS,A.DYYS,A.PDTJ1,A.CLLX,A.YXX,A.StartTime,A.EndTime from Dhlc2 A  LEFT   join DHDYPZ2 B on A.DYBH=B.DYBH  where yxx = 1 order by lcpx");
        var items = Dhlc2Service.GetAll(sql);

        var ret = new QueryData<Dhlc2Entity>()
        {
            Items = items,
            IsAdvanceSearch = true
        };
        return Task.FromResult(ret);
    }

    private CountDown _countDown = default!;

    private bool _fire;
    private CancellationTokenSource? _cancellationRunTokenSource;
    private Task RunAsync(IEnumerable<Dhlc2Entity> entity)
    {
        _fire = true;
        _ = Task.Run(async () =>
        {
            if (_fireMode == "0")
            {
                // 倒计时
                try
                {
                    await _countDown.StartAsync();
                }
                catch
                {
                    _fire = false;
                    await InvokeAsync(StateHasChanged);
                    return;
                }
            }
            await ImplRunAsync();
        });
        StateHasChanged();
        return Task.CompletedTask;
    }

    private bool _dyLog = false;
    private async Task ImplRunAsync()
    {
        await ToastService.Information("点火测试", $"开始进行点火测试");

        try
        {
            _cancellationRunTokenSource ??= new();
            SampleTcpClientService.StartLog();
            _dhll1Chart1.Start();
            Dhlc2Service.ResetTime();
            Ignition2Service.ReceiveInterval = _fireTime;
            Ignition3Service.ReceiveInterval = _fireTime;
            SampleTcpClientService.ReceiveInterval = _fireTime;
            var sql = new Sql("select A.ID,A.DYBH,B.DYMC,A.ZLMC,A.LCPX,A.DYZL,A.DYCS,A.DYYS,A.PDTJ1,A.CLLX,A.YXX from Dhlc2 A  LEFT   join DHDYPZ2 B on A.DYBH=B.DYBH  where yxx = 1 order by lcpx");
            var items = Dhlc2Service.GetAll(sql);
            _dyLog = true;
            foreach (var item in items)
            {
                var data = string.IsNullOrEmpty(item.DYCS) ? $"{item.DYZL}\r" : $"{item.DYZL} {item.DYCS}\r";
                if (item.DYBH == "001")
                {
                    await Ignition2Service.SendAsync(Encoding.ASCII.GetBytes(data));
                }
                else if (item.DYBH == "002")
                {
                    await Ignition3Service.SendAsync(Encoding.ASCII.GetBytes(data));
                }

                // 更新开始时间
                Dhlc2Service.UpdateItemStartTime(item.ID);
                await Task.Delay(item.DYYS, _cancellationRunTokenSource.Token);
                Dhlc2Service.UpdateItemEndTime(item.ID);
            }
            _dyLog = false;
            SampleTcpClientService.StopLog();
            await Task.Delay(1000, _cancellationRunTokenSource.Token);
            _dhll1Chart1.Stop();
        }
        catch
        {

        }
        _fire = false;
        await InvokeAsync(StateHasChanged);
    }

    private async Task StopAsync(IEnumerable<Dhlc2Entity> entity)
    {
        await ToastService.Information("点火测试", "系统急停，关闭所有电源");

        await Ignition2Service.StopAsync();
        await Ignition3Service.StopAsync();
        _dhll1Chart1.Stop();
        _countDown.Stop();
        SampleTcpClientService.StopLog();
        _cancellationRunTokenSource?.Cancel();
        _cancellationRunTokenSource?.Dispose();
        _cancellationRunTokenSource = null;
    }

    private bool GetDisalbedState() => !Ignition2Service.IsConnected || !Ignition3Service.IsConnected || !SampleTcpClientService.IsRunning || _fire;

    private bool GetStopDisalbedState() => !_fire;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="firstRender"></param>
    protected override void OnAfterRender(bool firstRender)
    {
        base.OnAfterRender(firstRender);

        if (firstRender)
        {
            Task.Run(Loop);

            Task.Run(LogObserver);
        }
    }

    private async Task LogObserver()
    {
        _cancellationTokenSourceDyLog ??= new();
        while (_cancellationTokenSourceDyLog is { IsCancellationRequested: false })
        {
            try
            {
                if (_dyLog)
                {
                    // 开始记录日志

                    var log = new Dhsylog2Entity()
                    {
                        //YID = _entity.ID,//档案选定值同步
                        //SYBH = item.DYBH,
                        ////LJCS = _entity.SYLJCS,
                        //LCPX = item.LCPX,
                        //DQZXDYBH = item.DYBH,
                        //DQZXDYMC = item.DYMC,
                        ////BCLJCS = index,
                        //ZLMC = item.ZLMC,
                        //DYCS = item.DYCS,
                        //PDTJ1 = item.PDTJ1,
                        DYBH001 = $"001",
                        DYMC001 = $"阳极电源",
                        DYSSDY001 = Ignition2Service.Vol1,
                        DYSSDL001 = Ignition2Service.Value1,
                        DYBH002 = $"002",
                        DYMC002 = $"励磁电源",
                        DYSSDY002 = Ignition3Service.Vol1,
                        DYSSDL002 = Ignition3Service.Value1,
                        //LLZ1 = SampleTcpClientService.Value1,
                        //LLQTLX1 = SampleTcpClientService.Name,
                        TIME = DateTime.Now
                    };
                    DhsyLog2.Save(log);
                }
                await Task.Delay(1000, _cancellationTokenSourceDyLog.Token);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {

            }
        }
    }

    private async Task Loop()
    {
        while (true)
        {
            await Task.Delay(1200);
            await InvokeAsync(StateHasChanged);
        }
    }

    private CancellationTokenSource? _cancellationTokenSourceDyLog;

    private void Dispose(bool dispsoing)
    {
        if (dispsoing)
        {
            if (_cancellationTokenSourceDyLog != null)
            {
                _cancellationTokenSourceDyLog.Cancel();
                _cancellationTokenSourceDyLog.Dispose();
                _cancellationTokenSourceDyLog = null;
            }
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
