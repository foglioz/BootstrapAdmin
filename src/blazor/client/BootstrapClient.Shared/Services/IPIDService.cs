// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// 
/// </summary>
public interface IPIDService : IDisposable
{
    /// <summary>
    /// 链路是否已连接
    /// </summary>
    bool IsConnected { get; }

    /// <summary>
    /// 电源是否已打开
    /// </summary>
    bool? IsOpen { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="host"></param>
    /// <param name="port"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task ConnectAsync(string host, int port, CancellationToken cancellationToken = default);

    /// <summary>
    /// 关闭连接方法
    /// </summary>
    void Disconnect();

    /// <summary>
    /// 打开端口
    /// </summary>
    Task Open();

    /// <summary>
    /// 关闭端口
    /// </summary>
    Task Close();

    /// <summary>
    /// 
    /// </summary>
    [NotNull]
    string? CurrentValue { get; set; }

    /// <summary>
    /// 
    /// </summary>
    string? VoltageValue { get; set; }

    /// <summary>
    /// 
    /// </summary>
    string? CurrentSetValue { get; set; }

    /// <summary>
    /// 
    /// </summary>
    string? VoltageSetValue { get; set; }

    /// <summary>
    /// 
    /// </summary>
    int SetCycleValue { get; set; }

    /// <summary>
    /// 设置电流值
    /// </summary>
    /// <param name="presetValueCurrent"></param>
    Task SetCurrent(string presetValueCurrent);


    /// <summary>
    /// 设置电流值 手动设置
    /// </summary>
    /// <param name="presetValueCurrent"></param>
    Task SetCurrentM(string presetValueCurrent);


    /// <summary>
    /// 
    /// </summary>
    /// <param name="voltageVoltage"></param>
    //设置电压值
    Task SetVol(string voltageVoltage);

    /// <summary>
    /// 进行 PID 计算
    /// </summary>
    /// <returns></returns>
    Task Run(string calibrationId, string sensorName, int msId, Action callback);

    /// <summary>
    /// 是否正在计日志
    /// </summary>
    bool IsLogging { get; }

    /// <summary>
    /// 开始计日志
    /// </summary>
    /// <param name="calibrationId"></param>
    /// <param name="sensorName"></param>
    ///  /// <param name="msId"></param>
    /// <returns></returns>
    Task Log(string calibrationId, string sensorName, int msId);

    /// <summary>
    /// 结束计日志
    /// </summary>
    /// <returns></returns>
    Task StopLog();

    /// <summary>
    /// 停止 PID 计算
    /// </summary>
    /// <returns></returns>
    Task Stop();

    /// <summary>
    /// 下一个 PID 计算
    /// </summary>
    /// <returns></returns>
    Task Next();

    /// <summary>
    /// 是否正在计算
    /// </summary>
    bool IsRunning { get; }
}
