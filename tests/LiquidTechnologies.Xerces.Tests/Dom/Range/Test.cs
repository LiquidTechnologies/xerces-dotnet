/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 * 
 *      http://www.apache.org/licenses/LICENSE-2.0
 * 
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (dom/range/Test.java, commit d1046958).

using System;
using System.IO;
using System.Text;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.Apis.Org.W3c.Dom.Ranges;
using LiquidTechnologies.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Parsers;

namespace LiquidTechnologies.Xerces.Tests.Dom.Range
{
    // PORT: Range is the enclosing test namespace here, so the DOM type gets an alias
    using Range = LiquidTechnologies.Apis.Org.W3c.Dom.Ranges.Range;

    /// <summary>
    /// This RangeTest tests all of the cases delineated as examples
    /// in the DOM Level 2 Range specification, and a few others.
    /// These do not by any means completely test the API and
    /// corner cases.
    /// </summary>
    [TestFixture]
    [NonParallelizable] // PORT: sets the default parser configuration (DefaultParserConfiguration)
    public class Test
    {
        private string savedConfiguration;

        internal static readonly bool DEBUG = false;

        internal static readonly string[] tests = {
        "<FOO>AB<MOO>CD</MOO>CD</FOO>",
        "<FOO>A<MOO>BC</MOO>DE</FOO>",
        "<FOO>XY<BAR>ZW</BAR>Q</FOO>",
        "<FOO><BAR1>AB</BAR1><BAR2/><BAR3>CD</BAR3></FOO>",
        "<A><B><M/><C><D/><E/><F/><HELLO/></C><N/><O/></B>"+
        "<Z><X/><Y/></Z>"+
        "<G/><Q><V/><W/></Q></A>"
    };

        internal static readonly string[] deleteResult = {
        "<FOO>ACD</FOO>",
        "<FOO>A<MOO>B</MOO>E</FOO>",
        "<FOO>X<BAR>W</BAR>Q</FOO>",
        "<FOO><BAR1>A</BAR1><BAR3>D</BAR3></FOO>",
        "<A><B><M></M><C><D></D></C></B><Q><W></W></Q></A>"
    };

        internal static readonly string[] extractResult = {
        "B<MOO>CD</MOO>",
        "<MOO>C</MOO>D",
        "Y<BAR>Z</BAR>",
        "<BAR1>B</BAR1><BAR2></BAR2><BAR3>C</BAR3>",
        "<B><C><E></E><F></F><HELLO></HELLO></C>"+
        "<N></N><O></O></B><Z><X></X><Y></Y></Z><G></G><Q><V></V></Q>"
    };

        internal const string INSERT = "***";

        internal static readonly string[] insertResult = {
"<FOO>A"+INSERT+"B<MOO>CD</MOO>CD</FOO>",
"<FOO>A<MOO>B"+INSERT+"C</MOO>DE</FOO>",
"<FOO>X"+INSERT+"Y<BAR>ZW</BAR>Q</FOO>",
"<FOO><BAR1>A"+INSERT+"B</BAR1><BAR2></BAR2><BAR3>CD</BAR3></FOO>",
"<A><B><M></M><C><D></D>"+INSERT+"<E></E><F></F><HELLO></HELLO></C>"+
"<N></N><O></O></B><Z><X></X><Y></Y></Z><G></G><Q><V></V><W></W></Q></A>"
    };

        internal const string SURROUND = "SURROUND";

        internal static readonly string[] surroundResult = {
"<FOO>A<"+SURROUND+">B<MOO>CD</MOO>C</"+SURROUND+">D</FOO>",
"<FOO>A<MOO>B<"+SURROUND+">C</"+SURROUND+"></MOO>DE</FOO>",
"<FOO>X<"+SURROUND+">Y<BAR>ZW</BAR></"+SURROUND+">Q</FOO>",
"<FOO><BAR1>AB</BAR1><"+SURROUND+"><BAR2></BAR2></"+SURROUND+"><BAR3>CD</BAR3></FOO>",
"<A><B><M></M><C><D></D><E></E><F></F><HELLO></HELLO></C>"+
"<N></N><O></O></B><Z><"+SURROUND+"><X></X><Y></Y></"+SURROUND+"></Z>"+
"<G></G><Q><V></V><W></W></Q></A>"
    };

