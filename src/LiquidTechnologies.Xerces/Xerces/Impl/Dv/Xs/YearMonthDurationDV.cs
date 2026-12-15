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
// (org/apache/xerces/impl/dv/xs/YearMonthDurationDV.java, commit 12a1d295).

using System;
using System.Numerics;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype;
using LiquidTechnologies.Xerces.Impl.Dv;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>Used to validate the <yearMonthDuration> type</summary>
    internal class YearMonthDurationDV : DurationDV
    {
        public override object GetActualValue(string content, ValidationContext context)
        {
            try {
                return Parse(content, DurationDV.YEARMONTHDURATION_TYPE);
            }
            catch (Exception) {
                throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{content, "yearMonthDuration"});
            }
        }

        protected internal override Duration GetDuration(DateTimeData date)
        {
            int sign = 1;
            if ( date.year<0 || date.month<0) {
                sign = -1;
            }
            return datatypeFactory.NewDuration(sign == 1,
                    date.year != DatatypeConstants.FIELD_UNDEFINED?new BigInteger(sign*date.year):null,
                    date.month != DatatypeConstants.FIELD_UNDEFINED?new BigInteger(sign*date.month):null,
                    null,
                    null,
                    null,
                    null);
        }
    }
}
