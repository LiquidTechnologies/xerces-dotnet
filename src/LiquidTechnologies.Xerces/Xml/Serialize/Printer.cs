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


// Sep 14, 2000:
//  Fixed serializer to report IO exception directly, instead at
//  the end of document processing.
//  Reported by Patrick Higgins <phiggins@transzap.com>
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xml/serialize/Printer.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;

namespace LiquidTechnologies.Xml.Serialize
{
    /// <summary>
    /// The printer is responsible for sending text to the output stream
    /// or writer. This class performs direct writing for efficiency.
    /// <see cref="IndentPrinter"/> supports indentation and line wrapping by
    /// extending this class.
    /// </summary>
    [Obsolete("This class was deprecated in Xerces 2.9.0. It is recommended that new applications use the DOM Level 3 LSSerializer or JAXP's Transformation API for XML (TrAX) for serializing XML. See the Xerces documentation for more information.")]
    public class Printer
    {
        /// <summary>
        /// The output format associated with this serializer. This will never
        /// be a null reference. If no format was passed to the constructor,
        /// the default one for this document type will be used. The format
        /// object is never changed by the serializer.
        /// </summary>
        protected internal readonly OutputFormat _format;

        /// <summary>The writer to which the document is written.</summary>
        protected internal TextWriter _writer;

        /// <summary>
        /// The DTD writer. When we switch to DTD mode, all output is
        /// accumulated in this DTD writer. When we switch out of it,
        /// the output is obtained as a string. Must not be reset to
        /// null until we're done with the document.
        /// </summary>
        protected internal StringWriter _dtdWriter;

        /// <summary>
        /// Holds a reference to the document writer while we are
        /// in DTD mode.
        /// </summary>
        protected internal TextWriter _docWriter;

        /// <summary>
        /// Holds the exception thrown by the serializer.  Exceptions do not cause
        /// the serializer to quit, but are held and one is thrown at the end.
        /// </summary>
        protected internal IOException _exception;

        /// <summary>The size of the output buffer.</summary>
        private const int BufferSize = 4096;

        /// <summary>Output buffer.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private readonly char[] _buffer;

        /// <summary>Position within the output buffer.</summary>
        private int _pos = 0;

        /// <summary>Create a new Printer instance with the desired char stream and output format.</summary>
        /// <param name="writer">an output char stream that will be written to</param>
        /// <param name="format">the output format to use</param>
        public Printer(TextWriter writer, OutputFormat format)
        {
            _buffer = new char[ BufferSize ];
            _writer = writer;
            _format = format;
            _exception = null;
            _dtdWriter = null;
            _docWriter = null;
            _pos = 0;
        }

        /// <summary>
        /// If the serializer encountered an exception it is held until the serializer finishes.
        /// This allows the serializer to retrieve the exception after flushing, if one exists.
        /// </summary>
        /// <returns>an IOException or null</returns>
        public virtual IOException Exception
        {
            get
            {
                return _exception;
            }
        }

        /// <summary>
        /// Called by any of the DTD handlers to enter DTD mode.
        /// Once entered, all output will be accumulated in a string
        /// that can be printed as part of the document's DTD.
        /// This method may be called any number of time but will only
        /// have affect the first time it's called. To exist DTD state
        /// and get the accumulated DTD, call <see cref="LeaveDTD"/>.
        /// </summary>
        /// <exception cref="IOException">can be thrown by underlying call to <see cref="Printer.FlushLine"/></exception>
        public virtual void EnterDTD()
        {
            // Can only enter DTD state once. Once we're out of DTD
            // state, can no longer re-enter it.
            if ( _dtdWriter == null ) {
            FlushLine( false );

                _dtdWriter = new StringWriter();
                _docWriter = _writer;
                _writer = _dtdWriter;
            }
        }

        /// <summary>
        /// Called by the root element to leave DTD mode and if any
        /// DTD parts were printer, will return a string with their
        /// textual content.
        /// </summary>
        /// <returns>a string of DTD content or null</returns>
        /// <exception cref="IOException">can be thrown by underlying call to <see cref="Printer.FlushLine"/></exception>
        public virtual string LeaveDTD()
        {
            // Only works if we're going out of DTD mode.
            if ( _writer == _dtdWriter ) {
                FlushLine( false );

                _writer = _docWriter;
                return _dtdWriter.ToString();
            }
            return null;
        }

