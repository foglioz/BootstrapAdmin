// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using RJCP.IO.Ports;

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// 串口服务接口
/// </summary>
public interface ISerialPortService
{
    /// <summary>
    /// 发送数据方法
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    void Send(byte[] data);
    /// <summary>
    /// 接收数据方法
    /// </summary>
    /// <param name="buffer"></param>
    /// <returns></returns>
    int Read(byte[] buffer);

    /// <summary>
    /// 打开串口
    /// </summary>
    /// <param name="portName"></param>
    /// <param name="baudRate"></param>
    /// <param name="parity">奇偶校验位设置</param>
    void Open(string? portName, int baudRate, Parity parity);

    /// <summary>
    /// 关闭串口
    /// </summary>
    public void Close();

    /// <summary>
    /// 端口是否已打开
    /// </summary>
    public bool IsOpen { get; }
}
