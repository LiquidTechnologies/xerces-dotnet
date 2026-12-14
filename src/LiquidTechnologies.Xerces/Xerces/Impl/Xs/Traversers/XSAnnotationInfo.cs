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
// (org/apache/xerces/impl/xs/traversers/XSAnnotationInfo.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Impl.Xs.Opti;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    /// <summary>
    /// Objects of this class contain the textual representation of
    /// an XML schema annotation as well as information on the location
    /// of the annotation in the document it originated from.
    /// </summary>
    public sealed class XSAnnotationInfo // PORT: public in C#: a wider member signature uses it (Java: narrower access).
    {
        /// <summary>Textual representation of annotation. *</summary>
        internal string fAnnotation;

        /// <summary>Line number of &lt;annotation&gt; element. *</summary>
        internal int fLine;

        /// <summary>Column number of &lt;annotation&gt; element. *</summary>
        internal int fColumn;

        /// <summary>Character offset of &lt;annotation&gt; element. *</summary>
        internal int fCharOffset;

        /// <summary>Next annotation. *</summary>
        internal XSAnnotationInfo next;

        internal XSAnnotationInfo(string annotation, int line, int column, int charOffset)
        {
            fAnnotation = annotation;
            fLine = line;
            fColumn = column;
            fCharOffset = charOffset;
        }

        internal XSAnnotationInfo(string annotation, Element annotationDecl)
        {
            fAnnotation = annotation;
            if (annotationDecl is ElementImpl) {
                ElementImpl annotationDeclImpl = (ElementImpl) annotationDecl;
                fLine = annotationDeclImpl.LineNumber;
                fColumn = annotationDeclImpl.ColumnNumber;
                fCharOffset = annotationDeclImpl.CharacterOffset;
            }
            else {
                fLine = -1;
                fColumn = -1;
                fCharOffset = -1;
            }
        }
    }
}
