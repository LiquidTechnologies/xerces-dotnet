/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     David Carver (STAR) - bug 273763 - correct error codes.
 *                           bug 280106 - Correct XPDY0021 - XPST0003 
 *     Jesper Steen Moeller - bug 28149 - add more fn:error info
 *     Jesper Steen Moller  - bug 281159 - fix document loading and resolving URIs 
 *     Jesper Steen Moller  - Bug 286062 - Add FOAR0002  
 *     Jesper Steen Moller  - bug 280555 - Add pluggable collation support
 *     Jesper Steen Moller  - bug 262765 - Add FORG0006
 *     Jesper Steen Moller  - bug 290337 - Revisit use of ICU
 *     Mukul Gandhi 		- bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *     Mukul Gandhi			- bug 393904 - improvements to computing typed value of element nodes
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/DynamicError.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Internal;

namespace LiquidTechnologies.XPath2.Processor
{
    /// <summary>Dynamic Error like division by 0 or type errors.</summary>
    public class DynamicError : XPathException
    {
        // errorcode specified in http://www.w3.org/2004/10/xqt-errors i fink
        private string _code;

        // XXX dirty... should fix the error stuff
        // have a type error encapsulated in a dynamic error
        private TypeError _te;

        /// <summary>Constructor for Dynamic Error.</summary>
        /// <param name="code">is the code that is set.</param>
        /// <param name="err">is the reason for the error.</param>
        public DynamicError(string code, string err) : base(err)
        {

            _code = code;
            _te = null;
        }

        /// <summary>Constructor for Dynamic Error.</summary>
        /// <param name="te">is the error type.</param>
        public DynamicError(TypeError te) : base(te.Reason())
        {

            _te = te;
            _code = te.Code();
        }

        /// <summary>Returns the string of the code.</summary>
        /// <returns>the code.</returns>
        public virtual string Code()
        {
            if (_te != null)
                return _te.Code();
            return _code;
        }

        /// <summary>Returns the dynamic error.</summary>
        /// <param name="err">is the error</param>
        /// <returns>the DynamicError.</returns>
        public static DynamicError Cant_cast(string err)
        {
            string error = "Can't cast to required type.";

            if (err != null)
                error += " " + err;

            return new DynamicError("FORG0001", error);
        }

        /// <summary>Returns the dynamic error.</summary>
        /// <exception cref="DynamicError">a Dynamic Error</exception>
        /// <returns>the DynamicError.</returns>
        public static DynamicError Throw_type_error()
        {
            throw Argument_type_error((Type)null);
        }

        /// <summary>Returns the dynamic error.</summary>
        /// <param name="type">Type found</param>
        /// <returns>the DynamicError.</returns>
        public static DynamicError Argument_type_error(Type type)
        {
            return new DynamicError("FORG0006", type != null ?
                    "Invalid argument type :" + type.Name : "Invalid argument type");
        }

        public static DynamicError Argument_type_error(string typeName)
        {
            return Make_error("FORG0006", "Invalid argument type : " +typeName, null);
        }

        public static DynamicError InvalidType()
        {
            throw new DynamicError(TypeError.Invalid_type(null));
        }

        public static DynamicError InputToLargeForDecimal()
        {
            throw new DynamicError("FOCA0001", "Input value too large for decimal");
        }

        /// <summary>Returns the dynamic error.</summary>
        /// <param name="desc">is the description of the error</param>
        /// <returns>the DynamicError.</returns>
        public static DynamicError User_error(string ns, string code, string desc)
        {
            string error = "Error reported by fn:error.";

            if (desc != null)
                error = desc + " (reported by fn:error)";

            // XXX: Need to pass the namespace also...
            return new DynamicError(code, error);
        }

        /// <summary>Returns the dynamic error.</summary>
        /// <param name="err">is the description of the error</param>
        /// <returns>the DynamicError.</returns>
        public static DynamicError User_error(string err)
        {
            string error = "Error reported by fn:error.";

            if (err != null)
                error = err + " (reported by fn:error)";

            // XXX: Need to pass the namespace also...
            return new DynamicError("FOER0000", error);
        }

        /// <summary>Returns the Dynamic Error for invalid flags in regular expressions</summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public static DynamicError Regex_flags_error(string err)
        {
            string error = "Invalid regular expression flag parameter.";

            if (err != null)
                error += " " + err;

            return new DynamicError("FORX0001", error);
        }

