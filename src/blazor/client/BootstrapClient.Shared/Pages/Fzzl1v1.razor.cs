// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Components;
using BootstrapClient.Web.Shared.Services;
using PetaPoco;
using RJCP.IO.Ports;
using System.Collections.Concurrent;

namespace BootstrapClient.Web.Shared.Pages;

/// <summary>
/// 
/// </summary>
public partial class Fzzl1v1
{
    [Inject]
    [NotNull]
    private IFzzl1v1? Fzzl1v1Service { get; set; }

    [Inject]
    [NotNull]
    private ToastService? ToastService { get; set; }

    [Inject]
    [NotNull]
    private ITableExcelExport? ExcelExport { get; set; }

    [Inject]
    [NotNull]
    private IMnfztxcs1? Mnfztxcs1Service { get; set; }

    [NotNull]
    private ITableSearchModel CustomerSearchModel { get; set; } = new Fzzl1v1SearchModel();

    private IEnumerable<Fzzl1v1Entity>? Data { get; set; }

    [NotNull]
    private Table<Fzzl1v1Entity>? TableFzzl1v1 { get; set; }

    [NotNull]
    private List<Mnfztxcs1Entity>? Items { get; set; }
    private List<ConsoleMessageItem> Messages { get; } = new();

    [Inject]
    [NotNull]
    private ISerialPortFactory? SerialPortFactory { get; set; }

    [Inject]
    [NotNull]
    private IServiceProvider? ServiceProvider { get; set; }

    private static ConcurrentDictionary<int, SendTask> _cache = new();

    [Inject]
    [NotNull]
    private IGddzcszr1? Gddzcszr1Service { get; set; }

    [Inject]
    [NotNull]
    private IGddzcszr2? Gddzcszr2Service { get; set; }


    private string FileName => $"ZL_Script-{DateTime.Now:yyyyMMddHHmmss}.xlsx";

    [NotNull]
    private List<BootstrapClient.DataAccess.Models.Gddzcszr1Entity>? Items1 { get; set; }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        Items = Mnfztxcs1Service.GetAll(new Sql("SELECT * from MNFZTXCSRS422"));

