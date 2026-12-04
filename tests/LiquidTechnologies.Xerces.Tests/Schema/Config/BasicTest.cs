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
// (schema/config/BasicTest.java, commit d1046958).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Tests.Schema.Config
{
    [TestFixture]
    public class BasicTest : BaseTest
    {
        protected internal override string XMLDocument
        {
            get
            {
                return "base.xml";
            }
        }

        protected internal override string SchemaFile
        {
            get
            {
                return "base.xsd";
            }
        }


        [Test]
        public void TestSimpleValidation()
        {
            try {
                ValidateDocument();
            } catch (Exception e) {
                Assert.Fail("Validation failed: " + e.Message);
            }
            DoValidityAsserts();
        }

        [Test]
        public void TestSimpleValidationWithTrivialXSIType()
        {
            ((PSVIElementNSImpl) fRootNode).SetAttributeNS(
                    "http://www.w3.org/2001/XMLSchema-instance", "type", "X");
            try {
                ValidateDocument();
            } catch (Exception e) {
                Assert.Fail("Validation failed: " + e.Message);
            }
            DoValidityAsserts();
        }

        private void DoValidityAsserts()
        {
            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, fRootNode.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, fRootNode
                    .ValidationAttempted);
            AssertElementName("A", fRootNode.ElementDeclaration.Name);
            AssertElementNamespaceNull(fRootNode.ElementDeclaration
                    .Namespace);
            AssertTypeName("X", fRootNode.TypeDefinition.Name);
            AssertTypeNamespaceNull(fRootNode.TypeDefinition.Namespace);
        }
    }
}
