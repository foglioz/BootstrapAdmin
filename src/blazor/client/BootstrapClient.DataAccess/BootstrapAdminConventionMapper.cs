// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using PetaPoco;
using System.Reflection;

namespace BootstrapClient.DataAccess.PetaPoco;

class BootstrapAdminConventionMapper : ConventionMapper
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="pocoType"></param>
    /// <returns></returns>
    public override TableInfo GetTableInfo(Type pocoType)
    {
        var ti = base.GetTableInfo(pocoType);
        ti.AutoIncrement = true;

        // 支持 Oracle 数据库
        ti.SequenceName = $"SEQ_{ti.TableName.ToUpperInvariant()}_ID";

        ti.TableName = pocoType.Name switch
        {

            "ZdxxhzxEntity" => "HZX_ZDXX",
            "ZdxxhzxaEntity" => "HZX_ZDXX",
            "ZdxxbydEntity" => "BYD_ZDXX",
            "ZdxxbydaEntity" => "BYD_ZDXX",
            "ZdxxjlEntity" => "JL_ZDXX",
            "ZdxxjlaEntity" => "JL_ZDXX",
            "Jbmbum960v13001Entity" => "UM960_V_1_3_001_FCT_Script",
            "Um960v13001SampleEXEntity" => "UM960_V_1_3_001_FCT_LOG_Sample_EX",
            "DjxxEntity" => "DJXX",
            "BwyjsbztaEntity" => "BWYJSBZT",
            "BwyjsbztEntity" => "BWYJSBZT",
            "Bwyjkg1v1Entity" => "BWYJKG_Script",
            "Bwyjkg2v2Entity" => "BWYJKGDH_Script",
            "Bwyjkg2Entity" => "BWYJKG_Script",
            "Fzzl1v1Entity" => "ZL_Script",
            "Cssc1v1Entity" => "APIDQ_Script",
            "Cssc2v1Entity" => "APIDS_Script",
            "Cssc3v1Entity" => "APIDX1_Script",
            "Mnfztxcs1Entity" => "MNFZTXCSRS422",
            "Mnfztxcs2Entity" => "MNFZTXCAN",
            "Cllxsz1Entity" => "CLLX",
            "Cllxsz2Entity" => "CLLX1",
            "Cllxsz3Entity" => "CLLX1",
            "Cxapidqlog1Entity" => "APIDQ_Log",
            "Cxapidqlog1v1Entity" => "APIDQ_LOG_EX2",
            "Cxapidqlog2Entity" => "APIDS_Log",
            "Cxapidqlog2v1Entity" => "APIDS_LOG_EX2",
            "Cxapidqlog3Entity" => "APIDX1_LOG",
            "Cxapidqlog3v1Entity" => "APIDX1_LOG_EX2",
            "Fzzlupdate1Entity" => "MNFZTXCSRS422",
            "Fzzlupdate1v1Entity" => "GJSJZT",
            "Bdtxszlan1Entity" => "BDSBTXLAN",
            "Bdyllog1Entity" => "BDYLLOG",
            "Bdlllog1Entity" => "BDLLLOG1",
            "Bdlllog2Entity" => "BDLLLOG2",
            "Gddzcszr1Entity" => "GDCSZR1",
            "Gddzcszr2Entity" => "GDCSZR2",
            "Pidkz1Entity" => "PIDDYCGQ1",
            "Pidcjlog1Entity" => "PIDCJLOG",
            "Zllog1Entity" => "ZL_Script_LOG",
            "Bdkzkg1Entity" => "BDKG",
            "Bdkzkgsb1Entity" => "BDKGSB",
            "Bdkzkgsb2Entity" => "BDKGDY",
            "Ckbd1Entity" => "PIDDYCGQ1",
            "Bdda1Entity" => "BDDA",
            "Piddyyclog1Entity" => "PIDDYYCLOG1",
            "Piddyyclog2Entity" => "PIDDYYCLOG2",
            "Bdcgq1Entity" => "BDCGQ",
            "Dhdypz1Entity" => "DHDYPZ",
            "Dhlc1Entity" => "DHLC1",
            "Dhdysf1Entity" => "DHDYSFLX",
            "Dhsyda1Entity" => "DHSYDA",
            "Dhsylog1Entity" => "DHSYLOG",
            "Can1v1Entity" => "CANAPIDQ",
            "Can2v1Entity" => "CANAPIDX1",
            "Can3v1Entity" => "CANZLPZ",
            "Canlanpz1Entity" => "CANLANPZ",
            "Can4v1Entity" => "CANZLPZ",
            "Can5v1Entity" => "CANSJZ2",
            "Can6v1Entity" => "CANAPIDS",
            "Can7v1Entity" => "CANAPIDPQ",
            "Can8v1Entity" => "CANAPIDX2",
            "Can9v1Entity" => "CANAPIDX3",
            "Can10v1Entity" => "CANZE",
            "Can11v1Entity" => "CANLOG",
            "Canlog1Entity" => "CANAPIDQLOG",
            "Canlog2Entity" => "CANAPIDSLOG",
            "Canlog3Entity" => "CANAPIDPQLOG",
            "Canlog4Entity" => "CANAPIDX1LOG",
            "Canlog5Entity" => "CANAPIDX2LOG",
            "Canlog7Entity" => "CANZELOG",
            "Cangzpz1Entity" => "CANGZPZ",
            "Rs422gzpz1Entity" => "CANGZPZ",
            "Rs422lanpz1Entity" => "RS422LANPZ",
            "Rs4227v1Entity" => "RS422ZLPZ",
            "Rs4229v1Entity" => "RS422ZLPZ",
            "Rs42211v1Entity" => "RS422LOG",

            _ => $"{pocoType.Name}s"
        };
        return ti;
    }

    public override Func<object?, object?> GetFromDbConverter(PropertyInfo targetProperty, Type sourceType) => targetProperty.PropertyType.IsEnum && sourceType == typeof(string)
        ? new NumberToEnumConverter(targetProperty.PropertyType).ConvertFromDb
        : base.GetFromDbConverter(targetProperty, sourceType);

    public override Func<object?, object?> GetToDbConverter(PropertyInfo targetProperty) => targetProperty.PropertyType.IsEnum
        ? new NumberToEnumConverter(targetProperty.PropertyType).ConvertToDb
        : base.GetToDbConverter(targetProperty);
}
