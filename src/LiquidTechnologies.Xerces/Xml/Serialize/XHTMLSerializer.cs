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
// (org/apache/xml/serialize/XHTMLSerializer.java, commit d1046958).

using System;
using System.IO;

namespace LiquidTechnologies.Xml.Serialize
{
    /// <summary>
    /// Implements an XHTML serializer supporting both DOM and SAX
    /// pretty serializing. For usage instructions see either <see cref="Serializer"/> or <see cref="BaseMarkupSerializer"/>.
    /// </summary>
    /// <seealso cref="Serializer"/>
    [Obsolete("This class was deprecated in Xerces 2.6.2. It is recommended that new applications use JAXP's Transformation API for XML (TrAX) for serializing XHTML. See the Xerces documentation for more information.")]
    public class XHTMLSerializer : HTMLSerializer
    {
        /// <summary>
        /// Constructs a new serializer. The serializer cannot be used without
        /// calling <see cref="SetOutputCharStream"/> or <see cref="SetOutputByteStream"/>
        /// first.
        /// </summary>
        public XHTMLSerializer() : base(true, new OutputFormat( Method.XHTML, null, false ))
        {
        }

        /// <summary>
        /// Constructs a new serializer. The serializer cannot be used without
        /// calling <see cref="SetOutputCharStream"/> or <see cref="SetOutputByteStream"/>
        /// first.
        /// </summary>
        public XHTMLSerializer(OutputFormat format) : base(true, format != null ? format : new OutputFormat( Method.XHTML, null, false ))
        {
        }

        /// <summary>
        /// Constructs a new serializer that writes to the specified writer
        /// using the specified output format. If <c>format</c> is null,
        /// will use a default output format.
        /// </summary>
        /// <param name="writer">the writer to use</param>
        /// <param name="format">the output format to use, null for the default</param>
        public XHTMLSerializer(TextWriter writer, OutputFormat format) : base(true, format != null ? format : new OutputFormat( Method.XHTML, null, false ))
        {

            SetOutputCharStream( writer );
        }

        /// <summary>
        /// Constructs a new serializer that writes to the specified output
        /// stream using the specified output format. If <c>format</c>
        /// is null, will use a default output format.
        /// </summary>
        /// <param name="output">the output stream to use</param>
        /// <param name="format">the output format to use, null for the default</param>
        public XHTMLSerializer(Stream output, OutputFormat format) : base(true, format != null ? format : new OutputFormat( Method.XHTML, null, false ))
        {

            SetOutputByteStream( output );
        }

        public override void SetOutputFormat(OutputFormat format)
        {
            base.SetOutputFormat( format != null ? format : new OutputFormat( Method.XHTML, null, false ) );
        }
    }
}
