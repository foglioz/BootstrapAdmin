// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;
using System.Collections.Concurrent;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class CanyjdhsjlogService : ICanyjdhsjlog
{
    /// <summary>
    /// 
    /// </summary>
    private readonly BlockingCollection<CanyjdhsjlogEntity> _logQueue = new(new ConcurrentQueue<CanyjdhsjlogEntity>());

    /// <summary>
    /// 
    /// </summary>

    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public CanyjdhsjlogService(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<CanyjdhsjlogEntity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<CanyjdhsjlogEntity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<CanyjdhsjlogEntity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<CanyjdhsjlogEntity>(sql);
    }

    public bool SaveAsync(CanyjdhsjlogEntity item)
    {
        return _logQueue.TryAdd(item);
    }

    public bool TryTake(int count, out List<CanyjdhsjlogEntity> itemsyjdhsjlog)
    {
        itemsyjdhsjlog = [];
        while (itemsyjdhsjlog.Count < count)
        {
            if (_logQueue.TryTake(out var item))
            {
                itemsyjdhsjlog.Add(item);
            }
            else
            {
                break;
            }
        }
        return itemsyjdhsjlog.Count > 0;
    }


    public bool DeleteAsync(IEnumerable<CanyjdhsjlogEntity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }

    public bool DeleteAll()
    {
        using var db = DBManager.CreateClient();
        db.Execute("TRUNCATE TABLE CANYJDHLOG");
        return true;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public List<CanyjdhsjlogEntity> GetItemsById(int id, string zlmc, string xyid)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<CanyjdhsjlogEntity>("select top 10 * from CANYJDHLOG where YID = @0 and XYID = @1 and zlmc = @2 order by TIME desc", id, xyid, zlmc);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public CanyjdhsjlogEntity? GetItemsByZldh(string zldh, string xyid)
    {
        using var db = DBManager.CreateClient();
        return db.FirstOrDefault<CanyjdhsjlogEntity>("select top 1 * from CANYJDHLOG where ZLDH = @0 and ZLZB='返回指令：'and FHZ IS NOT NULL and XYID =@1 order by TIME desc", zldh, xyid);
    }

    public void Update(List<Can1v7Entity> items)
    {
        using var db = DBManager.CreateClient();
        List<string> sqls = [];


        //for (var index = 73; index < items.Count; index++)
        for (var index = 73; index < 74; index++)
        {
            var item = items[index];


            sqls.Add($"update CANYJDHLOG set GXZ ='{item.GCZ}' , Time='{item.Time:yyy-MM-dd HH:mm:ss}' where ID=(SELECT MAX(ID)as ID FROM CANYJDHLOG) and  XYID = '{item.XYID}' and CSDH = '{item.CSDH}'");



            if (sqls.Count == 10)
            {
                db.Execute(string.Join(';', sqls));
                sqls.Clear();
            }
        }

        if (sqls.Count > 0)
        {
            db.Execute(string.Join(';', sqls));
        }
    }

}
