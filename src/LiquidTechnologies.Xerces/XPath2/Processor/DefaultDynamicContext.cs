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
 *     David Carver - bug 282223 - implementation of xs:duration data type.
 *                  - bug 262765 - fix handling of range expression op:to and empty sequence 
 *     Jesper Moller- bug 281159 - fix document loading and resolving URIs 
 *     Jesper Moller- bug 286452 - always return the stable date/time from dynamic context
 *     Jesper Moller- bug 275610 - Avoid big time and memory overhead for externals
 *     Jesper Moller- bug 280555 - Add pluggable collation support
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *     Mukul Gandhi - bug 325262 - providing ability to store an XPath2 sequence into an user-defined variable.
 *     Mukul Gandhi - bug 362446 - providing API to have non document node as root node of an XDM tree
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/DefaultDynamicContext.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.IO;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;
using static LiquidTechnologies.XPath2.Processor.DynamicContextConstants;

namespace LiquidTechnologies.XPath2.Processor
{
    /// <summary>
    /// The default implementation of a Dynamic Context.
    ///
    /// Initializes and provides functionality of a dynamic context according to the
    /// XPath 2.0 specification.
    /// </summary>
    public class DefaultDynamicContext : DefaultStaticContext, DynamicContext
    {
        private Focus _focus;

        private XSDuration _tz;

        private IDictionary _loaded_documents;

        private JavaGregorianCalendar _current_date_time;

        private string _default_collation_name = CODEPOINT_COLLATION;

        private CollationProvider _collation_provider;

        private Node _rootNode;

        /// <summary>Constructor.</summary>
        /// <param name="schema">Schema information of document. May be null</param>
        /// <param name="doc">Document [root] node of XML source.</param>
        public DefaultDynamicContext(XSModel schema, Document doc) : base(schema)
        {


            _focus = null;
            _tz = new XSDayTimeDuration(0, 5, 0, 0, true);
            _loaded_documents = new Hashtable();
        }

        /// <summary>Reads the day from a TimeDuration type</summary>
        /// <returns>an xs:integer _tz</returns>
        public virtual XSDuration Tz()
        {
            return _tz;
        }

        /// <summary>Gets the Current stable date time from the dynamic context.</summary>
        /// <seealso cref="LiquidTechnologies.XPath2.Processor.DynamicContext.Get_current_time"/>
        public virtual JavaGregorianCalendar Current_date_time()
        {
            if (_current_date_time == null) {
                _current_date_time = new JavaGregorianCalendar(JavaTimeZone.GetTimeZone("GMT"));
            }
            return _current_date_time;
        }

        /// <summary>Changes the current focus.</summary>
        /// <param name="f">focus to set</param>
        public virtual void Set_focus(Focus f)
        {
            _focus = f;
        }

        /// <summary>Get root node of an XDM tree</summary>
        /// <returns>the root node of XDM tree</returns>
        public virtual Node RootNode
        {
            get
            {
                return _rootNode;
            }
            // <summary>Set root node of an XDM tree</summary>
            // <param name="rootNode"></param>
            set
            {
                _rootNode = value;
            }
        }

        /// <summary>Return the focus</summary>
        /// <returns>_focus</returns>
        public virtual Focus Focus()
        {
            return _focus;
        }

        /// <summary>Retrieve context item that is in focus</summary>
        /// <returns>an AnyType result from _focus.context_item()</returns>
        public virtual AnyType Context_item()
        {
            return _focus.Context_item();
        }

        /// <summary>Retrieve the position of the focus</summary>
        /// <returns>an integer result from _focus.position()</returns>
        public virtual int Context_position()
        {
            return _focus.Position();
        }

        /// <summary>Retrieve the position of the last focus</summary>
        /// <returns>an integer result from _focus.last()</returns>
        public virtual int Last()
        {
            return _focus.Last();
        }

        /// <summary>Retrieve the variable name</summary>
        /// <returns>an AnyType result from get_var(name) or return NULL</returns>
        public virtual object Get_variable(QName name)
        {
            // XXX: built-in variables
            if ("fs".Equals(name.Prefix(), StringComparison.Ordinal)) {
                if (name.Local().Equals("dot", StringComparison.Ordinal))
                    return Context_item();

                return null;
            }
            return Get_var(name);
        }

