// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;
using System.Collections.Concurrent;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Can11v1Service : ICan11v1
{
    /// <summary>
    /// 
    /// </summary>
    private readonly BlockingCollection<Can11v1Entity> _logQueue = new(new ConcurrentQueue<Can11v1Entity>());

    /// <summary>
    /// 
    /// </summary>

    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Can11v1Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Can11v1Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Can11v1Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Can11v1Entity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Can11v1Entity>(sql);
    }

    public bool SaveAsync(Can11v1Entity item)
    {
        return _logQueue.TryAdd(item);
    }

    public bool TryTake(int count, out List<Can11v1Entity> items)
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


    public bool DeleteAsync(IEnumerable<Can11v1Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }

    public bool DeleteAll()
    {
        using var db = DBManager.CreateClient();
        db.Execute("TRUNCATE TABLE canlog");
        return true;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public List<Can11v1Entity> GetItemsById(int id, string zlmc, string xyid)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Can11v1Entity>("select top 10 * from CANLOG where YID = @0 and XYID = @1 and zlmc = @2 order by TIME desc", id, xyid, zlmc);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Can11v1Entity? GetItemsByZldh(string zldh, string xyid)
    {
        using var db = DBManager.CreateClient();
        return db.FirstOrDefault<Can11v1Entity>("select top 1 * from CANLOG where ZLDH = @0 and ZLZB='返回指令：'and FHZ IS NOT NULL and XYID =@1 order by TIME desc", zldh, xyid);
    }
}
