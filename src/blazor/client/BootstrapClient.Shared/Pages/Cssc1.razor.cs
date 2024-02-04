// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.Web.Core;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using MiniExcelLibs;
using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

namespace BootstrapClient.Web.Shared.Pages;

/// <summary>
/// 
/// </summary>
public partial class Cssc1
{

    private bool IsDemo { get; set; }


    [NotNull]
    private List<SelectedItem>? Apps { get; set; }

    [NotNull]
    private List<SelectedItem>? Themes { get; set; }

    [Inject]
    [NotNull]
    private Microsoft.Extensions.Configuration.IConfiguration? Configuration { get; set; }

    [Inject]
    [NotNull]
    private ToastService? ToastService { get; set; }



    private List<UploadFile> PreviewFileList { get; } = new();

    private string? DefaultLogo { get; set; }

    [NotNull]
    private string? DefaultLogoFolder { get; set; }

    [NotNull]
    private CancellationTokenSource? ReadToken { get; set; }

    [Inject]
    [NotNull]
    private IWebHostEnvironment? WebHost { get; set; }

    [CascadingParameter]
    [NotNull]
    private Layout? Layout { get; set; }

    private bool File1Clear { get; set; }
    private bool File2Clear { get; set; }
    private bool File3Clear { get; set; }
    private bool File4Clear { get; set; }
    private bool File5Clear { get; set; }
    private bool File6Clear { get; set; }





    //public class UserAccount
    //{

    //    public string TYPE { get; set; }
    //    //public string Process(Hold/Hold lot release/Normal release) { get; set; }
    //    public DateTime BoD { get; set; }
    //    public int Age { get; set; }
    //    public bool VIP { get; set; }
    //    public decimal Points { get; set; }
    //}

    [Inject]
    [NotNull]
    private ICssc1? Cssc1Service { get; set; }


    private async Task SaveToFile(UploadFile file)
    {
        if (File1Clear)
        {
            // File1Clear 为真时需要先删除所有数据再插入
            Cssc1Service.Truncate();
        }

        // Server Side 使用
        // Web Assembly 模式下必须使用 webapi 方式去保存文件到服务器或者数据库中
        // 生成写入文件名称
        var fileName = Path.Combine(WebHost.WebRootPath, $"upload\\APIDQ_Script\\{DateTimeOffset.Now:yyyyMMdd}", $"APIDQ_Script-{file.OriginFileName}");

        var ret = await file.SaveToFileAsync(fileName, file.Size);

        if (ret)
        {
            await ToastService.Success("上传文件", "文件保存成功");
            await ToastService.Success("导入文件", "开始导入文件 ...");
            await ImportFile(fileName);
        }
        else
        {
            await ToastService.Error("上传文件", "文件保存失败");
        }


        // MiniExcelLibs.MiniExcel.Query
    }

    private Task ImportFile(string fileName) => Task.Run(() =>
    {
        using var fs = File.OpenRead(fileName);
        var rows = fs.Query(startCell: "A2").ToList();

        // 构造 DataTable
        var dt = new DataTable();
        dt.Columns.Add(new DataColumn("DQSIDN", typeof(string)));
        dt.Columns.Add(new DataColumn("DQCSMC", typeof(string)));
        dt.Columns.Add(new DataColumn("DQCSPY", typeof(string)));
        dt.Columns.Add(new DataColumn("DQCSYM", typeof(string)));
        dt.Columns.Add(new DataColumn("bit", typeof(string)));
        dt.Columns.Add(new DataColumn("DQCLTYPES", typeof(string)));
        dt.Columns.Add(new DataColumn("DQJSCS", typeof(string)));
        dt.Columns.Add(new DataColumn("DQCLBF", typeof(string)));
        dt.Columns.Add(new DataColumn("DQMAX", typeof(string)));
        dt.Columns.Add(new DataColumn("DQMIN", typeof(string)));
        dt.Columns.Add(new DataColumn("DQBBS", typeof(string)));        
        dt.Columns.Add(new DataColumn("FileName", typeof(string)));

        var url1 = fileName.Replace(WebHost.WebRootPath, "").Replace("\\", "/");


        for (var index = 0; index < rows.Count; index += 1)
        {
            dt.Rows.Add(rows[index].A, rows[index].B, rows[index].C, rows[index].D, rows[index].E, rows[index].F, rows[index].G, rows[index].H, rows[index].I, rows[index].J, rows[index].K, url1);
        }
        dt.AcceptChanges();

        if (dt.Rows.Count > 0)
        {
            // 插入数据库
            var connString = Configuration.GetConnectionString("zxrh");
            if (!string.IsNullOrEmpty(connString))
            {
                using var bulkCopy = new SqlBulkCopy(connString);
                bulkCopy.DestinationTableName = "APIDQ_Script";
                bulkCopy.WriteToServer(dt);
            }
        }
    });


