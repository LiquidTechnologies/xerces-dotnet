using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Tests
{
    /// <summary>
    /// PORT: test support, not in Xerces-J. <c>new SAXParser()</c> creates the default
    /// <c>XIncludeAwareParserConfiguration</c>, which needs XML Schema and is ported in Phase 6. Until
    /// then, tests that use the default constructor select a ported configuration through the
    /// <c>org.apache.xerces.xni.parser.XMLParserConfiguration</c> system property, as Java allows.
    /// Fixtures that call <see cref="Use"/> must be <c>[NonParallelizable]</c>: the property is global.
    /// </summary>
    internal static class DefaultParserConfiguration
    {
        internal const string Property = "org.apache.xerces.xni.parser.XMLParserConfiguration";

        /// <summary>The validating DTD configuration (XML 1.0 and 1.1).</summary>
        internal const string Dtd = "org.apache.xerces.parsers.XML11DTDConfiguration";

        /// <summary>
        /// The base of the default configuration: XML Schema and DTD validation without XInclude
        /// (XIncludeAwareParserConfiguration is ported in Phase 8).
        /// </summary>
        internal const string Xml11 = "org.apache.xerces.parsers.XML11Configuration";

        /// <summary>Sets the property; returns the previous value for <see cref="Restore"/>.</summary>
        internal static string Use(string configuration)
        {
            string saved = JavaSystem.GetProperty(Property);
            JavaSystem.SetProperty(Property, configuration);
            return saved;
        }

        internal static void Restore(string saved)
        {
            if (saved == null)
            {
                JavaSystem.ClearProperty(Property);
            }
            else
            {
                JavaSystem.SetProperty(Property, saved);
            }
        }
    }
}
