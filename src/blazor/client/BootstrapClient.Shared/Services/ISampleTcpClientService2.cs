// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// ITcpClientService
/// </summary>
public interface ISampleTcpClientService2
{
    /// <summary>
    /// 是否正在采集
    /// </summary>
    bool IsRunning { get; }

    /// <summary>
    /// 
    /// </summary>
    int ReceiveInterval { get; set; }

    /// <summary>
    /// 开始采集
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    void Start(Dhlllan2Entity entity);

    /// <summary>
    /// 停止采集
    /// </summary>
    void Stop();

    /// <summary>
    /// 获得当前采样值
    /// </summary>
    /// <returns></returns>
    SampleItem2 GetValue();

    /// <summary>
    /// 
    /// </summary>
    void StartLog();

    /// <summary>
    /// 
    /// </summary>
    void StopLog();
}

/// <summary>
/// 采样项目实体类
/// </summary>
public class SampleItem2
{
    /// <summary>
    /// 电压值
    /// </summary>
    public string Pressure { get; set; } = "0";

    /// <summary>
    /// 电流值
    /// </summary>
    public string Flow { get; set; } = "0";

    /// <summary>
    /// 流量值
    /// </summary>
    public string Value1 { get; set; } = "";
    /// <summary>
    /// 流量值
    /// </summary>
    public string Value2 { get; set; } = "";

    /// <summary>
    /// 气体符号
    /// </summary>
    public string? Name { get; set; }
}
