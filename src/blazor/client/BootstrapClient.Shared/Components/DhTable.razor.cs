// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;
using PetaPoco;
using System.Text;

namespace BootstrapClient.Web.Shared.Components;

/// <summary>
/// 
/// </summary>
public partial class DhTable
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

    [Inject]
    [NotNull]
    private IDhlc2? Dhlc2Service { get; set; }

    private Dhll1Chart _dhll1Chart1 = default!;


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

    private bool _fire;

    private async Task RunAsync(IEnumerable<Dhlc2Entity> entity)
    {
        _fire = true;
        await ToastService.Information("点火测试", $"开始进行点火测试");

        _ = Task.Run(async () =>
        {
            SampleTcpClientService.StartLog();
            _dhll1Chart1.Start();
            Dhlc2Service.ResetTime();
            var sql = new Sql("select A.ID,A.DYBH,B.DYMC,A.ZLMC,A.LCPX,A.DYZL,A.DYCS,A.DYYS,A.PDTJ1,A.CLLX,A.YXX from Dhlc2 A  LEFT   join DHDYPZ2 B on A.DYBH=B.DYBH  where yxx = 1 order by lcpx");
            var items = Dhlc2Service.GetAll(sql);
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
                await Task.Delay(item.DYYS);
                Dhlc2Service.UpdateItemEndTime(item.ID);
            }
            SampleTcpClientService.StopLog();
            await _dhll1Chart1.Stop();
            _fire = false;
            await InvokeAsync(StateHasChanged);
        });
    }

    private bool GetDisalbedState() => !Ignition2Service.IsConnected || !Ignition3Service.IsConnected || !SampleTcpClientService.IsRunning || _fire;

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
        }
    }

    private async Task Loop()
    {
        while (true)
        {
            await Task.Delay(500);
            await InvokeAsync(StateHasChanged);
        }
    }
}
