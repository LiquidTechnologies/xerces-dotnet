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
// (org/apache/xerces/jaxp/validation/AbstractXMLSchema.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Xni.Grammars;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary>Abstract implementation of Schema for W3C XML Schemas.</summary>
    internal abstract class AbstractXMLSchema : Schema, XSGrammarPoolContainer
    {
        /// <summary>
        /// Map containing the initial values of features for
        /// validators created using this grammar pool container.
        /// </summary>
        private readonly Hashtable fFeatures;

        private readonly string fXSDVersion;

        public AbstractXMLSchema(string xsdVersion)
        {
            fFeatures = new Hashtable();
            fXSDVersion = xsdVersion;
        }

        /*
        * Schema methods
        */
        
        /*
        * @see javax.xml.validation.Schema#newValidator()
        */
        public sealed override Validator NewValidator()
        {
            return new ValidatorImpl(this);
        }

        /*
        * @see javax.xml.validation.Schema#newValidatorHandler()
        */
        public sealed override ValidatorHandler NewValidatorHandler()
        {
            return new ValidatorHandlerImpl(this);
        }

        /*
        * XSGrammarPoolContainer methods
        */
        /// <summary>
        /// Returns the initial value of a feature for validators created
        /// using this grammar pool container or null if the validators
        /// should use the default value.
        /// </summary>
        public bool? GetFeature(string featureId)
        {
            return (bool?) fFeatures[featureId];
        }

        /// <summary>Returns the XML Schema Version</summary>
        public string XMLSchemaVersion
        {
            get
            {
                return fXSDVersion;
            }
        }

        /*
        * Other methods
        */
        internal void SetFeature(string featureId, bool state)
        {
            fFeatures[featureId] = state ? true : false;
        }

        // PORT: XSGrammarPoolContainer member implemented by subclasses (Java leaves it undeclared).
        public abstract XMLGrammarPool GrammarPool { get; }

        // PORT: XSGrammarPoolContainer member implemented by subclasses (Java leaves it undeclared).
        public abstract bool IsFullyComposed { get; }
    }
}
