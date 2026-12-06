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
// (org/apache/xerces/xs/XSObject.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>
    /// The <c>XSObject</c> is a base object for the XML Schema component
    /// model.
    /// </summary>
    public interface XSObject
    {
        /// <summary>
        /// The <c>type</c> of this object, i.e.
        /// <c>ELEMENT_DECLARATION</c>.
        /// </summary>
        short Type { get; }

        /// <summary>
        /// The name of type <c>NCName</c>, as defined in XML Namespaces, of
        /// this declaration specified in the <c>{name}</c> property of the
        /// component or <c>null</c> if the definition of this component
        /// does not have a <c>{name}</c> property. For anonymous types,
        /// the processor must construct and expose an anonymous type name that
        /// is distinct from the name of every named type and the name of every
        /// other anonymous type.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// The [target namespace] of this object, or <c>null</c> if it is
        /// unspecified.
        /// </summary>
        string Namespace { get; }

        /// <summary>
        /// A namespace schema information item corresponding to the target
        /// namespace of the component, if it is globally declared; or
        /// <c>null</c> otherwise.
        /// </summary>
        XSNamespaceItem NamespaceItem { get; }
    }
}
