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
// (org/apache/xerces/impl/xs/models/XSCMValidator.java, commit d1046958).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Impl.Xs.Models
{
    /// <summary>Note: State of the content model is stored in the validator</summary>
    public interface XSCMValidator
    {
        /// <summary>
        /// This methods to be called on entering a first element whose type
        /// has this content model. It will return the initial state of the content model
        /// </summary>
        /// <returns>Start state of the content model</returns>
        int[] StartContentModel();

        /// <summary>The method corresponds to one transaction in the content model.</summary>
        /// <param name="elementName">the element's qualified name</param>
        /// <param name="state">current state of the content model</param>
        /// <param name="subGroupHandler">the substitution group handler</param>
        /// <param name="eDeclHelper">a helper that allows inquiry of global element declarations</param>
        /// <returns>
        /// element decl or wildcard decl that
        ///         corresponds to the element from the Schema grammar
        /// </returns>
        object OneTransition(QName elementName, int[] state, SubstitutionGroupHandler subGroupHandler, XSElementDeclHelper eDeclHelper);

        /// <summary>The method indicates the end of list of children</summary>
        /// <param name="state">Current state of the content model</param>
        /// <returns>true if the last state was a valid final state</returns>
        bool EndContentModel(int[] state);

        /// <summary>check whether this content violates UPA constraint.</summary>
        /// <param name="subGroupHandler">the substitution group handler</param>
        /// <param name="xsConstraints">the XML Schema Constraint checker</param>
        /// <returns>true if this content model contains other or list wildcard</returns>
        bool CheckUniqueParticleAttribution(SubstitutionGroupHandler subGroupHandler, XSConstraints xsConstraints);

        /// <summary>
        /// Check which elements are valid to appear at this point. This method also
        /// works if the state is in error, in which case it returns what should
        /// have been seen.
        /// </summary>
        /// <param name="state">the current state</param>
        /// <returns>
        /// a Vector whose entries are instances of
        ///               either XSWildcardDecl or XSElementDecl.
        /// </returns>
        ArrayList WhatCanGoHere(int[] state);

        /// <summary>
        /// Returns an array containing information about the current repeating term
        /// or <c>null</c> if no occurrence counting was being performed at the
        /// current state.
        ///
        /// If an array is returned it will have a length == 4 and will contain:
        /// <ul>
        ///  <li>a[0] :: min occurs</li>
        ///  <li>a[1] :: max occurs</li>
        ///  <li>a[2] :: current value of the counter</li>
        ///  <li>a[3] :: identifier for the repeating term</li>
        /// </ul>
        /// </summary>
        /// <param name="state">the current state</param>
        /// <returns>an array containing information about the current repeating term</returns>
        int[] OccurenceInfo(int[] state);

        /// <summary>Returns the name of the term (element or wildcard) for the given identifier.</summary>
        /// <param name="termId">identifier for the element declaration or wildcard</param>
        /// <returns>the name of the element declaration or wildcard</returns>
        string GetTermName(int termId);

        /// <summary>
        /// Checks if this content model has had its min/maxOccurs values reduced for
        /// purposes of speeding up UPA.  If so, this content model should not be used
        /// for any purpose other than checking unique particle attribution
        /// </summary>
        /// <returns>a boolean that says whether this content has been compacted for UPA</returns>
        bool IsCompactedForUPA { get; }

        XSElementDecl FindMatchingElemDecl(QName elementName, SubstitutionGroupHandler subGroupHandler);
    }

    /// <summary>Constants of <see cref="XSCMValidator"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class XSCMValidatorConstants
    {
        public const short FIRST_ERROR = -1;

        // on subsequent errors the validator should not report
        // an error
        //
        public const short SUBSEQUENT_ERROR = -2;
    }
}
