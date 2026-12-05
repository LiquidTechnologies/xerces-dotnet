/*******************************************************************************
 * Copyright (c) 2009, 2010 Standards for Technology in Automotive Retail and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     David Carver - STAR - bug 262765 - renamed to correct function name. 
 *     Jesper Steen Moeller - bug 285145 - implement full arity checking
 *     Jesper Steen Moeller - bug 285319 - fix UTF-8 escaping
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/AbstractURIFunction.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Text;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    public abstract class AbstractURIFunction : Function
    {
        private static readonly Charset UTF_8 = Charset.ForName("UTF-8");

        internal static ICollection _expected_args = null;

        protected internal static bool Needs_escape(sbyte x, bool escape_delimiters, bool escape_space)
        {

            // These are identified as "unreserved" by [RFC 3986]:
            if ('A' <= x && x <= 'Z')
                return false;
            if ('a' <= x && x <= 'z')
                return false;
            if ('0' <= x && x <= '9')
                return false;

            switch ((int)x) {
            // These are identified as "unreserved" by [RFC 3986]:
            case '-':
            case '_':
            case '.':
            case '~':
                return false;

            // These are URI/IRI delimiters
            case '(':
            case ')':
            case '\'':
            case '*':
            case '!':
            case '#':
            case '%':
            case ';':
            case '/':
            case '?':
            case ':':
            case '@':
            case '&':
            case '=':
            case '+':
            case '$':
            case ',':
            case '[':
            case ']':
                return escape_delimiters;

            case ' ':
                return escape_space;

                // The rest should always be escaped: < > " space | ^ - and all the UTF-8 bytes
            default:
                return true;
            }
        }

        /// <summary>Apply the URI escaping rules to the arguments.</summary>
        /// <param name="args">have the URI escaping rules applied to them.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The result of applying the URI escaping rules to the arguments.</returns>
        public static ResultSequence Escape_uri(ICollection args, bool escape)
        {
            return Escape_uri(args, escape, true);
        }

        /// <summary>Apply the URI escaping rules to the arguments.</summary>
        /// <param name="args">have the URI escaping rules applied to them.</param>
        /// <param name="escape_space">TODO</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The result of applying the URI escaping rules to the arguments.</returns>
        public static ResultSequence Escape_uri(ICollection args, bool escape_delimiters, bool escape_space)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            Iterator argi = cargs.ToIterator();
            ResultSequence arg1 = (ResultSequence) argi.Next();

            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg1.Empty()) {
                rs.Add(new XSString(""));
                return rs;
            }

            AnyType aat = arg1.First();
            string str = aat.String_value();

            ByteBuffer buffer = UTF_8.Encode(str);
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < buffer.Limit(); i++) {
                sbyte x = buffer.Get(i);

                if (Needs_escape(x, escape_delimiters, escape_space)) {
                    sb.Append("%");
                    sb.Append(JavaInteger.ToHexString(x & 0xFF).ToUpperInvariant());
                } else
                    sb.Append((char)x);
            }

            rs.Add(new XSString(sb.ToString()));

            return rs;
        }

        /// <summary>Calculate the expected arguments.</summary>
        /// <returns>The expected arguments.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                _expected_args.Add(new SeqType(new XSString(), SeqType.OCC_QMARK));
            }

            return _expected_args;
        }

        public AbstractURIFunction(QName name, int arity) : base(name, arity)
        {
        }

        public AbstractURIFunction(QName name, int min_arity, int max_arity) : base(name, min_arity, max_arity)
        {
        }

        public override ResultSequence Evaluate(ICollection args)
        {
            // TODO Auto-generated method stub
            return null;
        }
    }
}
