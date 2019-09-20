using Bootstrap.DataAccess;
using Bootstrap.Security;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Bootstrap.Admin.Models
{
    /// <summary>
    /// 网站配置 Model
    /// </summary>
    public class SettingsModel : ThemeModel
    {
        /// <summary>
        /// 默认构造函数
        /// </summary>
        /// <param name="controller"></param>
        public SettingsModel(ControllerBase controller) : base(controller)
        {
            AllowMobile = DictHelper.RetrieveMobileLogin() ? "": "mobile";
            AllowOAuth = DictHelper.RetrieveOAuthLogin() ? "" : "oauth";
        }

        /// <summary>
        /// 获得 是否允许短信验证码登录
        /// </summary>
        public string AllowMobile { get; }

        /// <summary>
        /// 获得 是否允许第三方 OAuth 认证登录
        /// </summary>
        public string AllowOAuth { get; }
    }
}
