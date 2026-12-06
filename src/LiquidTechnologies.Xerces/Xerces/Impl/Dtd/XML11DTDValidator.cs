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
// (org/apache/xerces/impl/dtd/XML11DTDValidator.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Impl.Dtd
{
    /// <summary>
    /// This allows the validator to correctlyhandle XML 1.1
    /// documents.
    /// </summary>
    public class XML11DTDValidator : XMLDTDValidator
    {
        //
        // Constants
        //
        protected internal static readonly string DTD_VALIDATOR_PROPERTY = Constants.XERCES_PROPERTY_PREFIX+Constants.DTD_VALIDATOR_PROPERTY;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public XML11DTDValidator() : base()
        {
        }

        // <init>()
        
        // overridden so that this class has access to the same
        // grammarBucket as the corresponding DTDProcessor
        // will try and use...
        public override void Reset(XMLComponentManager manager)
        {
            XMLDTDValidator curr = null;
            if((curr = (XMLDTDValidator)manager.GetProperty(DTD_VALIDATOR_PROPERTY)) != null &&
                    curr != this) {
                fGrammarBucket = curr.GrammarBucket;
            }
            base.Reset(manager);
        }

        //reset(XMLComponentManager)
        protected internal override void Init()
        {
            if(fValidation || fDynamicValidation) {
                base.Init();
                // now overwrite some entries in parent:

                try {
                    fValID       = fDatatypeValidatorFactory.GetBuiltInDV("XML11ID");
                    fValIDRef    = fDatatypeValidatorFactory.GetBuiltInDV("XML11IDREF");
                    fValIDRefs   = fDatatypeValidatorFactory.GetBuiltInDV("XML11IDREFS");
                    fValNMTOKEN  = fDatatypeValidatorFactory.GetBuiltInDV("XML11NMTOKEN");
                    fValNMTOKENS = fDatatypeValidatorFactory.GetBuiltInDV("XML11NMTOKENS");

                }
                catch (Exception e) {
                    // should never happen
                    e.PrintStackTrace(Console.Error);
                }
            }
        }

        // init()
    }
}
