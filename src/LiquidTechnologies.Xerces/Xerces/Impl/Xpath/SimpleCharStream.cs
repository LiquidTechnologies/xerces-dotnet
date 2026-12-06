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
// (org/apache/xerces/impl/xpath/SimpleCharStream.java, commit 12a1d295).

using System;
using System.IO;

namespace LiquidTechnologies.Xerces.Impl.Xpath
{
    /// <summary>
    /// An implementation of interface CharStream, where the stream is assumed to
    /// contain only ASCII characters (without unicode processing).
    ///
    /// (Parser generated using JavaCC)
    /// </summary>
    public class SimpleCharStream
    {
        /// <summary>Whether parser is static.</summary>
        public static readonly bool staticFlag = false;

        internal int bufsize;

        internal int available;

        internal int tokenBegin;

        /// <summary>Position in buffer.</summary>
        public int bufpos = -1;

        protected internal int[] bufline;

        protected internal int[] bufcolumn;

        protected internal int column = 0;

        protected internal int line = 1;

        protected internal bool prevCharIsCR = false;

        protected internal bool prevCharIsLF = false;

        protected internal TextReader inputStream;

        protected internal char[] buffer;

        protected internal int maxNextCharInd = 0;

        protected internal int inBuf = 0;

        protected internal int tabSize = 8;

        protected internal virtual void SetTabSize(int i)
        {
            tabSize = i;
        }

        protected internal virtual int GetTabSize(int i)
        {
            return tabSize;
        }

        protected internal virtual void ExpandBuff(bool wrapAround)
        {
            char[] newbuffer = new char[bufsize + 2048];
            int[] newbufline= new int[bufsize + 2048];
            int[] newbufcolumn= new int[bufsize + 2048];

            try {
                if (wrapAround) {
                    Array.Copy(buffer, tokenBegin, newbuffer, 0, bufsize
                            - tokenBegin);
                    Array.Copy(buffer, 0, newbuffer, bufsize - tokenBegin,
                            bufpos);
                    buffer = newbuffer;

                    Array.Copy(bufline, tokenBegin, newbufline, 0, bufsize
                            - tokenBegin);
                    Array.Copy(bufline, 0, newbufline, bufsize - tokenBegin,
                            bufpos);
                    bufline = newbufline;

                    Array.Copy(bufcolumn, tokenBegin, newbufcolumn, 0,
                            bufsize - tokenBegin);
                    Array.Copy(bufcolumn, 0, newbufcolumn, bufsize
                            - tokenBegin, bufpos);
                    bufcolumn = newbufcolumn;

                    maxNextCharInd = (bufpos += (bufsize - tokenBegin));
                } else {
                    Array.Copy(buffer, tokenBegin, newbuffer, 0, bufsize
                            - tokenBegin);
                    buffer = newbuffer;

                    Array.Copy(bufline, tokenBegin, newbufline, 0, bufsize
                            - tokenBegin);
                    bufline = newbufline;

                    Array.Copy(bufcolumn, tokenBegin, newbufcolumn, 0,
                            bufsize - tokenBegin);
                    bufcolumn = newbufcolumn;

                    maxNextCharInd = (bufpos -= tokenBegin);
                }
            } catch (Exception t) {
                throw new Exception(t.Message);
            }

            bufsize += 2048;
            available = bufsize;
            tokenBegin = 0;
        }

        protected internal virtual void FillBuff()
        {
            if (maxNextCharInd == available) {
                if (available == bufsize) {
                    if (tokenBegin > 2048) {
                        bufpos = maxNextCharInd = 0;
                        available = tokenBegin;
                    } else if (tokenBegin < 0)
                        bufpos = maxNextCharInd = 0;
                    else
                        ExpandBuff(false);
                } else if (available > tokenBegin)
                    available = bufsize;
                else if ((tokenBegin - available) < 2048)
                    ExpandBuff(true);
                else
                    available = tokenBegin;
            }

            int i;
            try {
                if ((i = inputStream.Read(buffer, maxNextCharInd, available
                        - maxNextCharInd)) == -1) {
                    inputStream.Close();
                    throw new IOException();
                } else
                    maxNextCharInd += i;
                return;
            } catch (IOException) {
                --bufpos;
                Backup(0);
                if (tokenBegin == -1)
                    tokenBegin = bufpos;
                throw;
            }
        }

        /// <summary>Start.</summary>
        public virtual char BeginToken()
        {
            tokenBegin = -1;
            char c = ReadChar();
            tokenBegin = bufpos;

            return c;
        }

