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
// (org/apache/xerces/impl/dv/xs/XSSimpleTypeDelegate.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Xs;
using static LiquidTechnologies.Xerces.Impl.Dv.XSSimpleTypeConstants;
using static LiquidTechnologies.Xerces.Xs.XSSimpleTypeDefinitionConstants;
using static LiquidTechnologies.Xerces.Xs.XSTypeDefinitionConstants;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>Base class for XSSimpleType wrapper implementations.</summary>
    public class XSSimpleTypeDelegate : XSSimpleType
    {
        protected internal readonly XSSimpleType type;

        public XSSimpleTypeDelegate(XSSimpleType type)
        {
            if (type == null) {
                throw new NullReferenceException();
            }
            this.type = type;
        }

        public virtual XSSimpleType WrappedXSSimpleType
        {
            get
            {
                return type;
            }
        }

        public virtual XSObjectList Annotations
        {
            get
            {
                return type.Annotations;
            }
        }

        public virtual bool Bounded
        {
            get
            {
                return type.Bounded;
            }
        }

        public virtual short BuiltInKind
        {
            get
            {
                return type.BuiltInKind;
            }
        }

        public virtual short DefinedFacets
        {
            get
            {
                return type.DefinedFacets;
            }
        }

        public virtual XSObjectList Facets
        {
            get
            {
                return type.Facets;
            }
        }

        public virtual XSObject GetFacet(int facetType)
        {
            return type.GetFacet(facetType);
        }

        public virtual bool Finite
        {
            get
            {
                return type.Finite;
            }
        }

        public virtual short FixedFacets
        {
            get
            {
                return type.FixedFacets;
            }
        }

        public virtual XSSimpleTypeDefinition ItemType
        {
            get
            {
                return type.ItemType;
            }
        }

        public virtual StringList LexicalEnumeration
        {
            get
            {
                return type.LexicalEnumeration;
            }
        }

        public virtual string GetLexicalFacetValue(short facetName)
        {
            return type.GetLexicalFacetValue(facetName);
        }

        public virtual StringList LexicalPattern
        {
            get
            {
                return type.LexicalPattern;
            }
        }

        public virtual XSObjectList MemberTypes
        {
            get
            {
                return type.MemberTypes;
            }
        }

        public virtual XSObjectList MultiValueFacets
        {
            get
            {
                return type.MultiValueFacets;
            }
        }

        public virtual bool Numeric
        {
            get
            {
                return type.Numeric;
            }
        }

        public virtual short Ordered
        {
            get
            {
                return type.Ordered;
            }
        }

        public virtual XSSimpleTypeDefinition PrimitiveType
        {
            get
            {
                return type.PrimitiveType;
            }
        }

        public virtual short Variety
        {
            get
            {
                return type.Variety;
            }
        }

        public virtual bool IsDefinedFacet(short facetName)
        {
            return type.IsDefinedFacet(facetName);
        }

        public virtual bool IsFixedFacet(short facetName)
        {
            return type.IsFixedFacet(facetName);
        }

        public virtual bool DerivedFrom(string @namespace, string name, short derivationMethod)
        {
            return type.DerivedFrom(@namespace, name, derivationMethod);
        }

        public virtual bool DerivedFromType(XSTypeDefinition ancestorType, short derivationMethod)
        {
            return type.DerivedFromType(ancestorType, derivationMethod);
        }

        public virtual bool Anonymous
        {
            get
            {
                return type.Anonymous;
            }
        }

        public virtual XSTypeDefinition BaseType
        {
            get
            {
                return type.BaseType;
            }
        }

        public virtual short Final
        {
            get
            {
                return type.Final;
            }
        }

        public virtual short TypeCategory
        {
            get
            {
                return type.TypeCategory;
            }
        }

        public virtual bool IsFinal(short restriction)
        {
            return type.IsFinal(restriction);
        }

        public virtual string Name
        {
            get
            {
                return type.Name;
            }
        }

        public virtual string Namespace
        {
            get
            {
                return type.Namespace;
            }
        }

        public virtual XSNamespaceItem NamespaceItem
        {
            get
            {
                return type.NamespaceItem;
            }
        }

        public virtual short Type
        {
            get
            {
                return type.Type;
            }
        }

        public virtual void ApplyFacets(XSFacets facets, int presentFacet, int fixedFacet, ValidationContext context)
        {
            type.ApplyFacets(facets, presentFacet, fixedFacet, context);
        }

        public virtual short PrimitiveKind
        {
            get
            {
                return type.PrimitiveKind;
            }
        }

        public virtual short Whitespace
        {
            get
            {
                return type.Whitespace;
            }
        }

        public virtual bool IsEqual(object value1, object value2)
        {
            return type.IsEqual(value1, value2);
        }

        public virtual bool IsIDType
        {
            get
            {
                return type.IsIDType;
            }
        }

        public virtual void Validate(ValidationContext context, ValidatedInfo validatedInfo)
        {
            type.Validate(context, validatedInfo);
        }

        public virtual object Validate(string content, ValidationContext context, ValidatedInfo validatedInfo)
        {
            return type.Validate(content, context, validatedInfo);
        }

        public virtual object Validate(object content, ValidationContext context, ValidatedInfo validatedInfo)
        {
            return type.Validate(content, context, validatedInfo);
        }

        public virtual XSObject Context
        {
            get
            {
                return type.Context;
            }
        }

        public override string ToString()
        {
            return type.ToString();
        }
    }
}
