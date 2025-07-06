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
            "Bdtxszlan1Entity" => "BDSBTXLAN",
            "Bdtxszlan2Entity" => "BDSBTXLAN1",
            "Bdtxszlan3Entity" => "BDSBTXLAN1",
            "Bdyllog1Entity" => "BDYLLOG",
            "Bdlllog1Entity" => "BDLLLOG1",
            "Bdlllog2Entity" => "BDLLLOG2",
            "Bdkzkg1Entity" => "BDKG",
            "Bdkzkgsb1Entity" => "BDKGSB",
            "Bdkzkgsb2Entity" => "BDKGDY",
            "Bdda1Entity" => "BDDA",
            "Bdcgq1Entity" => "BDCGQ",
            "BdmsEntity" => "PIDMS",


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

            "Fzzl1v1Entity" => "ZL_Script",
            "Gddzcszr1Entity" => "GDCSZR1",
            "Gddzcszr2Entity" => "GDCSZR2",
            "Pidkz1Entity" => "PIDDYCGQ1",
            "Pidcjlog1Entity" => "PIDCJLOG",
            "Zllog1Entity" => "ZL_Script_LOG",

            "Ckbd1Entity" => "PIDDYCGQ1",

            "Piddyyclog1Entity" => "PIDDYYCLOG1",
            "Piddyyclog2Entity" => "PIDDYYCLOG2",

            "Dhdypz1Entity" => "DHDYPZ",
            "Dhdypz2Entity" => "DHDYPZ2",
            "Dhdypz3Entity" => "DHDYPZ3",
            "Dhkzkgsb3Entity" => "DHKGSB3",
            "Dhlc1Entity" => "DHLC1",
            "Dhlc2Entity" => "DHLC2",
            "Dhdysf1Entity" => "DHDYSFLX",
            "Dhdysf2Entity" => "DHDYSFLX2",
            "Dhsyda1Entity" => "DHSYDA",
            "Dhsyda2Entity" => "DHSYDA2",
            "Dhsyda3Entity" => "DHSYDA3",
            "Dhsylog1Entity" => "DHSYLOG",
            "Dhsylog2Entity" => "DHSYLOG2",
            "Dhlllan2Entity" => "DHLLLAN2",
            "Dhlcpz2Entity" => "DHLC2",
            "Dhlcpz3Entity" => "DHLC3",
            "Dhlcpz4Entity" => "DHLC4",

            "Dhlllog2Entity" => "DHLLLOG2",
            "Dhkzkg3Entity" => "DHKG3",
            "Dhzkjlan3Entity" => "DHZKJLAN3",

            "Can1v1Entity" => "CANAPIDQ",
            "Can1v2Entity" => "CANAPIDQ2",
            "Can1v3Entity" => "CANAPIDQ3",
            "Can1v4Entity" => "CANAPIDQ4",
            "Can1v5Entity" => "CANAPIDQ5",
            "Can1v5v1Entity" => "CANAPIDQ5",
            "Can1v6Entity" => "CANAPIDQ6",
            "Can1v7Entity" => "CANAPIDQ7",
            "Can1v8Entity" => "CANAPIDQ8",
            "Can1v9Entity" => "CANAPIDQ9",
            "Can1v10Entity" => "CANAPIDQ10",
            "Can1v11Entity" => "CANAPIDQ11",


            "Can1v9v1Entity" => "CANAPIDQ9",
            "Can2v1Entity" => "CANAPIDX1",
            "Can2v2Entity" => "CANAPIDX1V2",
            "Can2v3Entity" => "CANAPIDX1V3",
            "Can2v4Entity" => "CANAPIDX1V4",
            "Can2v5Entity" => "CANAPIDX1V5",
            "Can2v11Entity" => "CANAPIDX1V11",
            "Can2v6Entity" => "CANAPIDX1V6",
            "Can2v7Entity" => "CANAPIDX1V7",
            "Can2v8Entity" => "CANAPIDX1V8",
            "Can2v9Entity" => "CANAPIDX1V9",
            "Can2v10Entity" => "CANAPIDX1V10",

            "Can3v1Entity" => "CANZLPZ",
            "Can3v2Entity" => "CANGDDZCSZRCD",
            "Can3v3Entity" => "CANGDDZCSZRCD",
            "Can3v4Entity" => "CANGDDZCSZRCD",
            "Canlanpz1Entity" => "CANLANPZ",
            "Can4v1Entity" => "CANZLPZ",
            "Can5v1Entity" => "CANSJZ2",
            "Can6v1Entity" => "CANAPIDS",
            "Can6v3Entity" => "CANAPIDS3",
            "Can6v5Entity" => "CANAPIDS5",
            "Can6v7Entity" => "CANAPIDS7",
            "Can6v9Entity" => "CANAPIDS9",
            "Can6v11Entity" => "CANAPIDS11",

            "Can7v1Entity" => "CANAPIDPQ",
            "Can7v2Entity" => "CANAPIDPQ2",
            "Can7v3Entity" => "CANAPIDPQ3",
            "Can7v5Entity" => "CANAPIDPQ5",
            "Can7v9Entity" => "CANAPIDPQ9",
            "Can8v1Entity" => "CANAPIDX2",
            "Can8v2Entity" => "CANAPIDX2V2",
            "Can8v3Entity" => "CANAPIDX2V3",
            "Can8v5Entity" => "CANAPIDX2V5",
            "Can8v6Entity" => "CANAPIDX2V6",
            "Can8v7Entity" => "CANAPIDX2V7",
            "Can8v8Entity" => "CANAPIDX2V8",
            "Can8v9Entity" => "CANAPIDX2V9",
            "Can8v10Entity" => "CANAPIDX2V10",
            "Can8v11Entity" => "CANAPIDX2V11",

            "Can9v1Entity" => "CANAPIDX3",
            "Can9v2Entity" => "CANAPIDX3V2",
            "Can9v5Entity" => "CANAPIDX3V5",
            "Can9v9Entity" => "CANAPIDX3V9",
            "Can9v11Entity" => "CANAPIDX3V11",


            "Canda1Entity" => "CANDA",
            "Canda2Entity" => "CANDA2",
            "Canda3Entity" => "CANDA3",
            "Can10v1Entity" => "CANZE",
            "Can10v9Entity" => "CANZE9",
            "Can11v1Entity" => "CANLOG",
            "Can11v2Entity" => "CANZRLOG",

            "CanyjdhsjlogEntity" => "CANYJDHLOG",


            "Can12v1Entity" => "CANAPIDX4",
            "Can12v2Entity" => "CANAPIDX4V2",
            "Can12v5Entity" => "CANAPIDX4V5",
            "Can12v6Entity" => "CANAPIDX4V6",
            "Can12v7Entity" => "CANAPIDX4V7",
            "Can12v8Entity" => "CANAPIDX4V8",
            "Can12v9Entity" => "CANAPIDX4V9",
            "Can12v10Entity" => "CANAPIDX4V10",
            "Can12v11Entity" => "CANAPIDX4V11",

            "Can13v11Entity" => "CANAPIOBC11",


            "Can13v9Entity" => "CANAPIDX5V9",

            "Can14v3Entity" => "CANAPIDX6V3",

            "Canlog1Entity" => "CANAPIDQLOG",
            "Canlog1v1Entity" => "CANAPIDQLOG",
            "Canlog1v2Entity" => "CANAPIDQ2LOG",
            "Canlog1v2v1Entity" => "CANAPIDQ2LOG",
            "Canlog1v3Entity" => "CANAPIDQ3LOG",
            "Canlog1v4Entity" => "CANAPIDQ4LOG",
            "Canlog1v4v1Entity" => "CANAPIDQ4LOG",
            "Canlog1v5Entity" => "CANAPIDQ5LOG",
            "Canlog1v5v1Entity" => "CANAPIDQ5LOG",
            "Canlog1v6Entity" => "CANAPIDQ6LOG",
            "Canlog1v6v1Entity" => "CANAPIDQ6LOG",
            "Canlog1v7Entity" => "CANAPIDQ7LOG",
            "Canlog1v7v1Entity" => "CANAPIDQ7LOG",
            "Canlog1v8Entity" => "CANAPIDQ8LOG",
            "Canlog1v8v1Entity" => "CANAPIDQ8LOG",
            "Canlog1v9Entity" => "CANAPIDQ9LOG",
            "Canlog1v9v1Entity" => "CANAPIDQ9LOG",
            "Canlog1v10Entity" => "CANAPIDQ10LOG",
            "Canlog1v10v1Entity" => "CANAPIDQ10LOG",
            "Canlog1v11Entity" => "CANAPIDQ11LOG",

            "Canlog2Entity" => "CANAPIDSLOG",
            "Canlog2v1v1Entity" => "CANAPIDSLOG",
            "Canlog2v3Entity" => "CANAPIDS3LOG",
            "Canlog2v4Entity" => "CANAPIDX1V4LOG",
            "Canlog2v5Entity" => "CANAPIDS5LOG",
            "Canlog2v5v1Entity" => "CANAPIDS5LOG",
            "Canlog2v7Entity" => "CANAPIDS7LOG",
            "Canlog2v7v1Entity" => "CANAPIDS7LOG",
            "Canlog2v9Entity" => "CANAPIDS9LOG",
            "Canlog2v9v1Entity" => "CANAPIDS9LOG",
            "Canlog2v11Entity" => "CANAPIDS11LOG",

            "Canlog3Entity" => "CANAPIDPQLOG",
            "Canlog3v2Entity" => "CANAPIDPQ2LOG",
            "Canlog3v3Entity" => "CANAPIDPQ3LOG",
            "Canlog3v5Entity" => "CANAPIDPQ5LOG",
            "Canlog3v9Entity" => "CANAPIDPQ9LOG",

            "Canlog4Entity" => "CANAPIDX1LOG",
            "Canlog4v2Entity" => "CANAPIDX1V2LOG",
            "Canlog4v3Entity" => "CANAPIDX1V3LOG",
            "Canlog4v5Entity" => "CANAPIDX1V5LOG",
            "Canlog4v6Entity" => "CANAPIDX1V6LOG",
            "Canlog4v7Entity" => "CANAPIDX1V7LOG",
            "Canlog4v8Entity" => "CANAPIDX1V8LOG",
            "Canlog4v9Entity" => "CANAPIDX1V9LOG",
            "Canlog4v10Entity" => "CANAPIDX1V10LOG",
            "Canlog4v11Entity" => "CANAPIDX1V11LOG",

            "Canlog5Entity" => "CANAPIDX2LOG",
            "Canlog5v2Entity" => "CANAPIDX2V2LOG",
            "Canlog5v3Entity" => "CANAPIDX2V3LOG",
            "Canlog5v5Entity" => "CANAPIDX2V5LOG",
            "Canlog5v6Entity" => "CANAPIDX2V6LOG",
            "Canlog5v7Entity" => "CANAPIDX2V7LOG",
            "Canlog5v8Entity" => "CANAPIDX2V8LOG",
            "Canlog5v9Entity" => "CANAPIDX2V9LOG",
            "Canlog5v10Entity" => "CANAPIDX2V10LOG",
            "Canlog5v11Entity" => "CANAPIDX2V11LOG",


            "Canlog6v5Entity" => "CANAPIDX3V5LOG",
            "Canlog6v11Entity" => "CANAPIDX3V11LOG",


            "Canlog7Entity" => "CANZELOG",
            "Canlog7v2Entity" => "CANAPIDX4V2LOG",
            "Canlog7v5Entity" => "CANAPIDX4V5LOG",
            "Canlog7v6Entity" => "CANAPIDX4V6LOG",
            "Canlog7v8Entity" => "CANAPIDX4V8LOG",
            "Canlog7v9Entity" => "CANZE9LOG",
            "Canlog7v10Entity" => "CANAPIDX4V10LOG",
            "Canlog7v11Entity" => "CANAPIDX4V11LOG",


            "Canlog8Entity" => "CANAPIDX4LOG",
            "Canlog8v7Entity" => "CANAPIDX4V7LOG",
            "Canlog8v9Entity" => "CANAPIDX4V9LOG",
            "Canlog9v9Entity" => "CANAPIDX5V9LOG",


            "Canlog13v11Entity" => "CANAPIOBC11LOG",


            "Cangzpz1Entity" => "CANGZPZ",
            "Cantestda1Entity" => "CANTESTDA",
            "Cangddzcszr1Entity" => "CANGDDZCSZR1",
            "Cangddzcszr2Entity" => "CANGDDZCSZR2",
            "Cangddzcszr3Entity" => "CANGDDZCSZR3",
            "Cangddzcszr4Entity" => "CANGDDZCSZR4",
            "Cangddzcszr5Entity" => "CANGDDZCSZR5",
            "Cangddzcszr6Entity" => "CANGDDZCSZR6",
            "Cangddzcszr7Entity" => "CANGDDZCSZR7",
            "Cangddzcszr8Entity" => "CANGDDZCSZR8",

            "Cangddzcszr1v1Entity" => "CANGDDZCSZR1V1",
            "Cangddzcszr2v1Entity" => "CANGDDZCSZR2V1",
            "Cangddzcszr3v1Entity" => "CANGDDZCSZR3V1",
            "Cangddzcszr4v1Entity" => "CANGDDZCSZR4V1",
            "Cangddzcszr5v1Entity" => "CANGDDZCSZR5V1",
            "Cangddzcszr6v1Entity" => "CANGDDZCSZR6V1",
            "Cangddzcszr7v1Entity" => "CANGDDZCSZR7V1",
            "Cangddzcszr8v1Entity" => "CANGDDZCSZR8V1",
            "Cangddzcszr9v1Entity" => "CANGDDZCSZR9V1",

            "Cangddzcszr1v2Entity" => "CANGDDZCSZR1V2",
            "Cangddzcszr2v2Entity" => "CANGDDZCSZR2V2",
            "Cangddzcszr3v2Entity" => "CANGDDZCSZR3V2",
            "Cangddzcszr4v2Entity" => "CANGDDZCSZR4V2",
            "Cangddzcszr5v2Entity" => "CANGDDZCSZR5V2",
            "Cangddzcszr6v2Entity" => "CANGDDZCSZR6V2",
            "Cangddzcszr7v2Entity" => "CANGDDZCSZR7V2",
            "Cangddzcszr8v2Entity" => "CANGDDZCSZR8V2",
            "Cangddzcszr9v2Entity" => "CANGDDZCSZR9V2",

            "Cangddzcszr1v3Entity" => "CANGDDZCSZR1V3",
            "Cangddzcszr2v3Entity" => "CANGDDZCSZR2V3",
            "Cangddzcszr3v3Entity" => "CANGDDZCSZR3V3",
            "Cangddzcszr4v3Entity" => "CANGDDZCSZR4V3",
            "Cangddzcszr5v3Entity" => "CANGDDZCSZR5V3",
            "Cangddzcszr6v3Entity" => "CANGDDZCSZR6V3",
            "Cangddzcszr7v3Entity" => "CANGDDZCSZR7V3",
            "Cangddzcszr8v3Entity" => "CANGDDZCSZR8V3",

            "Cangddzcszr1v5Entity" => "CANGDDZCSZR1V5",
            "Cangddzcszr2v5Entity" => "CANGDDZCSZR2V5",
            "Cangddzcszr3v5Entity" => "CANGDDZCSZR3V5",
            "Cangddzcszr4v5Entity" => "CANGDDZCSZR4V5",
            "Cangddzcszr5v5Entity" => "CANGDDZCSZR5V5",
            "Cangddzcszr6v5Entity" => "CANGDDZCSZR6V5",
            "Cangddzcszr7v5Entity" => "CANGDDZCSZR7V5",
            "Cangddzcszr8v5Entity" => "CANGDDZCSZR8V5",
            "Cangddzcszr9v5Entity" => "CANGDDZCSZR9V5",
            "Cangddzcszr1v6Entity" => "CANGDDZCSZR1V6",
            "Cangddzcszr2v6Entity" => "CANGDDZCSZR2V6",
            "Cangddzcszr3v6Entity" => "CANGDDZCSZR3V6",
            "Cangddzcszr4v6Entity" => "CANGDDZCSZR4V6",
            "Cangddzcszr5v6Entity" => "CANGDDZCSZR5V6",
            "Cangddzcszr6v6Entity" => "CANGDDZCSZR6V6",
            "Cangddzcszr7v6Entity" => "CANGDDZCSZR7V6",
            "Cangddzcszr8v6Entity" => "CANGDDZCSZR8V6",
            "Cangddzcszr9v6Entity" => "CANGDDZCSZR9V6",
            "Cangddzcszr1v7Entity" => "CANGDDZCSZR1V7",
            "Cangddzcszr2v7Entity" => "CANGDDZCSZR2V7",
            "Cangddzcszr6v7Entity" => "CANGDDZCSZR6V7",
            "Cangddzcszr7v7Entity" => "CANGDDZCSZR7V7",
            "Cangddzcszr8v7Entity" => "CANGDDZCSZR8V7",
            "Cangddzcszr9v7Entity" => "CANGDDZCSZR9V7",
            "Cangddzcszr1v9Entity" => "CANGDDZCSZR1V9",
            "Cangddzcszr2v9Entity" => "CANGDDZCSZR2V9",
            "Cangddzcszr3v9Entity" => "CANGDDZCSZR3V9",
            "Cangddzcszr4v9Entity" => "CANGDDZCSZR4V9",
            "Cangddzcszr5v9Entity" => "CANGDDZCSZR5V9",
            "Cangddzcszr6v9Entity" => "CANGDDZCSZR6V9",
            "Cangddzcszr7v9Entity" => "CANGDDZCSZR7V9",
            "Cangddzcszr8v9Entity" => "CANGDDZCSZR8V9",
            "Cangddzcszr9v9Entity" => "CANGDDZCSZR9V9",

            "Cangddzcszr1v11Entity" => "CANGDDZCSZR1V11",
            "Cangddzcszr2v11Entity" => "CANGDDZCSZR2V11",
            "Cangddzcszr3v11Entity" => "CANGDDZCSZR3V11",
            "Cangddzcszr4v11Entity" => "CANGDDZCSZR4V11",
            "Cangddzcszr5v11Entity" => "CANGDDZCSZR5V11",
            "Cangddzcszr6v11Entity" => "CANGDDZCSZR6V11",
            "Cangddzcszr7v11Entity" => "CANGDDZCSZR7V11",
            "Cangddzcszr8v11Entity" => "CANGDDZCSZR8V11",
            "Cangddzcszr9v11Entity" => "CANGDDZCSZR9V11",



            "Cangddzcszrcd1Entity" => "CANGDDZCSZRCD",
            "Cangddzcszrbt1Entity" => "CANGDDZCSZRBT",
            "Cangddzcszrbt1v1Entity" => "CANGDDZCSZRBT1",
            "Cangddzcszrbt1v2Entity" => "CANGDDZCSZRBT2",
            "Cangddzcszrbt1v3Entity" => "CANGDDZCSZRBT3",
            "Cangddzcszrbt1v5Entity" => "CANGDDZCSZRBT5",
            "Cangddzcszrbt1v6Entity" => "CANGDDZCSZRBT6",
            "Cangddzcszrbt1v7Entity" => "CANGDDZCSZRBT7",
            "Cangddzcszrbt1v9Entity" => "CANGDDZCSZRBT9",
            "Cangddzcszrbt1v11Entity" => "CANGDDZCSZRBT11",


            "Rs422gzpz1Entity" => "RS422GZPZ",
            "Rs422gzzmspz1Entity" => "RS422GZZMSPZ",
            "Rs422ecdhpz1Entity" => "RS422RCDHPZ",

            "Rs422lanpz1Entity" => "RS422LANPZ",
            "Rs4221v1Entity" => "RS422APIDQ",
            "Rs4221v2Entity" => "RS422APIDQ2",
            "Rs4221v3Entity" => "RS422APIDQ3",
            "Rs4221v4Entity" => "RS422APIDQ4",

            "Rs4222v1Entity" => "RS422APIDS",
            "Rs4222v2Entity" => "RS422APIDS2V2",
            "Rs4222v3Entity" => "RS422APIDS3",
            "Rs4222v4Entity" => "RS422APIDS4",

            "Rs4223v2Entity" => "RS422APIDX1V2",
            "Rs4223v4Entity" => "RS422APIDX1V4",

            "Rs4224v1Entity" => "RS422APIDX1V1",
            "Rs4224v2Entity" => "RS422APIDX2V2",
            "Rs4224v3Entity" => "RS422APIDX1V3",
            "Rs4224v4Entity" => "RS422APIDX2V4",

            "Rs4225v2Entity" => "RS422APIDX3V2",
            "Rs4225v3Entity" => "RS422APIDX3V3",
            "Rs4225v4Entity" => "RS422APIDX3V4",
            "Rs4226v2Entity" => "RS422APIDX4V2",
            "Rs4226v4Entity" => "RS422APIDX4V4",

            "Rs4227v1Entity" => "RS422ZLPZ",
            "Rs4227v2Entity" => "RS422GDDZCSZRCD",
            "Rs4227v3Entity" => "RS422GDDZCSZRCD",
            "Rs4227v4Entity" => "RS422GDDZCSZRCD",
            "Rs4227v5Entity" => "RS422GDDZCSZRCD",

            "Rs4229v1Entity" => "RS422ZLPZ",
            "Rs42211v1Entity" => "RS422LOG",
            "Rs422da1Entity" => "RS422DA",
            "Rs422gjsjpzEntity" => "RS422GJSJPZ",

            "Rs422gddzcszrcd1Entity" => "RS422GDDZCSZRCD",
            "Rs422gddzcszr1v1Entity" => "RS422GDDZCSZR1V1",
            "Rs422gddzcszr1v2Entity" => "RS422GDDZCSZR1V2",
            "Rs422gddzcszr1v3Entity" => "RS422GDDZCSZR1V3",
            "Rs422gddzcszr2v1Entity" => "RS422GDDZCSZR2V1",
            "Rs422gddzcszr2v2Entity" => "RS422GDDZCSZR2V2",
            "Rs422gddzcszr2v3Entity" => "RS422GDDZCSZR2V3",
            "Rs422gddzcszr3v2Entity" => "RS422GDDZCSZR3V2",
            "Rs422gddzcszr3v3Entity" => "RS422GDDZCSZR3V3",

            "Rs422gddzcszr4v2Entity" => "RS422GDDZCSZR4V2",
            "Rs422gddzcszr5v2Entity" => "RS422GDDZCSZR5V2",
            "Rs422gddzcszr6v2Entity" => "RS422GDDZCSZR6V2",
            "Rs422gddzcszr7v2Entity" => "RS422GDDZCSZR7V2",
            "Rs422gddzcszr8v2Entity" => "RS422GDDZCSZR8V2",
            "Rs422gddzcszr9v2Entity" => "RS422GDDZCSZR9V2",
            "Rs422gddzcszr10v2Entity" => "RS422GDDZCSZR10V2",

            "Rs422gddzcszr1v4Entity" => "RS422GDDZCSZR1V4",
            "Rs422gddzcszr2v4Entity" => "RS422GDDZCSZR2V4",
            "Rs422gddzcszr3v4Entity" => "RS422GDDZCSZR3V4",
            "Rs422gddzcszr4v4Entity" => "RS422GDDZCSZR4V4",
            "Rs422gddzcszr5v4Entity" => "RS422GDDZCSZR5V4",
            "Rs422gddzcszr6v4Entity" => "RS422GDDZCSZR6V4",
            "Rs422gddzcszr7v4Entity" => "RS422GDDZCSZR7V4",
            "Rs422gddzcszr8v4Entity" => "RS422GDDZCSZR8V4",
            "Rs422gddzcszr9v4Entity" => "RS422GDDZCSZR9V4",

            "Rs422gddzcszrbt1v1Entity" => "RS422GDDZCSZRBT1",
            "Rs422gddzcszrbt1v2Entity" => "RS422GDDZCSZRBT2",
            "Rs422gddzcszrbt1v3Entity" => "RS422GDDZCSZRBT3",
            "Rs422gddzcszrbt1v4Entity" => "RS422GDDZCSZRBT4",

            "Rs422log1v1Entity" => "RS422APIDQ1V1LOG",
            "Rs422log1v2Entity" => "RS422APIDQ2V2LOG",
            "Rs422log1v2v1Entity" => "RS422APIDQ2V2LOG",
            "Rs422log1v3Entity" => "RS422APIDQ3LOG",
            "Rs422log1v4Entity" => "RS422APIDQ4LOG",

            "Rs422log2v1Entity" => "RS422APIDS2V1LOG",
            "Rs422log2v2Entity" => "RS422APIDS2V2LOG",
            "Rs422log2v2v1Entity" => "RS422APIDS2V2LOG",
            "Rs422log2v3Entity" => "RS422APIDS3LOG",
            "Rs422log2v4Entity" => "RS422APIDS4LOG",

            "Rs422log3v4Entity" => "RS422APIDX1V4LOG",


            "Rs422log4v1Entity" => "RS422APIDX1V1LOG",
            "Rs422log4v2Entity" => "RS422APIDX1V2LOG",
            "Rs422log4v3Entity" => "RS422APIDX1V3LOG",
            "Rs422log4v4Entity" => "RS422APIDX2V4LOG",

            "Rs422log5v2Entity" => "RS422APIDX2V2LOG",
            "Rs422log5v3Entity" => "RS422APIDX3V3LOG",
            "Rs422log5v4Entity" => "RS422APIDX3V4LOG",


            "Rs422log6v2Entity" => "RS422APIDX3V2LOG",
            "Rs422log6v4Entity" => "RS422APIDX4V4LOG",

            "Rs422log7v2Entity" => "RS422APIDX4V2LOG",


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
