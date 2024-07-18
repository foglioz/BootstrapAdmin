// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Rs422gzzmspz1Service : IRs422gzzmspz1
{

    /// <summary>
    /// 
    /// </summary>
    
    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Rs422gzzmspz1Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Rs422gzzmspz1Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Rs422gzzmspz1Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Rs422gzzmspz1Entity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Rs422gzzmspz1Entity>(sql);
    }

    public bool SaveAsync(Rs422gzzmspz1Entity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }

    public bool DeleteAsync(IEnumerable<Rs422gzzmspz1Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }
}
