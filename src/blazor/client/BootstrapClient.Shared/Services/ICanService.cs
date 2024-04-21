// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using System.Collections.Concurrent;

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// 
/// </summary>
public interface ICanService
{
    /// <summary>
    /// 
    /// </summary>
    ITcpClientService? GetClient(string ip, int port);

    /// <summary>
    /// 
    /// </summary>
    Task ConnectAsync(string ip, int port);

    /// <summary>
    /// 
    /// </summary>
    void Disconnect(string ip, int port);

    /// <summary>
    /// 
    /// </summary>
    void DisconnectAll();
}
