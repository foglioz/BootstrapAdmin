// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using Microsoft.Extensions.Hosting;
using PetaPoco;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

class DatabaseTaskService(IDBManager dbManager, ICan11v1 can11V1, ICanlog1 canlog1,
    ICanlog2 canlog2,
    ICanlog1v5 canlog1v5,
    ICanlog1v7 canlog1v7,
    ICanlog1v9 canlog1v9,
    ICanlog2v5 canlog2v5,
    ICanlog2v7 canlog2v7,
    ICanlog2v9 canlog2v9,
    ICanlog1v8 canlog1v8,
    ICanlog1v10 canlog1v10,
    ICanlog1v11 canlog1v11,
     ICanlog2v11 canlog2v11,

    ICanyjdhsjlog canyjdhsjlog


    ) : IHostedService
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


                if (canlog1.TryTake(10, out List<Canlog1Entity> itemslog1))
                {
                    using var db = dbManager.CreateClient();
                    db.InsertBatch(itemslog1);
                }
                if (canlog2.TryTake(10, out List<Canlog2Entity> itemslog2))
                {
                    using var db = dbManager.CreateClient();
                    db.InsertBatch(itemslog2);
                }
                if (canlog1v7.TryTake(10, out List<Canlog1v7Entity> items1v7))
                {
                    using var db = dbManager.CreateClient();
                    db.InsertBatch(items1v7);
                }
                if (canlog2v7.TryTake(10, out List<Canlog2v7Entity> items2v7))
                {
                    using var db = dbManager.CreateClient();
                    db.InsertBatch(items2v7);
                }

                if (canlog1v9.TryTake(10, out List<Canlog1v9Entity> items1v9))
                {
                    using var db = dbManager.CreateClient();
                    db.InsertBatch(items1v9);
                }
                if (canlog2v9.TryTake(10, out List<Canlog2v9Entity> items2v9))
                {
                    using var db = dbManager.CreateClient();
                    db.InsertBatch(items2v9);
                }
                if (canlog1v5.TryTake(10, out List<Canlog1v5Entity> items1v5))
                {
                    using var db = dbManager.CreateClient();
                    db.InsertBatch(items1v5);
                }
                if (canlog2v5.TryTake(10, out List<Canlog2v5Entity> items2v5))
                {
                    using var db = dbManager.CreateClient();
                    db.InsertBatch(items2v5);
                }
                if (canyjdhsjlog.TryTake(1, out List<CanyjdhsjlogEntity> itemsyjdhsjlog))
                {
                    using var db = dbManager.CreateClient();
                    db.InsertBatch(itemsyjdhsjlog);
                }
                if (canlog1v8.TryTake(10, out List<Canlog1v8Entity> items1v8))
                {
                    using var db = dbManager.CreateClient();
                    db.InsertBatch(items1v8);
                }
                if (canlog1v10.TryTake(10, out List<Canlog1v10Entity> items1v10))
                {
                    using var db = dbManager.CreateClient();
                    db.InsertBatch(items1v10);
                }
                if (canlog1v11.TryTake(10, out List<Canlog1v11Entity> items1v11))
                {
                    using var db = dbManager.CreateClient();
                    db.InsertBatch(items1v11);
                }
                else if (canlog2v11.TryTake(10, out List<Canlog2v11Entity> items2v11))
                {
                    using var db = dbManager.CreateClient();
                    db.InsertBatch(items2v11);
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
