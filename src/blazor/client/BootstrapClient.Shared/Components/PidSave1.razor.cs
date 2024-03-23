// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;

namespace BootstrapClient.Web.Shared.Components;

/// <summary>
/// 
/// </summary>
public partial class PidSave1
{
    [Inject]
    [NotNull]
    private IPidcjlog1? Pidcjlog1Service { get; set; }

    [Inject]
    [NotNull]
    private ToastService? ToastService { get; set; }

    [Inject]
    [NotNull]
    private DownloadService? DownloadService { get; set; }

    [Inject]
    [NotNull]
    private ITableExport? ExcelExport { get; set; }

    [NotNull]
    private ITableSearchModel CustomerSearchModel { get; set; } = new Pidcjlog1SearchModel();

    private IEnumerable<Pidcjlog1Entity>? Data { get; set; }

    [NotNull]
    private Table<Pidcjlog1Entity>? TablePidcjlog1 { get; set; }
    [NotNull]
    private List<BootstrapClient.DataAccess.Models.Pidcjlog1Entity>? Items1 { get; set; }

    private Task<bool> OnSaveAsync(Pidcjlog1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Pidcjlog1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }


    private Task<QueryData<Pidcjlog1Entity>> OnQueryAsync(QueryPageOptions options)
    {
        var items = Pidcjlog1Service.GetTop();
        var ret = new QueryData<Pidcjlog1Entity>()
        {
            Items = items
        };
        return Task.FromResult(ret);
    }





}