        /// <returns>a ResultSequence from funct.evaluate(args)</returns>
        public virtual ResultSequence Evaluate_function(QName name, ICollection args)
        {
            Function funct = Function(name, args.Count);

            JavaAssert.Assert(funct != null);

            return funct.Evaluate(args);
        }

        /// <summary>Adds function definitions.</summary>
        /// <param name="fl">Function library to add.</param>
        public override void Add_function_library(FunctionLibrary fl)
        {
            base.Add_function_library(fl);
            fl.Set_dynamic_context(this);
        }

        /// <summary>get document</summary>
        /// <returns>a ResultSequence from ResultSequenceFactory.create_new()</returns>
        public virtual ResultSequence Get_doc(JavaUri resolved)
        {
            Document doc = null;
            if (_loaded_documents.Contains(resolved)) {
                 //tried before
                doc = (Document)_loaded_documents[resolved];
            } else {
                doc = Retrieve_doc(resolved);
                _loaded_documents[resolved] = doc;
            }

            if (doc == null)
                return null;

            return ResultSequenceFactory.Create_new(new DocType(doc));
        }

        public virtual JavaUri Resolve_uri(string uri)
        {
            try {
                JavaUri realURI = JavaUri.Create(uri);
                if (realURI.IsAbsolute()) {
                    return realURI;
                } else {
                    JavaUri baseURI = JavaUri.Create(Base_uri().String_value());
                    return baseURI.Resolve(uri);
                }
            } catch (ArgumentException) {
                return null;
            }
        }

        // XXX make it nice, and move it out as a utility function
        private Document Retrieve_doc(JavaUri uri)
        {
            try {
                DOMLoader loader = new XercesLoader();
                loader.Set_validating(false);

                Document doc = loader.Load(JavaUrl.NewUrl(uri.ToString()).OpenStream());
                doc.DocumentURI = uri.ToString();
                return doc;
            } catch (DOMLoaderException) {
                return null;
            } catch (FileNotFoundException) {
                return null;
            } catch (MalformedURLException) {
                return null;
            } catch (IOException) {
                return null;
            }
        }

        /// <summary>Sets the value of a variable.</summary>
        /// <param name="var">Variable name.</param>
        /// <param name="val">Variable value.</param>
        // PORT: Java widens the overridden member to public; C# keeps the base access.
        public override void Set_variable(QName var, AnyType val)
        {
            base.Set_variable(var, val);
        }

        /*
        * Set a XPath2 sequence into a variable.
        */
        // PORT: Java widens the overridden member to public; C# keeps the base access.
        public override void Set_variable(QName var, ResultSequence val)
        {
            base.Set_variable(var, val);
        }

        public virtual void Set_default_collation(string _default_collation)
        {
            this._default_collation_name = _default_collation;
        }

        public virtual string Default_collation_name()
        {
            return _default_collation_name;
        }

        // We are explicitly NOT using generics here, in anticipation of JDK1.4 compatibility
        private static Comparator CODEPOINT_COMPARATOR = new CodepointComparator();

        public virtual Comparator Get_collation(string uri)
        {
            if (CODEPOINT_COLLATION.Equals(uri, StringComparison.Ordinal)) return CODEPOINT_COMPARATOR;

            return _collation_provider != null ? _collation_provider.Get_collation(uri) : null;
        }

        /// <param name="provider"></param>
        public virtual void Set_collation_provider(CollationProvider provider)
        {
            this._collation_provider = provider;
        }

        /// <summary>Use focus().position() to retrieve the value.</summary>
        [Obsolete("This will be removed in a future version use focus().position().")]
        public virtual int Node_position(Node node)
        {
            // unused parameter!
            return _focus.Position();
        }

        // PORT: Java anonymous Comparator CODEPOINT_COMPARATOR (String.compareTo: UTF-16 code units).
        private sealed class CodepointComparator : Comparator
        {
            public int Compare(object o1, object o2)
            {
                return ((string)o1).CompareToOrdinal((string)o2);
            }
        }
    }
}
