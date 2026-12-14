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
// (org/apache/xerces/stax/ImmutableLocation.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;

namespace LiquidTechnologies.Xerces.Stax
{
    /// <summary>An immutable StAX <c>Location</c>.</summary>
    public class ImmutableLocation : Location
    {
        private readonly int fCharacterOffset;

        private readonly int fColumnNumber;

        private readonly int fLineNumber;

        private readonly string fPublicId;

        private readonly string fSystemId;

        public ImmutableLocation(Location location) : this(location.CharacterOffset, location.ColumnNumber, location.LineNumber, location.PublicId, location.SystemId)
        {
        }

        public ImmutableLocation(int characterOffset, int columnNumber, int lineNumber, string publicId, string systemId)
        {
            fCharacterOffset = characterOffset;
            fColumnNumber = columnNumber;
            fLineNumber = lineNumber;
            fPublicId = publicId;
            fSystemId = systemId;
        }

        public virtual int CharacterOffset
        {
            get
            {
                return fCharacterOffset;
            }
        }

        public virtual int ColumnNumber
        {
            get
            {
                return fColumnNumber;
            }
        }

        public virtual int LineNumber
        {
            get
            {
                return fLineNumber;
            }
        }

        public virtual string PublicId
        {
            get
            {
                return fPublicId;
            }
        }

        public virtual string SystemId
        {
            get
            {
                return fSystemId;
            }
        }
    }
}
