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
// (org/apache/xerces/util/DatatypeMessageFormatter.java, commit d1046958).

using System;
using System.Globalization;
using System.Text;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>Used to format JAXP 1.3 Datatype API error messages using a specified locale.</summary>
    public class DatatypeMessageFormatter
    {
        private const string BASE_NAME = "org.apache.xerces.impl.msg.DatatypeMessages";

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
        /// <returns>the formatted message.</returns>
        /// <exception cref="MissingResourceException">
        /// Thrown if the message with the
        ///                                  specified key cannot be found.
        /// </exception>
        public static string FormatMessage(CultureInfo locale, string key, object[] arguments)
        {

            if (locale == null) {
                locale = CultureInfo.CurrentCulture;
            }
            ResourceBundle resourceBundle =
                ResourceBundle.GetBundle(BASE_NAME, locale);

            // format message
            string msg;
            try {
                msg = resourceBundle.GetString(key);
                if (arguments != null) {
                    try {
                        msg = MessageFormat.Format(msg, arguments);
                    }
                    catch (Exception) {
                        msg = resourceBundle.GetString("FormatFailed");
                        msg += " " + resourceBundle.GetString(key);
                    }
                }
            }

            // error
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
    }
}
