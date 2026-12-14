// SAX DTD handler.
// http://www.saxproject.org
// No warranty; no copyright -- use this as you will.
// $Id: DTDHandler.java 226184 2005-04-08 10:53:24Z neeraj $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/xml/sax/DTDHandler.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.Xml.Sax
{
    /// <summary>
    /// Receive notification of basic DTD-related events.
    ///
    /// <blockquote>
    /// <em>This module, both source code and documentation, is in the
    /// Public Domain, and comes with <strong>NO WARRANTY</strong>.</em>
    /// See <a href='http://www.saxproject.org'>http://www.saxproject.org</a>
    /// for further information.
    /// </blockquote>
    ///
    /// If a SAX application needs information about notations and
    /// unparsed entities, then the application implements this
    /// interface and registers an instance with the SAX parser using
    /// the parser's setDTDHandler method.  The parser uses the
    /// instance to report notation and unparsed entity declarations to
    /// the application.
    ///
    /// Note that this interface includes only those DTD events that
    /// the XML recommendation <em>requires</em> processors to report:
    /// notation and unparsed entity declarations.
    ///
    /// The SAX parser may report these events in any order, regardless
    /// of the order in which the notations and unparsed entities were
    /// declared; however, all DTD events must be reported after the
    /// document handler's startDocument event, and before the first
    /// startElement event.
    /// (If the <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext.LexicalHandler">LexicalHandler</see> is
    /// used, these events must also be reported before the endDTD event.)
    ///
    ///
    /// It is up to the application to store the information for
    /// future use (perhaps in a hash table or object tree).
    /// If the application encounters attributes of type "NOTATION",
    /// "ENTITY", or "ENTITIES", it can use the information that it
    /// obtained through this interface to find the entity and/or
    /// notation corresponding with the attribute value.
    /// </summary>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader.SetDTDHandler"/>
    public interface DTDHandler
    {
        /// <summary>
        /// Receive notification of a notation declaration event.
        ///
        /// It is up to the application to record the notation for later
        /// reference, if necessary;
        /// notations may appear as attribute values and in unparsed entity
        /// declarations, and are sometime used with processing instruction
        /// target names.
        ///
        /// At least one of publicId and systemId must be non-null.
        /// If a system identifier is present, and it is a URL, the SAX
        /// parser must resolve it fully before passing it to the
        /// application through this event.
        ///
        /// There is no guarantee that the notation declaration will be
        /// reported before any unparsed entities that use it.
        /// </summary>
        /// <param name="name">The notation name.</param>
        /// <param name="publicId">
        /// The notation's public identifier, or null if
        ///        none was given.
        /// </param>
        /// <param name="systemId">
        /// The notation's system identifier, or null if
        ///        none was given.
        /// </param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// Any SAX exception, possibly
        ///            wrapping another exception.
        /// </exception>
        /// <seealso cref="UnparsedEntityDecl"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Attributes"/>
        void NotationDecl(string name, string? publicId, string? systemId);

        /// <summary>
        /// Receive notification of an unparsed entity declaration event.
        ///
        /// Note that the notation name corresponds to a notation
        /// reported by the <see cref="NotationDecl">notationDecl</see> event.
        /// It is up to the application to record the entity for later
        /// reference, if necessary;
        /// unparsed entities may appear as attribute values.
        ///
        ///
        /// If the system identifier is a URL, the parser must resolve it
        /// fully before passing it to the application.
        /// </summary>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// Any SAX exception, possibly
        ///            wrapping another exception.
        /// </exception>
        /// <param name="name">The unparsed entity's name.</param>
        /// <param name="publicId">
        /// The entity's public identifier, or null if none
        ///        was given.
        /// </param>
        /// <param name="systemId">The entity's system identifier.</param>
        /// <param name="notationName">The name of the associated notation.</param>
        /// <seealso cref="NotationDecl"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Attributes"/>
        void UnparsedEntityDecl(string name, string? publicId, string? systemId, string notationName);
    }
}
