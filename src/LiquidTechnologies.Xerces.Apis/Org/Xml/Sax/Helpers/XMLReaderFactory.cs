// XMLReaderFactory.java - factory for creating a new reader.
// http://www.saxproject.org
// Written by David Megginson
// and by David Brownell
// NO WARRANTY!  This class is in the Public Domain.
// $Id: XMLReaderFactory.java 670295 2008-06-22 01:46:43Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/xml/sax/helpers/XMLReaderFactory.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;

namespace LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers
{
    /// <summary>
    /// Factory for creating an XML reader.
    ///
    /// <blockquote>
    /// <em>This module, both source code and documentation, is in the
    /// Public Domain, and comes with <strong>NO WARRANTY</strong>.</em>
    /// See <a href='http://www.saxproject.org'>http://www.saxproject.org</a>
    /// for further information.
    /// </blockquote>
    ///
    /// This class contains static methods for creating an XML reader
    /// from an explicit class name, or based on runtime defaults:
    ///
    /// <pre>
    /// try {
    ///   XMLReader myReader = XMLReaderFactory.createXMLReader();
    /// } catch (SAXException e) {
    ///   System.err.println(e.getMessage());
    /// }
    /// </pre>
    ///
    /// <strong>Note to Distributions bundled with parsers:</strong>
    /// You should modify the implementation of the no-arguments
    /// <em>createXMLReader</em> to handle cases where the external
    /// configuration mechanisms aren't set up.  That method should do its
    /// best to return a parser when one is in the class path, even when
    /// nothing bound its class name to <c>org.xml.sax.driver</c> so
    /// those configuration mechanisms would see it.
    /// </summary>
    public sealed class XMLReaderFactory
    {
        /// <summary>
        /// Private constructor.
        ///
        /// This constructor prevents the class from being instantiated.
        /// </summary>
        private XMLReaderFactory()
        {
        }

        private const string property = "org.xml.sax.driver";

        /// <summary>Default columns per line.</summary>

        /// <summary>
        /// Attempt to create an XMLReader from system defaults.
        /// In environments which can support it, the name of the XMLReader
        /// class is determined by trying each these options in order, and
        /// using the first one which succeeds: <ul>
        ///
        /// <li>If the system property <c>org.xml.sax.driver</c>
        /// has a value, that is used as an XMLReader class name. </li>
        ///
        /// <li>The JAR "Services API" is used to look for a class name
        /// in the <em>META-INF/services/org.xml.sax.driver</em> file in
        /// jarfiles available to the runtime.</li>
        ///
        /// <li> SAX parser distributions are strongly encouraged to provide
        /// a default XMLReader class name that will take effect only when
        /// previous options (on this list) are not successful.</li>
        ///
        /// <li>Finally, if <see cref="ParserFactory.MakeParser"/> can
        /// return a system default SAX1 parser, that parser is wrapped in
        /// a <see cref="ParserAdapter"/>.  (This is a migration aid for SAX1
        /// environments, where the <c>org.xml.sax.parser</c> system
        /// property will often be usable.) </li>
        ///
        /// </ul>
        ///
        ///  In environments such as small embedded systems, which can not
        /// support that flexibility, other mechanisms to determine the default
        /// may be used. 
        ///
        /// Note that many Java environments allow system properties to be
        /// initialized on a command line.  This means that <em>in most cases</em>
        /// setting a good value for that property ensures that calls to this
        /// method will succeed, except when security policies intervene.
        /// This will also maximize application portability to older SAX
        /// environments, with less robust implementations of this method.
        ///
        /// </summary>
        /// <returns>A new XMLReader.</returns>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// If no default XMLReader class
        ///            can be identified and instantiated.
        /// </exception>
        /// <seealso cref="CreateXMLReader"/>
        public static XMLReader CreateXMLReader()
        {
            // PORT: the system property, then the Xerces default; no META-INF/services lookup.
            string? className = null;

            // 1. try the JVM-instance-wide system property
            try { className = JavaSystem.GetProperty(property); }
            catch (Exception) { /* ignore */ }

            // 2. Distro-specific fallback
            if (className == null || className.Length == 0)
            {
                className = "org.apache.xerces.parsers.SAXParser";
            }

            return LoadClass(className);
        }

        /// <summary>
        /// Attempt to create an XML reader from a class name.
        ///
        /// Given a class name, this method attempts to load
        /// and instantiate the class as an XML reader.
        ///
        /// Note that this method will not be usable in environments where
        /// the caller (perhaps an applet) is not permitted to load classes
        /// dynamically.
        /// </summary>
        /// <returns>A new XML reader.</returns>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// If the class cannot be
        ///            loaded, instantiated, and cast to XMLReader.
        /// </exception>
        /// <seealso cref="CreateXMLReader"/>
        public static XMLReader CreateXMLReader(string className)
        {
            return LoadClass(className);
        }

        private static XMLReader LoadClass(string className)
        {
            object o;
            try {
                o = JavaClass.NewInstance(className);
            } catch (TypeLoadException e1) {
                throw new SAXException("SAX2 driver class " + className +
                        " not found", e1);
            } catch (MissingMethodException e3) {
                throw new SAXException("SAX2 driver class " + className +
                        " loaded but cannot be instantiated (no empty public constructor?)",
                        e3);
            } catch (MemberAccessException e2) {
                throw new SAXException("SAX2 driver class " + className +
                        " found but cannot be loaded", e2);
            }
            XMLReader? reader = o as XMLReader;
            if (reader == null) {
                throw new SAXException("SAX2 driver class " + className +
                        " does not implement XMLReader");
            }
            return reader;
        }
    }
}
