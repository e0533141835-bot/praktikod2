using System;

namespace praktikode2_efrat_pollak
{
    internal class HtmlHelper
    {
        private static HtmlHelper _instance;
        public static HtmlHelper Instance => _instance ??= new HtmlHelper();

        public string[] Open { get; }
        public string[] Close { get; }

        private HtmlHelper()
        {
            Open = new string[]
            {
                "html", "head", "body", "div", "span", "h1", "h2", "h3", "h4",
                "h5", "h6", "p", "a", "ul", "ol", "li", "table", "tr", "td",
                "th", "form", "input", "button", "section", "header", "footer",
                "nav", "main", "article", "aside", "img", "meta", "link", "script", "style"
            };

            Close = new string[]
            {
                "img", "input", "meta", "link", "br", "hr", "source"
            };
        }
    }
}