        protected internal virtual void UpdateLineColumn(char c)
        {
            column++;

            if (prevCharIsLF) {
                prevCharIsLF = false;
                line += (column = 1);
            } else if (prevCharIsCR) {
                prevCharIsCR = false;
                if (c == '\n') {
                    prevCharIsLF = true;
                } else
                    line += (column = 1);
            }

            switch (c) {
            case '\r':
                prevCharIsCR = true;
                break;
            case '\n':
                prevCharIsLF = true;
                break;
            case '\t':
                column--;
                column += (tabSize - (column % tabSize));
                break;
            default:
                break;
            }

            bufline[bufpos] = line;
            bufcolumn[bufpos] = column;
        }

        /// <summary>Read a character.</summary>
        public virtual char ReadChar()
        {
            if (inBuf > 0) {
                --inBuf;

                if (++bufpos == bufsize)
                    bufpos = 0;

                return buffer[bufpos];
            }

            if (++bufpos >= maxNextCharInd)
                FillBuff();

            char c = buffer[bufpos];

            UpdateLineColumn(c);
            return c;
        }

        /// <seealso cref="EndColumn"/>
        [Obsolete("Deprecated.")]
        public virtual int Column
        {
            get
            {
                return bufcolumn[bufpos];
            }
        }

        /// <seealso cref="EndLine"/>
        [Obsolete("Deprecated.")]
        public virtual int Line
        {
            get
            {
                return bufline[bufpos];
            }
        }

        /// <summary>Get token end column number.</summary>
        public virtual int EndColumn
        {
            get
            {
                return bufcolumn[bufpos];
            }
        }

        /// <summary>Get token end line number.</summary>
        public virtual int EndLine
        {
            get
            {
                return bufline[bufpos];
            }
        }

        /// <summary>Get token beginning column number.</summary>
        public virtual int BeginColumn
        {
            get
            {
                return bufcolumn[tokenBegin];
            }
        }

        /// <summary>Get token beginning line number.</summary>
        public virtual int BeginLine
        {
            get
            {
                return bufline[tokenBegin];
            }
        }

        /// <summary>Backup a number of characters.</summary>
        public virtual void Backup(int amount)
        {

            inBuf += amount;
            if ((bufpos -= amount) < 0)
                bufpos += bufsize;
        }

        /// <summary>Constructor.</summary>
        public SimpleCharStream(TextReader dstream, int startline, int startcolumn, int buffersize)
        {
            inputStream = dstream;
            line = startline;
            column = startcolumn - 1;

            available = bufsize = buffersize;
            buffer = new char[buffersize];
            bufline = new int[buffersize];
            bufcolumn = new int[buffersize];
        }

        /// <summary>Constructor.</summary>
        public SimpleCharStream(TextReader dstream, int startline, int startcolumn) : this(dstream, startline, startcolumn, 4096)
        {
        }

        /// <summary>Constructor.</summary>
        public SimpleCharStream(TextReader dstream) : this(dstream, 1, 1, 4096)
        {
        }

        /// <summary>Reinitialise.</summary>
        public virtual void ReInit(TextReader dstream, int startline, int startcolumn, int buffersize)
        {
            inputStream = dstream;
            line = startline;
            column = startcolumn - 1;

            if (buffer == null || buffersize != buffer.Length) {
                available = bufsize = buffersize;
                buffer = new char[buffersize];
                bufline = new int[buffersize];
                bufcolumn = new int[buffersize];
            }
            prevCharIsLF = prevCharIsCR = false;
            tokenBegin = inBuf = maxNextCharInd = 0;
            bufpos = -1;
        }

        /// <summary>Reinitialise.</summary>
        public virtual void ReInit(TextReader dstream, int startline, int startcolumn)
        {
            ReInit(dstream, startline, startcolumn, 4096);
        }

        /// <summary>Reinitialise.</summary>
        public virtual void ReInit(TextReader dstream)
        {
            ReInit(dstream, 1, 1, 4096);
        }

        /// <summary>Constructor.</summary>
        public SimpleCharStream(Stream dstream, string encoding, int startline, int startcolumn, int buffersize) : this(encoding == null ? LiquidTechnologies.Xerces.Compat.JavaCharset.NewInputStreamReader(dstream, "UTF-8") /* PORT: Java default charset */
        : LiquidTechnologies.Xerces.Compat.JavaCharset.NewInputStreamReader(dstream, encoding), startline, startcolumn, buffersize)
        {
        }

        /// <summary>Constructor.</summary>
        public SimpleCharStream(Stream dstream, int startline, int startcolumn, int buffersize) : this(LiquidTechnologies.Xerces.Compat.JavaCharset.NewInputStreamReader(dstream, "UTF-8") /* PORT: Java default charset */, startline, startcolumn, buffersize)
        {
        }

