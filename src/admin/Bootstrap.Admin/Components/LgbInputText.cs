using Bootstrap.Admin.Extensions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.JSInterop;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Bootstrap.Admin.Components
{
    /// <summary>
    /// LgbInputText 组件
    /// </summary>
    public class LgbInputText : InputText, IValidComponent
    {
        /// <summary>
        /// 
        /// </summary>
        [Inject]
        protected IJSRuntime? JSRuntime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [CascadingParameter]
        public LgbEditFormBase EditForm { get; set; } = new LgbEditFormBase();

        /// <summary>
        /// 
        /// </summary>
        [Parameter]
        public string Id { get; set; } = "";

        /// <summary>
        /// 
        /// </summary>
        [Parameter]
        public string ValidateMessage { get; set; } = "";

        /// <summary>
        /// 
        /// </summary>
        protected string ValidCss { get; set; } = "";

        private string _tooltipMethod = "";
        /// <summary>
        /// 
        /// </summary>
        public void ShowResults(IEnumerable<ValidationResult> results)
        {
            if (results.Any())
            {
                ValidateMessage = results.First().ErrorMessage;
                ValidCss = "is-invalid";
                _tooltipMethod = "show";
            }
            else
            {
                ValidateMessage = "";
                ValidCss = "is-valid";
                _tooltipMethod = "dispose";
            }
            StateHasChanged();
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void OnInitialized()
        {
            EditForm.Add((FieldIdentifier.Model.GetType(), FieldIdentifier.FieldName), this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="firstRender"></param>
        protected override void OnAfterRender(bool firstRender)
        {
            if (!string.IsNullOrEmpty(_tooltipMethod))
            {
                JSRuntime.Tooltip(Id, _tooltipMethod);
                _tooltipMethod = "";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenElement(0, "input");
            builder.AddMultipleAttributes(1, AdditionalAttributes);
            builder.AddAttribute(2, "class", $"{CssClass} {ValidCss}");
            builder.AddAttribute(3, "value", BindConverter.FormatValue(CurrentValue));
            builder.AddAttribute(4, "oninput", EventCallback.Factory.CreateBinder<string>(this, __value => CurrentValueAsString = __value, CurrentValueAsString));
            if (!string.IsNullOrEmpty(ValidateMessage)) builder.AddAttribute(5, "data-original-title", ValidateMessage);
            if (!string.IsNullOrEmpty(Id)) builder.AddAttribute(6, "id", Id);
            builder.CloseElement();
        }
    }
}
