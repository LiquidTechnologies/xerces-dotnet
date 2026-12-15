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
// (org/apache/xerces/impl/xs/opti/TextImpl.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs.Opti
{
    public class TextImpl : DefaultText
    {
        // Data
        internal string fData = null;

        internal SchemaDOM fSchemaDOM = null;

        internal int fRow;

        internal int fCol;

        public TextImpl(StringBuilder str, SchemaDOM sDOM, int row, int col)
        {
            fData = str.ToString();
            fSchemaDOM = sDOM;
            fRow = row;
            fCol = col;
            rawname = prefix = localpart = uri = null;
            nodeType = NodeConstants.TEXT_NODE;
        }

        //
        // org.w3c.dom.Node methods
        //
        public override string NodeName
        {
            get
            {
                return "#text";
            }
        }

        public override Node ParentNode
        {
            get
            {
                return fSchemaDOM.relations[fRow][0];
            }
        }

        public override Node PreviousSibling
        {
            get
            {
                if (fCol == 1) {
                    return null;
                }
                return fSchemaDOM.relations[fRow][fCol-1];
            }
        }

        public override Node NextSibling
        {
            get
            {
                if (fCol == fSchemaDOM.relations[fRow].Length-1) {
                    return null;
                }
                return fSchemaDOM.relations[fRow][fCol+1];
            }
        }

        // CharacterData methods
        /// <summary>
        /// The character data of the node that implements this interface. The DOM
        /// implementation may not put arbitrary limits on the amount of data
        /// that may be stored in a <c>CharacterData</c> node. However,
        /// implementation limits may mean that the entirety of a node's data may
        /// not fit into a single <c>DOMString</c>. In such cases, the user
        /// may call <c>substringData</c> to retrieve the data in
        /// appropriately sized pieces.
        /// </summary>
        /// <exception cref="DOMException">NO_MODIFICATION_ALLOWED_ERR: Raised when the node is readonly.</exception>
        /// <exception cref="DOMException">
        /// DOMSTRING_SIZE_ERR: Raised when it would return more characters than
        ///   fit in a <c>DOMString</c> variable on the implementation
        ///   platform.
        /// </exception>
        public override string Data
        {
            get
            {
                return fData;
            }
        }

        /// <summary>
        /// The number of 16-bit units that are available through <c>data</c>
        /// and the <c>substringData</c> method below. This may have the
        /// value zero, i.e., <c>CharacterData</c> nodes may be empty.
        /// </summary>
        public override int Length
        {
            get
            {
                if(fData == null) return 0;
                return fData.Length;
            }
        }

        /// <summary>Extracts a range of data from the node.</summary>
        /// <param name="offset">Start offset of substring to extract.</param>
        /// <param name="count">The number of 16-bit units to extract.</param>
        /// <returns>
        /// The specified substring. If the sum of <c>offset</c> and
        ///   <c>count</c> exceeds the <c>length</c>, then all 16-bit
        ///   units to the end of the data are returned.
        /// </returns>
        /// <exception cref="DOMException">
        /// INDEX_SIZE_ERR: Raised if the specified <c>offset</c> is
        ///   negative or greater than the number of 16-bit units in
        ///   <c>data</c>, or if the specified <c>count</c> is
        ///   negative.
        ///   <br>DOMSTRING_SIZE_ERR: Raised if the specified range of text does
        ///   not fit into a <c>DOMString</c>.
        /// </exception>
        public override string SubstringData(int offset, int count)
        {
            if(fData == null) return null;
            if(count < 0 || offset < 0 || offset > fData.Length)
                throw new DOMException(DOMException.INDEX_SIZE_ERR, "parameter error");
            if(offset+count >= fData.Length)
                return fData.Substring(offset);
            return fData.Substring(offset, (offset+count) - offset);
        }
    }
}
