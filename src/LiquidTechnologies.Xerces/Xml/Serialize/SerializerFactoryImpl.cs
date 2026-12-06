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
// (org/apache/xml/serialize/SerializerFactoryImpl.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Dom;

namespace LiquidTechnologies.Xml.Serialize
{
    /// <summary>
    /// Default serializer factory can construct serializers for the three
    /// markup serializers (XML, HTML, XHTML ).
    /// </summary>
    [Obsolete("This class was deprecated in Xerces 2.9.0. It is recommended that new applications use the DOM Level 3 LSSerializer or JAXP's Transformation API for XML (TrAX) for serializing XML and HTML. See the Xerces documentation for more information.")]
    internal sealed class SerializerFactoryImpl : SerializerFactory
    {
        private string _method;

        internal SerializerFactoryImpl(string method)
        {
            _method = method;
            if ( ! _method.Equals( Method.XML , StringComparison.Ordinal) &&
                 ! _method.Equals( Method.HTML , StringComparison.Ordinal) &&
                 ! _method.Equals( Method.XHTML , StringComparison.Ordinal) &&
                 ! _method.Equals( Method.TEXT , StringComparison.Ordinal) ) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.SERIALIZER_DOMAIN, "MethodNotSupported", new object[]{method});
                throw new ArgumentException(msg);
            }
        }

        public override Serializer MakeSerializer(OutputFormat format)
        {
            Serializer serializer;

            serializer = GetSerializer( format );
            serializer.SetOutputFormat( format );
            return serializer;
        }

        public override Serializer MakeSerializer(TextWriter writer, OutputFormat format)
        {
            Serializer serializer;

            serializer = GetSerializer( format );
            serializer.SetOutputCharStream( writer );
            return serializer;
        }

        public override Serializer MakeSerializer(Stream output, OutputFormat format)
        {
            Serializer serializer;

            serializer = GetSerializer( format );
            serializer.SetOutputByteStream( output );
            return serializer;
        }

        private Serializer GetSerializer(OutputFormat format)
        {
            if ( _method.Equals( Method.XML , StringComparison.Ordinal) ) {
                return new XMLSerializer( format );
            } else if ( _method.Equals( Method.HTML , StringComparison.Ordinal) ) {
                return new HTMLSerializer( format );
            }  else if ( _method.Equals( Method.XHTML , StringComparison.Ordinal) ) {
                return new XHTMLSerializer( format );
            }  else if ( _method.Equals( Method.TEXT , StringComparison.Ordinal) ) {
                TextSerializer serializer = new TextSerializer();
                serializer.SetOutputFormat( format );
                return serializer;
            } else {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.SERIALIZER_DOMAIN, "MethodNotSupported", new object[]{_method});
                throw new InvalidOperationException(msg);
            }
        }

        protected internal override string SupportedMethod
        {
            get
            {
                return _method;
            }
        }
    }
}
