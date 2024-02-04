// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Bwyjkg2Service : IBwyjkg2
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
    public Bwyjkg2Service(IDBManager db)
    {
        DBManager = db;
    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Page<Bwyjkg2Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Page<Bwyjkg2Entity>(pageIndex, pageItems, sql);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public List<Bwyjkg2Entity> GetAll(Sql sql)
    {
        using var db = DBManager.CreateClient();
        return db.Fetch<Bwyjkg2Entity>(sql);
    }


    public void Truncate()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table BWYJKG_Script ");
    }
   

    public bool SaveToFile( )
    {
        using var db = DBManager.CreateClient();
         
        return true;
    }

    public void Truncate2()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table BWYJKGDH_Script ");
    }


    public bool SaveToFile2()
    {
        using var db = DBManager.CreateClient();

        return true;
    }


}
