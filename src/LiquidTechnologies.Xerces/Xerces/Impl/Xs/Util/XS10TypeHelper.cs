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
// (org/apache/xerces/impl/xs/util/XS10TypeHelper.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Util
{
    /// <summary>Class defining utility/helper methods to support XML Schema 1.0 implementation.</summary>
    public class XS10TypeHelper
    {
        /*
        * Class constructor.
        */
        private XS10TypeHelper()
        {
            // a private constructor, to prohibit instantiating this class from an outside class/application.
            // this is a good practice, since all methods of this class are "static".
        }

        /*
        * Get name of an XSD type definition as a string value (which will typically be the value of "name" attribute of a
        * type definition, or an internal name determined by the validator for anonymous types).
        */
        public static string GetSchemaTypeName(XSTypeDefinition typeDefn)
        {

            string typeNameStr = "";
            if (typeDefn is XSSimpleTypeDefinition) {
                typeNameStr = ((XSSimpleTypeDecl) typeDefn).TypeName;
            }
            else {
                typeNameStr = ((XSComplexTypeDecl) typeDefn).TypeName;
            }

            return typeNameStr;
        }

        // getSchemaTypeName
    }
}
