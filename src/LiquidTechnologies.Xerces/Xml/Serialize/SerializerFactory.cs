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
// (org/apache/xml/serialize/SerializerFactory.java, commit 12a1d295).

using System;
using System.Collections;
using System.IO;
using LiquidTechnologies.Xerces.Compat;

using LiquidTechnologies.Xerces;

namespace LiquidTechnologies.Xml.Serialize
{
    [Obsolete("This class was deprecated in Xerces 2.9.0. It is recommended that new applications use the DOM Level 3 LSSerializer or JAXP's Transformation API for XML (TrAX) for serializing XML and HTML. See the Xerces documentation for more information.")]
    public abstract class SerializerFactory
    {
        /// <summary>
        /// The system property for registering additional implementations of SerializerFactory.
        ///
        ///     Multiple factories can be registered by using a delimiter between the values. Any of the following are supported:
        ///
        /// <ul>
        ///     <li><i>a single space</i></li>
        ///     <li><strong>;</strong> semicolon</li>
        ///     <li><strong>,</strong> comma</li>
        ///     <li><strong>:</strong> colon</li>
        /// </ul>
        /// </summary>
        public const string FactoriesProperty = "org.apache.xml.serialize.factories";

        private static Hashtable _factories = new Hashtable();

        static SerializerFactory()
        {
            SerializerFactory factory;
            string            list;
            StringTokenizer   token;
            string            className;

            // The default factories are always registered first,
            // any factory specified in the properties file and supporting
            // the same method will override the default factory.
            factory =  new SerializerFactoryImpl( Method.XML );
            RegisterSerializerFactory( factory );
            factory =  new SerializerFactoryImpl( Method.HTML );
            RegisterSerializerFactory( factory );
            factory =  new SerializerFactoryImpl( Method.XHTML );
            RegisterSerializerFactory( factory );
            factory =  new SerializerFactoryImpl( Method.TEXT );
            RegisterSerializerFactory( factory );

            list = SecuritySupport.GetSystemProperty( FactoriesProperty );
            if ( list != null ) {
                token = new StringTokenizer( list, " ;,:" );
                while ( token.HasMoreTokens() ) {
                    className = token.NextToken();
                    try {
                        factory = (SerializerFactory) ObjectFactory.NewInstance( className,
                            null /* PORT: no class loaders */, true);
                        if ( _factories.ContainsKey( factory.SupportedMethod ) )
                            _factories[factory.SupportedMethod] = factory;
                    } catch (Exception) { }
                }
            }
        }

        /// <summary>
        /// Register a serializer factory, keyed by the given method string.
        /// Xerces registers default serializer factories for
        /// <ul>
        ///     <li><see cref="Method.XML"/></li>
        ///     <li><see cref="Method.HTML"/></li>
        ///     <li><see cref="Method.XHTML"/></li>
        ///     <li><see cref="Method.TEXT"/></li>
        /// </ul>
        /// </summary>
        /// <param name="factory">the serializer factory to be registered</param>
        public static void RegisterSerializerFactory(SerializerFactory factory)
        {
            string method;

            lock ( _factories ) {
                method = factory.SupportedMethod;
                _factories[method] = factory;
            }
        }

        /// <summary>
        /// Retrieve a serializer factory, keyed by the given method string.
        /// Xerces registers default serializer factories for
        /// <ul>
        ///     <li><see cref="Method.XML"/></li>
        ///     <li><see cref="Method.HTML"/></li>
        ///     <li><see cref="Method.XHTML"/></li>
        ///     <li><see cref="Method.TEXT"/></li>
        /// </ul>
        /// </summary>
        /// <param name="method">the method string to retrieve the SerializerFactory by</param>
        /// <returns>the serializer factory registered with the given method string</returns>
        /// <seealso cref="Method"/>
        public static SerializerFactory GetSerializerFactory(string method)
        {
            return (SerializerFactory) _factories[method];
        }

        /// <summary>
        /// Returns the method supported by this factory and used to register
        /// the factory. This call is required so factories can be added from
        /// a properties file by knowing only the class name. This method is
        /// protected, it is only required by this class but must be implemented
        /// in derived classes.
        /// </summary>
        /// <returns>the method supported by this factory</returns>
        protected internal abstract string SupportedMethod { get; }

        /// <summary>
        /// Create a new serializer based on the <see cref="OutputFormat"/>.
        /// If this method is used to create the serializer, the <see cref="Serializer.SetOutputByteStream"/> or <see cref="Serializer.SetOutputCharStream"/>
        /// methods must be called before serializing a document.
        /// </summary>
        /// <param name="format">the output format to use</param>
        /// <returns>a new serializer for the given output format</returns>
        public abstract Serializer MakeSerializer(OutputFormat format);

        /// <summary>
        /// Create a new serializer, based on the <see cref="OutputFormat"/> and
        /// using the writer as the output character stream.  If this
        /// method is used, the encoding property will be ignored.
        /// </summary>
        /// <param name="writer">an output char stream that will be written to</param>
        /// <param name="format">the output format to use</param>
        /// <returns>a new serializer for the given output format</returns>
        public abstract Serializer MakeSerializer(TextWriter writer, OutputFormat format);

        /// <summary>
        /// Create a new serializer, based on the <see cref="OutputFormat"/> and using the
        /// output stream and the encoding specified in the output format.
        /// </summary>
        /// <param name="output">an output stream that will be written to</param>
        /// <param name="format">the output format to use</param>
        /// <returns>a new serializer for the given output format</returns>
        /// <exception cref="ArgumentException">if the specified encoding is not supported</exception>
        public abstract Serializer MakeSerializer(Stream output, OutputFormat format);
    }
}