        /// <summary>Returns the dynamic error.</summary>
        /// <param name="err">is the error</param>
        /// <returns>the DynamicError.</returns>
        public static DynamicError Regex_error(string err)
        {
            string error = "Invalid regular expression.";

            if (err != null)
                error += " " + err;

            return new DynamicError("FORX0002", error);
        }

        /// <summary>Returns the dynamic error.</summary>
        /// <param name="err">is the error</param>
        /// <returns>the DynamicError.</returns>
        public static DynamicError Regex_match_zero_length(string err)
        {
            string error = "The regular expression must not match zero-length string.";

            if (err != null)
                error += " " + err;

            return new DynamicError("FORX0003", error);
        }

        /// <summary>Returns the dynamic error for an unsupported Unicode codepoint</summary>
        /// <param name="err">is the error</param>
        /// <returns>the DynamicError.</returns>
        public static DynamicError Unsupported_codepoint(string err)
        {
            string error = "Unsupported codepoint";

            if (err != null)
                error += " " + err;

            return new DynamicError("FOCH0001", error);
        }

        /// <summary>Returns the dynamic error for an unsupported normalization form</summary>
        /// <param name="collationName">is the error</param>
        /// <returns>the DynamicError.</returns>
        public static DynamicError Unsupported_collation(string collationName)
        {
            string error = "Unsupported collation URI. ";

            if (collationName != null)
                error += " " + collationName;

            return new DynamicError("FOCH0002", error);
        }

        /// <summary>Returns the dynamic error for an unsupported normalization form</summary>
        /// <param name="err">is the error</param>
        /// <returns>the DynamicError.</returns>
        public static DynamicError Unsupported_normalization_form(string err)
        {
            string error = "Unsupported normalization form: ";

            if (err != null)
                error += " " + err;

            return new DynamicError("FOCH0003", error);
        }

        /// <summary>Returns the dynamic error for an unsupported normalization form</summary>
        /// <param name="err">is the error</param>
        /// <returns>the DynamicError.</returns>
        public static DynamicError Runtime_error(string msg, Exception err)
        {
            string error = "Error at runtime: " + msg + ": " + err.Message;

            return new DynamicError("FOER0000", error);
        }

        private static DynamicError Make_error(string code, string err, string msg)
        {
            string error = err;

            if (msg != null)
                error += msg;

            return new DynamicError(code, error);
        }

        /// <summary>Returns the error message when reads an Invalid lexical value</summary>
        /// <param name="msg">is the message</param>
        /// <returns>the make_error</returns>
        public static DynamicError Lexical_error(string msg)
        {
            return Make_error("FOCA0002", "Invalid lexical value.", msg);
        }

        /// <summary>Returns the error message when reads an Items not comparable</summary>
        /// <param name="msg">is the message</param>
        /// <returns>the make_error</returns>
        public static DynamicError Not_cmp(string msg)
        {
            // using the error code "not currently used" from the XPath 2.0 spec. revisit
            return Make_error("XPDY0021", "Items not comparable", msg);
        }

        /// <summary>Returns the error message when, during atomization a node doesn't have a typed value</summary>
        /// <param name="msg">is the message</param>
        /// <returns>the make_error</returns>
        public static DynamicError No_typedvalue_for_node(string msg)
        {
            return Make_error("FOTY0012", "the node has no typed value", msg);
        }

        /// <summary>Returns the error message</summary>
        /// <param name="msg">is the message</param>
        /// <returns>the make_error</returns>
        public static DynamicError More_one_item(string msg)
        {
            return Make_error(
                    "FORG0003",
                    "fn:zero-or-one called with a sequence containing more than one item",
                    msg);
        }

        /// <summary>Returns the error message</summary>
        /// <param name="msg">is the message</param>
        /// <returns>the make_error</returns>
        public static DynamicError Empty_seq(string msg)
        {
            return Make_error("FORG0004",
                    "fn:one-or-more called with a sequence containing no items",
                    msg);
        }

        /// <summary>Returns the error message</summary>
        /// <param name="msg">is the message</param>
        /// <returns>the make_error</returns>
        public static DynamicError Not_one(string msg)
        {
            return Make_error(
                    "FORG0005",
                    "fn:exactly-one called with a sequence containing zero or more than one item",
                    msg);
        }

