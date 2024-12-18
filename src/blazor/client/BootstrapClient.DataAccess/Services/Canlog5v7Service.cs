// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Canlog5v7Service : ICanlog5v7
{

    /// <summary>
    /// 
    /// </summary>

    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Canlog5v7Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Canlog5v7Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Canlog5v7Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Canlog5v7Entity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Canlog5v7Entity>(sql);
    }

    public bool SaveAsync(Canlog5v7Entity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }
    public bool SaveAsync1(Canlog5v7Entity items)
    {


        using var db = DBManager.CreateClient();
        db.Save(items);
        return true;
    }


    public bool DeleteAsync(IEnumerable<Canlog5v7Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }
    public bool DeleteAll()
    {
        using var db = DBManager.CreateClient();
        db.Execute("TRUNCATE TABLE CANAPIDX2V7LOG");
        return true;
    }
}
