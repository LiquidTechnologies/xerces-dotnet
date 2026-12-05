/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Jesper Steen Moeller - bug 282096 - clean up string storage and make
 *                                         translate function surrogate aware
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnTranslate.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Runtime.CompilerServices;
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
    /// Translation function.
    ///
    ///
    ///
    /// Usage: fn:translate($arg as xs:string?, $mapString as xs:string, $transString
    /// as xs:string) as xs:string
    ///
    ///
    ///
    /// This class returns the value of $arg modified so that every character in the
    /// value of $arg that occurs at some position N in the value of $mapString has
    /// been replaced by the character that occurs at position N in the value of
    /// $transString.
    ///
    ///
    ///
    /// If the value of $arg is the empty sequence, the zero-length string is
    /// returned.
    ///
    ///
    ///
    /// Every character in the value of $arg that does not appear in the value of
    /// $mapString is unchanged.
    ///
    ///
    ///
    /// Every character in the value of $arg that appears at some position M in the
    /// value of $mapString, where the value of $transString is less than M
    /// characters in length, is omitted from the returned value. If $mapString is
    /// the zero-length string $arg is returned.
    ///
    ///
    ///
    /// If a character occurs more than once in $mapString, then the first occurrence
    /// determines the replacement character. If $transString is longer than
    /// $mapString, the excess characters are ignored.
    ///
    /// </summary>
    public class FnTranslate : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnTranslate.</summary>
        public FnTranslate() : base(new QName("translate"), 3)
        {
        }

        /// <summary>Evaluate the arguments.</summary>
        /// <param name="args">are evaluated.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The evaluation of the arguments being translated.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Translate(args);
        }

        /// <summary>Translate arguments.</summary>
        /// <param name="args">are translated.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The result of translating the arguments.</returns>
        public static ResultSequence Translate(ICollection args)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            Iterator argi = cargs.ToIterator();
            ResultSequence arg1 = (ResultSequence) argi.Next();
            ResultSequence arg2 = (ResultSequence) argi.Next();
            ResultSequence arg3 = (ResultSequence) argi.Next();

            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg1.Empty()) {
                rs.Add(new XSString(""));
                return rs;
            }

            string str = ((XSString) arg1.First()).Value();
            string mapstr = ((XSString) arg2.First()).Value();
            string transstr = ((XSString) arg3.First()).Value();

            IDictionary replacements = BuildReplacementMap(mapstr, transstr);

            StringBuilder sb = new StringBuilder(str.Length);
            CodePointIterator strIter = new StringCodePointIterator(str);
            for (int input = strIter.Current(); input != CodePointIteratorConstants.DONE; input = strIter.Next()) {
                int? inputCodepoint = new int?(input);
                if (replacements.Contains(inputCodepoint)) {
                    int? replaceWith = (int?)replacements[inputCodepoint];
                    if (replaceWith != null) {
                        sb.Append(UCharacter.ToChars(replaceWith.Value));
                    }
                } else {
                    sb.Append(UCharacter.ToChars(input));
                }
            }

            rs.Add(new XSString(sb.ToString()));

            return rs;
        }

        /// <summary>
        /// Build a replacement map from the mapstr and the transstr for translation. The function returns a Map<Integer, Integer> mapping each codepoint
        /// mentioned in the mapstr into the corresponding codepoint in transstr, or null if there is no matching mapping in transstr.
        /// </summary>
        /// <param name="mapstr">The "mapping from" string</param>
        /// <param name="transstr">The "mapping into" string</param>
        /// <returns>A map which maps input codepoint to output codepoint (or null)</returns>
        private static IDictionary BuildReplacementMap(string mapstr, string transstr)
        {
            // Build mapping (map from codepoint -> codepoint)
            IDictionary replacements = new Hashtable(mapstr.Length * 4);

            CodePointIterator mapIter = new StringCodePointIterator(mapstr);
            CodePointIterator transIter = new StringCodePointIterator(transstr);
            // Iterate through both mapIter and transIter and produce the mapping
            int mapFrom = mapIter.Current();
            int mapTo = transIter.Current();
            while (mapFrom != CodePointIteratorConstants.DONE) {
                int? codepointFrom = new int?(mapFrom);
                if (! replacements.Contains(codepointFrom)) {
                    // only overwrite if it doesn't exist already
                    int? replacement = mapTo != CodePointIteratorConstants.DONE ? new int?(mapTo) : null;
                    replacements[codepointFrom] = replacement;
                }
                mapFrom = mapIter.Next();
                mapTo = transIter.Next();
            }
            return replacements;
        }

        /// <summary>Calculate the expected arguments.</summary>
        /// <returns>The expected arguments.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                _expected_args.Add(new SeqType(new XSString(), SeqType.OCC_QMARK));
                _expected_args.Add(new SeqType(new XSString(), SeqType.OCC_NONE));
                _expected_args.Add(new SeqType(new XSString(), SeqType.OCC_NONE));
            }

            return _expected_args;
        }
    }
}