        /// <summary>Returns the error message when reads Invalid argument to fn:collection</summary>
        /// <param name="msg">is the message</param>
        /// <returns>the make_error</returns>
        public static DynamicError InvalidCollectionArgument()
        {
            return Make_error("FODC0004", "Invalid argument to fn:doc", null);
        }

        /// <summary>Returns the error message when reads Invalid argument to fn:doc</summary>
        /// <param name="msg">is the message</param>
        /// <returns>the make_error</returns>
        public static DynamicError Invalid_doc(string msg)
        {
            return Make_error("FODC0005", "Invalid argument to fn:doc", msg);
        }

        /// <summary>Returns the error message when fn:doc cannot load its document</summary>
        /// <param name="msg">is the message</param>
        /// <returns>the make_error</returns>
        public static DynamicError Doc_not_found(string msg)
        {
            return Make_error("FODC0002", "Document argument fn:doc not found", msg);
        }

        /// <summary>Returns the error message when reads a Division by zero</summary>
        /// <param name="msg">is the message</param>
        /// <returns>the make_error</returns>
        public static DynamicError Div_zero(string msg)
        {
            return Make_error("FOAR0001", "Division by zero", msg);
        }

        /// <summary>Numeric operation overflow/underflow</summary>
        /// <param name="msg">is the message</param>
        /// <returns>the make_error</returns>
        public static DynamicError Numeric_overflow(string msg)
        {
            return Make_error("FOAR0002", "Numeric overflow/underflow", msg);
        }

        public static DynamicError ContextUndefined()
        {
            return Make_error("XPDY0002", "Context is undefined.", "");
        }

        /// <summary>Data is invalid for casting or the data type constructor.</summary>
        /// <param name="msg"></param>
        /// <returns>FORG0001</returns>
        public static DynamicError InvalidForCastConstructor()
        {
            return Make_error(
                    "FORG0001",
                    "data type invalid for cast or constructor",
                    null);
        }

        /// <summary>No namespace found for prefix.</summary>
        /// <returns></returns>
        public static DynamicError InvalidPrefix()
        {
            return Make_error("FONS0004", "No namespace found for prefix.", null);
        }

        /// <summary>No context document</summary>
        /// <returns></returns>
        public static DynamicError NoContextDoc()
        {
            return Make_error("FODC0001", "No context document.", null);
        }

        /// <summary>No base-uri defined.</summary>
        /// <returns></returns>
        public static DynamicError NoBaseURI()
        {
            return Make_error("FONS0005", "Base-uri not defined in the static context.", null);
        }

        /// <summary>Error resolving relative uri against base-uri.</summary>
        /// <returns></returns>
        public static DynamicError ErrorResolvingURI()
        {
            return Make_error("FORG0002", "Invalid argument to fn:resolve-uri().", null);
        }

        /// <summary>Invalid Timezone value.</summary>
        /// <returns></returns>
        public static DynamicError InvalidTimezone()
        {
            return Make_error("FODT0003", "Invalid timezone value.", null);
        }

        /// <summary>Overflow/underflow in duration operation.</summary>
        /// <returns></returns>
        public static DynamicError OverflowUnderflow()
        {
            return Make_error("FODT0002", "Overflow/underflow in duration operation.", null);
        }

        /// <summary>Overflow/underflow in duration operation.</summary>
        /// <returns></returns>
        public static DynamicError Nan()
        {
            return Make_error("FOCA0005", "NaN supplied as float/double value.", null);
        }

        /// <summary>Invalid lexical value</summary>
        public static DynamicError InvalidLexicalValue()
        {
            return Make_error("FOCA0002", "Invalid lexical value.", null);
        }

        /// <summary>Overflow/underflow in date/time operation</summary>
        public static DynamicError OverflowDateTime()
        {
            return Make_error("FODT0001", "Overflow/underflow in date/time operation", null);
        }

        /// <summary>The two arguments to fn:dateTime have inconsistent timezones</summary>
        public static DynamicError InconsistentTimeZone()
        {
            return Make_error("FORG0008", "The two arguments to fn:dateTime have inconsistent timezones", null);
        }
    }
}
