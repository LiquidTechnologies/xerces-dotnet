/*******************************************************************************
 * Copyright (c) 2005, 2009 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Bug 338494    - prohibiting xpath expressions starting with / or // to be parsed. 
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/JFlexCupParser.java, xercesj/xpath20 commit be006f92).

using System;
using System.IO;
using LiquidTechnologies.JavaCup.Runtime;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Processor.Internal;

namespace LiquidTechnologies.XPath2.Processor
{
    /// <summary>JFlexCupParser parses the xpath expression</summary>
    public class JFlexCupParser : XPathParser
    {
        /// <summary>Tries to parse the xpath expression</summary>
        /// <param name="xpath">is the xpath string.</param>
        /// <exception cref="XPathParserException."></exception>
        /// <returns>the xpath value.</returns>
        public virtual XPath Parse(string xpath)
        {

            XPathFlex lexer = new XPathFlex(new StringReader(xpath));

            XPathCup p = new XPathCup(lexer);
            try {
                Symbol res = p.Parse();
                return (XPath) res.value;
            } catch (JFlexError e) {
                throw new XPathParserException("JFlex lexer error: " + e.Reason());
            } catch (CupError e) {
                throw new XPathParserException("CUP parser error: " + e.Reason());
            } catch (Exception) {
                string err = "Unknown error at line " + lexer.Lineno();

                err += " col " + lexer.Colno();
                err += ": " + lexer.Yytext();

                throw new XPathParserException(err);
            }
        }

        /// <summary>Tries to parse the xpath expression</summary>
        /// <param name="xpath">is the xpath string.</param>
        /// <param name="isRootlessAccess">if 'true' then PsychoPath engine can't parse xpath expressions starting with / or //.</param>
        /// <exception cref="XPathParserException."></exception>
        /// <returns>the xpath value.</returns>
        public virtual XPath Parse(string xpath, bool isRootlessAccess)
        {

            XPathFlex lexer = new XPathFlex(new StringReader(xpath));

            XPathCup p = null;
            if (isRootlessAccess) {
                p = new XPathCupRestricted(lexer);
            }
            else {
                p = new XPathCup(lexer);
            }
            try {
                Symbol res = p.Parse();
                return (XPath) res.value;
            } catch (JFlexError e) {
                throw new XPathParserException("JFlex lexer error: " + e.Reason());
            } catch (CupError e) {
                throw new XPathParserException("CUP parser error: " + e.Reason());
            } catch (Exception e) {
                throw new XPathParserException(e.Message);
            }
        }
    }
}
