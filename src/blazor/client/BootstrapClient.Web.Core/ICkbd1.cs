// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using PetaPoco;

namespace BootstrapClient.Web.Core;

/// <summary>
/// 数据服务示例接口
/// </summary>
public interface ICkbd1
{
    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <returns></returns>
    Page<Ckbd1Entity> GetItemsByPageIndex(int pageIndex, int pageItems, Sql sql);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="items"></param>
    /// <returns></returns>
    bool DeleteAsync(IEnumerable<Ckbd1Entity> items);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    bool SaveAsync(Ckbd1Entity item);

    /// <summary>
    /// 获得 全部数据
    /// </summary>
    /// <returns></returns>
    List<Ckbd1Entity> GetAll();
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
    /// 重置标定时间方法
    /// </summary>
    void ResetPIDTime();

    /// <summary>
    /// 设置稳定时间方法
    /// </summary>
    /// <param name="id"></param>
    /// <param name="value"></param>
    void UpdateStableTime(int id, DateTime? value);
    /// <summary>
    /// 删除曲线历史数据
    /// </summary>
    void Truncate1();
}
