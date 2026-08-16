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
            return SanitizeHtml(XDocument.Parse(xml).Root.Value);
        }
        catch (Exception)
        {
            return SanitizeHtml(xml);
        }
    }

    public static string XmlFromHtml(string html)
    {
        var safeHtml = SanitizeHtml(html ?? String.Empty).Replace("]]>", "]]]]><![CDATA[>");
        return "<contents><![CDATA[" + safeHtml + "]]></contents>";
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