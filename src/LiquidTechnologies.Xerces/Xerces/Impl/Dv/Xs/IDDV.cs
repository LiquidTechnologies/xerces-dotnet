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
// (org/apache/xerces/impl/dv/xs/IDDV.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>Represent the schema type "ID"</summary>
    public class IDDV : TypeValidator
    {
        public override short AllowedFacets
        {
            get
            {
                return (XSSimpleTypeDefinitionConstants.FACET_LENGTH | XSSimpleTypeDefinitionConstants.FACET_MINLENGTH | XSSimpleTypeDefinitionConstants.FACET_MAXLENGTH | XSSimpleTypeDefinitionConstants.FACET_PATTERN | XSSimpleTypeDefinitionConstants.FACET_ENUMERATION | XSSimpleTypeDefinitionConstants.FACET_WHITESPACE );
            }
        }

        public override object GetActualValue(string content, ValidationContext context)
        {
            if (!XMLChar.IsValidNCName(content)) {
                throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{content, "NCName"});
            }
            return content;
        }

        public override void CheckExtraRules(object value, ValidationContext context)
        {
            string content = (string)value;
            if (context.IsIdDeclared(content))
                throw new InvalidDatatypeValueException("cvc-id.2", new object[]{content});
            context.AddId(content);
        }
    }
}
