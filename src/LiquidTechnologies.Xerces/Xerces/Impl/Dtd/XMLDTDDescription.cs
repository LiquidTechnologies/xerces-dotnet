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
// (org/apache/xerces/impl/dtd/XMLDTDDescription.java, commit d1046958).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;
using static LiquidTechnologies.Xerces.Xni.Grammars.XMLGrammarDescriptionConstants;

namespace LiquidTechnologies.Xerces.Impl.Dtd
{
    /// <summary>All information specific to DTD grammars.</summary>
    public class XMLDTDDescription : XMLResourceIdentifierImpl, LiquidTechnologies.Xerces.Xni.Grammars.XMLDTDDescription
    {
        // Data
        
        // pieces of information needed to make this usable as a Grammar key
        // if we know the root of this grammar, here's its name:
        protected internal string fRootName = null;

        // if we don't know the root name, this stores all elements that
        // could serve; fPossibleRoots and fRootName cannot both be non-null
        protected internal ArrayList fPossibleRoots = null;

        // Constructors:
        public XMLDTDDescription(XMLResourceIdentifier id, string rootName)
        {
            this.SetValues(id.PublicId, id.LiteralSystemId,
                    id.BaseSystemId, id.ExpandedSystemId);
            this.fRootName = rootName;
            this.fPossibleRoots = null;
        }

        // init(XMLResourceIdentifier, String)
        public XMLDTDDescription(string publicId, string literalId, string baseId, string expandedId, string rootName)
        {
            this.SetValues(publicId, literalId, baseId, expandedId);
            this.fRootName = rootName;
            this.fPossibleRoots = null;
        }

        // init(String, String, String, String, String)
        public XMLDTDDescription(XMLInputSource source)
        {
            this.SetValues(source.PublicId, null,
                    source.BaseSystemId, source.SystemId);
            this.fRootName = null;
            this.fPossibleRoots = null;
        }

        // init(XMLInputSource)
        
        // XMLGrammarDescription methods
        public virtual string GrammarType
        {
            get
            {
                return XMLGrammarDescriptionConstants.XML_DTD;
            }
        }

        // getGrammarType():  String
        /// <returns>the root name of this DTD or null if root name is unknown</returns>
        public virtual string RootName
        {
            get
            {
                return fRootName;
            }
            // <summary>Set the root name *</summary>
            set
            {
                fRootName = value;
                fPossibleRoots = null;
            }
        }

        /// <summary>Set possible roots.</summary>
        /// <param name="possibleRoots">an ArrayList of string values</param>
        public virtual void SetPossibleRoots(ArrayList possibleRoots)
        {
            fPossibleRoots = possibleRoots;
        }

        // PORT: Java also has setPossibleRoots(Vector), which copies the list; Vector and List both
        // map to ArrayList, so only the List overload exists.

        /// <summary>
        /// Compares this grammar with the given grammar. Currently, we compare
        /// as follows:
        /// - if grammar type not equal return false immediately
        /// - try and find a common root name:
        ///    - if both have roots, use them
        ///    - else if one has a root, examine other's possible root's for a match;
        ///    - else try all combinations
        ///  - test fExpandedSystemId and fPublicId as above
        /// </summary>
        /// <param name="desc">The description of the grammar to be compared with</param>
        /// <returns>True if they are equal, else false</returns>
        public override bool Equals(object desc)
        {
            if (!(desc is XMLGrammarDescription)) return false;
            if (!GrammarType.Equals(((XMLGrammarDescription)desc).GrammarType, StringComparison.Ordinal)) {
                return false;
            }
            // assume it's a DTDDescription
            XMLDTDDescription dtdDesc = (XMLDTDDescription)desc;
            if (fRootName != null) {
                if ((dtdDesc.fRootName) != null && !dtdDesc.fRootName.Equals(fRootName, StringComparison.Ordinal)) {
                    return false;
                }
                else if (dtdDesc.fPossibleRoots != null && !dtdDesc.fPossibleRoots.Contains(fRootName)) {
                    return false;
                }
            }
            else if (fPossibleRoots != null) {
                if (dtdDesc.fRootName != null) {
                    if (!fPossibleRoots.Contains(dtdDesc.fRootName)) {
                        return false;
                    }
                }
                else if (dtdDesc.fPossibleRoots == null) {
                    return false;
                }
                else {
                    bool found = false;
                    int size = fPossibleRoots.Count;
                    for (int i = 0; i < size; ++i) {
                        string root = (string) fPossibleRoots[i];
                        found = dtdDesc.fPossibleRoots.Contains(root);
                        if (found) break;
                    }
                    if (!found) return false;
                }
            }
            // if we got this far we've got a root match... try other two fields,
            // since so many different DTD's have roots in common:
            if (fExpandedSystemId != null) {
                if (!fExpandedSystemId.Equals(dtdDesc.fExpandedSystemId, StringComparison.Ordinal)) {
                    return false;
                }
            }
            else if (dtdDesc.fExpandedSystemId != null) {
                return false;
            }
            if (fPublicId != null) {
                if (!fPublicId.Equals(dtdDesc.fPublicId, StringComparison.Ordinal)) {
                    return false;
                }
            }
            else if (dtdDesc.fPublicId != null) {
                return false;
            }
            return true;
        }

        /// <summary>
        /// Returns the hash code of this grammar
        /// Because our .equals method is so complex, we just return a very
        /// simple hash that might avoid calls to the equals method a bit...
        /// </summary>
        /// <returns>The hash code</returns>
        public override int GetHashCode()
        {
            if (fExpandedSystemId != null) {
                return fExpandedSystemId.JavaHashCode();
            }
            if (fPublicId != null) {
                return fPublicId.JavaHashCode();
            }
            // give up; hope .equals can handle it:
            return 0;
        }
    }
}
