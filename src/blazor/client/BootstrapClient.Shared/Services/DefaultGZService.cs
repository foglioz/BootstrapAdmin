// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using System.Collections.Concurrent;

namespace BootstrapClient.Web.Shared.Services;

internal class DefaultGZService<TItem>
{
    public readonly ConcurrentDictionary<string, List<TItem>> _cache = new();

    public List<TItem> GetOrAdd(string key, Func<string, List<TItem>> valueFactory) => _cache.GetOrAdd(key, valueFactory);

    public List<TItem> AddOrUpdate(string key, Func<string, List<TItem>> valueFactory) => _cache.AddOrUpdate(key, valueFactory, (key, v) => valueFactory(key));
}
