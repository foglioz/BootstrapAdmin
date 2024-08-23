// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Dhlc2Service : IDhlc2
{
    /// <summary>
    /// 
    /// </summary>

    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Dhlc2Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Dhlc2Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Dhlc2Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>

    /// <returns></returns>
    public List<Dhlc2Entity> GetAll(Sql? sql = null)
    {
        using var db = DBManager.CreateClient();

        if (sql == null)
        {
            sql = new Sql("select * from Dhlc2");
        }
        return db.Fetch<Dhlc2Entity>(sql);
    }

    public bool SaveAsync(Dhlc2Entity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }

    public bool DeleteAsync(IEnumerable<Dhlc2Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }

    public bool UpdateItemStartTime(int id)
    {
        using var db = DBManager.CreateClient();
        db.Execute("Update Dhlc2 set StartTime=GETDATE() where ID = @0", id);
        return true;
    }

    public bool UpdateItemEndTime(int id)
    {
        using var db = DBManager.CreateClient();
        db.Execute("Update Dhlc2 set EndTime=GETDATE() where ID = @0", id);
        return true;
    }

    public bool ResetTime()
    {
        using var db = DBManager.CreateClient();
        db.Execute("update Dhlc2 set StartTime=null, EndTime=null");
        return true;
    }


}