    private async Task SaveToFile2(UploadFile file)
    {
        if (File2Clear)
        {
            // File1Clear 为真时需要先删除所有数据再插入
            Cssc1Service.Truncate2();
        }

        // Server Side 使用
        // Web Assembly 模式下必须使用 webapi 方式去保存文件到服务器或者数据库中
        // 生成写入文件名称
        var fileName = Path.Combine(WebHost.WebRootPath, $"upload\\APIDS_Script\\{DateTimeOffset.Now:yyyyMMdd}", $"APIDS_Script-{file.OriginFileName}");

        var ret = await file.SaveToFileAsync(fileName, file.Size);

        if (ret)
        {
            await ToastService.Success("上传文件", "文件保存成功");
            await ToastService.Success("导入文件", "开始导入文件 ...");
            await ImportFile2(fileName);
        }
        else
        {
            await ToastService.Error("上传文件", "文件保存失败");
        }


        // MiniExcelLibs.MiniExcel.Query
    }

    private Task ImportFile2(string fileName) => Task.Run(() =>
    {
        using var fs = File.OpenRead(fileName);
        var rows = fs.Query(startCell: "A2").ToList();

        // 构造 DataTable
        var dt = new DataTable();
        dt.Columns.Add(new DataColumn("DSSIDN", typeof(string)));
        dt.Columns.Add(new DataColumn("DSCSMC", typeof(string)));
        dt.Columns.Add(new DataColumn("DSCSPY", typeof(string)));
        dt.Columns.Add(new DataColumn("DSCSYM", typeof(string)));
        dt.Columns.Add(new DataColumn("bit", typeof(string)));
        dt.Columns.Add(new DataColumn("DSCLTYPES", typeof(string)));
        dt.Columns.Add(new DataColumn("DSJSCS", typeof(string)));
        dt.Columns.Add(new DataColumn("DSCLBF", typeof(string)));
        dt.Columns.Add(new DataColumn("DSMAX", typeof(string)));
        dt.Columns.Add(new DataColumn("DSMIN", typeof(string)));
        dt.Columns.Add(new DataColumn("DSBBS", typeof(string)));
        dt.Columns.Add(new DataColumn("FileName", typeof(string)));

        var url1 = fileName.Replace(WebHost.WebRootPath, "").Replace("\\", "/");


        for (var index = 0; index < rows.Count; index += 1)
        {
            dt.Rows.Add(rows[index].A, rows[index].B, rows[index].C, rows[index].D, rows[index].E, rows[index].F, rows[index].G, rows[index].H, rows[index].I, rows[index].J, rows[index].K, url1);
        }
        dt.AcceptChanges();

        if (dt.Rows.Count > 0)
        {
            // 插入数据库
            var connString = Configuration.GetConnectionString("zxrh");
            if (!string.IsNullOrEmpty(connString))
            {
                using var bulkCopy = new SqlBulkCopy(connString);
                bulkCopy.DestinationTableName = "APIDS_Script";
                bulkCopy.WriteToServer(dt);
            }
        }
    });



