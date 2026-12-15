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

// $Id: XMLStreamException.java 670245 2008-06-21 18:03:15Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/stream/XMLStreamException.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream
{
    public class XMLStreamException : Exception
    {
        protected internal Exception? nested;

        protected internal Location? location;

        public XMLStreamException() : base()
        {
        }

        public XMLStreamException(string? msg) : base(msg)
        {
        }

        public XMLStreamException(Exception? th)
        {
            this.nested = th;
        }

        public XMLStreamException(string? msg, Exception? th) : base(msg)
        {
            this.nested = th;
        }

        public XMLStreamException(string? msg, Location? location, Exception? th) : base(msg)
        {
            this.location = location;
            this.nested = th;
        }

        public XMLStreamException(string? msg, Location? location) : base(msg)
        {
            this.location = location;
        }

        public virtual Exception? NestedException
        {
            get
            {
                return nested;
            }
        }

        public virtual Location? Location
        {
            get
            {
                return location;
            }
        }
    }
}
