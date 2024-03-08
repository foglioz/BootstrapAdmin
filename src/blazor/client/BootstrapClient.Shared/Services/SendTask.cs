// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Messages;

namespace BootstrapClient.Web.Shared.Services;

class SendTask
{
    public required Fzzl1v1Entity Entity { get; init; }

    public required IServiceProvider ServiceProvider { get; init; }

    private CancellationTokenSource? _cancellationTokenSource;

    private bool _running;

    /// <summary>
    /// 发送指令方法
    /// </summary>
    public void Start()
    {
        if (_running)
        {
            return;
        }

        _running = true;
        _ = Task.Run(async () =>
        {
            _cancellationTokenSource = new CancellationTokenSource();
            if (Entity.SNAME == "快帧遥测")
            {
                await Task1ACF5A.Run(Entity, ServiceProvider, _cancellationTokenSource.Token);
            }
            else if (Entity.SNAME == "慢帧遥测")
            {
                await Task1ACF52.Run(Entity, ServiceProvider, _cancellationTokenSource.Token);
            }
            else if (Entity.SNAME == "查询包")
            {
                await Task1ACF05.Run(Entity, ServiceProvider, _cancellationTokenSource.Token);
            }
            else if (Entity.SNAME != "1")
            {
                await Task1ACF0520.Run(Entity, ServiceProvider, _cancellationTokenSource.Token);
            }
        });
        _running = false;
    }

    /// <summary>
    /// 停止发送方法
    /// </summary>
    public void Stop()
    {
        if (_cancellationTokenSource != null)
        {
            _cancellationTokenSource.Cancel();
            _cancellationTokenSource.Dispose();
            _cancellationTokenSource = null;
        }
    }
}
