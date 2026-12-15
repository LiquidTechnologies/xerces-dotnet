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
// (dom/DOMAddLines.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Xni;
using static LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandlerConstants;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;

namespace LiquidTechnologies.Samples.Dom
{
    /// <summary>
    /// A sample of Adding lines to the DOM Node. This sample program illustrates:
    /// - How to override methods from  DocumentHandler ( XMLDocumentHandler)
    /// - How to turn off ignorable white spaces by overriding ignorableWhiteSpace
    /// - How to use the SAX Locator to return row position ( line number of DOM element).
    /// - How to attach user defined Objects to Nodes using method setUserData
    /// This example relies on the following:
    /// - Turning off the "fast" DOM so we can use set expansion to FULL
    /// </summary>
    public class DOMAddLines : DOMParser
    {
        /// <summary>Print writer.</summary>
        private TextWriter @out;

        private static bool NotIncludeIgnorableWhiteSpaces = false;

        private XMLLocator locator;

        public DOMAddLines(string inputName)
        {
            //fNodeExpansion = FULL; // faster than: this.setFeature("http://apache.org/xml/features/defer-node-expansion", false);

            try {
               this.SetFeature( "http://apache.org/xml/features/dom/defer-node-expansion", false );
               this.Parse( inputName );
               @out = JavaWriters.PrintWriter(JavaWriters.OutputStreamWriter(JavaSystem.Out, "UTF8")); // PORT: Java passes System.out as the OutputStream
            } catch ( IOException e ) {
               Console.Error.WriteLine( "except" + e );
            } catch ( LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException e ) {
               Console.Error.WriteLine( "except" + e );
            }
        }

        // constructor
        /// <summary>Prints the specified node, recursively.</summary>
        public virtual void Print(Node node)
        {
            // is there anything to do?
            if ( node == null ) {
               return;
            }

            string lineRowColumn = (string ) ((Node) node).GetUserData("startLine");

            int type = node.NodeType;
            switch ( type ) {
               // print document
               case NodeConstants.DOCUMENT_NODE: {
                     @out.WriteLine(  JavaString.ValueOf(lineRowColumn) + ":" + "<?xml version=\"1.0\" encoding=\"UTF-8\"?>"); // PORT: Java prints null as "null"
                     Print( ((Document)node).DocumentElement);
                     @out.Flush();
                     break;
                  }

                  // print element with attributes
               case NodeConstants.ELEMENT_NODE: {
                     @out.Write( JavaString.ValueOf(lineRowColumn) + ":" + '<'); // PORT: Java prints null as "null"
                     @out.Write(node.NodeName);
                     Attr[] attrs= SortAttributes(node.Attributes);
                     for ( int i = 0; i < attrs.Length; i++ ) {
                        Attr attr = attrs[i];
                        @out.Write(' ');
                        @out.Write(attr.NodeName);
                        @out.Write("=\"");
                        @out.Write( attr.NodeValue);
                        @out.Write('"');
                     }
                     @out.Write('>');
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
                     @out.Write('&');
                     @out.Write(node.NodeName);
                     @out.Write(';');
                     break;
                  }

                  // print cdata sections
               case NodeConstants.CDATA_SECTION_NODE: {
                     @out.Write("<![CDATA[");
                     @out.Write(node.NodeValue);
                     @out.Write("]]>");
                     break;
                  }

                  // print text
               case NodeConstants.TEXT_NODE: {
                     @out.Write(  node.NodeValue);
                     break;
                  }

                  // print processing instruction
               case NodeConstants.PROCESSING_INSTRUCTION_NODE: {
                     @out.Write("<?");
                     @out.Write(node.NodeName);
                     string data = node.NodeValue;
                     if ( data != null && data.Length > 0 ) {
                        @out.Write(' ');
                        @out.Write(data);
                     }
                     @out.Write("?>");
                     break;
                  }
            }

            if ( type == NodeConstants.ELEMENT_NODE ) {
               @out.Write("</");
               @out.Write(node.NodeName);
               @out.Write('>');
            }

            @out.Flush();
        }

        // print(Node)
        /// <summary>Returns a sorted list of attributes.</summary>
        private Attr[] SortAttributes(NamedNodeMap attrs)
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
        
        /* Methods that we override */
        
        /*   We override startElement callback  from DocumentHandler */
        public override void StartElement(QName elementQName, XMLAttributes attrList, Augmentations augs)
        {
            base.StartElement(elementQName, attrList, augs);

            Node node = null;
            try {
            node = (Node) this.GetProperty( "http://apache.org/xml/properties/dom/current-element-node" );
            //System.out.println( "The node = " + node );  TODO JEFF
            }
            catch( LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException ex )
            {
                Console.Error.WriteLine( "except" + ex );;
            }
            if( node != null )
                node.SetUserData( "startLine", JavaString.ValueOf( locator.LineNumber ), null ); // Save location String into node
        }

        //startElement
        
        /* We override startDocument callback from DocumentHandler */
        public override void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
        {
            base.StartDocument(locator, encoding, namespaceContext, augs);
            this.locator = locator;
            Node node = null ;
             try {
             node = (Node) this.GetProperty( "http://apache.org/xml/properties/dom/current-element-node" );
             }
            catch( LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException ex )
             {
               Console.Error.WriteLine( "except" + ex );;
             }

            if( node != null )
                 node.SetUserData( "startLine", JavaString.ValueOf( locator.LineNumber ), null ); // Save location String into node
        }

        //startDocument
        public override void IgnorableWhitespace(XMLString text, Augmentations augs)
        {
            if(! NotIncludeIgnorableWhiteSpaces )
               base.IgnorableWhitespace( text, augs);
            else {
               // Ignore ignorable white spaces
            }
        }

        // ignorableWhitespace
        
        
        
        //
        // Main
        //
        /// <summary>Main program entry point.</summary>
        public static void Main(string[] argv)
        {
             // is there anything to do?
             if ( argv.Length == 0 ) {
                PrintUsage();
                Environment.Exit(1);
             }
             // check parameters

             for ( int i = 0; i < argv.Length; i++ ) {
                string arg = argv[i];

                // options
                if ( arg.StartsWith("-", StringComparison.Ordinal) ) {
                   if ( arg.Equals("-h", StringComparison.Ordinal) ) {
                      PrintUsage();
                      Environment.Exit(1);
                   }
                   if (arg.Equals("-i", StringComparison.Ordinal)) {
                          NotIncludeIgnorableWhiteSpaces = true;
                          continue;
                      }

                }
             // DOMAddLine parse and print

             DOMAddLines domAddExample = new DOMAddLines( arg );
             Document doc             = domAddExample.Document;
             domAddExample.Print( doc ); // PORT: the converter took print(Node) for PrintWriter.print

            }
        }

        // main(String[])
        /// <summary>Prints the usage.</summary>
        private static void PrintUsage()
        {
            Console.Error.WriteLine("usage: jre dom.DOMAddLines (options) uri ...");
            Console.Error.WriteLine();
            Console.Error.WriteLine("  -h       Display help screen.");
            Console.Error.WriteLine("  -i       Don't print ignorable white spaces.");
        }

        // printUsage()
    }
}
