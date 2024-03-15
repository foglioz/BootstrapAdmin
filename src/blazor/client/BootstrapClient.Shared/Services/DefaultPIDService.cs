// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using System.Text;

namespace BootstrapClient.Web.Shared.Services;

class DefaultPIDService : IPIDService
{
    private readonly ITcpClientService _client = new DefaultTcpClientService();

    /// <summary>
    /// 
    /// </summary>
    public bool IsConnected => _client.IsConnected;

    public bool IsOpen { get; private set; }

    /// <summary>
    /// 异步连接主机方法
    /// </summary>
    /// <param name="host"></param>
    /// <param name="port"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task ConnectAsync(string host, int port, CancellationToken cancellationToken = default)
    {
        Dispose(true);

        await _client.ConnectAsync(host, port, cancellationToken);
    }

    public void SetCurrent(string presetValueCurrent)
    {
        if (float.TryParse(presetValueCurrent, out var value))
        {

        }
    }

    public void SetVol(string presetValueVoltage)
    {
        if (float.TryParse(presetValueVoltage, out var vol))
        {

        }
    }

    public void Close()
    {
        IsOpen = false;
        _client.Close();
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    /// <param name="disposing"></param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _client.Close();
            _client.Dispose();
        }
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
