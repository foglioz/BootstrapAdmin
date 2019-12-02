using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Bootstrap.Admin.Components
{
    /// <summary>
    /// IValidComponent 接口
    /// </summary>
    public interface IValidComponent
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="results"></param>
        void Validate(IEnumerable<ValidationResult> results);
    }
}