        internal static readonly string[] rangeDelete = {
    "<P>Abcd efgh The Range ijkl</P>",
    "<p>Abcd efgh The Range ijkl</p>",
    "<P>ABCD efgh The <EM>Range</EM> ijkl</P>",
    "<P>Abcd efgh The Range ijkl</P>",
    "<P>Abcd <EM>efgh The Range ij</EM>kl</P>"
    };

        //
        internal static readonly string[] rangeDeleteResult = {
    "<P>Abcd ^Range ijkl</P>",
    "<p>Abcd ^kl</p>",
    "<P>ABCD ^<EM>ange</EM> ijkl</P>",
    "<P>Abcd ^he Range ijkl</P>",
    "<P>Abcd ^kl</P>"
    };

        internal const string INSERT2 = "<P>Abcd efgh XY blah ijkl</P>";

        internal const string INSERTED_TEXT = "INSERTED TEXT";

        internal static readonly string[] rangeInsertResult = {
    "<P>Abcd efgh INSERTED TEXTXY blah ijkl</P>",
    "<P>Abcd efgh XINSERTED TEXTY blah ijkl</P>",
    "<P>Abcd efgh XYINSERTED TEXT blah ijkl</P>",
    "<P>Abcd efgh XY blahINSERTED TEXT ijkl</P>"
    };

        private DOMParser parser;

        [TearDown]
        public void RestoreConfiguration()
        {
            DefaultParserConfiguration.Restore(savedConfiguration);
        }

        [SetUp]

        public void SetUp()
        {
            savedConfiguration = DefaultParserConfiguration.Use(DefaultParserConfiguration.Xml11);
            parser = new DOMParser();
        }

        [Test]

        public void TestDelete()
        {
            for (int i = 0; i < tests.Length; i++) {
                parser.Parse(new InputSource(new StringReader(tests[i])));
                DocumentImpl document = (DocumentImpl)parser.Document;
                Range range = document.CreateRange();
                Node root = document.DocumentElement;

                if (i == 0) {
                    range.SetStart(root.FirstChild, 1);
                    range.SetEndBefore(root.LastChild);
                }
                else if (i == 1) {
                    Node n1 = root.FirstChild.NextSibling.FirstChild;
                    range.SetStart(n1, 1);
                    range.SetEnd(root.LastChild, 1);
                }
                else if (i == 2) {
                    range.SetStart(root.FirstChild, 1);
                    Node n2 = root.FirstChild.NextSibling.FirstChild;
                    range.SetEnd(n2, 1);
                }
                else if (i == 3) {
                    Node n3 = root.FirstChild.FirstChild;
                    range.SetStart(n3, 1);
                    range.SetEnd(root.LastChild.FirstChild, 1);
                }
                else if (i == 4) {
                    Node n4 = root.FirstChild.FirstChild.NextSibling.FirstChild;
                    range.SetStartAfter(n4);
                    range.SetEndAfter(root.LastChild.FirstChild);
                }

                range.DeleteContents();
                string result = ToString(document);
                ClassicAssert.AreEqual(deleteResult[i], result, "Delete test[" + i + "]");
            }
        }

        [Test]

        public void TestExtract()
        {
            for (int i = 0; i < tests.Length; i++) {
                parser.Parse(new InputSource(new StringReader(tests[i])));
                DocumentImpl document = (DocumentImpl)parser.Document;
                Range range = document.CreateRange();
                Node root = document.DocumentElement;

                if (i == 0) {
                    range.SetStart(root.FirstChild, 1);
                    range.SetEndBefore(root.LastChild);
                }
                else if (i == 1) {
                    Node n1 = root.FirstChild.NextSibling.FirstChild;
                    range.SetStart(n1, 1);
                    range.SetEnd(root.LastChild, 1);
                }
                else if (i == 2) {
                    range.SetStart(root.FirstChild, 1);
                    Node n2 = root.FirstChild.NextSibling.FirstChild;
                    range.SetEnd(n2, 1);
                }
                else if (i == 3) {
                    Node n3 = root.FirstChild.FirstChild;
                    range.SetStart(n3, 1);
                    range.SetEnd(root.LastChild.FirstChild, 1);
                }
                else if (i == 4) {
                    Node n4 = root.FirstChild.FirstChild.NextSibling.FirstChild;
                    range.SetStartAfter(n4);
                    range.SetEndAfter(root.LastChild.FirstChild);
                }

                DocumentFragment frag = range.ExtractContents();
                string result = ToString(document);
                ClassicAssert.AreEqual(deleteResult[i], result, "Extract document test[" + i + "]");
                string fragResult = ToString(frag);
                ClassicAssert.AreEqual(extractResult[i], fragResult, "Extract fragment test[" + i + "]");
            }
        }

