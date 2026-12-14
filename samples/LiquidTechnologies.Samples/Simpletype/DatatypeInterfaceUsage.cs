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
// (simpletype/DatatypeInterfaceUsage.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Xs;
using LiquidTechnologies.Xerces.Xs.Datatypes;

namespace LiquidTechnologies.Samples.Simpletype
{
    /// <summary>
    /// Demonstrates how to use the datatype interfaces in
    /// <c>org.apache.xerces.xs.datatypes</c>.
    /// </summary>
    public class DatatypeInterfaceUsage : DefaultHandler
    {
        private readonly PSVIProvider provider;

        public DatatypeInterfaceUsage(PSVIProvider p)
        {
            provider = p;
        }

        /// <param name="args"></param>
        public static void Main(string[] args)
        {

            if(args.Length == 2) {
                // Use SAX parser and store the PSVIProvider to access PSVI info.
                SAXParserFactory fact = SAXParserFactory.NewInstance();
                fact.Schema = SchemaFactory.NewInstance(XMLConstants.W3C_XML_SCHEMA_NS_URI).NewSchema(new FileInfo(args[0]));
                SAXParser parser = fact.NewSAXParser();
                PSVIProvider p = (PSVIProvider)parser.XMLReader;

                parser.Parse(args[1], new DatatypeInterfaceUsage(p));
            }
            else
                PrintUsage();
        }

        internal static void PrintUsage()
        {
            Console.Error.WriteLine("USAGE: java java.DatatypeInterfaceUsage <xsd file name (one only)> <xml file name(one only)>");
        }

        public override void EndElement(string uri, string localName, string qName)
        {
            ElementPSVI psvi = provider.ElementPSVI;
            if(psvi != null) {
                //If there was an element content
                object value = psvi.ActualNormalizedValue;
                short type = psvi.ActualNormalizedValueType;
                if(value != null) {
                    switch(type) {
                    case XSConstants.INTEGER_DT:
                    case XSConstants.DECIMAL_DT:
                    case XSConstants.INT_DT:
                    case XSConstants.LONG_DT:
                    case XSConstants.SHORT_DT:
                    case XSConstants.BYTE_DT:
                    case XSConstants.UNSIGNEDBYTE_DT:
                    case XSConstants.UNSIGNEDINT_DT:
                    case XSConstants.UNSIGNEDLONG_DT:
                    case XSConstants.UNSIGNEDSHORT_DT:
                        XSDecimal @decimal = (XSDecimal)value;
                        Console.Out.WriteLine(@decimal.Int);
                        break;

                    case XSConstants.DATE_DT:
                    case XSConstants.DATETIME_DT:
                    case XSConstants.GDAY_DT:
                    case XSConstants.GMONTH_DT:
                    case XSConstants.GMONTHDAY_DT:
                    case XSConstants.GYEAR_DT:
                    case XSConstants.GYEARMONTH_DT:
                    case XSConstants.DURATION_DT:
                    case XSConstants.TIME_DT:
                        XSDateTime dt = (XSDateTime)value;
                        Console.Out.WriteLine(dt.Days);
                        break;

                    case XSConstants.FLOAT_DT:
                        XSFloat f = (XSFloat)value;
                        Console.Out.WriteLine(f.Value);
                        break;

                    case XSConstants.DOUBLE_DT:
                        XSDouble d = (XSDouble)value;
                        Console.Out.WriteLine(d.Value);
                        break;

                    case XSConstants.HEXBINARY_DT:
                    case XSConstants.BASE64BINARY_DT:
                        ByteList list = (ByteList)value;
                        Console.Out.WriteLine(list.Length);
                        break;

                    case XSConstants.LIST_DT:
                    case XSConstants.LISTOFUNION_DT:
                        ObjectList l = (ObjectList)value;
                        Console.Out.WriteLine(l.Length);
                        break;

                    case XSConstants.QNAME_DT:
                        XSQName qname = (XSQName)value;
                        Console.Out.WriteLine(qname.XNIQName);
                        break;

                    default:
                        Console.Out.WriteLine("error!!!");
                        break; // PORT: Java falls out of the switch
                    }
                }
            }
            base.EndElement(uri, localName, qName);
        }
    }
}
