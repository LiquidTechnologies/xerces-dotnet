/*******************************************************************************
 * Copyright (c) 2009 IBM Corporation and others.
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 * 
 * Contributors:
 *     IBM Corporation - bug 269833 - initial API and implementation
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/test/Bug269833.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor
{
    public class Bug269833 : AbstractPsychoPathTest
    {
        // PORT: Java main(String[]) (runs the test by hand) left out: a second entry point in the test assembly.

        protected internal override void SetUp()
        {
            Uri fileURL = JavaUrl.NewUrl("http://resolve-locally/xml/note.xml");
            LoadDOMDocument(fileURL);
        }

        public virtual void TestKeywordAsNodeInXpath()
        {
            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);


            string xpath = "/note/to";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            string actual = rs.First().String_value();

            AssertEquals("Self", actual);
        }
    }
}
