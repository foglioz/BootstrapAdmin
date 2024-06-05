// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Rs4227v1Service : IRs4227v1
{

    /// <summary>
    /// 
    /// </summary>

    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Rs4227v1Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Rs4227v1Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Rs4227v1Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Rs4227v1Entity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Rs4227v1Entity>(sql);
    }

    public bool SaveAsync(Rs4227v1Entity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }

    public void UpdateCount(int id, int count)
    {
        using var db = DBManager.CreateClient();
        db.Execute("update Rs422ZLPZ SET ZLLJCS=@0 WHERE  ID=@1", count, id);
    }

    public void UpdateMark(int id, bool mark)
    {
        using var db = DBManager.CreateClient();
        db.Execute("update Rs422ZLPZ SET SFSC=@0 WHERE  ID=@1", mark, id);
    }

    public void UpdateLJ(int id, bool lj)
    {
        using var db = DBManager.CreateClient();
        db.Execute("update Rs422ZLPZ SET SFKQLJ=@0 WHERE  ID=@1", lj, id);
    }


    public bool DeleteAsync(IEnumerable<Rs4227v1Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }
}
