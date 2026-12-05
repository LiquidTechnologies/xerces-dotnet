/*******************************************************************************
 * Copyright (c) 2009 Standards for Technology in Automotive Retail and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     David Carver (STAR) - initial API and implementation 
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/testsuite/userdefined/XercesIntegerUserDefined.java, xercesj/xpath20 commit be006f92).

using System;
using System.Numerics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Userdefined
{
    public class XercesIntegerUserDefined : XSInteger
    {
        private XSObject typeInfo;

        public XercesIntegerUserDefined(BigInteger x) : base(x)
        {
        }

        public XercesIntegerUserDefined(XSObject typeInfo)
        {
            this.typeInfo = typeInfo;
        }

        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
                return rs;


            //AnyAtomicType aat = (AnyAtomicType) arg.first();
            AnyType aat = arg.First();

            XSSimpleTypeDefinition simpletype = (XSSimpleTypeDefinition) typeInfo;
            if (simpletype != null) {
                if (simpletype.IsDefinedFacet(XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE)) {
                    string minValue = simpletype.GetLexicalFacetValue(XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE);
                    int iminValue = JavaInteger.ParseInt(minValue);
                    int actualValue = JavaInteger.ParseInt(aat.String_value());

                    if (actualValue < iminValue) {
                        throw DynamicError.InvalidForCastConstructor();
                    }
                }

                if (simpletype.IsDefinedFacet(XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE)) {
                    string maxValue = simpletype.GetLexicalFacetValue(XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE);
                    int imaxValue = JavaInteger.ParseInt(maxValue);
                    int actualValue = JavaInteger.ParseInt(aat.String_value());
                    if (actualValue > imaxValue) {
                        throw DynamicError.InvalidForCastConstructor();
                    }
                }
            }

            rs.Add(new XercesIntegerUserDefined(JavaBigInteger.Parse(aat.String_value())));

            return rs;
        }

        public override string Type_name()
        {
            return typeInfo.Name;
        }
    }
}
