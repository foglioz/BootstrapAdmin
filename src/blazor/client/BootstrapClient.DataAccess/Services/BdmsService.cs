// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class BdmsService : IBdms
{

    /// <summary>
    /// 
    /// </summary>

    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public BdmsService(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<BdmsEntity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<BdmsEntity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>

    /// <returns></returns>
    public List<BdmsEntity> GetAll()
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<BdmsEntity>();
    }

    public bool SaveAsync(BdmsEntity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }

    public bool DeleteAsync(IEnumerable<BdmsEntity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }
}
