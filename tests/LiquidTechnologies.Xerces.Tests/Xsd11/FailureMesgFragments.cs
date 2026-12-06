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
// Ported to C# by Liquid Technologies from the Apache Xerces-J XML Schema 1.1 tests
// (org/apache/xerces/tests/FailureMesgFragments.java, xml-schema-1.1-tests commit c4710e26).

using System;
using System.Collections;

namespace LiquidTechnologies.Xerces.Tests.Xsd11
{
    /// <summary>
    /// Represents ONE "error/fatal error/warning" message. Various fragments of ONE "error/fatal error/warning" message
    /// can be stored in this object.
    /// </summary>
    public class FailureMesgFragments
    {
        private IList mesgFragments = null;

        // class constructor
        public FailureMesgFragments()
        {
            mesgFragments = new ArrayList();
        }

        public virtual void SetMessageFragment(string mesgFragment)
        {
            mesgFragments.Add(mesgFragment);
        }

        public virtual IList MessageFragments
        {
            get
            {
                return mesgFragments;
            }
        }
    }
}
