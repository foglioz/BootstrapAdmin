// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// ITcpClientService
/// </summary>
public interface IUdpClientService : IDisposable
{
    /// <summary>
    /// 
    /// </summary>
    bool IsRunning { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="host"></param>
    /// <param name="port"></param>
    /// <returns></returns>
    void Start(string host, int port);

    /// <summary>
    /// 
    /// </summary>
    void Stop();

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    UdpDeviceItem GetData(Bdtxszlan2Entity item);
}
