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
// (org/apache/xml/serialize/IndentPrinter.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;

namespace LiquidTechnologies.Xml.Serialize
{
    /// <summary>
    /// Extends <see cref="Printer"/> and adds support for indentation and line
    /// wrapping.
    /// </summary>
    [Obsolete("This class was deprecated in Xerces 2.9.0. It is recommended that new applications use the DOM Level 3 LSSerializer or JAXP's Transformation API for XML (TrAX) for serializing XML. See the Xerces documentation for more information.")]
    public class IndentPrinter : Printer
    {
        /// <summary>
        /// Holds the currently accumulating text line. This buffer will constantly
        /// be reused by deleting its contents instead of reallocating it.
        /// </summary>
        private StringBuilder _line;

        /// <summary>
        /// Holds the currently accumulating text that follows <see cref="_line"/>.
        /// When the end of the part is identified by a call to <see cref="PrintSpace"/>
        /// or <see cref="BreakLine"/>, this part is added to the accumulated line.
        /// </summary>
        private StringBuilder _text;

        /// <summary>
        /// Counts how many white spaces come between the accumulated line and the
        /// current accumulated text. Multiple spaces at the end of the a line
        /// will not be printed.
        /// </summary>
        private int _spaces;

        /// <summary>
        /// Holds the indentation for the current line that is now accumulating in
        /// memory and will be sent for printing shortly.
        /// </summary>
        private int _thisIndent;

        /// <summary>
        /// Holds the indentation for the next line to be printed. After this line is
        /// printed, <see cref="_nextIndent"/> is assigned to <see cref="_thisIndent"/>.
        /// </summary>
        private int _nextIndent;

        public IndentPrinter(TextWriter writer, OutputFormat format) : base(writer, format)
        {

            // Initialize everything for a first/second run.
            _line = new StringBuilder( 80 );
            _text = new StringBuilder( 20 );
            _spaces = 0;
            _thisIndent = _nextIndent = 0;
        }

