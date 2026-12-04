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
// (schema/config/UseGrammarPoolOnly_False_Test.java, commit d1046958).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Tests.Schema.Config
{
    [TestFixture]
    public class UseGrammarPoolOnly_False_Test : BaseTest
    {
        private const string UNKNOWN_TYPE_ERROR = "cvc-type.1";

        private const string INVALID_DERIVATION_ERROR = "cvc-elt.4.3";

        protected internal override string XMLDocument
        {
            get
            {
                return "otherNamespace.xml";
            }
        }

        protected internal override string SchemaFile
        {
            get
            {
                return "base.xsd";
            }
        }

        protected internal override string[] RelevantErrorIDs
        {
            get
            {
                return new string[] { UNKNOWN_TYPE_ERROR, INVALID_DERIVATION_ERROR };
            }
        }

        protected internal override bool UseGrammarPoolOnly
        {
            get
            {
                return false;
            }
        }


        /// <summary>
        /// The purpose of this test is to check if setting the USE_GRAMMAR_POOL_ONLY
        /// feature to true causes external schemas to not be read. This
        /// functionality already existed prior to adding the new schema features
        /// for Xerces 2.8.0; however, because the class that controlled it changed,
        /// this test simply ensures that the existing functionality did not disappear.
        /// -PM
        /// </summary>
        [Test]
        public void TestUsingOnlyGrammarPool()
        {
            try {
                ValidateDocument();
            }
            catch (Exception e) {
                Assert.Fail("Validation failed: " + e.Message);
            }

            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, fRootNode.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, fRootNode
                    .ValidationAttempted);
            AssertElementName("A", fRootNode.ElementDeclaration.Name);
            AssertElementNamespace("xslt.unittests", fRootNode
                    .ElementDeclaration.Namespace);
            AssertTypeName("W", fRootNode.TypeDefinition.Name);
            AssertTypeNamespace("xslt.unittests", fRootNode.TypeDefinition
                    .Namespace);
        }
    }
}
