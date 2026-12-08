using System.Xml.Linq;

namespace XRechnung.UBL;

internal static class XmlExtensions
{
    extension(XElement element)
    {
        /// <summary>
        /// Creates a common aggregate component.
        /// </summary>
        public static XElement CAC(string name, params object?[] content) => new XElement(UblNamespaces.CommonAggregateComponents + name, content);

        /// <summary>
        /// Creates a common basic component.
        /// </summary>
        public static XElement CBC(string name, params object?[] content) => new XElement(UblNamespaces.CommonBasicComponents + name, content);

        /// <summary>
        /// Gets a common basic component.
        /// </summary>
        public XElement? CBC(string name) => element.Element(UblNamespaces.CommonBasicComponents + name);

        /// <summary>
        /// Gets a common aggregate component.
        /// </summary>
        public XElement? CAC(string name) => element.Element(UblNamespaces.CommonAggregateComponents + name);

        /// <summary>
        /// Gets common aggregate components.
        /// </summary>
        public IEnumerable<XElement> CACs(string name) => element.Elements(UblNamespaces.CommonAggregateComponents + name);
    }
}