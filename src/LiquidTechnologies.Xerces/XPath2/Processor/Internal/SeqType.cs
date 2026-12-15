/*******************************************************************************
 * Copyright (c) 2005, 2009 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Jesper Steen Moeller - bug 285145 - don't silently allow empty sequences always
 *     Jesper Steen Moeller - bug 297707 - Missing the empty-sequence() type
 *     David Carver - bug 298267 - Correctly handle instof with elements.
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/SeqType.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Ast;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>represents a Sequence types used for matching expected arguments of functions</summary>
    public class SeqType
    {
        public const int OCC_NONE = 0;

        public const int OCC_STAR = 1;

        public const int OCC_PLUS = 2;

        public const int OCC_QMARK = 3;

        public const int OCC_EMPTY = 4;

        /// <summary>Path to w3.org XML Schema specification.</summary>
        public static readonly string XML_SCHEMA_NS = "http://www.w3.org/2001/XMLSchema";

        private static readonly QName ANY_ATOMIC_TYPE = new QName("xs",
			"anyAtomicType", XML_SCHEMA_NS);

        private AnyType anytype = null;

        private int occ;

        private Type typeClass = null;

        private QName nodeName = null;

        private bool wild = false;

        /// <summary>sequence type</summary>
        /// <param name="t">is any type</param>
        /// <param name="occ">is an integer in the sequence.</param>
        public SeqType(AnyType t, int occ)
        {
            anytype = t;
            this.occ = occ;

            if (t != null)
                typeClass = t.GetType();
            else
                typeClass = null;
        }

        // XXX hack to represent AnyNode...
        /// <param name="occ">is an integer in the sequence.</param>
        public SeqType(int occ) : this((AnyType) null, occ)
        {


            typeClass = typeof(NodeType);
        }

        /// <param name="type_class">is a class which represents the expected type</param>
        /// <param name="occ">is an integer in the sequence.</param>
        public SeqType(Type type_class, int occ) : this((AnyType) null, occ)
        {


            this.typeClass = type_class;
        }

        /// <param name="st">is a sequence type.</param>
        /// <param name="sc">is a static context.</param>
        public SeqType(SequenceType st, StaticContext sc, ResultSequence rs)
        {

            // convert occurrence
            switch (st.Occurrence()) {
            case SequenceType.EMPTY:
                occ = OCC_EMPTY;
                return;

            case SequenceType.NONE:
                occ = OCC_NONE;
                break;

            case SequenceType.QUESTION:
                occ = OCC_QMARK;
                break;

            case SequenceType.STAR:
                occ = OCC_STAR;
                break;

            case SequenceType.PLUS:
                occ = OCC_PLUS;
                break;

            default:
                JavaAssert.Assert(false);
                break; // PORT: Java falls out of the switch
            }

            // figure out the item is
            ItemType item = st.Item_type();
            KindTest ktest = null;
            switch (item.Type()) {
            case ItemType.ITEM:
                typeClass = typeof(AnyType);
                return;

                // XXX IMPLEMENT THIS
            case ItemType.QNAME:
                AnyAtomicType aat = sc.Make_atomic(item.Qname());

                JavaAssert.Assert(aat != null);
                anytype = aat;
                if (item.Qname().Equals(ANY_ATOMIC_TYPE)) {
                    typeClass = typeof(AnyAtomicType);
                } else {
                    typeClass = anytype.GetType();
                }
                return;

            case ItemType.KINDTEST:
                ktest = item.Kind_test();
                break;

            }

            if (ktest == null) {
                return;
            }

            typeClass = ktest.XDMClassType;
            anytype = ktest.CreateTestType(rs);
            nodeName = ktest.Name();
            wild = ktest.IsWild;
        }

        /// <param name="t">is an any type.</param>
        public SeqType(AnyType t) : this(t, OCC_NONE)
        {
        }

        /// <returns>an integer.</returns>
        public virtual int Occurence()
        {
            return occ;
        }

        /// <returns>a type.</returns>
        public virtual AnyType Type()
        {
            return anytype;
        }

        /// <summary>matches args</summary>
        /// <param name="args">is a result sequence</param>
        /// <exception cref="a">dynamic error</exception>
        /// <returns>a result sequence</returns>
        public virtual ResultSequence Match(ResultSequence args)
        {

            int occurrence = Occurence();

            // Check for empty sequence first
            if (occurrence == OCC_EMPTY && !args.Empty()) {
                throw new DynamicError(TypeError.Invalid_type(null));
            }

            int arg_count = 0;

            for (Iterator i = args.Iterator(); i.HasNext();) {
                AnyType arg = (AnyType) i.Next();

                // make sure all args are the same type as expected type
                if (!(typeClass.IsInstance(arg))) {
                    throw new DynamicError(TypeError.Invalid_type(null));
                }

                if (anytype != null) {
                    if ((nodeName != null || wild) && arg is NodeType) {
                        NodeType nodeType = (NodeType) arg;
                        Node node = nodeType.Node_value();
                        Node lnode = ((NodeType) anytype).Node_value();
                        if (lnode == null) {
                            //throw new DynamicError(TypeError.invalid_type(null));
                            continue;
                        }
                        if (!lnode.IsEqualNode(node)) {
                            //throw new DynamicError(TypeError.invalid_type(null));
                            continue;
                        }
                    }
                }

                arg_count++;

            }

            switch (occurrence) {
            case OCC_NONE:
                if (arg_count != 1) {
                    throw new DynamicError(TypeError.Invalid_type(null));
                }
                break;

            case OCC_PLUS:
                if (arg_count == 0) {
                    throw new DynamicError(TypeError.Invalid_type(null));
                }
                break;

            case OCC_STAR:
                break;

            case OCC_QMARK:
                if (arg_count > 1) {
                    throw new DynamicError(TypeError.Invalid_type(null));
                }
                break;

            default:
                JavaAssert.Assert(false);

                break; // PORT: Java falls out of the switch
            }

            return args;
        }
    }
}
