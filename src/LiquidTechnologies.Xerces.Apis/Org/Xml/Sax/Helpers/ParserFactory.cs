//SAX parser factory.
//http://www.saxproject.org
//No warranty; no copyright -- use this as you will.
//$Id: ParserFactory.java 670295 2008-06-22 01:46:43Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/xml/sax/helpers/ParserFactory.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;

namespace LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers
{
    /// <summary>
    /// Java-specific class for dynamically loading SAX parsers.
    ///
    /// <blockquote>
    /// <em>This module, both source code and documentation, is in the
    /// Public Domain, and comes with <strong>NO WARRANTY</strong>.</em>
    /// See <a href='http://www.saxproject.org'>http://www.saxproject.org</a>
    /// for further information.
    /// </blockquote>
    ///
    /// <strong>Note:</strong> This class is designed to work with the now-deprecated
    /// SAX1 <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser">Parser</see> class.  SAX2 applications should use
    /// <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.XMLReaderFactory">XMLReaderFactory</see> instead.
    ///
    /// ParserFactory is not part of the platform-independent definition
    /// of SAX; it is an additional convenience class designed
    /// specifically for Java XML application writers.  SAX applications
    /// can use the static methods in this class to allocate a SAX parser
    /// dynamically at run-time based either on the value of the
    /// `org.xml.sax.parser' system property or on a string containing the class
    /// name.
    ///
    /// Note that the application still requires an XML parser that
    /// implements SAX1.
    /// </summary>
    [Obsolete("This class works with the deprecated <see cref=\"LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser\">Parser</see> interface.")]
    public class ParserFactory
    {
        /// <summary>Private null constructor.</summary>
        private ParserFactory()
        {
        }

        /// <summary>
        /// Create a new SAX parser using the `org.xml.sax.parser' system property.
        ///
        /// The named class must exist and must implement the
        /// <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser">Parser</see> interface.
        /// </summary>
        /// <exception cref="NullReferenceException">
        /// There is no value
        ///            for the `org.xml.sax.parser' system property.
        /// </exception>
        /// <exception cref="TypeLoadException">
        /// The SAX parser
        ///            class was not found (check your CLASSPATH).
        /// </exception>
        /// <exception cref="MemberAccessException">
        /// The SAX parser class was
        ///            found, but you do not have permission to load
        ///            it.
        /// </exception>
        /// <exception cref="MissingMethodException">
        /// The SAX parser class was
        ///            found but could not be instantiated.
        /// </exception>
        /// <exception cref="InvalidCastException">
        /// The SAX parser class
        ///            was found and instantiated, but does not implement
        ///            org.xml.sax.Parser.
        /// </exception>
        /// <seealso cref="MakeParser"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser"/>
        public static Parser MakeParser()
        {
            string? className = JavaSystem.GetProperty("org.xml.sax.parser");
            if (className == null) {
                throw new NullReferenceException("No value for sax.parser property");
            } else {
                return MakeParser(className);
            }
        }

        /// <summary>
        /// Create a new SAX parser object using the class name provided.
        ///
        /// The named class must exist and must implement the
        /// <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser">Parser</see> interface.
        /// </summary>
        /// <param name="className">
        /// A string containing the name of the
        ///                  SAX parser class.
        /// </param>
        /// <exception cref="TypeLoadException">
        /// The SAX parser
        ///            class was not found (check your CLASSPATH).
        /// </exception>
        /// <exception cref="MemberAccessException">
        /// The SAX parser class was
        ///            found, but you do not have permission to load
        ///            it.
        /// </exception>
        /// <exception cref="MissingMethodException">
        /// The SAX parser class was
        ///            found but could not be instantiated.
        /// </exception>
        /// <exception cref="InvalidCastException">
        /// The SAX parser class
        ///            was found and instantiated, but does not implement
        ///            org.xml.sax.Parser.
        /// </exception>
        /// <seealso cref="MakeParser"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser"/>
        public static Parser MakeParser(string className)
        {
            return (Parser) JavaClass.NewInstance(className);
        }
    }
}
