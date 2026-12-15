// SAX input source.
// http://www.saxproject.org
// No warranty; no copyright -- use this as you will.
// $Id: InputSource.java 226184 2005-04-08 10:53:24Z neeraj $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/xml/sax/InputSource.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;

namespace LiquidTechnologies.Xerces.Apis.Org.Xml.Sax
{
    /// <summary>
    /// A single input source for an XML entity.
    ///
    /// <blockquote>
    /// <em>This module, both source code and documentation, is in the
    /// Public Domain, and comes with <strong>NO WARRANTY</strong>.</em>
    /// See <a href='http://www.saxproject.org'>http://www.saxproject.org</a>
    /// for further information.
    /// </blockquote>
    ///
    /// This class allows a SAX application to encapsulate information
    /// about an input source in a single object, which may include
    /// a public identifier, a system identifier, a byte stream (possibly
    /// with a specified encoding), and/or a character stream.
    ///
    /// There are two places that the application can deliver an
    /// input source to the parser: as the argument to the Parser.parse
    /// method, or as the return value of the EntityResolver.resolveEntity
    /// method.
    ///
    /// The SAX parser will use the InputSource object to determine how
    /// to read XML input.  If there is a character stream available, the
    /// parser will read that stream directly, disregarding any text
    /// encoding declaration found in that stream.
    /// If there is no character stream, but there is
    /// a byte stream, the parser will use that byte stream, using the
    /// encoding specified in the InputSource or else (if no encoding is
    /// specified) autodetecting the character encoding using an algorithm
    /// such as the one in the XML specification.  If neither a character
    /// stream nor a
    /// byte stream is available, the parser will attempt to open a URI
    /// connection to the resource identified by the system
    /// identifier.
    ///
    /// An InputSource object belongs to the application: the SAX parser
    /// shall never modify it in any way (it may modify a copy if
    /// necessary).  However, standard processing of both byte and
    /// character streams is to close them on as part of end-of-parse cleanup,
    /// so applications should not attempt to re-use such streams after they
    /// have been handed to a parser.  
    /// </summary>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader.Parse"/>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.EntityResolver.ResolveEntity"/>
    /// <seealso cref="Stream"/>
    /// <seealso cref="TextReader"/>
    public class InputSource
    {
        /// <summary>Zero-argument default constructor.</summary>
        /// <seealso cref="SetPublicId"/>
        /// <seealso cref="SetSystemId"/>
        /// <seealso cref="SetByteStream"/>
        /// <seealso cref="SetCharacterStream"/>
        /// <seealso cref="SetEncoding"/>
        public InputSource()
        {
        }

        /// <summary>
        /// Create a new input source with a system identifier.
        ///
        /// Applications may use setPublicId to include a
        /// public identifier as well, or setEncoding to specify
        /// the character encoding, if known.
        ///
        /// If the system identifier is a URL, it must be fully
        /// resolved (it may not be a relative URL).
        /// </summary>
        /// <param name="systemId">The system identifier (URI).</param>
        /// <seealso cref="SetPublicId"/>
        /// <seealso cref="SetSystemId"/>
        /// <seealso cref="SetByteStream"/>
        /// <seealso cref="SetEncoding"/>
        /// <seealso cref="SetCharacterStream"/>
        public InputSource(string? systemId)
        {
            SystemId = systemId;
        }

        /// <summary>
        /// Create a new input source with a byte stream.
        ///
        /// Application writers should use setSystemId() to provide a base
        /// for resolving relative URIs, may use setPublicId to include a
        /// public identifier, and may use setEncoding to specify the object's
        /// character encoding.
        /// </summary>
        /// <param name="byteStream">The raw byte stream containing the document.</param>
        /// <seealso cref="SetPublicId"/>
        /// <seealso cref="SetSystemId"/>
        /// <seealso cref="SetEncoding"/>
        /// <seealso cref="SetByteStream"/>
        /// <seealso cref="SetCharacterStream"/>
        public InputSource(Stream? byteStream)
        {
            ByteStream = byteStream;
        }

        /// <summary>
        /// Create a new input source with a character stream.
        ///
        /// Application writers should use setSystemId() to provide a base
        /// for resolving relative URIs, and may use setPublicId to include a
        /// public identifier.
        ///
        /// The character stream shall not include a byte order mark.
        /// </summary>
        /// <seealso cref="SetPublicId"/>
        /// <seealso cref="SetSystemId"/>
        /// <seealso cref="SetByteStream"/>
        /// <seealso cref="SetCharacterStream"/>
        public InputSource(TextReader? characterStream)
        {
            CharacterStream = characterStream;
        }

