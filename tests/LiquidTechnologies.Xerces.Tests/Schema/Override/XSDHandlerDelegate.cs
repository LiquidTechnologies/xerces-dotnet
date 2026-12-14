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
// (schema/override/XSDHandlerDelegate.java, XML Schema 1.1 merge commit 12a1d295).

using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Traversers;

namespace LiquidTechnologies.Xerces.Tests.Schema.Override
{
    // PORT: the Java file XSDHandlerDelegate.java declares the class XSHandlerDelegate.
    internal class XSHandlerDelegate : XSDHandler
    {
        private XMLErrorReporter fErrorReporter = new XMLErrorReporter();

        internal XSHandlerDelegate(short schemaVersion, XSConstraints xsConstraints) : base(schemaVersion, xsConstraints)
        {
        }

        public override void ReportSchemaError(string key, object[] args, Element ele)
        {
            fErrorReporter.ReportError(XSMessageFormatter.SCHEMA_DOMAIN,
                    key, args, XMLErrorReporter.SEVERITY_ERROR, null);
        }
    }
}
