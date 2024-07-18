// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Rs4221v1Service : IRs4221v1
{

    /// <summary>
    /// 
    /// </summary>

    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Rs4221v1Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Rs4221v1Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Rs4221v1Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Rs4221v1Entity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Rs4221v1Entity>(sql);
    }

    public bool SaveAsync(Rs4221v1Entity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }

    public bool DeleteAsync(IEnumerable<Rs4221v1Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }


    public void UpdateResetGcz()
    {
        using var db = DBManager.CreateClient();
        db.Execute("update RS422APIDQ SET GCZ = null, YSZ16 = null, GCZ2 = 0");
    }
    public void Truncate()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table RS422APIDQ");
    }

    public void Execute(Sql sql)
    {

    }

    public void Update(List<Rs4221v1Entity> items)
    {
        using var db = DBManager.CreateClient();
        List<string> sqls = [];
        for (var index = 0; index < items.Count; index++)
        {
            var item = items[index];

            //sqls.Add($"update CANAPIDQ set GCZ = '{item.GCZ}', GCZ2 = {item.GCZ2} , YSZ16 = {item.YSZ16}, Time='{item.Time:yyy-MM-dd HH:mm:ss}' where Id = {item.ID}");
            sqls.Add($"update RS422APIDQ set GCZ = '{item.GCZ}', GCZ2 = '{item.GCZ2}'  , YSZ16 = '{item.YSZ16}', Time='{item.Time:yyy-MM-dd HH:mm:ss}' where Id = {item.ID}");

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
