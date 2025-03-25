// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using PetaPoco;

namespace BootstrapClient.Web.Core;

/// <summary>
/// 数据服务示例接口
/// </summary>
public interface IPidcjlog1
{
    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <returns></returns>
    Page<Pidcjlog1Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="items"></param>
    /// <returns></returns>
    bool DeleteAsync(IEnumerable<Pidcjlog1Entity> items);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    bool SaveAsync(Pidcjlog1Entity item);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="itemc"></param>
    /// <returns></returns>
    bool Save(Pidcjlog1Entity itemc);

    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    List<Pidcjlog1Entity> GetAll(Sql sql);

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    bool DeleteAll();


    /// <summary>
    /// 获得 数据库前 10 个
    /// </summary>
    /// <returns></returns>
    List<Pidcjlog1Entity> GetTop();
}
