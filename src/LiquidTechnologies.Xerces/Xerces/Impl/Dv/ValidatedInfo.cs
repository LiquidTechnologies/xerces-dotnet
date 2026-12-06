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
// (org/apache/xerces/impl/dv/ValidatedInfo.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Dv
{
    /// <summary>
    /// Class to get the information back after content is validated. This info
    /// would be filled by validate().
    /// </summary>
    public class ValidatedInfo : XSValue
    {
        /// <summary>The normalized value of a string value</summary>
        public string normalizedValue;

        /// <summary>
        /// The actual value from a string value (QName, Boolean, etc.)
        /// An array of Objects if the type is a list.
        /// </summary>
        public object actualValue;

        /// <summary>
        /// The type of the actual value. It's one of the _DT constants
        /// defined in XSConstants.java. The value is used to indicate
        /// the most specific built-in type.
        /// (i.e. short instead of decimal or integer).
        /// </summary>
        public short actualValueType;

        /// <summary>The declared type of the value.</summary>
        public XSSimpleType actualType;

        /// <summary>
        /// If the type is a union type, then the member type which
        /// actually validated the string value.
        /// </summary>
        public XSSimpleType memberType;

        /// <summary>
        /// If
        /// 1. the type is a union type where one of the member types is a list, or
        ///    if the type is a list; and
        /// 2. the item type of the list is a union type
        /// then an array of member types used to validate the values.
        /// </summary>
        public XSSimpleType[] memberTypes;

        /// <summary>
        /// In the case the value is a list or a list of unions, this value
        /// indicates the type(s) of the items in the list.
        /// For a normal list, the length of the array is 1; for list of unions,
        /// the length of the array is the same as the length of the list.
        /// </summary>
        public ShortList itemValueTypes;

        /// <summary>reset the state of this object</summary>
        public virtual void Reset()
        {
            this.normalizedValue = null;
            this.actualValue = null;
            this.actualValueType = XSConstants.UNAVAILABLE_DT;
            this.actualType = null;
            this.memberType = null;
            this.memberTypes = null;
            this.itemValueTypes = null;
        }

        /// <summary>
        /// Return a string representation of the value. If there is an actual
        /// value, use toString; otherwise, use the normalized value.
        /// </summary>
        public virtual string StringValue()
        {
            if (actualValue == null) {
                return normalizedValue;
            }
            else {
                return LiquidTechnologies.Xerces.Compat.JavaString.ValueOf(actualValue);
            }
        }

        /// <summary>
        /// Returns true if the two ValidatedInfo objects can be compared in the same
        /// value space.
        /// </summary>
        public static bool IsComparable(ValidatedInfo info1, ValidatedInfo info2)
        {
            short primitiveType1 = ConvertToPrimitiveKind(info1.actualValueType);
            short primitiveType2 = ConvertToPrimitiveKind(info2.actualValueType);
            if (primitiveType1 != primitiveType2) {
                return (primitiveType1 == XSConstants.ANYSIMPLETYPE_DT && primitiveType2 == XSConstants.STRING_DT ||
                        primitiveType1 == XSConstants.STRING_DT && primitiveType2 == XSConstants.ANYSIMPLETYPE_DT);
            }
            else if (primitiveType1 == XSConstants.LIST_DT || primitiveType1 == XSConstants.LISTOFUNION_DT) {
                ShortList typeList1 = info1.itemValueTypes;
                ShortList typeList2 = info2.itemValueTypes;
                int typeList1Length = typeList1 != null ? typeList1.Length : 0;
                int typeList2Length = typeList2 != null ? typeList2.Length : 0;
                if (typeList1Length != typeList2Length) {
                    return false;
                }
                for (int i = 0; i < typeList1Length; ++i) {
                    short primitiveItem1 = ConvertToPrimitiveKind(typeList1.Item(i));
                    short primitiveItem2 = ConvertToPrimitiveKind(typeList2.Item(i));
                    if (primitiveItem1 != primitiveItem2) {
                        if (primitiveItem1 == XSConstants.ANYSIMPLETYPE_DT && primitiveItem2 == XSConstants.STRING_DT ||
                            primitiveItem1 == XSConstants.STRING_DT && primitiveItem2 == XSConstants.ANYSIMPLETYPE_DT) {
                            continue;
                        }
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>Returns the primitive type of the given type.</summary>
        /// <param name="valueType">A value type as defined in XSConstants.</param>
        /// <returns>The primitive type from which valueType was derived.</returns>
        private static short ConvertToPrimitiveKind(short valueType)
        {
            /** Primitive datatypes. */
            if (valueType <= XSConstants.NOTATION_DT) {
                return valueType;
            }
            /** Types derived from string. */
            if (valueType <= XSConstants.ENTITY_DT) {
                return XSConstants.STRING_DT;
            }
            /** Types derived from decimal. */
            if (valueType <= XSConstants.POSITIVEINTEGER_DT) {
                return XSConstants.DECIMAL_DT;
            }
            /** Other types. */
            return valueType;
        }

        // XSValue methods
        public virtual object ActualValue
        {
            get
            {
                return actualValue;
            }
        }

        public virtual short ActualValueType
        {
            get
            {
                return actualValueType;
            }
        }

        public virtual ShortList ListValueTypes
        {
            get
            {
                return itemValueTypes == null ? ShortListImpl.EMPTY_LIST : itemValueTypes;
            }
        }

        public virtual XSObjectList MemberTypeDefinitions
        {
            get
            {
                if (memberTypes == null) {
                    return XSObjectListImpl.EMPTY_LIST;
                }
                return new XSObjectListImpl(memberTypes, memberTypes.Length);
            }
        }

        public virtual string NormalizedValue
        {
            get
            {
                return normalizedValue;
            }
        }

        public virtual XSSimpleTypeDefinition TypeDefinition
        {
            get
            {
                return actualType;
            }
        }

        public virtual XSSimpleTypeDefinition MemberTypeDefinition
        {
            get
            {
                return memberType;
            }
        }

        public virtual void CopyFrom(XSValue o)
        {
            if (o == null) {
                Reset();
            }
            else if (o is ValidatedInfo) {
                ValidatedInfo other = (ValidatedInfo)o;
                normalizedValue = other.normalizedValue;
                actualValue = other.actualValue;
                actualValueType = other.actualValueType;
                actualType = other.actualType;
                memberType = other.memberType;
                memberTypes = other.memberTypes;
                itemValueTypes = other.itemValueTypes;
            }
            else {
                normalizedValue = o.NormalizedValue;
                actualValue = o.ActualValue;
                actualValueType = o.ActualValueType;
                actualType = (XSSimpleType)o.TypeDefinition;
                memberType = (XSSimpleType)o.MemberTypeDefinition;
                XSSimpleType realType = memberType == null ? actualType : memberType;
                if (realType != null && realType.BuiltInKind == XSConstants.LISTOFUNION_DT) {
                    XSObjectList members = o.MemberTypeDefinitions;
                    memberTypes = new XSSimpleType[members.Length];
                    for (int i = 0; i < members.Length; i++) {
                        memberTypes[i] = (XSSimpleType)members.Item(i);
                    }
                }
                else {
                    memberTypes = null;
                }
                itemValueTypes = o.ListValueTypes;
            }
        }
    }
}
