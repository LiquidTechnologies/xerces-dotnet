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
// (org/apache/xerces/impl/scd/Step.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Impl.Scd
{
    /// <summary>This class represents a step in an SCP/SCD string.</summary>
    internal class Step
    {
        private readonly short axis;

        private readonly QName nametest;

        private readonly int predicate;

        public Step(short axis, QName nametest, int predicate)
        {
            this.axis = axis;
            this.nametest = nametest;
            this.predicate = predicate;
        }

        /// <summary>returns the axis type of the axis contained in the step</summary>
        /// <returns>the axis type</returns>
        public virtual short AxisType
        {
            get
            {
                return this.axis;
            }
        }

        /// <summary>the string representation of the axis of the step</summary>
        /// <returns>the axis name</returns>
        public virtual string AxisName
        {
            get
            {
                return Axis.AxisToString(axis);
            }
        }

        /// <summary>returns the name test of the step</summary>
        /// <returns>the nametest</returns>
        public virtual QName Nametest
        {
            get
            {
                return this.nametest;
            }
        }

        /// <summary>returns the predicate value of the step</summary>
        /// <returns>the predicate</returns>
        public virtual int Predicate
        {
            get
            {
                return this.predicate;
            }
        }

        /// <summary>prints the content of the axis</summary>
        public override string ToString()
        {
            return "(" +
            "axis=" + Axis.AxisToString(axis) +
            ", nametest=" + ((nametest != null) ? ("{\"" + nametest.uri + "\"" + " \"" + nametest.rawname + "\"}") : null) +
            ", predicate= " + predicate +
            ")";
        }
    }
}
