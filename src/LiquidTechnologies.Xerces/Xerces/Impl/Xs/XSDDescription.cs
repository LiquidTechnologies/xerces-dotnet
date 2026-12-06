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
// (org/apache/xerces/impl/xs/XSDDescription.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using static LiquidTechnologies.Xerces.Xni.Grammars.XMLGrammarDescriptionConstants;
using static LiquidTechnologies.Xerces.Xni.Grammars.XMLSchemaDescriptionConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>All information specific to XML Schema grammars.</summary>
    public class XSDDescription : XMLResourceIdentifierImpl, XMLSchemaDescription
    {
        // used to indicate what triggered the call
        /// <summary>Indicate that this description was just initialized.</summary>
        public const short CONTEXT_INITIALIZE = -1;

        /// <summary>
        /// Indicate that the current schema document is included by another
        /// schema document.
        /// </summary>
        public const short CONTEXT_INCLUDE = 0;

        /// <summary>
        /// Indicate that the current schema document is redefined by another
        /// schema document.
        /// </summary>
        public const short CONTEXT_REDEFINE = 1;

        /// <summary>
        /// Indicate that the current schema document is imported by another
        /// schema document.
        /// </summary>
        public const short CONTEXT_IMPORT = 2;

        /// <summary>Indicate that the current schema document is being preparsed.</summary>
        public const short CONTEXT_PREPARSE = 3;

        /// <summary>
        /// Indicate that the parse of the current schema document is triggered
        /// by xsi:schemaLocation/noNamespaceSchemaLocation attribute(s) in the
        /// instance document. This value is only used if we don't defer the loading
        /// of schema documents.
        /// </summary>
        public const short CONTEXT_INSTANCE = 4;

        /// <summary>
        /// Indicate that the parse of the current schema document is triggered by
        /// the occurrence of an element whose namespace is the target namespace
        /// of this schema document. This value is only used if we do defer the
        /// loading of schema documents until a component from that namespace is
        /// referenced from the instance.
        /// </summary>
        public const short CONTEXT_ELEMENT = 5;

        /// <summary>
        /// Indicate that the parse of the current schema document is triggered by
        /// the occurrence of an attribute whose namespace is the target namespace
        /// of this schema document. This value is only used if we do defer the
        /// loading of schema documents until a component from that namespace is
        /// referenced from the instance.
        /// </summary>
        public const short CONTEXT_ATTRIBUTE = 6;

        /// <summary>
        /// Indicate that the parse of the current schema document is triggered by
        /// the occurrence of an "xsi:type" attribute, whose value (a QName) has
        /// the target namespace of this schema document as its namespace.
        /// This value is only used if we do defer the loading of schema documents
        /// until a component from that namespace is referenced from the instance.
        /// </summary>
        public const short CONTEXT_XSITYPE = 7;

        /// <summary>
        /// Indicate that the current schema document is being <override>n by another
        /// schema document.
        /// </summary>
        public const short CONTEXT_OVERRIDE = 8;

        // REVISIT: write description of these fields
        protected internal short fContextType;

        protected internal string[] fLocationHints;

        protected internal QName fTriggeringComponent;

        protected internal QName fEnclosedElementName;

        protected internal XMLAttributes fAttributes;

        /// <summary>the type of the grammar (e.g., DTD or XSD);</summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.Grammars.Grammar"/>
        public virtual string GrammarType
        {
            get
            {
                return XMLGrammarDescriptionConstants.XML_SCHEMA;
            }
        }

        /// <summary>
        /// Get the context. The returned value is one of the pre-defined
        /// CONTEXT_xxx constants.
        /// </summary>
        /// <returns>the value indicating the context</returns>
        public virtual short ContextType
        {
            get
            {
                return fContextType ;
            }
            set
            {
                fContextType = value ;
            }
        }

        /// <summary>
        /// If the context is "include" or "redefine", then return the target
        /// namespace of the enclosing schema document; otherwise, the expected
        /// target namespace of this document.
        /// </summary>
        /// <returns>the expected/enclosing target namespace</returns>
        public virtual string TargetNamespace
        {
            get
            {
                return fNamespace;
            }
            set
            {
                fNamespace = value ;
            }
        }

        /// <summary>
        /// For import and references from the instance document, it's possible to
        /// have multiple hints for one namespace. So this method returns an array,
        /// which contains all location hints.
        /// </summary>
        /// <returns>
        /// an array of all location hints associated to the expected
        ///          target namespace
        /// </returns>
        public virtual string[] LocationHints
        {
            get
            {
                return fLocationHints ;
            }
            set
            {
                int length = value.Length ;
                fLocationHints  = new string[length];
                Array.Copy(value, 0, fLocationHints, 0, length);
                //fLocationHints = locationHints ;
            }
        }

        /// <summary>
        /// If a call is triggered by an element/attribute/xsi:type in the instance,
        /// this call returns the name of such triggering component: the name of
        /// the element/attribute, or the value of the xsi:type.
        /// </summary>
        /// <returns>the name of the triggering component</returns>
        public virtual QName TriggeringComponent
        {
            get
            {
                return fTriggeringComponent ;
            }
            set
            {
                fTriggeringComponent = value ;
            }
        }

        /// <summary>
        /// If a call is triggered by an attribute or xsi:type, then this mehtod
        /// returns the enclosing element of such element.
        /// </summary>
        /// <returns>the name of the enclosing element</returns>
        public virtual QName EnclosingElementName
        {
            get
            {
                return fEnclosedElementName ;
            }
            set
            {
                fEnclosedElementName = value ;
            }
        }

        /// <summary>
        /// If a call is triggered by an element/attribute/xsi:type in the instance,
        /// this call returns all attribute of such element (or enclosing element).
        /// </summary>
        /// <returns>all attributes of the tiggering/enclosing element</returns>
        public virtual XMLAttributes Attributes
        {
            get
            {
                return fAttributes;
            }
            set
            {
                fAttributes = value ;
            }
        }

        public virtual bool FromInstance()
        {
            return fContextType == CONTEXT_ATTRIBUTE ||
                   fContextType == CONTEXT_ELEMENT ||
                   fContextType == CONTEXT_INSTANCE ||
                   fContextType == CONTEXT_XSITYPE;
        }

        /// <summary>
        /// Compares this grammar with the given grammar. Currently, we compare
        /// the target namespaces.
        /// </summary>
        /// <param name="descObj">The description of the grammar to be compared with</param>
        /// <returns>True if they are equal, else false</returns>
        public override bool Equals(object descObj)
        {
            if(!(descObj is XMLSchemaDescription)) return false;
            XMLSchemaDescription desc = (XMLSchemaDescription)descObj;
            if (fNamespace != null)
                return fNamespace.Equals(desc.TargetNamespace, StringComparison.Ordinal);
            else // fNamespace == null
                return desc.TargetNamespace == null;
        }

        /// <summary>Returns the hash code of this grammar</summary>
        /// <returns>The hash code</returns>
        public override int GetHashCode()
        {
            return (fNamespace == null) ? 0 : fNamespace.JavaHashCode();
        }

        /// <summary>resets all the fields</summary>
        public virtual void Reset()
        {
            base.Clear();
            fContextType = CONTEXT_INITIALIZE;
            fLocationHints  = null ;
            fTriggeringComponent = null ;
            fEnclosedElementName = null ;
            fAttributes = null ;
        }

        public virtual XSDDescription MakeClone()
        {
            XSDDescription desc = new XSDDescription();
            desc.fAttributes = this.fAttributes;
            desc.fBaseSystemId = this.fBaseSystemId;
            desc.fContextType = this.fContextType;
            desc.fEnclosedElementName = this.fEnclosedElementName;
            desc.fExpandedSystemId = this.fExpandedSystemId;
            desc.fLiteralSystemId = this.fLiteralSystemId;
            desc.fLocationHints = this.fLocationHints;
            desc.fPublicId = this.fPublicId;
            desc.fNamespace = this.fNamespace;
            desc.fTriggeringComponent = this.fTriggeringComponent;
            return desc;
        }
    }
}
