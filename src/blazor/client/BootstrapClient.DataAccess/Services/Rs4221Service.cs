// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Rs4221Service : IRs4221
{

    /// <summary>
    /// 
    /// </summary>
    
    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Rs4221Service(IDBManager db)
    {
        DBManager = db;
    }

    public void Truncate1()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table CANAPIDQ ");
    }
    public void Truncate2()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table CANAPIDX1 ");
    }

    public void Truncate3()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table CANAPIDS ");
    }
    public void Truncate4()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table CANAPIDPQ ");
    }
    public void Truncate5()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table CANAPIDX2 ");
    }
    public void Truncate6()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table CANAPIDX3 ");
    }
    public void Truncate7()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table CANZE ");
    }

    public bool SaveToFile1( )
    {
        using var db = DBManager.CreateClient();
         
        return true;
    }


    public bool SaveToFile2()
    {
        using var db = DBManager.CreateClient();

        return true;
    }


    public bool SaveToFile3()
    {
        using var db = DBManager.CreateClient();

        return true;
    }

    public bool SaveToFile4()
    {
        using var db = DBManager.CreateClient();

        return true;
    }


    public bool SaveToFile5()
    {
        using var db = DBManager.CreateClient();

        return true;
    }


    public bool SaveToFile6()
    {
        using var db = DBManager.CreateClient();

        return true;
    }

    public bool SaveToFile7()
    {
        using var db = DBManager.CreateClient();

        return true;
    }



}
