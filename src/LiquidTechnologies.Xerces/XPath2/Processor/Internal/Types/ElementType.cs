/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - bug 276134 - improvements to schema aware primitive type support
 *                                  for attribute/element nodes
 *     Jesper Moller - bug 275610 - Avoid big time and memory overhead for externals
 *     David Carver  - bug 281186 - implementation of fn:id and fn:idref
 *     David Carver (STAR) - bug 289304 - fix schema awarness of types on elements
 *     Jesper Moller - bug 297958 - Fix fn:nilled for elements
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *     Mukul Gandhi - bug 323900 - improving computing the typed value of element &
 *                                 attribute nodes, where the schema type of nodes
 *                                 are simple, with varieties 'list' and 'union'.
 *	   Mukul Gandhi	- bug 393904 - improvements to computing typed value of element nodes                                  
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/ElementType.java, xercesj/xpath20 commit be006f92).

using System;
using System.Text;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the ElementType datatype</summary>
    public class ElementType : NodeType
    {
        private const string ELEMENT = "element";

        private Element _value;

        private string _string_value;

        /// <summary>Initialises to a null element</summary>
        public ElementType() : this(null)
        {
        }

        /// <summary>Initialises according to the supplied parameters</summary>
        /// <param name="v">The element being represented</param>
        public ElementType(Element v) : base(v)
        {

            _value = v;

            _string_value = null;
        }

        /// <summary>
        /// This deprecated and will be removed. Adopters need to use
        /// ElementType(Element)
        /// </summary>
        /// <param name="v"></param>
        /// <param name="nodePosition"></param>
        [Obsolete("Use ElementType(Element v) instead.")]
        public ElementType(Element v, int nodePosition) : base(v)
        {
            // unused parameter, nodePosition!

            _value = v;
            _string_value = null;
        }

        /// <summary>Retrieves the actual element value being represented</summary>
        /// <returns>Actual element value being represented</returns>
        public virtual Element Value()
        {
            return _value;
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"element" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return ELEMENT;
        }

        /// <summary>Retrieves a String representation of the element being stored</summary>
        /// <returns>String representation of the element being stored</returns>
        public override string String_value()
        {
            // XXX can we cache ?
            if (_string_value != null)
                return _string_value;

            _string_value = Textnode_strings(_value);

            return _string_value;
        }

        /// <summary>
        /// Creates a new ResultSequence consisting of the typed value of an
        /// element node.
        /// </summary>
        /// <returns>New ResultSequence consisting of the typed-value sequence.</returns>
        public override ResultSequence Typed_value()
        {

            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (!(_value is PSVIElementNSImpl)) {
                rs.Add(new XSUntypedAtomic(String_value()));
            }
            else {
               PSVIElementNSImpl typeInfo = (PSVIElementNSImpl) _value;

               // if the 'nilled' property of the node is 'false', attempt to
               // construct the typed-value as per the algorithm described in
               // XDM spec. if the 'nilled' property is 'true', the typed-value
               // is an empty sequence.
               if (!typeInfo.Nil) {
                  XSTypeDefinition typeDef = typeInfo.TypeDefinition;
                  if (typeDef != null) {
                     rs = GetXDMTypedValue(typeDef, typeInfo.ItemValueTypes);
                     /*catch(DynamicError err) {
                        if ("FOTY0012".equals(err.code())) {
                            // upon encountering an element-only content, perform following additional checks
                            if (isDescendantElementValidatedByWildCard(_value)) {
                               // find the typed value, as if it were compleType 'mixed' content model
                               rs.add(new XSUntypedAtomic(string_value()));
                            }
                            else {
                               // this error indicates that a typed-value cannot be computed, and the dynamic error
                               // FOTY0012 will be shown to the caller of XPath engine.
                               throw err;
                            }
                        }
                     } */
                  }
                  else {
                     rs.Add(new XSUntypedAtomic(String_value()));
                  }
               }
            }

            return rs;
        }

        /*
        * Check if a descendant element of this element node, is validated by a wild-card.
        * Check the following additional conditions:
        * a) If validated by a 'skip' wild-card, return 'true'.
        * b) If validated by a 'lax' wild-card, but an element declaration for the wild-card didn't exist
        *    in the schema return 'true' else return 'false'.
        * c) If validated by a 'strict' wild-card, return 'false'.
        */
        private bool IsDescendantElementValidatedByWildCard(Element elemNode)
        {
            bool isDescElemValByWildCard = false;

            NodeList childNodes = ((PSVIElementNSImpl) elemNode).ChildNodes;
            for (int ndIdex = 0; ndIdex < childNodes.Length; ndIdex++) {
                Node node = childNodes.Item(ndIdex);
                if (node.NodeType == NodeConstants.ELEMENT_NODE) {
                   PSVIElementNSImpl psviElem = (PSVIElementNSImpl)node;
                   XSTypeDefinition elemType = psviElem.TypeDefinition;
                   if (elemType == null || "anyType".Equals(elemType.Name, StringComparison.Ordinal) || IsDescendantElementValidatedByWildCard((Element)node)) {
                      // this element instance was likely validated by a 'skip', or 'lax' (which didn't
                      // find an element declaration) wild-card. otherwise, continue checking other nodes
                      // in this tree recursively.
                      isDescElemValByWildCard = true;
                      break;
                   }
                }
            }

            return isDescElemValByWildCard;
        }

        // isDescendantElementValidatedByWildCard
        
        // recursively concatenate TextNode strings
        /// <summary>Recursively concatenate TextNode strings</summary>
        /// <param name="node">Node to recurse</param>
        /// <returns>String representation of the node supplied</returns>
        public static string Textnode_strings(Node node)
        {
            string result = "";

            if (node.NodeType == NodeConstants.TEXT_NODE) {
                Text tn = (Text) node;
                result += tn.Data;
            }

            NodeList nl = node.ChildNodes;

            StringBuilder buf = new StringBuilder(result);
            // concatenate children
            for (int i = 0; i < nl.Length; i++) {
                Node n = nl.Item(i);

                buf.Append(Textnode_strings(n));
            }

            result = buf.ToString();
            return result;
        }

        /// <summary>Retrieves the name of the node</summary>
        /// <returns>QName representation of the name of the node</returns>
        public override QName Node_name()
        {
            QName name = new QName(_value.Prefix, _value.LocalName,
                    _value.NamespaceURI);

            return name;
        }

        public override ResultSequence Nilled()
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (_value is PSVIElementNSImpl) {
                PSVIElementNSImpl psviElement = (PSVIElementNSImpl) _value;
                rs.Add(new XSBoolean(psviElement.Nil));
            } else {
                rs.Add(new XSBoolean(false));
            }

            return rs;
        }

        public override bool IsID
        {
            get
            {
                return IsElementType(SCHEMA_TYPE_ID);
            }
        }

        public override bool IsIDREF
        {
            get
            {
                return IsElementType(SCHEMA_TYPE_IDREF);
            }
        }

        protected internal virtual bool IsElementType(string typeName)
        {
            TypeInfo typeInfo = _value.SchemaTypeInfo;
            return IsType(typeInfo, typeName);
        }
    }
}
