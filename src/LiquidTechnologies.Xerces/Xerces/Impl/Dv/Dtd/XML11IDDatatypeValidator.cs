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
// (org/apache/xerces/impl/dv/dtd/XML11IDDatatypeValidator.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xerces.Impl.Dv.Dtd
{
    /// <summary>
    /// IDDatatypeValidator - ID represents the ID attribute
    /// type from XML 1.1 Recommendation. The value space
    /// of ID is the set of all strings that match the
    /// NCName production and have been used in an XML
    /// document. The lexical space of ID is the set of all
    /// strings that match the NCName production.
    /// The value space of ID is scoped to a specific
    /// instance document.
    /// The following constraint applies:
    /// An ID must not appear more than once in an XML
    /// document as a value of this type; i.e., ID values
    /// must uniquely identify the elements which bear
    /// them.
    /// </summary>
    public class XML11IDDatatypeValidator : IDDatatypeValidator
    {
        // construct an ID datatype validator
        public XML11IDDatatypeValidator() : base()
        {
        }

        /// <summary>
        /// Checks that "content" string is valid ID value.
        /// If invalid, a Datatype validation exception is thrown.
        /// </summary>
        /// <param name="content">the string value that needs to be validated</param>
        /// <param name="context">the validation context</param>
        /// <exception cref="InvalidDatatypeValueException">if the content is invalid according to the rules for the validators</exception>
        public override void Validate(string content, ValidationContext context)
        {

            //Check if is valid key-[81] EncName ::= [A-Za-z] ([A-Za-z0-9._] | '-')*
            if(context.UseNamespaces()) {
                if (!XML11Char.IsXML11ValidNCName(content)) {
                    throw new InvalidDatatypeValueException("IDInvalidWithNamespaces", new object[]{content});
                }
            }
            else {
                if (!XML11Char.IsXML11ValidName(content)) {
                    throw new InvalidDatatypeValueException("IDInvalid", new object[]{content});
                }
            }

            if (context.IsIdDeclared(content)) {
                throw new InvalidDatatypeValueException("IDNotUnique", new object[]{content});
            }

            context.AddId(content);
        }
    }
}
