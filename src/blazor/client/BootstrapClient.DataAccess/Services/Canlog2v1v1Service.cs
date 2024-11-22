// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;
using System.Collections.Concurrent;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Canlog2v1v1Service : ICanlog2v1v1
{
    /// <summary>
    /// 
    /// </summary>
    private readonly BlockingCollection<Canlog2v1v1Entity> _logQueue = new(new ConcurrentQueue<Canlog2v1v1Entity>());

    /// <summary>
    /// 
    /// </summary>

    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Canlog2v1v1Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Canlog2v1v1Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Canlog2v1v1Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Canlog2v1v1Entity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Canlog2v1v1Entity>(sql);
    }

    public bool SaveAsync(Canlog2v1v1Entity item)
    {
        return _logQueue.TryAdd(item);
    }

    public bool TryTake(int count, out List<Canlog2v1v1Entity> itemslog2)
    {
        itemslog2 = [];
        while (itemslog2.Count < count)
        {
            if (_logQueue.TryTake(out var item))
            {
                itemslog2.Add(item);
            }
            else
            {
                break;
            }
        }
        return itemslog2.Count > 0;
    }
    public bool DeleteAll()
    {
        using var db = DBManager.CreateClient();
        db.Execute("TRUNCATE TABLE CANAPIDSLOG");
        return true;
    }

    public bool SaveAsync1(Canlog2v1v1Entity items)
    {
        

        using var db = DBManager.CreateClient();
        db.Save(items);       
        return true;
    }


    public bool DeleteAsync(IEnumerable<Canlog2v1v1Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }
}
