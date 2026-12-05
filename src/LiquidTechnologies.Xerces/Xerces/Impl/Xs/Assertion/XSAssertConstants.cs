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
// (org/apache/xerces/impl/xs/assertion/XSAssertConstants.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Impl.Xs.Assertion
{
    /// <summary>A class containing few constants related to XML Schema 1.1 assertion implementation.</summary>
    public class XSAssertConstants
    {
        // a list of assertion components
        public static string assertList = "ASSERT_LIST";

        // are there any assertions present within an attribute's type
        public static string isAttrHaveAsserts = "ATTRIBUTES_HAVE_ASSERTS";

        // is assertion processing needed for a simpleType->union for an element
        public static string isAssertProcNeededForUnionElem = "ASSERT_PROC_NEEDED_FOR_UNION_ELEM";

        // is assertion processing needed for a simpleType->union for attributes of one element
        public static string isAssertProcNeededForUnionAttr = "ASSERT_PROC_NEEDED_FOR_UNION_ATTR";
    }
}
