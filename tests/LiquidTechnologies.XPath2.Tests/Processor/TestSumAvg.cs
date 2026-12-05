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
// (org/eclipse/wst/xml/xpath2/processor/test/TestSumAvg.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;

namespace LiquidTechnologies.XPath2.Tests.Processor
{
    public class TestSumAvg : AbstractPsychoPathTest
    {
        public virtual void TestEmpty()
        {
            AssertXPathEvalation("sum( () )", "0");
            AssertXPathEvalation("sum( (), 99 )", "99");
            AssertXPathEvalation("avg( () )", "");
        }

        public virtual void TestYMDMinMax()
        {
            AssertXPathEvalation("sum( (xs:yearMonthDuration('P0Y1M'), xs:yearMonthDuration('P1Y1M'), xs:yearMonthDuration('P1Y0M')) )", "P2Y2M");
            AssertXPathEvalation("avg( (xs:yearMonthDuration('P0Y1M'), xs:yearMonthDuration('P1Y2M'), xs:yearMonthDuration('P1Y0M')) )", "P9M");
        }

        public virtual void TestDTDMax()
        {
            AssertXPathEvalation("sum( (xs:dayTimeDuration('P1DT2H'), xs:dayTimeDuration('P1D'), xs:dayTimeDuration('PT22H')) )", "P3D");
            AssertXPathEvalation("avg( (xs:dayTimeDuration('P1DT2H'), xs:dayTimeDuration('P1D'), xs:dayTimeDuration('PT22H')) )", "P1D");
        }

        public virtual void TestAtomic()
        {
            AssertXPathEvalation("sum( (xs:untypedAtomic('1'), 0.9, xs:untypedAtomic('2.1'),0 ) )", "4");
            AssertXPathEvalation("avg( (xs:untypedAtomic('1'), 0.9, xs:untypedAtomic('2.1'),0 ) )", "1");
        }

        public virtual void TestMixed()
        {
            AssertDynamicError("sum( ('a', 1.2, 1) )", "FORG0006");
            AssertDynamicError("avg( ('a', 1.2, 1) )", "FORG0006");
            AssertDynamicError("sum( (xs:dayTimeDuration('P1DT2H'), 123) )", "FORG0006");
            AssertDynamicError("avg( (xs:dayTimeDuration('P1DT2H'), 123) )", "FORG0006");

            AssertDynamicError("sum( (xs:untypedAtomic('1'), 1.2, '2.1') )", "FORG0006");
            AssertDynamicError("avg( (xs:untypedAtomic('1'), 1.2, '2.1') )", "FORG0006");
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
    }
}
