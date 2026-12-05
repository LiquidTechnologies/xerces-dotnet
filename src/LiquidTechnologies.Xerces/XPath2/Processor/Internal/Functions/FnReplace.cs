/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     David Carver (STAR) - bug 262765 - added exception handling to toss correct error numbers. 
 *     Jesper Steen Moeller - bug 285145 - implement full arity checking
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *     Mukul Gandhi - Fixes for XercesJ bug https://issues.apache.org/jira/browse/XERCESJ-1732
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnReplace.java, xercesj/xpath20 commit be006f92).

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
    /// The function returns the xs:string that is obtained by replacing each
    /// non-overlapping substring of $input that matches the given $pattern with an
    /// occurrence of the $replacement string.
    /// </summary>
    public class FnReplace : AbstractRegExFunction
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for RnReplace.</summary>
        public FnReplace() : base(new QName("replace"), 3, 4)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Replace(args);
        }

        /// <summary>Replace operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:replace operation.</returns>
        public static ResultSequence Replace(ICollection args)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get args
            Iterator argiter = cargs.ToIterator();
            ResultSequence arg1 = (ResultSequence) argiter.Next();
            string str1 = "";
            if (!arg1.Empty())
                str1 = ((XSString) arg1.First()).Value();

            ResultSequence arg2 = (ResultSequence) argiter.Next();
            ResultSequence arg3 = (ResultSequence) argiter.Next();
            string flags = null;

            if (argiter.HasNext()) {
                ResultSequence flagRS = null;
                flagRS = (ResultSequence) argiter.Next();
                flags = flagRS.First().String_value();
                if (!IsFlagStrValid(flags)) {
                   throw DynamicError.Regex_flags_error(null);
                }
            }

            string pattern = ((XSString) arg2.First()).Value();
            string replacement = ((XSString) arg3.First()).Value();

            try {
                Matcher matcher = Regex(TrfPatternStrForSubtraction(pattern), flags,
                                                                          str1);
                rs.Add(new XSString(matcher.ReplaceAll(replacement)));
                return rs;
            } catch (PatternSyntaxException ex) {
                throw DynamicError.Regex_error(ex.Message);
            } catch (ArgumentOutOfRangeException ex) {
                // PORT: before the ArgumentException clause, which covers the .NET type (Java's exception types are unrelated)
                string className = ex.GetType().Name;
                if (className.EndsWith("StringIndexOutOfBoundsException", StringComparison.Ordinal)) {
                    throw new DynamicError("FORX0004", ex.Message);
                }
                throw new DynamicError("FORX0003", ex.Message);
            } catch (ArgumentException ex) {
                throw new DynamicError("FORX0004", ex.Message);
            } catch (Exception ex) {
                throw new DynamicError("FORX0004", ex.Message);
            }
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
                _expected_args.Add(new SeqType(new XSString(), SeqType.OCC_NONE));
            }

            return _expected_args;
        }
    }
}
