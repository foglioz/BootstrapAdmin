// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// ITcpClientService
/// </summary>
public interface IUdpClientService : IDisposable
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
    /// <returns></returns>
    void Bind(string host, int port);

    /// <summary>
    /// 异步接受数据方法
    /// </summary>
    /// <returns></returns>
    Task<List<byte>> ReceiveAsync(Func<IEnumerable<byte>, int>? callback = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 关闭连接方法
    /// </summary>
    void Close();
}
