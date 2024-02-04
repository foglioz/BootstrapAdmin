// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class ZdxxjlaService : IZdxxjla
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
    public ZdxxjlaService(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<ZdxxjlaEntity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<ZdxxjlaEntity>(pageIndex, pageItems, sql);
    }

    public bool SaveAsync(ZdxxjlaEntity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }

    public bool DeleteAsync(IEnumerable<ZdxxjlaEntity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }

    public List<SelectedItem> GetStations()
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<ZdxxjlaEntity>("select Station from JL_ZDXX where ZT='TRUE' ORDER BY SXH ASC").Select(i => new SelectedItem(i.Station!, i.Station!)).ToList();
    }
}
