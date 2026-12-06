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
// (org/apache/xerces/impl/xpath/regex/Op.java, commit 12a1d295).

using System;
using System.Collections;

namespace LiquidTechnologies.Xerces.Impl.Xpath.Regex
{
    internal class Op
    {
        internal const int DOT = 0;

        internal const int CHAR = 1;

        // Single character
        internal const int RANGE = 3;

        // [a-zA-Z]
        internal const int NRANGE = 4;

        // [^a-zA-Z]
        internal const int ANCHOR = 5;

        // ^ $ ...
        internal const int STRING = 6;

        // literal String
        internal const int CLOSURE = 7;

        // X*
        internal const int NONGREEDYCLOSURE = 8;

        // X*?
        internal const int QUESTION = 9;

        // X?
        internal const int NONGREEDYQUESTION = 10;

        // X??
        internal const int UNION = 11;

        // X|Y
        internal const int CAPTURE = 15;

        // ( and )
        internal const int BACKREFERENCE = 16;

        // \1 \2 ...
        internal const int LOOKAHEAD = 20;

        // (?=...)
        internal const int NEGATIVELOOKAHEAD = 21;

        // (?!...)
        internal const int LOOKBEHIND = 22;

        // (?<=...)
        internal const int NEGATIVELOOKBEHIND = 23;

        // (?<!...)
        internal const int INDEPENDENT = 24;

        // (?>...)
        internal const int MODIFIER = 25;

        // (?ims-ims:...)
        internal const int CONDITION = 26;

        // (?(..)yes|no)
        internal static int nofinstances = 0;

        internal static readonly bool COUNT = false;

        internal static Op CreateDot()
        {
            if (Op.COUNT)  Op.nofinstances ++;
            return new Op(Op.DOT);
        }

        internal static CharOp CreateChar(int data)
        {
            if (Op.COUNT)  Op.nofinstances ++;
            return new CharOp(Op.CHAR, data);
        }

        internal static CharOp CreateAnchor(int data)
        {
            if (Op.COUNT)  Op.nofinstances ++;
            return new CharOp(Op.ANCHOR, data);
        }

        internal static CharOp CreateCapture(int number, Op next)
        {
            if (Op.COUNT)  Op.nofinstances ++;
            CharOp op = new CharOp(Op.CAPTURE, number);
            op.next = next;
            return op;
        }

        internal static UnionOp CreateUnion(int size)
        {
            if (Op.COUNT)  Op.nofinstances ++;
            //System.err.println("Creates UnionOp");
            return new UnionOp(Op.UNION, size);
        }

        internal static ChildOp CreateClosure(int id)
        {
            if (Op.COUNT)  Op.nofinstances ++;
            return new ModifierOp(Op.CLOSURE, id, -1);
        }

        internal static ChildOp CreateNonGreedyClosure()
        {
            if (Op.COUNT)  Op.nofinstances ++;
            return new ChildOp(Op.NONGREEDYCLOSURE);
        }

        internal static ChildOp CreateQuestion(bool nongreedy)
        {
            if (Op.COUNT)  Op.nofinstances ++;
            return new ChildOp(nongreedy ? Op.NONGREEDYQUESTION : Op.QUESTION);
        }

        internal static RangeOp CreateRange(Token tok)
        {
            if (Op.COUNT)  Op.nofinstances ++;
            return new RangeOp(Op.RANGE, tok);
        }

        internal static ChildOp CreateLook(int type, Op next, Op branch)
        {
            if (Op.COUNT)  Op.nofinstances ++;
            ChildOp op = new ChildOp(type);
            op.SetChild(branch);
            op.next = next;
            return op;
        }

        internal static CharOp CreateBackReference(int refno)
        {
            if (Op.COUNT)  Op.nofinstances ++;
            return new CharOp(Op.BACKREFERENCE, refno);
        }

        internal static StringOp CreateString(string literal)
        {
            if (Op.COUNT)  Op.nofinstances ++;
            return new StringOp(Op.STRING, literal);
        }

        internal static ChildOp CreateIndependent(Op next, Op branch)
        {
            if (Op.COUNT)  Op.nofinstances ++;
            ChildOp op = new ChildOp(Op.INDEPENDENT);
            op.SetChild(branch);
            op.next = next;
            return op;
        }

