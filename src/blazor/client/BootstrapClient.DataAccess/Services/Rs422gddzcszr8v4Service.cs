// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Rs422gddzcszr8v4Service : IRs422gddzcszr8v4
{

    /// <summary>
    /// 
    /// </summary>

    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Rs422gddzcszr8v4Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Rs422gddzcszr8v4Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Rs422gddzcszr8v4Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Rs422gddzcszr8v4Entity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Rs422gddzcszr8v4Entity>(sql);
    }

    public bool SaveAsync(Rs422gddzcszr8v4Entity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }
    public void Truncate()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table Rs422gddzcszr8v4");
    }
    public bool DeleteAsync(IEnumerable<Rs422gddzcszr8v4Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }
}
