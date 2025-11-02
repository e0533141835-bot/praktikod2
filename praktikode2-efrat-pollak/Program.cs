using System;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace praktikode2_efrat_pollak
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var helper = HtmlHelper.Instance;
            Console.WriteLine($" html tags : {helper.Open.Length}  .");
            Console.WriteLine($" close html tags : {helper.Close.Length}  .");

            var html = await Load("https://malkabruk.co.il/");
            Console.WriteLine($"✅  length: {html.Length} .");

            var cleanHtml = new Regex("\\s+").Replace(html, " ");
            Console.WriteLine("✅ clean -HTML.");

            var htmlParts = Regex.Matches(cleanHtml, @"<[^>]+>|[^<]+")
                                 .Cast<Match>()
                                 .Select(m => m.Value)
                                 .Where(s => !string.IsNullOrWhiteSpace(s))
                                 .ToList();

            Console.WriteLine($"✅ found {htmlParts.Count}  parts-HTML.");

            var serializer = new HtmlSerializer();
            HtmlElement root = serializer.BuildTree(htmlParts);

            Console.WriteLine("\n✨ the root:");
            PrintTree(root);

            var selector = Selector.FromString(".modal");
            var results = root.QuerySelector(selector);
            Console.WriteLine($"\n  elements selector: {results.Count}");
        }

        static async Task<string> Load(string url)
        {
            using HttpClient client = new();
            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        static void PrintTree(HtmlElement node, int indent = 0)
        {
            string prefix = new(' ', indent * 2);
            Console.WriteLine($"{prefix}<{node.Name}>");

            if (node.Attributes.Count > 0)
                Console.WriteLine($"{prefix}  Attributes: {string.Join(", ", node.Attributes)}");
            if (node.Classes.Count > 0)
                Console.WriteLine($"{prefix}  Classes: {string.Join(", ", node.Classes)}");
            if (!string.IsNullOrEmpty(node.InnerHtml))
                Console.WriteLine($"{prefix}  InnerHtml: \"{node.InnerHtml}\"");

            foreach (var child in node.Children)
                PrintTree(child, indent + 1);
        }
    }
}