        internal static ModifierOp CreateModifier(Op next, Op branch, int add, int mask)
        {
            if (Op.COUNT)  Op.nofinstances ++;
            ModifierOp op = new ModifierOp(Op.MODIFIER, add, mask);
            op.SetChild(branch);
            op.next = next;
            return op;
        }

        internal static ConditionOp CreateCondition(Op next, int @ref, Op conditionflow, Op yesflow, Op noflow)
        {
            if (Op.COUNT)  Op.nofinstances ++;
            ConditionOp op = new ConditionOp(Op.CONDITION, @ref, conditionflow, yesflow, noflow);
            op.next = next;
            return op;
        }

        internal readonly int type;

        internal Op next = null;

        protected internal Op(int type)
        {
            this.type = type;
        }

        internal virtual int Size()
        {
            // for UNION
            return 0;
        }

        internal virtual Op ElementAt(int index)
        {
            // for UNIoN
            throw new Exception("Internal Error: type="+this.type);
        }

        internal virtual Op Child
        {
            get
            {
                // for CLOSURE, QUESTION
                throw new Exception("Internal Error: type="+this.type);
            }
        }

        // ModifierOp
        internal virtual int Data
        {
            get
            {
                // CharOp  for CHAR, BACKREFERENCE, CAPTURE, ANCHOR,
                throw new Exception("Internal Error: type="+this.type);
            }
        }

        internal virtual int Data2
        {
            get
            {
                // ModifierOp
                throw new Exception("Internal Error: type="+this.type);
            }
        }

        internal virtual RangeToken Token
        {
            get
            {
                // RANGE, NRANGE
                throw new Exception("Internal Error: type="+this.type);
            }
        }

        internal virtual string String
        {
            get
            {
                // STRING
                throw new Exception("Internal Error: type="+this.type);
            }
        }

        // ================================================================
        internal class CharOp : Op
        {
            internal readonly int charData;

            internal CharOp(int type, int data) : base(type)
            {

                this.charData = data;
            }

            internal override int Data
            {
                get
                {
                    return this.charData;
                }
            }
        }

        // ================================================================
        internal class UnionOp : Op
        {
            internal readonly ArrayList branches;

            internal UnionOp(int type, int size) : base(type)
            {

                this.branches = new ArrayList(size);
            }

            internal virtual void AddElement(Op op)
            {
                this.branches.Add(op);
            }

            internal override int Size()
            {
                return this.branches.Count;
            }

            internal override Op ElementAt(int index)
            {
                return (Op)this.branches[index];
            }
        }

        // ================================================================
        internal class ChildOp : Op
        {
            internal Op child;

            internal ChildOp(int type) : base(type)
            {
            }

            internal virtual void SetChild(Op child)
            {
                this.child = child;
            }

            internal override Op Child
            {
                get
                {
                    return this.child;
                }
            }
        }

        // ================================================================
        internal class ModifierOp : ChildOp
        {
            internal readonly int v1;

            internal readonly int v2;

            internal ModifierOp(int type, int v1, int v2) : base(type)
            {

                this.v1 = v1;
                this.v2 = v2;
            }

            internal override int Data
            {
                get
                {
                    return this.v1;
                }
            }

            internal override int Data2
            {
                get
                {
                    return this.v2;
                }
            }
        }

        // ================================================================
        internal class RangeOp : Op
        {
            internal readonly Token tok;

            internal RangeOp(int type, Token tok) : base(type)
            {

                this.tok = tok;
            }

            internal override RangeToken Token
            {
                get
                {
                    return (RangeToken)this.tok;
                }
            }
        }

        // ================================================================
        internal class StringOp : Op
        {
            internal readonly string @string;

            internal StringOp(int type, string literal) : base(type)
            {

                this.@string = literal;
            }

            internal override string String
            {
                get
                {
                    return this.@string;
                }
            }
        }

        // ================================================================
        internal class ConditionOp : Op
        {
            internal readonly int refNumber;

            internal readonly Op condition;

            internal readonly Op yes;

            internal readonly Op no;

            internal ConditionOp(int type, int refno, Op conditionflow, Op yesflow, Op noflow) : base(type)
            {

                this.refNumber = refno;
                this.condition = conditionflow;
                this.yes = yesflow;
                this.no = noflow;
            }
        }
    }
}
