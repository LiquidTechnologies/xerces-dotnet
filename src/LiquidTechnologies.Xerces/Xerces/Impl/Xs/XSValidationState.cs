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
// (org/apache/xerces/impl/xs/XSValidationState.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl.Validation;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    public sealed class XSValidationState : ConfigurableValidationState // PORT: public in C#: a wider member signature uses it (Java: narrower access).
    {
        private IDContext fIDContext;

        public XSValidationState() : base()
        {
        }

        public override void AddId(string name)
        {
            if (fIDContext == null) {
                base.AddId(name);
            }
            else if (fIdIdrefChecking) {
                fIDContext.Add(name);
            }
        }

        public override bool IsIdDeclared(string name)
        {
            if (fIDContext == null) {
                return base.IsIdDeclared(name);
            }
            return (fIdIdrefChecking) ? fIDContext.IsDeclared(name) : false;
        }

        internal void SetIDContext(IDContext idContext)
        {
            fIDContext = idContext;
        }

        protected internal override bool ContainsID(string name)
        {
            return (fIDContext == null) ? base.ContainsID(name) : fIDContext.ContainsID(name);
        }
    }
}
