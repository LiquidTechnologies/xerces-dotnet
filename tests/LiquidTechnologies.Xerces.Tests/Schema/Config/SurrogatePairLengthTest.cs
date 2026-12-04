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
// (schema/config/SurrogatePairLengthTest.java, commit d1046958).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Tests.Schema.Config
{
    [TestFixture]
    public class SurrogatePairLengthTest : BaseTest
    {
        private string originalProperty;

        public override void SetUp()
        {
            originalProperty = JavaSystem.GetProperty(
                "org.apache.xerces.impl.dv.xs.useCodePointCountForStringLength");
            JavaSystem.SetProperty(
                "org.apache.xerces.impl.dv.xs.useCodePointCountForStringLength", "true");
            // PORT: TypeValidator reads the property once, when the class is first used, so Xerces-J's
            // build runs this test in its own JVM. In a shared test process an earlier test has already
            // loaded TypeValidator; then the test is ignored (run it alone, e.g. with
            // --filter FullyQualifiedName~SurrogatePairLengthTest).
            if (!UsesCodePointCount()) {
                RestoreProperty();
                Assert.Ignore("TypeValidator was loaded before the property was set: run this fixture on its own.");
            }
            base.SetUp();
        }

        private static bool UsesCodePointCount()
        {
            System.Reflection.FieldInfo field = typeof(LiquidTechnologies.Xerces.Impl.Dv.Xs.TypeValidator).GetField(
                "USE_CODE_POINT_COUNT_FOR_STRING_LENGTH",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            return (bool) field.GetValue(null);
        }

        private void RestoreProperty()
        {
            if (originalProperty != null) {
                JavaSystem.SetProperty(
                    "org.apache.xerces.impl.dv.xs.useCodePointCountForStringLength",
                    originalProperty);
            } else {
                JavaSystem.ClearProperty(
                    "org.apache.xerces.impl.dv.xs.useCodePointCountForStringLength");
            }
        }

        public override void TearDown()
        {
            if (originalProperty != null) {
                JavaSystem.SetProperty(
                    "org.apache.xerces.impl.dv.xs.useCodePointCountForStringLength",
                    originalProperty);
            } else {
                JavaSystem.ClearProperty(
                    "org.apache.xerces.impl.dv.xs.useCodePointCountForStringLength");
            }
            base.TearDown();
        }

        protected internal override string XMLDocument
        {
            get
            {
                return "surrogate.xml";
            }
        }

        protected internal override string SchemaFile
        {
            get
            {
                return "surrogate.xsd";
            }
        }

        protected internal override string[] RelevantErrorIDs
        {
            get
            {
                return new string[] { "cvc-length-valid" };
            }
        }


        [Test]
        public void TestSetTrue()
        {
            ValidateDocument();
            CheckValidResult();
        }

        private void CheckValidResult()
        {
            AssertNoError("cvc-length-valid");

            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, fRootNode.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, fRootNode
                    .ValidationAttempted);
            AssertElementName("root", fRootNode.ElementDeclaration.Name);

            ElementPSVI child = base.GetChild(1);
            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, child.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, child
                    .ValidationAttempted);
            AssertElementName("e1", child.ElementDeclaration.Name);
            AssertTypeName("length", child.TypeDefinition.Name);

            child = base.GetChild(2);
            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, child.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, child
                    .ValidationAttempted);
            AssertElementName("e2", child.ElementDeclaration.Name);
            AssertTypeName("length", child.TypeDefinition.Name);
        }
    }
}