    private async Task SaveToFile3(UploadFile file)
    {
        if (File3Clear)
        {
            // File1Clear 为真时需要先删除所有数据再插入
            Cssc1Service.Truncate3();
        }

        // Server Side 使用
        // Web Assembly 模式下必须使用 webapi 方式去保存文件到服务器或者数据库中
        // 生成写入文件名称
        var fileName = Path.Combine(WebHost.WebRootPath, $"upload\\APIDPQ_Script\\{DateTimeOffset.Now:yyyyMMdd}", $"APIDPQ_Script-{file.OriginFileName}");

        var ret = await file.SaveToFileAsync(fileName, file.Size);

        if (ret)
        {
            await ToastService.Success("上传文件", "文件保存成功");
            await ToastService.Success("导入文件", "开始导入文件 ...");
            await ImportFile3(fileName);
        }
        else
        {
            await ToastService.Error("上传文件", "文件保存失败");
        }


        // MiniExcelLibs.MiniExcel.Query
    }

    private Task ImportFile3(string fileName) => Task.Run(() =>
    {
        using var fs = File.OpenRead(fileName);
        var rows = fs.Query(startCell: "A2").ToList();

        // 构造 DataTable
        var dt = new DataTable();
        dt.Columns.Add(new DataColumn("DPQSIDN", typeof(string)));
        dt.Columns.Add(new DataColumn("DPQCSMC", typeof(string)));
        dt.Columns.Add(new DataColumn("DPQCSPY", typeof(string)));
        dt.Columns.Add(new DataColumn("DPQCSYM", typeof(string)));
        dt.Columns.Add(new DataColumn("bit", typeof(string)));
        dt.Columns.Add(new DataColumn("DPQCLTYPES", typeof(string)));
        dt.Columns.Add(new DataColumn("DPQJSCS", typeof(string)));
        dt.Columns.Add(new DataColumn("DPQCLBF", typeof(string)));
        dt.Columns.Add(new DataColumn("DPQMAX", typeof(string)));
        dt.Columns.Add(new DataColumn("DPQMIN", typeof(string)));
        dt.Columns.Add(new DataColumn("DPQBBS", typeof(string)));
        dt.Columns.Add(new DataColumn("FileName", typeof(string)));

        var url1 = fileName.Replace(WebHost.WebRootPath, "").Replace("\\", "/");


        for (var index = 0; index < rows.Count; index += 1)
        {
            dt.Rows.Add(rows[index].A, rows[index].B, rows[index].C, rows[index].D, rows[index].E, rows[index].F, rows[index].G, rows[index].H, rows[index].I, rows[index].J, rows[index].K, url1);
        }
        dt.AcceptChanges();

        if (dt.Rows.Count > 0)
        {
            // 插入数据库
            var connString = Configuration.GetConnectionString("zxrh");
            if (!string.IsNullOrEmpty(connString))
            {
                using var bulkCopy = new SqlBulkCopy(connString);
                bulkCopy.DestinationTableName = "APIDPQ_Script";
                bulkCopy.WriteToServer(dt);
            }
        }
    });




    private async Task SaveToFile4(UploadFile file)
    {
        if (File4Clear)
        {
            // File1Clear 为真时需要先删除所有数据再插入
            Cssc1Service.Truncate4();
        }

        // Server Side 使用
        // Web Assembly 模式下必须使用 webapi 方式去保存文件到服务器或者数据库中
        // 生成写入文件名称
        var fileName = Path.Combine(WebHost.WebRootPath, $"upload\\ZE_Script\\{DateTimeOffset.Now:yyyyMMdd}", $"ZE_Script-{file.OriginFileName}");

        var ret = await file.SaveToFileAsync(fileName, file.Size);

        if (ret)
        {
            await ToastService.Success("上传文件", "文件保存成功");
            await ToastService.Success("导入文件", "开始导入文件 ...");
            await ImportFile4(fileName);
        }
        else
        {
            await ToastService.Error("上传文件", "文件保存失败");
        }


        // MiniExcelLibs.MiniExcel.Query
    }

