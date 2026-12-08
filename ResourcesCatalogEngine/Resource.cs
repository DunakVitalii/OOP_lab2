using System.Collections.Generic;
using System.Linq;

namespace ResourcesCatalogEngine
{
    public class Resource
    {
        public Dictionary<string, string> Attributes { get; set; } = new Dictionary<string, string>();
        public string Name { get; set; } = "";
        public string Annotation { get; set; } = "";
        public string Type { get; set; } = "";
        public Author Author { get; set; } = new Author();
        public string Conditions { get; set; } = "";
        public string Address { get; set; } = "";

        public string Id
        {
            get { return Attributes.TryGetValue("id", out string value) ? value : ""; }
        }

        public string AttributesText
        {
            get
            {
                return string.Join(", ", Attributes.Where(a => a.Key != "id").Select(a => a.Key + "=" + a.Value));
            }
        }
    }
}
