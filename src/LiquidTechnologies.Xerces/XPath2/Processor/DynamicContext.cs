// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/DynamicContext.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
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