        /// <summary>
        /// Called by any of the DTD handlers to enter DTD mode.
        /// Once entered, all output will be accumulated in a string
        /// that can be printed as part of the document's DTD.
        /// This method may be called any number of time but will only
        /// have affect the first time it's called. To exist DTD state
        /// and get the accumulated DTD, call <see cref="LeaveDTD"/>.
        /// </summary>
        public override void EnterDTD()
        {
            // Can only enter DTD state once. Once we're out of DTD
            // state, can no longer re-enter it.
            if ( _dtdWriter == null ) {
                _line.Append( _text );
                _text = new StringBuilder( 20 );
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
        public override string LeaveDTD()
        {
            // Only works if we're going out of DTD mode.
            if ( _writer == _dtdWriter ) {
                _line.Append( _text );
                _text = new StringBuilder( 20 );
                FlushLine( false );
                _writer = _docWriter;
                return _dtdWriter.ToString();
            }
            return null;
        }

        /// <summary>
        /// Called to print additional text. Each time this method is called
        /// it accumulates more text. When a space is printed (<see cref="PrintSpace"/>) all the accumulated text becomes one part and is
        /// added to the accumulate line. When a line is long enough, it can
        /// be broken at its text boundary.
        /// </summary>
        /// <param name="text">the text to print</param>
        public override void PrintText(string text)
        {
            _text.Append( text );
        }

        public override void PrintText(StringBuilder text)
        {
            _text.Append( text.ToString() );
        }

        public override void PrintText(char ch)
        {
            _text.Append( ch );
        }

        public override void PrintText(char[] chars, int start, int length)
        {
            _text.Append( chars, start, length );
        }

        /// <summary>
        /// Called to print a single space between text parts that may be
        /// broken into separate lines. Must not be called to print a space
        /// when preserving spaces. The text accumulated so far with <see cref="PrintText"/> will be added to the accumulated line, and a space
        /// separator will be counted. If the line accumulated so far is
        /// long enough, it will be printed.
        /// </summary>
        public override void PrintSpace()
        {
            // The line consists of the text accumulated in _line,
            // followed by one or more spaces as counted by _spaces,
            // followed by more space accumulated in _text:
            // -  Text is printed and accumulated into _text.
            // -  A space is printed, so _text is added to _line and
            //    a space is counted.
            // -  More text is printed and accumulated into _text.
            // -  A space is printed, the previous spaces are added
            //    to _line, the _text is added to _line, and a new
            //    space is counted.

            // If text was accumulated with printText(), then the space
            // means we have to move that text into the line and
            // start accumulating new text with printText().
            if ( _text.Length > 0 ) {
                // If the text breaks a line bounary, wrap to the next line.
                // The printed line size consists of the indentation we're going
                // to use next, the accumulated line so far, some spaces and the
                // accumulated text so far.
                if ( _format.LineWidth > 0 &&
                     _thisIndent + _line.Length + _spaces + _text.Length > _format.LineWidth ) {
                    FlushLine( false );
                    try {
                        // Print line and new line, then zero the line contents.
                        _writer.Write( _format.LineSeparator );
                    } catch ( IOException except ) {
                        // We don't throw an exception, but hold it
                        // until the end of the document.
                        if ( _exception == null )
                            _exception = except;
                    }
                }

                // Add as many spaces as we accumulaed before.
                // At the end of this loop, _spaces is zero.
                while ( _spaces > 0 ) {
                    _line.Append( ' ' );
                    --_spaces;
                }
                _line.Append( _text );
                _text = new StringBuilder( 20 );
            }
            // Starting a new word: accumulate the text between the line
            // and this new word; not a new word: just add another space.
            ++_spaces;
        }

        /// <summary>
        /// Called to print a line consisting of the text accumulated so
        /// far. This is equivalent to calling <see cref="PrintSpace"/> but
        /// forcing the line to print and starting a new line (<see cref="PrintSpace"/> will only start a new line if the current line
        /// is long enough).
        /// </summary>
        public override void BreakLine()
        {
            BreakLine( false );
        }

        public override void BreakLine(bool preserveSpace)
        {
            // Equivalent to calling printSpace and forcing a flushLine.
            if ( _text.Length > 0 ) {
                while ( _spaces > 0 ) {
                    _line.Append( ' ' );
                    --_spaces;
                }
                _line.Append( _text );
                _text = new StringBuilder( 20 );
            }
            FlushLine( preserveSpace );
            try {
                // Print line and new line, then zero the line contents.
                _writer.Write( _format.LineSeparator );
            } catch ( IOException except ) {
                // We don't throw an exception, but hold it
                // until the end of the document.
                if ( _exception == null )
                    _exception = except;
            }
        }

        /// <summary>
        /// Flushes the line accumulated so far to the writer and get ready
        /// to accumulate the next line. This method is called by <see cref="PrintText"/> and <see cref="PrintSpace"/> when the accumulated line plus
        /// accumulated text are two long to fit on a given line. At the end of
        /// this method _line is empty and _spaces is zero.
        /// </summary>
        public override void FlushLine(bool preserveSpace)
        {
            int     indent;

            if ( _line.Length > 0 ) {
                try {

                    if ( _format.Indenting && ! preserveSpace ) {
                        // Make sure the indentation does not blow us away.
                        indent = _thisIndent;
                        if ( ( 2 * indent ) > _format.LineWidth && _format.LineWidth > 0 )
                            indent = _format.LineWidth / 2;
                        // Print the indentation as spaces and set the current
                        // indentation to the next expected indentation.
                        while ( indent > 0 ) {
                            _writer.Write( ' ' );
                            --indent;
                        }
                    }
                    _thisIndent = _nextIndent;

                    // There is no need to print the spaces at the end of the line,
                    // they are simply stripped and replaced with a single line
                    // separator.
                    _spaces = 0;
                    _writer.Write( _line.ToString() );

                    _line = new StringBuilder( 40 );
                } catch ( IOException except ) {
                    // We don't throw an exception, but hold it
                    // until the end of the document.
                    if ( _exception == null )
                        _exception = except;
                }
            }
        }

        /// <summary>
        /// Flush the output stream. Must be called when done printing
        /// the document, otherwise some text might be buffered.
        /// </summary>
        public override void Flush()
        {
            if ( _line.Length > 0 || _text.Length > 0 )
                BreakLine();
            try {
                _writer.Flush();
            } catch ( IOException except ) {
                // We don't throw an exception, but hold it
                // until the end of the document.
                if ( _exception == null )
                    _exception = except;
            }
        }

        /// <summary>Increment the indentation for the next line.</summary>
        public override void Indent()
        {
            _nextIndent += _format.Indent;
        }

        /// <summary>Decrement the indentation for the next line.</summary>
        public override void Unindent()
        {
            _nextIndent -= _format.Indent;
            if ( _nextIndent < 0 )
                _nextIndent = 0;
            // If there is no current line and we're de-identing then
            // this indentation level is actually the next level.
            if ( ( _line.Length + _spaces + _text.Length ) == 0 )
                _thisIndent = _nextIndent;
        }

        public override int NextIndent
        {
            get
            {
                return _nextIndent;
            }
            set
            {
                _nextIndent = value;
            }
        }

        public override void SetThisIndent(int indent)
        {
            _thisIndent = indent;
        }
    }
}
