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
    bool IsOpen { get; }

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
    void Close();

    /// <summary>
    /// 设置电流值
    /// </summary>
    /// <param name="presetValueCurrent"></param>
    void SetCurrent(string presetValueCurrent);

    //设置电压值
    void SetVol(string presetValueVoltage);
}
