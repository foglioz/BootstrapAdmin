// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;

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
    /// <returns></returns>
    Task RunAsync(Dhsyda2Entity entity );

    /// <summary>
    /// 
    /// </summary>
    /// <param name="number"></param>
    /// <returns></returns>
    bool GetStatus(string number);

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
    string? Value1 { get; set; }

    /// <summary>
    /// 
    /// </summary>
    string? Value2 { get; set; }

  
    /// <summary>
    /// 
    /// </summary>
    string? Vol1 { get; set; }
    /// <summary>
    /// 
    /// </summary>
    string? Vol2 { get; set; }
   

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    LogMessage2? Take();
}
