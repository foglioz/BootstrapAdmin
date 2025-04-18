// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using PetaPoco;
using System.Text;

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

        [Inject]
        [NotNull]
        private IPidcjlog1? Pidcjlog1Service { get; set; }

        [Inject]
        [NotNull]
        private ToastService? ToastService { get; set; }

        [Inject]
        [NotNull]
        private DownloadService? DownloadService { get; set; }

        private async Task OnExportCsvAsync()
        {
            var sql = new Sql(" SELECT * from PIDCJLOG ");

            var options = Context.BuildQueryPageOptions();
            foreach (var searchs in options.CustomerSearches)
            {
                var f = searchs.GetFilterConditions();
                if (f.FilterAction == FilterAction.GreaterThanOrEqual)
                {
                    sql.Where($"{f.FieldKey} >= @0", f.FieldValue);
                }
                else if (f.FilterAction == FilterAction.Contains)
                {
                    sql.Where($"{f.FieldKey} like @0", $"%{f.FieldValue}%");
                }
                else if (f.FilterAction == FilterAction.LessThanOrEqual)
                {
                    sql.Where($"{f.FieldKey} <= @0", f.FieldValue);
                }
                else
                {
                    sql.Where($"{f.FieldKey} = @0", f.FieldValue);
                }
            }
            sql.OrderBy($"CJTIME ASC");
            var data = Pidcjlog1Service.GetAll(sql);
            if (data != null)
            {
                var exportTitle = "导出 Csv 操作";
                var option = new ToastOption
                {
                    Title = exportTitle,
                    Category = ToastCategory.Information,
                    Content = "正在导出 Csv 请稍等"
                };
                await ToastService.Show(option);

                using var stream = new MemoryStream();
                await stream.WriteAsync(Encoding.GetEncoding("GB2312").GetBytes("采集时间,压传低压1（mV）,压传低压2（mV）,1SCCM流量计流量(SCCM)（mg/s）,比例阀回采电流（mA）\r\n"));
                foreach (var item in data)
                {
                    await stream.WriteAsync(Encoding.GetEncoding("GB2312").GetBytes($"{item.CJTIME},{item.DYMV1},{item.DYMV2},{item.LLJ1LL},{item.PIDOptionCurrentValue}\r\n"));
                }
                stream.Position = 0;
                await DownloadService.DownloadFromStreamAsync($"PIDCJLOG-{DateTime.Now:yyyyMMddHHmmss}.csv", stream);
                await ToastService.Information("文件下载", "下载成功");
                stream.Close();

                option = new ToastOption
                {
                    Title = exportTitle,
                    Category = ToastCategory.Success,
                    Content = "文件下载成功"
                };
                await ToastService.Show(option);
            }
            else
            {
                await ToastService.Information("文件下载", "请先查询数据");
            }
        }
    }
}
