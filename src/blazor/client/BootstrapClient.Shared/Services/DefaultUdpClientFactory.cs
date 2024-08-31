// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace BootstrapClient.Web.Shared.Services;

class DefaultUdpClientFactory : IUdpClientFactory
{
    private readonly ConcurrentDictionary<string, IUdpClientService> _services = new();

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="ip"></param>
    /// <param name="port"></param>
    /// <returns></returns>
    public IUdpClientService GetService(string ip, int port)
    {
        var client = _services.GetOrAdd($"{ip}:{port}", key => new DefaultUdpClientService());
        return client;
    }
}
