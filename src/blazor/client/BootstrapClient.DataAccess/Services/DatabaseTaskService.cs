// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using Microsoft.Extensions.Hosting;
using PetaPoco;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

class DatabaseTaskService(IDBManager dbManager, ICan11v1 can11V1) : IHostedService
{
    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task StartAsync(CancellationToken cancellationToken)
    {
        _ = Task.Run(async () =>
        {
            while (cancellationToken is { IsCancellationRequested: false })
            {
                if (can11V1.TryTake(10, out List<Can11v1Entity> items))
                {
                    using var db = dbManager.CreateClient();
                    db.InsertBatch(items);
                }
                await Task.Delay(1000, cancellationToken);
            }
        }, cancellationToken);
        return Task.CompletedTask;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
