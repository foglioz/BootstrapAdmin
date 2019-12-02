using Bootstrap.Security;
using System.ComponentModel.DataAnnotations;

namespace Bootstrap.Admin.Components
{
    /// <summary>
    /// 
    /// </summary>
    public class EditDict : BootstrapDict
    {
        /// <summary>
        /// 
        /// </summary>
        public new string Id { get; set; } = "";

        /// <summary>
        /// 
        /// </summary>
        [Required(AllowEmptyStrings = false, ErrorMessage = "这是必填字段")]
        [StringLength(5, ErrorMessage = "不可为空，50字以内 23")]
        public new string Category { get; set; } = "";

        /// <summary>
        /// 
        /// </summary>
        [Required(AllowEmptyStrings = false, ErrorMessage = "这是必填字段")]
        [StringLength(6, ErrorMessage = "不可为空，50字以内 12")]
        public new string Name { get; set; } = "";

        /// <summary>
        /// 
        /// </summary>
        [Required(AllowEmptyStrings = false, ErrorMessage = "这是必填字段")]
        [StringLength(2, ErrorMessage = "不可为空，50字以内 23")]
        public new string Code { get; set; } = "";

        /// <summary>
        /// 
        /// </summary>
        public new int Define { get; set; }
    }
}
