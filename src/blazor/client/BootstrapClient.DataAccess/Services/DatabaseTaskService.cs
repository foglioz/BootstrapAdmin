// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using Microsoft.Extensions.Hosting;
using PetaPoco;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

class DatabaseTaskService(IDBManager dbManager, ICan11v1 can11V1, ICanlog1v5 canlog1v5, ICanlog1 canlog1) : IHostedService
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
                if (canlog1v5.TryTake(10, out List<Canlog1v5Entity> items1v5))
                {
                    using var db = dbManager.CreateClient();
                    db.InsertBatch(items1v5);
                }
                if (canlog1.TryTake(10, out List<Canlog1Entity> itemslog1))
                {
                    using var db = dbManager.CreateClient();
                    db.InsertBatch(itemslog1);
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
