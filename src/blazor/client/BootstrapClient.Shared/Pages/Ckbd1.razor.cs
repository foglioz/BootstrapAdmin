// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using MiniExcelLibs;
using PetaPoco;
using System.Data;
using System.Data.SqlClient;

namespace BootstrapClient.Web.Shared.Pages;

/// <summary>
/// 
/// </summary>
public partial class Ckbd1 : IDisposable
{
    [Inject]
    [NotNull]
    private ISampleTcpClientService? SampleTcpClientService { get; set; }
    [Inject]
    [NotNull]
    private Microsoft.Extensions.Configuration.IConfiguration? Configuration { get; set; }
    [Inject]
    [NotNull]
    private ICkbd1? Ckbd1Service { get; set; }

    [Inject]
    [NotNull]
    private IPIDService? PIDService { get; set; }

    [Inject]
    [NotNull]
    private IBdyllog1? Bdyllog1Service { get; set; }
    [Inject]
    [NotNull]
    private ITableExcelExport? ExcelExport { get; set; }
    [Inject]
    [NotNull]
    private ToastService? ToastService { get; set; }

    [NotNull]
    private ITableSearchModel CustomerSearchModel { get; set; } = new Ckbd1SearchModel();
    private IEnumerable<Ckbd1Entity>? Data { get; set; }
    [Inject]
    [NotNull]
    private IWebHostEnvironment? WebHost { get; set; }
    [Inject]
    [NotNull]
    private IBdtxszlan1? Bdtxszlan1Service { get; set; }

    [Inject]
    [NotNull]
    private IBdkzkgsb2? Bdkzkgsb2Service { get; set; }

    [NotNull]
    private Table<Ckbd1Entity>? TableCkbd1 { get; set; }

    [NotNull]
    private List<Bdtxszlan1Entity>? Items { get; set; }
    [Inject]
    [NotNull]
    private DownloadService? DownloadService { get; set; }

    [NotNull]
    private List<Bdkzkgsb2Entity>? Items2 { get; set; }

    private SampleItem _sampleValue = new();

    private CancellationTokenSource? _cancellationTokenSource;

    private List<SelectedItem> PIDOptions => new() { new("低压传感器1", "低压传感器1"), new("低压传感器2", "低压传感器2"), new("低压1与低压2的平均值", "低压1与低压2的平均值") };

    private string SelectedPIDOption { get; set; } = "低压传感器1";

    private bool File1Clear { get; set; }

    private readonly SelectedItem[] CascadingItems2 =
   [
       new("", "自动PID，请先选择目标传感器"),
       new("低压传感器1", "低压传感器1") { Active = true },
       new("低压传感器2", "低压传感器2"),
       new("低压1与低压2的平均值", "低压1与低压2的平均值")
   ];

