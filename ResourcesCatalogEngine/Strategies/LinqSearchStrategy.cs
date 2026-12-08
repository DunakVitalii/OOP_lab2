using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace ResourcesCatalogEngine
{
    public class LinqSearchStrategy : ISearchStrategy
    {
        public string Name
        {
            get { return "LINQ to XML (XDocument)"; }
        }

        public List<Resource> Search(string xmlPath, SearchFilter filter)
        {
            XDocument doc = XDocument.Load(xmlPath);

            var query = from e in doc.Root.Elements("Resource")
                        select new Resource
                        {
                            Attributes = e.Attributes().ToDictionary(a => a.Name.LocalName, a => a.Value),
                            Name = (string)e.Element("Name"),
                            Annotation = (string)e.Element("Annotation"),
                            Type = (string)e.Element("Type"),
                            Author = new Author
                            {
                                FullName = (string)e.Element("Author").Element("FullName"),
                                Faculty = (string)e.Element("Author").Element("Faculty"),
                                Department = (string)e.Element("Author").Element("Department")
                            },
                            Conditions = (string)e.Element("Conditions"),
                            Address = (string)e.Element("Address")
                        };

            return query.Where(r => filter.Matches(r)).ToList();
        }
    }
}
