// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using PetaPoco;

namespace BootstrapClient.Web.Core;

/// <summary>
/// 数据服务示例接口
/// </summary>
public interface ICanyjdhsjlog
{
    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <returns></returns>
    Page<CanyjdhsjlogEntity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="items"></param>
    /// <returns></returns>
    bool DeleteAsync(IEnumerable<CanyjdhsjlogEntity> items);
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
    bool SaveAsync(CanyjdhsjlogEntity item);

    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    List<CanyjdhsjlogEntity> GetAll(Sql sql);

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    List<CanyjdhsjlogEntity> GetItemsById(int id, string zlmc, string xyid);

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    CanyjdhsjlogEntity? GetItemsByZldh(string zldh, string xyid);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="items"></param>
    void Update(List<Can8v7Entity> items);


    /// <summary>
    /// 
    /// </summary>
    /// <param name="count"></param>
    /// <param name="itemsyjdhsjlog"></param>
    /// <returns></returns>
    bool TryTake(int count, out List<CanyjdhsjlogEntity> itemsitemsyjdhsjlog);
}