        [Test]

        public void TestClone()
        {
            for (int i = 0; i < tests.Length; i++) {
                parser.Parse(new InputSource(new StringReader(tests[i])));
                DocumentImpl document = (DocumentImpl)parser.Document;
                Range range = document.CreateRange();
                Node root = document.DocumentElement;

                if (i == 0) {
                    range.SetStart(root.FirstChild, 1);
                    range.SetEndBefore(root.LastChild);
                }
                else if (i == 1) {
                    Node n1 = root.FirstChild.NextSibling.FirstChild;
                    range.SetStart(n1, 1);
                    range.SetEnd(root.LastChild, 1);
                }
                else if (i == 2) {
                    range.SetStart(root.FirstChild, 1);
                    Node n2 = root.FirstChild.NextSibling.FirstChild;
                    range.SetEnd(n2, 1);
                }
                else if (i == 3) {
                    Node n3 = root.FirstChild.FirstChild;
                    range.SetStart(n3, 1);
                    range.SetEnd(root.LastChild.FirstChild, 1);
                }
                else if (i == 4) {
                    Node n4 = root.FirstChild.FirstChild.NextSibling.FirstChild;
                    range.SetStartAfter(n4);
                    range.SetEndAfter(root.LastChild.FirstChild);
                }

                DocumentFragment frag = range.CloneContents();
                string fragResult = ToString(frag);
                ClassicAssert.AreEqual(extractResult[i], fragResult, "Clone test[" + i + "]");
            }
        }

        [Test]

        public void TestInsert()
        {
            for (int i = 0; i < tests.Length; i++) {
                parser.Parse(new InputSource(new StringReader(tests[i])));
                DocumentImpl document = (DocumentImpl)parser.Document;
                Range range = document.CreateRange();
                Node root = document.DocumentElement;

                if (i == 0) {
                    range.SetStart(root.FirstChild, 1);
                    range.SetEndBefore(root.LastChild);
                }
                else if (i == 1) {
                    Node n1 = root.FirstChild.NextSibling.FirstChild;
                    range.SetStart(n1, 1);
                    range.SetEnd(root.LastChild, 1);
                }
                else if (i == 2) {
                    range.SetStart(root.FirstChild, 1);
                    Node n2 = root.FirstChild.NextSibling.FirstChild;
                    range.SetEnd(n2, 1);
                }
                else if (i == 3) {
                    Node n3 = root.FirstChild.FirstChild;
                    range.SetStart(n3, 1);
                    range.SetEnd(root.LastChild.FirstChild, 1);
                }
                else if (i == 4) {
                    Node n4 = root.FirstChild.FirstChild.NextSibling.FirstChild;
                    range.SetStartAfter(n4);
                    range.SetEndAfter(root.LastChild.FirstChild);
                }

                range.InsertNode(document.CreateTextNode(INSERT));
                string result = ToString(document);
                ClassicAssert.AreEqual(insertResult[i], result, "Insert test[" + i + "]");
            }
        }

        [Test]

        public void TestSurround()
        {
            for (int i = 0; i < tests.Length; i++) {
                parser.Parse(new InputSource(new StringReader(tests[i])));
                DocumentImpl document = (DocumentImpl)parser.Document;
                Range range = document.CreateRange();
                Node root = document.DocumentElement;
                Node surroundNode = document.CreateElement(SURROUND);

                if (i == 0) {
                    range.SetStart(root.FirstChild, 1);
                    range.SetEnd(root.LastChild, 1);
                }
                else if (i == 1) {
                    Node n1 = root.FirstChild.NextSibling.FirstChild;
                    range.SetStart(n1, 1);
                    range.SetEnd(n1, 2);
                }
                else if (i == 2) {
                    range.SetStart(root.FirstChild, 1);
                    Node n2 = root.FirstChild.NextSibling.FirstChild;
                    range.SetEnd(n2, 1);
                    range.SetEndBefore(root.LastChild);
                }
                else if (i == 3) {
                    Node n3 = root.FirstChild.FirstChild;
                    range.SetStart(n3, 1);
                    range.SetEnd(root.LastChild.FirstChild, 1);
                    range.SelectNode(root.FirstChild.NextSibling);
                }
                else if (i == 4) {
                    Node n4 = root.FirstChild.FirstChild.NextSibling.FirstChild;
                    range.SetStartAfter(n4);
                    range.SetEndAfter(root.LastChild.FirstChild);
                    range.SelectNodeContents(root.FirstChild.NextSibling);
                }

                // TODO: surroundContents may throw RangeException for some cases
                try {
                    range.SurroundContents(surroundNode);
                } catch (LiquidTechnologies.Apis.Org.W3c.Dom.Ranges.RangeException) {
                }
                string result = ToString(document);
                ClassicAssert.AreEqual(surroundResult[i], result, "Surround test[" + i + "]");
            }
        }

