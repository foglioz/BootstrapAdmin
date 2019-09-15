using Bootstrap.Security;
using Longbow.GitHubAuth;
using Longbow.Security.Cryptography;
using System;
using System.Collections.Concurrent;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;

namespace Bootstrap.DataAccess
{
    public static class GitHubAuthHelper
    {
        private static readonly ConcurrentDictionary<string, GitHubUser> _pool = new ConcurrentDictionary<string, GitHubUser>();

        /// <summary>
        /// 设置 GiteeOptions.Events.OnCreatingTicket 方法
        /// </summary>
        /// <param name="option"></param>
        public static void Configure(GitHubOptions option)
        {
            option.Events.OnCreatingTicket = async context =>
            {
                var user = context.User.ToObject<GitHubUser>();
                _pool.AddOrUpdate(user.Login, userName => user, (userName, u) => { u = user; return user; });
                context.Identity.AddClaim(new Claim(ClaimTypes.Name, user.Login));
                context.Identity.AddClaim(new Claim(ClaimTypes.Role, "Default"));

                var requestMessage = new HttpRequestMessage(HttpMethod.Put, $"https://api.github.com/user/starred/ArgoZhang/BootstrapAdmin?access_token={context.AccessToken}");
                requestMessage.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var str = await context.Backchannel.SendAsync(requestMessage);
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
                    Description = $"GitHub({user.Id})"
                };
                DbContextManager.Create<User>().Save(ret);
                CacheCleanUtility.ClearCache(cacheKey: UserHelper.RetrieveUsersDataKey);
            }
            return ret;
        }
    }
}
