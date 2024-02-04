// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Um960v13001SampleEXService : IUm960v13001SampleEX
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
    public Um960v13001SampleEXService(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Um960v13001SampleEXEntity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Um960v13001SampleEXEntity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Um960v13001SampleEXEntity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Um960v13001SampleEXEntity>(sql);
    }

    public bool SaveAsync(Um960v13001SampleEXEntity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }

    public bool DeleteAsync(IEnumerable<Um960v13001SampleEXEntity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }
}
