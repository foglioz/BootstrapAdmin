// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;
using BootstrapClient.Web.Shared.Utils;
using System.Collections.Concurrent;
using PetaPoco;
using RJCP.IO.Ports;
using BootstrapClient.Web.Shared.Extensions;
using BootstrapBlazor.Components;
using BootstrapClient.Web.Shared.Components;

namespace BootstrapClient.Web.Shared.Pages;

/// <summary>
/// 
/// </summary>
public partial class Dhlc2
{
    [Inject]
    [NotNull]
    private IIgnition2Service? Ignition2Service { get; set; }

    [Inject]
    [NotNull]
    private IDhlc2? Dhlc2Service { get; set; }

    [Inject]
    [NotNull]
    private ToastService? ToastService { get; set; }

    [Inject]
    [NotNull]
    private DialogService? DialogService { get; set; }
    [NotNull]
    private List<Dhdypz1Entity>? Itemsa { get; set; }

    [Inject]
    [NotNull]
    private DownloadService? DownloadService { get; set; }

    [Inject]
    [NotNull]
    private ITableExport? ExcelExport { get; set; }

    [NotNull]
    private ITableSearchModel CustomerSearchModel { get; set; } = new Dhlc2SearchModel();

    private IEnumerable<Dhlc2Entity>? Data { get; set; }

    [NotNull]
    private Table<Dhlc2Entity>? TableDhlc2 { get; set; }

    private int SelectedBdItem { get; set; }

    private List<SelectedItem> DhsydaItems { get; set; } = new();

