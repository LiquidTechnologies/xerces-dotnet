/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Jesper Steen Moeller - bug 282096 - clean up string storage
 *     Jesper S Moller      - Bug 281938 - no matches should return full input 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *     Mukul Gandhi - Fixes for XercesJ bug https://issues.apache.org/jira/browse/XERCESJ-1732
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnTokenize.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.XPath2.Processor.Regex;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// This function breaks the $input string into a sequence of strings, treating
    /// any substring that matches $pattern as a separator. The separators themselves
    /// are not returned.
    /// </summary>
    public class FnTokenize : AbstractRegExFunction
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnTokenize.</summary>
        public FnTokenize() : base(new QName("tokenize"), 2, 3)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Tokenize(args);
        }

        /// <summary>Tokenize operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:tokenize operation.</returns>
        public static ResultSequence Tokenize(ICollection args)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get args
            Iterator argiter = cargs.ToIterator();
            ResultSequence arg1 = (ResultSequence) argiter.Next();
            string str1 = "";
            if (!arg1.Empty()) {
                str1 = ((XSString) arg1.First()).Value();
                if (str1.Length == 0) {
                   return rs;
                }
            }
            else {
                return rs;
            }

            ResultSequence arg2 = (ResultSequence) argiter.Next();
            string pattern = ((XSString) arg2.First()).Value();
            string flags = null;

            if (argiter.HasNext()) {
                ResultSequence flagRS = null;
                flagRS = (ResultSequence) argiter.Next();
                flags = flagRS.First().String_value();
                if (!IsFlagStrValid(flags)) {
                   throw DynamicError.Regex_flags_error(null);
                }
            }

            try {
                IList ret = Tokenize(TrfPatternStrForSubtraction(pattern), flags,
                                                                     str1);

                for (Iterator retIter = ret.ToIterator(); retIter.HasNext();) {
                   rs.Add(new XSString((string)retIter.Next()));
                }
            } catch (PatternSyntaxException ex) {
                throw DynamicError.Regex_error(ex.Message);
            }

            return rs;
        }

        private static IList Tokenize(string pattern, string flags, string src)
        {

            IList tokens = new ArrayList();

            Matcher matcher = Regex(pattern, flags, src);
            int startpos = 0;
            int endpos = src.Length;

            while (matcher.Find()) {
                string delim = matcher.Group();
                if (delim.Length == 0) {
                    throw DynamicError.Regex_match_zero_length(null);
                }
                string token = src.Substring(startpos, (matcher.Start()) - startpos);
                startpos = matcher.End();
                tokens.Add(token);
            }

            if (startpos < endpos) {
                string token = src.Substring(startpos, endpos - startpos);
                tokens.Add(token);
            }
            else if (startpos == endpos) {
                tokens.Add("");
            }

            return tokens;
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                SeqType arg = new SeqType(new XSString(), SeqType.OCC_QMARK);
                _expected_args.Add(arg);
                _expected_args.Add(new SeqType(new XSString(), SeqType.OCC_NONE));
                _expected_args.Add(new SeqType(new XSString(), SeqType.OCC_NONE));
            }

            return _expected_args;
        }
    }
}
