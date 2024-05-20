// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Utils;
using Microsoft.Extensions.Logging;

namespace BootstrapClient.Web.Shared.Services;

class DefaultPIDService(
    ISampleTcpClientService SampleTcpClientService,
    IPIDAlgorithmService PIDAlgorithmService,
    ICkbd1 Ckbd1Service,
    IBdda1 Bdda1Service,
    IPidcjlog1 logService,
    IPiddyyclog1 logService1,
    ILogger<DefaultPIDService> logger) : IPIDService
{
    private readonly ITcpClientService _client = new DefaultTcpClientService(logger);

    /// <summary>
    /// 
    /// </summary>
    public bool IsConnected => _client.IsConnected;

    public bool? IsOpen { get; private set; }

    [NotNull]
    public string? CurrentValue { get; set; }

    public string? VoltageValue { get; set; }

    public string? CurrentSetValue { get; set; }

    public string? VoltageSetValue { get; set; }

    public int SetCycleValue { get; set; } = 550;

    public bool IsRunning => _isRunning;

    private readonly int _loopInterval = 1000;

    private readonly int _deviceIOInterval = 200;

    private CancellationTokenSource? _cancellationTokenSource;
    private CancellationTokenSource? _readCancellationTokenSource;

    /// <summary>
    /// 异步连接主机方法
    /// </summary>
    /// <param name="host"></param>
    /// <param name="port"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task ConnectAsync(string host, int port, CancellationToken cancellationToken = default)
    {
        Dispose(true);
        try
        {
            await _client.ConnectAsync(host, port, cancellationToken);
            await Task.Delay(_deviceIOInterval, cancellationToken);
            await ReadStatus(cancellationToken);

            //_ = Task.Run(async () =>
            //{
            //    _cancellationTokenSource ??= new();
            //    while (_cancellationTokenSource is { IsCancellationRequested: false })
            //    {
            //        // 查询是否打开
            //        _locker.WaitOne();

            //        if (IsOpen is true)
            //        {
            //            try
            //            {
            //                _readCancellationTokenSource ??= new();
            //                using var linkToken = CancellationTokenSource.CreateLinkedTokenSource(_readCancellationTokenSource.Token, _cancellationTokenSource.Token);
            //                await Task.Delay(_deviceIOInterval, linkToken.Token);
            //                await ReadStatus(linkToken.Token);
            //            }
            //            catch (OperationCanceledException) { }
            //        }
            //        else
            //        {
            //            await Task.Delay(_loopInterval, cancellationToken);
            //        }
            //    }
            //}, cancellationToken);
        }
        catch (OperationCanceledException) { }
    }

    private async Task ReadStatus(CancellationToken cancellationToken)
    {
        await _client.SendAsync(MessageHelper.GetBytes(":OUTP1?\r"));
        await Task.Delay(_deviceIOInterval, cancellationToken);

        //读取电源是否打开输出
        var buffer = await Read(cancellationToken);
        if (buffer == "ON")
        {
            IsOpen = true;

            try
            {
                // 设置电流值
                await ReadSetValuesCur(cancellationToken);
                await Task.Delay(_deviceIOInterval, cancellationToken);

                // 设置电压
                await ReadSetValuesVol(cancellationToken);
                await Task.Delay(_deviceIOInterval, cancellationToken);

                // 实时电流值
                await ReadCurrentValuesCur(cancellationToken);
                await Task.Delay(_deviceIOInterval, cancellationToken);

                // 实时电压
                await ReadCurrentValuesVol(cancellationToken);
                await Task.Delay(_deviceIOInterval, cancellationToken);
            }
            catch (OperationCanceledException) { }
        }
        else if (buffer == "OFF")
        {
            IsOpen = false;
            ResetValues();
        }
    }

    private async Task ReadCurrentValuesAll(CancellationToken cancellationToken)
    {
        // 读取实时值电压 电流 
        await _client.SendAsync(MessageHelper.GetBytes(":MEASure1:ALL?\r"), cancellationToken);
        await Task.Delay(_deviceIOInterval, cancellationToken);

        var data = await Read(cancellationToken);
        var segs = data.Split(',', StringSplitOptions.RemoveEmptyEntries);
        if (segs.Length == 3)
        {
            VoltageValue = segs[0];
            CurrentValue = segs[1];
        }
    }

    private async Task ReadCurrentValuesCur(CancellationToken cancellationToken)
    {
        // 读取实时值电流
        await _client.SendAsync(MessageHelper.GetBytes(":MEAS1:CURR?\r"));
        await Task.Delay(_deviceIOInterval, cancellationToken);
        CurrentValue = await Read(cancellationToken);
    }

    private async Task ReadCurrentValuesVol(CancellationToken cancellationToken)
    {
        // 读取实时值电压
        await _client.SendAsync(MessageHelper.GetBytes(":MEAS1:VOLT?\r"));
        await Task.Delay(_deviceIOInterval, cancellationToken);
        VoltageValue = await Read(cancellationToken);
    }

    private async Task ReadSetValuesCur(CancellationToken cancellationToken)
    {
        // 读取设置值电流:SOUR1:VOLT?
        await _client.SendAsync(MessageHelper.GetBytes(":SOUR1:CURR?\r"));
        await Task.Delay(_deviceIOInterval, cancellationToken);
        CurrentSetValue = await Read(cancellationToken);
    }

    private async Task ReadSetValuesVol(CancellationToken cancellationToken)
    {
        // 读取设置值电压
        await _client.SendAsync(MessageHelper.GetBytes(":SOUR1:VOLT?\r"));
        await Task.Delay(_deviceIOInterval, cancellationToken);
        VoltageSetValue = await Read(cancellationToken);
    }

    private async Task<string> Read(CancellationToken cancellationToken)
    {
        string ret = "";
        try
        {
            var buffer = await _client.Receive(d =>
            {
                return d.ToList().IndexOf(0x0A);
            }, cancellationToken);
            ret = MessageHelper.GetString(buffer).TrimEnd('\r');
        }
        catch (OperationCanceledException) { }
        return ret;
    }

    public async Task Open()
    {
        _locker.Reset();
        _readCancellationTokenSource?.Cancel();
        _readCancellationTokenSource?.Dispose();
        _readCancellationTokenSource = null;

        CurrentSetValue = "0.0000";
        VoltageSetValue = "24.000";

        await _client.SendAsync(MessageHelper.GetBytes(":OUTP1 1\r"));
        await Task.Delay(_deviceIOInterval);

        await SetCurrent($"0.0000");//初始化设置电流
        await Task.Delay(_deviceIOInterval);

        await SetVol($"24.000");//初始化设置电压
        await Task.Delay(_deviceIOInterval);

        // 实时电流值
        await ReadCurrentValuesCur(CancellationToken.None);
        await Task.Delay(_deviceIOInterval, CancellationToken.None);

        // 实时电压
        await ReadCurrentValuesVol(CancellationToken.None);

        IsOpen = true;
        _locker.Set();
    }

    public async Task Close()
    {
        _locker.Reset();

        _readCancellationTokenSource?.Cancel();
        _readCancellationTokenSource?.Dispose();
        _readCancellationTokenSource = null;

        ResetValues();

        await _client.SendAsync(MessageHelper.GetBytes(":OUTP1 0\r"));

        IsOpen = false;
    }

    public async Task SetCurrent(string presetValueCurrent)
    {
        if (float.TryParse(presetValueCurrent, out var value))
        {
            if (value >= 0 && value < 0.081)
            {
                await _client.SendAsync(MessageHelper.GetBytes($":SOUR1:CURR {presetValueCurrent}\r"));
            }
        }
    }

    public async Task SetVol(string presetValueVoltage)
    {
        if (float.TryParse(presetValueVoltage, out var vol))
        {
            if (vol >= 0 && vol < 24.1)
            {
                await _client.SendAsync(MessageHelper.GetBytes($":SOUR1:VOLT {presetValueVoltage}\r"));
            }
        }
    }

    public void Disconnect()
    {
        ResetValues();
        IsOpen = null;
        _client.Close();
    }

    private void ResetValues()
    {
        VoltageValue = "";
        CurrentValue = "";
        CurrentSetValue = "";
        VoltageSetValue = "";
    }

    private bool _isRunning;

    private bool _isNext;

    private static readonly ManualResetEvent _locker = new(true);

    private double _initializedCurrent = 0.00;

    public async Task Run(int calibrationId, string sensorName)
    {
        var items = Ckbd1Service.GetAll();
        if (items.Count == 0)
        {
            return;
        }

        // 获得标定档案数据
        var bddaEntity = Bdda1Service.GetAll().Find(i => i.ID == calibrationId);

        if (bddaEntity == null)
        {
            return;
        }

        if (_isRunning)
        {
            return;
        }

        _locker.Reset();

        _isRunning = true;

        // 数据库标定次数 +1
        bddaEntity.SYYCCS += 1;

        Bdda1Service.Save(bddaEntity);

        // 清空标定开始时间与结束时间
        Ckbd1Service.ResetPIDTime();

        items.ForEach(i =>
        {
            i.StartTime = null;
            i.EndTime = null;
            i.StableTime = null;
        });

        // 传感器名称
        var xzcs = sensorName;

        await Task.Delay(_deviceIOInterval);

        //打开电源
        if (IsOpen is not true)
        {
            await Open();
        }

        SampleTcpClientService.SetSampleInterval(SetCycleValue);

        _initializedCurrent = 0.03;//初始默认值电流
        Ckbd1Service.Truncate1();//初始化曲线历史数据

        // 开始计算
        foreach (var item in items)
        {
            if (item.StartTime == null)
            {
                item.StartTime = DateTime.Now;
                Ckbd1Service.SaveAsync(item);
            }

            await Calc(item, bddaEntity, xzcs, CancellationToken.None);

            if (item.EndTime == null)
            {
                item.EndTime = DateTime.Now;
                Ckbd1Service.SaveAsync(item);
            }

            if (!_isRunning)
            {
                break;
            }

            //跟据前台设置控制时间
            await Task.Delay(SetCycleValue);
        }
        SampleTcpClientService.SetSampleInterval(1000);

        _locker.Set();
    }

    private async Task Calc(Ckbd1Entity item, Bdda1Entity bddaEntity, string xzcs, CancellationToken cancellationToken)
    {
        var begin = DateTime.Now;
        int fwz = item.StaError;//8% 默认值

        float wdmin = item.TarKpa - (item.TarKpa * fwz / 100) / 2;//计算稳定最小值
        float wdmax = item.TarKpa + (item.TarKpa * fwz / 100) / 2;//计算稳定最大值

        //while (begin.AddMinutes(item.StaTime) > DateTime.Now)//根据PID控制时间判断结束15分钟
        while (item.StableTime == null || (DateTime.Now - item.StableTime.Value).TotalMinutes < item.StaTime)
        {
            if (_isNext)
            {
                _isNext = false;
                break;
            }

            var sampleValue = SampleTcpClientService.GetValue();
            float mbyldy = (item.TarKpa + sampleValue.LowPressureVoltage1cs2) / sampleValue.LowPressureVoltage1cs1 / 1000f;//计算目标压力的压传 电压值
            var currentValue = PIDAlgorithmService.Calculate(mbyldy, float.Parse(sampleValue.LowPressureVoltage1), item.PIDKP, item.PIDKI, item.PIDKD, item.StaTime) / 1000f;
            _initializedCurrent += currentValue;
            // 把计算后的电流值发送给设备
            if (_initializedCurrent < 0.081f)
            {
                await SetCurrent($"{_initializedCurrent:F4}");
                await Task.Delay(_deviceIOInterval, cancellationToken);

                await ReadCurrentValuesAll(cancellationToken);
                await Task.Delay(_deviceIOInterval, cancellationToken);

                //// 实时电流值
                //await ReadCurrentValuesCur();
                //await Task.Delay(_deviceIOInterval);

                // 设置电流值
                await ReadSetValuesCur(cancellationToken);
                await Task.Delay(_deviceIOInterval, cancellationToken);

                // 插入数据库
                float pidcv = float.Parse(CurrentValue) * 1000f;

                if (float.TryParse(sampleValue.LowPressure1, out var v) && v > wdmin && v < wdmax)
                {
                    if (item.StableTime == null)
                    {
                        item.StableTime = DateTime.Now;
                        Ckbd1Service.UpdateStableTime(item.ID, item.StableTime);
                    }
                }
                else
                {
                    Ckbd1Service.UpdateStableTime(item.ID, null);
                    item.StableTime = null;
                }

                Log(item, bddaEntity, xzcs, sampleValue, pidcv);
            }

            if (!_isRunning)
            {
                break;
            }
        }
    }

    private void Log(Ckbd1Entity item, Bdda1Entity bddaEntity, string xzcs, SampleItem sampleValue, float pidcv)
    {
        // 保存主日志
        logService.Save(new Pidcjlog1Entity()
        {
            YID = bddaEntity.ID,
            Statistics1 = bddaEntity.SYYCCS,//已检测次数
            CPDH = bddaEntity.CPDH,
            CPBM = bddaEntity.CPBM,
            PIDOption = xzcs,//传感器名字
            PIDOptionCurrentValue = $"{pidcv}",
            BDMBYL = item.TarKpa,
            GYKP = sampleValue.Pressure,
            DYKP1 = $"{sampleValue.LowPressure1}",
            DYKP2 = sampleValue.LowPressure2,
            GYMV = sampleValue.HighPressureVoltage1,
            DYMV1 = sampleValue.LowPressureVoltage1,
            DYMV2 = sampleValue.LowPressureVoltage2,
            LLJ1 = sampleValue.Flow111,
            LLJ1LL = sampleValue.Flow1,
            LLJ1AIR = sampleValue.Flow112,
            LLJ2 = sampleValue.Flow221,
            LLJ2LL = sampleValue.Flow2,
            LLJ2AIR = sampleValue.Flow222,
            BLFMA1 = CurrentValue,
            CJTIME = DateTime.Now
        });

        _ = float.TryParse(sampleValue.LowPressure1, out var cz);
        int fwz = item.StaError;//8% 默认值
        float wdmin = item.TarKpa - (item.TarKpa * fwz / 100) / 2;//计算稳定最小值
        float wdmax = item.TarKpa + (item.TarKpa * fwz / 100) / 2;//计算稳定最大值
        // 保存低压压传1曲线
        logService1.Save(new Piddyyclog1Entity()
        {
            DYYCMBZ1 = item.TarKpa,//根据最新 目标压力 输出
            DYYCHCZ1 = cz,
            Statistics1 = bddaEntity.SYYCCS,
            WDMIN = wdmin,
            WDMAX = wdmax,
            TIME = DateTime.Now
        });
    }

    public Task Stop()
    {
        _isRunning = false;
        return Task.CompletedTask;
    }

    public Task Next()
    {
        _isNext = true;
        return Task.CompletedTask;
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    /// <param name="disposing"></param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource?.Cancel();
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
            }
            if (_readCancellationTokenSource != null)
            {
                _readCancellationTokenSource?.Cancel();
                _readCancellationTokenSource?.Dispose();
                _readCancellationTokenSource = null;
            }
            ResetValues();
            _client.Close();
            _client.Dispose();
        }
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
