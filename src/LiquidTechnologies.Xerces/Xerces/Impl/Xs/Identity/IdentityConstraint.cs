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
// (org/apache/xerces/impl/xs/identity/IdentityConstraint.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xs;
using static LiquidTechnologies.Xerces.Xs.XSIDCDefinitionConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs.Identity
{
    /// <summary>Base class of Schema identity constraint.</summary>
    public abstract class IdentityConstraint : XSIDCDefinition
    {
        //
        // Data
        //
        /// <summary>type</summary>
        protected internal short type;

        /// <summary>target namespace</summary>
        protected internal readonly string fNamespace;

        /// <summary>Identity constraint name.</summary>
        protected internal readonly string fIdentityConstraintName;

        /// <summary>name of owning element</summary>
        protected internal readonly string fElementName;

        /// <summary>Selector.</summary>
        protected internal Selector fSelector;

        /// <summary>Field count.</summary>
        protected internal int fFieldCount;

        /// <summary>Fields.</summary>
        protected internal Field[] fFields;

        // optional annotations
        protected internal XSAnnotationImpl[] fAnnotations = null;

        // number of annotations in this identity constraint
        protected internal int fNumAnnotations;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        protected internal IdentityConstraint(string @namespace, string identityConstraintName, string elemName)
        {
            fNamespace = @namespace;
            fIdentityConstraintName = identityConstraintName;
            fElementName = elemName;
        }

        // <init>(String,String)
        
        //
        // Public methods
        //
        /// <summary>Returns the identity constraint name.</summary>
        public virtual string IdentityConstraintName
        {
            get
            {
                return fIdentityConstraintName;
            }
        }

        // setSelector(Selector)
        /// <summary>Returns the selector.</summary>
        public virtual Selector Selector
        {
            get
            {
                return fSelector;
            }
            // <summary>Sets the selector.</summary>
            set
            {
                fSelector = value;
            }
        }

        // getSelector():Selector
        /// <summary>Adds a field.</summary>
        public virtual void AddField(Field field)
        {
            if (fFields == null)
                fFields = new Field[4];
            else if (fFieldCount == fFields.Length)
                fFields = Resize(fFields, fFieldCount*2);
            fFields[fFieldCount++] = field;
        }

        // addField(Field)
        /// <summary>Returns the field count.</summary>
        public virtual int FieldCount
        {
            get
            {
                return fFieldCount;
            }
        }

        // getFieldCount():int
        /// <summary>Returns the field at the specified index.</summary>
        public virtual Field GetFieldAt(int index)
        {
            return fFields[index];
        }

        // getFieldAt(int):Field
        
        // get the name of the owning element
        public virtual string ElementName
        {
            get
            {
                return fElementName;
            }
        }

        // getElementName(): String
        
        //
        // Object methods
        //
        /// <summary>Returns a string representation of this object.</summary>
        public override string ToString()
        {
            string s = base.ToString();
            int index1 = s.LastIndexOf('$');
            if (index1 != -1) {
                return s.Substring(index1 + 1);
            }
            int index2 = s.LastIndexOf('.');
            if (index2 != -1) {
                return s.Substring(index2 + 1);
            }
            return s;
        }

        // toString():String
        
        // equals:  returns true if and only if the String
        // representations of all members of both objects (except for
        // the elenemtName field) are equal.
        public virtual bool Equals(IdentityConstraint id)
        {
            bool areEqual = fIdentityConstraintName.Equals(id.fIdentityConstraintName, StringComparison.Ordinal);
            if(!areEqual) return false;
            areEqual = fSelector.ToString().Equals(id.fSelector.ToString(), StringComparison.Ordinal);
            if(!areEqual) return false;
            areEqual = (fFieldCount == id.fFieldCount);
            if(!areEqual) return false;
            for(int i=0; i<fFieldCount; i++)
                if(!fFields[i].ToString().Equals(id.fFields[i].ToString(), StringComparison.Ordinal)) return false;
            return true;
        }

        // equals
        internal static Field[] Resize(Field[] oldArray, int newSize)
        {
            Field[] newArray = new Field[newSize];
            Array.Copy(oldArray, 0, newArray, 0, oldArray.Length);
            return newArray;
        }

        /// <summary>Get the type of the object, i.e ELEMENT_DECLARATION.</summary>
        public virtual short Type
        {
            get
            {
                return XSConstants.IDENTITY_CONSTRAINT;
            }
        }

        /// <summary>
        /// The <c>name</c> of this <c>XSObject</c> depending on the
        /// <c>XSObject</c> type.
        /// </summary>
        public virtual string Name
        {
            get
            {
                return fIdentityConstraintName;
            }
        }

        /// <summary>
        /// The namespace URI of this node, or <c>null</c> if it is
        /// unspecified.  defines how a namespace URI is attached to schema
        /// components.
        /// </summary>
        public virtual string Namespace
        {
            get
            {
                return fNamespace;
            }
        }

        /// <summary>{identity-constraint category} One of key, keyref or unique.</summary>
        public virtual short Category
        {
            get
            {
                return type;
            }
        }

        /// <summary>{selector} A restricted XPath ([XPath]) expression</summary>
        public virtual string SelectorStr
        {
            get
            {
                return (fSelector != null) ? fSelector.ToString() : null;
            }
        }

        /// <summary>{fields} A non-empty list of restricted XPath ([XPath]) expressions.</summary>
        public virtual StringList FieldStrs
        {
            get
            {
                string[] strs = new string[fFieldCount];
                for (int i = 0; i < fFieldCount; i++)
                    strs[i] = fFields[i].ToString();
                return new StringListImpl(strs, fFieldCount);
            }
        }

        /// <summary>
        /// {referenced key} Required if {identity-constraint category} is keyref,
        /// forbidden otherwise. An identity-constraint definition with
        /// {identity-constraint category} equal to key or unique.
        /// </summary>
        public virtual XSIDCDefinition RefKey
        {
            get
            {
                return null;
            }
        }

        /// <summary>Optional. Annotation.</summary>
        public virtual XSObjectList Annotations
        {
            get
            {
                return new XSObjectListImpl(fAnnotations, fNumAnnotations);
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Xs.XSObject.NamespaceItem"/>
        public virtual XSNamespaceItem NamespaceItem
        {
            get
            {
                // REVISIT: implement
                return null;
            }
        }

        public virtual void AddAnnotation(XSAnnotationImpl annotation)
        {
            if(annotation == null)
                return;
            if(fAnnotations == null) {
                fAnnotations = new XSAnnotationImpl[2];
            } else if(fNumAnnotations == fAnnotations.Length) {
                XSAnnotationImpl[] newArray = new XSAnnotationImpl[fNumAnnotations << 1];
                Array.Copy(fAnnotations, 0, newArray, 0, fNumAnnotations);
                fAnnotations = newArray;
            }
            fAnnotations[fNumAnnotations++] = annotation;
        }
    }
}
