// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Pages;
using BootstrapClient.Web.Shared.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using MiniExcelLibs;
using System.Data;
using System.Data.SqlClient;

namespace BootstrapClient.Web.Shared.Components;

/// <summary>
/// 
/// </summary>
public partial class PIDComponent : IDisposable
{
    [Inject]
    [NotNull]
    private IPIDService? PIDService { get; set; }

    [Inject]
    [NotNull]
    private IBdda1? Bdda1Service { get; set; }

    [Inject]
    [NotNull]
    private IBdcgq1? Bdcgq1Service { get; set; }
    [Inject]
    [NotNull]
    private IBdms? BdmsService { get; set; }

    [Inject]
    [NotNull]
    private IPidcjlog1? Pidcjlog1Service { get; set; }

    [Inject]
    [NotNull]
    private ITableExport? ExcelExport { get; set; }
    [Inject]
    [NotNull]
    private Microsoft.Extensions.Configuration.IConfiguration? Configuration { get; set; }

    [Inject]
    [NotNull]
    private ICkbd1? Ckbd1Service { get; set; }

    [Inject]
    [NotNull]
    private ToastService? ToastService { get; set; }

    [Inject]
    [NotNull]
    private IWebHostEnvironment? WebHost { get; set; }


    [Inject, NotNull]
    private WinBoxService? WinBoxService { get; set; }



    private Task OnClickPIDConnectButton() => PIDService.ConnectAsync("192.168.117.55", 20005);

    private void OnClickPIDDisconnectButton() => PIDService.Disconnect();

    private Task OnClickOpenPIDButton() => PIDService.Open();

    private Task OnClickClosePIDButton() => PIDService.Close();

    private string _presetValueCurrent = "";
    private string _presetValueVoltage = "";

    private List<SelectedItem> _bddaItems = [];

    private List<SelectedItem> _bdcgqItems = [];
    private List<SelectedItem> _bdmsItems = [];

    private Table<Ckbd1Entity> _tableCkbd1 = default!;

    private bool _autoRefreshProgress = false;

    private CancellationTokenSource _cancellationTokenSource = new();

    private string SelectedBdItem = "";

    [NotNull]
    private string? SelectedCgq { get; set; }

