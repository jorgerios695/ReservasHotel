namespace PruebaTecnica.Presentation.TagHelpers;

using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Threading.Tasks;

[HtmlTargetElement("modal-body", ParentTag = "app-modal")]
public class ModalBodyTagHelper : TagHelper
{
    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        var content = await output.GetChildContentAsync();
        ((AppModalContext)context.Items[typeof(AppModalContext)]).Body = content;
        output.SuppressOutput();
    }
}
