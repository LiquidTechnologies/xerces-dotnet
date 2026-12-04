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
// (xni/parser/NonValidatingParserConfiguration.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dtd;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Samples.Xni.Parser
{
    /// <summary>Non-validating parser configuration.</summary>
    /// <seealso cref="XMLComponent"/>
    /// <seealso cref="XMLParserConfiguration"/>
    public class NonValidatingParserConfiguration : StandardParserConfiguration
    {
        //
        // Data
        //
        
        // components (configurable)
        /// <summary>Namespace binder.</summary>
        protected internal new XMLNamespaceBinder fNamespaceBinder;

        //
        // Constructors
        //
        /// <summary>
        /// Constructs a document parser using the default symbol table and grammar
        /// pool or the ones specified by the application (through the properties).
        /// </summary>
        public NonValidatingParserConfiguration()
        {

            // create and register missing components
            fNamespaceBinder = new XMLNamespaceBinder();
            AddComponent(fNamespaceBinder);
        }

        // <init>()
        
        //
        // Protected methods
        //
        /// <summary>Configures the pipeline.</summary>
        protected override void ConfigurePipeline()
        {

            // REVISIT: This should be better designed. In other words, we
            //          need to figure out what is the best way for people to
            //          re-use *most* of the standard configuration but do
            //          common things such as remove a component (e.g.the
            //          validator), insert a new component (e.g. XInclude),
            //          etc... -Ac

            // setup document pipeline
            fScanner.DocumentHandler = fNamespaceBinder;
            fNamespaceBinder.DocumentHandler = fDocumentHandler;
            fNamespaceBinder.DocumentSource = fScanner;
        }

        // configurePipeline()
        
        // factory methods
        /// <summary>Create a null validator.</summary>
        protected override XMLDTDValidator CreateDTDValidator()
        {
            return null;
        }

        // createDTDValidator():XMLDTDValidator
    }
}
