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
// (org/apache/xerces/dom/DOMMessageFormatter.java, commit d1046958).

using System;
using System.Globalization;
using System.Text;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>Used to format DOM error messages, using the system locale.</summary>
    public class DOMMessageFormatter
    {
        public static readonly string DOM_DOMAIN = "http://www.w3.org/dom/DOMTR";

        public static readonly string XML_DOMAIN = "http://www.w3.org/TR/1998/REC-xml-19980210";

        public static readonly string SERIALIZER_DOMAIN = "http://apache.org/xml/serializer";

        private static ResourceBundle domResourceBundle = null;

        private static ResourceBundle xmlResourceBundle = null;

        private static ResourceBundle serResourceBundle = null;

        private static CultureInfo locale = null;

        internal DOMMessageFormatter()
        {
            locale = CultureInfo.CurrentCulture;
        }

        /// <summary>
        /// Formats a message with the specified arguments using the given
        /// locale information.
        /// </summary>
        /// <param name="domain">domain from which error string is to come.</param>
        /// <param name="key">The message key.</param>
        /// <param name="arguments">
        /// The message replacement text arguments. The order
        ///                  of the arguments must match that of the placeholders
        ///                  in the actual message.
        /// </param>
        /// <returns>the formatted message.</returns>
        /// <exception cref="MissingResourceException">
        /// Thrown if the message with the
        ///                                  specified key cannot be found.
        /// </exception>
        public static string FormatMessage(string domain, string key, object[] arguments)
        {
            ResourceBundle resourceBundle = GetResourceBundle(domain);
            if(resourceBundle == null){
                Init();
                resourceBundle = GetResourceBundle(domain);
                if(resourceBundle == null)
                    throw new MissingResourceException("Unknown domain" + domain, null, key);
            }
            // format message
            string msg;
            try {
                msg = key + ": " + resourceBundle.GetString(key);
                if (arguments != null) {
                    try {
                        msg = MessageFormat.Format(msg, arguments);
                    }
                    catch (Exception) {
                        msg = resourceBundle.GetString("FormatFailed");
                        msg += " " + resourceBundle.GetString(key);
                    }
                }
            } // error
            catch (MissingResourceException) {
                msg = resourceBundle.GetString("BadMessageKey");
                throw new MissingResourceException(key, msg, key);
            }

            // no message
            if (msg == null) {
                msg = key;
                if (arguments.Length > 0) {
                    StringBuilder str = new StringBuilder(msg);
                    str.Append('?');
                    for (int i = 0; i < arguments.Length; i++) {
                        if (i > 0) {
                            str.Append('&');
                        }
                        str.Append(JavaString.ValueOf(arguments[i]));
                    }
                }
            }

            return msg;
        }

        internal static ResourceBundle GetResourceBundle(string domain)
        {
            if (domain == DOM_DOMAIN || domain.Equals(DOM_DOMAIN, StringComparison.Ordinal)) {
                return domResourceBundle;
            }
            else if (domain == XML_DOMAIN || domain.Equals(XML_DOMAIN, StringComparison.Ordinal)) {
                return xmlResourceBundle;
            }
            else if (domain == SERIALIZER_DOMAIN || domain.Equals(SERIALIZER_DOMAIN, StringComparison.Ordinal)) {
                return serResourceBundle;
            }
            return null;
        }

        /// <summary>Initialize Message Formatter.</summary>
        public static void Init()
        {
            CultureInfo _locale = locale;
            if (_locale == null) {
                _locale = CultureInfo.CurrentCulture;
            }
            domResourceBundle = ResourceBundle.GetBundle("org.apache.xerces.impl.msg.DOMMessages", _locale);
            serResourceBundle = ResourceBundle.GetBundle("org.apache.xerces.impl.msg.XMLSerializerMessages", _locale);
            xmlResourceBundle = ResourceBundle.GetBundle("org.apache.xerces.impl.msg.XMLMessages", _locale);
        }

        /// <summary>Set Locale to be used by the formatter.</summary>
        /// <param name="dlocale"></param>
        public static void SetLocale(CultureInfo dlocale)
        {
            locale = dlocale;
        }
    }
}
