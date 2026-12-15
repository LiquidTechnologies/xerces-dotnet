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
// (org/apache/xerces/jaxp/validation/Util.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary>Static utility methods for the Validation API implementation.</summary>
    internal sealed class Util
    {
        /// <summary>Creates a proper <see cref="XMLInputSource"/> from a <see cref="StreamSource"/>.</summary>
        /// <returns>always return non-null valid object.</returns>
        public static XMLInputSource ToXMLInputSource(StreamSource @in)
        {
            if( @in.Reader!=null )
                return new XMLInputSource(
                @in.PublicId, @in.SystemId, @in.SystemId,
                @in.Reader, null );
            if( @in.InputStream!=null )
                return new XMLInputSource(
                @in.PublicId, @in.SystemId, @in.SystemId,
                @in.InputStream, null );

            return new XMLInputSource(
            @in.PublicId, @in.SystemId, @in.SystemId );
        }

        /// <summary>Reconstructs <see cref="SAXException"/> from XNIException.</summary>
        public static SAXException ToSAXException(XNIException e)
        {
            if(e is XMLParseException)
                return ToSAXParseException((XMLParseException)e);
            if( e.Exception is SAXException )
                return (SAXException)e.Exception;
            return new SAXException(e.Message,e.Exception);
        }

        public static SAXParseException ToSAXParseException(XMLParseException e)
        {
            if( e.Exception is SAXParseException )
                return (SAXParseException)e.Exception;
            return new SAXParseException( e.Message,
            e.PublicId, e.ExpandedSystemId,
            e.LineNumber, e.ColumnNumber,
            e.Exception );
        }
    }
}
