using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace praktikode2_efrat_pollak
{
    internal class HtmlSerializer
    {
        public HtmlElement BuildTree(List<string> htmlParts)
        {
            HtmlElement root = new() { Name = "root" };
            HtmlElement current = root;

            foreach (var part in htmlParts)
            {
                string trimmed = part.Trim();
                if (string.IsNullOrEmpty(trimmed)) continue;

                if (trimmed.StartsWith("</"))
                {
                    if (current.Parent != null)
                        current = current.Parent;
                    continue;
                }

                if (trimmed.StartsWith("<"))
                {
                    var matchTag = Regex.Match(trimmed, @"^<(\w+)");
                    if (!matchTag.Success) continue;

                    string tagName = matchTag.Groups[1].Value;
                    string attrPart = trimmed.Substring(matchTag.Length).TrimEnd('>', '/');

                    HtmlElement newTag = new()
                    {
                        Name = tagName,
                        Parent = current
                    };

                    foreach (Match m in Regex.Matches(attrPart, @"(\w+)=""(.*?)"""))
                    {
                        newTag.Attributes.Add($"{m.Groups[1].Value}={m.Groups[2].Value}");
                        if (m.Groups[1].Value == "class")
                            newTag.Classes.AddRange(m.Groups[2].Value.Split(' ', StringSplitOptions.RemoveEmptyEntries));
                        if (m.Groups[1].Value == "id")
                            newTag.Id = m.Groups[2].Value;
                    }

                    current.Children.Add(newTag);

                    bool selfClosing = trimmed.EndsWith("/>") || HtmlHelper.Instance.Close.Contains(tagName);
                    if (!selfClosing)
                        current = newTag;
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(trimmed))
                    current.InnerHtml += (current.InnerHtml.Length > 0 ? " " : "") + trimmed;
            }

            return root;
        }
    }
}
