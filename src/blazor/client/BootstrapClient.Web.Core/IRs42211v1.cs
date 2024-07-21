// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using PetaPoco;

namespace BootstrapClient.Web.Core;

/// <summary>
/// 数据服务示例接口
/// </summary>
public interface IRs42211v1
{
    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <returns></returns>
    Page<Rs42211v1Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="items"></param>
    /// <returns></returns>
    bool DeleteAsync(IEnumerable<Rs42211v1Entity> items);
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    bool DeleteAll();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    bool SaveAsync(Rs42211v1Entity item);

    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    List<Rs42211v1Entity> GetAll(Sql sql);

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    List<Rs42211v1Entity> GetItemsById(int id, string zlmc, string xyid);

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    Rs42211v1Entity? GetItemsByZldh(string zldh, string xyid);

}
