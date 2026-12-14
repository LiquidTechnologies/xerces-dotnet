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

// $Id: EventReaderDelegate.java 670273 2008-06-21 23:31:31Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/stream/util/EventReaderDelegate.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Util
{
    public class EventReaderDelegate : XMLEventReader
    {
        private XMLEventReader? reader;

        public EventReaderDelegate()
        {
        }

        public EventReaderDelegate(XMLEventReader reader)
        {
            this.reader = reader;
        }

        public virtual XMLEventReader? Parent
        {
            get
            {
                return reader;
            }
            set
            {
                this.reader = value;
            }
        }

        /*
        * XMLEventReader methods
        */
        public virtual void Close()
        {
            reader!.Close();
        }

        public virtual string GetElementText()
        {
            return reader!.GetElementText();
        }

        public virtual object? GetProperty(string name)
        {
            return reader!.GetProperty(name);
        }

        public virtual bool HasNext()
        {
            return reader!.HasNext();
        }

        public virtual object? Next()
        {
            return reader!.Next();
        }

        public virtual XMLEvent NextEvent()
        {
            return reader!.NextEvent();
        }

        public virtual XMLEvent NextTag()
        {
            return reader!.NextTag();
        }

        public virtual XMLEvent? Peek()
        {
            return reader!.Peek();
        }

        public virtual void Remove()
        {
            reader!.Remove();
        }
    }
}