    [Inject]
    [NotNull]
    private IDhsyda2? Dhsyda2Service { get; set; }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        DhsydaItems.AddRange(Dhsyda2Service.GetAll().Where(i => i.YXX).Select(i => new SelectedItem(i.ID.ToString(), $"{i.SYBH}（{i.SYTLQXH}-{i.SYFZR}-{i.SYMS} 预计：{i.DHYJCS} 次 每次间隔：{i.MCDHJG} ms 累计第 {i.SYLJCS} 次）")));
    }


    private async Task ConnectAsync(IEnumerable<Dhlc2Entity> items)
    {
        await Ignition2Service.ConnectAsync();

        var result = Ignition2Service.IsConnected ? "成功" : "失败";
        await ToastService.Information("连接电源", $"连接电源{result}");
    }




    //private async Task ConnectAsync(IEnumerable<Dhlc2Entity> items)
    //{
    //    await Ignition2Service.ConnectAsync();

    //    var result = Ignition2Service.IsConnected ? "成功" : "失败";
    //    await ToastService.Information("连接流量计", $"连接流量计{result}");
    //}



    private async Task DisconnectAsync(IEnumerable<Dhlc2Entity> items)
    {
        await Ignition2Service.DisconnectAsync();
        await ToastService.Information("断开电源", $"已成功断开所有电源");
    }

    private async Task RunAsync(IEnumerable<Dhlc2Entity> items)
    {
        await ToastService.Information("点火测试", $"开始进行点火测试");
        await DialogService.ShowIgnition2Dialog();

        var item = Dhsyda2Service.GetAll().Find(i => i.ID == SelectedBdItem);
        if (item != null)
        {
            await Ignition2Service.RunAsync(item);
        }
    }

    private Color GetColor(string number) => Ignition2Service.GetStatus(number) ? Color.Success : Color.None;

    private async Task LogAsync(IEnumerable<Dhlc2Entity> items)
    {
        await ToastService.Information("点火进度", $"进行点火测试……");
        await DialogService.ShowIgnition2Dialog();
        
    }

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

    private async Task StopAsync(IEnumerable<Dhlc2Entity> items)
    {
        await Ignition2Service.StopAsync();
        await ToastService.Information("急停操作", $"已关闭所有电源");
    }

    private Task<bool> OnSaveAsync(Dhlc2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Dhlc2Service.SaveAsync(itema);
        return Task.FromResult(ret);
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
            Task.Run(Loop);
        }
    }

    private async Task Loop()
    {
        while (true)
        {
            await Task.Delay(1000);
            await InvokeAsync(StateHasChanged);
        }
    }

    private Task<QueryData<Dhlc2Entity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("select A.ID,A.DYBH,B.DYMC,A.ZLMC,A.LCPX,A.DYZL,A.DYCS,A.DYYS,A.PDTJ1,A.CLLX,A.YXX from Dhlc2 A  LEFT   join DHDYPZ2 B on A.DYBH=B.DYBH");
        foreach (var searchs in options.CustomerSearches)
        {
            var f = searchs.GetFilterConditions();
            if (f.FilterAction == FilterAction.GreaterThanOrEqual)
            {
                sql.Where($"{f.FieldKey} >= @0", f.FieldValue);
            }
            else if (f.FilterAction == FilterAction.LessThanOrEqual)
            {
                sql.Where($"{f.FieldKey} <= @0", f.FieldValue);
            }
            else if (f.FilterAction == FilterAction.Contains)
            {
                sql.Where($"{f.FieldKey} like @0", $"%{f.FieldValue}%");
            }
            else
            {
                sql.Where($"{f.FieldKey} = @0", f.FieldValue);
            }
        }
        if (!string.IsNullOrEmpty(options.SortName))
        {
            sql.OrderBy($"{options.SortName} {options.SortOrder}");
        }
        var items = Dhlc2Service.GetAll(sql);

        // 保存数据用于下载
        Data = items;

        var ret = new QueryData<Dhlc2Entity>()
        {
            Items = items,
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }


    private async Task ExportExcelAsync(ITableExportContext<Dhlc2Entity> context)
    {
        var sql = new Sql(" select A.ID,A.DYBH,B.DYMC,A.ZLMC,A.LCPX,A.DYZL,A.DYCS,A.DYYS,A.PDTJ1,A.CLLX,A.YXX from Dhlc2 A  LEFT   join DHDYPZ2 B on A.DYBH=B.DYBH ");

        var options = context.BuildQueryPageOptions();
        foreach (var searchs in options.CustomerSearches)
        {
            var filter = searchs.GetFilterConditions();
            if (filter.Filters != null)
            {
                foreach (var f in filter.Filters)
                {
                    if (f.FilterAction == FilterAction.GreaterThanOrEqual)
                    {
                        sql.Where($"{f.FieldKey} >= @0", f.FieldValue);
                    }
                    else if (f.FilterAction == FilterAction.Contains)
                    {
                        sql.Where($"{f.FieldKey} like @0", $"%{f.FieldValue}%");
                    }
                    else if (f.FilterAction == FilterAction.LessThanOrEqual)
                    {
                        sql.Where($"{f.FieldKey} <= @0", f.FieldValue);
                    }
                    else
                    {
                        sql.Where($"{f.FieldKey} = @0", f.FieldValue);
                    }
                }
            }
        }

        var data = Dhlc2Service.GetAll();
        if (data != null)
        {
            var exportTitle = "导出 Excel 操作";
            var option = new ToastOption
            {
                Title = exportTitle,
                Category = ToastCategory.Information,
                Content = "正在导出 Excel 请稍等"
            };
            await ToastService.Show(option);

            var ret = await ExcelExport.ExportAsync(data, TableDhlc2.Columns, $"Dhlc2-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

            option = new ToastOption
            {
                Title = exportTitle,
                Category = ret ? ToastCategory.Success : ToastCategory.Error,
                Content = ret ? "文件下载成功" : "文件下载失败"
            };
            await ToastService.Show(option);
        }
        else
        {
            await ToastService.Information("文件下载", "请先查询数据");
        }
    }

    private string FileName => $"Dhlc2-{DateTime.Now:yyyyMMddHHmmss}.xlsx";

    private Task<bool> OnDeleteAsync(IEnumerable<Dhlc2Entity> items)
    {
        var ret = Dhlc2Service.DeleteAsync(items);
        return Task.FromResult(ret);
    }


}
