// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using BootstrapClient.DataAccess.PetaPoco;
using BootstrapClient.DataAccess.PetaPoco.Services;
using BootstrapClient.Web.Core;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PetaPoco;
using System.Collections.Specialized;
using System.Data.Common;
using System.Text;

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
        services.AddSingleton<IBdtxszlan1, Bdtxszlan1Service>();
        services.AddSingleton<IBdyllog1, Bdyllog1Service>();
        services.AddSingleton<IBdlllog1, Bdlllog1Service>();
        services.AddSingleton<IBdlllog2, Bdlllog2Service>();
        services.AddSingleton<IGddzcszr1, Gddzcszr1Service>();
        services.AddSingleton<IGddzcszr2, Gddzcszr2Service>();
        services.AddSingleton<IPidkz1, Pidkz1Service>();
        services.AddSingleton<ICkbd1, Ckbd1Service>();
        services.AddSingleton<IPidcjlog1, Pidcjlog1Service>();
        services.AddSingleton<IZllog1, Zllog1Service>();
        services.AddSingleton<IBdkzkg1, Bdkzkg1Service>();
        services.AddSingleton<IBdkzkgsb1, Bdkzkgsb1Service>();
        services.AddSingleton<IBdkzkgsb2, Bdkzkgsb2Service>();
        services.AddSingleton<IBdda1, Bdda1Service>();
        services.AddSingleton<IPiddyyclog1, Piddyyclog1Service>();
        services.AddSingleton<IPiddyyclog2, Piddyyclog2Service>();
        services.AddSingleton<IBdcgq1, Bdcgq1Service>();
        services.AddSingleton<IDhdypz1, Dhdypz1Service>();//点火电源配置
        services.AddSingleton<IDhlc1, Dhlc1Service>();//点火电源流程
        services.AddSingleton<IDhdysf1, Dhdysf1Service>();//点火电源算法
        services.AddSingleton<IDhsyda1, Dhsyda1Service>();//点火实验档案
        services.AddSingleton<IDhsylog1, Dhsylog1Service>();//点火实验日志
        services.AddSingleton<ICan1v1, Can1v1Service>();//CAN遥测
        services.AddSingleton<ICan2v1, Can2v1Service>();//CAN遥测查询1
        services.AddSingleton<ICan1, Can1Service>();
        services.AddSingleton<ICan3v1, Can3v1Service>();
        services.AddSingleton<ICan2, Can2Service>();
        services.AddSingleton<ICanlanpz1, Canlanpz1Service>();
        services.AddSingleton<ICan4v1, Can4v1Service>();
        services.AddSingleton<ICan5v1, Can5v1Service>();
        services.AddSingleton<ICan6v1, Can6v1Service>();
        services.AddSingleton<ICan7v1, Can7v1Service>();
        services.AddSingleton<ICan8v1, Can8v1Service>();
        services.AddSingleton<ICan9v1, Can9v1Service>();
        services.AddSingleton<ICan10v1, Can10v1Service>();
        services.AddSingleton<ICan11v1, Can11v1Service>();
        services.AddSingleton<ICanlog1, Canlog1Service>();
        services.AddSingleton<ICanlog2, Canlog2Service>();
        services.AddSingleton<ICanlog3, Canlog3Service>();
        services.AddSingleton<ICanlog4, Canlog4Service>();
        services.AddSingleton<ICanlog5, Canlog5Service>();
        services.AddSingleton<ICanlog7, Canlog7Service>();
        services.AddSingleton<ICangzpz1, Cangzpz1Service>();
        services.AddSingleton<IRs422gzpz1, Rs422gzpz1Service>();
        services.AddSingleton<IRs422lanpz1, Rs422lanpz1Service>();
        services.AddSingleton<IRs4221, Rs4221Service>();
        services.AddSingleton<IRs4222, Rs4222Service>();
        services.AddSingleton<IRs4227v1, Rs4227v1Service>();
        services.AddSingleton<IRs4229v1, Rs4229v1Service>();
        services.AddSingleton<IRs42211v1, Rs42211v1Service>();

        // 增加示例数据服务
        services.AddSingleton<IDummy, DummyService>();
        return services;
    }
}
