// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using System.Collections.Concurrent;

namespace BootstrapClient.Web.Shared.Services;

class DefaultTcpClientFactory : ITcpClientFactory
{
    private readonly ConcurrentDictionary<string, ITcpClientService> _services = new();

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="ip"></param>
    /// <param name="port"></param>
    /// <returns></returns>
    public ITcpClientService GetService(string ip, int port) => _services.GetOrAdd($"{ip}:{port}", key => new DefaultTcpClientService());

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public IEnumerable<ITcpClientService> GetServices() => _services.Values;
}
