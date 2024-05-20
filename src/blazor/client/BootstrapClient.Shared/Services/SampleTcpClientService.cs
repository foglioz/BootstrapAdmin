// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Shared.Utils;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Text;

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// 压力流量计采集服务
/// </summary>
class SamplesTcpClientService(ILogger<SamplesTcpClientService> logger) : ISampleTcpClientService, IDisposable
{
    private CancellationTokenSource? _cancellationTokenSource;

    private CancellationTokenSource? _reConnectTokenSource;

    private SampleItem _sampleItem = new();

    public bool IsRunning { get; private set; }

    private int _sampleInterval = 2000;

    private readonly ConcurrentDictionary<string, ITcpClientService> _clientCache = new();

    public void Start(List<Bdtxszlan1Entity> entities)
    {
        if (IsRunning)
        {
            return;
        }

        IsRunning = true;
        _cancellationTokenSource = new();
        foreach (var entity in entities)
        {
            var data = entity.CXZZL;
            var sblx = entity.SBLX;
            var cs1 = entity.CS1;
            var cs2 = entity.CS2;
            var cs3 = entity.CS3;
            var cs4 = entity.CS4;
            var cs5 = entity.CS5;
            var cs6 = entity.CS6;
            var dybc = entity.DYBC;

            if (!string.IsNullOrEmpty(data))
            {
                _ = Task.Run(async () =>
                {
                    var buffer = MessageHelper.ConvertFromHexString(data);
                    var key = entity.DEVICENAME;
                    var client = new DefaultTcpClientService(logger);
                    _clientCache.TryAdd(key, client);

                    // 重连逻辑
                    _reConnectTokenSource = new CancellationTokenSource();
                    while (_reConnectTokenSource is { IsCancellationRequested: false })
                    {
                        try
                        {
                            await ConnectAsync(client, entity.IPADD, entity.PORT, _cancellationTokenSource.Token);
                            await Task.Delay(600);

                            if (client.IsConnected)
                            {
                                await LoopFetchAsync(client, buffer, key, cs1, cs2, cs3, cs4, cs5, cs6, dybc, _cancellationTokenSource.Token);
                            }
                            else
                            {
                                // 2 秒后重试链接
                                await Task.Delay(2000, _reConnectTokenSource.Token);
                            }
                        }
                        catch (OperationCanceledException) { }
                    }
                });
            }
        }
    }

    private async Task ConnectAsync(ITcpClientService client, string host, int port, CancellationToken token)
    {
        using var tokenSource = new CancellationTokenSource(600);
        var connectTokenSource = CancellationTokenSource.CreateLinkedTokenSource(token, tokenSource.Token);
        try
        {
            await client.ConnectAsync(host, port, connectTokenSource.Token);
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            logger.LogError(ex, "ConnectAsync");
        }
    }

    private async Task LoopFetchAsync(ITcpClientService client, byte[] buffer, string key, string cs1, string cs2, string cs3, string cs4, string cs5, string cs6, string dybc, CancellationToken token)
    {
        if (key == "压力传感器")
        {
            await client.SendAsync(buffer, token);
        }

        while (!token.IsCancellationRequested)
        {
            if (key == "压力传感器" && _pressureValue < 0.9)
            {
                await client.SendAsync(Encoding.ASCII.GetBytes($"AS{_pressureValue}\r"), token);
            }
            else
            {
                await client.SendAsync(buffer, token);
            }

            var receiveData = await client.Receive(d => Check(key, d), token);
            if (receiveData.Any())
            {
                UpdateValue(key, cs1, cs2, cs3, cs4, cs5, cs6, dybc, [.. receiveData]);
                await Task.Delay(_sampleInterval, token);
            }
            else
            {
                logger.LogError($"{DateTime.Now} 未收到任何数据 {key}");
                await Task.Delay(1300);
            }
        }
    }

    private static int Check(string key, byte[] data)
    {
        var index = 0;
        if (key == "压力传感器" || key == "流量计1" || key == "流量计2")
        {
            index = data.ToList().IndexOf(0x0D);
        }
        else if (key == "真空变送器")
        {
            index = data.Length >= 7 ? 7 : -1;
        }
        else if (key == "AD1 AD2 AD3高压压传采集")
        {
            index = data.Length >= 54 ? 54 : -1;
        }
        return index;
    }

