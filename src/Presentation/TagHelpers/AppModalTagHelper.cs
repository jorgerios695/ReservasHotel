namespace PruebaTecnica.Presentation.TagHelpers;

using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

/// <summary>
/// Uso:
///   &lt;app-modal id="modal-xxx" title="Título" size="lg"
///              icon="fas fa-icon" icon-bg="bg-blue-100" icon-color="text-blue-600"&gt;
///     &lt;modal-body&gt; ...contenido... &lt;/modal-body&gt;
///     &lt;modal-footer&gt; ...botones... &lt;/modal-footer&gt;
///   &lt;/app-modal&gt;
/// </summary>
[HtmlTargetElement("app-modal", Attributes = "title")]
public class AppModalTagHelper : TagHelper
{
    [HtmlAttributeName("id")]
    public string ModalId { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    /// <summary>sm · md · lg · xl · 2xl · 3xl · 4xl · full</summary>
    public string Size { get; set; } = "lg";

    public string Icon { get; set; } = "fas fa-window-restore";

    [HtmlAttributeName("icon-bg")]
    public string IconBg { get; set; } = "bg-blue-100";

    [HtmlAttributeName("icon-color")]
    public string IconColor { get; set; } = "text-blue-600";

    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        // 1. Publicar el contexto compartido para que los hijos lo rellenen
        var modalCtx = new AppModalContext();
        context.Items[typeof(AppModalContext)] = modalCtx;

        // 2. Procesar hijos: modal-body y modal-footer guardan su contenido
        //    en modalCtx y suprimen su propia salida
        await output.GetChildContentAsync();

        // 3. Resolver clases del panel según tamaño
        bool isFullscreen = Size == "full";

        var panelSize = Size switch
        {
            "sm"   => "max-w-sm",
            "md"   => "max-w-md",
            "lg"   => "max-w-lg",
            "xl"   => "max-w-xl",
            "2xl"  => "max-w-2xl",
            "3xl"  => "max-w-3xl",
            "4xl"  => "max-w-4xl",
            "full" => "w-full h-full",
            _      => "max-w-lg"
        };

        var panelShape = isFullscreen
            ? "rounded-none shadow-none"
            : "rounded-2xl shadow-2xl";

        var panelHeight = isFullscreen
            ? "h-full"
            : "max-h-[90vh]";

        // 4. Atributos del overlay
        output.TagName = "div";
        output.Attributes.SetAttribute("id", ModalId);
        output.Attributes.SetAttribute("class",
            "app-modal fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/50 " +
            "opacity-0 pointer-events-none transition-opacity duration-200");
        output.Attributes.SetAttribute("role", "dialog");
        output.Attributes.SetAttribute("aria-modal", "true");
        output.Attributes.SetAttribute("aria-labelledby", $"{ModalId}-title");

        // 5. Construir HTML interior
        var encodedTitle = HtmlEncoder.Default.Encode(Title);
        var bodyHtml     = modalCtx.Body?.GetContent()   ?? string.Empty;
        var footerHtml   = modalCtx.Footer != null && !modalCtx.Footer.IsEmptyOrWhiteSpace
            ? $"<div class=\"px-6 py-4 border-t border-gray-100 flex justify-end gap-2\">{modalCtx.Footer.GetContent()}</div>"
            : string.Empty;

        output.Content.SetHtmlContent(
            $"<div class=\"app-modal-panel bg-white {panelShape} w-full {panelSize} flex flex-col " +
            $"overflow-hidden {panelHeight} scale-95 opacity-0 transition-all duration-200\">" +

                "<div class=\"flex items-center justify-between px-6 py-4 border-b border-gray-100\">" +
                    "<div class=\"flex items-center gap-3 min-w-0\">" +
                        $"<div class=\"w-9 h-9 rounded-full {IconBg} flex items-center justify-center flex-shrink-0\">" +
                            $"<i class=\"{Icon} {IconColor}\"></i>" +
                        "</div>" +
                        $"<h3 id=\"{ModalId}-title\" class=\"text-base font-bold text-gray-900 truncate\">{encodedTitle}</h3>" +
                    "</div>" +
                    "<button data-modal-close " +
                            "class=\"text-gray-400 hover:text-gray-600 p-1.5 rounded-lg hover:bg-gray-100 transition-colors flex-shrink-0 ml-2\">" +
                        "<i class=\"fas fa-xmark text-lg\"></i>" +
                    "</button>" +
                "</div>" +

                $"<div class=\"px-6 py-5 overflow-y-auto flex-1\">{bodyHtml}</div>" +

                footerHtml +

            "</div>");
    }
}
