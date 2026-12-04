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
// (schema/config/UseGrammarPoolOnly_True_Test.java, commit d1046958).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Tests.Schema.Config
{
    [TestFixture]
    public class UseGrammarPoolOnly_True_Test : BaseTest
    {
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

        protected internal override bool UseGrammarPoolOnly
        {
            get
            {
                return true;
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

            AssertValidity(ItemPSVIConstants.VALIDITY_NOTKNOWN, fRootNode.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_PARTIAL, fRootNode
                    .ValidationAttempted);
            AssertElementNull(fRootNode.ElementDeclaration);
            AssertAnyType(fRootNode.TypeDefinition);
        }
    }
}
