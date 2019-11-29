using Microsoft.AspNetCore.Components;
using System;

namespace Bootstrap.Admin.Components
{
    /// <summary>
    /// Checkbox 组件基类
    /// </summary>
    /// <typeparam name="TItem"></typeparam>
    public class CheckboxBase<TItem> : ComponentBase
    {
#nullable disable
        /// <summary>
        /// 获得/设置 数据绑定项
        /// </summary>
        [Parameter]
        public TItem Item { get; set; }
#nullable restore

        /// <summary>
        /// 获得/设置 显示文本
        /// </summary>
        [Parameter]
        public string Text { get; set; } = "";

        /// <summary>
        /// 获得/设置 是否被选中
        /// </summary>
        [Parameter]
        public bool Checked { get; set; }

        /// <summary>
        /// 勾选回调方法
        /// </summary>
        [Parameter]
        public Action<TItem, bool> ToggleCallback { get; set; } = new Action<TItem, bool>((v, c) => { });

        /// <summary>
        /// 点击控件方法
        /// </summary>
        public void Toggle()
        {
            Checked = !Checked;
            ToggleCallback(Item, Checked);
        }

        /// <summary>
        /// 
        /// </summary>
        [Parameter]
        public Func<TItem, bool> SetCheckCallback { get; set; } = new Func<TItem, bool>(v => false);

        /// <summary>
        /// 
        /// </summary>
        protected override void OnParametersSet() => Checked = SetCheckCallback(Item);
    }
}
