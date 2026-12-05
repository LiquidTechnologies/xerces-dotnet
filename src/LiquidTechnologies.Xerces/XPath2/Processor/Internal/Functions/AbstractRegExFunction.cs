/*******************************************************************************
 * Copyright (c) 2009, 2010 Standards for Technology in Automotive Retail and others.
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     David Carver - bug 262765 - initial API and implementation
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *     Mukul Gandhi - Fixes for XercesJ bug https://issues.apache.org/jira/browse/XERCESJ-1732
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/AbstractRegExFunction.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.XPath2.Processor.Regex;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    public abstract class AbstractRegExFunction : Function
    {
        private const string validflags = "smix";

        public AbstractRegExFunction(QName name, int arity) : base(name, arity)
        {
        }

        public AbstractRegExFunction(QName name, int min_arity, int max_arity) : base(name, min_arity, max_arity)
        {
        }

        /*
        * Transform input pattern string, to resolve differences between,
        * XSD regex subtraction operator and java regex subtraction operator.
        */
        protected internal static string TrfPatternStrForSubtraction(string pattern)
        {
            string transformedPatternStr = pattern;

            int indx1 = transformedPatternStr.IndexOf("-[", StringComparison.Ordinal);
            if (indx1 != -1) {
                string subsPrev = transformedPatternStr.Substring(0, indx1);
                string subsAfter = transformedPatternStr.Substring(indx1 + 2);
                if ((subsPrev.IndexOf("[", StringComparison.Ordinal) != -1) && (subsAfter.IndexOf("]]", StringComparison.Ordinal) != -1)) {
                    transformedPatternStr = transformedPatternStr.ReplaceAll("\\-\\[",
                                                                                "&&[^");
                }
            }

            return transformedPatternStr;
        }

        protected internal static Matcher Regex(string pattern, string flags, string src)
        {
            Matcher matcher = CompileAndExecute(pattern, flags, src);
            return matcher;
        }

        protected internal static bool IsFlagStrValid(string flags)
        {
            bool flagStrValid = true;

            if (flags.Length > 0) {
               for (int idx = 0; idx < flags.Length; idx++) {
                  if (validflags.IndexOf(flags[idx]) == -1) {
                     flagStrValid = false;
                     break;
                  }
               }
            }

            return flagStrValid;
        }

        private static Matcher CompileAndExecute(string pattern, string flags, string src)
        {
            int flag = Pattern.UNIX_LINES;
            if (flags != null) {
                if (flags.IndexOf("m", StringComparison.Ordinal) >= 0) {
                    flag = flag | Pattern.MULTILINE;
                }
                if (flags.IndexOf("s", StringComparison.Ordinal) >= 0) {
                    flag = flag | Pattern.DOTALL;
                }
                if (flags.IndexOf("i", StringComparison.Ordinal) >= 0) {
                    flag = flag | Pattern.CASE_INSENSITIVE;
                }

                if (flags.IndexOf("x", StringComparison.Ordinal) >= 0) {
                    flag = flag | Pattern.IGNORE_WHITESPACE;
                }
            }

            Pattern p = Pattern.Compile(pattern, flag);
            return p.Matcher(src);
        }
    }
}
