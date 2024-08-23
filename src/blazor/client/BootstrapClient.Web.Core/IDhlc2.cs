// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using PetaPoco;

namespace BootstrapClient.Web.Core;

/// <summary>
/// 数据服务示例接口
/// </summary>
public interface IDhlc2
{
    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <returns></returns>
    Page<Dhlc2Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="items"></param>
    /// <returns></returns>
    bool DeleteAsync(IEnumerable<Dhlc2Entity> items);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    bool SaveAsync(Dhlc2Entity entity);

    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <returns></returns>
    List<Dhlc2Entity> GetAll(Sql? sql = null);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    bool UpdateItemStartTime(int id);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    bool UpdateItemEndTime(int id);

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    bool ResetTime();

   
}
