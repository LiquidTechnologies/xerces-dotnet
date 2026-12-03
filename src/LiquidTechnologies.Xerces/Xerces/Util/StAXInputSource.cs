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
// (org/apache/xerces/util/StAXInputSource.java, commit d1046958).

using System;
using LiquidTechnologies.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>An <c>XMLInputSource</c> analogue to <c>javax.xml.transform.stax.StAXSource</c>.</summary>
    public sealed class StAXInputSource : XMLInputSource
    {
        private readonly XMLStreamReader fStreamReader;

        private readonly XMLEventReader fEventReader;

        private readonly bool fConsumeRemainingContent;

        public StAXInputSource(XMLStreamReader source) : this(source, false)
        {
        }

        public StAXInputSource(XMLStreamReader source, bool consumeRemainingContent) : base(null, GetStreamReaderSystemId(source), null)
        {

            if (source == null) {
                throw new ArgumentException("XMLStreamReader parameter cannot be null.");
            }
            fStreamReader = source;
            fEventReader = null;
            fConsumeRemainingContent = consumeRemainingContent;
        }

        public StAXInputSource(XMLEventReader source) : this(source, false)
        {
        }

        public StAXInputSource(XMLEventReader source, bool consumeRemainingContent) : base(null, GetEventReaderSystemId(source), null)
        {

            if (source == null) {
                throw new ArgumentException("XMLEventReader parameter cannot be null.");
            }
            fStreamReader = null;
            fEventReader = source;
            fConsumeRemainingContent = consumeRemainingContent;
        }

        public XMLStreamReader XMLStreamReader
        {
            get
            {
                return fStreamReader;
            }
        }

        public XMLEventReader XMLEventReader
        {
            get
            {
                return fEventReader;
            }
        }

        public bool ShouldConsumeRemainingContent()
        {
            return fConsumeRemainingContent;
        }

        public override string SystemId
        {
            get
            {
                return base.SystemId;
            }
            set
            {
                throw new NotSupportedException("Cannot set the system ID on a StAXInputSource");
            }
        }

        private static string GetStreamReaderSystemId(XMLStreamReader reader)
        {
            if (reader != null) {
                return reader.Location.SystemId;
            }
            return null;
        }

        private static string GetEventReaderSystemId(XMLEventReader reader)
        {
            try {
                if (reader != null) {
                    return reader.Peek().Location.SystemId;
                }
            }
            catch (XMLStreamException) {}
            return null;
        }
    }
}
