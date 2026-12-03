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
// (org/apache/xerces/xs/XSAnnotation.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>This interface represents the Annotation schema component.</summary>
    public interface XSAnnotation : XSObject
    {
        /// <summary>
        /// Write contents of the annotation to the specified object. If the
        /// specified <c>target</c> is a DOM object, in-scope namespace
        /// declarations for <c>annotation</c> element are added as
        /// attribute nodes of the serialized <c>annotation</c>, otherwise
        /// the corresponding events for all in-scope namespace declarations are
        /// sent via the specified document handler.
        /// </summary>
        /// <param name="target">
        /// A target pointer to the annotation target object, i.e.
        ///   <c>org.w3c.dom.Document</c>, <c>org.w3c.dom.Element</c>,
        ///   <c>org.xml.sax.ContentHandler</c>
        /// </param>
        /// <param name="targetType">a target type</param>
        /// <returns>
        /// true if the <c>target</c> is a recognized type and
        ///   supported by this implementation, otherwise false
        /// </returns>
        bool WriteAnnotation(object target, short targetType);

        /// <summary>A text representation of the annotation.</summary>
        /// <returns>a text representation of the annotation</returns>
        string AnnotationString { get; }
    }

    /// <summary>Constants of <see cref="XSAnnotation"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class XSAnnotationConstants
    {
        // TargetType
        /// <summary>The object type is <c>org.w3c.dom.Element</c>.</summary>
        public const short W3C_DOM_ELEMENT = 1;

        /// <summary>The object type is <c>org.xml.sax.ContentHandler</c>.</summary>
        public const short SAX_CONTENTHANDLER = 2;

        /// <summary>The object type is <c>org.w3c.dom.Document</c>.</summary>
        public const short W3C_DOM_DOCUMENT = 3;
    }
}
