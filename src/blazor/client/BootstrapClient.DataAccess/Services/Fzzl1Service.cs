// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using PetaPoco.Extensions;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class Fzzl1Service : IFzzl1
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
    public Fzzl1Service(IDBManager db)
    {
        DBManager = db;
    }

    public void Truncate()
    {
        using var db = DBManager.CreateClient();
        db.Execute("truncate table ZL_Script ");
    }
   

    public bool SaveToFile( )
    {
        using var db = DBManager.CreateClient();
         
        return true;
    }

   


}
