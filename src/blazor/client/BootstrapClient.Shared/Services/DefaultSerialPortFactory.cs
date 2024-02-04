// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using System.Collections.Concurrent;

namespace BootstrapClient.Web.Shared.Services;

class DefaultSerialPortFactory : ISerialPortFactory
{
    private readonly ConcurrentDictionary<string, ISerialPortService> _services = new();

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public ISerialPortService GetService(string id) => _services.GetOrAdd(id, key => new DefaultSerialPortService());

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public IEnumerable<ISerialPortService> GetServices() => _services.Values;
}
