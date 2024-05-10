// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Ckbd1Service : ICkbd1
{

    /// <summary>
    /// 
    /// </summary>

    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Ckbd1Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Ckbd1Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Ckbd1Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public List<Ckbd1Entity> GetAll()
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Ckbd1Entity>();
    }

    public bool SaveAsync(Ckbd1Entity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }

    public bool DeleteAsync(IEnumerable<Ckbd1Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }

    public void Truncate()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table PIDDYCGQ1");
    }


    public bool SaveToFile()
    {
        using var db = DBManager.CreateClient();

        return true;
    }

    public void ResetPIDTime()
    {
        using var db = DBManager.CreateClient();
        db.Execute("update PIDDYCGQ1 set StartTime = null, EndTime = null, StableTIme = null");
    }

    public void UpdateStableTime(int id, DateTime? value)
    {
        using var db = DBManager.CreateClient();
        db.Execute("update PIDDYCGQ1 set StableTIme = @0 where Id = @1", value, id);
    }
    public void Truncate1()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table PIDDYYCLOG1 ");
    }
}
