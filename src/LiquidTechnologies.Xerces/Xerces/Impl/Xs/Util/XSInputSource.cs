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
// (org/apache/xerces/impl/xs/util/XSInputSource.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Xni.Parser;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Util
{
    public sealed class XSInputSource : XMLInputSource
    {
        private SchemaGrammar[] fGrammars;

        private XSObject[] fComponents;

        public XSInputSource(SchemaGrammar[] grammars) : base(null, null, null)
        {

            fGrammars = grammars;
            fComponents = null;
        }

        public XSInputSource(XSObject[] component) : base(null, null, null)
        {

            fGrammars = null;
            fComponents = component;
        }

        public SchemaGrammar[] Grammars
        {
            get
            {
                return fGrammars;
            }
            set
            {
                fGrammars = value;
            }
        }

        public XSObject[] Components
        {
            get
            {
                return fComponents;
            }
            set
            {
                fComponents = value;
            }
        }
    }
}
