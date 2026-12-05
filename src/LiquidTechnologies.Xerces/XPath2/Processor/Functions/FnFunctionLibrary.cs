/*******************************************************************************
 * Copyright (c) 2005, 2009 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     David Carver (STAR) - bug 262765 - Added FnDefaultCollation.
 *     David Carver (STAR) - bug 285321 - implemented fn:encode-for-uri()
 *     Jesper Moller       - bug 287369 - Support fn:codepoint-equal()
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/function/FnFunctionLibrary.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;

namespace LiquidTechnologies.XPath2.Processor.Functions
{
    /// <summary>Maintains a library of core functions and user defined functions.</summary>
    public class FnFunctionLibrary : FunctionLibrary
    {
        /// <summary>Path to xpath functions specification.</summary>
        public static readonly string XPATH_FUNCTIONS_NS = "http://www.w3.org/2005/xpath-functions";

        /// <summary>Constructor for FnFunctionLibrary.</summary>
        public FnFunctionLibrary() : base(XPATH_FUNCTIONS_NS)
        {


            // add functions here
            Add_function(new FnBoolean());
            Add_function(new FnRoot());
            Add_function(new FnNot());

            // accessors
            Add_function(new FnNodeName());
            Add_function(new FnNilled());
            Add_function(new FnData());
            Add_function(new FnString());
            Add_function(new FnBaseUri());
            Add_function(new FnStaticBaseUri());
            Add_function(new FnDocumentUri());

            // error
            Add_function(new FnError());

            // trace
            Add_function(new FnTrace());

            // numeric functions
            Add_function(new FnAbs());
            Add_function(new FnCeiling());
            Add_function(new FnFloor());
            Add_function(new FnRound());
            Add_function(new FnRoundHalfToEven());

            // string functions
            Add_function(new FnCodepointsToString());
            Add_function(new FnStringToCodepoints());
            Add_function(new FnCompare());
            Add_function(new FnCodepointEqual());
            Add_function(new FnConcat());
            Add_function(new FnStringJoin());
            Add_function(new FnSubstring());
            Add_function(new FnStringLength());
            Add_function(new FnNormalizeSpace());
            Add_function(new FnNormalizeUnicode());
            Add_function(new FnUpperCase());
            Add_function(new FnLowerCase());
            Add_function(new FnTranslate());
            Add_function(new FnEscapeHTMLUri());
            Add_function(new FnIriToURI());
            Add_function(new FnContains());
            Add_function(new FnStartsWith());
            Add_function(new FnEndsWith());
            Add_function(new FnSubstringBefore());
            Add_function(new FnSubstringAfter());
            Add_function(new FnMatches());
            Add_function(new FnReplace());
            Add_function(new FnTokenize());
            Add_function(new FnEncodeForURI());
            Add_function(new FnResolveURI());

            // boolean functions
            Add_function(new FnTrue());
            Add_function(new FnFalse());

            // date extraction functions
            Add_function(new FnYearsFromDuration());
            Add_function(new FnMonthsFromDuration());
            Add_function(new FnDaysFromDuration());
            Add_function(new FnHoursFromDuration());
            Add_function(new FnMinutesFromDuration());
            Add_function(new FnSecondsFromDuration());
            Add_function(new FnYearFromDateTime());
            Add_function(new FnMonthFromDateTime());
            Add_function(new FnDayFromDateTime());
            Add_function(new FnHoursFromDateTime());
            Add_function(new FnMinutesFromDateTime());
            Add_function(new FnSecondsFromDateTime());
            Add_function(new FnTimezoneFromDateTime());
            Add_function(new FnYearFromDate());
            Add_function(new FnMonthFromDate());
            Add_function(new FnDayFromDate());
            Add_function(new FnTimezoneFromDate());
            Add_function(new FnHoursFromTime());
            Add_function(new FnMinutesFromTime());
            Add_function(new FnSecondsFromTime());
            Add_function(new FnTimezoneFromTime());
            Add_function(new FnDateTime());

            // timezone functs
            Add_function(new FnImplicitTimezone());
            Add_function(new FnAdjustDateTimeToTimeZone());
            Add_function(new FnAdjustTimeToTimeZone());
            Add_function(new FnAdjustDateToTimeZone());

            // QName functs
            Add_function(new FnResolveQName());
            Add_function(new FnQName());
            Add_function(new FnLocalNameFromQName());
            Add_function(new FnNamespaceUriFromQName());
            Add_function(new FnPrefixFromQName());

            // XXX implement hex & binary & notations

            // node functions
            Add_function(new FnName());
            Add_function(new FnLocalName());
            Add_function(new FnNamespaceUri());
            Add_function(new FnNumber());
            Add_function(new FnInScopePrefixes());

            // node functs
            Add_function(new FnLang());

            // sequence functions
            Add_function(new FnIndexOf());
            Add_function(new FnEmpty());
            Add_function(new FnExists());
            Add_function(new FnDistinctValues());
            Add_function(new FnInsertBefore());
            Add_function(new FnRemove());
            Add_function(new FnReverse());
            Add_function(new FnSubsequence());
            Add_function(new FnUnordered());

            // sequence caridnality
            Add_function(new FnZeroOrOne());
            Add_function(new FnOneOrMore());
            Add_function(new FnExactlyOne());

            Add_function(new FnDeepEqual());

            // aggregate functions
            Add_function(new FnCount());
            Add_function(new FnAvg());
            Add_function(new FnMax());
            Add_function(new FnMin());
            Add_function(new FnSum());

            // XXX implement functions that generate sequences
            Add_function(new FnDoc());
            Add_function(new FnCollection());

            // context functions
            Add_function(new FnPosition());
            Add_function(new FnLast());
            Add_function(new FnCurrentDateTime());
            Add_function(new FnCurrentDate());
            Add_function(new FnCurrentTime());

            // XXX collation
            Add_function(new FnDefaultCollation());

            // ID and IDRef
            Add_function(new FnID());
            Add_function(new FnIDREF());
        }
    }
}
