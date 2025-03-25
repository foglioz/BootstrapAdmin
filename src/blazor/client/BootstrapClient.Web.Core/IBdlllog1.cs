// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using PetaPoco;

namespace BootstrapClient.Web.Core;

/// <summary>
/// 数据服务示例接口
/// </summary>
public interface IBdlllog1
{
    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <returns></returns>
    Page<Bdlllog1Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="items"></param>
    /// <returns></returns>
    bool DeleteAsync(IEnumerable<Bdlllog1Entity> items);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="itemc"></param>
    /// <returns></returns>
    bool Save(Bdlllog1Entity itemc);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    bool SaveAsync(Bdlllog1Entity item);

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    bool DeleteAll();


    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    List<Bdlllog1Entity> GetAll(Sql sql);

}
