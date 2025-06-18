// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using PetaPoco;

namespace BootstrapClient.Web.Core;

/// <summary>
/// 数据服务示例接口
/// </summary>
public interface ICan12v11
{
    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <returns></returns>
    Page<Can12v11Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="items"></param>
    /// <returns></returns>
    bool DeleteAsync(IEnumerable<Can12v11Entity> items);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    bool SaveAsync(Can12v11Entity item);

    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    List<Can12v11Entity> GetAll(Sql sql);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="sql"></param>
    void Execute(Sql sql);

    /// <summary>
    /// 
    /// </summary>
    void UpdateResetGcz();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="items"></param>
    void Update(List<Can12v11Entity> items);
    /// <summary>
    /// 
    /// </summary>
    void Truncate();
    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="val"></param>
    /// <param name="gzz"></param>
    void UpdateGZById(int id, bool val, string gzz);
    /// <summary>
    /// 
    /// </summary>
    void UpdateResetGzzAll();
    /// <summary>
    /// 
    /// </summary>
    void UpdateGzzAll();

}
