// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// ITcpClientService
/// </summary>
public interface ISampleTcpClientService
{
    /// <summary>
    /// 是否正在采集
    /// </summary>
    bool IsRunning { get; }

    /// <summary>
    /// 开始采集
    /// </summary>
    /// <param name="entities"></param>
    /// <returns></returns>
    void Start(List<Bdtxszlan1Entity> entities);

    /// <summary>
    /// 停止采集
    /// </summary>
    void Stop();

    /// <summary>
    /// 获得当前采样值
    /// </summary>
    /// <returns></returns>
    SampleItem GetValue();
}

/// <summary>
/// 采样项目实体类
/// </summary>
public class SampleItem
{
    /// <summary>
    /// 压力值
    /// </summary>
    public string Pressure { get; set; } = "0";

    /// <summary>
    /// 流量值1
    /// </summary>
    public string Flow1 { get; set; } = "0";

    /// <summary>
    /// 流量值2
    /// </summary>
    public string Flow2 { get; set; } = "0";

    /// <summary>
    /// 真空泵值
    /// </summary>
    public string Pump { get; set; } = "0";

    /// <summary>
    /// 真空泵值
    /// </summary>
    public string Pressure1 { get; set; } = "0";
}

