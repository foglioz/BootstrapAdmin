// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone


using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BootstrapClient.Web.Shared.Components;


/// <summary>
/// 
/// </summary>
public partial class DialogPackage
{
    [Inject]
    [NotNull]
    private IGddzcszr1? Gddzcszr1Service { get; set; }
    private async Task OnClickSend()
    {
        await Task.Delay(10);
    }
    private Task<bool> OnSaveAsync(Gddzcszr1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Gddzcszr1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
    private Task<QueryData<Gddzcszr1Entity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from GDCSZR1");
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
        var items = Gddzcszr1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);         

        var ret = new QueryData<Gddzcszr1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }
}