    private void UpdateValue(string deviceName, string cs1, string cs2, string cs3, string cs4, string cs5, string cs6, string dybc, byte[] data)
    {
        //返回数据包
        if (deviceName == "流量计1")
        {
            var segs = Encoding.ASCII.GetString(data).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            _sampleItem.Flow1 = segs.Length >= 4 ? segs[4] : "0";
            _sampleItem.Flow111 = segs.Length >= 1 ? segs[1] : "0";
            _sampleItem.Flow112 = segs.Length >= 5 ? segs[5] : "气体";
        }
        else if (deviceName == "流量计2")
        {
            var segs = Encoding.ASCII.GetString(data).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            _sampleItem.Flow2 = segs.Length >= 4 ? segs[4] : "0";
            _sampleItem.Flow221 = segs.Length >= 1 ? segs[1] : "0";
            _sampleItem.Flow222 = segs.Length >= 5 ? segs[5] : "气体";
        }
        else if (deviceName == "压力传感器")
        {
            var segs = Encoding.ASCII.GetString(data).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            _sampleItem.Pressure = segs.Length >= 1 ? segs[1] : "0";
            _sampleItem.SettingPressure = segs.Length >= 2 ? segs[2] : "0";
        }
        else if (deviceName == "真空变送器")
        {
            var segs = MessageHelper.ConvertToString(data);
            var binary = String.Join(String.Empty, segs.Select(c => Convert.ToString(Convert.ToInt32(c.ToString(), 16), 2).PadLeft(4, '0')));
            string segs1 = binary.Substring(32, 8);

            int segs1binary32 = Convert.ToInt32(segs1.ToString(), 2);
            var segs2 = binary.Substring(24, 8);
            string fh = "+";
            if (segs2 == "11111111")
            {
                fh = "-";
            }
            else
            {
                fh = "+";
            }
            var segs22 = binary.Substring(24, 8);
            //var segs2binary32 = Convert.ToString(Convert.ToInt16(segs22.ToString(), 2));
            var segs2binary32 = Convert.ToString(Convert.ToInt32(segs22.ToString(), 2).ToString("X2"));
            var zhcs = fh + segs2binary32;
            float gcln = 0;
            if (zhcs == "+05")
            {
                gcln = (float)segs1binary32 * 10000f;
            }
            else if (zhcs == "+04")
            {
                gcln = (float)segs1binary32 * 1000f;
            }
            else if (zhcs == "+03")
            {
                gcln = (float)segs1binary32 * 100f;
            }
            else if (zhcs == "+02")
            {
                gcln = (float)segs1binary32 * 10f;
            }
            else if (zhcs == "+01")
            {
                gcln = (float)segs1binary32 * 1f;
            }
            else if (zhcs == "+00")
            {
                gcln = (float)segs1binary32 / 10f;
            }

            else if (zhcs == "-FF")
            {
                gcln = (float)segs1binary32 / 100f;
            }

            string gcln1 = $"{gcln}";
            _sampleItem.Pump = gcln1;

        }
        else if (deviceName == "AD1 AD2 AD3高压压传采集")
        {
            float y1 = (data[34] * 256 + data[35]) * 5 / 3;

            float y2 = (data[38] * 256 + data[39]) * 5 / 3;
            float y3 = (data[42] * 256 + data[43]) * 5 / 3;

            //var segs1 = MessageHelper.ConvertToString(data);//数据获得
            //float shangyiciHighPressureVoltage1 = float.Parse(_sampleItem.HighPressureVoltage1);//获得最后一次的数据
            //string binary = String.Join(String.Empty, segs1.Select(c => Convert.ToString(Convert.ToInt32(c.ToString(), 16), 2).PadLeft(4, '0')));//格式化数据2进制



            //for (int index = 0; index < segString.Length; index += 2)
            //{
            //    data.Append(Convert.ToString(Convert.ToInt32(segString.Substring(index, 2), 16), 2).PadLeft(8, '0'));
            //}

            //string binary24 = binary.Substring(24, 16);//取得高压参数


            //int segs1binary32 = Convert.ToInt32(binary24.ToString(), 2);//
            float gcln = y1;//采集电压值
            float gcln1 = 0;
            float canshu1 = float.Parse(cs1);//数据库里面的参数1
            float canshu2 = float.Parse(cs2);//数据库里面的参数2
            float dybcnew = float.Parse(dybc);//修补电源误差校准

            float gyyl = 0;
            if (gcln == 0)
            {
                gcln1 = 0;
            }
            else
            {
                gcln1 = (float)gcln / 1000f + dybcnew;
                gyyl = (float)canshu1 * gcln1 - canshu2;
            }

            _sampleItem.HighPressureVoltage1 = $"{gcln1:F4}";
            _sampleItem.HighPressure1 = $"{gyyl:F4}";

            //低压压传1
            //string binary242 = y2;
            //int segs1binary322 = Convert.ToInt32(binary242.ToString(), 2);
            float gcln2 = y2;//采集电压值
            float gcln12 = 0;
            float canshu12 = float.Parse(cs3);//低压斜率
            float canshu22 = float.Parse(cs4);//低压截距
            float gyyl2 = 0;
            if (gcln2 == 0)
            {
                gcln12 = gcln2;
            }
            else
            {
                gcln12 = (float)gcln2 / 1000f + dybcnew;//采集电压值
                gyyl2 = (canshu12 * gcln12) * 1000f - canshu22;
            }

            _sampleItem.LowPressureVoltage1 = $"{gcln12:F4}";
            _sampleItem.LowPressure1 = $"{gyyl2:F4}";
            _sampleItem.LowPressureVoltage1dybc = dybc;
            _sampleItem.LowPressureVoltage1cs1 = canshu12;
            _sampleItem.LowPressureVoltage1cs2 = canshu22;

            //低压压传2
            //string binary243 = binary.Substring(56, 16);
            //int segs1binary323 = Convert.ToInt32(binary243.ToString(), 2);
            float gcln3 = y3;
            float gcln13 = 0;
            float gyyl3 = 0;
            float canshu13 = float.Parse(cs5);
            float canshu23 = float.Parse(cs6);

            if (gcln3 == 0)
            {
                gcln13 = gcln3;
            }
            else
            {
                gcln13 = (float)gcln3 / 1000f + dybcnew;
                gyyl3 = (canshu13 * gcln13) * 1000f - canshu23;
            }

            _sampleItem.LowPressureVoltage2 = $"{gcln13:F4}";
            _sampleItem.LowPressure2 = $"{gyyl3:F4}";
            _sampleItem.LowPressureVoltage2dybc = dybc;
            _sampleItem.LowPressureVoltage2cs1 = canshu13;
            _sampleItem.LowPressureVoltage2cs2 = canshu23;
        }
    }

