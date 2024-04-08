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
public partial class Can1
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
    private ICan1? Can1Service { get; set; }


    private async Task SaveToFile(UploadFile file)
    {
        if (File1Clear)
        {
            // File1Clear 为真时需要先删除所有数据再插入
            Can1Service.Truncate();
        }

        // Server Side 使用
        // Web Assembly 模式下必须使用 webapi 方式去保存文件到服务器或者数据库中
        // 生成写入文件名称
        var fileName = Path.Combine(WebHost.WebRootPath, $"upload\\CANAPIDQ\\{DateTimeOffset.Now:yyyyMMdd}", $"CANAPIDQ-{file.OriginFileName}");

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
        dt.Columns.Add(new DataColumn("CSDH", typeof(string)));
        dt.Columns.Add(new DataColumn("CSMC", typeof(string)));
        dt.Columns.Add(new DataColumn("CSPY", typeof(string)));
        dt.Columns.Add(new DataColumn("CSYM", typeof(string)));
        dt.Columns.Add(new DataColumn("CLLX", typeof(string)));
        dt.Columns.Add(new DataColumn("CLBF", typeof(string)));       
        dt.Columns.Add(new DataColumn("ZDZ", typeof(string)));
        dt.Columns.Add(new DataColumn("ZXZ", typeof(string)));
        dt.Columns.Add(new DataColumn("BBS", typeof(string)));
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
                bulkCopy.DestinationTableName = "CANAPIDQ";
                bulkCopy.WriteToServer(dt);
            }
        }
    });


    private async Task SaveToFile2(UploadFile file)
    {
        if (File2Clear)
        {
            // File1Clear 为真时需要先删除所有数据再插入
            Can1Service.Truncate2();
        }

        // Server Side 使用
        // Web Assembly 模式下必须使用 webapi 方式去保存文件到服务器或者数据库中
        // 生成写入文件名称
        var fileName = Path.Combine(WebHost.WebRootPath, $"upload\\CANAPIDX1\\{DateTimeOffset.Now:yyyyMMdd}", $"CANAPIDX1-{file.OriginFileName}");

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
        dt.Columns.Add(new DataColumn("CSDH", typeof(string)));
        dt.Columns.Add(new DataColumn("CSMC", typeof(string)));
        dt.Columns.Add(new DataColumn("CSPY", typeof(string)));
        dt.Columns.Add(new DataColumn("CSYM", typeof(string)));
        dt.Columns.Add(new DataColumn("CLLX", typeof(string)));
        dt.Columns.Add(new DataColumn("CLBF", typeof(string)));
        dt.Columns.Add(new DataColumn("ZDZ", typeof(string)));
        dt.Columns.Add(new DataColumn("ZXZ", typeof(string)));
        dt.Columns.Add(new DataColumn("BBS", typeof(string)));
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
                bulkCopy.DestinationTableName = "CANAPIDX1";
                bulkCopy.WriteToServer(dt);
            }
        }
    });



  









}

