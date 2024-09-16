// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// ITcpClientService
/// </summary>
public interface IValveService3
{
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    Task<bool> ConnectAsync(string host, int port);

    /// <summary>
    /// 
    /// </summary>
    void Close();


    /// <summary>
    /// 打开
    /// </summary>
    Task<byte[]> SendAsync(byte[] data, Func<byte[], int> callback, CancellationToken token = default);

    /// <summary>
    /// 是否已连接
    /// </summary>
    bool IsConnected { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="data"></param>
    void ParseValvesState(byte[] data);

    /// <summary>
    /// 
    /// </summary>
    IReadOnlyDictionary<int, bool> Status { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="v"></param>
    /// <returns></returns>
    bool AddOrUpdate(int key, bool v);
}
