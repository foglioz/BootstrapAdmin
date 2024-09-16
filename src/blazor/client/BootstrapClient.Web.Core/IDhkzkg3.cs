// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using PetaPoco;

namespace BootstrapClient.Web.Core;

/// <summary>
/// 数据服务示例接口
/// </summary>
public interface IDhkzkg3
{
    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <returns></returns>
    Page<Dhkzkg3Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="items"></param>
    /// <returns></returns>
    bool DeleteAsync(IEnumerable<Dhkzkg3Entity> items);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    bool SaveAsync(Dhkzkg3Entity item);

    /// <summary>
    /// 获得 全部数据
    /// </summary>
   
    /// <returns></returns>
    List<Dhkzkg3Entity> GetAll();

}
