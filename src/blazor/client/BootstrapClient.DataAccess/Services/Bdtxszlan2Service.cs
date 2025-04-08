// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Bdtxszlan2Service : IBdtxszlan2
{

    /// <summary>
    /// 
    /// </summary>
    
    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Bdtxszlan2Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Bdtxszlan2Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Bdtxszlan2Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>

    /// <returns></returns>
    public List<Bdtxszlan2Entity> GetAll()
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Bdtxszlan2Entity>();
    }

    public bool SaveAsync(Bdtxszlan2Entity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>

    public bool Save(Bdtxszlan2Entity entity)
    {
        using var db = DBManager.CreateClient();
        db.Save(entity);
        return true;
    }



    public bool DeleteAsync(IEnumerable<Bdtxszlan2Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }
}
