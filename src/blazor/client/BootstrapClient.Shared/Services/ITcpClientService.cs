// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// ITcpClientService
/// </summary>
public interface ITcpClientService : IDisposable
{
    /// <summary>
    /// 
    /// </summary>
    bool IsConnected { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="host"></param>
    /// <param name="port"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task ConnectAsync(string host, int port, CancellationToken cancellationToken = default);

    /// <summary>
    /// 异步发送数据方法
    /// </summary>
    /// <returns></returns>
    Task SendAsync(string data, CancellationToken cancellationToken = default);

    /// <summary>
    /// 异步发送数据方法
    /// </summary>
    /// <returns></returns>
    Task SendAsync(byte[] buffer, CancellationToken cancellationToken = default);

    /// <summary>
    /// 异步接受数据方法
    /// </summary>
    /// <returns></returns>
    Task<IEnumerable<byte>> Receive(Func<byte[], int>? callback = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 异步接受数据方法
    /// </summary>
    /// <returns></returns>
    byte[] ReadExactly(int length);

    /// <summary>
    /// 获得/设置 超时计数器数值
    /// </summary>
    long TimeoutCount { get; }

    /// <summary>
    /// 超时计数器归零方法
    /// </summary>
    void ResetTimeout();

    /// <summary>
    /// 关闭连接方法
    /// </summary>
    void Close();
}
