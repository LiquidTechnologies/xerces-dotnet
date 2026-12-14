/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - bug 273760 - wrong namespace for functions and data types
 *     David Carver - bug 282223 - implementation of xs:duration data types. 
 *     Jesper Moller- bug 281159 - fix document loading and resolving URIs 
 *     Jesper Moller- bug 286452 - always return the stable date/time from dynamic context
 *     Jesper Moller- bug 275610 - Avoid big time and memory overhead for externals
 *     Jesper Moller- bug 280555 - Add pluggable collation support
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *     Mukul Gandhi - bug 325262 - providing ability to store an XPath2 sequence into an user-defined variable.
 *     Mukul Gandhi - bug 362446 - providing API to have non document node as root node of an XDM tree
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/DynamicContext.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor
{
    /// <summary>Interface for dynamic context.</summary>
    public interface DynamicContext : StaticContext
    {
        /// <summary>Get context item.</summary>
        /// <returns>the context item.</returns>
        AnyType Context_item();

        /// <summary>Get context node position.</summary>
        /// <returns>position of context node.</returns>
        int Context_position();

        /// <summary>Get position of last item.</summary>
        /// <returns>last item position.</returns>
        int Last();

        /// <summary>Get variable.</summary>
        /// <param name="name">is the name of the variable.</param>
        /// <returns>variable.</returns>
        object Get_variable(QName name);

        /// <summary>Set variable.</summary>
        /// <param name="var">is name of the variable.</param>
        /// <param name="val">is the value to be set for the variable.</param>
        void Set_variable(QName var, AnyType val);

        /*
        * Sets a XPath2 sequence into a variable.
        */
        void Set_variable(QName var, ResultSequence val);

        /// <summary>Evaluate the function of the arguments.</summary>
        /// <param name="name">is the name.</param>
        /// <param name="args">are the arguments.</param>
        /// <exception cref="DynamicError">dynamic error.</exception>
        /// <returns>result of the function evaluation.</returns>
        ResultSequence Evaluate_function(QName name, ICollection args);

        /// <summary>Reads the day from a TimeDuration type</summary>
        /// <returns>current date time and implicit timezone.</returns>
        XSDuration Tz();

        // available doc
        /// <summary>Get document.</summary>
        /// <param name="uri">is the URI of the document.</param>
        /// <returns>document.</returns>
        ResultSequence Get_doc(JavaUri uri);

        /// <summary>Resolve an URI</summary>
        /// <param name="uri">is the possibly relative URI to resolve</param>
        /// <returns>the absolutized, resolved URI.</returns>
        JavaUri Resolve_uri(string uri);

        // available collections
        
        // default collection
        /// <summary>Returns the current date time using the GregorianCalendar.</summary>
        /// <returns>The current date and time, which will always be same for the dynamic context.</returns>
        JavaGregorianCalendar Current_date_time();

        // Other functions
        /// <summary>Set focus.</summary>
        /// <param name="focus">is focus to be set.</param>
        void Set_focus(Focus focus);

        /// <summary>Return focus.</summary>
        /// <returns>Focus</returns>
        Focus Focus();

        /// <summary>Return a useful collator for the specified URI</summary>
        /// <param name="uri"></param>
        /// <returns>A Jaa collator, or null, if no such Collator exists</returns>
        Comparator Get_collation(string uri);

        /// <summary>Returns the current default collator</summary>
        /// <returns>The default name to use as the collator</returns>
        string Default_collation_name();

        // deprecated
        [Obsolete("Deprecated.")]
        int Node_position(Node node);

        /// <summary>Get root node of an XDM tree</summary>
        /// <returns>the root node of XDM tree</returns>
        Node RootNode { get; set; }
    }

    /// <summary>Constants of <see cref="DynamicContext"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class DynamicContextConstants
    {
        /// <summary>The default collation which is guaranteed to always be implemented</summary>
        public static readonly string CODEPOINT_COLLATION = "http://www.w3.org/2005/xpath-functions/collation/codepoint";
    }
}
