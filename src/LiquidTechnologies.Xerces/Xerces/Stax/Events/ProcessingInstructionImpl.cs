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
// (org/apache/xerces/stax/events/ProcessingInstructionImpl.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using static LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.XMLStreamConstants;

namespace LiquidTechnologies.Xerces.Stax.Events
{
    public sealed class ProcessingInstructionImpl : XMLEventImpl, ProcessingInstruction
    {
        private readonly string fTarget;

        private readonly string fData;

        /// <param name="location"></param>
        public ProcessingInstructionImpl(string target, string data, Location location) : base(PROCESSING_INSTRUCTION, location)
        {

            fTarget = target != null ? target : "";
            fData = data;
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.ProcessingInstruction.Target"/>
        public string Target
        {
            get
            {
                return fTarget;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.ProcessingInstruction.Data"/>
        public string Data
        {
            get
            {
                return fData;
            }
        }

        public override void WriteAsEncodedUnicode(TextWriter writer)
        {
            try {
                writer.Write("<?");
                writer.Write(fTarget);
                if (fData != null && fData.Length > 0) {
                    writer.Write(' ');
                    writer.Write(fData);
                }
                writer.Write("?>");
            }
            catch (IOException ioe) {
                throw new XMLStreamException(ioe);
            }
        }
    }
}
