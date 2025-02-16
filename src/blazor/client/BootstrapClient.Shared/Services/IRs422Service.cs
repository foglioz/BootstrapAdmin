// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using System.Collections.Concurrent;

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// 
/// </summary>
public interface IRs422Service
{
    /// <summary>
    /// 
    /// </summary>
    ITcpClientService? GetClient(Rs422lanpz1Entity item);

    /// <summary>
    /// 
    /// </summary>
    bool IsConnected { get; }

    /// <summary>
    /// 
    /// </summary>
    Task ConnectAsync(Rs422lanpz1Entity item, string xybh, string fhsj);

    /// <summary>
    /// 
    /// </summary>
    void Disconnect(Rs422lanpz1Entity item);

    /// <summary>
    /// 
    /// </summary>
    void DisconnectAll();

    /// <summary>
    /// 
    /// </summary>
    void Send(IRs4227vEntity item);
    /// <summary>
    /// 
    /// </summary>
    void Clear();
    /// <summary>
    /// 
    /// </summary>
    void LoopSend(IRs4227vEntity item);

    /// <summary>
    /// 
    /// </summary>
    void StopLoopSend(IRs4227vEntity item);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    bool IsLoopSend(IRs4227vEntity item);
    /// <summary>
    /// 
    /// </summary>
    long Count { get; }
    /// <summary>
    /// 获得/设置 超时计数器数值
    /// </summary>
    long TimeoutCount { get; }

    /// <summary>
    /// 超时计数器归零方法
    /// </summary>
    void ResetTimeout();
}
