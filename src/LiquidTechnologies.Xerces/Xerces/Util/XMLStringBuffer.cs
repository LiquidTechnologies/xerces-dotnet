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
// (org/apache/xerces/util/XMLStringBuffer.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// XMLString is a structure used to pass character arrays. However,
    /// XMLStringBuffer is a buffer in which characters can be appended
    /// and extends XMLString so that it can be passed to methods
    /// expecting an XMLString object. This is a safe operation because
    /// it is assumed that any callee will <strong>not</strong> modify
    /// the contents of the XMLString structure.
    ///
    /// The contents of the string are managed by the string buffer. As
    /// characters are appended, the string buffer will grow as needed.
    ///
    /// <strong>Note:</strong> Never set the <c>ch</c>,
    /// <c>offset</c>, and <c>length</c> fields directly.
    /// These fields are managed by the string buffer. In order to reset
    /// the buffer, call <c>clear()</c>.
    /// </summary>
    public class XMLStringBuffer : XMLString
    {
        //
        // Constants
        //
        /// <summary>Default buffer size (32).</summary>
        public const int DEFAULT_SIZE = 32;

        //
        // Constructors
        //
        public XMLStringBuffer() : this(DEFAULT_SIZE)
        {
        }

        // <init>()
        /// <param name="size"></param>
        public XMLStringBuffer(int size)
        {
            ch = new char[size];
        }

        // <init>(int)
        /// <summary>Constructs a string buffer from a char.</summary>
        public XMLStringBuffer(char c) : this(1)
        {

            Append(c);
        }

        // <init>(char)
        /// <summary>Constructs a string buffer from a String.</summary>
        public XMLStringBuffer(string s) : this(s.Length)
        {

            Append(s);
        }

        // <init>(String)
        /// <summary>Constructs a string buffer from the specified character array.</summary>
        public XMLStringBuffer(char[] ch, int offset, int length) : this(length)
        {

            Append(ch, offset, length);
        }

        // <init>(char[],int,int)
        /// <summary>Constructs a string buffer from the specified XMLString.</summary>
        public XMLStringBuffer(XMLString s) : this(s.length)
        {

            Append(s);
        }

        // <init>(XMLString)
        
        //
        // Public methods
        //
        /// <summary>Clears the string buffer.</summary>
        public override void Clear()
        {
            offset = 0;
            length = 0;
        }

        /// <summary>append</summary>
        /// <param name="c"></param>
        public virtual void Append(char c)
        {
            if (this.length + 1 > this.ch.Length) {
                int newLength = this.ch.Length * 2;
                if (newLength < this.ch.Length + DEFAULT_SIZE) {
                    newLength = this.ch.Length + DEFAULT_SIZE;
                }
                char[] newch = new char[newLength];
                Array.Copy(this.ch, 0, newch, 0, this.length);
                this.ch = newch;
            }
            this.ch[this.length] = c;
            this.length++;
        }

        // append(char)
        /// <summary>append</summary>
        /// <param name="s"></param>
        public virtual void Append(string s)
        {
            int length = s.Length;
            if (this.length + length > this.ch.Length) {
                int newLength = this.ch.Length * 2;
                if (newLength < this.length + length + DEFAULT_SIZE) {
                    newLength = this.ch.Length + length + DEFAULT_SIZE;
                }
                char[] newch = new char[newLength];
                Array.Copy(this.ch, 0, newch, 0, this.length);
                this.ch = newch;
            }
            s.GetChars(0, length, this.ch, this.length);
            this.length += length;
        }

        // append(String)
        /// <summary>append</summary>
        /// <param name="ch"></param>
        /// <param name="offset"></param>
        /// <param name="length"></param>
        public virtual void Append(char[] ch, int offset, int length)
        {
            if (this.length + length > this.ch.Length) {
                int newLength = this.ch.Length * 2;
                if (newLength < this.length + length + DEFAULT_SIZE) {
                    newLength = this.ch.Length + length + DEFAULT_SIZE;
                }
                char[] newch = new char[newLength];
                Array.Copy(this.ch, 0, newch, 0, this.length);
                this.ch = newch;
            }
            Array.Copy(ch, offset, this.ch, this.length, length);
            this.length += length;
        }

        // append(char[],int,int)
        /// <summary>append</summary>
        /// <param name="s"></param>
        public virtual void Append(XMLString s)
        {
            Append(s.ch, s.offset, s.length);
        }

        // append(XMLString)
    }
}
