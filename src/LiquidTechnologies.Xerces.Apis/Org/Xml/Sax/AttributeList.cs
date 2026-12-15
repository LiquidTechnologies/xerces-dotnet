// SAX Attribute List Interface.
// http://www.saxproject.org
// No warranty; no copyright -- use this as you will.
// $Id: AttributeList.java 226184 2005-04-08 10:53:24Z neeraj $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/xml/sax/AttributeList.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.Xml.Sax
{
    /// <summary>
    /// Interface for an element's attribute specifications.
    ///
    /// <blockquote>
    /// <em>This module, both source code and documentation, is in the
    /// Public Domain, and comes with <strong>NO WARRANTY</strong>.</em>
    /// See <a href='http://www.saxproject.org'>http://www.saxproject.org</a>
    /// for further information.
    /// </blockquote>
    ///
    /// This is the original SAX1 interface for reporting an element's
    /// attributes.  Unlike the new <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Attributes">Attributes</see>
    /// interface, it does not support Namespace-related information.
    ///
    /// When an attribute list is supplied as part of a
    /// <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler.StartElement">startElement</see>
    /// event, the list will return valid results only during the
    /// scope of the event; once the event handler returns control
    /// to the parser, the attribute list is invalid.  To save a
    /// persistent copy of the attribute list, use the SAX1
    /// <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.AttributeListImpl">AttributeListImpl</see>
    /// helper class.
    ///
    /// An attribute list includes only attributes that have been
    /// specified or defaulted: #IMPLIED attributes will not be included.
    ///
    /// There are two ways for the SAX application to obtain information
    /// from the AttributeList.  First, it can iterate through the entire
    /// list:
    ///
    /// <pre>
    /// public void startElement (String name, AttributeList atts) {
    ///   for (int i = 0; i < atts.getLength(); i++) {
    ///     String name = atts.getName(i);
    ///     String type = atts.getType(i);
    ///     String value = atts.getValue(i);
    ///     [...]
    ///   }
    /// }
    /// </pre>
    ///
    /// (Note that the result of getLength() will be zero if there
    /// are no attributes.)
    ///
    /// As an alternative, the application can request the value or
    /// type of specific attributes:
    ///
    /// <pre>
    /// public void startElement (String name, AttributeList atts) {
    ///   String identifier = atts.getValue("id");
    ///   String label = atts.getValue("label");
    ///   [...]
    /// }
    /// </pre>
    /// </summary>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler.StartElement"/>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.AttributeListImpl"/>
    [Obsolete("This interface has been replaced by the SAX2 <see cref=\"LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Attributes\">Attributes</see> interface, which includes Namespace support.")]
    public interface AttributeList
    {
        ////////////////////////////////////////////////////////////////////
        // Iteration methods.
        ////////////////////////////////////////////////////////////////////
        /// <summary>
        /// Return the number of attributes in this list.
        ///
        /// The SAX parser may provide attributes in any
        /// arbitrary order, regardless of the order in which they were
        /// declared or specified.  The number of attributes may be
        /// zero.
        /// </summary>
        /// <returns>The number of attributes in the list.</returns>
        int Length { get; }

        /// <summary>
        /// Return the name of an attribute in this list (by position).
        ///
        /// The names must be unique: the SAX parser shall not include the
        /// same attribute twice.  Attributes without values (those declared
        /// #IMPLIED without a value specified in the start tag) will be
        /// omitted from the list.
        ///
        /// If the attribute name has a namespace prefix, the prefix
        /// will still be attached.
        /// </summary>
        /// <param name="i">The index of the attribute in the list (starting at 0).</param>
        /// <returns>
        /// The name of the indexed attribute, or null
        ///         if the index is out of range.
        /// </returns>
        /// <seealso cref="Length"/>
        string? GetName(int i);

        /// <summary>
        /// Return the type of an attribute in the list (by position).
        ///
        /// The attribute type is one of the strings "CDATA", "ID",
        /// "IDREF", "IDREFS", "NMTOKEN", "NMTOKENS", "ENTITY", "ENTITIES",
        /// or "NOTATION" (always in upper case).
        ///
        /// If the parser has not read a declaration for the attribute,
        /// or if the parser does not report attribute types, then it must
        /// return the value "CDATA" as stated in the XML 1.0 Recommentation
        /// (clause 3.3.3, "Attribute-Value Normalization").
        ///
        /// For an enumerated attribute that is not a notation, the
        /// parser will report the type as "NMTOKEN".
        /// </summary>
        /// <param name="i">The index of the attribute in the list (starting at 0).</param>
        /// <returns>
        /// The attribute type as a string, or
        ///         null if the index is out of range.
        /// </returns>
        /// <seealso cref="Length"/>
        /// <seealso cref="Type"/>
        string? GetType(int i);

        /// <summary>
        /// Return the value of an attribute in the list (by position).
        ///
        /// If the attribute value is a list of tokens (IDREFS,
        /// ENTITIES, or NMTOKENS), the tokens will be concatenated
        /// into a single string separated by whitespace.
        /// </summary>
        /// <param name="i">The index of the attribute in the list (starting at 0).</param>
        /// <returns>
        /// The attribute value as a string, or
        ///         null if the index is out of range.
        /// </returns>
        /// <seealso cref="Length"/>
        /// <seealso cref="Value"/>
        string? GetValue(int i);

        ////////////////////////////////////////////////////////////////////
        // Lookup methods.
        ////////////////////////////////////////////////////////////////////
        /// <summary>
        /// Return the type of an attribute in the list (by name).
        ///
        /// The return value is the same as the return value for
        /// getType(int).
        ///
        /// If the attribute name has a namespace prefix in the document,
        /// the application must include the prefix here.
        /// </summary>
        /// <param name="name">The name of the attribute.</param>
        /// <returns>
        /// The attribute type as a string, or null if no
        ///         such attribute exists.
        /// </returns>
        /// <seealso cref="Type"/>
        string? GetType(string name);

        /// <summary>
        /// Return the value of an attribute in the list (by name).
        ///
        /// The return value is the same as the return value for
        /// getValue(int).
        ///
        /// If the attribute name has a namespace prefix in the document,
        /// the application must include the prefix here.
        /// </summary>
        /// <param name="name">the name of the attribute to return</param>
        /// <returns>
        /// The attribute value as a string, or null if
        ///         no such attribute exists.
        /// </returns>
        /// <seealso cref="Value"/>
        string? GetValue(string name);
    }
}
