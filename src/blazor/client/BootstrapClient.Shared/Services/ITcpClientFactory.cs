// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// 串口通讯工厂接口
/// </summary>
public interface ITcpClientFactory
{
    /// <summary>
    /// 获得串口通讯服务
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    ITcpClientService GetService(string ip, int port);

    /// <summary>
    /// 获得所有串口服务
    /// </summary>
    /// <returns></returns>
    IEnumerable<ITcpClientService> GetServices();
}
