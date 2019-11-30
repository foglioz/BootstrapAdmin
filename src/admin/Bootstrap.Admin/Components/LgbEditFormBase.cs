using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Bootstrap.Admin.Components
{
    /// <summary>
    /// LgbEditForm 组件
    /// </summary>
    public class LgbEditFormBase : ComponentBase
    {
        /// <summary>
        /// Gets or sets a collection of additional attributes that will be applied to the created <c>form</c> element.
        /// </summary>
        [Parameter(CaptureUnmatchedValues = true)]
        public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

        /// <summary>
        /// Specifies the top-level model object for the form. An edit context will
        /// be constructed for this model. If using this parameter, do not also supply
        /// a value for <see cref="EditContext"/>.
        /// </summary>
        [Parameter]
        public object? Model { get; set; }

        /// <summary>
        /// Specifies the content to be rendered inside this
        /// </summary>
        [Parameter]
        public RenderFragment? ChildContent { get; set; }

        /// <summary>
        /// A callback that will be invoked when the form is submitted.
        /// If using this parameter, you are responsible for triggering any validation
        /// manually, e.g., by calling <see cref="EditContext.Validate"/>.
        /// </summary>
        [Parameter] public EventCallback<EditContext> OnSubmit { get; set; }

        /// <summary>
        /// A callback that will be invoked when the form is submitted and the
        /// <see cref="EditContext"/> is determined to be valid.
        /// </summary>
        [Parameter] public EventCallback<EditContext> OnValidSubmit { get; set; }

        /// <summary>
        /// A callback that will be invoked when the form is submitted and the
        /// <see cref="EditContext"/> is determined to be invalid.
        /// </summary>
        [Parameter] public EventCallback<EditContext> OnInvalidSubmit { get; set; }

        /// <summary>
        /// 
        /// </summary>
        private static ConcurrentDictionary<(Type ModelType, string FieldName), IValidComponent> _componentsCache = new ConcurrentDictionary<(Type, string), IValidComponent>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="comp"></param>
        public void Add((Type ModelType, string FieldName) key, IValidComponent comp)
        {
            _componentsCache.AddOrUpdate(key, k => comp, (k, c) => c = comp);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldIdentifier"></param>
        /// <param name="results"></param>
        public void ShowResults(FieldIdentifier fieldIdentifier, IEnumerable<ValidationResult> results)
        {
            if (_componentsCache.TryGetValue((fieldIdentifier.Model.GetType(), fieldIdentifier.FieldName), out var comp))
            {
                comp.ShowResults(results);
            }
        }
    }
}
