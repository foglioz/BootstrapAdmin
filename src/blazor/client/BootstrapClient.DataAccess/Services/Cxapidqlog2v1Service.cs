// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;
using System.Collections.Generic;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Cxapidqlog2v1Service : ICxapidqlog2v1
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
    public Cxapidqlog2v1Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Cxapidqlog2v1Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Cxapidqlog2v1Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Cxapidqlog2v1Entity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Cxapidqlog2v1Entity>(sql);
    }

    public bool SaveAsync(Cxapidqlog2v1Entity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }

    public bool SaveAsync1(List<Cxapidqlog2v1Entity> items)
    {
        using var db = DBManager.CreateClient();

        try
        {
            db.BeginTransaction();
            foreach (var item in items)
            {
                db.Execute("update APIDS_Script SET DSGCZ=@0, DSYSZ=@1,DSYSZ16=@2 WHERE  DSSIDN=@3", item.DSGCZ, item.DSYSZ, item.DSYSZ16, item.DSSIDN);
            }
            db.CompleteTransaction();
        }
        catch (Exception ex)
        {
            db.AbortTransaction();
        }
        return true;
    }

    public bool DeleteAsync(IEnumerable<Cxapidqlog2v1Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }
}
