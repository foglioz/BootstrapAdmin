// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;
using System.Collections.Concurrent;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Canlog2v7Service : ICanlog2v7
{
    /// <summary>
    /// 
    /// </summary>
    private readonly BlockingCollection<Canlog2v7Entity> _logQueue = new(new ConcurrentQueue<Canlog2v7Entity>());

    /// <summary>
    /// 
    /// </summary>

    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Canlog2v7Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Canlog2v7Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Canlog2v7Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Canlog2v7Entity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Canlog2v7Entity>(sql);
    }

    public bool SaveAsync(Canlog2v7Entity item)
    {
        return _logQueue.TryAdd(item);
    }

    public bool TryTake(int count, out List<Canlog2v7Entity> itemslog2v7)
    {
        itemslog2v7 = [];
        while (itemslog2v7.Count < count)
        {
            if (_logQueue.TryTake(out var item))
            {
                itemslog2v7.Add(item);
            }
            else
            {
                break;
            }
        }
        return itemslog2v7.Count > 0;
    }
    public bool DeleteAll()
    {
        using var db = DBManager.CreateClient();
        db.Execute("TRUNCATE TABLE CANAPIDS7LOG");
        return true;
    }

    public bool SaveAsync1(Canlog2v7Entity items)
    {


        using var db = DBManager.CreateClient();
        db.Save(items);
        return true;
    }


    public bool DeleteAsync(IEnumerable<Canlog2v7Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }
}
