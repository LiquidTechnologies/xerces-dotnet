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
// (org/apache/xerces/impl/xpath/regex/Match.java, commit d1046958).

using System;
using System.Runtime.CompilerServices;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Impl.Xpath.Regex
{
    /// <summary>An instance of this class has ranges captured in matching.</summary>
    /// <seealso cref="RegularExpression.Matches"/>
    /// <seealso cref="RegularExpression.Matches"/>
    /// <seealso cref="RegularExpression.Matches"/>
    /// <seealso cref="RegularExpression.Matches"/>
    /// <seealso cref="RegularExpression.Matches"/>
    public class Match
    {
        internal int[] beginpos = null;

        internal int[] endpos = null;

        internal int nofgroups = 0;

        internal CharacterIterator ciSource = null;

        internal string strSource = null;

        internal char[] charSource = null;

        /// <summary>Creates an instance.</summary>
        public Match()
        {
        }

        [MethodImpl(MethodImplOptions.Synchronized)]
        public virtual object Clone()
        {
            Match ma = new Match();
            if (this.nofgroups > 0) {
                ma.NumberOfGroups = this.nofgroups;
                if (this.ciSource != null)  ma.SetSource(this.ciSource);
                if (this.strSource != null)  ma.SetSource(this.strSource);
                for (int i = 0;  i < this.nofgroups;  i ++) {
                    ma.SetBeginning(i, this.GetBeginning(i));
                    ma.SetEnd(i, this.GetEnd(i));
                }
            }
            return ma;
        }

        protected internal virtual void SetSource(CharacterIterator ci)
        {
            this.ciSource = ci;
            this.strSource = null;
            this.charSource = null;
        }

        protected internal virtual void SetSource(string str)
        {
            this.ciSource = null;
            this.strSource = str;
            this.charSource = null;
        }

        protected internal virtual void SetSource(char[] chars)
        {
            this.ciSource = null;
            this.strSource = null;
            this.charSource = chars;
        }

        protected internal virtual void SetBeginning(int index, int v)
        {
            this.beginpos[index] = v;
        }

        protected internal virtual void SetEnd(int index, int v)
        {
            this.endpos[index] = v;
        }

        /// <summary>
        /// Return the number of regular expression groups.
        /// This method returns 1 when the regular expression has no capturing-parenthesis.
        /// </summary>
        public virtual int NumberOfGroups
        {
            get
            {
                if (this.nofgroups <= 0)
                    throw new InvalidOperationException("A result is not set.");
                return this.nofgroups;
            }
            protected internal set
            {
                int oldn = this.nofgroups;
                this.nofgroups = value;
                if (oldn <= 0
                    || oldn < value || value*2 < oldn) {
                    this.beginpos = new int[value];
                    this.endpos = new int[value];
                }
                for (int i = 0;  i < value;  i ++) {
                    this.beginpos[i] = -1;
                    this.endpos[i] = -1;
                }
            }
        }

        /// <summary>Return a start position in the target text matched to specified regular expression group.</summary>
        /// <param name="index">Less than <c>getNumberOfGroups()</c>.</param>
        public virtual int GetBeginning(int index)
        {
            if (this.beginpos == null)
                throw new InvalidOperationException("A result is not set.");
            if (index < 0 || this.nofgroups <= index)
                throw new ArgumentException("The parameter must be less than "
                                                   +this.nofgroups+": "+index);
            return this.beginpos[index];
        }

        /// <summary>Return an end position in the target text matched to specified regular expression group.</summary>
        /// <param name="index">Less than <c>getNumberOfGroups()</c>.</param>
        public virtual int GetEnd(int index)
        {
            if (this.endpos == null)
                throw new InvalidOperationException("A result is not set.");
            if (index < 0 || this.nofgroups <= index)
                throw new ArgumentException("The parameter must be less than "
                                                   +this.nofgroups+": "+index);
            return this.endpos[index];
        }

        /// <summary>Return an substring of the target text matched to specified regular expression group.</summary>
        /// <param name="index">Less than <c>getNumberOfGroups()</c>.</param>
        public virtual string GetCapturedText(int index)
        {
            if (this.beginpos == null)
                throw new InvalidOperationException("match() has never been called.");
            if (index < 0 || this.nofgroups <= index)
                throw new ArgumentException("The parameter must be less than "
                                                   +this.nofgroups+": "+index);
            string ret;
            int begin = this.beginpos[index], end = this.endpos[index];
            if (begin < 0 || end < 0)  return null;
            if (this.ciSource != null) {
                ret = REUtil.Substring(this.ciSource, begin, end);
            } else if (this.strSource != null) {
                ret = this.strSource.Substring(begin, end - begin);
            } else {
                ret = new string(this.charSource, begin, end-begin);
            }
            return ret;
        }
    }
}
