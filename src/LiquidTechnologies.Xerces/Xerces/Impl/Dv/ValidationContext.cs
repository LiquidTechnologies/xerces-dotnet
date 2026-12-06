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
// (org/apache/xerces/impl/dv/ValidationContext.java, commit 12a1d295).

using System;
using System.Globalization;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;

namespace LiquidTechnologies.Xerces.Impl.Dv
{
    /// <summary>
    /// ValidationContext has all the information required for the
    /// validation of: id, idref, entity, notation, qname
    /// </summary>
    public interface ValidationContext
    {
        // whether to validate against facets
        bool NeedFacetChecking();

        // whether to do extra id/idref/entity checking
        bool NeedExtraChecking();

        // whether we need to normalize the value that is passed!
        bool NeedToNormalize();

        // are namespaces relevant in this context?
        bool UseNamespaces();

        // entity
        bool IsEntityDeclared(string name);

        bool IsEntityUnparsed(string name);

        // id
        bool IsIdDeclared(string name);

        void AddId(string name);

        // idref
        void AddIdRef(string name);

        // get symbol from symbol table
        string GetSymbol(string symbol);

        // qname
        string GetURI(string prefix);

        // Locale
        CultureInfo Locale { get; }

        // TypeValidatorHelper
        TypeValidatorHelper TypeValidatorHelper { get; }

        // Datatype XML version
        short DatatypeXMLVersion { get; }
    }
}
