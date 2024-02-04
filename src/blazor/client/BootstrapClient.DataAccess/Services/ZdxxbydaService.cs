// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class ZdxxbydaService : IZdxxbyda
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
    public ZdxxbydaService(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<ZdxxbydaEntity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<ZdxxbydaEntity>(pageIndex, pageItems, sql);
    }

    public bool SaveAsync(ZdxxbydaEntity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }

    public bool DeleteAsync(IEnumerable<ZdxxbydaEntity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }

    public List<SelectedItem> GetStations()
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<ZdxxbydaEntity>("select Station from BYD_ZDXX where ZT='TRUE' ORDER BY SXH ASC").Select(i => new SelectedItem(i.Station!, i.Station!)).ToList();
    }
}
