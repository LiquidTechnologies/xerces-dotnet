/*******************************************************************************
 * Copyright (c) 2009 Jesper Steen Moller and others.
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 * 
 * Contributors:
 *     Jesper S Moller - initial API and implementation
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/test/TestMinMax.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Tests.Processor
{
    public class TestMinMax : AbstractPsychoPathTest
    {
        private const string URN_X_ECLIPSE_XPATH20_FUNKY_COLLATOR = "urn:x-eclipse:xpath20:funky-collator";

        public virtual void TestEmpty()
        {
            AssertXPathEvalation("max( () )", "");
            AssertXPathEvalation("min( () )", "");
        }

        public virtual void TestYMDMinMax()
        {
            AssertXPathEvalation("max( (xs:yearMonthDuration('P0Y1M'), xs:yearMonthDuration('P1Y1M'), xs:yearMonthDuration('P1Y0M')) )", "P1Y1M");
            AssertXPathEvalation("min( (xs:yearMonthDuration('P0Y1M'), xs:yearMonthDuration('P1Y1M'), xs:yearMonthDuration('P1Y0M')) )", "P1M");
        }

        public virtual void TestDTDMax()
        {
            AssertXPathEvalation("max( (xs:dayTimeDuration('P1DT2H'), xs:dayTimeDuration('P1D'), xs:dayTimeDuration('PT22H')) )", "P1DT2H");
            AssertXPathEvalation("min( (xs:dayTimeDuration('P1DT2H'), xs:dayTimeDuration('P1D'), xs:dayTimeDuration('PT22H')) )", "PT22H");
        }

        public virtual void TestAtomic()
        {
            AssertXPathEvalation("max( (xs:untypedAtomic('1'), 0.9, xs:untypedAtomic('2.1')) )", "2.1");
            AssertXPathEvalation("min( (xs:untypedAtomic('1'), 0.9, xs:untypedAtomic('2.1')) )", "0.9");
        }

        public virtual void TestMixed()
        {
            AssertDynamicError("max( ('a', 1.2, 1) )", "FORG0006");
            AssertDynamicError("min( ('a', 1.2, 1) )", "FORG0006");
            AssertDynamicError("max( (xs:dayTimeDuration('P1DT2H'), 123) )", "FORG0006");
            AssertDynamicError("min( (xs:dayTimeDuration('P1DT2H'), 123) )", "FORG0006");

            AssertDynamicError("max( (xs:untypedAtomic('1'), 1.2, '2.1') )", "FORG0006");
            AssertDynamicError("min( (xs:untypedAtomic('1'), 1.2, '2.1') )", "FORG0006");
        }

        private void AssertXPathEvalation(string xpath, string expectedResult)
        {
            DynamicContext dc = SetupDynamicContext(null);

            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            string resultValue = BuildResultString(rs);

            AssertEquals(expectedResult, resultValue);
        }

        private void AssertDynamicError(string xpath, string errorCode)
        {
            DynamicContext dc = SetupDynamicContext(null);

            XPath path = CompileXPath(dc, xpath);

            try {
                Evaluator eval = new DefaultEvaluator(dc, domDoc);
                eval.Evaluate(path);
                Fail("Error " + errorCode + " expected here");
            } catch (DynamicError de) {
                AssertEquals("Wrong error code", errorCode, de.Code());
            } catch (Exception t) {
                Fail("Unexpected error: " + t.Message);
            }
        }

        public virtual void TestStringMax()
        {
            DefaultDynamicContext dc = SetupDynamicContext(null);
            dc.Set_collation_provider(CreateLengthCollatorProvider());

            string xpath = "max( ('1000', '200', '30', '4') )";

            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            string resultValue = rs.First().String_value();

            // lexicographically, '4' is biggest
            AssertEquals("4", resultValue);
            dc.Set_default_collation(URN_X_ECLIPSE_XPATH20_FUNKY_COLLATOR);

            rs = eval.Evaluate(path);
            resultValue = rs.First().String_value();

            // length-wise, '1000' is biggest!
            AssertEquals("1000", resultValue);
        }

        private CollationProvider CreateLengthCollatorProvider()
        {
            return new LengthCollatorProvider();
        }

        // PORT: Java anonymous CollationProvider and Comparator<String> in createLengthCollatorProvider.
        private sealed class LengthCollatorProvider : CollationProvider
        {
            public Comparator Get_collation(string name) {
                if (name.Equals(URN_X_ECLIPSE_XPATH20_FUNKY_COLLATOR, StringComparison.Ordinal)) {
                    return new LengthComparator();
                }
                return null;
            }
        }

        private sealed class LengthComparator : Comparator
        {
            public int Compare(object o1, object o2) {
                return ((string) o1).Length - ((string) o2).Length;
            }
        }
    }
}
