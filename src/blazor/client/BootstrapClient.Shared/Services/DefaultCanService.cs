// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.Web.Core;
using System.Collections.Concurrent;

namespace BootstrapClient.Web.Shared.Services;

class DefaultCanService(ICanlanpz1 lanConfigService) : ICanService
{
    private readonly ConcurrentDictionary<string, ITcpClientService> _clients = new();

    public ITcpClientService? GetClient(string ip, int port)
    {
        ITcpClientService? client;
        _clients.TryGetValue($"{ip}:{port}", out client);
        return client;
    }

    public async Task ConnectAsync(string ip, int port)
    {
        var client = _clients.GetOrAdd($"{ip}:{port}", key => new DefaultTcpClientService());
        if (!client.IsConnected)
        {
            await client.ConnectAsync(ip, port);
        }
    }

    public void Disconnect(string ip, int port)
    {
        if (_clients.TryGetValue($"{ip}:{port}", out var client))
        {
            client.Close();
        }
    }

    public void DisconnectAll()
    {

    }
}
