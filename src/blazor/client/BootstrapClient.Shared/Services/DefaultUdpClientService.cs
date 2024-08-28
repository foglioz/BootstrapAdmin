// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Sockets;

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// Tcp Client 服务
/// </summary>
class DefaultUdpClientService(ILogger logger) : IUdpClientService
{
    private Socket? _server;

    /// <summary>
    /// 
    /// </summary>
    public bool IsConnected { get; private set; }

    /// <summary>
    /// 异步连接主机方法
    /// </summary>
    /// <param name="host"></param>
    /// <param name="port"></param>
    /// <returns></returns>
    public void Bind(string host, int port)
    {
        Dispose(true);

        // 创建Socket
        _server = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

        // 建立连接
        _server.Bind(new IPEndPoint(IPAddress.Parse(host), port));
    }

    /// <summary>
    /// 异步接受数据方法
    /// </summary>
    /// <returns></returns>
    public async Task<List<byte>> ReceiveAsync(Func<IEnumerable<byte>, int>? callback = null, CancellationToken cancellationToken = default)
    {
        var data = new List<byte>();
        if (_server != null)
        {
            var buffer = new byte[1024];
            var segment = new ArraySegment<byte>(buffer);
            var len = await _server.ReceiveAsync(segment);
            if (len > 0)
            {
                var payload = buffer.Take(len);
                if (callback != null)
                {
                    len = callback(payload);
                    if (len > 0)
                    {
                        data.AddRange(payload.Take(len));
                    }
                }
            }
        }
        return data;
    }

    /// <summary>
    /// 关闭连接方法
    /// </summary>
    public void Close()
    {
        if (_server != null)
        {
            _server.Shutdown(SocketShutdown.Both);
            _server.Close();
            _server.Dispose();
            _server = null;
        }
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    /// <param name="disposing"></param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            Close();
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
