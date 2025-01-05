// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Rs4224v3Service : IRs4224v3
{

    /// <summary>
    /// 
    /// </summary>

    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Rs4224v3Service(IDBManager db)
    {
        DBManager = db;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Rs4224v3Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Rs4224v3Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Rs4224v3Entity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Rs4224v3Entity>(sql);
    }

    public bool SaveAsync(Rs4224v3Entity item)
    {
        using var db = DBManager.CreateClient();
        db.Save(item);
        return true;
    }

    public bool DeleteAsync(IEnumerable<Rs4224v3Entity> items)
    {
        using var db = DBManager.CreateClient();
        db.DeleteBatch(items);
        return true;
    }


    public void UpdateResetGcz()
    {
        using var db = DBManager.CreateClient();
        db.Execute("update RS422APIDX1V3 SET GCZ = null, YSZ16 = null, YSZ10 = null, GCZ2 = 0,Time = null  ");
    }

    public void UpdateResetGzzAll()
    {
        using var db = DBManager.CreateClient();
        db.Execute("update RS422APIDX1V3 SET GZZ = null, SFGZ = 0,SDTime = null, GCZ2 = 0");
    }

    public void UpdateGzzAll()
    {
        using var db = DBManager.CreateClient();
        db.Execute("update RS422APIDX1V3 SET GZZ = GCZ, SFGZ = 1,SDTime = getdate()");
    }

    public void Truncate()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table RS422APIDX1V3");
    }

    public void UpdateGZById(int id, bool val, string gzz)
    {
        using var db = DBManager.CreateClient();

        if (val == true)
        {
            db.Execute("update RS422APIDX1V3 SET SFGZ = @1, GZZ=@2,SDTime = getdate() where Id = @0", id, val ? 1 : 0, gzz);
        }
        else
        {
            db.Execute("update RS422APIDX1V3 SET SFGZ = @1, GZZ= null,SDTime = getdate() where Id = @0", id, val ? 1 : 0);
        }
    }

    public void Execute(Sql sql)
    {

    }

    public void Update(List<Rs4224v3Entity> items)
    {
        using var db = DBManager.CreateClient();
        List<string> sqls = [];


        for (var index = 0; index < items.Count; index++)
        {
            var item = items[index];

            bool sfgz = item.SFGZ;

            if (sfgz == true)
            {

                sqls.Add($"update RS422APIDX1V3 set GCZ = '{item.GCZ}', GCZ2 = '{item.GCZ2}'  , YSZ16 = '{item.YSZ16}', YSZ10 = '{item.YSZ10}', Time='{item.Time:yyy-MM-dd HH:mm:ss}' where Id = {item.ID}");
            }
            else
            {
                sqls.Add($"update RS422APIDX1V3 set GCZ = '{item.GCZ}', GCZ2 = '{item.GCZ2}'  , YSZ16 = '{item.YSZ16}', YSZ10 = '{item.YSZ10}', Time='{item.Time:yyy-MM-dd HH:mm:ss}' where Id = {item.ID}");
            }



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
