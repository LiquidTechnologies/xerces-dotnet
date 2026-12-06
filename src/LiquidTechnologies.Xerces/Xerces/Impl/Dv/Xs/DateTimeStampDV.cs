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
// (org/apache/xerces/impl/dv/xs/DateTimeStampDV.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Impl.Dv;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>Validator for &lt;dateTimeStamp&gt; datatype (W3C Schema Datatypes)</summary>
    public class DateTimeStampDV : DateTimeDV
    {
        public override object GetActualValue(string content, ValidationContext context)
        {
            try{
                return Parse(content, context.TypeValidatorHelper.IsXMLSchema11);
            } catch (Exception){
                throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{content, "dateTimeStamp"});
            }
        }

        protected internal override DateTimeData Parse(string str, bool isXMLSchema11)
        {
            DateTimeData parsedDateTime = base.Parse(str, isXMLSchema11);
            if (parsedDateTime.utc == 0) {
                throw new Exception("dateTimeStamp must have timezone");
            }
            else {
                return parsedDateTime;
            }
        }
    }
}
