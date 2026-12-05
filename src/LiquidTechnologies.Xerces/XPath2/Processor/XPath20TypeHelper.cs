/*******************************************************************************
 * Copyright (c) 2010 Mukul Gandhi, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Mukul Gandhi - initial API and implementation
 *     Mukul Gandhi - bug 323900 - improving computing the typed value of element and attribute nodes, where the 
 *                                 schema type of nodes are simple, with varieties 'list' and 'union'.
 *     Mukul Gandhi - bug 343224 - allow user defined simpleType definitions to be available in in-scope schema types 
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/XPath20TypeHelper.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Processor
{
    public class XPath20TypeHelper
    {
        // XPath engine specific constants to support new built-in types,
        // introduced in XML Schema 1.1.
        public static short DAYTIMEDURATION_DT = -100;

        public static short YEARMONTHDURATION_DT = -101;

        /*
        * Get Xerces "schema type" short code, given a type definition instance object.
        * Eclipse XPath 2.0 engine uses few custom type 'short codes', to support
        * XML Schema 1.1.
        */
        public static short GetXSDTypeShortCode(XSTypeDefinition typeDef)
        {

            // xsd type "short code" initializer
            short typeCode = -100;
            bool xs11Types = false;

            if ("dayTimeDuration".Equals(typeDef.Name, StringComparison.Ordinal)) {
                typeCode = DAYTIMEDURATION_DT;
                xs11Types = true;
            }
            else if ("yearMonthDuration".Equals(typeDef.Name, StringComparison.Ordinal)) {
                typeCode = YEARMONTHDURATION_DT;
                xs11Types = true;
            }

            return (xs11Types ? typeCode : ((XSSimpleTypeDefinition) typeDef).BuiltInKind);
        }

        // getXSDTypeShortCode
        
        
        /*
        * Determine if a "string value" is valid for a given simpleType definition.
        */
        public static bool IsValueValidForSimpleType(string value, XSSimpleType simplType)
        {

            bool isValueValid = true;

            try {
                ValidatedInfo validatedInfo = new ValidatedInfo();
                ValidationState validationState = new ValidationState();
                validationState.TypeValidatorHelper = TypeValidatorHelper.GetInstance(Constants.SCHEMA_VERSION_1_1);
                // attempt to validate the value with the simpleType
                simplType.Validate(value, validationState, validatedInfo);
            }
            catch (InvalidDatatypeValueException){
                isValueValid = false;
            }

            return isValueValid;
        }

        // isValueValidForSimpleType
    }
}
