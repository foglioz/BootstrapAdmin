// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapAdmin.DataAccess.PetaPoco.Services;
using Longbow.Tasks;
using System.Collections.Generic;

namespace BootstrapAdmin.Web.Jobs;

/// <summary>
/// 
/// </summary>
public class ProcessDataJob3 : ITask
{
    private IDBManager DBManager { get; set; }
    private ILogger<ProcessDataJob3> Logger { get; set; }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="provider"></param>
    public ProcessDataJob3(IServiceProvider provider)
    {
        DBManager = provider.GetRequiredService<IDBManager>();
        Logger = provider.GetRequiredService<ILogger<ProcessDataJob3>>();
    }

    class Poco
    {
        public int ID { get; set; }
        public string DQCLTYPES { get; set; }
        public string DSYSZ { get; set; }
        public string DSJSCS { get; set; }
        public string DSSIDN { get; set; }
        public string DSBBS { get; set; }

    }



    /// <summary>
    /// 
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public Task Execute(CancellationToken cancellationToken)
    {
        // 基础数据 任务二  更新快摇数据-工程值  任务二

        using var db = DBManager.Create("zxrh");


        try
        {
            db.CommandTimeout = 100 * 2000;
            db.BeginTransaction();
            // 获得数据

            var items = db.Fetch<Poco>("SELECT DQSIDN ,DQJSCS ,DQYSZ,DQBBS ,DQGCZ ,ID  FROM APIDQ_Script where DQCLTYPES='20' ");

            var id = 0;
            var lx = "";
            var sid = "";
            var bbs = "";
            //循环判断
            bool firstRow = true;
            for (var index = 0; index < items.Count; index++)
            {
                var item = items[index];
                var ysz = item.DSYSZ;
                int ysz10 = Convert.ToInt32(ysz, 2);
                var cs = item.DSJSCS;
                int cs10 = Convert.ToInt32(cs, 2);
                var gcl = "";

                id = item.ID;
                if (lx == "" && sid == "" && ysz10 > 0)
                {
                    lx = item.DQCLTYPES;
                    sid = item.DSSIDN;
                    bbs = item.DSBBS;

                    int gcln = ysz10 / cs10;

                    gcl = $"{gcln}";

                }
                else 
                {
                    lx = item.DQCLTYPES;
                    sid = item.DSSIDN;
                    bbs = item.DSBBS;
                    gcl =$"0";


                }
                //插入存储过程 
                db.Execute("  insert APIDQ_LOG_EX2 (YSID,DQSIDN,DQBBS,DQGCZ) Values (@0, @1, @2, @3)", id, sid, bbs, gcl );
                //更新回写 实时显示
                db.Execute("  merge into APIDQ_Script   TARGET   USING( SELECT   A.DQSIDN,A.DQBBS  ,B.DQGCZ  FROM APIDQ_Script A   LEFT JOIN   (SELECT DISTINCT  max(ID)as  idN,DQSIDN ,DQGCZ   FROM APIDQ_LOG_EX2  GROUP BY  DQSIDN,DQGCZ  )         B on A.DQSIDN=B.DQSIDN ) SOURCE  ON (TARGET.DQSIDN=SOURCE.DQSIDN and  TARGET.DQBBS=SOURCE.DQBBS   )  WHEN MATCHED THEN  UPDATE  SET  TARGET.DQGCZ=SOURCE.DQGCZ  ; ");
                db.CompleteTransaction();
            }
        }
        catch (Exception ex)
        {
            db.AbortTransaction();
            Logger.LogError(ex, message: null);
        }

        return Task.CompletedTask;
    }
}






