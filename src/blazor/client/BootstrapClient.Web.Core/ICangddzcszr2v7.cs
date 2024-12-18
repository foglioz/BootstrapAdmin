// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using PetaPoco;

namespace BootstrapClient.Web.Core;

/// <summary>
/// 数据服务示例接口
/// </summary>
public interface ICangddzcszr2v7
{
    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <returns></returns>
    Page<Cangddzcszr2v7Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="items"></param>
    /// <returns></returns>
    bool DeleteAsync(IEnumerable<Cangddzcszr2v7Entity> items);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    bool SaveAsync(Cangddzcszr2v7Entity item);

    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    List<Cangddzcszr2v7Entity> GetAll(Sql sql);
    /// <summary>
    /// 
    /// </summary>
    void Truncate();

}
