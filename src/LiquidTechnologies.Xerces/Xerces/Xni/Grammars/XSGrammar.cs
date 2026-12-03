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
// (org/apache/xerces/xni/grammars/XSGrammar.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Xni.Grammars
{
    /// <summary>
    /// Representing a schema grammar. It contains declaration/definitions from
    /// a certain namespace. When a grammar is preparsed, and its grammar type is
    /// XML Schema, it can be casted to this interface. Objects of this interface
    /// can be converted to XSModel, from which further information about components
    /// in this grammar can be obtained.
    /// </summary>
    public interface XSGrammar : Grammar
    {
        /// <summary>
        /// Return an <c>XSModel</c> that represents components in this schema
        /// grammar and any schema grammars that are imported by this grammar
        /// directly or indirectly.
        /// </summary>
        /// <returns>an <c>XSModel</c> representing this schema grammar</returns>
        XSModel ToXSModel();

        /// <summary>
        /// Return an <c>XSModel</c> that represents components in this schema
        /// grammar and the grammars in the <c>grammars</c> parameter,
        /// any schema grammars that are imported by them directly or indirectly.
        /// </summary>
        /// <param name="grammars">other <c>XSGrammar</c> that will make up the returned <c>XSModel</c></param>
        /// <returns>an <c>XSModel</c> representing these schema grammars</returns>
        XSModel ToXSModel(XSGrammar[] grammars);
    }
}
