/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi  - bug 276134 - improvements to schema aware primitive type support
 *                                 for attribute/element nodes 
 *     Jesper Moller - bug 281159 - we were missing out on qualified attributes
 *     David Carver  - bug 281186 - implementation of fn:id and fn:idref
 *     Jesper Moller- bug 275610 - Avoid big time and memory overhead for externals
 *     David Carver (STAR) - bug 289304 - fixe schema awarness of types on attributes
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *     Mukul Gandhi - bug 323900 - improving computing the typed value of element &
 *                                  attribute nodes, where the schema type of nodes
 *                                  are simple, with varieties 'list' and 'union'.
 *	   Mukul Gandhi	- bug 393904 - improvements to computing typed value of element nodes                                    
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/AttrType.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the AttributeType datatype</summary>
    public class AttrType : NodeType
    {
        private const string ATTRIBUTE = "attribute";

        private Attr _value;

        // constructor only usefull for string_type()
        // XXX needs to be fixed in future
        /// <summary>Initialises to null</summary>
        public AttrType() : this(null)
        {
        }

        /// <summary>Initialises according to the supplied parameters</summary>
        /// <param name="v">The attribute being represented</param>
        public AttrType(Attr v) : base(v)
        {

            _value = v;
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"attribute" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return ATTRIBUTE;
        }

        /// <summary>Retrieves a String representation of the attribute being stored</summary>
        /// <returns>String representation of the attribute being stored</returns>
        public override string String_value()
        {
            return _value.Value;
        }

        /// <summary>
        /// Creates a new ResultSequence consisting of the typed value of an
        /// attribute node.
        /// </summary>
        /// <returns>New ResultSequence consisting of the typed-value sequence.</returns>
        public override ResultSequence Typed_value()
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (!(_value is PSVIAttrNSImpl)) {
                rs.Add(new XSUntypedAtomic(String_value()));
            }
            else {
                PSVIAttrNSImpl typeInfo = (PSVIAttrNSImpl) _value;

                XSTypeDefinition typeDef = typeInfo.TypeDefinition;
                if (typeDef != null) {
                   rs = GetXDMTypedValue(typeDef, typeInfo.ItemValueTypes);
                }
                else {
                   rs.Add(new XSUntypedAtomic(String_value()));
                }
            }

            return rs;
        }

        /// <summary>Retrieves the name of the node</summary>
        /// <returns>Name of the node</returns>
        public override QName Node_name()
        {
            QName name = new QName(_value.Prefix, _value.LocalName,
                    _value.NamespaceURI);

            return name;
        }

        /// <summary>Checks if the current node is of type ID</summary>
        public override bool IsID
        {
            get
            {
                return IsAttrType(SCHEMA_TYPE_ID);
            }
        }

        public override bool IsIDREF
        {
            get
            {
                return IsAttrType(SCHEMA_TYPE_IDREF);
            }
        }

        protected internal virtual bool IsAttrType(string typeName)
        {
            if (_value.OwnerDocument.IsSupported("Core", "3.0")) {
                return TypeInfo(typeName);
            }
            return false;
        }

        private bool TypeInfo(string typeName)
        {
            TypeInfo typeInfo = _value.SchemaTypeInfo;
            return IsType(typeInfo, typeName);
        }
    }
}
