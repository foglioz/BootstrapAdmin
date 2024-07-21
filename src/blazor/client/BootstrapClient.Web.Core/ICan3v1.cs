// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using PetaPoco;

namespace BootstrapClient.Web.Core;

/// <summary>
/// 数据服务示例接口
/// </summary>
public interface ICan3v1
{
    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <returns></returns>
    Page<Can3v1Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="items"></param>
    /// <returns></returns>
    bool DeleteAsync(IEnumerable<Can3v1Entity> items);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    bool SaveAsync(Can3v1Entity item);



    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="count"></param>
    /// <returns></returns>
    void UpdateCount(int id, int count);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="mark"></param>
    /// <returns></returns>
    void UpdateMark(int id, bool mark);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="lj"></param>
    /// <returns></returns>
    void UpdateLJ(int id, bool lj);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="mode"></param>
    /// <returns></returns>
    void UpdateMode(int id, bool mode);


    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    List<Can3v1Entity> GetAll(Sql sql);
}
