// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.PetaPoco.Services;
using BootstrapClient.Web.Core;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// 
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddPetaPocoDataAccessServices(this IServiceCollection services)
    {
        // 增加多数据库支持服务
        services.TryAddSingleton<IDBManager, DBManagerService>();
        services.AddSingleton<DatabaseConfigurationContext>();

        // 增加业务服务
        services.AddSingleton<IDict, DictService>();
        services.AddSingleton<INavigation, NavigationService>();
        services.AddSingleton<IUser, UserService>();
        //新增自研
        services.AddSingleton<IZdxxhzx, ZdxxhzxService>();
        services.AddSingleton<IZdxxhzxa, ZdxxhzxaService>();
        services.AddSingleton<IZdxxbyd, ZdxxbydService>();
        services.AddSingleton<IZdxxbyda, ZdxxbydaService>();
        services.AddSingleton<IZdxxjl, ZdxxjlService>();
        services.AddSingleton<IZdxxjla, ZdxxjlaService>();
        services.AddSingleton<IJbmbum960v13001, Jbmbum960v13001Service>();
        services.AddSingleton<IJbscum960, Jbscum960Service>();
        services.AddSingleton<IUm960v13001SampleEX, Um960v13001SampleEXService>();
        services.AddSingleton<IDjxx, DjxxService>();
        services.AddSingleton<IBwyjsbzta, BwyjsbztaService>();
        services.AddSingleton<IBwyjsbzt, BwyjsbztService>();
        services.AddSingleton<IBwyjkg1, Bwyjkg1Service>();
        services.AddSingleton<IBwyjkg1v1, Bwyjkg1v1Service>();
        services.AddSingleton<IBwyjkg2v2, Bwyjkg2v2Service>();
        services.AddSingleton<IBwyjkg2, Bwyjkg2Service>();
        services.AddSingleton<IBdtxszlan1, Bdtxszlan1Service>();
        services.AddSingleton<IBdtxszlan2, Bdtxszlan2Service>();
        services.AddSingleton<IBdtxszlan3, Bdtxszlan3Service>();
        services.AddSingleton<IBdkzkg1, Bdkzkg1Service>();
        services.AddSingleton<IBdkzkgsb1, Bdkzkgsb1Service>();
        services.AddSingleton<IBdkzkgsb2, Bdkzkgsb2Service>();
        services.AddSingleton<IBdda1, Bdda1Service>();
        services.AddSingleton<IBdcgq1, Bdcgq1Service>();
        services.AddSingleton<IBdms, BdmsService>();


        services.AddSingleton<IBdyllog1, Bdyllog1Service>();
        services.AddSingleton<IBdlllog1, Bdlllog1Service>();
        services.AddSingleton<IBdlllog2, Bdlllog2Service>();


        services.AddSingleton<IFzzl1, Fzzl1Service>();
        services.AddSingleton<IFzzl1v1, Fzzl1v1Service>();
        services.AddSingleton<ICssc1, Cssc1Service>();
        services.AddSingleton<ICssc1v1, Cssc1v1Service>();
        services.AddSingleton<ICssc2v1, Cssc2v1Service>();
        services.AddSingleton<ICssc3v1, Cssc3v1Service>();
        services.AddSingleton<IMnfztxcs1, Mnfztxcs1Service>();
        services.AddSingleton<IMnfztxcs2, Mnfztxcs2Service>();
        services.AddSingleton<ICllxsz1, Cllxsz1Service>();//422通讯协议 旧
        services.AddSingleton<ICllxsz2, Cllxsz2Service>();//银河组网星
        services.AddSingleton<ICllxsz3, Cllxsz3Service>();//22通讯协议 新
        services.AddSingleton<ICxapidqlog1, Cxapidqlog1Service>();
        services.AddSingleton<ICxapidqlog1v1, Cxapidqlog1v1Service>();
        services.AddSingleton<ICxapidqlog2, Cxapidqlog2Service>();
        services.AddSingleton<ICxapidqlog2v1, Cxapidqlog2v1Service>();
        services.AddSingleton<ICxapidqlog3, Cxapidqlog3Service>();
        services.AddSingleton<ICxapidqlog3v1, Cxapidqlog3v1Service>();
        services.AddSingleton<IFzzlupdate1, Fzzlupdate1Service>();
        services.AddSingleton<IFzzlupdate1v1, Fzzlupdate1v1Service>();

        services.AddSingleton<IGddzcszr1, Gddzcszr1Service>();
        services.AddSingleton<IGddzcszr2, Gddzcszr2Service>();
        services.AddSingleton<IPidkz1, Pidkz1Service>();
        services.AddSingleton<ICkbd1, Ckbd1Service>();
        services.AddSingleton<IPidcjlog1, Pidcjlog1Service>();
        services.AddSingleton<IZllog1, Zllog1Service>();

        services.AddSingleton<IPiddyyclog1, Piddyyclog1Service>();
        services.AddSingleton<IPiddyyclog2, Piddyyclog2Service>();

        services.AddSingleton<IDhdypz1, Dhdypz1Service>();//点火电源配置
        services.AddSingleton<IDhdypz2, Dhdypz2Service>();//点火电源配置
        services.AddSingleton<IDhdypz3, Dhdypz3Service>();//点火电源配置

        services.AddSingleton<IDhkzkgsb3, Dhkzkgsb3Service>();//点火控制继电器
        services.AddSingleton<IDhlc1, Dhlc1Service>();//点火电源流程
        services.AddSingleton<IDhlc2, Dhlc2Service>();//点火电源流程

        services.AddSingleton<IDhdysf1, Dhdysf1Service>();//点火电源算法
        services.AddSingleton<IDhdysf2, Dhdysf2Service>();//点火电源算法
        services.AddSingleton<IDhsyda1, Dhsyda1Service>();//点火实验档案
        services.AddSingleton<IDhsyda2, Dhsyda2Service>();//点火实验档案
        services.AddSingleton<IDhsyda3, Dhsyda3Service>();//点火实验档案
        services.AddSingleton<IDhsylog1, Dhsylog1Service>();//点火实验日志
        services.AddSingleton<IDhsylog2, Dhsylog2Service>();//点火实验日志
        services.AddSingleton<IDhlllan2, Dhlllan2Service>();//点火流量计
        services.AddSingleton<IDhlcpz2, Dhlcpz2Service>();//点火流程
        services.AddSingleton<IDhlcpz3, Dhlcpz3Service>();//点火流程
        services.AddSingleton<IDhlcpz4, Dhlcpz4Service>();//点火流程
        services.AddSingleton<IDhlllog2, Dhlllog2Service>();//点火流量计
        services.AddSingleton<IDhkzkg3, Dhkzkg3Service>();//点火开关
        services.AddSingleton<IDhzkjlan3, Dhzkjlan3Service>();//点火真空计
        services.AddSingleton<ICan1, Can1Service>();
        services.AddSingleton<ICan1v1, Can1v1Service>();//CAN遥测快摇

        services.AddSingleton<ICan1v2, Can1v2Service>();//CAN遥测快摇
        services.AddSingleton<ICan1v3, Can1v3Service>();//CAN遥测快摇
        services.AddSingleton<ICan1v4, Can1v4Service>();//CAN遥测快摇
        services.AddSingleton<ICan1v5, Can1v5Service>();//CAN遥测快摇
        services.AddSingleton<ICan1v5v1, Can1v5v1Service>();//CAN遥测快摇
        services.AddSingleton<ICan1v6, Can1v6Service>();//CAN遥测快摇
        services.AddSingleton<ICan1v7, Can1v7Service>();//CAN遥测快摇
        services.AddSingleton<ICan1v8, Can1v8Service>();//CAN遥测快摇
        services.AddSingleton<ICan1v9, Can1v9Service>();//CAN遥测快摇
        services.AddSingleton<ICan1v10, Can1v10Service>();//CAN遥测快摇
        services.AddSingleton<ICan1v11, Can1v11Service>();//CAN遥测快摇


        services.AddSingleton<ICan2v1, Can2v1Service>();//CAN遥测查询1
        services.AddSingleton<ICan2v2, Can2v2Service>();//CAN遥测查询1
        services.AddSingleton<ICan2v3, Can2v3Service>();//CAN遥测查询1
        services.AddSingleton<ICan2v4, Can2v4Service>();//CAN遥测查询1
        services.AddSingleton<ICan2v5, Can2v5Service>();//CAN遥测查询1
        services.AddSingleton<ICan2v11, Can2v11Service>();//CAN遥测查询1
        services.AddSingleton<ICan2v6, Can2v6Service>();//CAN遥测查询1
        services.AddSingleton<ICan2v8, Can2v8Service>();//CAN遥测查询1
        services.AddSingleton<ICan2v8, Can2v8Service>();//CAN遥测查询1
        services.AddSingleton<ICan2v7, Can2v7Service>();//CAN遥测查询1
        services.AddSingleton<ICan2v9, Can2v9Service>();//CAN遥测查询1
        services.AddSingleton<ICan2v10, Can2v10Service>();//CAN遥测查询1


        services.AddSingleton<ICan3v1, Can3v1Service>();//立即遥控指令
        services.AddSingleton<ICan3v2, Can3v2Service>();//固定地址参数
        services.AddSingleton<ICan3v3, Can3v3Service>();//更新
        services.AddSingleton<ICan3v4, Can3v4Service>();//自动指令遍历
        services.AddSingleton<ICan2, Can2Service>();
        services.AddSingleton<ICanlanpz1, Canlanpz1Service>();
        services.AddSingleton<ICan4v1, Can4v1Service>();
        services.AddSingleton<ICan5v1, Can5v1Service>();
        services.AddSingleton<ICan6v1, Can6v1Service>();//CAN遥测慢摇
        services.AddSingleton<ICan6v3, Can6v3Service>();//CAN遥测慢摇
        services.AddSingleton<ICan6v5, Can6v5Service>();//CAN遥测慢摇
        services.AddSingleton<ICan6v7, Can6v7Service>();//CAN遥测慢摇
        services.AddSingleton<ICan6v9, Can6v9Service>();//CAN遥测慢摇
        services.AddSingleton<ICan6v11, Can6v11Service>();//CAN遥测慢摇
        services.AddSingleton<ICan7v1, Can7v1Service>();
        services.AddSingleton<ICan7v2, Can7v2Service>();
        services.AddSingleton<ICan7v3, Can7v3Service>();
        services.AddSingleton<ICan7v5, Can7v5Service>();//CAN遥测解析
        services.AddSingleton<ICan7v9, Can7v9Service>();//CAN遥测解析
        services.AddSingleton<ICan7v11, Can7v11Service>();//CAN遥测解析

        services.AddSingleton<ICan8v1, Can8v1Service>();//CAN遥测查询2
        services.AddSingleton<ICan8v3, Can8v3Service>();//CAN遥测查询2
        services.AddSingleton<ICan8v2, Can8v2Service>();//CAN遥测查询2
        services.AddSingleton<ICan8v5, Can8v5Service>();//CAN遥测查询2
        services.AddSingleton<ICan8v6, Can8v6Service>();//CAN遥测查询2
        services.AddSingleton<ICan8v7, Can8v7Service>();//CAN遥测查询2
        services.AddSingleton<ICan8v8, Can8v8Service>();//CAN遥测查询2
        services.AddSingleton<ICan8v9, Can8v9Service>();//CAN遥测查询2
        services.AddSingleton<ICan8v10, Can8v10Service>();//CAN遥测查询2
        services.AddSingleton<ICan8v11, Can8v11Service>();//CAN遥测查询2

        services.AddSingleton<ICan9v1, Can9v1Service>();//CAN遥测查询3
        services.AddSingleton<ICan9v2, Can9v2Service>();//CAN遥测查询3
        services.AddSingleton<ICan9v5, Can9v5Service>();//CAN遥测查询3
        services.AddSingleton<ICan9v9, Can9v9Service>();//CAN遥测查询3
        services.AddSingleton<ICan9v11, Can9v11Service>();//CAN遥测查询3

        services.AddSingleton<ICan10v1, Can10v1Service>();//CAN巡检包
        services.AddSingleton<ICan10v9, Can10v9Service>();//CAN巡检包
        services.AddSingleton<ICan11v1, Can11v1Service>();
        services.AddSingleton<ICan11v2, Can11v2Service>();
        services.AddSingleton<ICanyjdhsjlog, CanyjdhsjlogService>();

        services.AddSingleton<ICan12v1, Can12v1Service>();//CAN遥测查询4
        services.AddSingleton<ICan12v2, Can12v2Service>();//CAN遥测查询4
        services.AddSingleton<ICan12v5, Can12v5Service>();//CAN遥测查询4
        services.AddSingleton<ICan12v6, Can12v6Service>();//CAN遥测查询4
        services.AddSingleton<ICan12v7, Can12v7Service>();//CAN遥测查询4
        services.AddSingleton<ICan12v8, Can12v8Service>();//CAN遥测查询4
        services.AddSingleton<ICan12v9, Can12v9Service>();//CAN遥测查询4
        services.AddSingleton<ICan13v9, Can13v9Service>();//CANIIR滤波系数查询包
        services.AddSingleton<ICan12v10, Can12v10Service>();//CAN遥测查询4
        services.AddSingleton<ICan12v11, Can12v11Service>();//CAN遥测查询4

        services.AddSingleton<ICan13v11, Can13v11Service>();//OBC



        services.AddSingleton<ICan14v3, Can14v3Service>();//CE遥测查询包

        services.AddSingleton<ICanlog1, Canlog1Service>();
        services.AddSingleton<ICanlog1v1, Canlog1v1Service>();
        services.AddSingleton<ICanlog1v2, Canlog1v2Service>();
        services.AddSingleton<ICanlog1v3, Canlog1v3Service>();
        services.AddSingleton<ICanlog1v2v1, Canlog1v2v1Service>();
        services.AddSingleton<ICanlog1v4, Canlog1v4Service>();
        services.AddSingleton<ICanlog1v4v1, Canlog1v4v1Service>();
        services.AddSingleton<ICanlog1v5, Canlog1v5Service>();
        services.AddSingleton<ICanlog1v5v1, Canlog1v5v1Service>();
        services.AddSingleton<ICanlog1v6, Canlog1v6Service>();
        services.AddSingleton<ICanlog1v6v1, Canlog1v6v1Service>();
        services.AddSingleton<ICanlog1v7, Canlog1v7Service>();
        services.AddSingleton<ICanlog1v7v1, Canlog1v7v1Service>();
        services.AddSingleton<ICanlog1v8, Canlog1v8Service>();
        services.AddSingleton<ICanlog1v8v1, Canlog1v8v1Service>();
        services.AddSingleton<ICanlog1v9, Canlog1v9Service>();
        services.AddSingleton<ICanlog1v9v1, Canlog1v9v1Service>();
        services.AddSingleton<ICanlog1v10, Canlog1v10Service>();
        services.AddSingleton<ICanlog1v10v1, Canlog1v10v1Service>();
        services.AddSingleton<ICanlog1v11, Canlog1v11Service>();


        services.AddSingleton<ICanlog2, Canlog2Service>();
        services.AddSingleton<ICanlog2v1v1, Canlog2v1v1Service>();
        services.AddSingleton<ICanlog2v3, Canlog2v3Service>();
        services.AddSingleton<ICanlog2v4, Canlog2v4Service>();
        services.AddSingleton<ICanlog2v5, Canlog2v5Service>();
        services.AddSingleton<ICanlog2v5v1, Canlog2v5v1Service>();
        services.AddSingleton<ICanlog2v7, Canlog2v7Service>();
        services.AddSingleton<ICanlog2v7v1, Canlog2v7v1Service>();
        services.AddSingleton<ICanlog2v9, Canlog2v9Service>();
        services.AddSingleton<ICanlog2v9v1, Canlog2v9v1Service>();
        services.AddSingleton<ICanlog2v11, Canlog2v11Service>();

        services.AddSingleton<ICanlog3, Canlog3Service>();
        services.AddSingleton<ICanlog3v2, Canlog3v2Service>();
        services.AddSingleton<ICanlog3v3, Canlog3v3Service>();
        services.AddSingleton<ICanlog3v5, Canlog3v5Service>();
        services.AddSingleton<ICanlog3v9, Canlog3v9Service>();

        services.AddSingleton<ICanlog4, Canlog4Service>();
        services.AddSingleton<ICanlog4v2, Canlog4v2Service>();
        services.AddSingleton<ICanlog4v3, Canlog4v3Service>();
        services.AddSingleton<ICanlog4v5, Canlog4v5Service>();
        services.AddSingleton<ICanlog4v6, Canlog4v6Service>();//查询包1log
        services.AddSingleton<ICanlog4v7, Canlog4v7Service>();//查询包1log
        services.AddSingleton<ICanlog4v8, Canlog4v8Service>();//查询包1log
        services.AddSingleton<ICanlog4v9, Canlog4v9Service>();//查询包1log
        services.AddSingleton<ICanlog4v10, Canlog4v10Service>();//查询包1log
        services.AddSingleton<ICanlog4v11, Canlog4v11Service>();//查询包1log

        services.AddSingleton<ICanlog5, Canlog5Service>();
        services.AddSingleton<ICanlog5v2, Canlog5v2Service>();
        services.AddSingleton<ICanlog5v3, Canlog5v3Service>();//查询包2log
        services.AddSingleton<ICanlog5v5, Canlog5v5Service>();
        services.AddSingleton<ICanlog5v6, Canlog5v6Service>();
        services.AddSingleton<ICanlog5v7, Canlog5v7Service>();
        services.AddSingleton<ICanlog5v8, Canlog5v8Service>();
        services.AddSingleton<ICanlog5v9, Canlog5v9Service>();
        services.AddSingleton<ICanlog5v10, Canlog5v10Service>();
        services.AddSingleton<ICanlog5v11, Canlog5v11Service>();

        services.AddSingleton<ICanlog6v5, Canlog6v5Service>();
        services.AddSingleton<ICanlog6v11, Canlog6v11Service>();

        services.AddSingleton<ICanlog7, Canlog7Service>();
        services.AddSingleton<ICanlog7v2, Canlog7v2Service>();
        services.AddSingleton<ICanlog7v5, Canlog7v5Service>();
        services.AddSingleton<ICanlog7v6, Canlog7v6Service>();
        services.AddSingleton<ICanlog7v8, Canlog7v8Service>();
        services.AddSingleton<ICanlog7v9, Canlog7v9Service>();
        services.AddSingleton<ICanlog7v10, Canlog7v10Service>();
        services.AddSingleton<ICanlog7v11, Canlog7v11Service>();


        services.AddSingleton<ICanlog8, Canlog8Service>();
        services.AddSingleton<ICanlog8v7, Canlog8v7Service>();
        services.AddSingleton<ICanlog8v9, Canlog8v9Service>();
        services.AddSingleton<ICanlog9v9, Canlog9v9Service>();


        services.AddSingleton<ICanlog13v11, Canlog13v11Service>();//OBC LOG



        services.AddSingleton<ICangzpz1, Cangzpz1Service>();
        services.AddSingleton<ICanda1, Canda1Service>();//can通信协议档案
        services.AddSingleton<ICanda2, Canda2Service>();//推进器档案
        services.AddSingleton<ICanda3, Canda3Service>();//PPCU档案
        services.AddSingleton<ICantestda1, Cantestda1Service>();
        services.AddSingleton<ICangddzcszr1, Cangddzcszr1Service>();
        services.AddSingleton<ICangddzcszr2, Cangddzcszr2Service>();
        services.AddSingleton<ICangddzcszr3, Cangddzcszr3Service>();
        services.AddSingleton<ICangddzcszr4, Cangddzcszr4Service>();
        services.AddSingleton<ICangddzcszr5, Cangddzcszr5Service>();
        services.AddSingleton<ICangddzcszr6, Cangddzcszr6Service>();
        services.AddSingleton<ICangddzcszr7, Cangddzcszr7Service>();
        services.AddSingleton<ICangddzcszr8, Cangddzcszr8Service>();
        services.AddSingleton<ICangddzcszr1v1, Cangddzcszr1v1Service>();
        services.AddSingleton<ICangddzcszr1v2, Cangddzcszr1v2Service>();
        services.AddSingleton<ICangddzcszr1v3, Cangddzcszr1v3Service>();
        services.AddSingleton<ICangddzcszr1v5, Cangddzcszr1v5Service>();

        services.AddSingleton<ICangddzcszr2v1, Cangddzcszr2v1Service>();
        services.AddSingleton<ICangddzcszr2v2, Cangddzcszr2v2Service>();
        services.AddSingleton<ICangddzcszr3v1, Cangddzcszr3v1Service>();
        services.AddSingleton<ICangddzcszr3v2, Cangddzcszr3v2Service>();
        services.AddSingleton<ICangddzcszr4v1, Cangddzcszr4v1Service>();
        services.AddSingleton<ICangddzcszr4v2, Cangddzcszr4v2Service>();
        services.AddSingleton<ICangddzcszr5v1, Cangddzcszr5v1Service>();
        services.AddSingleton<ICangddzcszr5v2, Cangddzcszr5v2Service>();
        services.AddSingleton<ICangddzcszr6v1, Cangddzcszr6v1Service>();
        services.AddSingleton<ICangddzcszr6v2, Cangddzcszr6v2Service>();
        services.AddSingleton<ICangddzcszr7v1, Cangddzcszr7v1Service>();
        services.AddSingleton<ICangddzcszr7v2, Cangddzcszr7v2Service>();
        services.AddSingleton<ICangddzcszr8v1, Cangddzcszr8v1Service>();
        services.AddSingleton<ICangddzcszr8v2, Cangddzcszr8v2Service>();
        services.AddSingleton<ICangddzcszr9v1, Cangddzcszr9v1Service>();
        services.AddSingleton<ICangddzcszr9v2, Cangddzcszr9v2Service>();

        services.AddSingleton<ICangddzcszr2v3, Cangddzcszr2v3Service>();
        services.AddSingleton<ICangddzcszr3v3, Cangddzcszr3v3Service>();
        services.AddSingleton<ICangddzcszr4v3, Cangddzcszr4v3Service>();
        services.AddSingleton<ICangddzcszr5v3, Cangddzcszr5v3Service>();
        services.AddSingleton<ICangddzcszr6v3, Cangddzcszr6v3Service>();
        services.AddSingleton<ICangddzcszr7v3, Cangddzcszr7v3Service>();
        services.AddSingleton<ICangddzcszr8v3, Cangddzcszr8v3Service>();



        services.AddSingleton<ICangddzcszr2v5, Cangddzcszr2v5Service>();
        services.AddSingleton<ICangddzcszr3v5, Cangddzcszr3v5Service>();
        services.AddSingleton<ICangddzcszr4v5, Cangddzcszr4v5Service>();
        services.AddSingleton<ICangddzcszr5v5, Cangddzcszr5v5Service>();
        services.AddSingleton<ICangddzcszr6v5, Cangddzcszr6v5Service>();
        services.AddSingleton<ICangddzcszr7v5, Cangddzcszr7v5Service>();
        services.AddSingleton<ICangddzcszr8v5, Cangddzcszr8v5Service>();
        services.AddSingleton<ICangddzcszr9v5, Cangddzcszr9v5Service>();

        services.AddSingleton<ICangddzcszr1v6, Cangddzcszr1v6Service>();
        services.AddSingleton<ICangddzcszr2v6, Cangddzcszr2v6Service>();
        services.AddSingleton<ICangddzcszr3v6, Cangddzcszr3v6Service>();
        services.AddSingleton<ICangddzcszr4v6, Cangddzcszr4v6Service>();
        services.AddSingleton<ICangddzcszr5v6, Cangddzcszr5v6Service>();
        services.AddSingleton<ICangddzcszr6v6, Cangddzcszr6v6Service>();
        services.AddSingleton<ICangddzcszr7v6, Cangddzcszr7v6Service>();
        services.AddSingleton<ICangddzcszr8v6, Cangddzcszr8v6Service>();
        services.AddSingleton<ICangddzcszr9v6, Cangddzcszr9v6Service>();

        services.AddSingleton<ICangddzcszr1v7, Cangddzcszr1v7Service>();
        services.AddSingleton<ICangddzcszr2v7, Cangddzcszr2v7Service>();
        services.AddSingleton<ICangddzcszr6v7, Cangddzcszr6v7Service>();
        services.AddSingleton<ICangddzcszr7v7, Cangddzcszr7v7Service>();
        services.AddSingleton<ICangddzcszr8v7, Cangddzcszr8v7Service>();
        services.AddSingleton<ICangddzcszr9v7, Cangddzcszr9v7Service>();


        services.AddSingleton<ICangddzcszr1v9, Cangddzcszr1v9Service>();
        services.AddSingleton<ICangddzcszr2v9, Cangddzcszr2v9Service>();
        services.AddSingleton<ICangddzcszr3v9, Cangddzcszr3v9Service>();
        services.AddSingleton<ICangddzcszr4v9, Cangddzcszr4v9Service>();
        services.AddSingleton<ICangddzcszr5v9, Cangddzcszr5v9Service>();
        services.AddSingleton<ICangddzcszr6v9, Cangddzcszr6v9Service>();
        services.AddSingleton<ICangddzcszr7v9, Cangddzcszr7v9Service>();
        services.AddSingleton<ICangddzcszr8v9, Cangddzcszr8v9Service>();
        services.AddSingleton<ICangddzcszr9v9, Cangddzcszr9v9Service>();

        services.AddSingleton<ICangddzcszr1v11, Cangddzcszr1v11Service>();
        services.AddSingleton<ICangddzcszr2v11, Cangddzcszr2v11Service>();
        services.AddSingleton<ICangddzcszr3v11, Cangddzcszr3v11Service>();
        services.AddSingleton<ICangddzcszr4v11, Cangddzcszr4v11Service>();
        services.AddSingleton<ICangddzcszr5v11, Cangddzcszr5v11Service>();
        services.AddSingleton<ICangddzcszr6v11, Cangddzcszr6v11Service>();
        services.AddSingleton<ICangddzcszr7v11, Cangddzcszr7v11Service>();
        services.AddSingleton<ICangddzcszr8v11, Cangddzcszr8v11Service>();
        services.AddSingleton<ICangddzcszr9v11, Cangddzcszr9v11Service>();



        services.AddSingleton<ICangddzcszrcd1, Cangddzcszrcd1Service>();
        services.AddSingleton<ICangddzcszrbt1, Cangddzcszrbt1Service>();
        services.AddSingleton<ICangddzcszrbt1v1, Cangddzcszrbt1v1Service>();
        services.AddSingleton<ICangddzcszrbt1v2, Cangddzcszrbt1v2Service>();
        services.AddSingleton<ICangddzcszrbt1v3, Cangddzcszrbt1v3Service>();
        services.AddSingleton<ICangddzcszrbt1v5, Cangddzcszrbt1v5Service>();
        services.AddSingleton<ICangddzcszrbt1v6, Cangddzcszrbt1v6Service>();
        services.AddSingleton<ICangddzcszrbt1v7, Cangddzcszrbt1v7Service>();
        services.AddSingleton<ICangddzcszrbt1v9, Cangddzcszrbt1v9Service>();
        services.AddSingleton<ICangddzcszrbt1v11, Cangddzcszrbt1v11Service>();


        services.AddSingleton<IRs422gzpz1, Rs422gzpz1Service>();
        services.AddSingleton<IRs422gzzmspz1, Rs422gzzmspz1Service>();
        services.AddSingleton<IRs422ecdhpz1, Rs422ecdhpz1Service>();

        services.AddSingleton<IRs422lanpz1, Rs422lanpz1Service>();
        services.AddSingleton<IRs4221, Rs4221Service>();
        services.AddSingleton<IRs4222, Rs4222Service>();
        services.AddSingleton<IRs4221v1, Rs4221v1Service>();
        services.AddSingleton<IRs4221v2, Rs4221v2Service>();
        services.AddSingleton<IRs4221v3, Rs4221v3Service>();
        services.AddSingleton<IRs4221v4, Rs4221v4Service>();


        services.AddSingleton<IRs4222v1, Rs4222v1Service>();
        services.AddSingleton<IRs4222v2, Rs4222v2Service>();
        services.AddSingleton<IRs4222v3, Rs4222v3Service>();
        services.AddSingleton<IRs4222v4, Rs4222v4Service>();


        services.AddSingleton<IRs4223v2, Rs4223v2Service>();
        services.AddSingleton<IRs4223v4, Rs4223v4Service>();


        services.AddSingleton<IRs4224v1, Rs4224v1Service>();
        services.AddSingleton<IRs4224v2, Rs4224v2Service>();
        services.AddSingleton<IRs4224v3, Rs4224v3Service>();
        services.AddSingleton<IRs4224v4, Rs4224v4Service>();

        services.AddSingleton<IRs4225v2, Rs4225v2Service>();
        services.AddSingleton<IRs4225v3, Rs4225v3Service>();
        services.AddSingleton<IRs4225v4, Rs4225v4Service>();

        services.AddSingleton<IRs4226v2, Rs4226v2Service>();
        services.AddSingleton<IRs4226v4, Rs4226v4Service>();

        services.AddSingleton<IRs4227v1, Rs4227v1Service>();
        services.AddSingleton<IRs4227v2, Rs4227v2Service>();
        services.AddSingleton<IRs4227v3, Rs4227v3Service>();
        services.AddSingleton<IRs4227v4, Rs4227v4Service>();
        services.AddSingleton<IRs4227v5, Rs4227v5Service>();


        services.AddSingleton<IRs4229v1, Rs4229v1Service>();
        services.AddSingleton<IRs42211v1, Rs42211v1Service>();
        services.AddSingleton<IRs422da1, Rs422da1Service>();
        services.AddSingleton<IRs422gjsjpz, Rs422gjsjpzService>();//固件升级配置表
        services.AddSingleton<IRs422gddzcszrcd1, Rs422gddzcszrcd1Service>();
        services.AddSingleton<IRs422gddzcszr1v1, Rs422gddzcszr1v1Service>();
        services.AddSingleton<IRs422gddzcszr1v2, Rs422gddzcszr1v2Service>();
        services.AddSingleton<IRs422gddzcszr1v3, Rs422gddzcszr1v3Service>();
        services.AddSingleton<IRs422gddzcszr2v1, Rs422gddzcszr2v1Service>();
        services.AddSingleton<IRs422gddzcszr2v2, Rs422gddzcszr2v2Service>();
        services.AddSingleton<IRs422gddzcszr2v3, Rs422gddzcszr2v3Service>();
        services.AddSingleton<IRs422gddzcszr3v2, Rs422gddzcszr3v2Service>();
        services.AddSingleton<IRs422gddzcszr3v3, Rs422gddzcszr3v3Service>();

        services.AddSingleton<IRs422gddzcszr4v2, Rs422gddzcszr4v2Service>();
        services.AddSingleton<IRs422gddzcszr5v2, Rs422gddzcszr5v2Service>();
        services.AddSingleton<IRs422gddzcszr6v2, Rs422gddzcszr6v2Service>();
        services.AddSingleton<IRs422gddzcszr7v2, Rs422gddzcszr7v2Service>();
        services.AddSingleton<IRs422gddzcszr8v2, Rs422gddzcszr8v2Service>();
        services.AddSingleton<IRs422gddzcszr9v2, Rs422gddzcszr9v2Service>();
        services.AddSingleton<IRs422gddzcszr10v2, Rs422gddzcszr10v2Service>();

        services.AddSingleton<IRs422gddzcszr1v4, Rs422gddzcszr1v4Service>();
        services.AddSingleton<IRs422gddzcszr2v4, Rs422gddzcszr2v4Service>();
        services.AddSingleton<IRs422gddzcszr3v4, Rs422gddzcszr3v4Service>();
        services.AddSingleton<IRs422gddzcszr4v4, Rs422gddzcszr4v4Service>();
        services.AddSingleton<IRs422gddzcszr5v4, Rs422gddzcszr5v4Service>();
        services.AddSingleton<IRs422gddzcszr6v4, Rs422gddzcszr6v4Service>();
        services.AddSingleton<IRs422gddzcszr7v4, Rs422gddzcszr7v4Service>();
        services.AddSingleton<IRs422gddzcszr8v4, Rs422gddzcszr8v4Service>();
        services.AddSingleton<IRs422gddzcszr9v4, Rs422gddzcszr9v4Service>();






        services.AddSingleton<IRs422gddzcszrbt1v1, Rs422gddzcszrbt1v1Service>();
        services.AddSingleton<IRs422gddzcszrbt1v2, Rs422gddzcszrbt1v2Service>();
        services.AddSingleton<IRs422gddzcszrbt1v3, Rs422gddzcszrbt1v3Service>();
        services.AddSingleton<IRs422gddzcszrbt1v4, Rs422gddzcszrbt1v4Service>();
        services.AddSingleton<IRs422log1v1, Rs422log1v1Service>();
        services.AddSingleton<IRs422log1v2, Rs422log1v2Service>();
        services.AddSingleton<IRs422log1v2v1, Rs422log1v2v1Service>();
        services.AddSingleton<IRs422log1v3, Rs422log1v3Service>();
        services.AddSingleton<IRs422log1v4, Rs422log1v4Service>();

        services.AddSingleton<IRs422log2v1, Rs422log2v1Service>();
        services.AddSingleton<IRs422log2v2, Rs422log2v2Service>();
        services.AddSingleton<IRs422log2v2v1, Rs422log2v2v1Service>();

        services.AddSingleton<IRs422log2v3, Rs422log2v3Service>();
        services.AddSingleton<IRs422log2v4, Rs422log2v4Service>();

        services.AddSingleton<IRs422log3v4, Rs422log3v4Service>();

        services.AddSingleton<IRs422log4v1, Rs422log4v1Service>();
        services.AddSingleton<IRs422log4v2, Rs422log4v2Service>();
        services.AddSingleton<IRs422log4v3, Rs422log4v3Service>();
        services.AddSingleton<IRs422log4v4, Rs422log4v4Service>();

        services.AddSingleton<IRs422log5v2, Rs422log5v2Service>();
        services.AddSingleton<IRs422log5v3, Rs422log5v3Service>();//标定查询
        services.AddSingleton<IRs422log5v4, Rs422log5v4Service>();

        services.AddSingleton<IRs422log6v2, Rs422log6v2Service>();
        services.AddSingleton<IRs422log6v4, Rs422log6v4Service>();

        services.AddSingleton<IRs422log7v2, Rs422log7v2Service>();


        // 增加示例数据服务
        services.AddSingleton<IDummy, DummyService>();

        // 增加后台任务服务
        services.AddHostedService<DatabaseTaskService>();
        return services;
    }
}
