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
// (org/apache/xerces/impl/xs/models/XSEmptyCM.java, commit d1046958).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Xni;
using static LiquidTechnologies.Xerces.Impl.Xs.Models.XSCMValidatorConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs.Models
{
    /// <summary>
    /// XSEmptyCM is a derivative of the abstract content model base class that
    /// handles a content model with no children (elements).
    ///
    /// This model validated on the way in.
    /// </summary>
    public class XSEmptyCM : XSCMValidator, XS11CMRestriction.XS11CM
    {
        //
        // Constants
        //
        
        // start the content model: did not see any children
        private const short STATE_START = 0;

        private static readonly ArrayList EMPTY = new ArrayList(0);

        //
        // Data
        //
        private readonly XSOpenContentDecl fOpenContent;

        //
        // Constructors
        //
        
        // Only one instance of an XSEmptyCM with no openContent will be created.
        public XSEmptyCM()
        {
            fOpenContent = null;
        }

        // This constructor will be called when the complexType is empty but
        // contains openContent wildcard
        public XSEmptyCM(XSOpenContentDecl openContent)
        {
            fOpenContent = openContent;
        }

        //
        // XSCMValidator methods
        //
        /// <summary>
        /// This methods to be called on entering a first element whose type
        /// has this content model. It will return the initial state of the content model
        /// </summary>
        /// <returns>Start state of the content model</returns>
        public virtual int[] StartContentModel()
        {
            return (new int[] {STATE_START});
        }

        /// <summary>The method corresponds to one transaction in the content model.</summary>
        /// <param name="elementName">the qualified name of the element</param>
        /// <param name="currentState">Current state</param>
        /// <param name="subGroupHandler">the substitution group handler</param>
        /// <returns>element index corresponding to the element from the Schema grammar</returns>
        public virtual object OneTransition(QName elementName, int[] currentState, SubstitutionGroupHandler subGroupHandler, XSElementDeclHelper eDeclHelper)
        {

            // error state
            if (currentState[0] < 0) {
                currentState[0] = XSCMValidatorConstants.SUBSEQUENT_ERROR;
                return null;
            }

            if (fOpenContent != null) {
                if (AllowExpandedName(fOpenContent.fWildcard, elementName, subGroupHandler, eDeclHelper)) {
                    return fOpenContent;
                }
            }

            currentState[0] = XSCMValidatorConstants.FIRST_ERROR;
            return null;
        }

        /// <summary>The method indicates the end of list of children</summary>
        /// <param name="currentState">Current state of the content model</param>
        /// <returns>true if the last state was a valid final state</returns>
        public virtual bool EndContentModel(int[] currentState)
        {
            int state = currentState[0];

            // restore content model state:

            // error
            if (state < 0) {
                return false;
            }


            return true;
        }

        /// <summary>check whether this content violates UPA constraint.</summary>
        /// <param name="subGroupHandler">the substitution group handler</param>
        /// <param name="xsConstraints">the XML Schema Constraint checker</param>
        /// <returns>true if this content model contains other or list wildcard</returns>
        public virtual bool CheckUniqueParticleAttribution(SubstitutionGroupHandler subGroupHandler, XSConstraints xsConstraints)
        {
            return false;
        }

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
        public virtual ArrayList WhatCanGoHere(int[] state)
        {
            return EMPTY;
        }

        public virtual int[] OccurenceInfo(int[] state)
        {
            return null;
        }

        public virtual string GetTermName(int termId)
        {
            return null;
        }

        public virtual bool IsCompactedForUPA
        {
            get
            {
                return false;
            }
        }

        public virtual XSElementDecl NextElementTransition(int[] s, int[] sn, int[] index)
        {
            return null;
        }

        public virtual XSWildcardDecl NextWildcardTransition(int[] s, int[] sn, int[] index)
        {
            sn[0] = s[0];
            if (fOpenContent == null) {
                return null;
            }
            if (index[0] == -1) {
                index[0] = 0;
                return fOpenContent.fWildcard;
            }
            index[0] = -1;
            return null;
        }

        public virtual bool IsOpenContent(XSWildcardDecl w)
        {
            return fOpenContent != null && fOpenContent.fWildcard == w;
        }

        public virtual bool AllowExpandedName(XSWildcardDecl wildcard, QName curElem, SubstitutionGroupHandler subGroupHandler, XSElementDeclHelper eDeclHelper)
        {
            if (wildcard.AllowQName(curElem)) {
                if (wildcard.fDisallowedDefined && eDeclHelper.GetGlobalElementDecl(curElem) != null) {
                    return false;
                }
                return true;
            }
            return false;
        }

        public virtual IList GetDefinedNames(SubstitutionGroupHandler subGroupHandler)
        {
            return JavaCollections.EMPTY_LIST;
        }

        public virtual void OptimizeStates(XS11CMRestriction.XS11CM @base, int[] b, int[] d, int indexb)
        {
        }

        public virtual XSOpenContentDecl OpenContent
        {
            get
            {
                return fOpenContent;
            }
        }

        public virtual XSElementDecl FindMatchingElemDecl(QName elementName, SubstitutionGroupHandler subGroupHandler)
        {
            return null;
        }
    }
}
