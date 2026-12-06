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
// (org/apache/xerces/impl/xs/models/XSAllCM.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Xni;
using static LiquidTechnologies.Xerces.Impl.Xs.Models.XSCMValidatorConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs.Models
{
    /// <summary>XSAllCM implements XSCMValidator and handles &lt;all&gt;.</summary>
    public class XSAllCM : XSCMValidator
    {
        //
        // Constants
        //
        
        // start the content model: did not see any children
        private const short STATE_START = 0;

        private const short STATE_VALID = 1;

        private const short STATE_CHILD = 1;

        //
        // Data
        //
        private readonly XSElementDecl[] fAllElements;

        private readonly bool[] fIsOptionalElement;

        private readonly bool fHasOptionalContent;

        private int fNumElements = 0;

        private readonly short fSchemaVersion;

        //
        // Constructors
        //
        public XSAllCM(bool hasOptionalContent, int size, short schemaVersion)
        {
            fHasOptionalContent = hasOptionalContent;
            fAllElements = new XSElementDecl[size];
            fIsOptionalElement = new bool[size];
            fSchemaVersion = schemaVersion;
        }

        public virtual void AddElement(XSElementDecl element, bool isOptional)
        {
            fAllElements[fNumElements] = element;
            fIsOptionalElement[fNumElements] = isOptional;
            fNumElements++;
        }

        //
        // XSCMValidator methods
        //
        /// <summary>
        /// This methods to be called on entering a first element whose type
        /// has this content model. It will return the initial state of the
        /// content model
        /// </summary>
        /// <returns>Start state of the content model</returns>
        public virtual int[] StartContentModel()
        {

            int[] state = new int[fNumElements + 1];

            for (int i = 0; i <= fNumElements; i++) {
                state[i] = STATE_START;
            }
            return state;
        }

        // convinient method: when error occurs, to find a matching decl
        // from the candidate elements.
        internal virtual object FindMatchingDecl(QName elementName, SubstitutionGroupHandler subGroupHandler)
        {
            object matchingDecl = null;
            for (int i = 0; i < fNumElements; i++) {
                matchingDecl = subGroupHandler.GetMatchingElemDecl(elementName, fAllElements[i], fSchemaVersion/*Constants.SCHEMA_VERSION_1_0*/);
                if (matchingDecl != null)
                    break;
            }
            return matchingDecl;
        }

        /// <summary>The method corresponds to one transition in the content model.</summary>
        /// <param name="elementName"></param>
        /// <param name="currentState">Current state</param>
        /// <returns>an element decl object</returns>
        public virtual object OneTransition(QName elementName, int[] currentState, SubstitutionGroupHandler subGroupHandler, XSElementDeclHelper eDeclHelper)
        {

            // error state
            if (currentState[0] < 0) {
                currentState[0] = XSCMValidatorConstants.SUBSEQUENT_ERROR;
                return FindMatchingDecl(elementName, subGroupHandler);
            }

            // seen child
            currentState[0] = STATE_CHILD;

            object matchingDecl = null;

            for (int i = 0; i < fNumElements; i++) {
                // we only try to look for a matching decl if we have not seen
                // this element yet.
                if (currentState[i+1] != STATE_START)
                    continue;
                matchingDecl = subGroupHandler.GetMatchingElemDecl(elementName, fAllElements[i], fSchemaVersion/*Constants.SCHEMA_VERSION_1_0*/);
                if (matchingDecl != null) {
                    // found the decl, mark this element as "seen".
                    currentState[i+1] = STATE_VALID;
                    return matchingDecl;
                }
            }

            // couldn't find the decl, change to error state.
            currentState[0] = XSCMValidatorConstants.FIRST_ERROR;
            return FindMatchingDecl(elementName, subGroupHandler);
        }

        /// <summary>The method indicates the end of list of children</summary>
        /// <param name="currentState">Current state of the content model</param>
        /// <returns>true if the last state was a valid final state</returns>
        public virtual bool EndContentModel(int[] currentState)
        {

            int state = currentState[0];

            if (state == XSCMValidatorConstants.FIRST_ERROR || state == XSCMValidatorConstants.SUBSEQUENT_ERROR) {
                return false;
            }

            // If <all> has minOccurs of zero and there are
            // no children to validate, it is trivially valid
            if (fHasOptionalContent && state == STATE_START) {
                return true;
            }

            for (int i = 0; i < fNumElements; i++) {
                // if one element is required, but not present, then error
                if (!fIsOptionalElement[i] && currentState[i+1] == STATE_START)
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
            // check whether there is conflict between any two leaves
            for (int i = 0; i < fNumElements; i++) {
                for (int j = i+1; j < fNumElements; j++) {
                    if (xsConstraints.OverlapUPA(fAllElements[i], fAllElements[j], subGroupHandler)) {
                        // REVISIT: do we want to report all errors? or just one?
                        throw new XMLSchemaException("cos-nonambig", new object[]{fAllElements[i].ToString(),
                                                                                  fAllElements[j].ToString()});
                    }
                }
            }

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
            ArrayList ret = new ArrayList();
            for (int i = 0; i < fNumElements; i++) {
                // we only try to look for a matching decl if we have not seen
                // this element yet.
                if (state[i+1] == STATE_START)
                    ret.Add(fAllElements[i]);
            }
            return ret;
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

        public virtual XSElementDecl FindMatchingElemDecl(QName elementName, SubstitutionGroupHandler subGroupHandler)
        {
            for (int i = 1; i < fNumElements; i++) {
                XSElementDecl matchingDecl = subGroupHandler.GetMatchingElemDecl(elementName, fAllElements[i], Constants.SCHEMA_VERSION_1_0);
                if (matchingDecl != null) {
                    return matchingDecl;
                }
            }

            return null;
        }
    }
}
