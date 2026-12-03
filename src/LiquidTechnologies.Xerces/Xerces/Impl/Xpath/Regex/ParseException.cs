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
// (org/apache/xerces/impl/xpath/regex/ParseException.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Impl.Xpath.Regex
{
    public class ParseException : Exception
    {
        internal readonly int location;

        /*
        public ParseException(String mes) {
        this(mes, -1);
        }
        */
        public ParseException(string mes, int location) : base(mes)
        {

            this.location = location;
        }

        /// <returns>-1 if location information is not available.</returns>
        public virtual int Location
        {
            get
            {
                return this.location;
            }
        }
    }
}
