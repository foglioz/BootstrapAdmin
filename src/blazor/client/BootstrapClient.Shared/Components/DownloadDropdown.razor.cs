// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

namespace BootstrapClient.Web.Shared.Components
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TModel"></typeparam>
    public partial class DownloadDropdown<TModel> where TModel : class
    {
        /// <summary>
        /// 
        /// </summary>
        [Parameter]
        [NotNull]
        public ITableExportContext<TModel>? Context { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Parameter]
        public Func<ITableExportContext<TModel>, Task>? ExportExcelAsync { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Parameter]
        public string? DownloadFileName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Parameter]
        public string? DownloadCsvFileName { get; set; }

        [Inject]
        [NotNull]
        private ITableExport? ExcelExport { get; set; }

        /// <summary>
        /// ToastService 服务实例
        /// </summary>
        [Inject]
        [NotNull]
        private ToastService? Toast { get; set; }

        private async Task OnExportPageExcelAsync()
        {
            if (Context != null)
            {
                var ret = await ExcelExport.ExportExcelAsync(Context.Rows, Context.GetVisibleColumns(), DownloadFileName);
                if (ret)
                {
                    await Toast.Success("Excel 导出", "导出当前页数据成功");
                }
            }
        }

        private async Task OnExportExcelAsync()
        {
            if (ExportExcelAsync != null)
            {
                await ExportExcelAsync(Context);
            }
        }

        private async Task OnExportCsvAsync()
        {
            var ret = await ExcelExport.ExportCsvAsync(Context.Rows, Context.GetVisibleColumns(), DownloadCsvFileName);
            if (ret)
            {
                await Toast.Success("Csv 导出", "导出当前页数据成功");
            }
        }
    }
}
