// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Utils;
using Microsoft.Extensions.Logging;

namespace BootstrapClient.Web.Shared.Services;

class DefaultPIDService(
    ISampleTcpClientService SampleTcpClientService,
    IPIDAlgorithmService PIDAlgorithmService,
    IUdpClientFactory UdpClientFactory,
    IBdtxszlan2 Bdtxszlan2,
    ICkbd1 Ckbd1Service,
    IBdda1 Bdda1Service,
    IBdms MsService,
    IPidcjlog1 logService,
    IPiddyyclog1 logService1,
    IBdlllog1 Bdlllog1Service,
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
    /// <summary>
    /// SetCycleValue  设置控制周期200ms
    /// </summary>
    public int SetCycleValue { get; set; } = 50;

    public bool IsRunning => _isRunning;

    private readonly int _deviceIOInterval = 200;

    private CancellationTokenSource? _cancellationTokenSource;
    private CancellationTokenSource? _readCancellationTokenSource;

    private IUdpClientService _udpClientService = default!;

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
            await ReadStatus(cancellationToken);
        }
        catch (OperationCanceledException) { }
    }

    private async Task ReadStatus(CancellationToken cancellationToken)
    {
        await _client.SendAsync(MessageHelper.GetBytes(":OUTP1?\r"));

        //读取电源是否打开输出
        var buffer = await Read(cancellationToken);
        if (buffer == "ON")
        {
            IsOpen = true;

            try
            {
                // 设置电流值
                await ReadSetValuesCur(cancellationToken);

                // 设置电压
                await ReadSetValuesVol(cancellationToken);

                // 实时电流值
                await ReadCurrentValuesCur(cancellationToken);

                // 实时电压
                await ReadCurrentValuesVol(cancellationToken);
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
        CurrentValue = await Read(cancellationToken);
    }

    private async Task ReadCurrentValuesCur2(CancellationToken cancellationToken)
    {
        // 读取实时值电流
        await Task.Delay(150);
        await _client.SendAsync(MessageHelper.GetBytes(":MEAS1:CURR?\r"));

        await Task.Delay(50);
        CurrentValue = await Read(cancellationToken);
    }


    private async Task ReadCurrentValuesVol(CancellationToken cancellationToken)
    {
        // 读取实时值电压
        await _client.SendAsync(MessageHelper.GetBytes(":MEAS1:VOLT?\r"));
        VoltageValue = await Read(cancellationToken);
    }

    private async Task ReadSetValuesCur(CancellationToken cancellationToken)
    {
        // 读取设置值电流:SOUR1:VOLT?

        await _client.SendAsync(MessageHelper.GetBytes(":SOUR1:CURR?\r"));

        CurrentSetValue = await Read(cancellationToken);

    }

    private async Task ReadSetValuesCur2(CancellationToken cancellationToken)
    {
        // 读取设置值电流:SOUR1:VOLT?
        await Task.Delay(100);
        await _client.SendAsync(MessageHelper.GetBytes(":SOUR1:CURR?\r"));
        await Task.Delay(100);
        CurrentSetValue = await Read(cancellationToken);

    }



    private async Task ReadSetValuesVol(CancellationToken cancellationToken)
    {
        // 读取设置值电压
        await _client.SendAsync(MessageHelper.GetBytes(":SOUR1:VOLT?\r"));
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

        await SetCurrent($"0.0000");//初始化设置电流

        await SetVol($"24.000");//初始化设置电压

        //读取设置电流
        await ReadSetValuesCur(CancellationToken.None);

        //await Task.Delay(200);
        // 实时电流值
        await ReadCurrentValuesCur(CancellationToken.None);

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


            //读取设置电流
            await ReadSetValuesCur(CancellationToken.None);

            // 实时电流值
            await ReadCurrentValuesCur(CancellationToken.None);

            // 实时电压
            await ReadCurrentValuesVol(CancellationToken.None);
        }
    }


    public async Task SetCurrentM(string presetValueCurrent)
    {
        if (float.TryParse(presetValueCurrent, out var value))
        {
            if (value >= 0 && value < 0.081)
            {

                await _client.SendAsync(MessageHelper.GetBytes($":SOUR1:CURR {presetValueCurrent}\r"));


            }


            //读取设置电流
            await ReadSetValuesCur(CancellationToken.None);

            // 实时电流值
            await ReadCurrentValuesCur2(CancellationToken.None);

            // 实时电压
            await ReadCurrentValuesVol(CancellationToken.None);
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
            // 实时电流值
            await ReadCurrentValuesCur(CancellationToken.None);

            // 实时电压
            await ReadCurrentValuesVol(CancellationToken.None);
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

    public bool IsLogging { get; private set; }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="calibrationId"></param>
    /// <param name="sensorName"></param>
    /// <param name="msId"></param>
    /// <returns></returns>
    /// PID自动控制 
    public async Task Log(string calibrationId, string sensorName, int msId)
    {
        //var item = Ckbd1Service.GetAll().Find(i => i.DAID == calibrationId);
        //var item = Ckbd1Service.GetAll();
        //if (item == null)
        //{
        //    return;
        //}

        // 获得标定档案数据
        var bddaEntity = Bdda1Service.GetAll().Find(i => $"{i.CPDH}-{i.CPBM}" == calibrationId);

        if (bddaEntity == null)
        {
            return;
        }

        if (IsLogging)
        {
            return;
        }

        IsLogging = true;

        // 获得标定模式数据
        var bdmsEntity = MsService.GetAll().Find(i => i.ID == msId);

        float msylbcz = bdmsEntity.TarPreComKpa;

        string msmc = bdmsEntity.MSMC;


        // 数据库标定次数 +1
        bddaEntity.SYYCCS += 1;

        Bdda1Service.Save(bddaEntity);

        // 传感器名称
        var xzcs = sensorName;

        Ckbd1Service.Truncate1();//初始化曲线历史数据


        var updItems = Bdtxszlan2.GetAll();
        var updItem = updItems.Find(i => i.YXX);
        if (updItem == null)
        {
            return;
        }

        _udpClientService = UdpClientFactory.GetService(updItem.IPADD, updItem.PORT);

        SampleTcpClientService.SetSampleInterval(SetCycleValue);

        _logCancellationTokenSource ??= new();
        while (_logCancellationTokenSource is { IsCancellationRequested: false })
        {
            try
            {
                var sampleValue = SampleTcpClientService.GetValue();//获取压传值通过服务
                var udpDeviceValue = _udpClientService.GetData(updItem);


                //计算压传压力

                //高压压传1
                float gcln = float.Parse(udpDeviceValue.HighPressureVoltage1);//采集电压值
                float gcln1 = 0;
                float canshu1 = float.Parse(bddaEntity.CS1);//数据库里面的参数1
                float canshu2 = float.Parse(bddaEntity.CS2);//数据库里面的参数2
                float dybcnew = float.Parse(bddaEntity.DYBC);//修补电源误差校准

                float gyyl = 0;
                if (gcln == 0)
                {
                    gcln1 = 0;
                }
                else
                {
                    gcln1 = (float)gcln + dybcnew;
                    gyyl = (float)canshu1 * gcln1 - canshu2;
                }
                float HighPressure1 = gyyl;

                //低压压传1
                float gclnL1 = float.Parse(udpDeviceValue.LowPressureVoltage1);//采集电压值
                float gcln1L1 = 0;
                float canshu1L1 = float.Parse(bddaEntity.CS3);//数据库里面的参数3
                float canshu2L1 = float.Parse(bddaEntity.CS4);//数据库里面的参数4
                float dybcnewL1 = float.Parse(bddaEntity.DYBC);//修补电源误差校准

                float gyylL1 = 0;
                if (gclnL1 == 0)
                {
                    gclnL1 = 0;
                }
                else
                {
                    gclnL1 = (float)gclnL1 + dybcnewL1;
                    gyylL1 = (canshu1L1 * gclnL1) * 1000f - canshu2L1;
                }
                float LowPressure1 = gyylL1;

                //低压压传2

                float gclnL2 = float.Parse(udpDeviceValue.LowPressureVoltage2);//采集电压值
                float gcln1L2 = 0;
                float canshu1L2 = float.Parse(bddaEntity.CS5);//数据库里面的参数3
                float canshu2L2 = float.Parse(bddaEntity.CS6);//数据库里面的参数4
                float dybcnewL2 = float.Parse(bddaEntity.DYBC);//修补电源误差校准

                float gyylL2 = 0;
                if (gclnL2 == 0)
                {
                    gclnL2 = 0;
                }
                else
                {
                    gclnL2 = (float)gclnL2 + dybcnewL2;
                    gyylL2 = (canshu1L2 * gclnL2) * 1000f - canshu2L2;
                }
                float LowPressure2 = gyylL2;

                // 获取回采电流值
                await ReadCurrentValuesCur(_logCancellationTokenSource.Token);
                Log2(bddaEntity, xzcs, sampleValue, udpDeviceValue, CurrentValue, msmc, HighPressure1, LowPressure1, LowPressure2);//获取比例阀电流值


                await Task.Delay(SetCycleValue, _logCancellationTokenSource.Token);
            }
            catch (OperationCanceledException) { }
        }

        IsLogging = false;
    }

    private CancellationTokenSource? _logCancellationTokenSource;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public Task StopLog()
    {
        _logCancellationTokenSource?.Cancel();
        _logCancellationTokenSource?.Dispose();
        _logCancellationTokenSource = null;
        IsLogging = false;
        return Task.CompletedTask;
    }



    public async Task Run(string calibrationId, string sensorName, int msId, Action callback)
    {
        var items = Ckbd1Service.GetAll();

        if (!string.IsNullOrEmpty(calibrationId))
        {
            items = items.Where(i => i.DAID == calibrationId.ToString()).ToList();
        }
        if (items.Count == 0)
        {
            return;
        }

        // 获得标定档案数据
        var bddaEntity = Bdda1Service.GetAll().Find(i => $"{i.CPDH}-{i.CPBM}" == calibrationId);

        if (bddaEntity == null)
        {
            return;
        }

        if (_isRunning)
        {
            return;
        }

        var updItems = Bdtxszlan2.GetAll();//获取所有压力采集设备
        var updItem = updItems.Find(i => i.YXX);//获取有效的压力采集设备
        if (updItem == null)
        {
            return;
        }

        _locker.Reset();

        _isRunning = true;

        // 获得标定模式数据
        var bdmsEntity = MsService.GetAll().Find(i => i.ID == msId);

        float msylbcz = bdmsEntity.TarPreComKpa;

        string msmc = bdmsEntity.MSMC;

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

        //打开电源
        if (IsOpen is not true)
        {
            await Open();
        }

        _udpClientService = UdpClientFactory.GetService(updItem.IPADD, updItem.PORT);//创建连接

        SampleTcpClientService.SetSampleInterval(SetCycleValue);//PID控制时间 

        _initializedCurrent = 0.035f;//初始默认值电流

        Ckbd1Service.Truncate1();//初始化曲线历史数据

        // 开始计算
        foreach (var item in items)
        {
            if (item.StartTime == null)
            {
                item.StartTime = DateTime.Now;
                Ckbd1Service.SaveAsync(item);
            }

            await Calc(item, bddaEntity, xzcs, updItem, CancellationToken.None, msylbcz, msmc);//计算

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

        _isRunning = false;

        await Stop();

        callback();
    }

    private async Task Calc(Ckbd1Entity item, Bdda1Entity bddaEntity, string xzcs, Bdtxszlan2Entity deviceItem, CancellationToken cancellationToken, float msylbcz, string msmc)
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

            var sampleValue = SampleTcpClientService.GetValue();//获取压传值通过服务

            var udpDeviceValue = _udpClientService.GetData(deviceItem);//获取压传值通过服务  老的方式是这里获得


            //计算压传压力


            //高压压传1
            float gcln = float.Parse(udpDeviceValue.HighPressureVoltage1);//采集电压值
            float gcln1 = 0;
            float canshu1 = float.Parse(bddaEntity.CS1);//数据库里面的参数1
            float canshu2 = float.Parse(bddaEntity.CS2);//数据库里面的参数2
            float dybcnew = float.Parse(bddaEntity.DYBC);//修补电源误差校准

            float gyyl = 0;
            if (gcln == 0)
            {
                gcln1 = 0;
            }
            else
            {
                gcln1 = (float)gcln + dybcnew;
                gyyl = (float)canshu1 * gcln1 - canshu2;
            }
            float HighPressure1 = gyyl;

            //低压压传1

            float gclnL1 = float.Parse(udpDeviceValue.LowPressureVoltage1);//采集电压值
            float gcln1L1 = 0;
            float canshu1L1 = float.Parse(bddaEntity.CS3);//数据库里面的参数3
            float canshu2L1 = float.Parse(bddaEntity.CS4);//数据库里面的参数4
            float dybcnewL1 = float.Parse(bddaEntity.DYBC);//修补电源误差校准

            float gyylL1 = 0;
            if (gclnL1 == 0)
            {
                gclnL1 = 0;
            }
            else
            {
                gclnL1 = (float)gclnL1 + dybcnewL1;
                gyylL1 = (canshu1L1 * gclnL1) * 1000f - canshu2L1;
            }
            float LowPressure1 = gyylL1;


            //低压压传2

            float gclnL2 = float.Parse(udpDeviceValue.LowPressureVoltage2);//采集电压值
            float gcln1L2 = 0;
            float canshu1L2 = float.Parse(bddaEntity.CS5);//数据库里面的参数3
            float canshu2L2 = float.Parse(bddaEntity.CS6);//数据库里面的参数4
            float dybcnewL2 = float.Parse(bddaEntity.DYBC);//修补电源误差校准

            float gyylL2 = 0;
            if (gclnL2 == 0)
            {
                gclnL2 = 0;
            }
            else
            {
                gclnL2 = (float)gclnL2 + dybcnewL2;
                gyylL2 = (canshu1L2 * gclnL2) * 1000f - canshu2L2;
            }
            float LowPressure2 = gyylL2;




            //float mbyldy = (item.TarKpa + udpDeviceValue.LowPressureVoltage1cs2) / udpDeviceValue.LowPressureVoltage1cs1 / 1000f;//计算目标压力的压传 电压值
            float mbyldy = (item.TarKpa + msylbcz + udpDeviceValue.LowPressureVoltage1cs2) / udpDeviceValue.LowPressureVoltage1cs1 / 1000f;//计算目标压力的压传 电压值V


            //var currentValue = PIDAlgorithmService.Calculate(mbyldy, float.Parse(udpDeviceValue.LowPressureVoltage1), item.PIDKP, item.PIDKI, item.PIDKD, item.StaTime) / 1000f;//之前的PID 20250303
            //var currentValue = PIDAlgorithmService.Calculate(mbyldy, float.Parse(udpDeviceValue.LowPressureVoltage1), item.PIDKP, item.PIDKI, item.PIDKD, item.StaTime) / 1000f;//
            var currentValue = PIDAlgorithmService.Calculate(item.TarKpa + msylbcz, LowPressure1, item.PIDKP, item.PIDKI * 100000f, item.PIDKD * 100000f, SetCycleValue) / 1000f;// (udpDeviceValue.LowPressure1) 获取低压1压传值Kpa 

            //_initializedCurrent += currentValue;//累加计算 电流 A

            _initializedCurrent = currentValue;//不累加计算 电流 A


            // 把计算后的电流值发送给设备
            if (_initializedCurrent < 0.081f)
            {
                if (_initializedCurrent < 0.001)
                {
                    await SetCurrent($"{0.001}");
                }
                else
                {

                    await SetCurrent($"{_initializedCurrent:F4}");
                }
                //await Task.Delay(_deviceIOInterval, cancellationToken);

                await ReadCurrentValuesAll(cancellationToken);
                //await Task.Delay(_deviceIOInterval, cancellationToken);

                //// 实时电流值
                //await ReadCurrentValuesCur();
                //await Task.Delay(_deviceIOInterval);

                // 设置电流值
                await ReadSetValuesCur(cancellationToken);

                // 插入数据库
                float pidcv = float.Parse(CurrentValue) * 1000f;

                string dyyl1 = $"{LowPressure1}";

                if (float.TryParse(dyyl1, out var v) && v > wdmin && v < wdmax) //判断是否稳态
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

                Log1(item, bddaEntity, xzcs, sampleValue, pidcv, udpDeviceValue, msmc, HighPressure1, LowPressure1, LowPressure2);
            }

            if (!_isRunning)
            {
                break;
            }
        }
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="items"></param>
    /// <param name="bddaEntity"></param>
    /// <param name="xzcs"></param>
    /// <param name="sampleValue"></param>
    /// <param name="pidcv"></param>
    /// <param name="udpDeviceValue"></param>
    ///<param name="msmc"></param>
    ///<param name="HighPressure1"></param>
    ///<param name="LowPressure1"></param>
    ///<param name="LowPressure2"></param>
    /// 自动PID存储
    private void Log1(Ckbd1Entity item, Bdda1Entity bddaEntity, string xzcs, SampleItem sampleValue, float pidcv, UdpDeviceItem udpDeviceValue, string msmc, float HighPressure1, float LowPressure1, float LowPressure2)
    {

        _ = float.TryParse(udpDeviceValue.LowPressure1, out var cz);
        int fwz = item.StaError;//8% 默认值
        float wdmin = item.TarKpa - (item.TarKpa * fwz / 100) / 2;//计算稳定最小值
        float wdmax = item.TarKpa + (item.TarKpa * fwz / 100) / 2;//计算稳定最大值

        // 保存主日志 PID 计算
        logService.Save(new Pidcjlog1Entity()
        {
            YID = $"{bddaEntity.CPDH}-{bddaEntity.CPBM}",
            Statistics1 = bddaEntity.SYYCCS,//已检测次数
            MSMC = msmc,//标定名称
            CPDH = bddaEntity.CPDH,
            CPBM = bddaEntity.CPBM,
            PIDOption = xzcs,//传感器名字
            PIDOptionCurrentValue = $"{pidcv}",
            BDMBYL = item.TarKpa,
            BDMBYLWC = $"{item.StaError}",
            BDMBYLMAX = $"{wdmax}",
            BDMBYLMIN = $"{wdmin}",
            KP = item.PIDKP,
            KI = item.PIDKI,
            KD = item.PIDKD,
            GYKP = $"{HighPressure1}",
            DYKP1 = $"{LowPressure1}",
            DYKP2 = $"{LowPressure2}",
            GYMV = udpDeviceValue.HighPressureVoltage1,
            DYMV1 = $"{float.Parse(udpDeviceValue.LowPressureVoltage1) * 1000f}",
            DYMV2 = $"{float.Parse(udpDeviceValue.LowPressureVoltage2) * 1000f}",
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
            DYYCMBZ1 = item.TarKpa,//根据最新 目标压力 输出
            DYYCHCZ1 = LowPressure1,
            Statistics1 = bddaEntity.SYYCCS,
            WDMIN = wdmin,
            WDMAX = wdmax,
            TIME = DateTime.Now
        });

        Bdlllog1Service.Save(new Bdlllog1Entity()
        {
            LLJZ = sampleValue.Flow1,//根据最流量计 流量值
            LLJQT = sampleValue.Flow112,//根据流量计 获取气体值
            TIME = DateTime.Now
        });
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    /// <param name="bddaEntity"></param>
    /// <param name="xzcs"></param>
    /// <param name="sampleValue"></param>
    /// <param name="udpDeviceValue"></param>
    /// <param name="currentValue"></param>
    /// <param name="msmc"></param>
    ///<param name="HighPressure1"></param>
    ///<param name="LowPressure1"></param>
    ///<param name="LowPressure2"></param>
    /// 手动存储
    private void Log2(Bdda1Entity bddaEntity, string xzcs, SampleItem sampleValue, UdpDeviceItem udpDeviceValue, string currentValue, string msmc, float HighPressure1, float LowPressure1, float LowPressure2)
    {

        _ = float.TryParse(udpDeviceValue.LowPressure1, out var cz);
        int fwz = 20;//8% 默认值
        float wdmin = LowPressure1 - (LowPressure1 * fwz / 100) / 2;//计算稳定最小值
        float wdmax = LowPressure1 + (LowPressure1 * fwz / 100) / 2;//计算稳定最大值

        // 保存主日志 记录数据
        logService.Save(new Pidcjlog1Entity()
        {
            YID = $"{bddaEntity.CPDH}-{bddaEntity.CPBM}",
            Statistics1 = bddaEntity.SYYCCS,//已检测次数
            MSMC = msmc,//标定名称
            CPDH = bddaEntity.CPDH,
            CPBM = bddaEntity.CPBM,
            BDMBYL = LowPressure1,
            BDMBYLWC = $"{fwz}",
            BDMBYLMAX = $"{wdmax}",
            BDMBYLMIN = $"{wdmin}",
            PIDOption = xzcs,//传感器名字
            PIDOptionCurrentValue = currentValue,
            GYKP = $"{HighPressure1}",
            DYKP1 = $"{LowPressure1}",
            DYKP2 = $"{LowPressure2}",
            GYMV = udpDeviceValue.HighPressureVoltage1,
            DYMV1 = $"{float.Parse(udpDeviceValue.LowPressureVoltage1) * 1000f}",
            DYMV2 = $"{float.Parse(udpDeviceValue.LowPressureVoltage2) * 1000f}",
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
            DYYCMBZ1 = LowPressure1,//根据最新 目标压力 输出
            DYYCHCZ1 = LowPressure1,
            Statistics1 = bddaEntity.SYYCCS,
            WDMIN = wdmin,
            WDMAX = wdmax,
            TIME = DateTime.Now
        });
        // 保存流量1曲线
        Bdlllog1Service.Save(new Bdlllog1Entity()
        {
            LLJZ = sampleValue.Flow1,//根据最流量计 流量值
            LLJQT = sampleValue.Flow112,//根据流量计 获取气体值
            TIME = DateTime.Now
        });
    }

    public async Task Stop()
    {
        _isRunning = false;
        await Task.Delay(500);
        await Close();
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
