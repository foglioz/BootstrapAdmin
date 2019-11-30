using Bootstrap.Admin.Components;
using Bootstrap.Security;
using Microsoft.JSInterop;
using System.Threading.Tasks;

namespace Bootstrap.Admin.Extensions
{
    /// <summary>
    /// JSRuntime 扩展操作类
    /// </summary>
    public static class JSRuntimeExtensions
    {
        /// <summary>
        /// 根据指定菜单 ID 激活侧边栏菜单项
        /// </summary>
        /// <param name="jsRuntime"></param>
        /// <param name="menuId"></param>
        /// <returns></returns>
        public static void ActiveMenu(this IJSRuntime? jsRuntime, string? menuId)
        {
            if (!string.IsNullOrEmpty(menuId) && jsRuntime != null) jsRuntime.InvokeVoidAsync("$.activeMenu", menuId);
        }

        /// <summary>
        /// 导航条前移一个 Tab
        /// </summary>
        /// <param name="jSRuntime"></param>
        /// <returns></returns>
        public static async ValueTask<string> MovePrevTabAsync(this IJSRuntime? jSRuntime) => jSRuntime == null ? "" : await jSRuntime.InvokeAsync<string>("$.movePrevTab");

        /// <summary>
        /// 导航条后移一个 Tab
        /// </summary>
        /// <param name="jSRuntime"></param>
        /// <returns></returns>
        public static async ValueTask<string> MoveNextTabAsync(this IJSRuntime? jSRuntime) => jSRuntime == null ? "" : await jSRuntime.InvokeAsync<string>("$.moveNextTab");

        /// <summary>
        /// 移除指定 ID 的导航条
        /// </summary>
        /// <param name="jSRuntime"></param>
        /// <param name="tabId"></param>
        /// <returns></returns>
        public static async ValueTask<string> RemoveTabAsync(this IJSRuntime? jSRuntime, string? tabId) => string.IsNullOrEmpty(tabId) || jSRuntime == null ? "" : await jSRuntime.InvokeAsync<string>("$.removeTab", tabId);

        /// <summary>
        /// 启用动画
        /// </summary>
        /// <param name="jSRuntime"></param>
        public static void EnableAnimation(this IJSRuntime? jSRuntime) => jSRuntime.InvokeVoidAsync("$.initDocument");

        /// <summary>
        /// 修复 Modal 组件
        /// </summary>
        /// <param name="jSRuntime"></param>
        public static void InitModal(this IJSRuntime? jSRuntime) => jSRuntime.InvokeVoidAsync("$.initModal");

        /// <summary>
        /// 修复 Modal 组件
        /// </summary>
        /// <param name="jSRuntime"></param>
        public static void InitToast(this IJSRuntime? jSRuntime) => jSRuntime.InvokeVoidAsync("$.initToast");

        /// <summary>
        /// 弹出 Modal 组件
        /// </summary>
        /// <param name="jSRuntime"></param>
        /// <param name="modalId"></param>
        public static void ToggleModal(this IJSRuntime? jSRuntime, string modalId) => jSRuntime.InvokeVoidAsync("$.toggleModal", modalId);

        /// <summary>
        /// 弹出 Toast 组件
        /// </summary>
        /// <param name="jSRuntime"></param>
        public static void ShowToast(this IJSRuntime? jSRuntime) => jSRuntime.InvokeVoidAsync("$.showToast");

        /// <summary>
        /// 弹出 Tooltip 组件
        /// </summary>
        /// <param name="jSRuntime"></param>
        /// <param name="id"></param>
        /// <param name="method"></param>
        public static void Tooltip(this IJSRuntime? jSRuntime, string id, string method) => jSRuntime.InvokeVoidAsync("$.tooltip", $"#{id}", method);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="placement"></param>
        /// <param name="prefix"></param>
        /// <returns></returns>
        public static string ToCss(this Placement placement, string prefix = "")
        {
            string ret = "";
            switch (placement)
            {
                case Placement.Center:
                    ret = "center";
                    break;
                case Placement.Top:
                    ret = "top";
                    break;
                case Placement.TopLeft:
                    ret = "top-left";
                    break;
                case Placement.TopRight:
                    ret = "top-right";
                    break;
                case Placement.Bottom:
                    ret = "bottom";
                    break;
                case Placement.BottomLeft:
                    ret = "bottom-left";
                    break;
                case Placement.BottomRight:
                case Placement.Default:
                    ret = "bottom-right";
                    break;
            }
            return string.IsNullOrEmpty(prefix) ? ret : $"{prefix}-{ret}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="color"></param>
        /// <param name="prefix"></param>
        /// <returns></returns>
        public static string ToCss(this Color color, string prefix = "")
        {
            string ret = color.ToString().ToLowerInvariant();
            return string.IsNullOrEmpty(prefix) ? ret : $"{prefix}-{ret}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dict"></param>
        /// <returns></returns>
        public static EditDict ToEditDict(this BootstrapDict dict)
        {
            return new EditDict() { Category = dict.Category, Code = dict.Code, Define = dict.Define, Id = dict.Id ?? "", Name = dict.Name };
        }
    }
}
