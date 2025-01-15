// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone


using BootstrapClient.Web.Core;

namespace BootstrapClient.Web.Shared.Components
{
    /// <summary>
    /// 
    /// </summary>
    public partial class Rs422gddzcszrbt1v2Search : ComponentBase
    {
        private List<SelectedItem>? Items { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Parameter]
        [NotNull]
        public Rs422gddzcszrbt1v2SearchModel? Value { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Parameter]
        public EventCallback<Rs422gddzcszrbt1v2SearchModel> ValueChanged { get; set; }

        /// <summary>
        /// 
        /// </summary>
        protected override void OnInitialized()
        {
            base.OnInitialized();

            Items = new List<SelectedItem>
            {
                new SelectedItem("", "全部")
            };
            //Items.AddRange(LookupHelper.GetExceptionCategory());
        }
    }
}