        [Test]

        public void TestInsert2()
        {
            for (int i = 0; i < 4; i++) {
                parser.Parse(new InputSource(new StringReader(INSERT2)));
                DocumentImpl document = (DocumentImpl)parser.Document;
                Node root = document.DocumentElement;
                Range range = document.CreateRange();
                range.SetStart(root.FirstChild, 11);
                range.SetEnd(root.FirstChild, 18);
                Range rangei = document.CreateRange();
                if (i == 0) {
                    rangei.SetStart(root.FirstChild, 10);
                    rangei.SetEnd(root.FirstChild, 10);
                }
                if (i == 1) {
                    rangei.SetStart(root.FirstChild, 11);
                    rangei.SetEnd(root.FirstChild, 11);
                }
                if (i == 2) {
                    rangei.SetStart(root.FirstChild, 12);
                    rangei.SetEnd(root.FirstChild, 12);
                }
                if (i == 3) {
                    rangei.SetStart(root.FirstChild, 17);
                    rangei.SetEnd(root.FirstChild, 17);
                }

                rangei.InsertNode(document.CreateTextNode(INSERTED_TEXT));

                string result = ToString(document);
                ClassicAssert.AreEqual(rangeInsertResult[i], result, "Insert2 test[" + i + "]");
            }
        }

        [Test]

        public void TestDelete2()
        {
            for (int i = 0; i < rangeDelete.Length; i++) {
                parser.Parse(new InputSource(new StringReader(rangeDelete[i])));
                DocumentImpl document = (DocumentImpl)parser.Document;
                Range range = document.CreateRange();
                Range ranged = document.CreateRange();
                Node root = document.DocumentElement;

                if (i == 0) {
                    ranged.SetStart(root.FirstChild, 5);
                    ranged.SetEnd(root.FirstChild, 14);

                    range.SetStart(root.FirstChild, 11);
                    range.SetEnd(root.FirstChild, 19);
                }
                else if (i == 1) {
                    ranged.SetStart(root.FirstChild, 5);
                    ranged.SetEnd(root.FirstChild, 22);

                    range.SetStart(root.FirstChild, 11);
                    range.SetEnd(root.FirstChild, 21);
                }
                else if (i == 2) {
                    ranged.SetStart(root.FirstChild, 5);
                    ranged.SetEnd(root.FirstChild.NextSibling
                        .FirstChild, 1);

                    range.SetStart(root.FirstChild, 11);

                    range.SetEndAfter(root.FirstChild.NextSibling
                        .FirstChild);
                }
                else if (i == 3) {
                    ranged.SetStart(root.FirstChild, 5);
                    ranged.SetEnd(root.FirstChild, 11);

                    range.SetStart(root.FirstChild, 11);
                    range.SetEnd(root.FirstChild, 21);
                }
                else if (i == 4) {
                    ranged.SelectNode(root.FirstChild.NextSibling);

                    range.SetStart(root.FirstChild.NextSibling
                        .FirstChild, 6);
                    range.SetEnd(root.FirstChild.NextSibling
                        .FirstChild, 15);
                }

                ranged.DeleteContents();
                ranged.InsertNode(document.CreateTextNode("^"));

                string result = ToString(document);
                ClassicAssert.AreEqual(rangeDeleteResult[i], result, "Delete2 test[" + i + "]");
            }
        }

        internal StringBuilder sb;

        internal bool canonical = true;

        internal virtual string ToString(Node node)
        {
            sb = new StringBuilder();
            return Print(node);
        }

