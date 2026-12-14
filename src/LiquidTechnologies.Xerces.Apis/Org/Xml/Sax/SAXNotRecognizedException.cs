// SAXNotRecognizedException.java - unrecognized feature or value.
// http://www.saxproject.org
// Written by David Megginson
// NO WARRANTY!  This class is in the Public Domain.
// $Id: SAXNotRecognizedException.java 226184 2005-04-08 10:53:24Z neeraj $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/xml/sax/SAXNotRecognizedException.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.Xml.Sax
{
    /// <summary>
    /// Exception class for an unrecognized identifier.
    ///
    /// <blockquote>
    /// <em>This module, both source code and documentation, is in the
    /// Public Domain, and comes with <strong>NO WARRANTY</strong>.</em>
    /// See <a href='http://www.saxproject.org'>http://www.saxproject.org</a>
    /// for further information.
    /// </blockquote>
    ///
    /// An XMLReader will throw this exception when it finds an
    /// unrecognized feature or property identifier; SAX applications and
    /// extensions may use this class for other, similar purposes.
    /// </summary>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotSupportedException"/>
    public class SAXNotRecognizedException : SAXException
    {
        /// <summary>Default constructor.</summary>
        public SAXNotRecognizedException() : base()
        {
        }

        /// <summary>Construct a new exception with the given message.</summary>
        /// <param name="message">The text message of the exception.</param>
        public SAXNotRecognizedException(string? message) : base(message)
        {
        }
    }
}
