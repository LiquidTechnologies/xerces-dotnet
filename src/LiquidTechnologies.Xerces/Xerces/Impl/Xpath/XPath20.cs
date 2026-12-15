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
// (org/apache/xerces/impl/xpath/XPath20.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xpath
{
    /// <summary>Bare minimal XPath 2.0 implementation for schema type alternatives.</summary>
    public class XPath20
    {
        protected internal readonly string fExpression;

        protected internal readonly NamespaceContext fNsContext;

        private XPathSyntaxTreeNode fRootNode;

        public XPath20(string xpath, SymbolTable symbolTable, NamespaceContext nsContext)
        {
            fExpression = xpath;
            fNsContext = nsContext;

            //The parser expects '\n' at the end of the expression. So insert it.
            StringReader reader = new StringReader(fExpression + "\n");
            XPath20Parser parser = new XPath20Parser(reader, nsContext);
            fRootNode = parser.ParseExpression();
        }

        /// <summary>Evaluate the test XPath expression using the attribute information and element information.</summary>
        /// <param name="element">QName of the current element</param>
        /// <param name="attributes">attributes collection of the current element</param>
        /// <returns>true if the test evaluates successfully and false otherwise</returns>
        public virtual bool EvaluateTest(QName element, XMLAttributes attributes)
        {
            try {
                return fRootNode.Evaluate(element, attributes, fNsContext);
            } catch (Exception) {
                return false;
            }
        }

        public virtual string XPathStrValue
        {
            get
            {
                return fExpression;
            }
        }
    }

    public abstract class XPathSyntaxTreeNode // PORT: public in C#: a wider member signature uses it (Java: narrower access).
    {
        public const int TYPE_UNDEFINED = -1;

        public const int TYPE_DOUBLE = 0;

        //for all numerics (double, integer, float, decimal etc)
        public const int TYPE_STRING = 1;

        //for strings (xs:string)
        public const int TYPE_UNTYPED = 2;

        //for attributes (untypedAtomic)
        public const int TYPE_OTHER = 3;

        //for everything else which should have some valid type
        private const string SCHEMA11_FACTORY_CLASS = "org.apache.xerces.impl.dv.xs.Schema11DVFactoryImpl";

        protected internal static SchemaDVFactory dvFactory;

        static XPathSyntaxTreeNode()
        {
            dvFactory = SchemaDVFactory.GetInstance(SCHEMA11_FACTORY_CLASS);
        }

        public abstract bool Evaluate(QName element, XMLAttributes attributes, NamespaceContext nsContext);

        public virtual object GetValue(XMLAttributes attributes, NamespaceContext nsContext)
        {
            return null;
        }

        public virtual string StringValue
        {
            get
            {
                return null;
            }
        }

        public virtual int Type
        {
            get
            {
                return TYPE_UNDEFINED;
            }
        }

        public virtual XSSimpleType SimpleType
        {
            get
            {
                return null;
            }
        }
    }

    internal class LiteralNode : XPathSyntaxTreeNode
    {
        private string value;

        private bool isNumeric;

        public LiteralNode(string value, bool isNumeric)
        {
            this.value = value;
            this.isNumeric = isNumeric;
        }

        public override bool Evaluate(QName element, XMLAttributes attributes, NamespaceContext nsContext)
        {
            object obj = GetValue(attributes, nsContext);
            if (isNumeric) {
                return obj != null && 0.0 != ((double?) obj).Value;
            }
            else {
                return obj != null;
            }
        }

        public override object GetValue(XMLAttributes attributes, NamespaceContext nsContext)
        {
            XSSimpleType type;
            if (isNumeric) {
                type = dvFactory.GetBuiltInType("double");
            } else {
                type = dvFactory.GetBuiltInType("string");
            }
            return type.Validate(value, null, null);
        }

        public override string StringValue
        {
            get
            {
                return value;
            }
        }

        public override int Type
        {
            get
            {
                return isNumeric ? TYPE_DOUBLE : TYPE_STRING;
            }
        }
    }

    internal class ConjunctionNode : XPathSyntaxTreeNode
    {
        private int conjunction;

        private XPathSyntaxTreeNode child1;

        private XPathSyntaxTreeNode child2;

        public const int OR = 0;

        public const int AND = 1;

        public ConjunctionNode(int conjunction, XPathSyntaxTreeNode child1, XPathSyntaxTreeNode child2)
        {
            this.conjunction = conjunction;
            this.child1 = child1;
            this.child2 = child2;
        }

        public override bool Evaluate(QName element, XMLAttributes attributes, NamespaceContext nsContext)
        {
            bool lhs = child1.Evaluate(element, attributes, nsContext);
            bool rhs = child2.Evaluate(element, attributes, nsContext);
            if (conjunction == OR) {
                return lhs || rhs;
            } else {
                return lhs && rhs;
            }
        }
    }

    internal class AttrNode : XPathSyntaxTreeNode
    {
        private QName name;

        public AttrNode(QName name)
        {
            this.name = name;
        }

        public override bool Evaluate(QName element, XMLAttributes attributes, NamespaceContext nsContext)
        {
            string attrValue = attributes.GetValue(name.uri, name.localpart);
            if (attrValue == null || attrValue.Length == 0) {
                return false;
            }
            return true;
        }

        public override object GetValue(XMLAttributes attributes, NamespaceContext nsContext)
        {
            string attrValue = attributes.GetValue(name.uri, name.localpart);
            if (attrValue == null) {
                throw new XPathException("Attribute value is null");
            }
            return attrValue;
        }

        public override int Type
        {
            get
            {
                return TYPE_UNTYPED;
            }
        }
    }

    internal class CompNode : XPathSyntaxTreeNode
    {
        private int comp;

        private XPathSyntaxTreeNode child1;

        private XPathSyntaxTreeNode child2;

        public const int EQ = 0;

        public const int NE = 1;

        public const int LT = 2;

        public const int GT = 3;

        public const int LE = 4;

        public const int GE = 5;

        public CompNode(int comp, XPathSyntaxTreeNode child1, XPathSyntaxTreeNode child2)
        {
            this.comp = comp;
            this.child1 = child1;
            this.child2 = child2;
        }

        public override bool Evaluate(QName element, XMLAttributes attributes, NamespaceContext nsContext)
        {
            int type1 = child1.Type;
            int type2 = child2.Type;
            object obj1, obj2;
            XSSimpleTypeDecl simpleType;

            if (type1 == TYPE_UNTYPED && type2 == TYPE_DOUBLE) {
                // attribute and numeral
                string attrValue = child1.GetValue(attributes, nsContext).ToString();
                simpleType = (XSSimpleTypeDecl) dvFactory.GetBuiltInType("double");
                //cast the attribute value into double as per the XPath 2.0 general comparison rules
                obj1 = simpleType.Validate(attrValue, null, null);
                obj2 = child2.GetValue(attributes, nsContext);
                return DataMatcher.CompareActualValues(obj1, obj2, comp, simpleType);

            } else if (type1 == TYPE_UNTYPED && type2 == TYPE_STRING) {
                // attribute and string
                string attrValue = child1.GetValue(attributes, nsContext).ToString();
                simpleType = (XSSimpleTypeDecl) dvFactory.GetBuiltInType("string");
                //cast the attribute value into string as per the XPath 2.0 general comparison rules
                obj1 = simpleType.Validate(attrValue, null, null);
                obj2 = child2.GetValue(attributes, nsContext);
                return DataMatcher.CompareActualValues(obj1, obj2, comp, simpleType);

            } else if (type1 == TYPE_DOUBLE && type2 == TYPE_UNTYPED) {
                // numeral and attribute
                string attrValue = child2.GetValue(attributes, nsContext).ToString();
                simpleType = (XSSimpleTypeDecl) dvFactory.GetBuiltInType("double");
                obj1 = child1.GetValue(attributes, nsContext);
                //cast the attribute value into double as per the XPath 2.0 general comparison rules
                obj2 = simpleType.Validate(attrValue, null, null);
                return DataMatcher.CompareActualValues(obj1, obj2, comp, simpleType);

            } else if (type1 == TYPE_STRING && type2 == TYPE_UNTYPED) {
                // string and attribute
                string attrValue = child2.GetValue(attributes, nsContext).ToString();
                simpleType = (XSSimpleTypeDecl) dvFactory.GetBuiltInType("string");
                obj1 = child1.GetValue(attributes, nsContext);
                //cast the attribute value into string as per the XPath 2.0 general comparison rules
                obj2 = simpleType.Validate(attrValue, null, null);
                return DataMatcher.CompareActualValues(obj1, obj2, comp, simpleType);

            } else if (type1 == TYPE_UNTYPED && type2 == TYPE_UNTYPED) {
                // attr and attr
                string attrVal1 = child1.GetValue(attributes, nsContext).ToString();
                string attrVal2 = child2.GetValue(attributes, nsContext).ToString();
                simpleType = (XSSimpleTypeDecl) dvFactory.GetBuiltInType("string");
                //cast the both attribute values into string as per the XPath 2.0 general comparison rules
                obj1 = simpleType.Validate(attrVal1, null, null);
                obj2 = simpleType.Validate(attrVal2, null, null);
                return DataMatcher.CompareActualValues(obj1, obj2, comp, simpleType);

            } else if (type1 == TYPE_UNTYPED && type2 == TYPE_OTHER) {
                // attr and cast expr
                string attrVal = child1.GetValue(attributes, nsContext).ToString();

                simpleType = (XSSimpleTypeDecl)child2.SimpleType;
                if (simpleType == null) {
                    throw new XPathException("Casted type is not a built-in type");
                }
                //try to cast the attribute value into the type of the cast expression
                obj1 = simpleType.Validate(attrVal, null, null);
                obj2 = child2.GetValue(attributes, nsContext);
                return DataMatcher.CompareActualValues(obj1, obj2, comp, simpleType);

            } else if (type1 == TYPE_OTHER && type2 == TYPE_UNTYPED) {
                // cast expr and attr
                string attrVal = child2.GetValue(attributes, nsContext).ToString();

                simpleType = (XSSimpleTypeDecl)child1.SimpleType;
                if (simpleType == null) {
                    throw new XPathException("Casted type is not a built-in type");
                }
                obj1 = child1.GetValue(attributes, nsContext);
                //try to cast the attribute value into the type of the cast expression
                obj2 = simpleType.Validate(attrVal, null, null);
                return DataMatcher.CompareActualValues(obj1, obj2, comp, simpleType);

            } else if (type1 == TYPE_OTHER && type2 == TYPE_OTHER) {
                //cast expr and cast expr
                simpleType = (XSSimpleTypeDecl)child1.SimpleType;
                if (simpleType == null) {
                    throw new XPathException("Casted type is not a built-in type");
                }
                short dt1 = simpleType.BuiltInKind;

                simpleType = (XSSimpleTypeDecl)child2.SimpleType;
                if (simpleType == null) {
                    throw new XPathException("Casted type is not a built-in type");
                }
                short dt2 = simpleType.BuiltInKind;

                // check whether the two types are comparable
                if (DataMatcher.IsComparable(dt1, dt2, null, null)) {
                    obj1 = simpleType.Validate(child1.GetValue(attributes, nsContext), null, null);
                    obj2 = child2.GetValue(attributes, nsContext);
                    return DataMatcher.CompareActualValues(obj1, obj2, comp, simpleType);
                } else {
                    throw new XPathException("Invalid comparison between incompatible types");
                }

            } else if (type1 == TYPE_DOUBLE && type2 == TYPE_DOUBLE) {
                // numeric and numeric
                obj1 = child1.GetValue(attributes, nsContext);
                obj2 = child2.GetValue(attributes, nsContext);
                simpleType = (XSSimpleTypeDecl) dvFactory.GetBuiltInType("double");
                return DataMatcher.CompareActualValues(obj1, obj2, comp, simpleType);

            } else if (type1 == TYPE_STRING && type2 == TYPE_STRING) {
                // string and string
                obj1 = child1.GetValue(attributes, nsContext);
                obj2 = child2.GetValue(attributes, nsContext);
                simpleType = (XSSimpleTypeDecl) dvFactory.GetBuiltInType("string");
                return DataMatcher.CompareActualValues(obj1, obj2, comp, simpleType);

            } else {
                throw new XPathException("Invalid comparison");
            }
        }
    }

    internal class CastNode : XPathSyntaxTreeNode
    {
        private XSSimpleType castedType;

        private XPathSyntaxTreeNode child;

        public CastNode(XPathSyntaxTreeNode child, QName type)
        {
            this.child = child;
            if (!XMLConstants.W3C_XML_SCHEMA_NS_URI.Equals(type.uri, StringComparison.Ordinal)) {
                throw new XPathException("Casted type is not a built-in type");
            }
            castedType = dvFactory.GetBuiltInType(type.localpart);
            if (castedType == null) {
                throw new XPathException("Casted type is not a built-in type");
            }
        }

        public override bool Evaluate(QName element, XMLAttributes attributes, NamespaceContext nsContext)
        {
            object obj = GetValue(attributes, nsContext);
            // Implement XPath fn:boolean() function:
            // If $arg is the empty sequence, fn:boolean returns false.
            // TODO: how is this checked?
            if (obj == null) {
                return false;
            }
            // If $arg is a sequence whose first item is a node, fn:boolean returns true.
            // TODO: how to implement this?
            // If $arg is a singleton value of type xs:boolean or a derived from xs:boolean, fn:boolean returns $arg.
            if (obj is bool) {
                return ((bool?)obj).Value;
            }
            // If $arg is a singleton value of type xs:string or a type derived from xs:string, xs:anyURI or a type derived from xs:anyURI or xs:untypedAtomic, fn:boolean returns false if the operand value has zero length; otherwise it returns true.
            if (obj is string) {
                return ((string)obj).Length > 0;
            }
            // If $arg is a singleton value of any numeric type or a type derived from a numeric type, fn:boolean returns false if the operand value is NaN or is numerically equal to zero; otherwise it returns true.
            // TODO: should check type and handle different numeric types differntly
            if (obj is double) {
                return ((double?)obj).Value != 0;
            }
            // In all other cases, fn:boolean raises a type error [err:FORG0006].
            // TODO: need to distinguish between node (true) and other simple types (false).
            return true;
        }

        public override object GetValue(XMLAttributes attributes, NamespaceContext nsContext)
        {
            XSSimpleType type = SimpleType;

            object obj;
            if (child.Type == TYPE_UNTYPED) {
                //attribute cast
                string attrValue = child.GetValue(attributes, nsContext).ToString();
                obj = type.Validate(attrValue, null, null);
            } else {
                //literal cast (perform using the string value of the literal node)
                obj = type.Validate(child.StringValue, null, null);
            }

            //Workaround (this is here because double validator can only validate double values)
            if (type.Numeric) {
               obj = dvFactory.GetBuiltInType("double").Validate(obj, null, null);
            }
            return obj;
        }

        public override XSSimpleType SimpleType
        {
            get
            {
                return castedType;
            }
        }

        public override int Type
        {
            get
            {
                if (castedType.Numeric) {
                    return TYPE_DOUBLE;
                } else if (castedType.Name.Equals("string", StringComparison.Ordinal)) {
                    return TYPE_STRING;
                } else {
                    return TYPE_OTHER;
                }
            }
        }
    }

    internal class FunctionNode : XPathSyntaxTreeNode
    {
        private QName name;

        private XPathSyntaxTreeNode child;

        public FunctionNode(QName name, XPathSyntaxTreeNode child)
        {
            if (!"not".Equals(name.localpart, StringComparison.Ordinal) || !"http://www.w3.org/2005/xpath-functions".Equals(name.uri, StringComparison.Ordinal)) {
                throw new XPathException("Only support fn:not function.");
            }
            this.name = name;
            this.child = child;
        }

        public override bool Evaluate(QName element, XMLAttributes attributes, NamespaceContext nsContext)
        {
            return !child.Evaluate(element, attributes, nsContext);
        }

        public virtual string GetValue(QName element, XMLAttributes attributes)
        {
            return null;
        }
    }

    internal class DataMatcher
    {
        public static bool CompareActualValues(object value1, object value2, int comparator, XSSimpleTypeDecl type)
        {

            TypeValidator typeValidator = type.TypeValidator;
            short ordered = type.Ordered;

            if (ordered == XSSimpleTypeDefinitionConstants.ORDERED_FALSE) {
                //if the type is not ordered then only equality can be tested. delegate the test to the type.
                if (comparator == CompNode.EQ) {
                    return type.IsEqual(value1, value2);
                }
                else if (comparator == CompNode.NE) {
                    return !type.IsEqual(value1, value2);
                }
                else {
                    //only equality can be tested upon unordered types
                    return false;
                }
            }

            //if the type is ordered then the corresponding TypeValidator should know how to compare the values
            switch (comparator) {
               case CompNode.EQ: return typeValidator.Compare(value1, value2) == 0;
               case CompNode.NE: return typeValidator.Compare(value1, value2) != 0;
               case CompNode.GT: return typeValidator.Compare(value1, value2) > 0;
               case CompNode.GE: return typeValidator.Compare(value1, value2) >= 0;
               case CompNode.LT: return typeValidator.Compare(value1, value2) < 0;
               case CompNode.LE: return typeValidator.Compare(value1, value2) <= 0;
            }

            return false;
        }

        /// <summary>
        /// Checks whether two specified data types are comparable. The types passed
        /// into this method should be defined in XSConstants as *_DT values.
        /// </summary>
        public static bool IsComparable(short type1, short type2, ShortList typeList1, ShortList typeList2)
        {

            short primitiveType1 = ConvertToPrimitiveKind(type1);
            short primitiveType2 = ConvertToPrimitiveKind(type2);

            if (primitiveType1 != primitiveType2) {
                return (primitiveType1 == XSConstants.ANYSIMPLETYPE_DT && primitiveType2 == XSConstants.STRING_DT ||
                        primitiveType1 == XSConstants.STRING_DT && primitiveType2 == XSConstants.ANYSIMPLETYPE_DT);
            }
            else if (primitiveType1 == XSConstants.LIST_DT || primitiveType1 == XSConstants.LISTOFUNION_DT) {
                int typeList1Length = typeList1 != null ? typeList1.Length : 0;
                int typeList2Length = typeList2 != null ? typeList2.Length : 0;
                if (typeList1Length != typeList2Length) {
                    return false;
                }
                for (int i = 0; i < typeList1Length; ++i) {
                    short primitiveItem1 = ConvertToPrimitiveKind(typeList1.Item(i));
                    short primitiveItem2 = ConvertToPrimitiveKind(typeList2.Item(i));
                    if (primitiveItem1 != primitiveItem2) {
                        if (primitiveItem1 == XSConstants.ANYSIMPLETYPE_DT && primitiveItem2 == XSConstants.STRING_DT ||
                                primitiveItem1 == XSConstants.STRING_DT && primitiveItem2 == XSConstants.ANYSIMPLETYPE_DT) {
                            continue;
                        }
                        return false;
                    }
                }
            }
            return true;
        }

        private static short ConvertToPrimitiveKind(short valueType)
        {
            //Primitive data types
            if (valueType <= XSConstants.NOTATION_DT) {
                return valueType;
            }
            // Types derived from string
            if (valueType <= XSConstants.ENTITY_DT) {
                return XSConstants.STRING_DT;
            }
            // Types derived from decimal
            if (valueType <= XSConstants.POSITIVEINTEGER_DT) {
                return XSConstants.DECIMAL_DT;
            }
            // Other types
            return valueType;
        }
    }
}