    private Task ImportFile4(string fileName) => Task.Run(() =>
    {
        using var fs = File.OpenRead(fileName);
        var rows = fs.Query(startCell: "A2").ToList();

        // 构造 DataTable
        var dt = new DataTable();
        dt.Columns.Add(new DataColumn("ZESIDN", typeof(string)));
        dt.Columns.Add(new DataColumn("ZECSMC", typeof(string)));
        dt.Columns.Add(new DataColumn("ZECSPY", typeof(string)));
        dt.Columns.Add(new DataColumn("ZECSYM", typeof(string)));
        dt.Columns.Add(new DataColumn("bit", typeof(string)));
        dt.Columns.Add(new DataColumn("ZECLTYPES", typeof(string)));
        dt.Columns.Add(new DataColumn("ZEJSCS", typeof(string)));
        dt.Columns.Add(new DataColumn("ZECLBF", typeof(string)));
        dt.Columns.Add(new DataColumn("ZEMAX", typeof(string)));
        dt.Columns.Add(new DataColumn("ZEMIN", typeof(string)));
        dt.Columns.Add(new DataColumn("ZEBBS", typeof(string)));
        dt.Columns.Add(new DataColumn("FileName", typeof(string)));

        var url1 = fileName.Replace(WebHost.WebRootPath, "").Replace("\\", "/");


        for (var index = 0; index < rows.Count; index += 1)
        {
            dt.Rows.Add(rows[index].A, rows[index].B, rows[index].C, rows[index].D, rows[index].E, rows[index].F, rows[index].G, rows[index].H, rows[index].I, rows[index].J, rows[index].K, url1);
        }
        dt.AcceptChanges();

        if (dt.Rows.Count > 0)
        {
            // 插入数据库
            var connString = Configuration.GetConnectionString("zxrh");
            if (!string.IsNullOrEmpty(connString))
            {
                using var bulkCopy = new SqlBulkCopy(connString);
                bulkCopy.DestinationTableName = "ZE_Script";
                bulkCopy.WriteToServer(dt);
            }
        }
    });





    private async Task SaveToFile5(UploadFile file)
    {
        if (File5Clear)
        {
            // File1Clear 为真时需要先删除所有数据再插入
            Cssc1Service.Truncate5();
        }

        // Server Side 使用
        // Web Assembly 模式下必须使用 webapi 方式去保存文件到服务器或者数据库中
        // 生成写入文件名称
        var fileName = Path.Combine(WebHost.WebRootPath, $"upload\\APIDX1_Script\\{DateTimeOffset.Now:yyyyMMdd}", $"APIDX1_Script-{file.OriginFileName}");

        var ret = await file.SaveToFileAsync(fileName, file.Size);

        if (ret)
        {
            await ToastService.Success("上传文件", "文件保存成功");
            await ToastService.Success("导入文件", "开始导入文件 ...");
            await ImportFile5(fileName);
        }
        else
        {
            await ToastService.Error("上传文件", "文件保存失败");
        }


        // MiniExcelLibs.MiniExcel.Query
    }

    private Task ImportFile5(string fileName) => Task.Run(() =>
    {
        using var fs = File.OpenRead(fileName);
        var rows = fs.Query(startCell: "A2").ToList();

        // 构造 DataTable
        var dt = new DataTable();
        dt.Columns.Add(new DataColumn("DX1SIDN", typeof(string)));
        dt.Columns.Add(new DataColumn("DX1CSMC", typeof(string)));
        dt.Columns.Add(new DataColumn("DX1CSPY", typeof(string)));
        dt.Columns.Add(new DataColumn("DX1CSYM", typeof(string)));        
        dt.Columns.Add(new DataColumn("DX1CLTYPES", typeof(string)));       
        dt.Columns.Add(new DataColumn("DX1CLBF", typeof(string)));
        dt.Columns.Add(new DataColumn("DX1MAX", typeof(string)));
        dt.Columns.Add(new DataColumn("DX1MIN", typeof(string)));
        dt.Columns.Add(new DataColumn("DX1BBS", typeof(string)));
        dt.Columns.Add(new DataColumn("FileName", typeof(string)));

        var url1 = fileName.Replace(WebHost.WebRootPath, "").Replace("\\", "/");


        for (var index = 0; index < rows.Count; index += 1)
        {
            dt.Rows.Add(rows[index].A, rows[index].B, rows[index].C, rows[index].D, rows[index].E, rows[index].F, rows[index].G, rows[index].H, rows[index].I, url1);
        }
        dt.AcceptChanges();

        if (dt.Rows.Count > 0)
        {
            // 插入数据库
            var connString = Configuration.GetConnectionString("zxrh");
            if (!string.IsNullOrEmpty(connString))
            {
                using var bulkCopy = new SqlBulkCopy(connString);
                bulkCopy.DestinationTableName = "APIDX1_Script";
                bulkCopy.WriteToServer(dt);
            }
        }
    });