        /// <summary>Prints the specified node, recursively.</summary>
        public virtual string Print(Node node)
        {

            // is there anything to do?
            if ( node == null ) {
               return sb.ToString();
            }

            int type = node.NodeType;
            switch ( type ) {
               // print document
               case NodeConstants.DOCUMENT_NODE: {
                     return Print(((Document)node).DocumentElement);
                  }

                  // print element with attributes
               case NodeConstants.ELEMENT_NODE: {
                     sb.Append('<');
                     sb.Append(node.NodeName);
                     Attr[] attrs= SortAttributes(node.Attributes);
                     for ( int i = 0; i < attrs.Length; i++ ) {
                        Attr attr = attrs[i];
                        sb.Append(' ');
                        sb.Append(attr.NodeName);
                        sb.Append("=\"");
                        sb.Append(Normalize(attr.NodeValue));
                        sb.Append('"');
                     }
                     sb.Append('>');
                     NodeList children = node.ChildNodes;
                     if ( children != null ) {
                        int len = children.Length;
                        for ( int i = 0; i < len; i++ ) {
                           Print(children.Item(i));
                        }
                     }
                     break;
                  }

                  // handle entity reference nodes
               case NodeConstants.ENTITY_REFERENCE_NODE: {
                     if ( canonical ) {
                        NodeList children = node.ChildNodes;
                        if ( children != null ) {
                           int len = children.Length;
                           for ( int i = 0; i < len; i++ ) {
                              Print(children.Item(i));
                           }
                        }
                     } else {
                        sb.Append('&');
                        sb.Append(node.NodeName);
                        sb.Append(';');
                     }
                     break;
                  }

                  // print cdata sections
               case NodeConstants.CDATA_SECTION_NODE: {
                     if ( canonical ) {
                        sb.Append(Normalize(node.NodeValue));
                     } else {
                        sb.Append("<![CDATA[");
                        sb.Append(node.NodeValue);
                        sb.Append("]]>");
                     }
                     break;
                  }

                  // print text
               case NodeConstants.TEXT_NODE: {
                     sb.Append(Normalize(node.NodeValue));
                     break;
                  }

                  // print processing instruction
               case NodeConstants.PROCESSING_INSTRUCTION_NODE: {
                     sb.Append("<?");
                     sb.Append(node.NodeName);
                     string data = node.NodeValue;
                     if ( data != null && data.Length > 0 ) {
                        sb.Append(' ');
                        sb.Append(data);
                     }
                     sb.Append("?>");
                     break;
                  }
                  // handle entity reference nodes
               case NodeConstants.DOCUMENT_FRAGMENT_NODE: {
                  NodeList children = node.ChildNodes;
                  if ( children != null ) {
                      int len = children.Length;
                      for ( int i = 0; i < len; i++ ) {
                           Print(children.Item(i));
                      }
                  }
                     break;
                  }
            }

            if ( type == NodeConstants.ELEMENT_NODE ) {
               sb.Append("</");
               sb.Append(node.NodeName);
               sb.Append('>');
            }

            return sb.ToString();
        }

        // print(Node)
        /// <summary>Returns a sorted list of attributes.</summary>
        protected internal virtual Attr[] SortAttributes(NamedNodeMap attrs)
        {

            int len = (attrs != null) ? attrs.Length : 0;
            Attr[] array= new Attr[len];
            for ( int i = 0; i < len; i++ ) {
               array[i] = (Attr)attrs.Item(i);
            }
            for ( int i = 0; i < len - 1; i++ ) {
               string name  = array[i].NodeName;
               int    index = i;
               for ( int j = i + 1; j < len; j++ ) {
                  string curName = array[j].NodeName;
                  if ( curName.CompareToOrdinal(name) < 0 ) {
                     name  = curName;
                     index = j;
                  }
               }
               if ( index != i ) {
                  Attr temp    = array[i];
                  array[i]     = array[index];
                  array[index] = temp;
               }
            }

            return (array);
        }

        // sortAttributes(NamedNodeMap):Attr[]
        /// <summary>Normalizes the given string.</summary>
        protected internal virtual string Normalize(string s)
        {
            StringBuilder str = new StringBuilder();

            int len = (s != null) ? s.Length : 0;
            for ( int i = 0; i < len; i++ ) {
               char ch = s[i];
               switch ( ch ) {
                  case '<': {
                        str.Append("&lt;");
                        break;
                     }
                  case '>': {
                        str.Append("&gt;");
                        break;
                     }
                  case '&': {
                        str.Append("&amp;");
                        break;
                     }
                  case '"': {
                        str.Append("&quot;");
                        break;
                     }
                  case '\r':
                  case '\n': {
                        if ( canonical ) {
                           str.Append("&#");
                           str.Append(JavaInteger.ToString(ch));
                           str.Append(';');
                           break;
                        }
                        goto default; // PORT: Java falls through
                     }
                  default: {
                        str.Append(ch);
                        break;
                     }
               }
            }

            return (str.ToString());
        }

        // normalize(String):String
    }
}
