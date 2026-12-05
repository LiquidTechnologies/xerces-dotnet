/*******************************************************************************
 * Copyright (c) 2005, 2010 Jesper Steen Moeller, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Jesper Steen Moeller - bug 285152 - implement fn:normalize-unicocde
 *     Jesper Steen Moller  - bug 290337 - Revisit use of ICU
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnNormalizeUnicode.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    ///
    /// Function to normalize unicode.
    ///
    ///
    ///
    /// Usage: fn:normalize-unicode($arg as xs:string?) as xs:string
    /// or fn:normalize-unicode($arg as xs:string?, $normalization-form as xs:string) as xs:string
    ///
    ///
    ///
    /// This function returns the normalized value of the first argument in the normalization form specified by the second argument.
    ///
    /// </summary>
    public class FnNormalizeUnicode : Function
    {
        private static ICollection _expected_args = null;

        private static W3CNormalizer normalizer = null;

        /// <summary>Constructor for FnNormalizeUnicode</summary>
        public FnNormalizeUnicode() : base(new QName("normalize-unicode"), 1, 2)
        {
        }

        /// <summary>The common interface which normalizers must adhere to</summary>
        public interface W3CNormalizer
        {
            string Normalize(string argument, string normalizationForm);
        }

        /// <summary>W3C normalizer implemented via IBM's ICU</summary>
        internal class ICUNormalizer : W3CNormalizer
        {
            private IDictionary modeMap = new Hashtable();

            public ICUNormalizer()
            {
                InstanceInit();
            }

            // PORT: Java instance initializer, called by the constructor.
            private void InstanceInit()
            {
                // Can't handle "FULLY-NORMALIZED" yet

                modeMap["NFC"] = global::LiquidTechnologies.Xerces.Compat.Normalizer.NFC;
                modeMap["NFD"] = global::LiquidTechnologies.Xerces.Compat.Normalizer.NFD;
                modeMap["NFKC"] = global::LiquidTechnologies.Xerces.Compat.Normalizer.NFKC;
                modeMap["NFKD"] = global::LiquidTechnologies.Xerces.Compat.Normalizer.NFKD;
            }

            public virtual string Normalize(string argument, string normalizationForm)
            {
                global::LiquidTechnologies.Xerces.Compat.Normalizer.Mode mode = (global::LiquidTechnologies.Xerces.Compat.Normalizer.Mode)modeMap[normalizationForm];
                if (mode != null) {
                    return global::LiquidTechnologies.Xerces.Compat.Normalizer.Normalize(argument, mode);
                } else {
                    throw DynamicError.Unsupported_normalization_form(normalizationForm);
                }
            }
        }

        /*
        static class JDK6Normalizer implements W3CNormalizer {
        private Method normalizeMethod;
        private Map formMap = new HashMap();
        
        public JDK6Normalizer(Class normalizerCls, Class formCls) throws SecurityException, NoSuchMethodException {
        this.normalizeMethod = normalizerCls.getMethod("normalize", CharSequence.class, formCls);
        Enum[] formConstants = formCls.getEnumConstants();
        for (Enum form : formConstants) {
        formMap.put(form.name(), form);
        }
        // Can't handle "FULLY-NORMALIZED" yet
        }
        
        public String normalize(String argument, String normalizationForm)
        throws DynamicError {
        
        //if (normalizationForm.equals("FULLY-NORMALIZED")) {
        //   We can't handle this one yet
        // }
        Enum form = formMap.get(normalizationForm);
        if (form != null) {
        try {
        return (String)normalizeMethod.invoke(null, argument, form);
        } catch (RuntimeException e) {
        throw DynamicError.runtime_error("java.text.Normalizer.normalize(..., \"" + normalizationForm + "\")", e);
        } catch (IllegalAccessException e) {
        throw DynamicError.runtime_error("java.text.Normalizer.normalize(..., \"" + normalizationForm + "\")", e);
        } catch (InvocationTargetException e) {
        throw DynamicError.runtime_error("java.text.Normalizer.normalize(..., \"" + normalizationForm + "\")", e);
        }
        } else {
        throw DynamicError.unsupported_normalization_form(normalizationForm);
        }
        }
        }
        */
        internal class FailingNormalizer : W3CNormalizer
        {
            public virtual string Normalize(string argument, string normalizationForm)
            {
                throw DynamicError.Unsupported_normalization_form("Can't normalize to form " + normalizationForm + ": No ICU Library or Java 6 found. 'normalize-unicode' requires either 'com.ibm.icu.text.Normalizer' or 'java.text.Normalizer' on the classpath");
            }
        }

        /// <summary>Evaluate the arguments.</summary>
        /// <param name="args">are evaluated.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The evaluation of the space in the arguments being normalized.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Normalize_unicode(args, Dynamic_context());
        }

        /// <summary>Normalize unicode codepoints in the argument.</summary>
        /// <param name="args">are used to obtain the input string and optionally the normalization type from.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The result of normalizing the space in the arguments.</returns>
        public static ResultSequence Normalize_unicode(ICollection args, DynamicContext d_context)
        {
            JavaAssert.Assert(args.Count >= 1 && args.Count <= 2);

            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            Iterator cargsIterator = cargs.ToIterator();
            ResultSequence arg1 = (ResultSequence) cargsIterator.Next();


            string normalizationType = "NFC";
            if (cargsIterator.HasNext()) {
                ResultSequence arg2 = (ResultSequence)cargsIterator.Next();
                // Trim and convert to upper as per the spec
                if (arg2.Empty()) {
                    normalizationType = "";
                } else {
                    normalizationType = ((XSString) arg2.First()).Value().JavaTrim().ToUpperInvariant();
                }
            }

            string argument = "";
            if (! arg1.Empty()) argument = ((XSString) arg1.First()).Value();

            ResultSequence rs = ResultSequenceFactory.Create_new();
            string normalized = normalizationType.Equals("", StringComparison.Ordinal) ? argument : GetNormalizer().Normalize(argument, normalizationType);
            rs.Add(new XSString(normalized));

            return rs;
        }

        private static W3CNormalizer GetNormalizer()
        {
            if (normalizer == null) {
                object classLoader = null; // PORT: no class loader; the ICU shims are always present

                normalizer = CreateICUNormalizer(classLoader);
                /*
                if (normalizer == null) {
                    normalizer = createJDKNormalizer(classLoader);
                }
                */
                if (normalizer == null) {
                    normalizer = new FailingNormalizer();
                }
            }
            return normalizer;
        }

        /*
        private static W3CNormalizer createJDKNormalizer(ClassLoader classLoader) {
        // If that fails, we'll check for the Java 6 Normalizer class
        try {
        Class normalizerClass = classLoader.loadClass("java.text.Normalizer");
        Class formClass = classLoader.loadClass("java.text.Normalizer$Form");
        
        return new JDK6Normalizer(normalizerClass, formClass);
        } catch (ClassNotFoundException e) {
        } catch (SecurityException e) {
        } catch (NoSuchMethodException e) {
        }
        return null;
        }
        */
        private static W3CNormalizer CreateICUNormalizer(object classLoader)
        {
            // First attempt is to try the IBM ICU library
            try {
                if (classLoader == null) { // PORT: was classLoader.loadClass("com.ibm.icu.text.Normalizer") != null
                    return new ICUNormalizer();
                }
            } catch (TypeLoadException) {
            }
            return null;
        }

        /// <summary>Calculate the expected arguments.</summary>
        /// <returns>The expected arguments.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                _expected_args.Add(new SeqType(new XSString(), SeqType.OCC_QMARK));
                _expected_args.Add(new SeqType(new XSString(), SeqType.OCC_NONE));
            }

            return _expected_args;
        }
    }
}