        /// <summary>Get the public identifier for this input source.</summary>
        /// <returns>The public identifier, or null if none was supplied.</returns>
        /// <seealso cref="SetPublicId"/>
        public virtual string? PublicId
        {
            get
            {
                return publicId;
            }
            // <summary>
            // Set the public identifier for this input source.
            //
            // The public identifier is always optional: if the application
            // writer includes one, it will be provided as part of the
            // location information.
            // </summary>
            // <param name="publicId">The public identifier as a string.</param>
            // <seealso cref="PublicId"/>
            // <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Locator.PublicId"/>
            // <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXParseException.PublicId"/>
            set
            {
                this.publicId = value;
            }
        }

        /// <summary>
        /// Get the system identifier for this input source.
        ///
        /// The getEncoding method will return the character encoding
        /// of the object pointed to, or null if unknown.
        ///
        /// If the system ID is a URL, it will be fully resolved.
        /// </summary>
        /// <returns>The system identifier, or null if none was supplied.</returns>
        /// <seealso cref="SetSystemId"/>
        /// <seealso cref="Encoding"/>
        public virtual string? SystemId
        {
            get
            {
                return systemId;
            }
            // <summary>
            // Set the system identifier for this input source.
            //
            // The system identifier is optional if there is a byte stream
            // or a character stream, but it is still useful to provide one,
            // since the application can use it to resolve relative URIs
            // and can include it in error messages and warnings (the parser
            // will attempt to open a connection to the URI only if
            // there is no byte stream or character stream specified).
            //
            // If the application knows the character encoding of the
            // object pointed to by the system identifier, it can register
            // the encoding using the setEncoding method.
            //
            // If the system identifier is a URL, it must be fully
            // resolved (it may not be a relative URL).
            // </summary>
            // <param name="systemId">The system identifier as a string.</param>
            // <seealso cref="SetEncoding"/>
            // <seealso cref="SystemId"/>
            // <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Locator.SystemId"/>
            // <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXParseException.SystemId"/>
            set
            {
                this.systemId = value;
            }
        }

        /// <summary>
        /// Get the byte stream for this input source.
        ///
        /// The getEncoding method will return the character
        /// encoding for this byte stream, or null if unknown.
        /// </summary>
        /// <returns>The byte stream, or null if none was supplied.</returns>
        /// <seealso cref="Encoding"/>
        /// <seealso cref="SetByteStream"/>
        public virtual Stream? ByteStream
        {
            get
            {
                return byteStream;
            }
            // <summary>
            // Set the byte stream for this input source.
            //
            // The SAX parser will ignore this if there is also a character
            // stream specified, but it will use a byte stream in preference
            // to opening a URI connection itself.
            //
            // If the application knows the character encoding of the
            // byte stream, it should set it with the setEncoding method.
            // </summary>
            // <param name="byteStream">
            // A byte stream containing an XML document or
            //        other entity.
            // </param>
            // <seealso cref="SetEncoding"/>
            // <seealso cref="ByteStream"/>
            // <seealso cref="Encoding"/>
            // <seealso cref="Stream"/>
            set
            {
                this.byteStream = value;
            }
        }

        /// <summary>
        /// Get the character encoding for a byte stream or URI.
        /// This value will be ignored when the application provides a
        /// character stream.
        /// </summary>
        /// <returns>The encoding, or null if none was supplied.</returns>
        /// <seealso cref="SetByteStream"/>
        /// <seealso cref="SystemId"/>
        /// <seealso cref="ByteStream"/>
        public virtual string? Encoding
        {
            get
            {
                return encoding;
            }
            // <summary>
            // Set the character encoding, if known.
            //
            // The encoding must be a string acceptable for an
            // XML encoding declaration (see section 4.3.3 of the XML 1.0
            // recommendation).
            //
            // This method has no effect when the application provides a
            // character stream.
            // </summary>
            // <param name="encoding">A string describing the character encoding.</param>
            // <seealso cref="SetSystemId"/>
            // <seealso cref="SetByteStream"/>
            // <seealso cref="Encoding"/>
            set
            {
                this.encoding = value;
            }
        }

        /// <summary>Get the character stream for this input source.</summary>
        /// <returns>The character stream, or null if none was supplied.</returns>
        /// <seealso cref="SetCharacterStream"/>
        public virtual TextReader? CharacterStream
        {
            get
            {
                return characterStream;
            }
            // <summary>
            // Set the character stream for this input source.
            //
            // If there is a character stream specified, the SAX parser
            // will ignore any byte stream and will not attempt to open
            // a URI connection to the system identifier.
            // </summary>
            // <param name="characterStream">
            // The character stream containing the
            //        XML document or other entity.
            // </param>
            // <seealso cref="CharacterStream"/>
            // <seealso cref="TextReader"/>
            set
            {
                this.characterStream = value;
            }
        }

        ////////////////////////////////////////////////////////////////////
        // Internal state.
        ////////////////////////////////////////////////////////////////////
        private string? publicId;

        private string? systemId;

        private Stream? byteStream;

        private string? encoding;

        private TextReader? characterStream;
    }
}
