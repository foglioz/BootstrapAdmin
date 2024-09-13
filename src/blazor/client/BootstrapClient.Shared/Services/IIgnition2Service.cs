// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// 
/// </summary>
public interface IIgnition2Service
{
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    Task ConnectAsync();

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    Task DisconnectAsync();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    Task SendAsync(byte[] data);

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    Task StopAsync();

    /// <summary>
    /// 
    /// </summary>
    bool IsConnected { get; }

    /// <summary>
    /// 
    /// </summary>
    int ReceiveInterval { get; set; }

    /// <summary>
    /// 
    /// </summary>
    string? Value1 { get; set; }

    /// <summary>
    /// 
    /// </summary>
    string? Vol1 { get; set; }

    /// <summary>
    /// 
    /// </summary>
    string? Ip { get; }

    /// <summary>
    /// 
    /// </summary>
    string? Xh { get; }
}
