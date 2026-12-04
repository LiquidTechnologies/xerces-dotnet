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
// (schema/Test.java, commit d1046958).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Parsers;

namespace LiquidTechnologies.Xerces.Tests.Schema
{
    /// <summary>Test Schema processing</summary>
    [TestFixture]
    [NonParallelizable] // PORT: sets the default parser configuration (DefaultParserConfiguration)
    public class Test
    {
        // feature ids
        protected internal static readonly string NAMESPACES_FEATURE_ID = "http://xml.org/sax/features/namespaces";

        protected internal static readonly string NAMESPACE_PREFIXES_FEATURE_ID = "http://xml.org/sax/features/namespace-prefixes";

        protected internal static readonly string VALIDATION_FEATURE_ID = "http://xml.org/sax/features/validation";

        protected internal static readonly string SCHEMA_VALIDATION_FEATURE_ID = "http://apache.org/xml/features/validation/schema";

        protected internal static readonly string SCHEMA_FULL_CHECKING_FEATURE_ID = "http://apache.org/xml/features/validation/schema-full-checking";

        protected internal static readonly string DYNAMIC_VALIDATION_FEATURE_ID = "http://apache.org/xml/features/validation/dynamic";

        // property ids
        protected internal static readonly string SCHEMA_NONS_LOCATION_ID = "http://apache.org/xml/properties/schema/external-noNamespaceSchemaLocation";

        // Default data source location
        protected internal const string SOURCE_LOC_ID = "./tests/schema/";

        private string savedConfiguration;

        [SetUp]
        public void UseConfiguration()
        {
            savedConfiguration = DefaultParserConfiguration.Use(DefaultParserConfiguration.Xml11);
        }

        [TearDown]
        public void RestoreConfiguration()
        {
            DefaultParserConfiguration.Restore(savedConfiguration);
        }

        [Test]

        public void TestSettingNoNamespaceSchemaLocation()
        {
            SAXParser parser = new LiquidTechnologies.Xerces.Parsers.SAXParser();

            parser.SetFeature(NAMESPACES_FEATURE_ID, true);
            parser.SetFeature(NAMESPACE_PREFIXES_FEATURE_ID, false);
            parser.SetFeature(VALIDATION_FEATURE_ID, true);
            parser.SetFeature(SCHEMA_VALIDATION_FEATURE_ID, true);
            parser.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, false);
            parser.SetFeature(DYNAMIC_VALIDATION_FEATURE_ID, false);

            parser.SetProperty(SCHEMA_NONS_LOCATION_ID, "personal.xsd");

            parser.ContentHandler = new DefaultHandler();
            parser.ErrorHandler = new DefaultHandler();

            parser.Parse(SOURCE_LOC_ID + "personal-schema.xml");
        }
    }
}
