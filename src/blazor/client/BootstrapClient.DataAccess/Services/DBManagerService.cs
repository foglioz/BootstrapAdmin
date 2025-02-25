// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PetaPoco;
using PetaPoco.Providers;
using System.Collections.Specialized;
using System.Data.Common;
using System.Text;

namespace BootstrapClient.DataAccess.PetaPoco.Services;

internal class DBManagerService(IConfiguration configuration,
    DatabaseConfigurationContext context,
    ILogger<DBManagerService> logger,
    IWebHostEnvironment host) : IDBManager
{
    private bool IsDevelopment = configuration.GetValue<string>("ASPNETCORE_ENVIRONMENT") == "Development";

    /// <summary>
    /// 创建 IDatabase 实例方法
    /// </summary>
    /// <param name="connectionName">连接字符串键值</param>
    /// <param name="keepAlive"></param>
    /// <returns></returns>
    public IDatabase Create(string connectionName = "ba", bool keepAlive = false)
    {
        var conn = configuration.GetConnectionString(connectionName) ?? throw new ArgumentNullException(nameof(connectionName));

        var option = DatabaseConfiguration.Build();
        option.UsingDefaultMapper<BootstrapAdminConventionMapper>();

        // connectionstring
        option.UsingConnectionString(conn);

        // provider
        option.UsingProvider<SqlServerDatabaseProvider>();

        var db = new Database(option) { KeepConnectionAlive = keepAlive };

        db.ExceptionThrown += (sender, e) =>
        {
            var message = e.Exception.Format(new NameValueCollection()
            {
                [nameof(db.LastCommand)] = db.LastCommand,
                [nameof(db.LastArgs)] = string.Join(",", db.LastArgs)
            });
            logger.LogError(new EventId(1001, "GlobalException"), e.Exception, message);
        };
        if (host.IsDevelopment())
        {
            db.CommandExecuted += (sender, args) =>
            {
                var parameters = new StringBuilder();
                foreach (DbParameter p in args.Command.Parameters)
                {
                    parameters.AppendFormat("{0}: {1}  ", p.ParameterName, p.Value);
                }
                logger.LogInformation(args.Command.CommandText);
                logger.LogInformation(parameters.ToString());
            };
        };
        return db;
    }

    /// <summary>
    /// 创建 IDatabase 实例方法
    /// </summary>
    /// <returns></returns>
    public IDatabase CreateClient()
    {
        var conn = configuration.GetConnectionString(context.Name) ?? throw new ArgumentNullException();

        var option = DatabaseConfiguration.Build();
        option.UsingDefaultMapper<BootstrapAdminConventionMapper>();

        // connectionstring
        option.UsingConnectionString(conn);

        // provider
        option.UsingProvider<SqlServerDatabaseProvider>();

        var db = new Database(option);

        db.ExceptionThrown += (sender, e) =>
        {
            var message = e.Exception.Format(new NameValueCollection()
            {
                [nameof(db.LastCommand)] = db.LastCommand,
                [nameof(db.LastArgs)] = string.Join(",", db.LastArgs)
            });
            logger.LogError(new EventId(1001, "GlobalException"), e.Exception, message);
        };
        if (IsDevelopment)
        {
            db.CommandExecuted += (sender, args) =>
            {
                var parameters = new StringBuilder();
                foreach (DbParameter p in args.Command.Parameters)
                {
                    parameters.AppendFormat("{0}: {1}  ", p.ParameterName, p.Value);
                }
                logger.LogInformation(args.Command.CommandText);
                logger.LogInformation(parameters.ToString());
            };
        };
        return db;
    }

}

/// <summary>
/// 数据库连接字符串上下文类
/// </summary>
public class DatabaseConfigurationContext
{
    /// <summary>
    /// 获得/设置 数据库连接字符串名称 默认 null 未设置
    /// </summary>
    public string Name { get; set; } = "zxrh";
}
