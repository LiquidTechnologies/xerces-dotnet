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
// (org/apache/xerces/xs/XSImplementation.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>
    /// This interface allows one to retrieve an instance of <c>XSLoader</c>.
    /// This interface should be implemented on the same object that implements
    /// DOMImplementation.
    /// </summary>
    public interface XSImplementation
    {
        /// <summary>
        /// A list containing the versions of XML Schema documents recognized by
        /// this <c>XSImplemenation</c>.
        /// </summary>
        StringList RecognizedVersions { get; }

        /// <summary>
        /// Creates a new XSLoader. The newly constructed loader may then be
        /// configured and used to load XML Schemas.
        /// </summary>
        /// <param name="versions">
        /// A list containing the versions of XML Schema
        ///   documents which can be loaded by the <c>XSLoader</c> or
        ///   <c>null</c> to permit XML Schema documents of any recognized
        ///   version to be loaded by the XSLoader.
        /// </param>
        /// <returns>An XML Schema loader.</returns>
        /// <exception cref="XSException">
        /// NOT_SUPPORTED_ERR: Raised if the implementation does not support one
        ///   of the specified versions.
        /// </exception>
        XSLoader CreateXSLoader(StringList versions);

        /// <summary>Creates an immutable <c>StringList</c> from the given array of <c>String</c>s.</summary>
        /// <param name="values">the array containing the <c>String</c> values that will be placed in the list</param>
        /// <returns>an immutable <c>StringList</c> from the given array of <c>String</c>s</returns>
        StringList CreateStringList(string[] values);

        /// <summary>Creates an immutable <c>LSInputList</c> from the given array of <c>LSInput</c>s.</summary>
        /// <param name="values">the array containing the <c>LSInput</c> values that will be placed in the list</param>
        /// <returns>an immutable <c>LSInputList</c> from the given array of <c>LSInput</c>s</returns>
        LSInputList CreateLSInputList(LSInput[] values);
    }
}
