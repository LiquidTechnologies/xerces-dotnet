/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - bug 273795 - improvements to function, substring
 *     Jesper Steen Moeller - bug 285145 - implement full arity checking
 *     David Carver - bug 282096 - improvements for surrogate handling 
 *     Jesper Steen Moeller - bug 282096 - reimplemented to be surrogate sensitive
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnSubstring.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Text;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.XPath2.Processor.Internal.Utils;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    ///
    /// Function to obtain a substring from a string.
    ///
    ///
    ///
    /// Usage: fn:substring($sourceString as xs:string?, $startingLoc as xs:double)
    /// as xs:string
    ///
    ///
    ///
    /// This class returns the portion of the value of $sourceString beginning at the
    /// position indicated by the value of $startingLoc. The characters returned do
    /// not extend beyond $sourceString. If $startingLoc is zero or negative, only
    /// those characters in positions greater than zero are returned.
    ///
    ///
    ///
    /// If the value of $sourceString is the empty sequence, the zero-length string
    /// is returned.
    ///
    ///
    ///
    /// The first character of a string is located at position 1, not position 0.
    ///
    /// </summary>
    public class FnSubstring : Function
    {
        /// <summary>Constructor for FnSubstring</summary>
        public FnSubstring() : base(new QName("substring"), 2, 3)
        {
        }

        /// <summary>Evaluate the arguments.</summary>
        /// <param name="args">are evaluated.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The evaluation of the substring obtained from the arguments.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Substring(args);
        }

        /// <summary>Obtain a substring from the arguments.</summary>
        /// <param name="args">are used to obtain a substring.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The result of obtaining a substring from the arguments.</returns>
        public static ResultSequence Substring(ICollection args)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args(args));
            ResultSequence rs = ResultSequenceFactory.Create_new();

            Iterator argi = cargs.ToIterator();
            ResultSequence stringArg = (ResultSequence) argi.Next();
            ResultSequence startPosArg = (ResultSequence) argi.Next();
            ResultSequence lengthArg = null;

            if (argi.HasNext()) {
              lengthArg = (ResultSequence) argi.Next();
            }

            if (stringArg.Empty()) {
                return EmptyString(rs);
            }

            string str = ((XSString) stringArg.First()).Value();
            double dstart = ((XSDouble) startPosArg.First()).Double_value();

            // is start is NaN, no chars are returned
            if (double.IsNaN(dstart) || double.NegativeInfinity == dstart) {
                return EmptyString(rs);
            }
            long istart = JavaMath.Round(dstart);

            long ilength = long.MaxValue;
            if (lengthArg != null) {
                double dlength = ((XSDouble) lengthArg.First()).Double_value();
                if (double.IsNaN(dlength))
                    return EmptyString(rs);
                // Switch to the rounded kind
                ilength = JavaMath.Round(dlength);
                if (ilength <= 0)
                    return EmptyString(rs);
            }


            // could guess too short in cases supplementary chars
            StringBuilder sb = new StringBuilder((int) Math.Min(str.Length, ilength));

            // This looks like an inefficient way to iterate, but due to surrogate handling,
            // string indexes are no good here. Welcome to UTF-16!

            CodePointIterator strIter = new StringCodePointIterator(str);
            for (long p = 1; strIter.Current() != CodePointIteratorConstants.DONE; ++p, strIter.Next()) {
                if (istart <= p && p - istart < ilength)
                   sb.Append(UCharacter.ToChars(strIter.Current()));
            }
            rs.Add(new XSString(sb.ToString()));

            return rs;
        }

        private static ResultSequence EmptyString(ResultSequence rs)
        {
            rs.Add(new XSString(""));
            return rs;
        }

        /// <summary>Calculate the expected arguments.</summary>
        /// <returns>The expected arguments.</returns>
        public static ICollection Expected_args(ICollection actualArgs)
        {
            ICollection _expected_args = new ArrayList();

            _expected_args.Add(new SeqType(new XSString(), SeqType.OCC_QMARK));
            _expected_args.Add(new SeqType(new XSDouble(), SeqType.OCC_NONE));

            // for arity 3
            if (actualArgs.Count == 3) {
              _expected_args.Add(new SeqType(new XSDouble(), SeqType.OCC_NONE));
            }

            return _expected_args;
        }
    }
}