    /// <summary>
    /// 级联绑定菜单
    /// </summary>
    /// <param name="item"></param>
    private async Task OnCascadeBindSelectClick(SelectedItem item)
    {
        // 模拟异步获取数据源
        await Task.Delay(100);
        if (item.Value == "低压传感器1")
        {
            SelectedPIDOption = "低压传感器1";
        }
        else if (item.Value == "低压传感器2")
        {
            SelectedPIDOption = "低压传感器2";
        }
        else if (item.Value == "低压1与低压2的平均值")
        {
            SelectedPIDOption = "低压1与低压2的平均值";
        }
        else
        {
            SelectedPIDOption = "不对请重新选择";
        }
        StateHasChanged();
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
            UpdateValue();
        }
    }

    private void UpdateValue()
    {
        _cancellationTokenSource ??= new();
        _ = Task.Run(async () =>
        {
            while (_cancellationTokenSource is { IsCancellationRequested: false })
            {
                try
                {
                    _sampleValue = SampleTcpClientService.GetValue();
                    if (string.IsNullOrEmpty(_presetValuePressure) && _sampleValue.SettingPressure != "0")
                    {
                        _presetValuePressure = _sampleValue.SettingPressure;
                    }
                    await InvokeAsync(StateHasChanged);
                    await Task.Delay(2000, _cancellationTokenSource.Token);
                }
                catch (TaskCanceledException) { }
            }
        });
    }

    private void OnClickStartButton()
    {
        if (!SampleTcpClientService.IsRunning)
        {
            Items = Bdtxszlan1Service.GetAll(new Sql("SELECT * from BDSBTXLAN"));
            //SampleTcpClientService.Start(Items.Where(i => i.DEVICENAME == "AD1高压压传采集").ToList());
            SampleTcpClientService.Start(Items);
        }
    }

    private Task OnClickConnectButton()
    {
        if (!SampleTcpClientService.IsRunning)
        {
            Items2 = Bdkzkgsb2Service.GetAll(new Sql("SELECT * from BDKGDY "));

            SampleTcpClientService.Start(Items);
        }
        return Task.CompletedTask;
    }

    private void OnClickStopButton()
    {
        if (SampleTcpClientService.IsRunning)
        {
            SampleTcpClientService.Stop();
        }
    }

    private async Task OnClickPIDConnectButton()
    {
        //创建连接电源
        await PIDService.ConnectAsync("192.168.117.7", 20006);
    }

    private void OnClickPIDStopButton()
    {
        PIDService.Disconnect();
    }

    private async Task OnClickOpenPIDButton()
    {
        await PIDService.Open();
    }

    private async Task OnClickClosePIDButton()
    {
        await PIDService.Close();
    }

    //开始保存采集PID数据
    private async Task OnClickConnectSaveButton()
    {

    }

    //停止保存采集PID数据
    private void OnClickStopSaveButton()
    {

    }

    private string _presetValuePressure = "";
    private string _presetValueCurrent = "";
    private string _presetValueVoltage = "";
   

    private Task OnConfirmSet()
    {
        if (SampleTcpClientService.IsRunning)
        {
            SampleTcpClientService.SetPressure(_presetValuePressure);
        }
        return Task.CompletedTask;
    }

    private async Task OnClickImportButton(UploadFile file)
    {
        if (File1Clear)
        {
            // File1Clear 为真时需要先删除所有数据再插入
            File1Clear = true;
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

        return;
        //return Task.CompletedTask;
    }

    private Task ImportFile(string fileName) => Task.Run(() =>
    {
        using var fs = File.OpenRead(fileName);
        var rows = fs.Query(startCell: "B2").ToList();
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

            var ret = await ExcelExport.ExportAsync(data, TableCkbd1.Columns, $"PIDDYCGQ1-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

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

    /// <summary>
    /// PID控制选择
    /// </summary>
    /// <returns></returns>
    private Task OnClickPIDControlButton()
    {
        var items = Ckbd1Service.GetAll();
        foreach (var entity in items)
        {
            float SetSpeed = float.Parse(entity.TarKpa); //定义设定值 表格里面Ckbd1Entity TarKpa
            int mbz = int.Parse(entity.TarKpa);//定义判断目标压力
            float ActualSpeed1 = float.Parse(_sampleValue.LowPressure1); //定义实际值仪表 低压压传1
            float ActualSpeed2 = float.Parse(_sampleValue.LowPressure2);  //定义实际值仪表 低压压传2
            float err = 0.0f; //定义偏差值
            float err_next = 0.0f; //定义上一个偏差值
            float err_last = 0.0f; //定义最上前的偏差值
            float Kp = float.Parse(entity.PIDKP);//表格里面Ckbd1Entity PIDKP
            float Ki = float.Parse(entity.PIDKI);//表格里面Ckbd1Entity PIDKI
            float Kd = float.Parse(entity.PIDKD);//表格里面Ckbd1Entity PIDKD
            int count = (entity.StaTime * 60 * 1000) / int.Parse(PIDService.SetCycleValue);//循环次数 根据控制时间间隔200ms ;根据 Ckbd1Entity StaTime 里面的分钟 例子：(15*60*1000)/200 = 4500(次)
            int Intervaltime = int.Parse(PIDService.SetCycleValue);//控制时间周期通过页面UI获得 默认200
            string xzcs = $"{SelectedPIDOption}";//默认单选

            if (xzcs == "低压传感器1")//如果单选值1 低压传感器1
            {
                if (mbz < 44 || 28 < mbz)
                {
                    for (var index = 0; index < count; index++)
                    {
                        err = SetSpeed - ActualSpeed1;
                        float incrementSpeed = Kp * (err - err_next) + Ki * err + Kd * (err - 2 * err_next + err_last);
                        ActualSpeed1 += incrementSpeed;
                        err_last = err_next;
                        err_next = err;

                        Task.Delay(Intervaltime);
                    }


                }

            }
            else if (xzcs == "低压传感器2")//如果单选值2  低压传感器2
            {
                for (var index = 0; index < count; index++)
                {
                    err = SetSpeed - ActualSpeed2;
                    float incrementSpeed = Kp * (err - err_next) + Ki * err + Kd * (err - 2 * err_next + err_last);
                    ActualSpeed2 += incrementSpeed;
                    err_last = err_next;
                    err_next = err;
                }
            }
        }
        return Task.CompletedTask;
    }

    private Task<bool> OnSaveAsync(Ckbd1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Ckbd1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Ckbd1Entity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from PIDDYCGQ1");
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
        var items = Ckbd1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        Data = items.Items;

        var ret = new QueryData<Ckbd1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }












    /// <summary>
    /// 设置电流
    /// </summary>
    /// <returns></returns>
    private async Task OnSetCurrent()
    {
        await PIDService.SetCurrent(_presetValueCurrent);
    }

    /// <summary>
    /// 设置电压
    /// </summary>
    /// <returns></returns>
    private async Task OnSetVol()
    {
        await PIDService.SetVol(_presetValueVoltage);
    }

    //曲线表
    private Task<ChartDataSource> OnInit2()
    {
        var ds = new ChartDataSource();
        var sql = new Sql("SELECT * from BDYLLOG ");
        var data = Bdyllog1Service.GetAll(sql);

        ds.Options.Title = "压力板压力表曲线图";
        ds.Options.X.Title = "采集时间区间";
        ds.Options.Y.Title = "压力值（Kpa）";
        ds.Options.X.Stacked = true;
        ds.Options.Y.Stacked = true;
        //ds.Labels = data.Select(i => i.TIME.ToString("dd"));

        ds.Data.Add(new ChartDataset()
        {
            Label = "设点压力",
            Data = data.Select(i => i.MBYLZ).Cast<object>()
        });
        ds.Data.Add(new ChartDataset()
        {
            Label = "反馈压力",
            Data = data.Select(i => i.FKYLZ).Cast<object>()
        });


        return Task.FromResult(ds);
    }

    private Task<ChartDataSource> OnInit3()
    {
        var ds = new ChartDataSource();
        var sql = new Sql("SELECT * from BDLLLOG1 ");
        var data = Bdyllog1Service.GetAll(sql);

        ds.Options.Title = "压力板流量计1曲线图";
        ds.Options.X.Title = "采集时间区间";
        ds.Options.Y.Title = "电流（mA）";
        ds.Options.X.Stacked = true;
        ds.Options.Y.Stacked = true;
        //ds.Labels = data.Select(i => i.TIME.ToString("dd"));

        ds.Data.Add(new ChartDataset()
        {
            Label = "设定电流",
            Data = data.Select(i => i.MBYLZ).Cast<object>()
        });
        ds.Data.Add(new ChartDataset()
        {
            Label = "反馈电流",
            Data = data.Select(i => i.FKYLZ).Cast<object>()
        });


        return Task.FromResult(ds);
    }
    private Task<ChartDataSource> OnInit4()
    {
        var ds = new ChartDataSource();
        var sql = new Sql("SELECT * from BDLLLOG2 ");
        var data = Bdyllog1Service.GetAll(sql);

        ds.Options.Title = "压力板流量计2曲线图";
        ds.Options.X.Title = "采集时间区间";
        ds.Options.Y.Title = "电流（mA）";
        ds.Options.X.Stacked = true;
        ds.Options.Y.Stacked = true;
        //ds.Labels = data.Select(i => i.TIME.ToString("dd"));

        ds.Data.Add(new ChartDataset()
        {
            Label = "设定电流",
            Data = data.Select(i => i.MBYLZ).Cast<object>()
        });
        ds.Data.Add(new ChartDataset()
        {
            Label = "反馈电流",
            Data = data.Select(i => i.FKYLZ).Cast<object>()
        });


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
