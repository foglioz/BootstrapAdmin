namespace Bootstrap.DataAccess
{
    /// <summary>
    /// GitHub 用户信息
    /// </summary>
    public class GitHubUser
    {
        /// <summary>
        /// 获得/设置 Id 主键
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 获得/设置 登陆名
        /// </summary>
        public string Login { get; set; }

        /// <summary>
        /// 获得/设置 显示名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 获得/设置 头像地址
        /// </summary>
        public string Avatar_Url { get; set; }
    }
}
