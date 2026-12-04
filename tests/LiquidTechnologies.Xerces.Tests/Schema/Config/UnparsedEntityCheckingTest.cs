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
// (schema/config/UnparsedEntityCheckingTest.java, commit d1046958).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Tests.Schema.Config
{
    [TestFixture]
    public class UnparsedEntityCheckingTest : BaseTest
    {
        public const string UNDECLARED_ENTITY = "UndeclaredEntity";

        protected internal override string XMLDocument
        {
            get
            {
                return "unparsedEntity.xml";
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
                return new string[] { UNDECLARED_ENTITY };
            }
        }


        [Test]
        public void TestDefaultValid()
        {
            ValidateDocument();
            CheckDefault();
        }

        [Test]
        public void TestSetFalseValid()
        {
            fValidator.SetFeature(UNPARSED_ENTITY_CHECKING, false);
            ValidateDocument();
            CheckDefault();
        }

        [Test]
        public void TestSetTrueValid()
        {
            fValidator.SetFeature(UNPARSED_ENTITY_CHECKING, true);
            ValidateDocument();
            CheckDefault();
        }

        [Test]
        public void TestDefaultInvalid()
        {
            ((PSVIElementNSImpl) fRootNode).SetAttributeNS(null,
                    "unparsedEntityAttr", "invalid");
            ValidateDocument();
            CheckInvalid();
        }

        [Test]
        public void TestSetFalseInvalid()
        {
            ((PSVIElementNSImpl) fRootNode).SetAttributeNS(null,
                    "unparsedEntityAttr", "invalid");
            fValidator.SetFeature(UNPARSED_ENTITY_CHECKING, false);
            ValidateDocument();
            CheckDefault();
        }

        [Test]
        public void TestSetTrueInvalid()
        {
            ((PSVIElementNSImpl) fRootNode).SetAttributeNS(null,
                    "unparsedEntityAttr", "invalid");
            fValidator.SetFeature(UNPARSED_ENTITY_CHECKING, true);
            ValidateDocument();
            CheckInvalid();
        }

        private void CheckDefault()
        {
            AssertNoError(UNDECLARED_ENTITY);
            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, fRootNode.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, fRootNode
                    .ValidationAttempted);
            AssertElementName("A", fRootNode.ElementDeclaration.Name);
            AssertTypeName("X", fRootNode.TypeDefinition.Name);
        }

        private void CheckInvalid()
        {
            AssertError(UNDECLARED_ENTITY);
            AssertValidity(ItemPSVIConstants.VALIDITY_INVALID, fRootNode.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, fRootNode
                    .ValidationAttempted);
            AssertElementName("A", fRootNode.ElementDeclaration.Name);
            AssertTypeName("X", fRootNode.TypeDefinition.Name);
        }
    }
}
