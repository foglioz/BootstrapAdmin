using Longbow.Web.SMS;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Mvc.Testing.Handlers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using UnitTest;
using Xunit;

namespace Bootstrap.Admin
{
    /// <summary>
    /// 正常系统
    /// </summary>
    [CollectionDefinition("Login")]
    public class BootstrapAdminContext : ICollectionFixture<BAWebHost>
    {

    }

    /// <summary>
    /// 未登录
    /// </summary>
    [CollectionDefinition("Logout")]
    public class BootstrapAdminLogoutContext : ICollectionFixture<BALogoutWebHost>
    {

    }

    /// <summary>
    /// 演示系统
    /// </summary>
    [CollectionDefinition("SystemModel")]
    public class BootstrapAdminDemoContext : ICollectionFixture<BADemoWebHost>
    {

    }

    public class BADemoWebHost : BAWebHost
    {
        public BADemoWebHost() : base()
        {
            // 设置系统为演示模式
            using var db = Longbow.Data.DbManager.Create();
            db.Execute("Update Dicts Set Code = @2 where Category = @0 and Name = @1", "网站设置", "演示系统", "1");

            do
            {
                var task = Task.Delay(500);
                task.Wait();
                var dict = DataAccess.DictHelper.RetrieveSystemModel();
                if (dict) break;
            }
            while (true);
        }

        protected override void Dispose(bool disposing)
        {
            using var db = Longbow.Data.DbManager.Create();
            db.Execute("Update Dicts Set Code = @2 where Category = @0 and Name = @1", "网站设置", "演示系统", "0");

            do
            {
                var task = Task.Delay(500);
                task.Wait();
                var dict = DataAccess.DictHelper.RetrieveSystemModel();
                if (!dict) break;
            }
            while (true);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class BAWebHost : BALogoutWebHost
    {
        /// <summary>
        /// 
        /// </summary>
        public BAWebHost()
        {
            var client = CreateClient("Account/Login");
            var login = client.LoginAsync();
            login.Wait();
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class BALogoutWebHost : WebApplicationFactory<Startup>
    {
        /// <summary>
        /// 获得已经登录的HttpClient
        /// </summary>
        /// <param name="baseAddress"></param>
        /// <returns></returns>
        public HttpClient CreateClient(string baseAddress)
        {
            var client = CreateDefaultClient(new Uri($"http://localhost/{baseAddress}/"), new RedirectHandler(7), new CookieContainerHandler(_cookie));
            return client;
        }

        protected override void ConfigureClient(HttpClient client)
        {
            base.ConfigureClient(client);
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_14_1_UnitTest) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/12.0.1 Safari/605.1.15");
        }

        private readonly CookieContainer _cookie = new CookieContainer();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);

            var config = new ConfigurationBuilder();
            config.AddEnvironmentVariables();
            var con = config.Build();

            // 增加单元测试本身的配置文件
            builder.ConfigureAppConfiguration(app => app.AddJsonFile(TestHelper.RetrievePath($"UnitTest.SQLite{Path.DirectorySeparatorChar}appsettings.json"), false, true));

            // 替换 SMS 服务
            builder.ConfigureServices(services =>
            {
                services.AddTransient<ISMSProvider, DefaultSMSProvider>();
            });
        }


        /// <summary>
        /// 手机号登陆帮助类
        /// </summary>
        class DefaultSMSProvider : ISMSProvider
        {
            public DefaultSMSProvider()
            {
                Options = new SMSOptions();
                Options.Roles.Add("Administrators");
                Options.Roles.Add("Default");
            }

            /// <summary>
            /// 获得 短信配置信息
            /// </summary>
            public SMSOptions Options { get; protected set; }

            /// <summary>
            /// 下发验证码方法
            /// </summary>
            /// <param name="phoneNumber"></param>
            /// <returns></returns>
            public Task<SMSResult> SendCodeAsync(string phoneNumber) => Task.FromResult(new SMSResult() { Result = true });

            /// <summary>
            /// 验证验证码方法
            /// </summary>
            /// <param name="phone">手机号</param>
            /// <param name="code">验证码</param>
            /// <returns></returns>
            public bool Validate(string phone, string code) => code == "1234";
        }
    }
}
