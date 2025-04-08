// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using System.Net;
using System.Net.Sockets;

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// Tcp Client 服务
/// </summary>
class DefaultUdpClientService : IUdpClientService
{
    private Socket? _server;

    /// <summary>
    /// 
    /// </summary>
    public bool IsRunning { get; private set; }

    private CancellationTokenSource? _udpCancellationTokenSource;

    /// <summary>
    /// 异步连接主机方法
    /// </summary>
    /// <param name="host"></param>
    /// <param name="port"></param>
    /// <returns></returns>
    public void Start(string host, int port)
    {
        if (IsRunning)
        {
            return;
        }

        Dispose(true);

        // 创建Socket
        _server = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

        // 建立连接
        _server.Bind(new IPEndPoint(IPAddress.Parse(host), port));

        IsRunning = true;

        Task.Run(async () =>
        {

            _udpCancellationTokenSource ??= new();
            while (_udpCancellationTokenSource is { IsCancellationRequested: false })
            {
                var segment = new ArraySegment<byte>(new byte[128]);
                var len = await _server.ReceiveAsync(segment);
                if (len > 0)
                {
                    if (segment[len - 1] == 0xFF)
                    {
                        _data = new byte[len];
                        Array.Copy(segment.ToArray(), _data, len);
                    }
                }
            }
            _data = [];
        });
    }

    private byte[] _data = [];

    public UdpDeviceItem GetData(Bdtxszlan2Entity item)
    {
        return ParseData(item, _data);
    }



    private static UdpDeviceItem ParseData(Bdtxszlan2Entity item, byte[] data)
    {
        UdpDeviceItem ret = new();
        if (item != null && data.Length > 50)
        {
            float y1 = (data[34] * 256 + data[35]) * 5 / 3;
            float y2 = (data[38] * 256 + data[39]) * 5 / 3;
            float y3 = (data[42] * 256 + data[43]) * 5 / 3;



            //高压压传1
            float gcln = (y1 * float.Parse(item.ADGY1K)) + float.Parse(item.ADGY1B);//采集电压值
            float gcln1 = 0;
            float canshu1 = float.Parse(item.CS1);//数据库里面的参数1
            float canshu2 = float.Parse(item.CS2);//数据库里面的参数2
            float dybcnew = float.Parse(item.DYBC);//修补电源误差校准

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

            ret.HighPressureVoltage1 = $"{gcln1:F4}";
            ret.HighPressure1 = $"{gyyl:F4}";

            //低压压传1
            float gcln2 = (y2 * float.Parse(item.ADGY2K)) + float.Parse(item.ADGY2B);//采集电压值
            float gcln12 = 0;
            float canshu12 = float.Parse(item.CS3);//低压斜率
            float canshu22 = float.Parse(item.CS4);//低压截距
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

            ret.LowPressureVoltage1 = $"{gcln12:F4}";
            ret.LowPressure1 = $"{gyyl2:F4}";
            ret.LowPressureVoltage1dybc = item.DYBC;
            ret.LowPressureVoltage1cs1 = canshu12;
            ret.LowPressureVoltage1cs2 = canshu22;

            //低压压传2

            float gcln3 = (y3 * float.Parse(item.ADGY3K)) + float.Parse(item.ADGY3B);
            float gcln13 = 0;
            float gyyl3 = 0;
            float canshu13 = float.Parse(item.CS5);
            float canshu23 = float.Parse(item.CS6);

            if (gcln3 == 0)
            {
                gcln13 = gcln3;
            }
            else
            {
                gcln13 = (float)gcln3 / 1000f + dybcnew;
                gyyl3 = (canshu13 * gcln13) * 1000f - canshu23;
            }

            ret.LowPressureVoltage2 = $"{gcln13:F4}";
            ret.LowPressure2 = $"{gyyl3:F4}";
            ret.LowPressureVoltage2dybc = item.DYBC;
            ret.LowPressureVoltage2cs1 = canshu13;
            ret.LowPressureVoltage2cs2 = canshu23;
        }
        return ret;
    }

    /// <summary>
    /// 关闭连接方法
    /// </summary>
    public void Stop()
    {
        if (_udpCancellationTokenSource is { IsCancellationRequested: false })
        {
            _udpCancellationTokenSource.Cancel();
            _udpCancellationTokenSource.Dispose();
            _udpCancellationTokenSource = null;
        }

        if (_server != null)
        {
            _server.Shutdown(SocketShutdown.Both);
            _server.Close();
            _server.Dispose();
            _server = null;
        }

        IsRunning = false;
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    /// <param name="disposing"></param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            Stop();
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

/// <summary>
/// 
/// </summary>
public class UdpDeviceItem
{


    /// <summary>
    /// 高压电压值
    /// </summary>
    public string HighPressureVoltage1 { get; set; } = "0";
    /// <summary>
    /// 高压压力值 Mpa
    /// </summary>
    public string HighPressure1 { get; set; } = "0";
    /// <summary>
    /// 低压压力值1 Kpa
    /// </summary>
    public string LowPressure1 { get; set; } = "0";

    /// <summary>
    /// 低压压力值2 Kpa
    /// </summary>
    public string LowPressure2 { get; set; } = "0";

    /// <summary>
    /// 低压电压值1
    /// </summary>
    public string LowPressureVoltage1 { get; set; } = "0";

    /// <summary>
    /// 低压电压值1电源补偿
    /// </summary>
    public string LowPressureVoltage1dybc { get; set; } = "0";


    /// <summary>
    /// 低压电压值1电源参数1
    /// </summary>
    public float LowPressureVoltage1cs1 { get; set; } = 0f;
    /// <summary>
    /// 低压电压值1电源参数2
    /// </summary>
    public float LowPressureVoltage1cs2 { get; set; } = 0f;


    /// <summary>
    /// 低压电压值2
    /// </summary>
    public string LowPressureVoltage2 { get; set; } = "0";

    /// <summary>
    /// 低压电压值2电源补偿
    /// </summary>
    public string LowPressureVoltage2dybc { get; set; } = "0";

    /// <summary>
    /// 低压电压值2电源参数1
    /// </summary>
    public float LowPressureVoltage2cs1 { get; set; } = 0f;

    /// <summary>
    /// 低压电压值2电源参数2
    /// </summary>
    public float LowPressureVoltage2cs2 { get; set; } = 0f;
}