    private async Task SaveToFile6(UploadFile file)
    {
        if (File6Clear)
        {
            // File1Clear 为真时需要先删除所有数据再插入
            Cssc1Service.Truncate6();
        }

        // Server Side 使用
        // Web Assembly 模式下必须使用 webapi 方式去保存文件到服务器或者数据库中
        // 生成写入文件名称
        var fileName = Path.Combine(WebHost.WebRootPath, $"upload\\APIDX2_Script\\{DateTimeOffset.Now:yyyyMMdd}", $"APIDX2_Script-{file.OriginFileName}");

        var ret = await file.SaveToFileAsync(fileName, file.Size);

        if (ret)
        {
            await ToastService.Success("上传文件", "文件保存成功");
            await ToastService.Success("导入文件", "开始导入文件 ...");
            await ImportFile6(fileName);
        }
        else
        {
            await ToastService.Error("上传文件", "文件保存失败");
        }


        // MiniExcelLibs.MiniExcel.Query
    }

    private Task ImportFile6(string fileName) => Task.Run(() =>
    {
        using var fs = File.OpenRead(fileName);
        var rows = fs.Query(startCell: "A2").ToList();

        // 构造 DataTable
        var dt = new DataTable();
        dt.Columns.Add(new DataColumn("DX2SIDN", typeof(string)));
        dt.Columns.Add(new DataColumn("DX2CSMC", typeof(string)));
        dt.Columns.Add(new DataColumn("DX2CSPY", typeof(string)));
        dt.Columns.Add(new DataColumn("DX2CSYM", typeof(string)));
        dt.Columns.Add(new DataColumn("bit", typeof(string)));
        dt.Columns.Add(new DataColumn("DX2CLTYPES", typeof(string)));
        dt.Columns.Add(new DataColumn("DXJSCS", typeof(string)));
        dt.Columns.Add(new DataColumn("DX2CLBF", typeof(string)));
        dt.Columns.Add(new DataColumn("DX2MAX", typeof(string)));
        dt.Columns.Add(new DataColumn("DX2MIN", typeof(string)));
        dt.Columns.Add(new DataColumn("DX2BBS", typeof(string)));
        dt.Columns.Add(new DataColumn("FileName", typeof(string)));

        var url1 = fileName.Replace(WebHost.WebRootPath, "").Replace("\\", "/");


        for (var index = 0; index < rows.Count; index += 1)
        {
            dt.Rows.Add(rows[index].A, rows[index].B, rows[index].C, rows[index].D, rows[index].E, rows[index].F, rows[index].G, rows[index].H, rows[index].I, rows[index].J, rows[index].K, url1);
        }
        dt.AcceptChanges();

        if (dt.Rows.Count > 0)
        {
            // 插入数据库
            var connString = Configuration.GetConnectionString("zxrh");
            if (!string.IsNullOrEmpty(connString))
            {
                using var bulkCopy = new SqlBulkCopy(connString);
                bulkCopy.DestinationTableName = "APIDX2_Script";
                bulkCopy.WriteToServer(dt);
            }
        }
    });









}

