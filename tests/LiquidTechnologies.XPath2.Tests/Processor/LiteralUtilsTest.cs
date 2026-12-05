/*******************************************************************************
 * Copyright (c) 2009 Jesper Steen Møller and others.
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Jesper Steen Moller - initial API and implementation
 *******************************************************************************/
// Ported to C# by Liquid Technologies from xercesj/xpath20
// (org/eclipse/wst/xml/xpath2/processor/test/LiteralUtilsTest.java).
// PORT-HANDWRITTEN: ported by hand as NUnit tests (Phase D), not by tools/port/xpath2/tests.sh.

using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.XPath2.Processor.Internal.Utils;

namespace LiquidTechnologies.XPath2.Tests.Processor
{
    [TestFixture]
    public class LiteralUtilsTest
    {
        [Test]
        public void TestUnquoteDouble()
        {
            string original = "\"Henry \"\"Billie The Kid\"\" McCarty\"";

            ClassicAssert.AreEqual("Henry \"Billie The Kid\" McCarty", LiteralUtils.Unquote(original));
        }

        [Test]
        public void TestDoubleFirst()
        {
            string original = "\"\"\"Billie\"\" is the name\"";

            ClassicAssert.AreEqual("\"Billie\" is the name", LiteralUtils.Unquote(original));
        }

        [Test]
        public void TestDoubleLast()
        {
            string original = "\"The name is \"\"Billie\"\"\"";

            ClassicAssert.AreEqual("The name is \"Billie\"", LiteralUtils.Unquote(original));
        }

        [Test]
        public void TestUnquoteSingle()
        {
            string original = "'Don''t shoot the messenger'";
            ClassicAssert.AreEqual("Don't shoot the messenger", LiteralUtils.Unquote(original));
        }

        [Test]
        public void TestSingleFirst()
        {
            string original = "'''s-Hertogenbosch is in The Netherlands'";
            // http://en.wikipedia.org/wiki/'s-Hertogenbosch   (it is nice there, actually)
            ClassicAssert.AreEqual("'s-Hertogenbosch is in The Netherlands", LiteralUtils.Unquote(original));
        }

        [Test]
        public void TestSingleLast()
        {
            string original = "'He''s so tall, over 6'''";
            ClassicAssert.AreEqual("He's so tall, over 6'", LiteralUtils.Unquote(original));
        }
    }
}
