using Bootstrap.Security;
using Longbow.GiteeAuth;
using Longbow.Security.Cryptography;
using System;
using System.Collections.Concurrent;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;

namespace Bootstrap.DataAccess
{
    /// <summary>
    /// Gitee 授权帮助类
    /// </summary>
    public static class GiteeAuthHelper
    {
        private static readonly ConcurrentDictionary<string, OAuthUser> _pool = new ConcurrentDictionary<string, OAuthUser>();

        /// <summary>
        /// 设置 GiteeOptions.Events.OnCreatingTicket 方法
        /// </summary>
        /// <param name="option"></param>
        public static void Configure(GiteeOptions option)
        {
            option.Events.OnCreatingTicket = async context =>
            {
                var user = context.User.ToObject<OAuthUser>();
                _pool.AddOrUpdate(user.Login, userName => user, (userName, u) => { u = user; return user; });
                context.Identity.AddClaim(new Claim(ClaimTypes.Name, user.Login));
                context.Identity.AddClaim(new Claim(ClaimTypes.Role, "Default"));

                var requestMessage = new HttpRequestMessage(HttpMethod.Put, $"https://gitee.com/api/v5/user/starred/LongbowEnterprise/BootstrapAdmin?access_token={context.AccessToken}");
                requestMessage.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                await context.Backchannel.SendAsync(requestMessage);
            };
        }

        /// <summary>
        /// 插入 Gitee 授权用户到数据库中
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public static BootstrapUser RetrieveUserByUserName(string userName)
        {
            User ret = null;
            var user = _pool.TryGetValue(userName, out var giteeUser) ? giteeUser : null;
            if (user != null)
            {
                ret = new User()
                {
                    ApprovedBy = "OAuth",
                    ApprovedTime = DateTime.Now,
                    DisplayName = user.Name,
                    UserName = user.Login,
                    Password = LgbCryptography.GenerateSalt(),
                    Icon = user.Avatar_Url,
                    Description = $"Gitee({user.Id})",
                    App = "2"
                };
                DbContextManager.Create<User>().Save(ret);
                CacheCleanUtility.ClearCache(cacheKey: UserHelper.RetrieveUsersDataKey);
            }
            return ret;
        }
    }
}
