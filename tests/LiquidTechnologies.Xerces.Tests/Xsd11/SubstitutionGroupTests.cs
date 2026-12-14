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
// Ported to C# by Liquid Technologies from the Apache Xerces-J XML Schema 1.1 tests
// (org/apache/xerces/tests/SubstitutionGroupTests.java, xml-schema-1.1-tests commit c4710e26).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.XPath2.Tests.JUnit;

namespace LiquidTechnologies.Xerces.Tests.Xsd11
{
    using Schema = LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation.Schema;

    public class SubstitutionGroupTests : XercesAbstractTestCase
    {
        public SubstitutionGroupTests(string name) : base(name)
        {
        }

        public virtual void TestSubstitutionGroup1()
        {
            string xmlfile = fDataDir+"/roger/substitutionGroup/transit.xml";
            string schemapath = fDataDir+"/roger/substitutionGroup/transit.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }
    }
}
