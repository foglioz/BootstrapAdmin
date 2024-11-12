// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace BootstrapClient.Web.Shared.Services;

class DefaultValve3Service(ILogger<DefaultValve3Service> logger) : IValveService3
{
    public bool IsConnected => _client?.IsConnected ?? false;

    private ITcpClientService? _client;

    private readonly ConcurrentDictionary<int, bool> ValveStateCache = new();

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public async Task<bool> ConnectAsync(string host, int port)
    {
        if (_client != null)
        {
            Close();
        }
        using var cts = new CancellationTokenSource(3000);
        _client = new DefaultTcpClientService(logger);
        await _client.ConnectAsync(host, port, cts.Token);
        return IsConnected;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public void Close()
    {
        ValveStateCache.Clear();

        if (_client != null)
        {
            _client.Close();
            _client.Dispose();
            _client = null;
        }
    }

    private AutoResetEvent _autoResetEvent = new(true);

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="data"></param>
    /// <param name="callback"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public async Task<byte[]> SendAsync(byte[] data, Func<byte[], int> callback, CancellationToken token = default)
    {
        _autoResetEvent.WaitOne();
        IEnumerable<byte>? result = null;
        if (_client is { IsConnected: true })
        {
            await _client.SendAsync(data, token);
            result = await _client.Receive(callback, token);
        }
        _autoResetEvent.Set();
        return result?.ToArray() ?? [];
    }

    public IReadOnlyDictionary<int, bool> Status => ValveStateCache;

    public void ParseValvesState(byte[] data)
    {
        var kzkg16all = string.Join("", data.Select(i => i.ToString("X2")));
        string binary = string.Join(string.Empty, kzkg16all.Select(c => Convert.ToString(Convert.ToInt32(c.ToString(), 16), 2).PadLeft(4, '0')));

        if (binary.Length == 88)
        {
            //氦气电磁阀1  KGBH 1
            var flag = binary.Substring(79, 1);
            ValveStateCache.AddOrUpdate(1, flag == "1", (i, v) => flag == "1");
            //氮气电磁阀1  KGBH 2
            flag = binary.Substring(78, 1);
            ValveStateCache.AddOrUpdate(2, flag == "1", (i, v) => flag == "1");
            //氪气电磁阀1  KGBH 3
             flag = binary.Substring(77, 1);
            ValveStateCache.AddOrUpdate(3, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(76, 1);
            ValveStateCache.AddOrUpdate(4, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(75, 1);
            ValveStateCache.AddOrUpdate(5, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(74, 1);
            ValveStateCache.AddOrUpdate(6, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(73, 1);
            ValveStateCache.AddOrUpdate(7, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(72, 1);
            ValveStateCache.AddOrUpdate(8, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(71, 1);
            ValveStateCache.AddOrUpdate(9, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(70, 1);
            ValveStateCache.AddOrUpdate(10, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(69, 1);
            ValveStateCache.AddOrUpdate(11, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(68, 1);
            ValveStateCache.AddOrUpdate(12, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(67, 1);
            ValveStateCache.AddOrUpdate(13, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(66, 1);
            ValveStateCache.AddOrUpdate(14, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(65, 1);
            ValveStateCache.AddOrUpdate(15, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(64, 1);
            ValveStateCache.AddOrUpdate(16, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(63, 1);
            ValveStateCache.AddOrUpdate(17, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(62, 1);
            ValveStateCache.AddOrUpdate(18, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(61, 1);
            ValveStateCache.AddOrUpdate(19, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(60, 1);
            ValveStateCache.AddOrUpdate(20, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(59, 1);
            ValveStateCache.AddOrUpdate(21, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(58, 1);
            ValveStateCache.AddOrUpdate(22, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(57, 1);
            ValveStateCache.AddOrUpdate(23, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(56, 1);
            ValveStateCache.AddOrUpdate(24, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(55, 1);
            ValveStateCache.AddOrUpdate(25, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(54, 1);
            ValveStateCache.AddOrUpdate(26, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(53, 1);
            ValveStateCache.AddOrUpdate(27, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(52, 1);
            ValveStateCache.AddOrUpdate(28, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(51, 1);
            ValveStateCache.AddOrUpdate(29, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(50, 1);
            ValveStateCache.AddOrUpdate(30, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(49, 1);
            ValveStateCache.AddOrUpdate(31, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(48, 1);
            ValveStateCache.AddOrUpdate(32, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(47, 1);
            ValveStateCache.AddOrUpdate(33, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(46, 1);
            ValveStateCache.AddOrUpdate(34, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(45, 1);
            ValveStateCache.AddOrUpdate(35, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(44, 1);
            ValveStateCache.AddOrUpdate(36, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(43, 1);
            ValveStateCache.AddOrUpdate(37, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(42, 1);
            ValveStateCache.AddOrUpdate(38, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(41, 1);
            ValveStateCache.AddOrUpdate(39, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(40, 1);
            ValveStateCache.AddOrUpdate(40, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(39, 1);
            ValveStateCache.AddOrUpdate(41, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(38, 1);
            ValveStateCache.AddOrUpdate(42, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(37, 1);
            ValveStateCache.AddOrUpdate(43, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(36, 1);
            ValveStateCache.AddOrUpdate(44, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(35, 1);
            ValveStateCache.AddOrUpdate(45, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(34, 1);
            ValveStateCache.AddOrUpdate(46, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(33, 1);
            ValveStateCache.AddOrUpdate(47, flag == "1", (i, v) => flag == "1");
            flag = binary.Substring(32, 1);
            ValveStateCache.AddOrUpdate(48, flag == "1", (i, v) => flag == "1");






        }

        ValveStateCache.GetOrAdd(-1, false);
        ValveStateCache.GetOrAdd(-2, false);
    }

    public bool AddOrUpdate(int key, bool v) => ValveStateCache.AddOrUpdate(key, v, (i, value) => v);
}
