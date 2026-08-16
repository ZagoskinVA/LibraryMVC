using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace LibraryMVC.Infrastructure.Helpers;

public static class BookHelper
{
    public static string HtmlFromXml(string xml)
    {
        if (String.IsNullOrWhiteSpace(xml))
            return String.Empty;

        try
        {
            var root = XDocument.Parse(xml).Root;
            var html = root?.Element("body")?.Element("html")?.Value
                       ?? root?.Value
                       ?? String.Empty;
            return SanitizeHtml(html);
        }
        catch (Exception)
        {
            return SanitizeHtml(xml);
        }
    }

    public static string XmlFromHtml(string html)
    {
        var safeHtml = SanitizeHtml(html ?? String.Empty).Replace("]]>", "]]]]><![CDATA[>");
        return "<contents><metadata><language>ru</language><format>html</format></metadata>" +
               "<body><html><![CDATA[" + safeHtml + "]]></html></body></contents>";
    }

    private static string SanitizeHtml(string html)
    {
        html = Regex.Replace(html ?? String.Empty, @"<(script|style)[^>]*>.*?</\1>", String.Empty,
            RegexOptions.IgnoreCase | RegexOptions.Singleline);
        html = Regex.Replace(html, @"<(?!(?:/?(?:p|br|strong|em|u|ul|ol|li|h[1-6])\b))[^>]*>", String.Empty,
            RegexOptions.IgnoreCase);
        return Regex.Replace(html, @"<(/?(?:p|br|strong|em|u|ul|ol|li|h[1-6]))\b[^>]*>", "<$1>",
            RegexOptions.IgnoreCase);
    }
}
