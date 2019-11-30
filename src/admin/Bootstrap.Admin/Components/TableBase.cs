using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System;
using System.Collections.Generic;

namespace Bootstrap.Admin.Components
{
    /// <summary>
    /// 表格组件类
    /// </summary>
    public class TableBase<TItem> : ComponentBase
    {
        /// <summary>
        /// 
        /// </summary>
        [Inject]
        protected IJSRuntime? JSRuntime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Parameter]
        public RenderFragment? TableHeader { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Parameter]
        public RenderFragment<TItem>? RowTemplate { get; set; }

        /// <summary>
        /// 按钮模板
        /// </summary>
        [Parameter]
        public RenderFragment<TItem>? ButtonTemplate { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Parameter]
        public RenderFragment? TableFooter { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Parameter]
        public IEnumerable<TItem> Items { get; set; } = new TItem[0];

        /// <summary>
        /// 
        /// </summary>
        public List<TItem> SelectedItems { get; protected set; } = new List<TItem>();

        /// <summary>
        /// 获得/设置 是否显示选择列 默认为 true
        /// </summary>
        [Parameter]
        public bool ShowCheckbox { get; set; } = true;

        /// <summary>
        /// 获得/设置 是否显示按钮列 默认为 true
        /// </summary>
        [Parameter]
        public bool ShowButtons { get; set; } = true;

        /// <summary>
        /// 获得/设置 是否显示工具栏 默认为 true
        /// </summary>
        [Parameter]
        public bool ShowToolBar { get; set; } = true;

        /// <summary>
        /// 获得/设置 按钮列 Header 文本 默认为 操作
        /// </summary>
        [Parameter]
        public string ButtonTemplateHeaderText { get; set; } = "操作";

        /// <summary>
        /// 新建按钮回调方法
        /// </summary>
        public Action AddCallback { get; set; } = new Action(() => { });
        /// <summary>
        /// 编辑按钮回调方法
        /// </summary>
        public Action EditCallback { get; set; } = new Action(() => { });

        /// <summary>
        /// 删除按钮回调方法
        /// </summary>
        public Action DeleteCallback { get; set; } = new Action(() => { });

        /// <summary>
        /// 清除勾选项
        /// </summary>
        public void ClearCheck() => SelectedItems.Clear();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <param name="check"></param>
        protected void ToggleCheck(TItem item, bool check)
        {
            if (item == null)
            {
                SelectedItems.Clear();
                if (check) SelectedItems.AddRange(Items);
            }
            else
            {
                if (check) SelectedItems.Add(item);
                else SelectedItems.Remove(item);
            }
            StateHasChanged();
        }
    }
}
