// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Cangddzcszrbt1v6Service : ICangddzcszrbt1v6
{

    /// <summary>
    /// 
    /// </summary>

    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Cangddzcszrbt1v6Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Cangddzcszrbt1v6Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Cangddzcszrbt1v6Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Cangddzcszrbt1v6Entity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Cangddzcszrbt1v6Entity>(sql);
    }

    public bool SaveAsync(Cangddzcszrbt1v6Entity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }
    public void Truncate()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table Cangddzcszrbt6");
    }
    public bool DeleteAsync(IEnumerable<Cangddzcszrbt1v6Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }
}
