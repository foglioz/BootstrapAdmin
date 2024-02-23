// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;
using System.Collections.Generic;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Cxapidqlog3v1Service : ICxapidqlog3v1
{

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Cxapidqlog3v1Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Cxapidqlog3v1Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Cxapidqlog3v1Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Cxapidqlog3v1Entity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Cxapidqlog3v1Entity>(sql);
    }

    public bool SaveAsync(Cxapidqlog3v1Entity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }

    public bool SaveAsync1(List<Cxapidqlog3v1Entity> items)
    {
        using var db = DBManager.CreateClient();

        try
        {
            db.BeginTransaction();
            foreach (var item in items)
            {
                db.Execute("update APIDX1_Script SET DX1GCZ=@0, DX1YSZ=@1,DX1YSZ16=@2 WHERE  DX1SIDN=@3", item.DX1GCZ, item.DX1YSZ, item.DX1YSZ16, item.DX1SIDN);
            }
            db.CompleteTransaction();
        }
        catch (Exception ex)
        {
            db.AbortTransaction();
        }
        return true;
    }

    public bool DeleteAsync(IEnumerable<Cxapidqlog3v1Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }
}
