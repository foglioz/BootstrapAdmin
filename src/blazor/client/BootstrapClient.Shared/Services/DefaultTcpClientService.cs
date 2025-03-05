// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using Microsoft.Extensions.Logging;
using System.Net.Sockets;
using System.Text;

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// Tcp Client 服务
/// </summary>
class DefaultTcpClientService(ILogger logger) : ITcpClientService
{
    private TcpClient? _client;

    /// <summary>
    /// 
    /// </summary>
    public bool IsConnected => _client?.Connected ?? false;

    /// <summary>
    /// 异步连接主机方法
    /// </summary>
    /// <param name="host"></param>
    /// <param name="port"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task ConnectAsync(string host, int port, CancellationToken cancellationToken = default)
    {
        if (!IsConnected)
        {
            Dispose(true);

            // 创建Socket
            _client = new TcpClient();

            // 建立连接
            await _client.ConnectAsync(host, port, cancellationToken);
        }
    }

    /// <summary>
    /// 异步发送数据方法
    /// </summary>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public async Task SendAsync(string data, CancellationToken cancellationToken = default)
    {
        // 发送数据
        var buffer = Encoding.ASCII.GetBytes(data);
        await SendAsync(buffer, cancellationToken);
    }

    /// <summary>
    /// 异步发送数据方法
    /// </summary>
    /// <returns></returns>
    public async Task SendAsync(byte[] buffer, CancellationToken cancellationToken = default)
    {
        if (_client == null)
        {
            throw new InvalidOperationException("Tcp 链接未建立，请先调用 ConnectAsync 方法");
        }

        // 发送数据
        var stream = _client.GetStream();

        try
        {
            using var cts = new CancellationTokenSource(2000);
            var token = CancellationTokenSource.CreateLinkedTokenSource(cts.Token, cancellationToken);
            await stream.WriteAsync(buffer, token.Token);
        }
        catch (OperationCanceledException) { }
        catch (Exception) { }
    }

    /// <summary>
    /// 异步接受数据方法
    /// </summary>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public Task<IEnumerable<byte>> Receive(Func<byte[], int>? callback = null, CancellationToken cancellationToken = default)
    {
        if (_client == null)
        {
            throw new InvalidOperationException("Tcp 链接未建立，请先调用 ConnectAsync 方法");
        }

        // 设置超时时间 2000 毫秒
        _client.ReceiveTimeout = 2000;

        // 接数据
        var stream = _client.GetStream();
        var buffer = new byte[1024];
        var data = new List<byte>();
        var count = 0;

        while (_client.Connected)
        {
            try
            {
                var len = stream.Read(buffer, 0, 1024);

                if (len == 0)
                {
                    // 读取到 0 字节表示设备断开连接
                    logger.LogError($"{DateTime.Now} 断开连接 {_client.Client.LocalEndPoint} - {_client.Client.RemoteEndPoint}");
                    break;
                }

                var payload = new byte[len];
                Buffer.BlockCopy(buffer, 0, payload, 0, len);
                data.AddRange(payload);

                if (callback == null && payload.Count(i => i == 0x0A) > 1)
                {
                    logger.LogError($"{DateTime.Now} 粘包 {_client.Client.LocalEndPoint} - {_client.Client.RemoteEndPoint}");
                    break;
                }

                int index;
                if (callback != null)
                {
                    index = callback([.. data]);
                }
                else
                {
                    // 使用内置逻辑 0x0D 是结束符
                    index = data.IndexOf(0x0D);
                }
                if (index > -1)
                {
                    // 查找接受到的数据是否包含 0x0A 字节
                    // 包含时读取完所有数据
                    count = index;
                    break;
                }
            }
            catch (Exception)
            {
                //logger.LogError($"{DateTime.Now} 粘包 {_client.Client.LocalEndPoint} - {_client.Client.RemoteEndPoint}");
                break;
            }
        }

        return Task.FromResult(data.Take(count));
    }

    public byte[] ReadExactly(int length)
    {
        if (_client == null)
        {
            throw new InvalidOperationException("Tcp 链接未建立，请先调用 ConnectAsync 方法");
        }

        // 接数据
        var stream = _client.GetStream();
        stream.ReadTimeout = 2000;
        var buffer = new byte[length];

        if (_client.Connected)
        {
            try
            {
                stream.ReadExactly(buffer, 0, length);
            }
            catch (IOException ex)
            {
                buffer = [];
                if (ex.InnerException is SocketException socketEx && socketEx.SocketErrorCode == SocketError.TimedOut)
                {
                    TimeoutCount++;
                }
            }
        }

        return buffer;
    }

    /// <summary>
    /// 获得/设置 超时计数器数值
    /// </summary>
    public long TimeoutCount { get; private set; }

    /// <summary>
    /// 超时计数器归零方法
    /// </summary>
    public void ResetTimeout()
    {
        TimeoutCount = 0;
    }

    /// <summary>
    /// 关闭连接方法
    /// </summary>
    public void Close()
    {
        _client?.Close();
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    /// <param name="disposing"></param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _client?.Close();
            _client?.Dispose();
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