    private int SelectedMsItem { get; set; }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        _bddaItems.AddRange(Bdda1Service.GetAll().Where(i => i.SYYXX).Select(i => new SelectedItem($"{i.CPDH}-{i.CPBM}", $"{i.CPMC}（{i.CPDH}-{i.CPBM}）")));
        _bdcgqItems.AddRange(Bdcgq1Service.GetAll().Select(i => new SelectedItem(i.CGQMC.ToString(), $"{i.CGQMC}")));
        _bdmsItems.AddRange(BdmsService.GetAll().Select(i => new SelectedItem(i.ID.ToString(), $"{i.MSMC}-{i.TarPreComKpa}")));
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
                while (!_cancellationTokenSource.IsCancellationRequested)
                {
                    await Task.Delay(1000);
                    if (PIDService.IsOpen is true)
                    {
                        await InvokeAsync(StateHasChanged);
                    }
                }
            });
        }
    }

    /// <summary>
    /// 设置电流
    /// </summary>
    /// <returns></returns>
    private Task OnSetCurrent() => PIDService.SetCurrent(_presetValueCurrent);

    /// <summary>
    /// 
    /// </summary>
    [Parameter]
    public Func<string, Task>? OnChanged { get; set; }

    /// <summary>
    /// 设置电流 手动设
    /// </summary>
    /// <returns></returns>
    private Task OnSetCurrentM() => PIDService.SetCurrentM(_presetValueCurrent);

    private async Task OnSelectedItemChanged(SelectedItem entity)
    {
        SelectedBdItem = entity.Value;
        await _tableCkbd1.QueryAsync();

        if (OnChanged != null)
        {
            await OnChanged(SelectedBdItem);
        }
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="val"></param>
    public void UpdateDA(string val)
    {
        SelectedBdItem = val;
        StateHasChanged();
    }

    /// <summary>
    /// 设置电压
    /// </summary>
    /// <returns></returns>
    private Task OnSetVol() => PIDService.SetVol(_presetValueVoltage);

    private double GetProgress(Ckbd1Entity item)
    {
        var ret = 0d;
        if (item.StableTime.HasValue && PIDService.IsRunning)
        {
            var ts = (item.EndTime ?? DateTime.Now) - item.StableTime.Value;
            double ret1 = ts.TotalMinutes * 100 / item.StaTime;
            ret = Math.Round(ret1, 2);
        }
        return ret;
    }

    private string GetInterval(Ckbd1Entity item)
    {
        var ret = "0 分";
        if (item.StableTime.HasValue && PIDService.IsRunning)
        {
            var ts = (item.EndTime ?? DateTime.Now) - item.StableTime.Value;
            ret = $"{ts.Minutes} 分 {ts.Seconds} 秒 {ts.Milliseconds} 毫秒";
        }
        return ret;
    }


    private async Task OnShowChart()
    {
        var row = Pidcjlog1Service.GetTop().FirstOrDefault();
        if (row != null)
        {
            var title = $"曲线查看器：标定模式：{row.MSMC} 第:{row.Statistics1} 次试验  试验使用流量计1：{row.LLJ1AIR} 气体  试验使用流量计2：{row.LLJ2AIR} 气体";
            await WinBoxService.Show<Pidcjlog1v1>(title, new Dictionary<string, object?>()
            {
                { "Entity", row }
            },
            new WinBoxOption()
            {
                Top = "50px",
                Bottom = "50px"
            });
        }
    }

    /// <summary>
    /// PID控制选择
    /// </summary>
    /// <returns></returns>
    private async Task OnClickSAVEStartButton()
    {
        await ToastService.Information("采集参数记录保存", "已经开始运行");
        await PIDService.Log(SelectedBdItem, SelectedCgq, SelectedMsItem);
    }

    private async Task OnClickSAVEStopButton()
    {
        await PIDService.StopLog();
    }

    /// <summary>
    /// PID控制选择
    /// </summary>
    /// <returns></returns>
    private async Task OnClickPIDStartButton()
    {
        await ToastService.Information("PID控制", "已经开始运行");
        _autoRefreshProgress = true;
        _ = Task.Run(() => PIDService.Run(SelectedBdItem, SelectedCgq, SelectedMsItem, () =>
        {
            InvokeAsync(StateHasChanged);
        }));
    }

    private async Task OnClickPIDStopButton()
    {
        await PIDService.Stop();
        _autoRefreshProgress = false;
    }

    private Task OnClickPIDNextButton() => PIDService.Next();

    private Task<bool> OnSaveAsync(Ckbd1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Ckbd1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Ckbd1Entity>> OnQueryAsync(QueryPageOptions options)
    {
        var items = Ckbd1Service.GetAll();
        if (!string.IsNullOrEmpty(SelectedBdItem))
        {
            items = items.Where(i => i.DAID == SelectedBdItem).ToList();
        }
        var ret = new QueryData<Ckbd1Entity>()
        {
            Items = items,
            TotalCount = items.Count
        };
        return Task.FromResult(ret);
    }

    private Task<bool> OnDeleteAsync(IEnumerable<Ckbd1Entity> items)
    {
        var ret = Ckbd1Service.DeleteAsync(items);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Pidcjlog1Entity>> OnQueryDetailAsync(QueryPageOptions options)
    {
        var items = Pidcjlog1Service.GetTop();
        var ret = new QueryData<Pidcjlog1Entity>()
        {
            Items = items
        };
        return Task.FromResult(ret);
    }





    private bool File1Clear { get; set; }

    private async Task OnClickImportButton(UploadFile file)
    {
        if (File1Clear)
        {
            // File1Clear 为真时需要先删除所有数据再插入
            //File1Clear = false;
            Ckbd1Service.Truncate();
        }
        else
        {

            Ckbd1Service.Truncate();

        }
        // Server Side 使用
        // Web Assembly 模式下必须使用 webapi 方式去保存文件到服务器或者数据库中
        // 生成写入文件名称
        //var fileName = Path.Combine(WebHost.WebRootPath, $"upload\\PIDDYCGQ1\\{DateTimeOffset.Now:yyyyMMdd}", $"PIDDYCGQ1-{file.OriginFileName}");
        //var ret = await file.SaveToFileAsync(fileName, file.Size);
        var fileName = Path.Combine(WebHost.WebRootPath, $"upload\\PIDDYCGQ1\\{DateTimeOffset.Now:yyyyMMdd}", $"PIDDYCGQ1-{file.OriginFileName}");
        var ret = await file.SaveToFileAsync(fileName, file.Size);

        if (ret)
        {
            await ToastService.Success("上传文件", "文件保存成功");
            await ToastService.Success("导入文件", "开始导入文件 ...");
            await ImportFile(fileName);
        }
        else
        {
            await ToastService.Error("上传文件", "文件保存失败");
        }
    }

    private async Task OnClickExportButton()
    {
        var data = Ckbd1Service.GetAll();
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

            var ret = await ExcelExport.ExportExcelAsync(data, _tableCkbd1.Columns, $"PIDDYCGQ1-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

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

    private Task ImportFile(string fileName) => Task.Run(() =>
    {
        using var fs = File.OpenRead(fileName);
        var rows = fs.Query(startCell: "A2").ToList();
        // 构造 DataTable
        var dt = new DataTable();
        dt.Columns.Add(new DataColumn("TarKpa", typeof(string)));
        dt.Columns.Add(new DataColumn("PIDKP", typeof(string)));
        dt.Columns.Add(new DataColumn("PIDKI", typeof(string)));
        dt.Columns.Add(new DataColumn("PIDKD", typeof(string)));
        dt.Columns.Add(new DataColumn("StaTime", typeof(string)));
        dt.Columns.Add(new DataColumn("StaError", typeof(string)));
        dt.Columns.Add(new DataColumn("TypeD", typeof(string)));
        dt.Columns.Add(new DataColumn("FileName", typeof(string)));
        var url1 = fileName.Replace(WebHost.WebRootPath, "").Replace("\\", "/");

        for (var index = 0; index < rows.Count; index += 1)
        {
            dt.Rows.Add(rows[index].B, rows[index].C, rows[index].D, rows[index].E, rows[index].F, rows[index].G, url1);
        }
        dt.AcceptChanges();

        if (dt.Rows.Count > 0)
        {
            // 插入数据库
            var connString = Configuration.GetConnectionString("zxrh");
            if (!string.IsNullOrEmpty(connString))
            {
                using var bulkCopy = new SqlBulkCopy(connString);
                bulkCopy.DestinationTableName = "PIDDYCGQ1";
                bulkCopy.WriteToServer(dt);
            }
        }
    });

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
