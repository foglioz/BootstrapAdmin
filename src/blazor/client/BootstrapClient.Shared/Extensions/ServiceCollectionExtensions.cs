// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.Web.Shared.Services;

namespace Microsoft.Extensions.DependencyInjection
{
    /// <summary>
    /// 
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// 添加示例后台任务
        /// </summary>
        /// <param name="services"></param>
        public static IServiceCollection AddSharedServices(this IServiceCollection services)
        {
            // 增加 ISerialPortFactory 服务
            services.AddSingleton<ISerialPortFactory, DefaultSerialPortFactory>();

            // 增加 ITcpClientFactory 服务
            services.AddSingleton<ITcpClientFactory, DefaultTcpClientFactory>();

            // 增加 IUdpClientFactory 服务
            services.AddSingleton<IUdpClientFactory, DefaultUdpClientFactory>();

            // 增加采样服务
            services.AddSingleton<ISampleTcpClientService, SamplesTcpClientService>();
            services.AddSingleton<ISampleTcpClientService2, SamplesTcpClientService2>();
            services.AddSingleton<ISampleTcpClientService3, SamplesTcpClientService3>();

            // 增加电磁阀设备服务
            services.AddSingleton<IValveService, DefaultValveService>();
            // 增加电磁阀设备服务dh
            services.AddSingleton<IValveService3, DefaultValve3Service>();

            // 增加电磁阀设备服务
            services.AddSingleton<IPIDService, DefaultPIDService>();

            // 注册 PID 算法
            services.AddSingleton<IPIDAlgorithmService, DefaultPIDAlgorithm2>();

            // 注册 点火服务
            services.AddSingleton<IIgnitionService, DefaultIgnitionService>();

            // 注册 点火服务2
            services.AddSingleton<IIgnition2Service, DefaultIgnition2Service>();
            services.AddSingleton<IIgnition3Service, DefaultIgnition3Service>();

            // 注册 Can 通讯服务
            services.AddSingleton<ICanService, DefaultCanService>();

            // 注册 RS422 通讯服务
            services.AddSingleton<IRs422Service, DefaultRs422Service>();

            // 注册 关注服务
            services.AddSingleton(typeof(DefaultGZService<>));

            return services;
        }
    }
}
