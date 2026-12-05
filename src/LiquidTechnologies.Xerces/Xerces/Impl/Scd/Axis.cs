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
// (org/apache/xerces/impl/scd/Axis.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Impl.Scd
{
    /// <summary>This class represents an Axis of a Step</summary>
    internal sealed class Axis
    {
        private Axis()
        {
        }

        public static readonly string[] AXIS_TYPES = { 
        "schemaAttribute", "schemaElement", "type", "attributeGroup", "group",
        "identityConstraint", "assertion", "alternative", "notation", "model",
        "anyAttribute", "any", "facet", "scope", "context",
        "substitutionGroup", "baseType", "itemType", "memberType", "primitiveType",
        "key", "annotation", "component", "currentComponent", "attributeUse",
        "particle", null};

        public const short SCHEMA_ATTRIBUTE = 0;

        public const short SCHEMA_ELEMENT = 1;

        public const short TYPE = 2;

        public const short ATTRIBUTE_GROUP = 3;

        public const short GROUP = 4;

        public const short IDENTITY_CONSTRAINT = 5;

        public const short ASSERTION = 6;

        public const short ALTERNATIVE = 7;

        public const short NOTATION = 8;

        public const short MODEL = 9;

        public const short ANY_ATTRIBUTE = 10;

        public const short ANY = 11;

        public const short FACET = 12;

        public const short SCOPE = 13;

        public const short CONTEXT = 14;

        public const short SUBSTITUTION_GROUP = 15;

        public const short BASE_TYPE = 16;

        public const short ITEM_TYPE = 17;

        public const short MEMBER_TYPE = 18;

        public const short PRIMITIVE_TYPE = 19;

        public const short KEY = 20;

        public const short ANNOTATION = 21;

        public const short COMPONENT = 22;

        public const short CURRENT_COMPONENT = 23;

        public const short ATTRIBUTE_USE = 24;

        public const short PARTICLE = 25;

        public const short EXTENSION_AXIS = 26;

        public const short SPECIAL_COMPONENT = 27;

        private const short UNKNOWN_AXIS = -1;

        public const short NO_AXIS = 100;

        /// <summary>returns the string representation of an axis</summary>
        /// <param name="axis">the input axis type</param>
        /// <returns>the name of the axis type as a string</returns>
        public static string AxisToString(short axis)
        {
            if (axis >= 0 && axis < AXIS_TYPES.Length) {
                return AXIS_TYPES[axis];
            }
            return null;
        }

        /// <summary>returns the axis type of a name</summary>
        /// <param name="name">: the qname that needs to be tested against the axis names</param>
        /// <returns>the axis type of the qname</returns>
        public static short QnameToAxis(string name)
        {
            for (short i = 0; i < AXIS_TYPES.Length; ++i) {
                if (AXIS_TYPES[i].Equals(name, StringComparison.Ordinal)) {
                    return i;
                }
            }
            return UNKNOWN_AXIS;
        }
    }
}
