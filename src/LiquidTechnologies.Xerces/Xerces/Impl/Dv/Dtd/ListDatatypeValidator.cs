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
// (org/apache/xerces/impl/dv/dtd/ListDatatypeValidator.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv;

namespace LiquidTechnologies.Xerces.Impl.Dv.Dtd
{
    /// <summary>For list types: ENTITIES, IDREFS, NMTOKENS.</summary>
    public class ListDatatypeValidator : DatatypeValidator
    {
        // the type of items in the list
        internal readonly DatatypeValidator fItemValidator;

        // construct a list datatype validator
        public ListDatatypeValidator(DatatypeValidator itemDV)
        {
            fItemValidator = itemDV;
        }

        /// <summary>
        /// Checks that "content" string is valid.
        /// If invalid a Datatype validation exception is thrown.
        /// </summary>
        /// <param name="content">the string value that needs to be validated</param>
        /// <param name="context">the validation context</param>
        /// <exception cref="InvalidDatatypeValueException">if the content is invalid according to the rules for the validators</exception>
        public virtual void Validate(string content, ValidationContext context)
        {

            StringTokenizer parsedList = new StringTokenizer(content," ");
            int numberOfTokens =  parsedList.CountTokens();
            if (numberOfTokens == 0) {
                throw new InvalidDatatypeValueException("EmptyList", null);
            }
            //Check each token in list against base type
            while (parsedList.HasMoreTokens()) {
                this.fItemValidator.Validate(parsedList.NextToken(), context);
            }
        }
    }
}
