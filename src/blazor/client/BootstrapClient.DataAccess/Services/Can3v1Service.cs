// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Can3v1Service : ICan3v1
{

    /// <summary>
    /// 
    /// </summary>

    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Can3v1Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Can3v1Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Can3v1Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Can3v1Entity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Can3v1Entity>(sql);
    }

    public bool SaveAsync(Can3v1Entity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }




    public void UpdateCount(int id, int count)
    {
        using var db = DBManager.CreateClient();
        db.Execute("update CANZLPZ SET ZLLJCS=@0 WHERE  ID=@1", count, id);
    }

    public void UpdateMark(int id, bool mark)
    {
        using var db = DBManager.CreateClient();
        db.Execute("update CANZLPZ SET SFSC=@0 WHERE  ID=@1", mark, id);
    }

    public void UpdateLJ(int id, bool lj)
    {
        using var db = DBManager.CreateClient();
        db.Execute("update CANZLPZ SET SFKQLJ=@0 WHERE  ID=@1", lj, id);
    }
    public void UpdateMode(int id, bool mode)
    {
        using var db = DBManager.CreateClient();
        db.Execute("update CANZLPZ SET CANMODE=@0 WHERE  ID=@1", mode, id);
    }

    public bool DeleteAsync(IEnumerable<Can3v1Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }
}
