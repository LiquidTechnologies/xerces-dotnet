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
// (org/apache/xerces/util/AttributesProxy.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// Wraps <see cref="XMLAttributes"/> and makes it look like
    /// <see cref="AttributeList"/> and <see cref="Attributes2"/>.
    /// </summary>
    public sealed class AttributesProxy : AttributeList, Attributes2
    {
        //
        // Data
        //
        /// <summary>XML attributes.</summary>
        private XMLAttributes fAttributes;

        //
        // Constructors
        //
        public AttributesProxy(XMLAttributes attributes)
        {
            fAttributes = attributes;
        }

        // setAttributes(XMLAttributes)
        public XMLAttributes Attributes
        {
            get
            {
                return fAttributes;
            }
            // <summary>Sets the XML attributes to be wrapped.</summary>
            set
            {
                fAttributes = value;
            }
        }

        /*
        * Attributes methods
        */
        public int Length
        {
            get
            {
                return fAttributes.Length;
            }
        }

        public string GetQName(int index)
        {
            return fAttributes.GetQName(index);
        }

        public string GetURI(int index)
        {
            // This hides the fact that internally we use null instead of empty string
            // SAX requires the URI to be a string or an empty string
            string uri = fAttributes.GetURI(index);
            return uri != null ? uri : XMLSymbols.EMPTY_STRING;
        }

        public string GetLocalName(int index)
        {
            return fAttributes.GetLocalName(index);
        }

        public string GetType(int i)
        {
            return fAttributes.GetType(i);
        }

        public string GetType(string name)
        {
            return fAttributes.GetType(name);
        }

        public string GetType(string uri, string localName)
        {
            return uri.Equals(XMLSymbols.EMPTY_STRING, StringComparison.Ordinal) ?
                    fAttributes.GetType(null, localName) :
                        fAttributes.GetType(uri, localName);
        }

        public string GetValue(int i)
        {
            return fAttributes.GetValue(i);
        }

        public string GetValue(string name)
        {
            return fAttributes.GetValue(name);
        }

        public string GetValue(string uri, string localName)
        {
            return uri.Equals(XMLSymbols.EMPTY_STRING, StringComparison.Ordinal) ?
                    fAttributes.GetValue(null, localName) :
                        fAttributes.GetValue(uri, localName);
        }

        public int GetIndex(string qName)
        {
            return fAttributes.GetIndex(qName);
        }

        public int GetIndex(string uri, string localPart)
        {
            return uri.Equals(XMLSymbols.EMPTY_STRING, StringComparison.Ordinal) ?
                    fAttributes.GetIndex(null, localPart) :
                        fAttributes.GetIndex(uri, localPart);
        }

        /*
        * Attributes2 methods
        */
        public bool IsDeclared(int index)
        {
            if (index < 0 || index >= fAttributes.Length) {
                throw new IndexOutOfRangeException("Array index out of range: " + index);
            }
            return true.Equals(
                fAttributes.GetAugmentations(index).GetItem(
                Constants.ATTRIBUTE_DECLARED));
        }

        public bool IsDeclared(string qName)
        {
            int index = GetIndex(qName);
            if (index == -1) {
                throw new ArgumentException(qName);
            }
            return true.Equals(
                fAttributes.GetAugmentations(index).GetItem(
                Constants.ATTRIBUTE_DECLARED));
        }

        public bool IsDeclared(string uri, string localName)
        {
            int index = GetIndex(uri, localName);
            if (index == -1) {
                throw new ArgumentException(localName);
            }
            return true.Equals(
                fAttributes.GetAugmentations(index).GetItem(
                Constants.ATTRIBUTE_DECLARED));
        }

        public bool IsSpecified(int index)
        {
            if (index < 0 || index >= fAttributes.Length) {
                throw new IndexOutOfRangeException("Array index out of range: " + index);
            }
            return fAttributes.IsSpecified(index);
        }

        public bool IsSpecified(string qName)
        {
            int index = GetIndex(qName);
            if (index == -1) {
                throw new ArgumentException(qName);
            }
            return fAttributes.IsSpecified(index);
        }

        public bool IsSpecified(string uri, string localName)
        {
            int index = GetIndex(uri, localName);
            if (index == -1) {
                throw new ArgumentException(localName);
            }
            return fAttributes.IsSpecified(index);
        }

        /*
        * AttributeList methods
        */
        public string GetName(int i)
        {
            return fAttributes.GetQName(i);
        }
    }
}
