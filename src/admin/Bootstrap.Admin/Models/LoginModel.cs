using Bootstrap.DataAccess;

namespace Bootstrap.Admin.Models
{
    /// <summary>
    /// 登陆页面 Model
    /// </summary>
    public class LoginModel : ModelBase
    {
        /// <summary>
        /// 默认构造函数
        /// </summary>
        public LoginModel()
        {
            ImageLibUrl = DictHelper.RetrieveImagesLibUrl();
        }

        /// <summary>
        /// 验证码图床地址
        /// </summary>
        public string ImageLibUrl { get; protected set; }

        /// <summary>
        /// 是否登录认证失败
        /// </summary>
        public bool AuthFailed { get; set; }
    }
}
