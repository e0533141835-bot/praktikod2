using System;
using System.Collections.Generic;
using System.Linq;

namespace praktikode2_efrat_pollak
{
    internal class HtmlElement
    {
        public string Name { get; set; }
        public string Id { get; set; }
        public List<string> Classes { get; set; } = new();
        public List<string> Attributes { get; set; } = new();
        public string InnerHtml { get; set; } = "";
        public HtmlElement Parent { get; set; }
        public List<HtmlElement> Children { get; set; } = new();

        public IEnumerable<HtmlElement> Descendants()
        {
            Queue<HtmlElement> queue = new();
            queue.Enqueue(this);
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                yield return current;
                foreach (var child in current.Children)
                    queue.Enqueue(child);
            }
        }

        public IEnumerable<HtmlElement> Ancestors()
        {
            var current = Parent;
            while (current != null)
            {
                yield return current;
                current = current.Parent;
            }
        }

        public List<HtmlElement> QuerySelector(Selector selector)
        {
            HashSet<HtmlElement> resultSet = new();
            QueryRecursive(this, selector, resultSet);
            return resultSet.ToList();
        }

        private void QueryRecursive(HtmlElement element, Selector selector, HashSet<HtmlElement> resultSet)
        {
            foreach (var descendant in element.Descendants())
            {
                bool matches =
                    (selector.TagName == null || descendant.Name == selector.TagName) &&
                    (selector.Id == null || descendant.Id == selector.Id) &&
                    (!selector.Classes.Any() || selector.Classes.All(c => descendant.Classes.Contains(c)));

                if (matches)
                {
                    if (selector.Child == null)
                        resultSet.Add(descendant);
                    else
                        QueryRecursive(descendant, selector.Child, resultSet);
                }
            }
        }

        public override string ToString() => $"<{Name}> (Children: {Children.Count})";
    }
}
