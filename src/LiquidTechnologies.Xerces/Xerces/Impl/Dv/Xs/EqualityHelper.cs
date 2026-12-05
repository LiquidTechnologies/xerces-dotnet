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
// (org/apache/xerces/impl/dv/xs/EqualityHelper.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Xs;
using ListData = LiquidTechnologies.Xerces.Impl.Dv.Xs.ListDV.ListData;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    public class EqualityHelper
    {
        // private constructor
        private EqualityHelper()
        {
        }

        // public methods
        /// <summary>Compare 2 actual values</summary>
        public static bool IsEqual(object value1, object value2, short value1Type, short value2Type, ShortList typeList1, ShortList typeList2, short schemaVersion)
        {
            if (schemaVersion == Constants.SCHEMA_VERSION_1_1) {
                return IsEqual11(value1, value2, value1Type, value2Type, typeList1, typeList2);
            }

            return IsEqual(value1, value2, value1Type, value2Type, typeList1, typeList2);
        }

        public static bool IsEqual(ValidatedInfo value1, ValidatedInfo value2, short schemaVersion)
        {
            if (schemaVersion == Constants.SCHEMA_VERSION_1_1) {
                return IsEqual11(value1.actualValue, value2.actualValue,
                        value1.actualValueType, value2.actualValueType,
                        value1.itemValueTypes, value2.itemValueTypes);
            }

            return IsEqual(value1.actualValue, value2.actualValue,
                    value1.actualValueType, value2.actualValueType,
                    value1.itemValueTypes, value2.itemValueTypes);
        }

        // private XML Schema 1.0 methods
        private static bool IsEqual(object value1, object value2, short value1Type, short value2Type, ShortList typeList1, ShortList typeList2)
        {

            if (!IsTypeComparable(value1Type, value2Type, typeList1, typeList2)) {
                return false;
            }

            if (value1 == value2) {
                return true;
            }

            if (value1 == null || value2 == null) {
                return false;
            }

            return value1.Equals(value2);
        }

        private static bool IsTypeComparable(short type1, short type2, ShortList typeList1, ShortList typeList2)
        {

            short primitiveType1 = ConvertToPrimitiveKind(type1);
            short primitiveType2 = ConvertToPrimitiveKind(type2);

            // Same types
            if (primitiveType1 == primitiveType2) {
                if (primitiveType1 == XSConstants.LIST_DT) {
                    return IsListTypeComparable(typeList1, typeList2);
                }

                return true;
            }

            // Different types
            return (primitiveType1 == XSConstants.ANYSIMPLETYPE_DT && primitiveType2 == XSConstants.STRING_DT ||
                    primitiveType1 == XSConstants.STRING_DT && primitiveType2 == XSConstants.ANYSIMPLETYPE_DT);
        }

        // private XML Schema 1.1 methods
        private static bool IsEqual11(object value1, object value2, short value1Type, short value2Type, ShortList typeList1, ShortList typeList2)
        {

            if (!IsType11Comparable(value1Type, value2Type, typeList1, typeList2)) {
                return false;
            }

            if (value1 == value2) {
                return true;
            }

            if (value1 == null || value2 == null) {
                return false;
            }

            if (value1 is ListData) {
                if (!(value2 is ListData)) {
                    ListData listData = (ListData) value1;
                    if (listData.Length != 1) {
                        return false;
                    }
                    value1 = listData.Get(0);
                }
            }
            else if (value2 is ListData) {
                ListData listData = (ListData) value2;
                if (listData.Length != 1) {
                    return false;
                }
                value2 = listData.Get(0);
            }

            return value1.Equals(value2);
        }

        private static bool IsType11Comparable(short type1, short type2, ShortList typeList1, ShortList typeList2)
        {

            short primitiveType1 = ConvertToPrimitiveKind(type1);
            short primitiveType2 = ConvertToPrimitiveKind(type2);

            // Same types
            if (primitiveType1 == primitiveType2) {
                if (primitiveType1 == XSConstants.LIST_DT) {
                    return IsListTypeComparable(typeList1, typeList2);
                }

                return true;
            }

            // Different types
            // Check singleton list vs atomic
            if (primitiveType1 == XSConstants.LIST_DT) {
                if (typeList1 == null || typeList1.Length != 1) {
                    return false;
                }
                return IsType11Comparable(typeList1.Item(0), primitiveType2, null, null);
            }
            else if (primitiveType2 == XSConstants.LIST_DT) {
                if (typeList2 == null || typeList2.Length != 1) {
                    return false;
                }
                return IsType11Comparable(primitiveType1, typeList2.Item(0), null, null);
            }

            return (primitiveType1 == XSConstants.ANYSIMPLETYPE_DT && primitiveType2 == XSConstants.STRING_DT ||
                    primitiveType1 == XSConstants.STRING_DT && primitiveType2 == XSConstants.ANYSIMPLETYPE_DT);
        }

        // Private common methods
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

            /** List datatypes */
            if (valueType == XSConstants.LIST_DT || valueType == XSConstants.LISTOFUNION_DT) {
                return XSConstants.LIST_DT;
            }
            /** Other types. */
            return valueType;
        }

        private static bool IsListTypeComparable(ShortList typeList1, ShortList typeList2)
        {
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

            return true;
        }
    }
}
