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

namespace BootstrapClient.Web.Shared.Components;

/// <summary>
/// 
/// </summary>
public partial class Calibration : IDisposable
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
    private IPidcjlog1? Pidcjlog1 { get; set; }

    [Inject]
    [NotNull]
    private IBdyllog1? Bdyllog1Service { get; set; }


    [Inject]
    [NotNull]
    private IPiddyyclog1? Piddyyclog1Service { get; set; }

    [Inject]
    [NotNull]
    private IPiddyyclog2? Piddyyclog2Service { get; set; }


    [Inject]
    [NotNull]
    private ITableExport? ExcelExport { get; set; }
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

    [Inject]
    [NotNull]
    private IPidcjlog1? logService { get; set; }

    [Inject]
    [NotNull]
    private IPiddyyclog1? logService1 { get; set; }
    [Inject]
    [NotNull]
    private IPiddyyclog2? logService2 { get; set; }

    [Inject]
    [NotNull]
    private IPIDAlgorithmService? PIDAlgorithmService { get; set; }

    [NotNull]
    private Table<Ckbd1Entity>? TableCkbd1 { get; set; }

    [NotNull]
    private List<Bdtxszlan1Entity>? Items { get; set; }
    [Inject]
    [NotNull]
    private DownloadService? DownloadService { get; set; }

    [NotNull]
    private List<Bdkzkgsb2Entity>? Items2 { get; set; }

    /// <summary>
    /// 传输标定档案的数据用于保存
    /// </summary>
    [Parameter]
    public int CalibrationId { get; set; }
    /// <summary>
    /// 传输标定档案的数据用于保存
    /// </summary>
    [Parameter]
    public string? CalibrationCpdh { get; set; }

    /// <summary>
    /// 传输标定档案的数据用于保存
    /// </summary>
    [Parameter]
    public string? CalibrationCpbm { get; set; }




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

    //private async Task OnCascadeBindSelectClick1(SelectedItem2 item)
    //{
    //    // 模拟异步获取数据源
    //    await Task.Delay(100);
    //    item.Value == SelectedPIDOption;
    //     StateHasChanged();
    //}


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

                    else if (string.IsNullOrEmpty(_presetValueCurrent) && _sampleValue.SettingProportionalCurrent != "0")
                    {
                        _presetValueCurrent = _sampleValue.SettingProportionalCurrent;
                    }
                    else if (string.IsNullOrEmpty(_presetValueVoltage) && _sampleValue.SettingProportionalVoltage != "0")
                    {
                        _presetValueVoltage = _sampleValue.SettingProportionalVoltage;
                    }

                    await InvokeAsync(StateHasChanged);

                    await Task.Delay(200, _cancellationTokenSource.Token);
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

    private void OnClickPIDDisconnectButton()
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
        await Task.Delay(10);
    }

    //停止保存采集PID数据
    private void OnClickStopSaveButton()
    {

    }

    private string _presetValuePressure = "";
    private string _presetValueCurrent = "";
    private string _presetValueVoltage = "";

    /// <summary>
    /// 设置压力
    /// </summary>
    /// <returns></returns>
    private Task OnConfirmSet()
    {
        if (SampleTcpClientService.IsRunning)
        {
            SampleTcpClientService.SetPressure(_presetValuePressure);
        }
        return Task.CompletedTask;
    }

    /// <summary>
    /// 设置电流
    /// </summary>
    /// <returns></returns>
    private async Task OnSetCurrent()
    {
        await PIDService.SetCurrent(_presetValueCurrent);

        //if (SampleTcpClientService.IsRunning)
        //{
        //    SampleTcpClientService.SetCurrent(_presetValueCurrent);
        //}
        //return Task.CompletedTask;
    }

    /// <summary>
    /// 设置电压
    /// </summary>
    /// <returns></returns>
    private async Task OnSetVol()
    {
        await PIDService.SetVol(_presetValueVoltage);
        //if (SampleTcpClientService.IsRunning)
        //{
        //    SampleTcpClientService.SetVoltage(_presetValueVoltage);
        //}
        //return Task.CompletedTask;
    }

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

        return;
        //return Task.CompletedTask;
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

    private bool _pidRunning;
    /// <summary>
    /// PID控制选择
    /// </summary>
    /// <returns></returns>
    private async Task OnClickPIDStartButton()
    {
        if (_pidRunning)
        {
            await ToastService.Information("PID控制", "已经开始请先停止再运行");
            return;
        }

        _pidRunning = true;
        await ToastService.Information("PID控制", "已经开始运行");
        var items = Ckbd1Service.GetAll();
        string xzcs = $"{SelectedPIDOption}";//默认单选
        await PIDService.SetCurrent($"0.00");//初始化设置电流
        await Task.Delay(200);//等待响应
        await PIDService.Open();//打开电源
        if (xzcs == "低压传感器1")//如果单选值1 低压传感器1
        {
            foreach (var item in items)
            {
                var begin = DateTime.Now;
                double cz = 0.0f;
                while (begin.AddMinutes(15) > DateTime.Now && _pidRunning)
                {
                    float mbyldy = (item.TarKpa + _sampleValue.LowPressureVoltage1cs2) / _sampleValue.LowPressureVoltage1cs1;
                    var currentValue = PIDAlgorithmService.Calculate(mbyldy, float.Parse(_sampleValue.LowPressureVoltage1), item.PIDKP, item.PIDKI, item.PIDKD) / 1000f;
                    cz += currentValue;
                    // 把计算后的电流值发送给设备
                    if (cz < 0.081f)
                    {
                        await PIDService.SetCurrent($"{cz.ToString("F4")}");

                        // 接收数据
                        // 插入数据库
                        float pidcv = float.Parse(PIDService.CurrentValue) * 1000f;
                        // 保存主日志
                        logService.Save(new Pidcjlog1Entity()
                        {
                            YID = CalibrationId,
                            CPDH = CalibrationCpdh,
                            CPBM = CalibrationCpbm,
                            PIDOption = xzcs,
                            PIDOptionCurrentValue = $"{pidcv}",
                            BDMBYL = item.TarKpa,
                            GYKP = _sampleValue.Pressure,
                            DYKP1 = $"{_sampleValue.LowPressure1}",
                            DYKP2 = _sampleValue.LowPressure2,
                            GYMV = _sampleValue.HighPressureVoltage1,
                            DYMV1 = _sampleValue.LowPressureVoltage1,
                            DYMV2 = _sampleValue.LowPressureVoltage2,
                            LLJ1 = _sampleValue.Flow111,
                            LLJ1LL = _sampleValue.Flow1,
                            LLJ1AIR = _sampleValue.Flow112,
                            LLJ2 = _sampleValue.Flow221,
                            LLJ2LL = _sampleValue.Flow2,
                            LLJ2AIR = _sampleValue.Flow222,
                            BLFMA1 = PIDService.CurrentValue,
                            //CJTIME = DateTime.Now,
                        });
                        DateTime currentTime = DateTime.Now;
                        // 保存低压压传1曲线
                        logService1.Save(new Piddyyclog1Entity()
                        {

                            DYYCMBZ1 = $"{item.TarKpa}",
                            DYYCHCZ1 = $"{_sampleValue.LowPressure1}",
                            TIME = currentTime,
                            //CJTIME = DateTime.Now,
                        });
                    }
                    await Task.Delay(200);
                }

                if (!_pidRunning)
                {
                    break;
                }
            }
        }
        else if (xzcs == "低压传感器2")//如果单选值2  低压传感器2
        {
            foreach (var item in items)
            {
                var begin = DateTime.Now;
                double cz = 0.0f;
                while (begin.AddMinutes(15) > DateTime.Now)
                {

                    float mbyldy = (item.TarKpa + _sampleValue.LowPressureVoltage2cs2) / _sampleValue.LowPressureVoltage2cs1;
                    var currentValue = PIDAlgorithmService.Calculate(mbyldy, float.Parse(_sampleValue.LowPressureVoltage2), item.PIDKP, item.PIDKI, item.PIDKD) / 1000f;
                    cz += currentValue;
                    // 把计算后的电流值发送给设备
                    if (cz < 0.081f)
                    {
                        await PIDService.SetCurrent($"{cz.ToString("F4")}");

                        // 接收数据
                        // 插入数据库

                        // 获取日志服务
                        // 保存日志
                        logService.Save(new Pidcjlog1Entity()
                        {
                            YID = CalibrationId,
                            CPDH = CalibrationCpdh,
                            CPBM = CalibrationCpbm,
                            PIDOption = xzcs,
                            BDMBYL = item.TarKpa,
                            GYKP = _sampleValue.Pressure,
                            DYKP1 = $"{_sampleValue.LowPressure1}",
                            DYKP2 = _sampleValue.LowPressure2,
                            GYMV = _sampleValue.HighPressureVoltage1,
                            DYMV1 = _sampleValue.LowPressureVoltage1,
                            DYMV2 = _sampleValue.LowPressureVoltage2,
                            LLJ1 = _sampleValue.Flow111,
                            LLJ1LL = _sampleValue.Flow1,
                            LLJ1AIR = _sampleValue.Flow112,
                            LLJ2 = _sampleValue.Flow221,
                            LLJ2LL = _sampleValue.Flow2,
                            LLJ2AIR = _sampleValue.Flow222,
                            BLFMA1 = PIDService.CurrentValue,
                            //CJTIME = DateTime.Now,
                        });
                        DateTime currentTime = DateTime.Now;
                        // 保存低压压传2曲线
                        logService2.Save(new Piddyyclog2Entity()
                        {

                            DYYCMBZ2 = $"{item.TarKpa}",
                            DYYCHCZ2 = _sampleValue.LowPressure2,
                            TIME = currentTime,
                            //CJTIME = DateTime.Now,
                        });
                    }
                    await Task.Delay(200);
                }
            }
        }
        else if (xzcs == "低压1与低压2的平均值")//如果单选值3  低压1与低压2的平均值
        {

        }
        await PIDService.SetCurrent($"0.000");
        await ToastService.Information("PID控制", "运行结束");
    }

    private async Task OnClickPIDStopButton()
    {
        if (_pidRunning)
        {
            _pidRunning = false;
            await Task.Delay(500);
            await PIDService.SetCurrent($"0.000");
        }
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














    //曲线表
    private Task<ChartDataSource> OnInit2()
    {
        var ds = new ChartDataSource();
        var sql = new Sql("SELECT * from PIDDYYCLOG1");
        var data = Piddyyclog1Service.GetAll(sql);

        ds.Options.Title = "低压压传1表曲线图";
        ds.Options.X.Title = "采集时间区间";
        ds.Options.Y.Title = "压力值（Kpa）";
        ds.Options.X.Stacked = true;
        ds.Options.Y.Stacked = true;
        //ds.Labels = data.Select(i => i.TIME.ToString("dd"));

        ds.Data.Add(new ChartDataset()
        {
            Label = "设点压力",
            Data = data.Select(i => i.DYYCMBZ1).Cast<object>()
        });
        ds.Data.Add(new ChartDataset()
        {
            Label = "反馈压力",
            Data = data.Select(i => i.DYYCHCZ1).Cast<object>()
        });


        return Task.FromResult(ds);
    }

    private Task<ChartDataSource> OnInit3()
    {
        var ds = new ChartDataSource();
        var sql = new Sql("SELECT * from PIDDYYCLOG2 ");
        var data = Piddyyclog2Service.GetAll(sql);

        ds.Options.Title = "低压压传2表曲线图";
        ds.Options.X.Title = "采集时间区间";
        ds.Options.Y.Title = "电流（mA）";
        ds.Options.X.Stacked = true;
        ds.Options.Y.Stacked = true;
        //ds.Labels = data.Select(i => i.TIME.ToString("dd"));

        ds.Data.Add(new ChartDataset()
        {
            Label = "设点压力",
            Data = data.Select(i => i.DYYCMBZ2).Cast<object>()
        });
        ds.Data.Add(new ChartDataset()
        {
            Label = "反馈压力",
            Data = data.Select(i => i.DYYCHCZ2).Cast<object>()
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
