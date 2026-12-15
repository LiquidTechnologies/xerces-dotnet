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
// (org/apache/xerces/tests/PSVIHandler.java, xml-schema-1.1-tests commit c4710e26).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Tests.Xsd11
{
    /// <summary>A class consuming SAX events, augmented by PSVI information.</summary>
    public class PSVIHandler : DefaultHandler
    {
        private PSVIProvider fPsviProvider = null;

        private IDictionary fAttributePsviInfo = null;

        private IDictionary fElementPsviInfo = null;

        public PSVIHandler(PSVIProvider psviProvider)
        {
            fPsviProvider = psviProvider;
            fAttributePsviInfo = new Hashtable();
            fElementPsviInfo = new Hashtable();
        }

        public override void StartElement(string uri, string localName, string qName, Attributes attributes)
        {
            for (int attxIdx = 0; attxIdx < attributes.Length; attxIdx++) {
                fAttributePsviInfo[attributes.GetLocalName(attxIdx)] = fPsviProvider.GetAttributePSVIByName(null, attributes.GetLocalName(attxIdx));
            }
        }

        public override void EndElement(string uri, string localName, string qName)
        {
            fElementPsviInfo[localName] = fPsviProvider.ElementPSVI;
        }

        public virtual IDictionary ElementPsviInfo
        {
            get
            {
                return fElementPsviInfo;
            }
        }

        public virtual IDictionary AttributePsviInfo
        {
            get
            {
                return fAttributePsviInfo;
            }
        }
    }
}
