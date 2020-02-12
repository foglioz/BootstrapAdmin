using Longbow.Data;
using Microsoft.AspNetCore.Hosting;
using Xunit;

namespace Bootstrap.Admin
{
    /// <summary>
    /// 
    /// </summary>
    [CollectionDefinition("SQLServerContext")]
    public class BootstrapAdminTestContext : ICollectionFixture<BASQLServerWebHost>
    {

    }

    /// <summary>
    /// 
    /// </summary>
    public class BASQLServerWebHost : BALoginWebHost
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            ConfigureWebHost(builder);

            ConfigureWebHost(builder, DatabaseProviderType.SqlServer);
        }
    }
}
