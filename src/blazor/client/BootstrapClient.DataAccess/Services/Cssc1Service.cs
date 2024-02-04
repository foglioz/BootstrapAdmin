// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Cssc1Service : ICssc1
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
    public Cssc1Service(IDBManager db)
    {
        DBManager = db;
    }

    public void Truncate()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table APIDQ_Script ");
    }
   

    public bool SaveToFile( )
    {
        using var db = DBManager.CreateClient();
         
        return true;
    }

    public void Truncate2()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table APIDS_Script ");
    }


    public bool SaveToFile2()
    {
        using var db = DBManager.CreateClient();

        return true;
    }

    public void Truncate3()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table APIDPQ_Script ");
    }


    public bool SaveToFile3()
    {
        using var db = DBManager.CreateClient();

        return true;
    }

    public void Truncate4()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table ZE_Script ");
    }


    public bool SaveToFile4()
    {
        using var db = DBManager.CreateClient();

        return true;
    }

    public void Truncate5()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table APIDX1_Script ");
    }


    public bool SaveToFile5()
    {
        using var db = DBManager.CreateClient();

        return true;
    }
    public void Truncate6()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table APIDX2_Script ");
    }


    public bool SaveToFile6()
    {
        using var db = DBManager.CreateClient();

        return true;
    }






}
