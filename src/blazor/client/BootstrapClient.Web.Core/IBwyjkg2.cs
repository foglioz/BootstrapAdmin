// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using PetaPoco;

namespace BootstrapClient.Web.Core;


/// <summary>
/// 数据服务示例接口
/// </summary>
public interface IBwyjkg2
{
    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <returns></returns>
    Page<Bwyjkg2Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql);

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    bool SaveToFile();

    /// <summary>
    /// 
    /// </summary>
    void Truncate();
    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    List<Bwyjkg2Entity> GetAll(Sql sql);

}

