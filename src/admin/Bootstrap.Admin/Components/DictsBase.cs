using Bootstrap.Admin.Extensions;
using Bootstrap.Admin.Shared;
using Bootstrap.Security;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Bootstrap.Admin.Components
{
    /// <summary>
    /// 
    /// </summary>
    public class DictsBase : ComponentBase
    {
        /// <summary>
        /// 
        /// </summary>
        [Parameter]
        public IEnumerable<BootstrapDict> Items { get; set; } = new BootstrapDict[0];

        /// <summary>
        /// 
        /// </summary>
        [Parameter]
        public int ItemsCount { get; set; } = 0;

        /// <summary>
        /// 
        /// </summary>
        [Parameter]
        public int PageCount { get; set; } = 0;

        /// <summary>
        /// 
        /// </summary>
        [Parameter]
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 
        /// </summary>
        protected Toast Toast { get; set; } = new Toast();

        /// <summary>
        /// 
        /// </summary>
        protected SubmitModal<EditDict> EditModal { get; set; } = new SubmitModal<EditDict>();

        /// <summary>
        /// 
        /// </summary>
        protected Modal ConfirmModal { get; set; } = new Modal();

        /// <summary>
        /// 
        /// </summary>
        protected Pagination? Pagination { get; set; }

        /// <summary>
        /// 
        /// </summary>
        protected Table<BootstrapDict>? Table { get; set; }

        /// <summary>
        /// 
        /// </summary>
        protected EditDict Model { get; set; } = new EditDict();

        /// <summary>
        /// 
        /// </summary>
        protected LgbEditForm EditForm { get; set; } = new LgbEditForm();

        /// <summary>
        /// 
        /// </summary>
        protected BootstrapDict QueryModel { get; set; } = new BootstrapDict() { Define = -1 };

        /// <summary>
        /// 
        /// </summary>
        protected List<SelectedItem> DefineItems { get; set; } = new List<SelectedItem>(new SelectedItem[] { new SelectedItem() { Text = "系统使用", Value = "0" }, new SelectedItem() { Text = "自定义", Value = "1" } });

        /// <summary>
        /// 
        /// </summary>
        protected List<SelectedItem> QueryDefine { get; set; } = new List<SelectedItem>(new SelectedItem[] { new SelectedItem() { Text = "全部", Value = "-1", Active = true }, new SelectedItem() { Text = "系统使用", Value = "0" }, new SelectedItem() { Text = "自定义", Value = "1" } });

        /// <summary>
        /// 
        /// </summary>
        protected override void OnInitialized()
        {
            Query(1);
        }

        private bool showModal;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="firstRender"></param>
        protected override void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                if (Pagination != null)
                {
                    Pagination.ClickPageCallback = pageIndex =>
                    {
                        if (pageIndex != PageIndex)
                        {
                            Query(pageIndex);
                            Table?.ClearCheck();
                            StateHasChanged();
                        }
                    };
                    Pagination.PageItemsChangeCallback = () =>
                    {
                        Query(1);
                        Table?.ClearCheck();
                        StateHasChanged();
                    };
                }
                if (Table != null)
                {
                    Table.AddCallback = () =>
                    {
                        Model = new EditDict();
                        showModal = true;
                        StateHasChanged();
                    };
                    Table.EditCallback = () =>
                    {
                        if (Table.SelectedItems.Count == 1)
                        {
                            Model = Table.SelectedItems[0].ToEditDict();
                            showModal = true;
                            StateHasChanged();
                        }
                        else
                        {
                            Toast.Show("字典表编辑", "请选择要编辑的数据", ToastCategory.Information);
                        }
                    };
                    Table.DeleteCallback = () =>
                    {
                        if (Table.SelectedItems.Count > 0)
                        {
                            ConfirmModal.Show();
                        }
                        else
                        {
                            Toast.Show("字典表删除", "请选择要删除的数据", ToastCategory.Information);
                        }
                    };
                }
            }
            if (showModal)
            {
                showModal = false;
                EditModal.Show();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pageIndex"></param>
        protected void Query(int pageIndex = 1)
        {
            var data = DataAccess.DictHelper.RetrieveDicts();
            if (QueryModel.Define != -1) data = data.Where(d => d.Define == QueryModel.Define);
            if (QueryModel.Name != "") data = data.Where(d => d.Name == QueryModel.Name);
            if (QueryModel.Category != "") data = data.Where(d => d.Category == QueryModel.Category);
            ItemsCount = data.Count();

            var pageItems = Pagination?.PageItems ?? 20;
            Items = data.Skip((pageIndex - 1) * pageItems).Take(pageItems);
            PageCount = (int)Math.Ceiling(data.Count() * 1.0d / pageItems);
            PageIndex = pageIndex;
        }

        /// <summary>
        /// 
        /// </summary>
        protected void Save(EditContext context)
        {
            var valid = false;
            if (valid)  //DataAccess.DictHelper.Save(Model))
            {
                EditModal.Show();
                Toast.Show("保存数据", "保存数据成功");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dict"></param>
        protected void Edit(BootstrapDict dict)
        {
            if (Table != null)
            {
                Table.SelectedItems.Clear();
                Table.SelectedItems.Add(dict);
                Table.EditCallback();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dict"></param>
        protected void Delete(BootstrapDict dict)
        {
            if (Table != null)
            {
                Table.SelectedItems.Clear();
                Table.SelectedItems.Add(dict);
                Table.DeleteCallback();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected void DeleteConfirm()
        {
            if (Table != null)
            {
                ConfirmModal.Show();
                if (DataAccess.DictHelper.Delete(Table.SelectedItems.Select(t => t.Id ?? "")))
                {
                    Model = new EditDict();
                    Table.SelectedItems.Clear();
                    Toast.Show("删除数据", "删除数据成功");
                }
                else
                {
                    Toast.Show("删除数据", "删除数据成功", ToastCategory.Error);
                }
                Query(PageIndex);
                StateHasChanged();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected void HandleValidSubmit()
        {
            Console.WriteLine("OnValidSubmit");
        }
    }
}
