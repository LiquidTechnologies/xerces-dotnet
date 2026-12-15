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

// $Id: FactoryConfigurationError.java 670245 2008-06-21 18:03:15Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/stream/FactoryConfigurationError.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream
{
    public class FactoryConfigurationError : Exception
    {
        private Exception? nested;

        public FactoryConfigurationError() : base()
        {
            this.ctorMessage = null;
        }

        public FactoryConfigurationError(Exception? e)
        {
            this.ctorMessage = null;
            nested = e;
        }

        public FactoryConfigurationError(Exception? e, string? msg) : base(msg)
        {
            this.ctorMessage = msg;
            nested = e;
        }

        public FactoryConfigurationError(string? msg) : base(msg)
        {
            this.ctorMessage = msg;
        }

        public FactoryConfigurationError(string? msg, Exception? e) : base(msg)
        {
            this.ctorMessage = msg;
            nested = e;
        }

        public virtual Exception? Exception
        {
            get
            {
                return nested;
            }
        }

        public override string? Message
        {
            get
            {
                string? msg = ctorMessage;
                if (msg != null) {
                    return msg;
                }
                if (nested != null) {
                    msg = nested.Message;
                    if (msg == null)
                        msg = nested.GetType().ToString();
                }
                return msg;
            }
        }

        // PORT: the constructor's message (may be null, unlike .NET Exception.Message, which
        // never is); used where Java tests super.getMessage() for null.
        private readonly string? ctorMessage;
    }
}
