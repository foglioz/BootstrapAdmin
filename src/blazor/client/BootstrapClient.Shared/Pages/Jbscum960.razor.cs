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
public partial class Jbscum960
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
    private IJbscum960? Jbscum960Service { get; set; }


    private async Task SaveToFile(UploadFile file)
    {
        if (File1Clear)
        {
            // File1Clear 为真时需要先删除所有数据再插入
            Jbscum960Service.Truncate();
        }

        // Server Side 使用
        // Web Assembly 模式下必须使用 webapi 方式去保存文件到服务器或者数据库中
        // 生成写入文件名称
        var fileName = Path.Combine(WebHost.WebRootPath, $"upload\\UM960V1.3\\{DateTimeOffset.Now:yyyyMMdd}", $"UM960V13001-{file.OriginFileName}");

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
        dt.Columns.Add(new DataColumn("Product", typeof(string)));
        dt.Columns.Add(new DataColumn("TestClass", typeof(string)));
        dt.Columns.Add(new DataColumn("TestName", typeof(string)));
        dt.Columns.Add(new DataColumn("TestInstructions", typeof(string)));
        dt.Columns.Add(new DataColumn("TargetInstruction", typeof(string)));
        dt.Columns.Add(new DataColumn("CommunicationMethod", typeof(string)));
        dt.Columns.Add(new DataColumn("Timeout", typeof(string)));
        dt.Columns.Add(new DataColumn("TestDescription", typeof(string)));
        dt.Columns.Add(new DataColumn("TestImpact", typeof(string)));
        dt.Columns.Add(new DataColumn("ProgressBar", typeof(string)));
        dt.Columns.Add(new DataColumn("ErrorCode", typeof(string)));
        dt.Columns.Add(new DataColumn("DatabaseTableName", typeof(string)));
        dt.Columns.Add(new DataColumn("DatabaseTableNameField", typeof(string)));
        dt.Columns.Add(new DataColumn("DatabaseTableNameFieldType", typeof(string)));
        dt.Columns.Add(new DataColumn("DatabaseTableNameField1", typeof(string)));
        dt.Columns.Add(new DataColumn("DatabaseTableNameFieldType1", typeof(string)));
        dt.Columns.Add(new DataColumn("DatabaseTableNameField2", typeof(string)));
        dt.Columns.Add(new DataColumn("DatabaseTableNameFieldType2", typeof(string)));
        dt.Columns.Add(new DataColumn("DatabaseTableNameField3", typeof(string)));
        dt.Columns.Add(new DataColumn("DatabaseTableNameFieldType3", typeof(string)));
        dt.Columns.Add(new DataColumn("FileName", typeof(string)));

        var url1 = fileName.Replace(WebHost.WebRootPath, "").Replace("\\", "/");


        for (var index = 0; index < rows.Count; index += 1)
        {
            dt.Rows.Add(rows[index].A, rows[index].B, rows[index].C, rows[index].D, rows[index].E, rows[index].F, rows[index].G, rows[index].H, rows[index].I, rows[index].J, rows[index].K, rows[index].L, rows[index].M, rows[index].N, rows[index].O, rows[index].P, rows[index].Q, rows[index].R, rows[index].S, rows[index].T,  url1);
        }
        dt.AcceptChanges();

        if (dt.Rows.Count > 0)
        {
            // 插入数据库
            var connString = Configuration.GetConnectionString("zxrh");
            if (!string.IsNullOrEmpty(connString))
            {
                using var bulkCopy = new SqlBulkCopy(connString);
                bulkCopy.DestinationTableName = "UM960_V_1_3_001_FCT_Script";
                bulkCopy.WriteToServer(dt);
            }
        }
    });


    private async Task SaveToFile2(UploadFile file)
    {


        if (File2Clear)
        {
            // File1Clear 为真时需要先删除所有数据再插入
            Jbscum960Service.Truncate2();
        }

        // Server Side 使用
        // Web Assembly 模式下必须使用 webapi 方式去保存文件到服务器或者数据库中
        // 生成写入文件名称
        var fileName = Path.Combine(WebHost.WebRootPath, $"upload\\stk\\{DateTimeOffset.Now:yyyyMMdd}", $"BYD-SMT-SPI-STK-{file.OriginFileName}");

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

        //MiniExcelLibs.MiniExcel.Query

    }

    private Task ImportFile2(string fileName) => Task.Run(() =>
    {
        using var fs = File.OpenRead(fileName);
        var rows = fs.QueryRange(startCell: "A9").ToList();

        // 构造 DataTable
        var dt = new DataTable();
        dt.Columns.Add(new DataColumn("Date", typeof(string)));
        dt.Columns.Add(new DataColumn("Time", typeof(string)));
        dt.Columns.Add(new DataColumn("PanelId", typeof(string)));
        dt.Columns.Add(new DataColumn("Board", typeof(string)));

        dt.Columns.Add(new DataColumn("Location", typeof(string)));
        dt.Columns.Add(new DataColumn("Feature", typeof(string)));
        dt.Columns.Add(new DataColumn("HeightResult", typeof(string)));
        dt.Columns.Add(new DataColumn("Height", typeof(string)));
        dt.Columns.Add(new DataColumn("HeightUpFail", typeof(string)));
        dt.Columns.Add(new DataColumn("HeightLowFail", typeof(string)));
        dt.Columns.Add(new DataColumn("HeightTarget", typeof(string)));
        dt.Columns.Add(new DataColumn("AreaResult", typeof(string)));
        dt.Columns.Add(new DataColumn("Area", typeof(string)));
        dt.Columns.Add(new DataColumn("AreaUpFail", typeof(string)));
        dt.Columns.Add(new DataColumn("AreaLowFail", typeof(string)));
        dt.Columns.Add(new DataColumn("AreaTarget", typeof(string)));
        dt.Columns.Add(new DataColumn("VolumeResult", typeof(string)));
        dt.Columns.Add(new DataColumn("Volume", typeof(string)));
        dt.Columns.Add(new DataColumn("VolumeUpFail", typeof(string)));
        dt.Columns.Add(new DataColumn("VolumeLowFail", typeof(string)));
        dt.Columns.Add(new DataColumn("VolumeTarget", typeof(string)));
        dt.Columns.Add(new DataColumn("Valid", typeof(string)));
        dt.Columns.Add(new DataColumn("RegResult", typeof(string)));
        dt.Columns.Add(new DataColumn("XOffset", typeof(string)));
        dt.Columns.Add(new DataColumn("YOffset", typeof(string)));
        dt.Columns.Add(new DataColumn("RegShort", typeof(string)));
        dt.Columns.Add(new DataColumn("RegLong", typeof(string)));
        dt.Columns.Add(new DataColumn("RegShortFail", typeof(string)));
        dt.Columns.Add(new DataColumn("RegLongFail", typeof(string)));
        dt.Columns.Add(new DataColumn("BridgeResult", typeof(string)));
        dt.Columns.Add(new DataColumn("BridgeLength", typeof(string)));
        dt.Columns.Add(new DataColumn("BridgeFail", typeof(string)));
        dt.Columns.Add(new DataColumn("PrintSpeed", typeof(string)));
        dt.Columns.Add(new DataColumn("PrintPressure", typeof(string)));
        dt.Columns.Add(new DataColumn("Snapoffspeed", typeof(string)));
        dt.Columns.Add(new DataColumn("PrintDirection", typeof(string)));
        dt.Columns.Add(new DataColumn("Squeegeeusecount", typeof(string)));
        dt.Columns.Add(new DataColumn("Printgap", typeof(string)));
        dt.Columns.Add(new DataColumn("Squeegeeangle", typeof(string)));
        dt.Columns.Add(new DataColumn("PCBquantity", typeof(string)));
        dt.Columns.Add(new DataColumn("PCBcount", typeof(string)));
        dt.Columns.Add(new DataColumn("Module", typeof(string)));
        dt.Columns.Add(new DataColumn("Review", typeof(string)));
        dt.Columns.Add(new DataColumn("ErrorCode", typeof(string)));
        dt.Columns.Add(new DataColumn("ErrorContent", typeof(string)));
        dt.Columns.Add(new DataColumn("FileName", typeof(string)));

        var url = fileName.Replace(WebHost.WebRootPath, "").Replace("\\", "/");

        for (var index = 0; index < rows.Count; index += 1)
        {
            dt.Rows.Add(rows[index].A, rows[index].B, rows[index].C, rows[index].D, rows[index].E, rows[index].F, rows[index].G, rows[index].H, rows[index].I, rows[index].J, rows[index].K, rows[index].L, rows[index].M, rows[index].N, rows[index].O, rows[index].P, rows[index].Q, rows[index].R, rows[index].S, rows[index].T, rows[index].U, rows[index].V, rows[index].W, rows[index].X, rows[index].Y, rows[index].Z, rows[index].AA, rows[index].AB, rows[index].AC, rows[index].AD, rows[index].AE, rows[index].AF, rows[index].AG, rows[index].AH, rows[index].AI, rows[index].AJ, rows[index].AK, rows[index].AL, rows[index].AM, rows[index].AN, rows[index].AO, rows[index].AP, rows[index].AQ, rows[index].AR, rows[index].AS, url);
        }
        dt.AcceptChanges();


        if (dt.Rows.Count > 0)
        {
            // 插入数据库
            var connString = Configuration.GetConnectionString("zxrh");
            if (!string.IsNullOrEmpty(connString))
            {
                using var bulkCopy = new SqlBulkCopy(connString);
                foreach (DataColumn column in dt.Columns)
                {
                    bulkCopy.ColumnMappings.Add(column.ColumnName, column.ColumnName);
                }
                bulkCopy.DestinationTableName = "BYD_SMT_SPI_9";
                bulkCopy.WriteToServer(dt);
            }
        }
    });






}

