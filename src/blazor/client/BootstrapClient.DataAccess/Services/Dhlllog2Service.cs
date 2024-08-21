// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Dhlllog2Service : IDhlllog2
{

    /// <summary>
    /// 
    /// </summary>

    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Dhlllog2Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Dhlllog2Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Dhlllog2Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Dhlllog2Entity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Dhlllog2Entity>(sql);
    }

    public bool SaveAsync(Dhlllog2Entity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }
    public bool SaveAsync1(Dhlllog2Entity items)
    {


        using var db = DBManager.CreateClient();
        db.Save(items);
        return true;
    }


    public bool DeleteAsync(IEnumerable<Dhlllog2Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }

    public void Log(List<Dhlllog2Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.InsertBatch(items);
    }


    /// <summary>
    /// 
    /// </summary>
    public void Reset()
    {
        using var db = DBManager.CreateClient();
        db.Execute("TRUNCATE TABLE DHLLLOG2");
    }
}