    public void Stop()
    {
        IsRunning = false;
        Dispose(true);
        _sampleItem = new();
    }

    public SampleItem GetValue() => _sampleItem;

    private float _pressureValue = 0;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="pressureValue"></param>
    /// <returns></returns>
    public void SetPressure(string pressureValue)
    {
        if (float.TryParse(pressureValue, out var v) && v <= 0.8 && v >= 0.0000)
        {
            _pressureValue = v;
        }
        else
        {
            _pressureValue = 0;
        }
    }

    private float _CurrentValue = 0;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="CurrentValue"></param>
    /// <returns></returns>
    public void SetCurrent(string CurrentValue)
    {
        if (float.TryParse(CurrentValue, out var v) && v <= 0.08 && v >= 0.0000)
        {
            _CurrentValue = v;
        }
        else
        {
            _CurrentValue = 0;
        }
    }

    private float _voltageValue = 0;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="VoltageValue"></param>
    /// <returns></returns>
    public void SetVoltage(string VoltageValue)
    {
        if (float.TryParse(VoltageValue, out var v) && v <= 24 && v >= 0.0000)
        {
            _voltageValue = v;
        }
        else
        {
            _voltageValue = 0;
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="interval"></param>
    public void SetSampleInterval(int interval = 1000) => _sampleInterval = interval;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="disposing"></param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_reConnectTokenSource != null)
            {
                _reConnectTokenSource.Cancel();
                _reConnectTokenSource.Dispose();
                _reConnectTokenSource = null;
            }

            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
                _cancellationTokenSource.Dispose();
                _cancellationTokenSource = null;
            }

            foreach (var client in _clientCache.Values)
            {
                client.Close();
                client.Dispose();
            }
        }
    }

    /// <summary>
    /// 销毁资源
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
