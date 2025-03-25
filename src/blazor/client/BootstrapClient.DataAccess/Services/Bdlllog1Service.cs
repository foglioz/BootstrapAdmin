// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Bdlllog1Service : IBdlllog1
{

    /// <summary>
    /// 
    /// </summary>

    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Bdlllog1Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Bdlllog1Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Bdlllog1Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Bdlllog1Entity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Bdlllog1Entity>(sql);
    }
    public bool DeleteAll()
    {
        using var db = DBManager.CreateClient();
        db.Execute("TRUNCATE TABLE BDLLLOG1");
        return true;
    }
    public bool SaveAsync(Bdlllog1Entity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="itemc"></param>
    /// <returns></returns>
    public bool Save(Bdlllog1Entity itemc)
    {
        using var db = DBManager.CreateClient();
        db.Save(itemc);
        return true;
    }

    public bool DeleteAsync(IEnumerable<Bdlllog1Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }
}
