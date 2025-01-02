// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;
using System.Collections.Concurrent;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Canlog1v8v1Service : ICanlog1v8v1
{
    /// <summary>
    /// 
    /// </summary>
    private readonly BlockingCollection<Canlog1v8v1Entity> _logQueue = new(new ConcurrentQueue<Canlog1v8v1Entity>());

    /// <summary>
    /// 
    /// </summary>

    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Canlog1v8v1Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Canlog1v8v1Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Canlog1v8v1Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Canlog1v8v1Entity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Canlog1v8v1Entity>(sql);
    }

    public bool TryTake(int count, out List<Canlog1v8v1Entity> itemslog1v8)
    {
        itemslog1v8 = [];
        while (itemslog1v8.Count < count)
        {
            if (_logQueue.TryTake(out var item))
            {
                itemslog1v8.Add(item);
            }
            else
            {
                break;
            }
        }
        return itemslog1v8.Count > 0;
    }




    public bool SaveAsync(Canlog1v8v1Entity item)
    {
        return _logQueue.TryAdd(item);
    }
    public bool SaveAsync1(Canlog1v8v1Entity items)
    {


        using var db = DBManager.CreateClient();
        db.Save(items);
        return true;
    }
    public bool DeleteAll()
    {
        using var db = DBManager.CreateClient();
        db.Execute("TRUNCATE TABLE CANAPIDQ8LOG");
        return true;
    }


    public bool DeleteAsync(IEnumerable<Canlog1v8v1Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }
}
