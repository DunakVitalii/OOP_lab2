using System.Collections.Generic;
using System.Xml;
using System.Xml.Schema;

namespace ResourcesCatalogEngine
{
    public class XmlValidator
    {
        private List<string> errors = new List<string>();

        public List<string> Validate(string xmlPath, string xsdPath)
        {
            errors = new List<string>();

            XmlReaderSettings settings = new XmlReaderSettings();
            settings.Schemas.Add(null, xsdPath);
            settings.ValidationType = ValidationType.Schema;
            settings.ValidationEventHandler += ValidationHandler;

            try
            {
                using (XmlReader reader = XmlReader.Create(xmlPath, settings))
                {
                    while (reader.Read()) { }
                }
            }
            catch (XmlException ex)
            {
                errors.Add("XML записано неправильно: " + ex.Message);
            }

            return errors;
        }

        private void ValidationHandler(object sender, ValidationEventArgs e)
        {
            errors.Add("Рядок " + e.Exception.LineNumber + ": " + e.Message);
        }
    }
}
