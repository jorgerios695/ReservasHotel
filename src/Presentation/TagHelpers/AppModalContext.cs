namespace PruebaTecnica.Presentation.TagHelpers;

using Microsoft.AspNetCore.Razor.TagHelpers;

public class AppModalContext
{
    public TagHelperContent? Body   { get; set; }
    public TagHelperContent? Footer { get; set; }
}
