/*******************************************************************************
 * Copyright (c) 2005, 2011 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - bug 276134 - improvements to schema aware primitive type support
 *                                 for attribute/element nodes
 *     David Carver (STAR)- bug 277774 - XSDecimal returning wrong values.
 *     Jesper Moller - bug 275610 - Avoid big time and memory overhead for externals
 *     David Carver (STAR) - bug 281186 - implementation of fn:id and fn:idref
 *     David Carver (STAR) - bug 289304 - fixed schema awareness on elements
 *     Mukul Gandhi - bug 318313 - improvements to computation of typed values of nodes,
 *                                 when validated by XML Schema primitive types
 *     Mukul Gandhi - bug 323900 - improving computing the typed value of element & attribute nodes, where the schema type of nodes
 *                                 are simple, with varieties 'list' and 'union'.                                 
 *     Jesper Moller - bug 316988 - Removed O(n^2) performance for large results
 *     Mukul Gandhi  - bug 343224 - allow user defined simpleType definitions to be available in in-scope schema types
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/NodeType.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Utils;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of a Node datatype</summary>
    public abstract class NodeType : AnyType
    {
        protected internal const string SCHEMA_TYPE_IDREF = "IDREF";

        protected internal const string SCHEMA_TYPE_ID = "ID";

        private Node _node;

        public static readonly Comparator NODE_COMPARATOR = new NodeComparator();

        /// <summary>Initialises according to the supplied parameters</summary>
        /// <param name="node">The Node being represented</param>
        /// <param name="document_order">The document order</param>
        public NodeType(Node node)
        {
            _node = node;
        }

        /// <summary>Retrieves the actual node being represented</summary>
        /// <returns>Actual node being represented</returns>
        public virtual Node Node_value()
        {
            return _node;
        }

        // Accessors defined in XPath Data model
        // http://www.w3.org/TR/xpath-datamodel/
        /// <summary>Retrieves the actual node being represented</summary>
        /// <returns>Actual node being represented</returns>
        public abstract ResultSequence Typed_value();

        /// <summary>Retrieves the name of the node</summary>
        /// <returns>QName representation of the name of the node</returns>
        public abstract QName Node_name();

        // may return null ["empty sequence"]
        
        // XXX element should override
        public virtual ResultSequence Nilled()
        {
            return ResultSequenceFactory.Create_new();
        }

        // a little factory for converting from DOM to our representation
        public static NodeType Dom_to_xpath(Node node)
        {
            JavaAssert.Assert(node != null);

            switch (node.NodeType) {
            case NodeConstants.ELEMENT_NODE:
                return new ElementType((Element) node);

            case NodeConstants.COMMENT_NODE:
                return new CommentType((Comment) node);

            case NodeConstants.ATTRIBUTE_NODE:
                return new AttrType((Attr) node);

            case NodeConstants.TEXT_NODE:
                return new TextType((Text) node);

            case NodeConstants.DOCUMENT_NODE:
                return new DocType((Document) node);

            case NodeConstants.PROCESSING_INSTRUCTION_NODE:
                return new PIType((ProcessingInstruction) node);

                // XXX
            default:
                JavaAssert.Assert(false);

                break; // PORT: Java falls out of the switch
            }

            // unreach... hopefully
            return null;
        }

        public static ResultSequence Linearize(ResultSequence rs)
        {
            TreeSet all = new TreeSet(NODE_COMPARATOR);
            ResultSequenceUtil.CopyToCollection(rs.Iterator(), all);
            return ResultSequenceUtil.ResultSequenceFromCollection(all);
        }

        public static bool Same(NodeType a, NodeType b)
        {
            return (a.Node_value().IsSameNode(b.Node_value()));
            // While compare_node(a, b) == 0 is tempting, it is also expensive
        }

        public virtual bool Before(NodeType two)
        {
            return Before(this, two);
        }

        public static bool Before(NodeType a, NodeType b)
        {
            return Compare_node(a, b) < 0;
        }

        public virtual bool After(NodeType two)
        {
            return After(this, two);
        }

        public static bool After(NodeType a, NodeType b)
        {
            return Compare_node(a, b) > 0;
        }

        private static int Compare_node(NodeType a, NodeType b)
        {
            Node nodeA = a.Node_value();
            Node nodeB = b.Node_value();

            if (nodeA == nodeB || nodeA.IsSameNode(nodeB)) return 0;

            Document docA = GetDocument(nodeA);
            Document docB = GetDocument(nodeB);

            if (docA != docB) {
                return CompareDocuments(docA, docB);
            }
            short relation = nodeA.CompareDocumentPosition(nodeB);
            if ((relation & NodeConstants.DOCUMENT_POSITION_PRECEDING) != 0)
                  return 1;
            if ((relation & NodeConstants.DOCUMENT_POSITION_FOLLOWING) != 0)
                  return -1;
            throw new Exception("Unexpected result from node comparison: " + relation);
        }

        /// <summary>
        /// Compare two documents (node ordering wise). Uses information from the DOM itself if applicable,
        /// otherwise uses document URI, or if they are identical, compare by hash code.
        /// </summary>
        /// <param name="docA">First document</param>
        /// <param name="docB">Second document</param>
        /// <returns>negative, zero, or positive like <see cref="Comparable.CompareTo"/></returns>
        private static int CompareDocuments(Document docA, Document docB)
        {
            if (docA.IsSameNode(docB)) return 0; // Object alias for same underlying node (proxy?)

            // Arbitrary but fulfills the spec (provided documenURI is always set)
            if (docA.DocumentURI != null && docB.DocumentURI != null) {
                int difference = docB.DocumentURI.CompareToOrdinal(docA.DocumentURI);
                if (difference != 0) return difference;
            }
            // Last resort
            return docA.JavaHashCode() - docB.JavaHashCode();
        }

        private static Document GetDocument(Node nodeA)
        {
            return nodeA is Document ? (Document)nodeA : nodeA.OwnerDocument;
        }

        protected internal virtual AnyType GetTypedValueForPrimitiveType(XSTypeDefinition typeDef)
        {
            string strValue = String_value();

            if (typeDef == null) {
               return new XSUntypedAtomic(strValue);
            }

            return SchemaTypeValueFactory.NewSchemaTypeValue(XPath20TypeHelper.GetXSDTypeShortCode(typeDef), strValue);
        }

        // getTypedValueForPrimitiveType
        
        
        /*
        * Construct the "typed value" from a "string value", given the simpleType of the node.
        */
        protected internal virtual ResultSequence GetXDMTypedValue(XSTypeDefinition typeDef, ShortList itemValTypes)
        {

            ResultSequence rs = ResultSequenceFactory.Create_new();

            if ("anyType".Equals(typeDef.Name, StringComparison.Ordinal) ||
                "anySimpleType".Equals(typeDef.Name, StringComparison.Ordinal) ||
                "anyAtomicType".Equals(typeDef.Name, StringComparison.Ordinal)) {
                rs.Add(new XSUntypedAtomic(String_value()));
            }
            else {
                XSSimpleTypeDefinition simpType = null;
                ResultSequence rsSimpleContent = null;

                if (typeDef is XSComplexTypeDefinition) {
                    XSComplexTypeDefinition complexTypeDefinition = (XSComplexTypeDefinition) typeDef;
                    simpType = complexTypeDefinition.SimpleType;
                    if (simpType != null) {
                        // element has a complexType with a simple content
                        rsSimpleContent = GetTypedValueForSimpleContent(simpType, itemValTypes);
                    }
                    else {
                        // element has a complexType with complex content
                        rs.Add(new XSUntypedAtomic(String_value()));
                    }
                } else {
                    // element has a simpleType
                    simpType = (XSSimpleTypeDefinition) typeDef;
                    rsSimpleContent = GetTypedValueForSimpleContent(simpType, itemValTypes);
                }

                if (rsSimpleContent != null) {
                    rs =  rsSimpleContent;
                }
            }

            return rs;
        }

        // getXDMTypedValue
        
        
        /*
        * Get the XDM typed value for schema "simple content model".
        */
        private ResultSequence GetTypedValueForSimpleContent(XSSimpleTypeDefinition simpType, ShortList itemValueTypes)
        {

            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (simpType.Variety == XSSimpleTypeDefinitionConstants.VARIETY_ATOMIC) {
               AnyType schemaTypeValue = SchemaTypeValueFactory.NewSchemaTypeValue(XPath20TypeHelper.GetXSDTypeShortCode(simpType), String_value());
               if (schemaTypeValue != null) {
                    rs.Add(schemaTypeValue);
               } else {
                    rs.Add(new XSUntypedAtomic(String_value()));
               }
            }
            else if (simpType.Variety == XSSimpleTypeDefinitionConstants.VARIETY_LIST) {
                AddAtomicListItemsToResultSet(simpType, itemValueTypes, rs);
            }
            else if (simpType.Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION) {
                GetTypedValueForVarietyUnion(simpType, itemValueTypes, rs);
            }

            return rs;
        }

        // getTypedValueForSimpleContent
        
        
        /*
        * If the variety of simpleType was 'list', add the typed "list item" values to the parent result set.
        */
        private void AddAtomicListItemsToResultSet(XSSimpleTypeDefinition simpType, ShortList itemValueTypes, ResultSequence rs)
        {

            // tokenize the string value by a 'longest sequence' of white-spaces. this gives us the list items as string values.
            string[] listItemsStrValues = String_value().JavaSplit("\\s+");

            XSSimpleTypeDefinition itemType = simpType.ItemType;
            if (itemType.Variety == XSSimpleTypeDefinitionConstants.VARIETY_ATOMIC) {
                for (int listItemIdx = 0; listItemIdx < listItemsStrValues.Length; listItemIdx++) {
                   // add an atomic typed value (whose type is the "item  type" of the list, and "string value" is the "string
                   // value of the list item") to the "result sequence".
                   rs.Add(SchemaTypeValueFactory.NewSchemaTypeValue(XPath20TypeHelper.GetXSDTypeShortCode(itemType), listItemsStrValues[listItemIdx]));
                }
            }
            else if (itemType.Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION) {
                // here the list items may have different atomic types
                for (int listItemIdx = 0; listItemIdx < listItemsStrValues.Length; listItemIdx++) {
                    string listItem = listItemsStrValues[listItemIdx];
                    rs.Add(SchemaTypeValueFactory.NewSchemaTypeValue(itemValueTypes.Item(listItemIdx), listItem));
                }
            }
        }

        // addAtomicListItemsToResultSet
        
        
        /*
        * If the variety of simpleType was 'union', find the typed value (and added to the parent 'result set')
        * to be returned as the typed value of the parent node, by considering the member types of the union (i.e
        * whichever member type first in order, can successfully validate the string value of the parent node).
        */
        private void GetTypedValueForVarietyUnion(XSSimpleTypeDefinition simpType, ShortList itemValueTypes, ResultSequence rs)
        {

            XSObjectList memberTypes = simpType.MemberTypes;
            // check member types in order, to find that which one can successfully validate the string value.
            for (int memTypeIdx = 0; memTypeIdx < memberTypes.Length; memTypeIdx++) {
               XSSimpleType memSimpleType = (XSSimpleType) memberTypes.Item(memTypeIdx);
               if (XPath20TypeHelper.IsValueValidForSimpleType(String_value(), memSimpleType)) {
                   if (memSimpleType.Variety == XSSimpleTypeDefinitionConstants.VARIETY_LIST) {
                       AddAtomicListItemsToResultSet(memSimpleType, itemValueTypes, rs);
                   }
                   else if (memSimpleType.Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION) {
                       GetTypedValueForVarietyUnion(memSimpleType, itemValueTypes, rs);
                   }
                   else {
                       rs.Add(SchemaTypeValueFactory.NewSchemaTypeValue(XPath20TypeHelper.GetXSDTypeShortCode(memSimpleType), String_value()));
                   }
                   // no more memberTypes need to be checked
                   break;
               }
            }
        }

        // getTypedValueForVarietyUnion
        public abstract bool IsID { get; }

        public abstract bool IsIDREF { get; }

        /// <summary>Utility method to check to see if a particular TypeInfo matches.</summary>
        /// <param name="typeInfo"></param>
        /// <param name="typeName"></param>
        /// <returns></returns>
        protected internal virtual bool IsType(TypeInfo typeInfo, string typeName)
        {
            if (typeInfo != null) {
                string typeInfoName = typeInfo.TypeName;
                if (typeInfoName != null) {
                    if (typeInfo.TypeName.EqualsIgnoreCase(typeName)) {
                        return true;
                    }
                }
            }
            return false;
        }

        public override bool Equals(object obj)
        {
            return obj is NodeType && Same(this, (NodeType)obj);
        }

        public override int GetHashCode()
        {
            return _node.JavaHashCode();
        }

        // PORT: Java anonymous Comparator NODE_COMPARATOR (document order).
        private sealed class NodeComparator : Comparator
        {
            public int Compare(object o1, object o2)
            {
                return Compare_node((NodeType)o1, (NodeType)o2);
            }
        }
    }
}
