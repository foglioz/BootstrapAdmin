// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;

namespace BootstrapClient.Web.Shared.Services;

class SendTask
{
    public required Fzzl1v1Entity Entity { get; init; }

    public required ISerialPortFactory SerialPortFactory { get; init; }

    public void Start()
    {

    }

    /// <summary>
    /// 停止发送方法
    /// </summary>
    public void Stop()
    {

    }
}
