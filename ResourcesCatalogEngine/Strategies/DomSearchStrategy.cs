using System.Collections.Generic;
using System.Xml;

namespace ResourcesCatalogEngine
{
    public class DomSearchStrategy : ISearchStrategy
    {
        public string Name
        {
            get { return "DOM (XmlDocument)"; }
        }

        public List<Resource> Search(string xmlPath, SearchFilter filter)
        {
            List<Resource> result = new List<Resource>();

            XmlDocument doc = new XmlDocument();
            doc.Load(xmlPath);

            foreach (XmlNode node in doc.SelectNodes("/Resources/Resource"))
            {
                Resource r = new Resource();
                foreach (XmlAttribute attribute in node.Attributes)
                {
                    r.Attributes[attribute.Name] = attribute.Value;
                }
                r.Name = node.SelectSingleNode("Name").InnerText;
                r.Annotation = node.SelectSingleNode("Annotation").InnerText;
                r.Type = node.SelectSingleNode("Type").InnerText;
                r.Author.FullName = node.SelectSingleNode("Author/FullName").InnerText;
                r.Author.Faculty = node.SelectSingleNode("Author/Faculty").InnerText;
                r.Author.Department = node.SelectSingleNode("Author/Department").InnerText;
                r.Conditions = node.SelectSingleNode("Conditions").InnerText;
                r.Address = node.SelectSingleNode("Address").InnerText;

                if (filter.Matches(r))
                {
                    result.Add(r);
                }
            }

            return result;
        }
    }
}
