// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapAdmin.DataAccess.PetaPoco.Services;
using Longbow.Tasks;

namespace BootstrapAdmin.Web.Jobs;

/// <summary>
/// 
/// </summary>
public class ProcessDataJob1 : ITask
{
    private IDBManager DBManager { get; set; }

    private ILogger<ProcessDataJob1> Logger { get; set; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="provider"></param>
    public ProcessDataJob1(IServiceProvider provider)
    {
        DBManager = provider.GetRequiredService<IDBManager>();
        Logger = provider.GetRequiredService<ILogger<ProcessDataJob1>>();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public Task Execute(CancellationToken cancellationToken)
    {
         


        using var db = DBManager.Create("zxrh");
        try
        {
            db.CommandTimeout = 100 * 2000;
            db.BeginTransaction();

            // 获得数据

            var items = db.Fetch<Poco>("SELECT  FBILLNO,XQHH,ID, YCLPH, MXQSL, jskcsl,jskcbhxbcsl from T_PLN_FORECAST_ITM_MXQ    where FCANCELSTATUS='A' and FCLOSESTATUS='A'     order by YCLPH, FSTARTDATE, BOMHH  ,XQHH  ");
            //清除历史数据
            db.Execute("truncate table T_PLN_FORECAST_ITM_MXQ_LJDJ ");
            //执行查询判断
            var ph = "";
            var dh = "";
            var kcl = 0d;
            var kcl1 = 0d;
            var kclbh = 0d;
            var kclbh1 = 0d;
            var id = 0;
            //循环判断
            bool firstRow = true;

            for (var index = 0; index < items.Count; index++)
            {
                var item = items[index];

                id = item.Id;
                if (ph == "" && dh == "")
                {
                    ph = item.YCLPH;
                    dh = item.FBILLNO;
                    //jskcsl 即时库存数量  减  MXQSL 毛需求数量
                    kcl = item.jskcsl - item.MXQSL;
                    //jskcbhxbcsl 即时库存数量（不含线边仓）  减  MXQSL 毛需求数量
                    kclbh = 0;
                    // 0 减 MXQSL 毛需求数量

                    if (kcl <= 0)
                    {
                        kcl1 = 0 - item.MXQSL;

                    }
                    else
                    {
                        kcl1 = kcl;

                    }

                    if (kcl > 0)
                    {


                        kclbh = 0;


                    }
                    if (kcl < kcl1)
                    {
                        kclbh = 0 - item.MXQSL;


                    }
                    else
                    {
                        if (kcl < 0)
                        {

                            kclbh = kcl;

                        }
                        else
                        {
                            kclbh = 0;

                        }

                    }




                    // 0 减 MXQSL 毛需求数量

                    kclbh1 = 1;
                    db.Execute("insert T_PLN_FORECAST_ITM_MXQ_LJDJ (ID, LJDJ,YLJDJ,LJDJBHXBC,YLJDJBHXBC,FBILLNO) Values (@0, @1, @2, @3,@4,@5)", id, kcl, kcl1, kclbh, kclbh1, dh);
                }
                else
                {
                    if (item.YCLPH == ph)
                    {
                        kcl -= item.MXQSL;
                        kcl1 = 0 - item.MXQSL;
                        //kcl1 = kcl;

                        //发生负数时的判断，
                        if (kcl == kcl1)
                        {

                            kcl1 = kcl;



                        }
                        if (kcl < kcl1)
                        {
                            kcl1 = 0 - item.MXQSL;


                        }
                        else
                        {
                            kcl1 = kcl;

                        }

                        //升级判断正数 0 ，负数显示 负数
                        if (kcl > kcl1)
                        {

                            if (kcl < 0)
                            {

                                kclbh = kcl;

                            }
                            else
                            {
                                kclbh = 0;

                            }



                        }
                        if (kcl < kcl1)
                        {
                            kclbh = 0 - item.MXQSL;


                        }
                        else
                        {

                            if (kcl < 0)
                            {

                                kclbh = kcl;

                            }
                            else
                            {
                                kclbh = 0;

                            }



                        }










                        firstRow = false;
                        // 插入计算结果到临时表

                        kclbh1 = 1;
                        db.Execute("insert T_PLN_FORECAST_ITM_MXQ_LJDJ (ID, LJDJ,YLJDJ,LJDJBHXBC,YLJDJBHXBC,FBILLNO) Values (@0, @1, @2, @3,@4,@5)", id, kcl, kcl1, kclbh, kclbh1, dh);
                    }
                    else
                    {
                        // 插入计算结果到临时表
                        ph = item.YCLPH;
                        dh = item.FBILLNO;
                        kcl = item.jskcsl - item.MXQSL;
                        kcl1 = 0 - item.MXQSL;
                        //kcl1 = kcl;

                        //发生负数时的判断，
                        if (kcl == kcl1)
                        {

                            kcl1 = kcl;


                        }
                        if (kcl < kcl1)
                        {
                            kcl1 = 0 - item.MXQSL;


                        }
                        else
                        {
                            kcl1 = kcl;

                        }


                        //升级判断正数 0 ，负数显示 负数
                        if (kcl > kcl1)
                        {

                            if (kcl < 0)
                            {

                                kclbh = kcl;

                            }
                            else
                            {
                                kclbh = 0 - item.MXQSL;

                            }



                        }
                        if (kcl < kcl1)
                        {
                            kclbh = 0 - item.MXQSL;


                        }
                        else
                        {
                            if (kcl < 0)
                            {

                                kclbh = kcl;

                            }
                            else
                            {
                                kclbh = 0;

                            }

                        }


                        firstRow = true;

                        kclbh1 = 2;

                        db.Execute("insert T_PLN_FORECAST_ITM_MXQ_LJDJ (ID, LJDJ,YLJDJ,LJDJBHXBC,YLJDJBHXBC,FBILLNO) Values (@0, @1, @2, @3,@4,@5)", id, kcl, kcl1, kclbh, kclbh1, dh);
                    }
                }




            }

            db.CompleteTransaction();
        }
        catch (Exception ex)
        {
            db.AbortTransaction();
            Logger.LogError(ex, message: null);
        }

        return Task.CompletedTask;
    }
}

class Poco
{
    public int Id { get; set; }

    public string? FBILLNO { get; set; }

    public string? YCLPH { get; set; }

    public double MXQSL { get; set; }

    public double jskcsl { get; set; }

    public double jskcbhxbcsl { get; set; }
}
