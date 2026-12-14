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
// (org/apache/xerces/impl/xs/traversers/OverrideTransformer.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    public abstract class OverrideTransformer
    {
        // different type definitions needed to record type of OverrideElement
        // before processing is done
        protected internal const int OVERRIDE_SIMPLE_TYPE = 1;

        protected internal const int OVERRIDE_COMPLEX_TYPE = 2;

        protected internal const int OVERRIDE_ATTRIBUTE_GROUP = 3;

        protected internal const int OVERRIDE_GROUP = 4;

        protected internal const int OVERRIDE_ELEMENT = 5;

        protected internal const int OVERRIDE_NOTATION = 6;

        protected internal const int OVERRIDE_ATTRIBUTE = 7;

        // Constructor - not accessible
        protected internal OverrideTransformer()
        {
        }

        /// <summary>
        /// Any transformer Implementation should implement this method
        /// given a DOM overrideElement, and overridden schema. This method
        /// should give the transformed DOM element.
        /// </summary>
        public abstract Element Transform(Element overrideElement, Element overridenSchema);
    }
}
