// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone


using BootstrapClient.Web.Core;

namespace BootstrapClient.Web.Shared.Components
{
    /// <summary>
    /// 
    /// </summary>
    public partial class Pidcjlog1Search : ComponentBase
    {
        private List<SelectedItem>? Items { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Parameter]
        [NotNull]
        public Pidcjlog1SearchModel? Value { get; set; }

        [Inject]
        [NotNull]
        private IBdda1? Bdda1Service { get; set; }
        [Inject]
        [NotNull]
        private IBdms? BdmsService { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Parameter]
        public EventCallback<Pidcjlog1SearchModel> ValueChanged { get; set; }

        private List<SelectedItem> _bddaItems = [];
        private List<SelectedItem> _bdmsItems = [];
        private string SelectedBdItem = "";
        private string SelectedMsItem = "";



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
            _bddaItems.AddRange(Bdda1Service.GetAll().Select(i => new SelectedItem($"{i.CPDH}-{i.CPBM}", $"{i.CPDH}-{i.CPBM}")));
            _bddaItems.Insert(0, new SelectedItem("", "全部"));

            _bdmsItems.AddRange(BdmsService.GetAll().Select(i => new SelectedItem($"{i.MSMC}", $"{i.MSMC}")));
            _bdmsItems.Insert(0, new SelectedItem("", "全部"));
        }
    }
}
