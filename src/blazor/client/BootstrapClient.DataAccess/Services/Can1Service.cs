// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Can1Service : ICan1
{

    /// <summary>
    /// 
    /// </summary>
    
    private IDBManager DBManager { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="db"></param>
    public Can1Service(IDBManager db)
    {
        DBManager = db;
    }

    public void Truncate()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table CANAPIDQ ");
    }
   

    public bool SaveToFile( )
    {
        using var db = DBManager.CreateClient();
         
        return true;
    }

    public void Truncate2()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table CANAPIDX1 ");
    }


    public bool SaveToFile2()
    {
        using var db = DBManager.CreateClient();

        return true;
    }






}
