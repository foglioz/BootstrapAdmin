// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Can1v2Service : ICan1v2
{

    /// <summary>
    /// 
    /// </summary>

    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Can1v2Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Can1v2Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Can1v2Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Can1v2Entity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Can1v2Entity>(sql);
    }

    public bool SaveAsync(Can1v2Entity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }

    public bool DeleteAsync(IEnumerable<Can1v2Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }


    public void UpdateResetGcz()
    {
        using var db = DBManager.CreateClient();
        db.Execute("update CANAPIDQ2 SET GCZ = null, YSZ16 = null, GCZ2 = 0,Time =null");
    }
    public void Truncate()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table CANAPIDQ2");
    }

    public void Execute(Sql sql)
    {

    }

    public void Update(List<Can1v2Entity> items)
    {
        using var db = DBManager.CreateClient();
        List<string> sqls = [];
        for (var index = 0; index < items.Count; index++)
        {
            var item = items[index];

            //sqls.Add($"update CANAPIDQ set GCZ = '{item.GCZ}', GCZ2 = {item.GCZ2} , YSZ16 = {item.YSZ16}, Time='{item.Time:yyy-MM-dd HH:mm:ss}' where Id = {item.ID}");
            sqls.Add($"update CANAPIDQ2 set GCZ = '{item.GCZ}', GCZ2 = '{item.GCZ2}'  , YSZ16 = '{item.YSZ16}', Time='{item.Time:yyy-MM-dd HH:mm:ss}' where Id = {item.ID}");

            if (sqls.Count == 40)
            {
                db.Execute(string.Join(';', sqls));
                sqls.Clear();
            }
        }

        if (sqls.Count > 0)
        {
            db.Execute(string.Join(';', sqls));
        }
    }
}
