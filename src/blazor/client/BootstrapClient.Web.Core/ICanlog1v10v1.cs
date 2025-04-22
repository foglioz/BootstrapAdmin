// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using PetaPoco;

namespace BootstrapClient.Web.Core;

/// <summary>
/// 数据服务示例接口
/// </summary>
public interface ICanlog1v10v1
{
    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <returns></returns>
    Page<Canlog1v10v1Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="items"></param>
    /// <returns></returns>
    bool DeleteAsync(IEnumerable<Canlog1v10v1Entity> items);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    bool SaveAsync(Canlog1v10v1Entity item);



    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    List<Canlog1v10v1Entity> GetAll(Sql sql);
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    bool DeleteAll();
    /// <summary>
    /// 
    /// </summary>
    /// <param name="count"></param>
    /// <param name="itemslog1v10"></param>
    /// <returns></returns>
    bool TryTake(int count, out List<Canlog1v10v1Entity> itemslog1v10);

}
