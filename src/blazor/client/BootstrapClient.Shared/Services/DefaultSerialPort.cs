// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using RJCP.IO.Ports;

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// 串口服务实现类
/// </summary>
public class DefaultSerialPortService : ISerialPortService
{
    private SerialPortStream _serialPort = default!;

    /// <summary>
    /// 发送数据方法
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    public void Send(byte[] data)
    {
        if (IsOpen)
        {
            _serialPort.Write(data);
        }
    }

    /// <summary>
    /// 接收数据方法
    /// </summary>
    /// <param name="buffer"></param>
    /// <returns></returns>
    public int Read(byte[] buffer)
    {
        var len = 0;
        if (IsOpen)
        {
            len = _serialPort.Read(buffer, 0, buffer.Length);
        }
        return len;
    }

    /// <summary>
    /// 打开串口
    /// </summary>
    /// <param name="portName"></param>
    /// <param name="baudRate"></param>
    /// <param name="parity"></param>
    public void Open(string? portName, int baudRate, Parity parity)
    {
        if (string.IsNullOrEmpty(portName))
        {
            throw new ArgumentNullException(nameof(portName));
        }

        _serialPort ??= new SerialPortStream(portName, baudRate);
        _serialPort.Parity = parity;
        _serialPort.ReadTimeout = 2000;

        if (!IsOpen)
        {
            _serialPort.Open();
        }
    }

    /// <summary>
    /// 关闭串口
    /// </summary>
    public void Close()
    {
        if (IsOpen)
        {
            _serialPort.Close();
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public bool IsOpen => _serialPort?.IsOpen ?? false;
}
