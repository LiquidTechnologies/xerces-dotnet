/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 * 
 *      http://www.apache.org/licenses/LICENSE-2.0
 * 
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xerces/xinclude/XIncludeTextReader.java, commit 12a1d295).

using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Io;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Xinclude
{
    /// <summary>
    /// This class is used for reading resources requested in &lt;include&gt; elements,
    /// when the parse attribute of the &lt;include&gt; element is "text".  Using this
    /// class will open the location, detect the encoding, and discard the byte order
    /// mark, if applicable.
    ///
    /// REVISIT:
    /// Much of the code in this class is taken from XMLEntityManager.  It would be nice
    /// if this code could be shared in some way.  However, since XMLEntityManager is used
    /// for reading files as XML, and this needs to read files as text, there would need
    /// to be some refactoring done.
    /// </summary>
    /// <seealso cref="XIncludeHandler"/>
    public class XIncludeTextReader
    {
        private TextReader fReader;

        private readonly XIncludeHandler fHandler;

        private XMLInputSource fSource;

        private XMLErrorReporter fErrorReporter;

        private XMLString fTempString = new XMLString();

        /// <summary>Construct the XIncludeReader using the XMLInputSource and XIncludeHandler.</summary>
        /// <param name="source">The XMLInputSource to use.</param>
        /// <param name="handler">The XIncludeHandler to use.</param>
        /// <param name="bufferSize">The size of this text reader's buffer.</param>
        public XIncludeTextReader(XMLInputSource source, XIncludeHandler handler, int bufferSize)
        {
            fHandler = handler;
            fSource = source;
            fTempString = new XMLString(new char[bufferSize + 1], 0, 0);
        }

        /// <summary>
        /// Sets the XMLErrorReporter used for reporting errors while
        /// reading the text include.
        /// </summary>
        /// <param name="errorReporter">
        /// the XMLErrorReporter to be used for
        /// reporting errors.
        /// </param>
        public virtual void SetErrorReporter(XMLErrorReporter errorReporter)
        {
            fErrorReporter = errorReporter;
        }

        /// <summary>Return the Reader for given XMLInputSource.</summary>
        /// <param name="source">The XMLInputSource to use.</param>
        protected internal virtual TextReader GetReader(XMLInputSource source)
        {
            if (source.CharacterStream != null) {
                return source.CharacterStream;
            }
            else {
                Stream stream = null;

                string encoding = source.Encoding;
                if (encoding == null) {
                    encoding = "UTF-8";
                }
                if (source.ByteStream != null) {
                    stream = source.ByteStream;
                    // Wrap the InputStream so that it is possible to rewind it.
                    if (!(stream is JavaBufferedInputStream)) {
                        stream = new JavaBufferedInputStream(stream, fTempString.ch.Length);
                    }
                }
                else {
                    string expandedSystemId = XMLEntityManager.ExpandSystemId(source.SystemId, source.BaseSystemId, false);

                    Uri url = JavaUrl.NewUrl(expandedSystemId);
                    URLConnection urlCon = url.OpenConnection();

                    // If this is an HTTP connection attach any request properties to the request.
                    if (urlCon is HttpURLConnection && source is HTTPInputSource) {
                        HttpURLConnection urlConnection = (HttpURLConnection) urlCon;
                        HTTPInputSource httpInputSource = (HTTPInputSource) source;

                        // set request properties
                        Iterator propIter = httpInputSource.HTTPRequestProperties;
                        while (propIter.HasNext()) {
                            DictionaryEntry entry = (DictionaryEntry) propIter.Next();
                            urlConnection.SetRequestProperty((string) entry.Key, (string) entry.Value);
                        }

                        // set preference for redirection
                        bool followRedirects = httpInputSource.FollowHTTPRedirects;
                        if (!followRedirects) {
                            urlConnection.SetInstanceFollowRedirects(followRedirects);
                        }
                    }

                    // Wrap the InputStream so that it is possible to rewind it.
                    stream = new JavaBufferedInputStream(urlCon.InputStream);

                    // content type will be string like "text/xml; charset=UTF-8" or "text/xml"
                    string rawContentType = urlCon.ContentType;

                    // text/xml and application/xml offer only one optional parameter
                    int index = (rawContentType != null) ? rawContentType.IndexOf(';') : -1;

                    string contentType;
                    string charset = null;
                    if (index != -1) {
                        // this should be something like "text/xml"
                        contentType = rawContentType.Substring(0, index).JavaTrim();

                        // this should be something like "charset=UTF-8", but we want to
                        // strip it down to just "UTF-8"
                        charset = rawContentType.Substring(index + 1).JavaTrim();
                        if (charset.StartsWith("charset=", StringComparison.Ordinal)) {
                            // 8 is the length of "charset="
                            charset = charset.Substring(8).JavaTrim();
                            // strip quotes, if present
                            if ((charset[0] == '"'
                                && charset[charset.Length - 1] == '"')
                                || (charset[0] == '\''
                                    && charset[charset.Length - 1]
                                        == '\'')) {
                                charset =
                                    charset.Substring(1, (charset.Length - 1) - 1);
                            }
                        }
                        else {
                            charset = null;
                        }
                    }
                    else {
                        contentType = (rawContentType != null) ? rawContentType.JavaTrim() : "";
                    }

                    string detectedEncoding = null;
                    /**  The encoding of such a resource is determined by:
                        1 external encoding information, if available, otherwise
                             -- the most common type of external information is the "charset" parameter of a MIME package
                        2 if the media type of the resource is text/xml, application/xml, or matches the conventions text/*+xml or application/*+xml as described in XML Media Types [IETF RFC 3023], the encoding is recognized as specified in XML 1.0, otherwise
                        3 the value of the encoding attribute if one exists, otherwise
                        4 UTF-8.
                     **/
                    if (contentType.Equals("text/xml", StringComparison.Ordinal)) {
                        if (charset != null) {
                            detectedEncoding = charset;
                        }
                        else {
                            // see RFC2376 or 3023, section 3.1
                            detectedEncoding = "US-ASCII";
                        }
                    }
                    else if (contentType.Equals("application/xml", StringComparison.Ordinal)) {
                        if (charset != null) {
                            detectedEncoding = charset;
                        }
                        else {
                            // see RFC2376 or 3023, section 3.2
                            detectedEncoding = GetEncodingName(stream);
                        }
                    }
                    else if (contentType.EndsWith("+xml", StringComparison.Ordinal)) {
                        detectedEncoding = GetEncodingName(stream);
                    }

                    if (detectedEncoding != null) {
                        encoding = detectedEncoding;
                    }
                    // else 3 or 4.
                }

                encoding = encoding.ToUpperInvariant();

                // eat the Byte Order Mark
                encoding = ConsumeBOM(stream, encoding);

                // If the document is UTF-8, UTF-16, US-ASCII or ISO-8859-1 use
                // the Xerces readers for these encodings. For US-ASCII and ISO-8859-1
                // consult the encoding map since these encodings have many aliases.
                if (encoding.Equals("UTF-8", StringComparison.Ordinal)) {
                    return CreateUTF8Reader(stream);
                }
                else if (encoding.Equals("UTF-16BE", StringComparison.Ordinal)) {
                    return CreateUTF16Reader(stream, true);
                }
                else if (encoding.Equals("UTF-16LE", StringComparison.Ordinal)) {
                    return CreateUTF16Reader(stream, false);
                }

                // Try to use a Java reader.
                string javaEncoding = EncodingMap.GetIANA2JavaMapping(encoding);

                // If the specified encoding wasn't a recognized IANA encoding throw an IOException.
                // The XIncludeHandler will report this as a ResourceError and then will
                // attempt to include a fallback if there is one.
                if (javaEncoding == null) {
                    MessageFormatter aFormatter =
                        fErrorReporter.GetMessageFormatter(XMLMessageFormatter.XML_DOMAIN);
                    CultureInfo aLocale = fErrorReporter.Locale;
                    throw new IOException( aFormatter.FormatMessage( aLocale,
                        "EncodingDeclInvalid",
                        new object[] {encoding} ) );
                }
                else if (javaEncoding.Equals("ASCII", StringComparison.Ordinal)) {
                    return CreateASCIIReader(stream);
                }
                else if (javaEncoding.Equals("ISO8859_1", StringComparison.Ordinal)) {
                    return CreateLatin1Reader(stream);
                }
                return JavaCharset.NewInputStreamReader(stream, encoding); // PORT: Java InputStreamReader(stream, javaEncoding)
            }
        }

        /// <summary>Create a new UTF-8 reader from the InputStream. *</summary>
        private TextReader CreateUTF8Reader(Stream stream)
        {
            return new UTF8Reader(stream,
                    fTempString.ch.Length,
                    fErrorReporter.GetMessageFormatter(XMLMessageFormatter.XML_DOMAIN),
                    fErrorReporter.Locale);
        }

        /// <summary>Create a new UTF-16 reader from the InputStream. *</summary>
        private TextReader CreateUTF16Reader(Stream stream, bool isBigEndian)
        {
            return new UTF16Reader(stream,
                    (fTempString.ch.Length << 1),
                    isBigEndian,
                    fErrorReporter.GetMessageFormatter(XMLMessageFormatter.XML_DOMAIN),
                    fErrorReporter.Locale);
        }

        /// <summary>Create a new ASCII reader from the InputStream. *</summary>
        private TextReader CreateASCIIReader(Stream stream)
        {
            return new ASCIIReader(stream,
                    fTempString.ch.Length,
                    fErrorReporter.GetMessageFormatter(XMLMessageFormatter.XML_DOMAIN),
                    fErrorReporter.Locale);
        }

        /// <summary>Create a new ISO-8859-1 reader from the InputStream. *</summary>
        private TextReader CreateLatin1Reader(Stream stream)
        {
            return new Latin1Reader(stream, fTempString.ch.Length);
        }

        /// <summary>
        /// XMLEntityManager cares about endian-ness, since it creates its own optimized
        /// readers. Since we're just using generic Java readers for now, we're not caring
        /// about endian-ness.  If this changes, even more code needs to be copied from
        /// XMLEntity manager. -- PJM
        /// </summary>
        protected internal virtual string GetEncodingName(Stream stream)
        {
            byte[] b4 = new byte[4];
            string encoding = null;

            // this has the potential to throw an exception
            // it will be fixed when we ensure the stream is rewindable (see note above)
            stream.Mark(4);
            int count = stream.Read(b4, 0, 4);
            stream.Reset();
            if (count == 4) {
                encoding = GetEncodingName(b4);
            }

            return encoding;
        }

        /// <summary>
        /// Removes the byte order mark from the stream, if
        /// it exists and returns the encoding name.
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="encoding"></param>
        /// <exception cref="IOException"></exception>
        protected internal virtual string ConsumeBOM(Stream stream, string encoding)
        {

            byte[] b = new byte[3];
            int count = 0;
            stream.Mark(3);
            if (encoding.Equals("UTF-8", StringComparison.Ordinal)) {
                count = stream.Read(b, 0, 3);
                if (count == 3) {
                    int b0 = b[0] & 0xFF;
                    int b1 = b[1] & 0xFF;
                    int b2 = b[2] & 0xFF;
                    if (b0 != 0xEF || b1 != 0xBB || b2 != 0xBF) {
                        // First three bytes are not BOM, so reset.
                        stream.Reset();
                    }
                }
                else {
                    stream.Reset();
                }
            }
            else if (encoding.StartsWith("UTF-16", StringComparison.Ordinal)) {
                count = stream.Read(b, 0, 2);
                if (count == 2) {
                    int b0 = b[0] & 0xFF;
                    int b1 = b[1] & 0xFF;
                    if (b0 == 0xFE && b1 == 0xFF) {
                        return "UTF-16BE";
                    }
                    else if (b0 == 0xFF && b1 == 0xFE) {
                        return "UTF-16LE";
                    }
                }
                // First two bytes are not BOM, so reset.
                stream.Reset();
            }
            // We could do UTF-32, but since the getEncodingName() doesn't support that
            // we won't support it here.
            // To implement UTF-32, look for:  00 00 FE FF for big-endian
            //                             or  FF FE 00 00 for little-endian
            return encoding;
        }

        /// <summary>
        /// REVISIT: This code is taken from org.apache.xerces.impl.XMLEntityManager.
        ///          Is there any way we can share the code, without having it implemented twice?
        ///          I think we should make it public and static in XMLEntityManager. --PJM
        ///
        /// Returns the IANA encoding name that is auto-detected from
        /// the bytes specified, with the endian-ness of that encoding where appropriate.
        /// </summary>
        /// <param name="b4">The first four bytes of the input.</param>
        /// <returns>the encoding name, or null if no encoding could be detected</returns>
        protected internal virtual string GetEncodingName(byte[] b4)
        {

            // UTF-16, with BOM
            int b0 = b4[0] & 0xFF;
            int b1 = b4[1] & 0xFF;
            if (b0 == 0xFE && b1 == 0xFF) {
                // UTF-16, big-endian
                return "UTF-16BE";
            }
            if (b0 == 0xFF && b1 == 0xFE) {
                // UTF-16, little-endian
                return "UTF-16LE";
            }

            // UTF-8 with a BOM
            int b2 = b4[2] & 0xFF;
            if (b0 == 0xEF && b1 == 0xBB && b2 == 0xBF) {
                return "UTF-8";
            }

            // other encodings
            int b3 = b4[3] & 0xFF;
            if (b0 == 0x00 && b1 == 0x00 && b2 == 0x00 && b3 == 0x3C) {
                // UCS-4, big endian (1234)
                return "ISO-10646-UCS-4";
            }
            if (b0 == 0x3C && b1 == 0x00 && b2 == 0x00 && b3 == 0x00) {
                // UCS-4, little endian (4321)
                return "ISO-10646-UCS-4";
            }
            if (b0 == 0x00 && b1 == 0x00 && b2 == 0x3C && b3 == 0x00) {
                // UCS-4, unusual octet order (2143)
                return "ISO-10646-UCS-4";
            }
            if (b0 == 0x00 && b1 == 0x3C && b2 == 0x00 && b3 == 0x00) {
                // UCS-4, unusual octect order (3412)
                return "ISO-10646-UCS-4";
            }
            if (b0 == 0x00 && b1 == 0x3C && b2 == 0x00 && b3 == 0x3F) {
                // UTF-16, big-endian, no BOM
                // (or could turn out to be UCS-2...
                return "UTF-16BE";
            }
            if (b0 == 0x3C && b1 == 0x00 && b2 == 0x3F && b3 == 0x00) {
                // UTF-16, little-endian, no BOM
                // (or could turn out to be UCS-2...
                return "UTF-16LE";
            }
            if (b0 == 0x4C && b1 == 0x6F && b2 == 0xA7 && b3 == 0x94) {
                // EBCDIC
                // a la xerces1, return CP037 instead of EBCDIC here
                return "CP037";
            }

            // this signals us to use the value from the encoding attribute
            return null;
        }

        // getEncodingName(byte[]):Object[]
        /// <summary>
        /// Read the input stream as text, and pass the text on to the XIncludeHandler
        /// using calls to characters().  This will read all of the text it can from the
        /// resource.
        /// </summary>
        /// <exception cref="IOException"></exception>
        public virtual void Parse()
        {
            fReader = GetReader(fSource);
            fSource = null;
            int readSize = fReader.Read(fTempString.ch, 0, fTempString.ch.Length - 1);
            fHandler.fHasIncludeReportedContent = true;
            while (readSize > 0) { // PORT: .NET read returns 0 at end of input (Java: -1)
                for (int i = 0; i < readSize; ++i) {
                    char ch = fTempString.ch[i];
                    if (!IsValid(ch)) {
                        if (XMLChar.IsHighSurrogate(ch)) {
                            int ch2;
                            // retrieve next character
                            if (++i < readSize) {
                                ch2 = fTempString.ch[i];
                            }
                            // handle rare boundary case
                            else {
                                ch2 = fReader.Read();
                                if (ch2 != -1) {
                                    fTempString.ch[readSize++] = (char) ch2;
                                }
                            }
                            if (XMLChar.IsLowSurrogate(ch2)) {
                                // convert surrogates to a supplemental character
                                int sup = XMLChar.Supplemental(ch, (char)ch2);
                                if (!IsValid(sup)) {
                                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                               "InvalidCharInContent",
                                                               new object[] { JavaInteger.ToString(sup, 16) },
                                                               XMLErrorReporter.SEVERITY_FATAL_ERROR);
                                }
                            }
                            else {
                                fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                           "InvalidCharInContent",
                                                           new object[] { JavaInteger.ToString(ch2, 16) },
                                                           XMLErrorReporter.SEVERITY_FATAL_ERROR);
                            }
                        }
                        else {
                            fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                       "InvalidCharInContent",
                                                       new object[] { JavaInteger.ToString(ch, 16) },
                                                       XMLErrorReporter.SEVERITY_FATAL_ERROR);
                        }
                    }
                }
                if (fHandler != null && readSize > 0) {
                    fTempString.offset = 0;
                    fTempString.length = readSize;
                    fHandler.Characters(
                        fTempString,
                        fHandler.ModifyAugmentations(null, true));
                }
                readSize = fReader.Read(fTempString.ch, 0, fTempString.ch.Length - 1);
            }
        }

        /// <summary>Sets the input source on this text reader.</summary>
        /// <param name="source">The XMLInputSource to use.</param>
        public virtual void SetInputSource(XMLInputSource source)
        {
            fSource = source;
        }

        /// <summary>
        /// Closes the stream.  Call this after parse(), or when there is no longer any need
        /// for this object.
        /// </summary>
        /// <exception cref="IOException"></exception>
        public virtual void Close()
        {
            if (fReader != null) {
                fReader.Close();
                fReader = null;
            }
        }

        /// <summary>
        /// Returns true if the specified character is a valid XML character
        /// as per the rules of XML 1.0.
        /// </summary>
        /// <param name="ch">The character to check.</param>
        protected internal virtual bool IsValid(int ch)
        {
            return XMLChar.IsValid(ch);
        }

        /// <summary>
        /// Sets the buffer size property for the reader which decides the chunk sizes that are parsed
        /// by the reader at a time and passed to the handler
        /// </summary>
        /// <param name="bufferSize">The size of the buffer desired</param>
        protected internal virtual void SetBufferSize(int bufferSize)
        {
            if (fTempString.ch.Length != ++bufferSize) {
                fTempString.ch = new char[bufferSize];
            }
        }
    }
}
