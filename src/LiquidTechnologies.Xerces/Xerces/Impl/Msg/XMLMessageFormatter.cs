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
// (org/apache/xerces/impl/msg/XMLMessageFormatter.java, commit d1046958).

using System;
using System.Globalization;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xerces.Impl.Msg
{
    /// <summary>
    /// XMLMessageFormatter provides error messages for the XML 1.0 Recommendation and for
    /// the Namespaces Recommendation
    /// </summary>
    public class XMLMessageFormatter : MessageFormatter
    {
        /// <summary>The domain of messages concerning the XML 1.0 specification.</summary>
        public static readonly string XML_DOMAIN = "http://www.w3.org/TR/1998/REC-xml-19980210";

        public static readonly string XMLNS_DOMAIN = "http://www.w3.org/TR/1999/REC-xml-names-19990114";

        // private objects to cache the locale and resource bundle
        private CultureInfo fLocale = null;

        private ResourceBundle fResourceBundle = null;

        //
        // MessageFormatter methods
        //
        /// <summary>
        /// Formats a message with the specified arguments using the given
        /// locale information.
        /// </summary>
        /// <param name="locale">The locale of the message.</param>
        /// <param name="key">The message key.</param>
        /// <param name="arguments">
        /// The message replacement text arguments. The order
        ///                  of the arguments must match that of the placeholders
        ///                  in the actual message.
        /// </param>
        /// <returns>Returns the formatted message.</returns>
        /// <exception cref="MissingResourceException">
        /// Thrown if the message with the
        ///                                  specified key cannot be found.
        /// </exception>
        public virtual string FormatMessage(CultureInfo locale, string key, object[] arguments)
        {

            if (locale == null) {
                locale = CultureInfo.CurrentCulture;
            }
            if (locale != fLocale) {
                fResourceBundle = ResourceBundle.GetBundle("org.apache.xerces.impl.msg.XMLMessages", locale);
                // memorize the most-recent locale
                fLocale = locale;
            }

            // format message
            string msg;
            try {
                msg = fResourceBundle.GetString(key);
                if (arguments != null) {
                    try {
                        msg = MessageFormat.Format(msg, arguments);
                    }
                    catch (Exception) {
                        msg = fResourceBundle.GetString("FormatFailed");
                        msg += " " + fResourceBundle.GetString(key);
                    }
                }
            }

            // error
            catch (MissingResourceException) {
                msg = fResourceBundle.GetString("BadMessageKey");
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
    }
}
