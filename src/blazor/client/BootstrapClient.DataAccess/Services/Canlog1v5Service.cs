// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;
using System.Collections.Concurrent;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Canlog1v5Service : ICanlog1v5
{
    /// <summary>
    /// 
    /// </summary>
    private readonly BlockingCollection<Canlog1v5Entity> _logQueue = new(new ConcurrentQueue<Canlog1v5Entity>());
    /// <summary>
    /// 
    /// </summary>

    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Canlog1v5Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Canlog1v5Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Canlog1v5Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Canlog1v5Entity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Canlog1v5Entity>(sql);
    }

    public bool SaveAsync(Canlog1v5Entity item)
    {
        
        return _logQueue.TryAdd(item);
    }

    public bool TryTake(int count, out List<Canlog1v5Entity> items)
    {
        items = [];
        while (items.Count < count)
        {
            if (_logQueue.TryTake(out var item))
            {
                items.Add(item);
            }
            else
            {
                break;
            }
        }
        return items.Count > 0;
    }




    public bool SaveAsync1(Canlog1v5Entity items)
    {
        

        using var db = DBManager.CreateClient();
        db.Save(items);       
        return true;
    }

    public bool DeleteAll()
    {
        using var db = DBManager.CreateClient();
        db.Execute("TRUNCATE TABLE CANAPIDQ5LOG");
        return true;
    }



    public bool DeleteAsync(IEnumerable<Canlog1v5Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }
}
