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
// (org/apache/xerces/dom/DOMErrorImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Xni.Parser;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.DOMErrorConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// <c>DOMErrorImpl</c> is an implementation that describes an error.
    /// <strong>Note:</strong> The error object that describes the error
    /// might be reused by Xerces implementation, across multiple calls to the
    /// handleEvent method on DOMErrorHandler interface.
    ///
    /// See also the <a href='http://www.w3.org/TR/2001/WD-DOM-Level-3-Core-20010913'>Document Object Model (DOM) Level 3 Core Specification</a>.
    /// </summary>
    public class DOMErrorImpl : DOMError
    {
        //
        // Data
        //
        public short fSeverity = DOMErrorConstants.SEVERITY_WARNING;

        public string fMessage = null;

        public DOMLocatorImpl fLocator = new DOMLocatorImpl();

        public Exception fException = null;

        public string fType;

        public object fRelatedData;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public DOMErrorImpl()
        {
        }

        /// <summary>Exctracts information from XMLParserException)</summary>
        public DOMErrorImpl(short severity, XMLParseException exception)
        {
            fSeverity = severity;
            fException = exception;
            fLocator = CreateDOMLocator(exception);
        }

        /// <summary>
        /// The severity of the error, either <c>SEVERITY_WARNING</c>,
        /// <c>SEVERITY_ERROR</c>, or <c>SEVERITY_FATAL_ERROR</c>.
        /// </summary>
        public virtual short Severity
        {
            get
            {
                return fSeverity;
            }
        }

        /// <summary>An implementation-specific string describing the error that occurred</summary>
        public virtual string Message
        {
            get
            {
                return fMessage;
            }
        }

        /// <summary>The location of the error.</summary>
        public virtual DOMLocator Location
        {
            get
            {
                return fLocator;
            }
        }

        // method to get the DOMLocator Object
        private DOMLocatorImpl CreateDOMLocator(XMLParseException exception)
        {
            // assuming DOMLocator wants the *expanded*, not the literal, URI of the doc... - neilg
            return new DOMLocatorImpl(exception.LineNumber,
                                      exception.ColumnNumber,
                                      exception.CharacterOffset,
                                      exception.ExpandedSystemId);
        }

        // createDOMLocator()
        /// <summary>
        /// The related platform dependent exception if any.exception is a reserved
        /// word, we need to rename it.Change to "relatedException". (F2F 26 Sep
        /// 2001)
        /// </summary>
        public virtual object RelatedException
        {
            get
            {
                return fException;
            }
        }

        public virtual void Reset()
        {
            fSeverity = DOMErrorConstants.SEVERITY_WARNING;
            fException = null;
        }

        public virtual string Type
        {
            get
            {
                return fType;
            }
        }

        public virtual object RelatedData
        {
            get
            {
                return fRelatedData;
            }
        }
    }
}
