// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;

namespace BootstrapClient.Web.Shared.Services;

internal class SerialPortItem
{
    public required Mnfztxcs1Entity Entity { get; init; }

    public required ISerialPortService SerialPortService { get; init; }
}
