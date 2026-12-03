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
// (org/apache/xerces/impl/io/MalformedByteSequenceException.java, commit d1046958).

using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xerces.Impl.Io
{
    /// <summary>
    /// Signals that a malformed byte sequence was detected
    /// by a <c>java.io.Reader</c> that decodes bytes
    /// of a given encoding into characters.
    /// </summary>
    public sealed class MalformedByteSequenceException : CharConversionException
    {
        //
        // Data
        //
        /// <summary>message formatter *</summary>
        private MessageFormatter fFormatter;

        /// <summary>locale for error message *</summary>
        private CultureInfo fLocale;

        /// <summary>error domain *</summary>
        private string fDomain;

        /// <summary>key for the error message *</summary>
        private string fKey;

        /// <summary>replacement arguements for the error message *</summary>
        private object[] fArguments;

        /// <summary>message text for this message, initially null *</summary>
        private string fMessage;

        //
        // Constructors
        //
        /// <summary>
        /// Constructs a MalformedByteSequenceException with the given
        /// parameters which may be passed to an error reporter to
        /// generate a localized string for this exception.
        /// </summary>
        /// <param name="formatter">
        /// The MessageFormatter used for building the
        ///                  message text for this exception.
        /// </param>
        /// <param name="locale">The Locale for which messages are to be reported.</param>
        /// <param name="domain">The error domain.</param>
        /// <param name="key">The key of the error message.</param>
        /// <param name="arguments">
        /// The replacement arguments for the error message,
        ///                  if needed.
        /// </param>
        public MalformedByteSequenceException(MessageFormatter formatter, CultureInfo locale, string domain, string key, object[] arguments)
        {
            fFormatter = formatter;
            fLocale = locale;
            fDomain = domain;
            fKey = key;
            fArguments = arguments;
        }

        // <init>(MessageFormatter, Locale, String, String, Object[])
        
        //
        // Public methods
        //
        /// <summary>Returns the error domain of the error message.</summary>
        /// <returns>the error domain</returns>
        public string Domain
        {
            get
            {
                return fDomain;
            }
        }

        // getDomain
        /// <summary>Returns the key of the error message.</summary>
        /// <returns>the error key of the error message</returns>
        public string Key
        {
            get
            {
                return fKey;
            }
        }

        // getKey()
        /// <summary>
        /// Returns the replacement arguments for the error
        /// message or <c>null</c> if none exist.
        /// </summary>
        /// <returns>
        /// the replacement arguments for the error message
        /// or <c>null</c> if none exist
        /// </returns>
        public object[] Arguments
        {
            get
            {
                return fArguments;
            }
        }

        // getArguments();
        /// <summary>Returns the localized message for this exception.</summary>
        /// <returns>the localized message for this exception.</returns>
        public override string Message
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                if (fMessage == null) {
                    fMessage = fFormatter.FormatMessage(fLocale, fKey, fArguments);
                    // The references to the message formatter and locale
                    // aren't needed anymore so null them.
                    fFormatter = null;
                    fLocale = null;
                }
                return fMessage;
            }
        }

        // getMessage()
    }
}
