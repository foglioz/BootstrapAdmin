// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Bdda1Service : IBdda1
{

    /// <summary>
    /// 
    /// </summary>

    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Bdda1Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Bdda1Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Bdda1Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Bdda1Entity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Bdda1Entity>(sql);
    }

/// <summary>
/// 
/// </summary>
/// <param name="item"></param>
/// <returns></returns>

   
    public bool SaveAsync(Bdda1Entity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="itemd"></param>
    /// <returns></returns>
    public bool Save(List<Bdda1Entity> itemd)
    {
        using var db = DBManager.CreateClient();

        try
        {
            db.BeginTransaction();
            foreach (var item in itemd)
            {
                db.Execute("update BDDA SET SYYCCS=@0  WHERE  ID=@1", item.SYYCCS, item.ID );
            }
            db.CompleteTransaction();
        }
        catch (Exception ex)
        {
            var eex = ex;
            db.AbortTransaction();
        }
        return true;
    }

    public bool DeleteAsync(IEnumerable<Bdda1Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }
}
