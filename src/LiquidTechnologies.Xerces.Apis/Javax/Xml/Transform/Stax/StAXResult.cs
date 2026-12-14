/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// $Id: StAXResult.java 670395 2008-06-22 18:50:54Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/transform/stax/StAXResult.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Compat;
using static LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.ResultConstants;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stax
{
    public class StAXResult : Result
    {
        public const string FEATURE = "http://javax.xml.transform.stax.StAXResult/feature";

        private readonly XMLStreamWriter? xmlStreamWriter;

        private readonly XMLEventWriter? xmlEventWriter;

        public StAXResult(XMLStreamWriter xmlStreamWriter)
        {
            if (xmlStreamWriter == null) {
                throw new ArgumentException("XMLStreamWriter cannot be null.");
            }
            this.xmlStreamWriter = xmlStreamWriter;
            this.xmlEventWriter = null;
        }

        public StAXResult(XMLEventWriter xmlEventWriter)
        {
            if (xmlEventWriter == null) {
                throw new ArgumentException("XMLEventWriter cannot be null.");
            }
            this.xmlStreamWriter = null;
            this.xmlEventWriter = xmlEventWriter;
        }

        public virtual XMLStreamWriter? XMLStreamWriter
        {
            get
            {
                return xmlStreamWriter;
            }
        }

        public virtual XMLEventWriter? XMLEventWriter
        {
            get
            {
                return xmlEventWriter;
            }
        }

        public virtual string? SystemId
        {
            get
            {
                return null;
            }
            set
            {
                throw new NotSupportedException("Setting systemId is not supported.");
            }
        }
    }
}