        /// <summary>
        /// Called to print additional text. Each time this method is called
        /// it accumulates more text. When a space is printed (<see cref="PrintSpace"/>)
        /// all the accumulated text becomes one part and is added to the
        /// accumulate line. When a line is long enough, it can be broken at
        /// its text boundary.
        /// </summary>
        /// <param name="text">the value to write to the buffer</param>
        /// <exception cref="IOException">can be thrown by underlying call to <see cref="TextWriter.Write"/></exception>
        public virtual void PrintText(string text)
        {
            try {
                int length = text.Length;
                for ( int i = 0 ; i < length ; ++i ) {
                    if ( _pos == BufferSize ) {
                        _writer.Write( _buffer );
                        _pos = 0;
                    }
                    _buffer[ _pos ] = text[i];
                    ++_pos;
                }
            } catch ( IOException except ) {
                // We don't throw an exception, but hold it
                // until the end of the document.
                if ( _exception == null )
                    _exception = except;
                throw;
            }
        }

        /// <summary>Same as <see cref="PrintText"/> but this method takes a <see cref="StringBuilder"/>.</summary>
        /// <param name="text">the value to write to the buffer</param>
        /// <exception cref="IOException">can be thrown by underlying call to <see cref="TextWriter.Write"/></exception>
        public virtual void PrintText(StringBuilder text)
        {
            try {
                int length = text.Length;
                for ( int i = 0 ; i < length ; ++i ) {
                    if ( _pos == BufferSize ) {
                        _writer.Write( _buffer );
                        _pos = 0;
                    }
                    _buffer[ _pos ] = text[i];
                    ++_pos;
                }
            } catch ( IOException except ) {
                // We don't throw an exception, but hold it
                // until the end of the document.
                if ( _exception == null )
                    _exception = except;
                throw;
            }
        }

        public virtual void PrintText(char[] chars, int start, int length)
        {
            try {
                while ( length-- > 0 ) {
                    if ( _pos == BufferSize ) {
                        _writer.Write( _buffer );
                        _pos = 0;
                    }
                    _buffer[ _pos ] = chars[ start ];
                    ++start;
                    ++_pos;
                }
            } catch ( IOException except ) {
                // We don't throw an exception, but hold it
                // until the end of the document.
                if ( _exception == null )
                    _exception = except;
                throw;
            }
        }

        /// <summary>Writes the char value to the underlying Writer</summary>
        /// <param name="ch">character value</param>
        /// <exception cref="IOException">if an I/O error occurs</exception>
        public virtual void PrintText(char ch)
        {
            try {
                if ( _pos == BufferSize ) {
                    _writer.Write( _buffer );
                    _pos = 0;
                }
                _buffer[ _pos ] = ch;
                ++_pos;
            } catch ( IOException except ) {
                // We don't throw an exception, but hold it
                // until the end of the document.
                if ( _exception == null )
                    _exception = except;
                throw;
            }
        }

        public virtual void PrintSpace()
        {
            try {
                if ( _pos == BufferSize ) {
                    _writer.Write( _buffer );
                    _pos = 0;
                }
                _buffer[ _pos ] = ' ';
                ++_pos;
            } catch ( IOException except ) {
                // We don't throw an exception, but hold it
                // until the end of the document.
                if ( _exception == null )
                    _exception = except;
                throw;
            }
        }

        public virtual void BreakLine()
        {
            try {
                if ( _pos == BufferSize ) {
                    _writer.Write( _buffer );
                    _pos = 0;
                }
                _buffer[ _pos ] = '\n';
                ++_pos;
            } catch ( IOException except ) {
                // We don't throw an exception, but hold it
                // until the end of the document.
                if ( _exception == null )
                    _exception = except;
                throw;
            }
        }

        public virtual void BreakLine(bool preserveSpace)
        {
            BreakLine();
        }

        public virtual void FlushLine(bool preserveSpace)
        {
            // Write anything left in the buffer into the writer.
            try {
                _writer.Write( _buffer, 0, _pos );
            } catch ( IOException except ) {
                // We don't throw an exception, but hold it
                // until the end of the document.
                if ( _exception == null )
                    _exception = except;
            }
            _pos = 0;
        }

        /// <summary>
        /// Flush the output stream. Must be called when done printing
        /// the document, otherwise some text might be buffered.
        /// </summary>
        /// <exception cref="IOException">if an I/O exception occurs while writing/flushing</exception>
        public virtual void Flush()
        {
            try {
                _writer.Write( _buffer, 0, _pos );
                _writer.Flush();
            } catch ( IOException except ) {
                // We don't throw an exception, but hold it
                // until the end of the document.
                if ( _exception == null )
                    _exception = except;
                throw;
            }
            _pos = 0;
        }

        public virtual void Indent()
        {
            // NOOP
        }

        public virtual void Unindent()
        {
            // NOOP
        }

        public virtual int NextIndent
        {
            get
            {
                return 0;
            }
            set
            {
            }
        }

        public virtual void SetThisIndent(int indent)
        {
        }
    }
}
