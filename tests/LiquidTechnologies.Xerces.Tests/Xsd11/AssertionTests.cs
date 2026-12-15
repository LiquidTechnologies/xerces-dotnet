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
// (org/apache/xerces/tests/AssertionTests.java, xml-schema-1.1-tests commit c4710e26).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.XPath2.Tests.JUnit;

namespace LiquidTechnologies.Xerces.Tests.Xsd11
{
    using Schema = LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation.Schema;

    public class AssertionTests : XercesAbstractTestCase
    {
        public AssertionTests(string name) : base(name)
        {
        }

        public virtual void TestAssert1()
        {
            string xmlfile = fDataDir+"/assertions/test1.xml";
            string schemapath = fDataDir+"/assertions/test1.xsd";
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

        public virtual void TestAssert2()
        {
            string xmlfile = fDataDir+"/assertions/test2.xml";
            string schemapath = fDataDir+"/assertions/test2.xsd";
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

        public virtual void TestAssert3()
        {
            string xmlfile = fDataDir+"/assertions/test3.xml";
            string schemapath = fDataDir+"/assertions/test3.xsd";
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

        public virtual void TestAssert4()
        {
            string xmlfile = fDataDir+"/assertions/test4.xml";
            string schemapath = fDataDir+"/assertions/test4.xsd";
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

        public virtual void TestAssert5()
        {
            string xmlfile = fDataDir+"/assertions/test5.xml";
            string schemapath = fDataDir+"/assertions/test5.xsd";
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

        public virtual void TestAssert6()
        {
            string xmlfile = fDataDir+"/assertions/test6.xml";
            string schemapath = fDataDir+"/assertions/test6.xsd";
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

        public virtual void TestAssert7()
        {
            string xmlfile = fDataDir+"/assertions/test7.xml";
            string schemapath = fDataDir+"/assertions/test7.xsd";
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

        public virtual void TestAssert8()
        {
            string xmlfile = fDataDir+"/assertions/test8.xml";
            string schemapath = fDataDir+"/assertions/test8.xsd";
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

        public virtual void TestAssert9()
        {
            string xmlfile = fDataDir+"/assertions/test9.xml";
            string schemapath = fDataDir+"/assertions/test9.xsd";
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

        public virtual void TestAssert10()
        {
            string xmlfile = fDataDir+"/assertions/test10.xml";
            string schemapath = fDataDir+"/assertions/test10.xsd";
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

        public virtual void TestAssert11()
        {
            string xmlfile = fDataDir+"/assertions/test11.xml";
            string schemapath = fDataDir+"/assertions/test11.xsd";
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

        public virtual void TestAssert12()
        {
            string xmlfile = fDataDir+"/assertions/test12.xml";
            string schemapath = fDataDir+"/assertions/test12.xsd";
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

        public virtual void TestAssert13()
        {
            string xmlfile = fDataDir+"/assertions/test13.xml";
            string schemapath = fDataDir+"/assertions/test13.xsd";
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

        public virtual void TestAssert14()
        {
            string xmlfile = fDataDir+"/assertions/test14.xml";
            string schemapath = fDataDir+"/assertions/test14.xsd";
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

        public virtual void TestAssert15()
        {
            string xmlfile = fDataDir+"/assertions/test19.xml";
            string schemapath = fDataDir+"/assertions/test19.xsd";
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

        public virtual void TestAssert16()
        {
            string xmlfile = fDataDir+"/roger/assertions/classification/classification.xml";
            string schemapath = fDataDir+"/roger/assertions/classification/classification.xsd";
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

        public virtual void TestAssert18()
        {
            string xmlfile = fDataDir+"/roger/assertions/conditional-presence/conditional-mode-of-transportation.xml";
            string schemapath = fDataDir+"/roger/assertions/conditional-presence/conditional-mode-of-transportation.xsd";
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

        public virtual void TestAssert19()
        {
            string xmlfile = fDataDir+"/roger/assertions/even-integers/even-integers.xml";
            string schemapath = fDataDir+"/roger/assertions/even-integers/even-integers_v1.xsd";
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

        public virtual void TestAssert20()
        {
            string xmlfile = fDataDir+"/roger/assertions/even-integers/even-integers.xml";
            string schemapath = fDataDir+"/roger/assertions/even-integers/even-integers_v2.xsd";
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

        public virtual void TestAssert21()
        {
            string xmlfile = fDataDir+"/roger/assertions/meeting-time/meeting-time_v1.xml";
            string schemapath = fDataDir+"/roger/assertions/meeting-time/meeting-time_v1.xsd";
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

        public virtual void TestAssert22()
        {
            string xmlfile = fDataDir+"/roger/assertions/meeting-time/meeting-time_v2.xml";
            string schemapath = fDataDir+"/roger/assertions/meeting-time/meeting-time_v2.xsd";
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

        public virtual void TestAssert23()
        {
            string xmlfile = fDataDir+"/roger/assertions/meeting-time/meeting-time_v3.xml";
            string schemapath = fDataDir+"/roger/assertions/meeting-time/meeting-time_v3.xsd";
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

        public virtual void TestAssert24()
        {
            string xmlfile = fDataDir+"/roger/assertions/paragraph/paragraph.xml";
            string schemapath = fDataDir+"/roger/assertions/paragraph/paragraph.xsd";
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

        public virtual void TestAssert25()
        {
            string xmlfile = fDataDir+"/roger/assertions/whats-the-value-space/BarnesAndNoble.xml";
            string schemapath = fDataDir+"/roger/assertions/whats-the-value-space/BookStore.xsd";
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

        public virtual void TestAssert26()
        {
            string xmlfile = fDataDir+"/roger/assertions/whats-the-value-space/BarnesAndNoble_v2.xml";
            string schemapath = fDataDir+"/roger/assertions/whats-the-value-space/BookStore_v2.xsd";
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

        public virtual void TestAssert27()
        {
            string xmlfile = fDataDir+"/roger/assertions/whats-the-value-space/Borders.xml";
            string schemapath = fDataDir+"/roger/assertions/whats-the-value-space/BookStore.xsd";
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

        public virtual void TestAssert28()
        {
            string xmlfile = fDataDir+"/roger/assertions/auto-loan-application.xml";
            string schemapath = fDataDir+"/roger/assertions/auto-loan-application.xsd";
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

        public virtual void TestAssert29()
        {
            string xmlfile = fDataDir+"/roger/assertions/auto-loan-application-ns.xml";
            string schemapath = fDataDir+"/roger/assertions/auto-loan-application-ns.xsd";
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

        public virtual void TestAssert30()
        {
            string xmlfile = fDataDir+"/roger/assertions/election-results.xml";
            string schemapath = fDataDir+"/roger/assertions/election-results.xsd";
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

        public virtual void TestAssert31()
        {
            string xmlfile = fDataDir+"/roger/assertions/todays-activity.xml";
            string schemapath = fDataDir+"/roger/assertions/todays-activity.xsd";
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

        public virtual void TestAssert32()
        {
            string xmlfile = fDataDir+"/roger/assertions/classification.xml";
            string schemapath = fDataDir+"/roger/assertions/classification.xsd";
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

        public virtual void TestAssert33()
        {
            string xmlfile = fDataDir+"/assertions/derivation1.xml";
            string schemapath = fDataDir+"/assertions/derivation1.xsd";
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

        public virtual void TestAssert34()
        {
            string xmlfile = fDataDir+"/assertions/derivation2.xml";
            string schemapath = fDataDir+"/assertions/derivation2.xsd";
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

        public virtual void TestAssert35()
        {
            string xmlfile = fDataDir+"/assertions/test23.xml";
            string schemapath = fDataDir+"/assertions/test23.xsd";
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

        public virtual void TestAssert36()
        {
            string xmlfile = fDataDir+"/assertions/test25.xml";
            string schemapath = fDataDir+"/assertions/test25.xsd";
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

        public virtual void TestAssert37()
        {
            string xmlfile = fDataDir+"/assertions/test26.xml";
            string schemapath = fDataDir+"/assertions/test26.xsd";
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

        public virtual void TestAssert38()
        {
            string xmlfile = fDataDir+"/assertions/test27.xml";
            string schemapath = fDataDir+"/assertions/test27.xsd";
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

        public virtual void TestAssert39()
        {
            string xmlfile = fDataDir+"/assertions/test28.xml";
            string schemapath = fDataDir+"/assertions/test28.xsd";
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

        public virtual void TestAssert40()
        {
            string xmlfile = fDataDir+"/assertions/test29.xml";
            string schemapath = fDataDir+"/assertions/test29.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // assertion must fail for test case to succeed
                string errStr = null;
                if (fErrSysId != null) {
                  errStr = fErrSysId;
                }
                else if (fFatErrSysId != null) {
                  errStr = fFatErrSysId;
                }
                AssertNotNull(errStr);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert41()
        {
            string xmlfile = fDataDir+"/assertions/test30.xml";
            string schemapath = fDataDir+"/assertions/test30.xsd";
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

        public virtual void TestAssert42()
        {
            string xmlfile = fDataDir+"/assertions/test31.xml";
            string schemapath = fDataDir+"/assertions/test31.xsd";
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

        public virtual void TestAssert43()
        {
            string xmlfile = fDataDir+"/assertions/test32.xml";
            string schemapath = fDataDir+"/assertions/test32.xsd";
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

        public virtual void TestAssert44()
        {
            string xmlfile = fDataDir+"/assertions/test33.xml";
            string schemapath = fDataDir+"/assertions/test33.xsd";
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

        public virtual void TestAssert45()
        {
            string xmlfile = fDataDir+"/assertions/test34.xml";
            string schemapath = fDataDir+"/assertions/test34.xsd";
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

        public virtual void TestAssert46()
        {
            string xmlfile = fDataDir+"/assertions/test35.xml";
            string schemapath = fDataDir+"/assertions/test35.xsd";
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

        public virtual void TestAssert47()
        {
            string xmlfile = fDataDir+"/assertions/test40.xml";
            string schemapath = fDataDir+"/assertions/test40.xsd";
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

        public virtual void TestAssert48()
        {
            string xmlfile = fDataDir+"/assertions/test41.xml";
            string schemapath = fDataDir+"/assertions/test41.xsd";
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

        public virtual void TestAssert49()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion1.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // assertion must fail for test case to succeed
                string errStr = null;
                if (fErrSysId != null) {
                   errStr = fErrSysId;
                }
                else if (fFatErrSysId != null) {
                   errStr = fFatErrSysId;
                }
                AssertNotNull(errStr);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert50()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion2.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion2.xsd";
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

        public virtual void TestAssert51()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion3.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion3.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // assertion must fail for test case to succeed
                string errStr = null;
                if (fErrSysId != null) {
                   errStr = fErrSysId;
                }
                else if (fFatErrSysId != null) {
                   errStr = fFatErrSysId;
                }
                AssertNotNull(errStr);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert52()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion3.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion4.xsd";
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

        public virtual void TestAssert53()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion4.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion5.xsd";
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

        public virtual void TestAssert54()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion5.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion5.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // assertion must fail for test case to succeed
                string errStr = null;
                if (fErrSysId != null) {
                   errStr = fErrSysId;
                }
                else if (fFatErrSysId != null) {
                   errStr = fFatErrSysId;
                }
                AssertNotNull(errStr);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert55()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion6.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion6.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // assertion must fail for test case to succeed
                string errStr = null;
                if (fErrSysId != null) {
                   errStr = fErrSysId;
                }
                else if (fFatErrSysId != null) {
                   errStr = fFatErrSysId;
                }
                AssertNotNull(errStr);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert56()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion7.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion6.xsd";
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

        public virtual void TestAssert57()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion8.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion7.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // assertion must fail for test case to succeed
                string errStr = null;
                if (fErrSysId != null) {
                   errStr = fErrSysId;
                }
                else if (fFatErrSysId != null) {
                   errStr = fFatErrSysId;
                }
                AssertNotNull(errStr);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert58()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion8.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion8.xsd";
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

        public virtual void TestAssert59()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion9.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion9.xsd";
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

        public virtual void TestAssert60()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion10.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion10.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // assertion must fail for test case to succeed
                string errStr = null;
                if (fErrSysId != null) {
                   errStr = fErrSysId;
                }
                else if (fFatErrSysId != null) {
                   errStr = fFatErrSysId;
                }
                AssertNotNull(errStr);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert61()
        {
            string xmlfile = fDataDir+"/assertions/test42.xml";
            string schemapath = fDataDir+"/assertions/test42.xsd";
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

        public virtual void TestAssert62()
        {
            string xmlfile = fDataDir+"/assertions/test43.xml";
            string schemapath = fDataDir+"/assertions/test43.xsd";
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

        public virtual void TestAssert63()
        {
            string xmlfile = fDataDir+"/assertions/test44.xml";
            string schemapath = fDataDir+"/assertions/test44.xsd";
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

        public virtual void TestAssert64()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion11.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion11.xsd";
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

        public virtual void TestAssert65()
        {
            string xmlfile = fDataDir+"/assertions/whitespace/test1.xml";
            string schemapath = fDataDir+"/assertions/whitespace/test1.xsd";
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

        public virtual void TestAssert66()
        {
            string xmlfile = fDataDir+"/assertions/whitespace/test1.xml";
            string schemapath = fDataDir+"/assertions/whitespace/test2.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // assertion must fail for test case to succeed
                string errStr = null;
                if (fErrSysId != null) {
                   errStr = fErrSysId;
                }
                else if (fFatErrSysId != null) {
                   errStr = fFatErrSysId;
                }
                AssertNotNull(errStr);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert67()
        {
            string xmlfile = fDataDir+"/assertions/whitespace/test3.xml";
            string schemapath = fDataDir+"/assertions/whitespace/test3.xsd";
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

        public virtual void TestAssert68()
        {
            string xmlfile = fDataDir+"/assertions/whitespace/test3.xml";
            string schemapath = fDataDir+"/assertions/whitespace/test4.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // assertion must fail for test case to succeed
                string errStr = null;
                if (fErrSysId != null) {
                   errStr = fErrSysId;
                }
                else if (fFatErrSysId != null) {
                   errStr = fFatErrSysId;
                }
                AssertNotNull(errStr);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert69()
        {
            string xmlfile = fDataDir+"/assertions/whitespace/test3.xml";
            string schemapath = fDataDir+"/assertions/whitespace/test5.xsd";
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

        public virtual void TestAssert70()
        {
            string xmlfile = fDataDir+"/assertions/po_sample/po.xml";
            string schemapath = fDataDir+"/assertions/po_sample/po.xsd";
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

        public virtual void TestAssert71()
        {
            string xmlfile = fDataDir+"/assertions/namespace/ns1.xml";
            string schemapath = fDataDir+"/assertions/namespace/ns1.xsd";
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

        public virtual void TestAssert72()
        {
            string xmlfile = fDataDir+"/assertions/namespace/ns2.xml";
            string schemapath = fDataDir+"/assertions/namespace/ns2.xsd";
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

        public virtual void TestAssert73()
        {
            string xmlfile = fDataDir+"/assertions/namespace/ns3.xml";
            string schemapath = fDataDir+"/assertions/namespace/ns3.xsd";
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

        public virtual void TestAssert74()
        {
            string xmlfile = fDataDir+"/assertions/namespace/ns4.xml";
            string schemapath = fDataDir+"/assertions/namespace/ns4.xsd";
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

        public virtual void TestAssert75()
        {
            string xmlfile = fDataDir+"/assertions/namespace/ns5.xml";
            string schemapath = fDataDir+"/assertions/namespace/ns5.xsd";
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

        public virtual void TestAssert76()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion12.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion12.xsd";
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

        public virtual void TestAssert77()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion13.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion13.xsd";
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

        public virtual void TestAssert78()
        {
            string xmlfile = fDataDir+"/assertions/modelgroup/test1.xml";
            string schemapath = fDataDir+"/assertions/modelgroup/test1.xsd";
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

        public virtual void TestAssert79()
        {
            string xmlfile = fDataDir+"/assertions/modelgroup/test2.xml";
            string schemapath = fDataDir+"/assertions/modelgroup/test1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // assertion must fail for test case to succeed
                string errStr = null;
                if (fErrSysId != null) {
                   errStr = fErrSysId;
                }
                else if (fFatErrSysId != null) {
                   errStr = fFatErrSysId;
                }
                AssertNotNull(errStr);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert80()
        {
            string xmlfile = fDataDir+"/assertions/wildcard/assert_wc1.xml";
            string schemapath = fDataDir+"/assertions/wildcard/assert_wc1.xsd";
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

        public virtual void TestAssert81()
        {
            string xmlfile = fDataDir+"/assertions/modelgroup/test3.xml";
            string schemapath = fDataDir+"/assertions/modelgroup/test3.xsd";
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

        public virtual void TestAssert82()
        {
            string xmlfile = fDataDir+"/assertions/wildcard/assert_wc2.xml";
            string schemapath = fDataDir+"/assertions/wildcard/assert_wc2_1.xsd";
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

        public virtual void TestAssert83()
        {
            string xmlfile = fDataDir+"/assertions/wildcard/assert_wc2.xml";
            string schemapath = fDataDir+"/assertions/wildcard/assert_wc2_2.xsd";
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

        public virtual void TestAssert84()
        {
            string xmlfile = fDataDir+"/assertions/attributes/test_attr_atomic1.xml";
            string schemapath = fDataDir+"/assertions/attributes/test_attr_atomic1.xsd";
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

        public virtual void TestAssert85()
        {
            string xmlfile = fDataDir+"/assertions/attributes/test_attr_atomic2.xml";
            string schemapath = fDataDir+"/assertions/attributes/test_attr_atomic1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // assertion must fail for test case to succeed
                string errStr = null;
                if (fErrSysId != null) {
                   errStr = fErrSysId;
                }
                else if (fFatErrSysId != null) {
                   errStr = fFatErrSysId;
                }
                AssertNotNull(errStr);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert86()
        {
            string xmlfile = fDataDir+"/assertions/attributes/test_attr_list1.xml";
            string schemapath = fDataDir+"/assertions/attributes/test_attr_list1.xsd";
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

        public virtual void TestAssert87()
        {
            string xmlfile = fDataDir+"/assertions/attributes/test_attr_list2.xml";
            string schemapath = fDataDir+"/assertions/attributes/test_attr_list1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // assertion must fail for test case to succeed
                string errStr = null;
                if (fErrSysId != null) {
                   errStr = fErrSysId;
                }
                else if (fFatErrSysId != null) {
                   errStr = fFatErrSysId;
                }
                AssertNotNull(errStr);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert88()
        {
            string xmlfile = fDataDir+"/assertions/attributes/test_attr_union1.xml";
            string schemapath = fDataDir+"/assertions/attributes/test_attr_union1.xsd";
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

        public virtual void TestAssert89()
        {
            string xmlfile = fDataDir+"/assertions/attributes/test_attr_union2.xml";
            string schemapath = fDataDir+"/assertions/attributes/test_attr_union1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // assertion must fail for test case to succeed
                string errStr = null;
                if (fErrSysId != null) {
                   errStr = fErrSysId;
                }
                else if (fFatErrSysId != null) {
                   errStr = fFatErrSysId;
                }
                AssertNotNull(errStr);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert90()
        {
            string xmlfile = fDataDir+"/assertions/attributes/test_attr_union3.xml";
            string schemapath = fDataDir+"/assertions/attributes/test_attr_union1.xsd";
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

        public virtual void TestAssert91()
        {
            string xmlfile = fDataDir+"/assertions/list_union/list1.xml";
            string schemapath = fDataDir+"/assertions/list_union/list1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // assertion must fail for test case to succeed
                string errStr = null;
                if (fErrSysId != null) {
                   errStr = fErrSysId;
                }
                else if (fFatErrSysId != null) {
                   errStr = fFatErrSysId;
                }
                AssertNotNull(errStr);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert92()
        {
            string xmlfile = fDataDir+"/assertions/list_union/list1.xml";
            string schemapath = fDataDir+"/assertions/list_union/list2.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // assertion must fail for test case to succeed
                string errStr = null;
                if (fErrSysId != null) {
                   errStr = fErrSysId;
                }
                else if (fFatErrSysId != null) {
                   errStr = fFatErrSysId;
                }
                AssertNotNull(errStr);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert93()
        {
            string xmlfile = fDataDir+"/assertions/defaultValues/test1.xml";
            string schemapath = fDataDir+"/assertions/defaultValues/test1.xsd";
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

        public virtual void TestAssert94()
        {
            string xmlfile = fDataDir+"/assertions/defaultValues/test2.xml";
            string schemapath = fDataDir+"/assertions/defaultValues/test2.xsd";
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

        public virtual void TestAssert95()
        {
            string xmlfile = fDataDir+"/assertions/defaultValues/test1.xml";
            string schemapath = fDataDir+"/assertions/defaultValues/test3.xsd";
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

        public virtual void TestAssert96()
        {
            string xmlfile = fDataDir+"/assertions/defaultValues/test1.xml";
            string schemapath = fDataDir+"/assertions/defaultValues/test4.xsd";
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

        public virtual void TestAssert97()
        {
            string xmlfile = fDataDir+"/assertions/defaultValues/test3.xml";
            string schemapath = fDataDir+"/assertions/defaultValues/test5.xsd";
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

        public virtual void TestAssert98()
        {
            string xmlfile = fDataDir+"/assertions/list_union/list3.xml";
            string schemapath = fDataDir+"/assertions/list_union/list3.xsd";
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

        public virtual void TestAssert99()
        {
            string xmlfile = fDataDir+"/assertions/list_union/list2.xml";
            string schemapath = fDataDir+"/assertions/list_union/list3.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // assertion must fail for test case to succeed
                string errStr = null;
                if (fErrSysId != null) {
                   errStr = fErrSysId;
                }
                else if (fFatErrSysId != null) {
                   errStr = fFatErrSysId;
                }
                AssertNotNull(errStr);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert100()
        {
            string xmlfile = fDataDir+"/assertions/ST/list/test1.xml";
            string schemapath = fDataDir+"/assertions/ST/list/test1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // test a
                AssertTrue(failureList.Count == 6);

                // test b
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("for element 'list' on schema type 'MY_INT'");
                mesgFragments.SetMessageFragment("Assertion failed for an xs:list member value '1'");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("for element 'list' on schema type 'MY_INT'");
                mesgFragments.SetMessageFragment("Assertion failed for an xs:list member value '3'");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("for element 'a' on schema type 'MY_INT'");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert101()
        {
            string xmlfile = fDataDir+"/assertions/ST/list/test2.xml";
            string schemapath = fDataDir+"/assertions/ST/list/test2.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 6);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert102()
        {
            string xmlfile = fDataDir+"/assertions/ST/list/test3.xml";
            string schemapath = fDataDir+"/assertions/ST/list/test3.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 6);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert103()
        {
            string xmlfile = fDataDir+"/assertions/ST/list/test4.xml";
            string schemapath = fDataDir+"/assertions/ST/list/test4.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 4);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert104()
        {
            string xmlfile = fDataDir+"/assertions/ST/list/test5.xml";
            string schemapath = fDataDir+"/assertions/ST/list/test5.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 8);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert105()
        {
            string xmlfile = fDataDir+"/assertions/ST/list/test6.xml";
            string schemapath = fDataDir+"/assertions/ST/list/test6.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 6);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert106()
        {
            string xmlfile = fDataDir+"/assertions/ST/list/test7.xml";
            string schemapath = fDataDir+"/assertions/ST/list/test7.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 20);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert107()
        {
            string xmlfile = fDataDir+"/assertions/test46_1.xml";
            string schemapath = fDataDir+"/assertions/test46.xsd";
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

        public virtual void TestAssert108()
        {
            string xmlfile = fDataDir+"/assertions/test46_2.xml";
            string schemapath = fDataDir+"/assertions/test46.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("evaluation ('z') for element 'X' on schema type 'X_TYPE' did not succeed");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert109()
        {
            string xmlfile = fDataDir+"/assertions/test46_3.xml";
            string schemapath = fDataDir+"/assertions/test46.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("evaluation ('y') for element 'X' on schema type 'X_TYPE' did not succeed");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("evaluation ('z') for element 'X' on schema type 'X_TYPE' did not succeed");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert110()
        {
            string xmlfile = fDataDir+"/assertions/test46_2.xml";
            string schemapath = fDataDir+"/assertions/test47.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("evaluation ('z') for element 'X' on schema type '#AnonType_X' did not succeed");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert111()
        {
            string xmlfile = fDataDir+"/assertions/test46_3.xml";
            string schemapath = fDataDir+"/assertions/test47.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 2);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("evaluation ('y') for element 'X' on schema type '#AnonType_X' did not succeed");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("evaluation ('z') for element 'X' on schema type '#AnonType_X' did not succeed");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert112()
        {
            string xmlfile = fDataDir+"/assertions/test48_1.xml";
            string schemapath = fDataDir+"/assertions/test48.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 5);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("evaluation ('@a') for element 'X' on schema type 'X_TYPE' did not succeed");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("evaluation ('$value mod 2 = 0') for element 'X' on schema type '#AnonType_INTLIST' did not succeed");
                mesgFragments.SetMessageFragment("failed for an xs:list member value '1'");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("evaluation ('$value mod 2 = 0') for element 'X' on schema type '#AnonType_INTLIST' did not succeed");
                mesgFragments.SetMessageFragment("failed for an xs:list member value '3'");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert113()
        {
            string xmlfile = fDataDir+"/assertions/test48_2.xml";
            string schemapath = fDataDir+"/assertions/test48.xsd";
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

        public virtual void TestAssert114()
        {
            string xmlfile = fDataDir+"/assertions/wildcard/test1_1.xml";
            string schemapath = fDataDir+"/assertions/wildcard/test1.xsd";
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

        public virtual void TestAssert115()
        {
            string xmlfile = fDataDir+"/assertions/wildcard/test1_2.xml";
            string schemapath = fDataDir+"/assertions/wildcard/test1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("evaluation ('a or b') for element 'X' on schema type '#AnonType_X' did not succeed");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert116()
        {
            string xmlfile = fDataDir+"/assertions/wildcard/test2_1.xml";
            string schemapath = fDataDir+"/assertions/wildcard/test2.xsd";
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

        public virtual void TestAssert117()
        {
            string xmlfile = fDataDir+"/assertions/wildcard/test2_2.xml";
            string schemapath = fDataDir+"/assertions/wildcard/test2.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("evaluation ('not(notallowed)') for element 'X' on schema type '#AnonType_X' did not succeed");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert118()
        {
            string xmlfile = fDataDir+"/assertions/errors/test1.xml";
            string schemapath = fDataDir+"/assertions/errors/test1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-assertion: Assertion evaluation ('countxx(a) gt 1') for element 'X' on schema type '#AnonType_X' did not succeed");
                mesgFragments.SetMessageFragment("XPST0017 : Function does not exist: countxx arity: 1");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert119()
        {
            string xmlfile = fDataDir+"/assertions/errors/test2.xml";
            string schemapath = fDataDir+"/assertions/errors/test2.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 2);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-assertions-valid: Value '100' is not facet-valid with respect to assertion '. = 100'");
                mesgFragments.SetMessageFragment("XPDY0002 : Context is undefined");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-assertion: Assertion evaluation ('. = 100') for element 'X' on schema type '#AnonType_X' did not succeed");
                mesgFragments.SetMessageFragment("XPDY0002 : Context is undefined");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert120()
        {
            string xmlfile = fDataDir+"/assertions/errors/test1.xml";
            string schemapath = fDataDir+"/assertions/errors/test3.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-assertion: Assertion evaluation ('xx:my = 'http://xx'') for element 'X' on schema type '#AnonType_X' did not succeed");
                mesgFragments.SetMessageFragment("XPST0081 : Unknown prefix: xx");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert121()
        {
            string xmlfile = fDataDir+"/assertions/errors/test1.xml";
            string schemapath = fDataDir+"/assertions/errors/test4.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-assertion: Assertion evaluation ('xx:my = 'hello'') for element 'X' on schema type '#AnonType_X' did not succeed");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert122()
        {
            string xmlfile = fDataDir+"/assertions/test49.xml";
            string schemapath = fDataDir+"/assertions/test49.xsd";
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

        public virtual void TestAssert123()
        {
            string xmlfile = fDataDir+"/assertions/test49.xml";
            string schemapath = fDataDir+"/assertions/test50.xsd";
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

        public virtual void TestAssert124()
        {
            string xmlfile = fDataDir+"/assertions/namespace/ns6.xml";
            string schemapath = fDataDir+"/assertions/namespace/ns6_1.xsd";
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

        public virtual void TestAssert125()
        {
            string xmlfile = fDataDir+"/assertions/namespace/ns6.xml";
            string schemapath = fDataDir+"/assertions/namespace/ns6_2.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 2);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-assertion: Assertion evaluation ('namespace-uri-from-QName(node-name(ns0:Y)) = 'http://x.y1'') for element 'X' on schema type '#AnonType_X' did not succeed.");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-assertion: Assertion evaluation ('namespace-uri-from-QName(node-name(Y)) = 'http://x.y1'') for element 'X' on schema type '#AnonType_X' did not succeed.");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert126()
        {
            string xmlfile = fDataDir+"/assertions/misc_xpath/instOf1.xml";
            string schemapath = fDataDir+"/assertions/misc_xpath/instOf_1.xsd";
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

        public virtual void TestAssert127()
        {
            string xmlfile = fDataDir+"/assertions/misc_xpath/instOf1.xml";
            string schemapath = fDataDir+"/assertions/misc_xpath/instOf_2.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 2);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-assertion: Assertion evaluation ('Y instance of xs:integer') for element 'X' on schema type '#AnonType_X' did not succeed.");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-assertion: Assertion evaluation ('@att1 instance of xs:string') for element 'X' on schema type '#AnonType_X' did not succeed.");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert128()
        {
            string xmlfile = fDataDir+"/assertions/namespace/ns7.xml";
            string schemapath = fDataDir+"/assertions/namespace/ns7_1.xsd";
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

        public virtual void TestAssert129()
        {
            string xmlfile = fDataDir+"/assertions/namespace/ns7.xml";
            string schemapath = fDataDir+"/assertions/namespace/ns7_2.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 2);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-assertion: Assertion evaluation ('namespace-uri-from-QName(node-name(*[1])) = 'http://x.y1'') for element 'X' on schema type '#AnonType_X' did not succeed.");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-assertion: Assertion evaluation ('namespace-uri-from-QName(node-name(*[2])) = 'http://x.y2'') for element 'X' on schema type '#AnonType_X' did not succeed.");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert130()
        {
            string xmlfile = fDataDir+"/assertions/x_1.xml";
            string schemapath = fDataDir+"/assertions/x_1.xsd";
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

        public virtual void TestAssert131()
        {
            string xmlfile = fDataDir+"/assertions/x_1.xml";
            string schemapath = fDataDir+"/assertions/x_2.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-assertion: Assertion evaluation ('. instance of element(X11, xs:anyType)') for element 'X' on schema type '#AnonType_X' did not succeed.");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert132()
        {
            string xmlfile = fDataDir+"/assertions/x_1.xml";
            string schemapath = fDataDir+"/assertions/x_3.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 2);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-assertion: Assertion evaluation ('data(.) instance of xs:string') for element 'X' on schema type '#AnonType_X' did not succeed.");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-assertion: Assertion evaluation ('data(.) instance of xs:anyAtomicType') for element 'X' on schema type '#AnonType_X' did not succeed.");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert133()
        {
            // the test only tries to compile the schema
            string schemapath = fDataDir+"/xpath/xp1.xsd";
            try {
                checkOnlyWarnings = true;
                fSchemaFactory.ErrorHandler = this;
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                fSchemaFactory.ErrorHandler = null;
                AssertTrue(warningList.Count == 2);
                // test expected warning messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-xpath.3.13.4.2b: An assert XPath expression such as ('/X') starting with / or // is not acceptable, on the schema type 'TYP1' (since an assert XPath tree is rooted at a parentless element).");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-xpath.3.13.4.2b: An assert XPath expression such as ('X[//Y]') starting with / or // is not acceptable, on the schema type 'TYP1' (since an assert XPath tree is rooted at a parentless element).");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert134()
        {
            string xmlfile = fDataDir+"/assertions/misc_xpath/x1_1.xml";
            string schemapath = fDataDir+"/assertions/misc_xpath/x1.xsd";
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

        public virtual void TestAssert135()
        {
            string xmlfile = fDataDir+"/assertions/misc_xpath/x1_2.xml";
            string schemapath = fDataDir+"/assertions/misc_xpath/x1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-assertion: Assertion evaluation ('(@end - @start) = xs:dayTimeDuration('P1D')') for element 'temp' on schema type '#AnonType_temp' did not succeed");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert136()
        {
            string xmlfile = fDataDir+"/assertions/misc_xpath/x1_3.xml";
            string schemapath = fDataDir+"/assertions/misc_xpath/x1.xsd";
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

        public virtual void TestAssert137()
        {
            string xmlfile = fDataDir+"/assertions/valuecomparison/x1.xml";
            string schemapath = fDataDir+"/assertions/valuecomparison/x1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("Assertion evaluation ('deep-equal(item/substring-after(., 'a'), data(@attr))') for element 'list' on schema type '#AnonType_list' did not succeed");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert138()
        {
            string xmlfile = fDataDir+"/assertions/valuecomparison/x2.xml";
            string schemapath = fDataDir+"/assertions/valuecomparison/x2.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 4);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("Value '' is not facet-valid with respect to assertion '1 eq '1''. XPTY0004 : Value does not match a required type");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("Assertion evaluation ('1 eq '1'') for element 'emptydoc' on schema type '#AnonType_emptydoc' did not succeed. XPTY0004 : Value does not match a required type");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("Value '' is not facet-valid with respect to assertion ''1' eq 1'. XPTY0004 : Value does not match a required type");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("Assertion evaluation (''1' eq 1') for element 'emptydoc' on schema type '#AnonType_emptydoc' did not succeed. XPTY0004 : Value does not match a required type");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert139()
        {
            string xmlfile = fDataDir+"/assertions/valuecomparison/x2.xml";
            string schemapath = fDataDir+"/assertions/valuecomparison/x3.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 2);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("Value '' is not facet-valid with respect to assertion 'deep-equal((1, 2), ('1', '2'))'");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("Assertion evaluation ('deep-equal((1, 2), ('1', '2'))') for element 'emptydoc' on schema type '#AnonType_emptydoc' did not succeed");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert140()
        {
            string xmlfile = fDataDir+"/xpath/fnindexof.xml";
            string schemapath = fDataDir+"/xpath/fnindexof.xsd";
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

        public virtual void TestAssert141()
        {
            string xmlfile = fDataDir+"/xpath/fnindexof.xml";
            string schemapath = fDataDir+"/xpath/fnindexof.xsd";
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

        public virtual void TestAssert142()
        {
            string xmlfile = fDataDir+"/xpath/typedvalue_1.xml";
            string schemapath = fDataDir+"/xpath/typedvalue_1.xsd";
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

        public virtual void TestAssert143()
        {
            string xmlfile = fDataDir+"/assertions/castableas.xml";
            string schemapath = fDataDir+"/assertions/castableas.xsd";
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

        public virtual void TestAssert144()
        {
            string xmlfile = fDataDir+"/xpath/fnindexof_1.xml";
            string schemapath = fDataDir+"/xpath/fnindexof_1.xsd";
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

        public virtual void TestAssert145()
        {
            string xmlfile = fDataDir+"/xpath/fndistinctvalues.xml";
            string schemapath = fDataDir+"/xpath/fndistinctvalues.xsd";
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

        public virtual void TestAssert146()
        {
            string xmlfile = fDataDir+"/xpath/floating_point.xml";
            string schemapath = fDataDir+"/xpath/floating_point.xsd";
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

        public virtual void TestAssert147()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion14_1.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion14_1.xsd";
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

        public virtual void TestAssert148()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion14_1.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion14_3.xsd";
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

        public virtual void TestAssert149()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion14_2.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion14_2.xsd";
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

        public virtual void TestAssert150()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion14_2.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion14_4.xsd";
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

        public virtual void TestAssert151()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion15_1.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion15_1.xsd";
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

        public virtual void TestAssert152()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion15_2.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion15_1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 2);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("Assertion evaluation ('data(X[1]/@val) instance of xs:date+') for element 'Z' on schema type '#AnonType_Z' did not succeed");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("Assertion evaluation ('count(data(X[1]/@val)) eq 3') for element 'Z' on schema type '#AnonType_Z' did not succeed");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert153()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion16.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion16.xsd";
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

        public virtual void TestAssert154()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion17.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion17.xsd";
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

        public virtual void TestAssert155()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion18_1.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion18.xsd";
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

        public virtual void TestAssert156()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion18_2.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion18.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 3);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert157()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion19_1.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion19.xsd";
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

        public virtual void TestAssert158()
        {
            string xmlfile = fDataDir+"/assertions/list_union/listunion19_2.xml";
            string schemapath = fDataDir+"/assertions/list_union/listunion19.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 4);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert159()
        {
            string xmlfile = fDataDir+"/assertions/regex_valid_1.xml";
            string schemapath = fDataDir+"/assertions/regex_1.xsd";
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

        public virtual void TestAssert160()
        {
            string xmlfile = fDataDir+"/assertions/regex_invalid_1.xml";
            string schemapath = fDataDir+"/assertions/regex_1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 2);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert161()
        {
            string xmlfile = fDataDir+"/assertions/regex_valid_1.xml";
            string schemapath = fDataDir+"/assertions/regex_2.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 2);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert162()
        {
            string xmlfile = fDataDir+"/assertions/regex_invalid_2.xml";
            string schemapath = fDataDir+"/assertions/regex_3.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 5);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestAssert163()
        {
            string xmlfile = fDataDir+"/assertions/unicode/regex_valid_1.xml";
            string schemapath = fDataDir+"/assertions/unicode/regex_test_1.xsd";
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
