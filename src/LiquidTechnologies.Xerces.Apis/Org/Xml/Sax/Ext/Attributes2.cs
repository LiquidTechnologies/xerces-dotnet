// Attributes2.java - extended Attributes
// http://www.saxproject.org
// Public Domain: no warranty.
// $Id: Attributes2.java 226184 2005-04-08 10:53:24Z neeraj $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/xml/sax/ext/Attributes2.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;

namespace LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext
{
    /// <summary>
    /// SAX2 extension to augment the per-attribute information
    /// provided though <see cref="Attributes"/>.
    /// If an implementation supports this extension, the attributes
    /// provided in <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler.StartElement">ContentHandler.startElement()</see> will implement this interface,
    /// and the <em>http://xml.org/sax/features/use-attributes2</em>
    /// feature flag will have the value <em>true</em>.
    ///
    /// <blockquote>
    /// <em>This module, both source code and documentation, is in the
    /// Public Domain, and comes with <strong>NO WARRANTY</strong>.</em>
    /// </blockquote>
    ///
    ///  XMLReader implementations are not required to support this
    /// information, and it is not part of core-only SAX2 distributions.
    ///
    /// Note that if an attribute was defaulted (<em>!isSpecified()</em>)
    /// it will of necessity also have been declared (<em>isDeclared()</em>)
    /// in the DTD.
    /// Similarly if an attribute's type is anything except CDATA, then it
    /// must have been declared.
    ///
    /// </summary>
    public interface Attributes2 : Attributes
    {
        /// <summary>
        /// Returns false unless the attribute was declared in the DTD.
        /// This helps distinguish two kinds of attributes that SAX reports
        /// as CDATA:  ones that were declared (and hence are usually valid),
        /// and those that were not (and which are never valid).
        /// </summary>
        /// <param name="index">The attribute index (zero-based).</param>
        /// <returns>
        /// true if the attribute was declared in the DTD,
        /// 	false otherwise.
        /// </returns>
        /// <exception cref="IndexOutOfRangeException">
        /// When the
        ///            supplied index does not identify an attribute.
        /// </exception>
        bool IsDeclared(int index);

        /// <summary>
        /// Returns false unless the attribute was declared in the DTD.
        /// This helps distinguish two kinds of attributes that SAX reports
        /// as CDATA:  ones that were declared (and hence are usually valid),
        /// and those that were not (and which are never valid).
        /// </summary>
        /// <param name="qName">The XML qualified (prefixed) name.</param>
        /// <returns>
        /// true if the attribute was declared in the DTD,
        /// 	false otherwise.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// When the
        ///            supplied name does not identify an attribute.
        /// </exception>
        bool IsDeclared(string qName);

        /// <summary>
        /// Returns false unless the attribute was declared in the DTD.
        /// This helps distinguish two kinds of attributes that SAX reports
        /// as CDATA:  ones that were declared (and hence are usually valid),
        /// and those that were not (and which are never valid).
        ///
        /// Remember that since DTDs do not "understand" namespaces, the
        /// namespace URI associated with an attribute may not have come from
        /// the DTD.  The declaration will have applied to the attribute's
        /// <em>qName</em>.
        /// </summary>
        /// <param name="uri">
        /// The Namespace URI, or the empty string if
        ///        the name has no Namespace URI.
        /// </param>
        /// <param name="localName">The attribute's local name.</param>
        /// <returns>
        /// true if the attribute was declared in the DTD,
        /// 	false otherwise.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// When the
        ///            supplied names do not identify an attribute.
        /// </exception>
        bool IsDeclared(string? uri, string localName);

        /// <summary>
        /// Returns true unless the attribute value was provided
        /// by DTD defaulting.
        /// </summary>
        /// <param name="index">The attribute index (zero-based).</param>
        /// <returns>
        /// true if the value was found in the XML text,
        /// 	false if the value was provided by DTD defaulting.
        /// </returns>
        /// <exception cref="IndexOutOfRangeException">
        /// When the
        ///            supplied index does not identify an attribute.
        /// </exception>
        bool IsSpecified(int index);

        /// <summary>
        /// Returns true unless the attribute value was provided
        /// by DTD defaulting.
        ///
        /// Remember that since DTDs do not "understand" namespaces, the
        /// namespace URI associated with an attribute may not have come from
        /// the DTD.  The declaration will have applied to the attribute's
        /// <em>qName</em>.
        /// </summary>
        /// <param name="uri">
        /// The Namespace URI, or the empty string if
        ///        the name has no Namespace URI.
        /// </param>
        /// <param name="localName">The attribute's local name.</param>
        /// <returns>
        /// true if the value was found in the XML text,
        /// 	false if the value was provided by DTD defaulting.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// When the
        ///            supplied names do not identify an attribute.
        /// </exception>
        bool IsSpecified(string? uri, string localName);

        /// <summary>
        /// Returns true unless the attribute value was provided
        /// by DTD defaulting.
        /// </summary>
        /// <param name="qName">The XML qualified (prefixed) name.</param>
        /// <returns>
        /// true if the value was found in the XML text,
        /// 	false if the value was provided by DTD defaulting.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// When the
        ///            supplied name does not identify an attribute.
        /// </exception>
        bool IsSpecified(string qName);
    }
}
