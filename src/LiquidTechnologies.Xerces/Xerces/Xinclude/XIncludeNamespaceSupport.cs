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
// (org/apache/xerces/xinclude/XIncludeNamespaceSupport.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Xni;
using static LiquidTechnologies.Xerces.Xni.NamespaceContextConstants;

namespace LiquidTechnologies.Xerces.Xinclude
{
    /// <summary>
    /// This is an implementation of NamespaceContext which is intended to be used for
    /// XInclude processing.  It enables each context to be marked as invalid, if necessary,
    /// to indicate that the namespaces recorded on those contexts won't be apparent in the
    /// resulting infoset.
    /// </summary>
    public class XIncludeNamespaceSupport : MultipleScopeNamespaceSupport
    {
        /// <summary>This stores whether or not the context at the matching depth was valid.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private bool[] fValidContext;

        public XIncludeNamespaceSupport() : base()
        {
            fValidContext = new bool[8];
        }

        /// <param name="context"></param>
        public XIncludeNamespaceSupport(NamespaceContext context) : base(context)
        {
            fValidContext = new bool[8];
        }

        /// <summary>Pushes a new context onto the stack.</summary>
        public override void PushContext()
        {
            base.PushContext();
            if (fCurrentContext + 1 == fValidContext.Length) {
                bool[] contextarray = new bool[fValidContext.Length * 2];
                Array.Copy(fValidContext, 0, contextarray, 0, fValidContext.Length);
                fValidContext = contextarray;
            }

            fValidContext[fCurrentContext] = true;
        }

        /// <summary>
        /// This method is used to set a context invalid for XInclude namespace processing.
        /// Any context defined by an &lt;include&gt; or &lt;fallback&gt; element is not
        /// valid for processing the include parent's [in-scope namespaces]. Thus, contexts
        /// defined by these elements are set to invalid by the XInclude processor using
        /// this method.
        /// </summary>
        public virtual void SetContextInvalid()
        {
            fValidContext[fCurrentContext] = false;
        }

        /// <summary>
        /// This returns the namespace URI which was associated with the given pretext, in
        /// the context that existed at the include parent of the current element.  The
        /// include parent is the last element, before the current one, which was not set
        /// to an invalid context using setContextInvalid()
        /// </summary>
        /// <param name="prefix">the prefix of the desired URI</param>
        /// <returns>the URI corresponding to the prefix in the context of the include parent</returns>
        public virtual string GetURIFromIncludeParent(string prefix)
        {
            int lastValidContext = fCurrentContext - 1;
            while (lastValidContext > 0 && !fValidContext[lastValidContext]) {
                lastValidContext--;
            }
            return GetURI(prefix, lastValidContext);
        }
    }
}
