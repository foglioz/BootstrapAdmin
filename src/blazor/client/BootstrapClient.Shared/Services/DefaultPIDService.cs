// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Utils;

namespace BootstrapClient.Web.Shared.Services;

class DefaultPIDService(
    ISampleTcpClientService SampleTcpClientService,
    IPIDAlgorithmService PIDAlgorithmService,
    ICkbd1 Ckbd1Service,
    IBdda1 Bdda1Service,
    IPidcjlog1 logService,
    IPiddyyclog1 logService1) : IPIDService
{
    private readonly ITcpClientService _client = new DefaultTcpClientService();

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

    public int SetCycleValue { get; set; } = 1000;

    private int _loopInterval = 1000;

    private CancellationTokenSource? _cancellationTokenSource;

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
        await _client.ConnectAsync(host, port, cancellationToken);
        await Task.Delay(_loopInterval);

        await ReadSetValuesCur();
        await Task.Delay(_loopInterval);

        await ReadSetValuesVol();
        await Task.Delay(_loopInterval);

        // Loop
        _ = Task.Run(async () =>
        {
            _cancellationTokenSource = new();
            while (_cancellationTokenSource is { IsCancellationRequested: false })
            {

                // 查询是否打开
                if (!_isRunning)
                {
                    await ReadStatus();
                    await Task.Delay(_loopInterval);

                    await ReadValues();
                    await Task.Delay(_loopInterval);
                }

                await Task.Delay(_loopInterval);
            }
        }, cancellationToken);
    }

    private async Task ReadStatus()
    {
        await _client.SendAsync(MessageHelper.GetBytes(":OUTP1?\r"));

        //读取电源是否打开输出
        var buffer = await Read();
        if (buffer == "ON")
        {
            IsOpen = true;
            await ReadValues();
        }
        else if (buffer == "OFF")
        {
            IsOpen = false;
        }
    }

    private async Task ReadValues()
    {
        // 读取实时值电流
        await _client.SendAsync(MessageHelper.GetBytes(":MEAS1:CURR?\r"));
        CurrentValue = await Read();
        await Task.Delay(_loopInterval);

        // 读取实时值电压
        await _client.SendAsync(MessageHelper.GetBytes(":MEAS1:VOLT?\r"));
        VoltageValue = await Read();
        await Task.Delay(_loopInterval);

        await ReadSetValuesVol();
        await Task.Delay(_loopInterval);

        await ReadSetValuesCur();
    }

    private async Task ReadSetValuesCur()
    {
        // 读取设置值电流:SOUR1:VOLT?
        await _client.SendAsync(MessageHelper.GetBytes(":SOUR1:CURR?\r"));

        CurrentSetValue = await ReadSet();
    }

    private async Task ReadSetValuesVol()
    {
        // 读取设置值电压
        await _client.SendAsync(MessageHelper.GetBytes(":SOUR1:VOLT?\r"));

        VoltageSetValue = await ReadSet();
    }

    private async Task<string> Read()
    {
        var buffer = await _client.Receive(d =>
        {
            return d.ToList().IndexOf(0x0A);
        });
        return MessageHelper.GetString(buffer).TrimEnd('\r');
    }

    private async Task<string> ReadSet()
    {
        var buffer = await _client.Receive(d =>
        {
            return d.ToList().IndexOf(0x0A);
        });
        return MessageHelper.GetString(buffer).TrimEnd('\r');
    }

    public async Task Open()
    {
        await Task.Delay(100);
        await SetCurrent($"0.00");//初始化设置电流
        await Task.Delay(100);
        await SetVol($"24.00");//初始化设置电压
        //await Task.Delay(50);
        //await ReadSetValuesCur();
        //await ReadSetValuesVol();

        //await Task.Delay(200);//等待响应，考虑前面的轮询服务是否可以
        //await ReadValues();
        await _client.SendAsync(MessageHelper.GetBytes(":OUTP1 1\r"));

        IsOpen = true;
    }

    public async Task Close()
    {
        await _client.SendAsync(MessageHelper.GetBytes(":OUTP1 0\r"));
        //await ReadStatus();
        //await ReadSetValuesVol();
        //await ReadSetValuesCur();
        CurrentValue = "0";
        VoltageValue = "0";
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
        VoltageValue = "";
        CurrentValue = "";
        CurrentSetValue = "";
        VoltageSetValue = "";
        IsOpen = false;
        _client.Close();
    }

    private bool _isRunning;

    private static readonly ManualResetEvent _locker = new(true);

    private double _initializedCurrent = 0;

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

        // 进入运行模式
        if (!_locker.WaitOne(800))
        {
            return;
        }

        _isRunning = true;

        // 数据库标定次数 +1
        bddaEntity.SYYCCS += 1;

        Bdda1Service.Save(bddaEntity);

        // 传感器名称
        var xzcs = sensorName;

        //打开电源
        await Open();

        SampleTcpClientService.SetSampleInterval(SetCycleValue);

        _initializedCurrent = 0;

        // 开始计算
        foreach (var item in items)
        {
            await Calc(item, bddaEntity, xzcs);

            if (!_isRunning)
            {
                break;
            }

            //跟据前台设置控制时间
            await Task.Delay(SetCycleValue);
        }
        SampleTcpClientService.SetSampleInterval(1000);
    }

    private async Task Calc(Ckbd1Entity item, Bdda1Entity bddaEntity, string xzcs)
    {
        var begin = DateTime.Now;

        while (begin.AddMinutes(item.StaTime) > DateTime.Now)//根据PID控制时间判断结束15分钟
        {
            var sampleValue = SampleTcpClientService.GetValue();
            float mbyldy = (item.TarKpa + sampleValue.LowPressureVoltage1cs2) / sampleValue.LowPressureVoltage1cs1 / 1000f;//计算目标压力的压传 电压值
            var currentValue = PIDAlgorithmService.Calculate(mbyldy, float.Parse(sampleValue.LowPressureVoltage1), item.PIDKP, item.PIDKI, item.PIDKD, item.StaTime) / 100f;
            _initializedCurrent += currentValue;
            // 把计算后的电流值发送给设备
            if (_initializedCurrent < 0.081f)
            {
                var szdlz = ($"{_initializedCurrent:F4}");
                await SetCurrent($"{_initializedCurrent:F4}");
                await ReadValues();

                // 插入数据库
                float pidcv = float.Parse(CurrentValue) * 1000f;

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

        // 保存低压压传1曲线
        logService1.Save(new Piddyyclog1Entity()
        {

            DYYCMBZ1 = $"{item.TarKpa}",
            DYYCHCZ1 = $"{sampleValue.LowPressure1}",
            TIME = DateTime.Now
        });
    }

    public Task Stop()
    {
        _isRunning = false;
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
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = null;
            CurrentValue = "0";
            VoltageValue = "0";
            CurrentSetValue = "0";
            VoltageSetValue = "0";
            _client.Close();
            _client.Dispose();
        }
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
