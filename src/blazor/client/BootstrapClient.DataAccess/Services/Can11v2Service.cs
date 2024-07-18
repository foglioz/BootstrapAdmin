// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Can11v2Service : ICan11v2
{

    /// <summary>
    /// 
    /// </summary>

    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Can11v2Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Can11v2Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Can11v2Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Can11v2Entity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Can11v2Entity>(sql);
    }

    public bool SaveAsync(Can11v2Entity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }

    public bool DeleteAsync(IEnumerable<Can11v2Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }

    public bool DeleteAll()
    {
        using var db = DBManager.CreateClient();
        db.Execute("TRUNCATE TABLE canzrlog");
        return true;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public List<Can11v2Entity> GetItemsById(string id)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Can11v2Entity>("select top 10 * from CANZRLOG where YID = @0 order by TIME desc", id);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Can11v2Entity? GetItemsByZldh(string zldh, string xyid)
    {
        using var db = DBManager.CreateClient();
        return db.FirstOrDefault<Can11v2Entity>("select top 1 * from CANZRLOG where ZLDH = @0 and XYID =@1 order by TIME desc", zldh, xyid);
    }
}
