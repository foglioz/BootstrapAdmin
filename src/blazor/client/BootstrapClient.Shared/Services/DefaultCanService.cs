// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.Web.Core;
using System.Collections.Concurrent;

namespace BootstrapClient.Web.Shared.Services;

class DefaultCanService(ICanlanpz1 lanConfigService) : ICanService
{
    private readonly ConcurrentDictionary<string, ITcpClientService> _clients = new();

    public bool IsConnected => _clients.Count > 0 && _clients.All(i => i.Value.IsConnected);

    public void Start()
    {

    }

    public void Stop()
    {

    }
}
