// SAXNotSupportedException.java - unsupported feature or value.
// http://www.saxproject.org
// Written by David Megginson
// NO WARRANTY!  This class is in the Public Domain.
// $Id: SAXNotSupportedException.java 226184 2005-04-08 10:53:24Z neeraj $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/xml/sax/SAXNotSupportedException.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.Xml.Sax
{
    /// <summary>
    /// Exception class for an unsupported operation.
    ///
    /// <blockquote>
    /// <em>This module, both source code and documentation, is in the
    /// Public Domain, and comes with <strong>NO WARRANTY</strong>.</em>
    /// See <a href='http://www.saxproject.org'>http://www.saxproject.org</a>
    /// for further information.
    /// </blockquote>
    ///
    /// An XMLReader will throw this exception when it recognizes a
    /// feature or property identifier, but cannot perform the requested
    /// operation (setting a state or value).  Other SAX2 applications and
    /// extensions may use this class for similar purposes.
    /// </summary>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotRecognizedException"/>
    public class SAXNotSupportedException : SAXException
    {
        /// <summary>Construct a new exception with no message.</summary>
        public SAXNotSupportedException() : base()
        {
        }

        /// <summary>Construct a new exception with the given message.</summary>
        /// <param name="message">The text message of the exception.</param>
        public SAXNotSupportedException(string? message) : base(message)
        {
        }
    }
}
