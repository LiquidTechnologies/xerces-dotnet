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
// (org/eclipse/wst/xml/xpath2/processor/testsuite/userdefined/XercesUserDefined.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Userdefined
{
    public class XercesUserDefined : CtrType
    {
        private XSObject typeInfo;

        #pragma warning disable CS0649 // PORT: never assigned, kept from Java
        private string value;
        #pragma warning restore CS0649

        public XercesUserDefined(XSObject typeInfo)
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

            rs.Add(new XSString(aat.String_value()));

            return rs;
        }

        public override string String_type()
        {
            return null;
        }

        public override string String_value()
        {
            return value;
        }

        public override string Type_name()
        {
            return typeInfo.Name;
        }
    }
}
