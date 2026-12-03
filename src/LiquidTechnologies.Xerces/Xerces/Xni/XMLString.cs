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
// (org/apache/xerces/xni/XMLString.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Xni
{
    /// <summary>
    /// This class is used as a structure to pass text contained in the underlying
    /// character buffer of the scanner. The offset and length fields allow the
    /// buffer to be re-used without creating new character arrays.
    ///
    /// <strong>Note:</strong> Methods that are passed an XMLString structure
    /// should consider the contents read-only and not make any modifications
    /// to the contents of the buffer. The method receiving this structure
    /// should also not modify the offset and length if this structure (or
    /// the values of this structure) are passed to another method.
    ///
    /// <strong>Note:</strong> Methods that are passed an XMLString structure
    /// are required to copy the information out of the buffer if it is to be
    /// saved for use beyond the scope of the method. The contents of the
    /// structure are volatile and the contents of the character buffer cannot
    /// be assured once the method that is passed this structure returns.
    /// Therefore, methods passed this structure should not save any reference
    /// to the structure or the character array contained in the structure.
    /// </summary>
    public class XMLString
    {
        //
        // Data
        //
        /// <summary>The character array.</summary>
        public char[] ch;

        /// <summary>The offset into the character array.</summary>
        public int offset;

        /// <summary>The length of characters from the offset.</summary>
        public int length;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public XMLString()
        {
        }

        // <init>()
        /// <summary>
        /// Constructs an XMLString structure preset with the specified
        /// values.
        /// </summary>
        /// <param name="ch">The character array.</param>
        /// <param name="offset">The offset into the character array.</param>
        /// <param name="length">The length of characters from the offset.</param>
        public XMLString(char[] ch, int offset, int length)
        {
            SetValues(ch, offset, length);
        }

        // <init>(char[],int,int)
        /// <summary>
        /// Constructs an XMLString structure with copies of the values in
        /// the given structure.
        ///
        /// <strong>Note:</strong> This does not copy the character array;
        /// only the reference to the array is copied.
        /// </summary>
        /// <param name="string">The XMLString to copy.</param>
        public XMLString(XMLString @string)
        {
            SetValues(@string);
        }

        // <init>(XMLString)
        
        //
        // Public methods
        //
        /// <summary>
        /// Initializes the contents of the XMLString structure with the
        /// specified values.
        /// </summary>
        /// <param name="ch">The character array.</param>
        /// <param name="offset">The offset into the character array.</param>
        /// <param name="length">The length of characters from the offset.</param>
        public virtual void SetValues(char[] ch, int offset, int length)
        {
            this.ch = ch;
            this.offset = offset;
            this.length = length;
        }

        // setValues(char[],int,int)
        /// <summary>
        /// Initializes the contents of the XMLString structure with copies
        /// of the given string structure.
        ///
        /// <strong>Note:</strong> This does not copy the character array;
        /// only the reference to the array is copied.
        /// </summary>
        /// <param name="s">an XML string structure to copy</param>
        public virtual void SetValues(XMLString s)
        {
            SetValues(s.ch, s.offset, s.length);
        }

        // setValues(XMLString)
        /// <summary>Resets all the values to their defaults.</summary>
        public virtual void Clear()
        {
            this.ch = null;
            this.offset = 0;
            this.length = -1;
        }

        // clear()
        /// <summary>
        /// Returns true if the contents of this XMLString structure and
        /// the specified array are equal.
        /// </summary>
        /// <param name="ch">The character array.</param>
        /// <param name="offset">The offset into the character array.</param>
        /// <param name="length">The length of characters from the offset.</param>
        public virtual bool Equals(char[] ch, int offset, int length)
        {
            if (ch == null) {
                return false;
            }
            if (this.length != length) {
                return false;
            }

            for (int i=0; i<length; i++) {
                if (this.ch[this.offset+i] != ch[offset+i] ) {
                    return false;
                }
            }
            return true;
        }

        // equals(char[],int,int):boolean
        /// <summary>
        /// Returns true if the contents of this XMLString structure and
        /// the specified string are equal.
        /// </summary>
        /// <param name="s">the Java string to compare</param>
        /// <returns>true if the contents of this XMLString match the string</returns>
        public virtual bool Equals(string s)
        {
            if (s == null) {
                return false;
            }
            if ( length != s.Length ) {
                return false;
            }

            // is this faster than call s.toCharArray first and compare the
            // two arrays directly, which will possibly involve creating a
            // new char array object.
            for (int i=0; i<length; i++) {
                if (ch[offset+i] != s[i]) {
                    return false;
                }
            }

            return true;
        }

        // equals(String):boolean
        
        //
        // Object methods
        //
        /// <summary>
        /// Returns a string representation of this object.
        /// A new String will be returned based on the chars available from the current offset up to the current length.
        /// </summary>
        /// <returns>the text contained from the current offset up to the current length</returns>
        public override string ToString()
        {
            return length > 0 ? new string(ch, offset, length) : "";
        }

        // toString():String
    }
}
