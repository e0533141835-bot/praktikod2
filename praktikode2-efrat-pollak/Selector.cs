using System;
using System.Collections.Generic;
using System.Linq;

namespace praktikode2_efrat_pollak
{
    internal class Selector
    {
        public string TagName { get; set; }
        public string Id { get; set; }
        public List<string> Classes { get; set; } = new();
        public Selector Parent { get; set; }
        public Selector Child { get; set; }

        public static Selector FromString(string query)
        {
            var parts = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Selector root = new Selector();
            Selector current = root;

            foreach (var part in parts)
            {
                string temp = part;
                string tagName = null;
                string id = null;
                List<string> classes = new List<string>();

                while (!string.IsNullOrEmpty(temp))
                {
                    if (temp.StartsWith("#"))
                    {
                        int end = temp.IndexOfAny(new char[] { '.', '#' }, 1);
                        if (end == -1) end = temp.Length;
                        id = temp.Substring(1, end - 1);
                        temp = temp.Substring(end);
                    }
                    else if (temp.StartsWith("."))
                    {
                        int end = temp.IndexOfAny(new char[] { '.', '#' }, 1);
                        if (end == -1) end = temp.Length;
                        classes.Add(temp.Substring(1, end - 1));
                        temp = temp.Substring(end);
                    }
                    else
                    {
                        int end = temp.IndexOfAny(new char[] { '.', '#' });
                        if (end == -1) end = temp.Length;
                        tagName = temp.Substring(0, end);
                        temp = temp.Substring(end);
                    }
                }

                current.TagName = tagName;
                current.Id = id;
                current.Classes.AddRange(classes);

                Selector child = new Selector();
                current.Child = child;
                child.Parent = current;
                current = child;
            }

            return root;
        }
    }
}
