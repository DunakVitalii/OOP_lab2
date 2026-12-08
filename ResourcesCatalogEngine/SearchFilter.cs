using System;

namespace ResourcesCatalogEngine
{
    public class SearchFilter
    {
        public string Name { get; set; } = "";
        public string Author { get; set; } = "";
        public string Faculty { get; set; } = "";
        public string Department { get; set; } = "";
        public string Type { get; set; } = "";
        public string AttributeName { get; set; } = "";
        public string AttributeValue { get; set; } = "";

        public bool Matches(Resource r)
        {
            return Contains(r.Name, Name)
                && Contains(r.Author.FullName, Author)
                && Contains(r.Author.Faculty, Faculty)
                && Contains(r.Author.Department, Department)
                && TypeMatches(r.Type)
                && AttributeMatches(r);
        }

        private bool Contains(string value, string part)
        {
            if (string.IsNullOrEmpty(part))
            {
                return true;
            }
            if (value == null)
            {
                return false;
            }
            return value.Contains(part, StringComparison.OrdinalIgnoreCase);
        }

        private bool TypeMatches(string type)
        {
            if (string.IsNullOrEmpty(Type))
            {
                return true;
            }
            return string.Equals(type, Type, StringComparison.OrdinalIgnoreCase);
        }

        private bool AttributeMatches(Resource r)
        {
            if (string.IsNullOrEmpty(AttributeName))
            {
                return true;
            }
            if (!r.Attributes.TryGetValue(AttributeName, out string value))
            {
                return false;
            }
            if (string.IsNullOrEmpty(AttributeValue))
            {
                return true;
            }
            return string.Equals(value, AttributeValue, StringComparison.OrdinalIgnoreCase);
        }
    }
}
