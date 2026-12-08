using System.Collections.Generic;
using System.Xml;

namespace ResourcesCatalogEngine
{
    public class SaxSearchStrategy : ISearchStrategy
    {
        public string Name
        {
            get { return "SAX (XmlReader)"; }
        }

        public List<Resource> Search(string xmlPath, SearchFilter filter)
        {
            List<Resource> result = new List<Resource>();

            Resource current = null;
            string element = "";

            using (XmlReader reader = XmlReader.Create(xmlPath))
            {
                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element)
                    {
                        element = reader.Name;
                        if (element == "Resource")
                        {
                            current = new Resource();
                            while (reader.MoveToNextAttribute())
                            {
                                current.Attributes[reader.Name] = reader.Value;
                            }
                            reader.MoveToElement();
                        }
                    }
                    else if (reader.NodeType == XmlNodeType.Text && current != null)
                    {
                        SetField(current, element, reader.Value);
                    }
                    else if (reader.NodeType == XmlNodeType.EndElement && reader.Name == "Resource")
                    {
                        if (filter.Matches(current))
                        {
                            result.Add(current);
                        }
                        current = null;
                    }
                }
            }

            return result;
        }

        private void SetField(Resource r, string element, string text)
        {
            switch (element)
            {
                case "Name": r.Name = text; break;
                case "Annotation": r.Annotation = text; break;
                case "Type": r.Type = text; break;
                case "FullName": r.Author.FullName = text; break;
                case "Faculty": r.Author.Faculty = text; break;
                case "Department": r.Author.Department = text; break;
                case "Conditions": r.Conditions = text; break;
                case "Address": r.Address = text; break;
            }
        }
    }
}
