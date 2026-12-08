using System.Xml.Xsl;

namespace ResourcesCatalogEngine
{
    public class ReportMaker
    {
        public void MakeHtml(string xmlPath, string xsltPath, string htmlPath)
        {
            XslCompiledTransform transform = new XslCompiledTransform();
            transform.Load(xsltPath);
            transform.Transform(xmlPath, htmlPath);
        }
    }
}
