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
// (org/apache/xerces/util/IntStack.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// A simple integer based stack.
    ///
    /// moved to org.apache.xerces.util by neilg to support the
    /// XPathMatcher.
    /// </summary>
    public sealed class IntStack
    {
        //
        // Data
        //
        /// <summary>Stack depth.</summary>
        private int fDepth;

        /// <summary>Stack data.</summary>
        private int[] fData;

        //
        // Public methods
        //
        /// <summary>Returns the size of the stack.</summary>
        public int Size()
        {
            return fDepth;
        }

        /// <summary>Pushes a value onto the stack.</summary>
        public void Push(int value)
        {
            EnsureCapacity(fDepth + 1);
            fData[fDepth++] = value;
        }

        /// <summary>Peeks at the top of the stack.</summary>
        public int Peek()
        {
            return fData[fDepth - 1];
        }

        /// <summary>Returns the element at the specified depth in the stack.</summary>
        public int ElementAt(int depth)
        {
            return fData[depth];
        }

        /// <summary>Pops a value off of the stack.</summary>
        public int Pop()
        {
            return fData[--fDepth];
        }

        /// <summary>Clears the stack.</summary>
        public void Clear()
        {
            fDepth = 0;
        }

        // debugging
        /// <summary>Prints the stack.</summary>
        public void Print()
        {
            Console.Out.Write('(');
            Console.Out.Write(fDepth);
            Console.Out.Write(") {");
            for (int i = 0; i < fDepth; i++) {
                if (i == 3) {
                    Console.Out.Write(" ...");
                    break;
                }
                Console.Out.Write(' ');
                Console.Out.Write(fData[i]);
                if (i < fDepth - 1) {
                    Console.Out.Write(',');
                }
            }
            Console.Out.Write(" }");
            Console.Out.WriteLine();
        }

        //
        // Private methods
        //
        /// <summary>Ensures capacity.</summary>
        private void EnsureCapacity(int size)
        {
            if (fData == null) {
                fData = new int[32];
            }
            else if (fData.Length <= size) {
                int[] newdata = new int[fData.Length * 2];
                Array.Copy(fData, 0, newdata, 0, fData.Length);
                fData = newdata;
            }
        }
    }
}
