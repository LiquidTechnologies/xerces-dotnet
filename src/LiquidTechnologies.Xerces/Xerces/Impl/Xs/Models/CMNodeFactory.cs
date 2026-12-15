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
// (org/apache/xerces/impl/xs/models/CMNodeFactory.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dtd.Models;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Impl.Xs.Models
{
    public class CMNodeFactory
    {
        /// <summary>Property identifier: error reporter.</summary>
        private static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

        /// <summary>property identifier: security manager.</summary>
        private static readonly string SECURITY_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.SECURITY_MANAGER_PROPERTY;

        private static readonly bool DEBUG = false;

        //
        private const int MULTIPLICITY = 1;

        //count of number of nodes created
        private int nodeCount = 0;

        //No. of nodes allowed.
        private int maxNodeLimit;

        /// <summary>
        /// Error reporter. This property identifier is:
        /// http://apache.org/xml/properties/internal/error-reporter
        /// </summary>
        private XMLErrorReporter fErrorReporter;

        // stores defaults for different security holes (maxOccurLimit in current context) if it has
        // been set on the configuration.
        private SecurityManager fSecurityManager = null;

        /// <summary>default constructor</summary>
        public CMNodeFactory()
        {
        }

        public virtual void Reset(XMLComponentManager componentManager)
        {
            fErrorReporter = (XMLErrorReporter)componentManager.GetProperty(ERROR_REPORTER);
            try {
                fSecurityManager = (SecurityManager)componentManager.GetProperty(SECURITY_MANAGER);
                Reset();
            }
            catch (XMLConfigurationException) {
                fSecurityManager = null;
            }
        }

        //reset()
        public virtual void Reset()
        {
            // we are setting the limit of number of nodes to 3 times the maxOccurs value.
            if (fSecurityManager != null) {
                maxNodeLimit = fSecurityManager.MaxOccurNodeLimit * MULTIPLICITY;
            }
        }

        public virtual CMNode GetCMLeafNode(int type, object leaf, int id, int position)
        {
            NodeCountCheck();
            return new XSCMLeaf(type, leaf, id, position) ;
        }

        public virtual CMNode GetCMRepeatingLeafNode(int type, object leaf, int minOccurs, int maxOccurs, int id, int position)
        {
            NodeCountCheck();
            return new XSCMRepeatingLeaf(type, leaf, minOccurs, maxOccurs, id, position);
        }

        public virtual CMNode GetCMUniOpNode(int type, CMNode childNode)
        {
            NodeCountCheck();
            return new XSCMUniOp(type, childNode) ;
        }

        public virtual CMNode GetCMBinOpNode(int type, CMNode leftNode, CMNode rightNode)
        {
            NodeCountCheck() ;
            return new XSCMBinOp(type, leftNode, rightNode) ;
        }

        public virtual void NodeCountCheck()
        {
            if( fSecurityManager != null && nodeCount++ > maxNodeLimit){
                if(DEBUG){
                    Console.Out.WriteLine("nodeCount = " + nodeCount ) ;
                    Console.Out.WriteLine("nodeLimit = " + maxNodeLimit ) ;
                }
                fErrorReporter.ReportError(XSMessageFormatter.SCHEMA_DOMAIN, "maxOccurLimit", new object[]{ JavaInteger.ValueOf(maxNodeLimit) }, XMLErrorReporter.SEVERITY_FATAL_ERROR);
                // similarly to entity manager behaviour, take into accont
                // behaviour if continue-after-fatal-error is set.
                nodeCount = 0;
            }
        }

        //nodeCountCheck()
        
        //reset the node count
        public virtual void ResetNodeCount()
        {
            nodeCount = 0 ;
        }

        /// <summary>
        /// Sets the value of a property. This method is called by the component
        /// manager any time after reset when a property changes value.
        ///
        /// <strong>Note:</strong> Components should silently ignore properties
        /// that do not affect the operation of the component.
        ///
        /// </summary>
        /// <param name="propertyId">the property identifier</param>
        /// <param name="value">the value of the property</param>
        /// <exception cref="XMLConfigurationException">declared but not actually thrown</exception>
        public virtual void SetProperty(string propertyId, object value)
        {

            // Xerces properties
            if (propertyId.StartsWith(Constants.XERCES_PROPERTY_PREFIX, StringComparison.Ordinal)) {
                int suffixLength = propertyId.Length - Constants.XERCES_PROPERTY_PREFIX.Length;

                if (suffixLength == Constants.SECURITY_MANAGER_PROPERTY.Length &&
                    propertyId.EndsWith(Constants.SECURITY_MANAGER_PROPERTY, StringComparison.Ordinal)) {
                    fSecurityManager = (SecurityManager)value;
                    maxNodeLimit = (fSecurityManager != null) ? fSecurityManager.MaxOccurNodeLimit * MULTIPLICITY : 0 ;
                    return;
                }
                if (suffixLength == Constants.ERROR_REPORTER_PROPERTY.Length &&
                    propertyId.EndsWith(Constants.ERROR_REPORTER_PROPERTY, StringComparison.Ordinal)) {
                    fErrorReporter = (XMLErrorReporter)value;
                    return;
                }
            }
        }

        // setProperty(String,Object)
        
        // Called by XS11CMRestriction to make sure we don't use too much memory
        // when we have to represent an "all" model group as a DFA. The parameter
        // "occurs" is the number of distinct states in that DFA.
        internal virtual void TestOccurrences(int occurs)
        {
            if (fSecurityManager != null && (occurs < 0 || occurs > maxNodeLimit)) {
                fErrorReporter.ReportError(XSMessageFormatter.SCHEMA_DOMAIN, "maxOccurLimit", new object[]{ new int?(maxNodeLimit) }, XMLErrorReporter.SEVERITY_FATAL_ERROR);
            }
        }
    }
}
