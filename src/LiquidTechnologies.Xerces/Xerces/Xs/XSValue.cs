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
// (org/apache/xerces/xs/XSValue.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>Represents an actual value of a simple type.</summary>
    public interface XSValue
    {
        /// <summary>The schema normalized value.</summary>
        string NormalizedValue { get; }

        /// <summary>The actual value. <c>null</c> if the value is in error.</summary>
        object ActualValue { get; }

        /// <summary>
        /// The declared simple type definition used to validate this value.
        /// It can be a union type.
        /// </summary>
        XSSimpleTypeDefinition TypeDefinition { get; }

        /// <summary>
        /// If the declared simple type definition is a union, return the member
        /// type actually used to validate the value. Otherwise null.
        /// </summary>
        XSSimpleTypeDefinition MemberTypeDefinition { get; }

        /// <summary>
        /// If <c>getTypeDefinition()</c> returns a list type whose item type
        /// is a union type, then this method returns a list with the same length
        /// as the value list, for simple types that actually validated
        /// the corresponding item in the value.
        /// </summary>
        XSObjectList MemberTypeDefinitions { get; }

        /// <summary>
        /// The actual value built-in datatype, e.g.
        /// <c>STRING_DT, SHORT_DT</c>. If the type definition of this
        /// value is a list type definition, this method returns
        /// <c>LIST_DT</c>. If the type definition of this value is a list
        /// type definition whose item type is a union type definition, this
        /// method returns <c>LISTOFUNION_DT</c>. To query the actual value
        /// of the list or list of union type definitions use
        /// <c>itemValueTypes()</c>.
        /// </summary>
        short ActualValueType { get; }

        /// <summary>
        /// In the case the actual value represents a list, i.e. the
        /// <c>actualNormalizedValueType</c> is <c>LIST_DT</c>, the
        /// returned array consists of one type kind which represents the itemType
        /// . For example:
        /// <pre> &lt;simpleType name="listtype"&gt; &lt;list
        /// itemType="positiveInteger"/&gt; &lt;/simpleType&gt; &lt;element
        /// name="list" type="listtype"/&gt; ... &lt;list&gt;1 2 3&lt;/list&gt; </pre>
        ///
        /// The <c>schemaNormalizedValue</c> value is "1 2 3", the
        /// <c>actualNormalizedValueType</c> value is <c>LIST_DT</c>,
        /// and the <c>itemValueTypes</c> is an array of size 1 with the
        /// value <c>POSITIVEINTEGER_DT</c>.
        /// <br> If the actual value represents a list type definition whose item
        /// type is a union type definition, i.e. <c>LISTOFUNION_DT</c>,
        /// for each actual value in the list the array contains the
        /// corresponding memberType kind. For example:
        /// <pre> &lt;simpleType
        /// name='union_type' memberTypes="integer string"/&gt; &lt;simpleType
        /// name='listOfUnion'&gt; &lt;list itemType='union_type'/&gt;
        /// &lt;/simpleType&gt; &lt;element name="list" type="listOfUnion"/&gt;
        /// ... &lt;list&gt;1 2 foo&lt;/list&gt; </pre>
        ///  The
        /// <c>schemaNormalizedValue</c> value is "1 2 foo", the
        /// <c>actualNormalizedValueType</c> is <c>LISTOFUNION_DT</c>
        /// , and the <c>itemValueTypes</c> is an array of size 3 with the
        /// following values: <c>INTEGER_DT, INTEGER_DT, STRING_DT</c>.
        /// </summary>
        ShortList ListValueTypes { get; }
    }
}
