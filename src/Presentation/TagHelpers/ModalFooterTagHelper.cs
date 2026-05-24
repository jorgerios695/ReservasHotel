namespace PruebaTecnica.Presentation.TagHelpers;

using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Threading.Tasks;

[HtmlTargetElement("modal-footer", ParentTag = "app-modal")]
public class ModalFooterTagHelper : TagHelper
{
    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        var content = await output.GetChildContentAsync();
        ((AppModalContext)context.Items[typeof(AppModalContext)]).Footer = content;
        output.SuppressOutput();
    }
}