        /// <summary>Constructor.</summary>
        public SimpleCharStream(Stream dstream, string encoding, int startline, int startcolumn) : this(dstream, encoding, startline, startcolumn, 4096)
        {
        }

        /// <summary>Constructor.</summary>
        public SimpleCharStream(Stream dstream, int startline, int startcolumn) : this(dstream, startline, startcolumn, 4096)
        {
        }

        /// <summary>Constructor.</summary>
        public SimpleCharStream(Stream dstream, string encoding) : this(dstream, encoding, 1, 1, 4096)
        {
        }

        /// <summary>Constructor.</summary>
        public SimpleCharStream(Stream dstream) : this(dstream, 1, 1, 4096)
        {
        }

        /// <summary>Reinitialise.</summary>
        public virtual void ReInit(Stream dstream, string encoding, int startline, int startcolumn, int buffersize)
        {
            ReInit(encoding == null ? LiquidTechnologies.Xerces.Compat.JavaCharset.NewInputStreamReader(dstream, "UTF-8") /* PORT: Java default charset */
            : LiquidTechnologies.Xerces.Compat.JavaCharset.NewInputStreamReader(dstream, encoding), startline,
            startcolumn, buffersize);
        }

        /// <summary>Reinitialise.</summary>
        public virtual void ReInit(Stream dstream, int startline, int startcolumn, int buffersize)
        {
            ReInit(LiquidTechnologies.Xerces.Compat.JavaCharset.NewInputStreamReader(dstream, "UTF-8") /* PORT: Java default charset */, startline, startcolumn,
                    buffersize);
        }

        /// <summary>Reinitialise.</summary>
        public virtual void ReInit(Stream dstream, string encoding)
        {
            ReInit(dstream, encoding, 1, 1, 4096);
        }

        /// <summary>Reinitialise.</summary>
        public virtual void ReInit(Stream dstream)
        {
            ReInit(dstream, 1, 1, 4096);
        }

        /// <summary>Reinitialise.</summary>
        public virtual void ReInit(Stream dstream, string encoding, int startline, int startcolumn)
        {
            ReInit(dstream, encoding, startline, startcolumn, 4096);
        }

        /// <summary>Reinitialise.</summary>
        public virtual void ReInit(Stream dstream, int startline, int startcolumn)
        {
            ReInit(dstream, startline, startcolumn, 4096);
        }

        /// <summary>Get token literal value.</summary>
        public virtual string GetImage()
        {
            if (bufpos >= tokenBegin)
                return new string(buffer, tokenBegin, bufpos - tokenBegin + 1);
            else
                return new string(buffer, tokenBegin, bufsize - tokenBegin)
            + new string(buffer, 0, bufpos + 1);
        }

        /// <summary>Get the suffix.</summary>
        public virtual char[] GetSuffix(int len)
        {
            char[] ret = new char[len];

            if ((bufpos + 1) >= len)
                Array.Copy(buffer, bufpos - len + 1, ret, 0, len);
            else {
                Array.Copy(buffer, bufsize - (len - bufpos - 1), ret, 0, len
                        - bufpos - 1);
                Array.Copy(buffer, 0, ret, len - bufpos - 1, bufpos + 1);
            }

            return ret;
        }

        /// <summary>Reset buffer when finished.</summary>
        public virtual void Done()
        {
            buffer = null;
            bufline = null;
            bufcolumn = null;
        }

        /// <summary>Method to adjust line and column numbers for the start of a token.</summary>
        public virtual void AdjustBeginLineColumn(int newLine, int newCol)
        {
            int start = tokenBegin;
            int len;

            if (bufpos >= tokenBegin) {
                len = bufpos - tokenBegin + inBuf + 1;
            } else {
                len = bufsize - tokenBegin + bufpos + 1 + inBuf;
            }

            int i = 0, j = 0, k = 0;
            int nextColDiff = 0, columnDiff = 0;

            while (i < len
                    && bufline[j = start % bufsize] == bufline[k = ++start
                                                               % bufsize]) {
                bufline[j] = newLine;
                nextColDiff = columnDiff + bufcolumn[k] - bufcolumn[j];
                bufcolumn[j] = newCol + columnDiff;
                columnDiff = nextColDiff;
                i++;
            }

            if (i < len) {
                bufline[j] = newLine++;
                bufcolumn[j] = newCol + columnDiff;

                while (i++ < len) {
                    if (bufline[j = start % bufsize] != bufline[++start % bufsize])
                        bufline[j] = newLine++;
                    else
                        bufline[j] = newLine;
                }
            }

            line = bufline[j];
            column = bufcolumn[j];
        }
    }
}