        Items1 = new List<Gddzcszr1Entity>()
        {
            new() { ZLDM = "固定地址参数1" },
            new() { ZLDM = "固定地址参数2" },
        };
    }

    private void OnClickOpen(Mnfztxcs1Entity device)
    {
        var service = SerialPortFactory.GetService(device.ID);
        if (!service.IsOpen)
        {
            var parity = Parity.None;
            if (Enum.TryParse<Parity>(device.Parity, out var p))
            {
                parity = p;
            }
            service.Open(device.JKID, device.BAUD, parity);
            Messages.Add(new()
            {
                Message = $"  {DateTime.Now} : 激活 串口组别：{device.ZBBH} 串口物理接口：{device.JKID}"
            });
        }
    }

    private void OnClickClose(Mnfztxcs1Entity device)
    {
        var service = SerialPortFactory.GetService(device.ID);
        if (service.IsOpen)
        {
            service.Close();
            Messages.Add(new()
            {
                Message = $"  {DateTime.Now} : 断开 串口组别：{device.ZBBH} 串口物理接口：{device.JKID}"
            });
        }
    }

    private bool GetComState(Mnfztxcs1Entity device)
    {
        var service = SerialPortFactory.GetService(device.ID);
        return service.IsOpen;
    }

    private Task<bool> OnSaveAsync(Fzzl1v1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Fzzl1v1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private void OnClickSend(Fzzl1v1Entity entity)
    {
        var task = _cache.GetOrAdd(entity.ID, key => new SendTask
        {
            Entity = entity,
            ServiceProvider = ServiceProvider
        });
        task.Start();
    }

    private static void OnClickStop(Fzzl1v1Entity item)
    {
        if (_cache.TryRemove(item.ID, out var task))
        {
            task.Stop();
        }
    }

    private bool GetSendState(Fzzl1v1Entity item)
    {
        var ret = true;
        if (SerialPortFactory.GetServices().Any(i => i.IsOpen) && !_cache.TryGetValue(item.ID, out _))
        {
            ret = false;
        }
        return ret;
    }

    private bool GetStopState(Fzzl1v1Entity item)
    {
        var ret = true;
        if (SerialPortFactory.GetServices().Any(i => i.IsOpen) && _cache.TryGetValue(item.ID, out _))
        {
            ret = false;
        }
        return ret;
    }

    private Task<QueryData<Fzzl1v1Entity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql(" SELECT * from ZL_Script");
        foreach (var searchs in options.CustomerSearches)
        {
            var f = searchs.GetFilterConditions();
            if (f.FilterAction == FilterAction.GreaterThanOrEqual)
            {
                sql.Where($"{f.FieldKey} >= @0", f.FieldValue);
            }
            else if (f.FilterAction == FilterAction.LessThanOrEqual)
            {
                sql.Where($"{f.FieldKey} <= @0", f.FieldValue);
            }
            else if (f.FilterAction == FilterAction.Contains)
            {
                sql.Where($"{f.FieldKey} like @0", $"%{f.FieldValue}%");
            }
            else
            {
                sql.Where($"{f.FieldKey} = @0", f.FieldValue);
            }
        }
        if (!string.IsNullOrEmpty(options.SortName))
        {
            sql.OrderBy($"{options.SortName} {options.SortOrder}");
        }
        var items = Fzzl1v1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        Data = items.Items;

        var ret = new QueryData<Fzzl1v1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task ExportExcelAsync()
    {
        return Task.CompletedTask;
    }

    private async Task ExportExcelAsync(ITableExportContext<Fzzl1v1Entity> context)
    {
        var sql = new Sql("SELECT * from ZL_Script");

        var options = context.BuildQueryPageOptions();
        foreach (var searchs in options.CustomerSearches)
        {
            var filter = searchs.GetFilterConditions();
            if (filter.Filters != null)
            {
                foreach (var f in filter.Filters)
                {
                    if (f.FilterAction == FilterAction.GreaterThanOrEqual)
                    {
                        sql.Where($"{f.FieldKey} >= @0", f.FieldValue);
                    }
                    else if (f.FilterAction == FilterAction.Contains)
                    {
                        sql.Where($"{f.FieldKey} like @0", $"%{f.FieldValue}%");
                    }
                    else if (f.FilterAction == FilterAction.LessThanOrEqual)
                    {
                        sql.Where($"{f.FieldKey} <= @0", f.FieldValue);
                    }
                    else
                    {
                        sql.Where($"{f.FieldKey} = @0", f.FieldValue);
                    }
                }
            }
        }

        var data = Fzzl1v1Service.GetAll(sql);
        if (data != null)
        {
            var exportTitle = "导出 Excel 操作";
            var option = new ToastOption
            {
                Title = exportTitle,
                Category = ToastCategory.Information,
                Content = "正在导出 Excel 请稍等"
            };
            await ToastService.Show(option);

            var ret = await ExcelExport.ExportAsync(data, TableFzzl1v1.Columns, $"ZL_Script-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

            option = new ToastOption
            {
                Title = exportTitle,
                Category = ret ? ToastCategory.Success : ToastCategory.Error,
                Content = ret ? "文件下载成功" : "文件下载失败"
            };
            await ToastService.Show(option);
        }
        else
        {
            await ToastService.Information("文件下载", "请先查询数据");
        }
    }

    [Inject]
    [NotNull]
    private DialogService? DialogService { get; set; }

    private async Task OnClickPackage(Gddzcszr1Entity entity)
    {
        if (entity.ZLDM == "固定地址参数1")
        {
            await DialogService.Show(new DialogOption()
            {
                Title = "固定地址参数1",
                Component = BootstrapDynamicComponent.CreateComponent<DialogPackage1>(),
                ShowFooter = false
            });
        }
        if (entity.ZLDM == "固定地址参数2")
        {
            await DialogService.Show(new DialogOption()
            {
                Title = "固定地址参数2",
                Component = BootstrapDynamicComponent.CreateComponent<DialogPackage2>(),
                ShowFooter = false
            });
        }


    }

    private async Task OnClickLog(Fzzl1v1Entity item)
    {
        if (item.TypeS == "XC")
        {
            await DialogService.Show(new DialogOption()
            {
                Title = $"{item.SNAME} 日志",
                Component = BootstrapDynamicComponent.CreateComponent<DialogLog1>(new Dictionary<string, object?>
                {
                    { "Entity", item }
                }),
            });
        }
    }
}
