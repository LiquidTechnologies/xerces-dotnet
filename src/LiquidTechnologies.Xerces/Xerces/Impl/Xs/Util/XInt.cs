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
// (org/apache/xerces/impl/xs/util/XInt.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Impl.Xs.Util
{
    public sealed class XInt
    {
        private readonly int fValue;

        internal XInt(int value)
        {
            fValue = value;
        }

        public int IntValue()
        {
            return fValue;
        }

        public short ShortValue()
        {
            return (short)fValue;
        }

        public bool Equals(XInt compareVal)
        {
            return (this.fValue == compareVal.fValue);
        }

        public override string ToString()
        {
            return JavaInteger.ToString(fValue);
        }
    }
}
