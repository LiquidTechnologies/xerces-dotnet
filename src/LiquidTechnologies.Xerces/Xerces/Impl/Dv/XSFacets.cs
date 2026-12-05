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
// (org/apache/xerces/impl/dv/XSFacets.java, commit d1046958).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Dv
{
    /// <summary>The class used to pass all facets to <see cref="XSSimpleType.ApplyFacets"/>.</summary>
    public class XSFacets
    {
        /// <summary>value of length facet.</summary>
        public int length;

        /// <summary>value of maxScale facet.</summary>
        public int maxScale;

        /// <summary>value of minScale facet.</summary>
        public int minScale;

        /// <summary>value of minLength facet.</summary>
        public int minLength;

        /// <summary>value of maxLength facet.</summary>
        public int maxLength;

        /// <summary>value of whiteSpace facet.</summary>
        public short whiteSpace;

        /// <summary>value of explicitTimezone facet.</summary>
        public short explicitTimezone;

        /// <summary>value of totalDigits facet.</summary>
        public int totalDigits;

        /// <summary>value of fractionDigits facet.</summary>
        public int fractionDigits;

        /// <summary>
        /// string containing value of pattern facet, for multiple patterns values
        /// are ORed together.
        /// </summary>
        public string pattern;

        /// <summary>Vector containing values of Enumeration facet, as String's.</summary>
        public ArrayList enumeration;

        /// <summary>
        /// An array parallel to "Vector enumeration". It contains namespace context
        /// of each enumeration value. Elements of this vector are NamespaceContext
        /// objects.
        /// </summary>
        public ArrayList enumNSDecls;

        /// <summary>value of maxInclusive facet.</summary>
        public string maxInclusive;

        /// <summary>value of maxExclusive facet.</summary>
        public string maxExclusive;

        /// <summary>value of minInclusive facet.</summary>
        public string minInclusive;

        /// <summary>value of minExclusive facet.</summary>
        public string minExclusive;

        /*
        * Vector containing reference to the assert facets. introduced in XML Schema 1.1
        */
        public ArrayList assertFacets;

        public XSAnnotation lengthAnnotation;

        public XSAnnotation minLengthAnnotation;

        public XSAnnotation maxLengthAnnotation;

        public XSAnnotation whiteSpaceAnnotation;

        public XSAnnotation totalDigitsAnnotation;

        public XSAnnotation fractionDigitsAnnotation;

        public XSObjectListImpl patternAnnotations;

        public XSObjectList enumAnnotations;

        public XSAnnotation maxInclusiveAnnotation;

        public XSAnnotation maxExclusiveAnnotation;

        public XSAnnotation minInclusiveAnnotation;

        public XSAnnotation minExclusiveAnnotation;

        public XSAnnotation maxScaleAnnotation;

        //XML Schema 1.1
        public XSAnnotation minScaleAnnotation;

        //XML Schema 1.1
        public XSAnnotation explicitTimezoneAnnotation;

        //XML schema 1.1
        
        // the annotations of the assertions are stored in XSAssertImpl objects
        // stored in the 'assertFacets' Vector.
        public virtual void Reset()
        {
            lengthAnnotation = null;
            minLengthAnnotation = null;
            maxLengthAnnotation = null;
            whiteSpaceAnnotation = null;
            totalDigitsAnnotation = null;
            fractionDigitsAnnotation = null;
            patternAnnotations = null;
            enumAnnotations = null;
            maxInclusiveAnnotation = null;
            maxExclusiveAnnotation = null;
            minInclusiveAnnotation = null;
            minExclusiveAnnotation = null;
            assertFacets = null;
            maxScaleAnnotation = null;//XML Schema 1.1
            minScaleAnnotation = null;//XML Schema 1.1
            explicitTimezoneAnnotation = null; //XML Schema 1.1
        }
    }
}
