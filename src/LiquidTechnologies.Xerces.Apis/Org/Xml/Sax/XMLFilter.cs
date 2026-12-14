// XMLFilter.java - filter SAX2 events.
// http://www.saxproject.org
// Written by David Megginson
// NO WARRANTY!  This class is in the Public Domain.
// $Id: XMLFilter.java 226184 2005-04-08 10:53:24Z neeraj $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/xml/sax/XMLFilter.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.Xml.Sax
{
    /// <summary>
    /// Interface for an XML filter.
    ///
    /// <blockquote>
    /// <em>This module, both source code and documentation, is in the
    /// Public Domain, and comes with <strong>NO WARRANTY</strong>.</em>
    /// See <a href='http://www.saxproject.org'>http://www.saxproject.org</a>
    /// for further information.
    /// </blockquote>
    ///
    /// An XML filter is like an XML reader, except that it obtains its
    /// events from another XML reader rather than a primary source like
    /// an XML document or database.  Filters can modify a stream of
    /// events as they pass on to the final application.
    ///
    /// The XMLFilterImpl helper class provides a convenient base
    /// for creating SAX2 filters, by passing on all <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.EntityResolver">EntityResolver</see>, <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DTDHandler">DTDHandler</see>,
    /// <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler">ContentHandler</see> and <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ErrorHandler">ErrorHandler</see> events automatically.
    /// </summary>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.XMLFilterImpl"/>
    public interface XMLFilter : XMLReader
    {
        /// <summary>
        /// Get the parent reader.
        ///
        /// This method allows the application to query the parent
        /// reader (which may be another filter).  It is generally a
        /// bad idea to perform any operations on the parent reader
        /// directly: they should all pass through this filter.
        /// </summary>
        /// <returns>The parent filter, or null if none has been set.</returns>
        XMLReader? Parent { get; set; }
    }
}
