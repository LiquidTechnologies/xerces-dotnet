/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     David Carver (STAR) - bug 277792 - add built in types to static context. 
 *     Jesper Steen Moller - bug 297707 - Missing the empty-sequence() type
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *     Mukul Gandhi - bug 325262 - providing ability to store an XPath2 sequence into an user-defined variable
 *     Mukul Gandhi - bug 343224 - allow user defined simpleType definitions to be available in in-scope schema types
 *     Mukul Gandhi - bug 361748 - ability of "instance of" checks to work on sequence types having types xs:untypedAtomic and xs:untyped                                  
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/DefaultStaticContext.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Functions;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>
    /// Default implementation of a static context as described by the XPath 2.0
    /// specification.
    /// </summary>
    public class DefaultStaticContext : StaticContext
    {
        private bool _xpath1_compatible;

        private string _default_namespace;

        private string _default_function_namespace;

        private XSModel _schema;

        private XSCtrLibrary builtinTypes;

        // key: String prefix, contents: String namespace
        private IDictionary _namespaces;

        private string _cntxt_item_type;

        private IDictionary _functions;

        // XXX collations
        private XSAnyURI _base_uri;

        private IDictionary _documents;

        private IDictionary _collections;

        public virtual string Get_cntxt_item_type()
        {
            return _cntxt_item_type;
        }

        public virtual void Set_cntxt_item_type(string cntxtItemType)
        {
            _cntxt_item_type = cntxtItemType;
        }

        public virtual IDictionary Get_collections()
        {
            return _collections;
        }

        public virtual void Set_collections(IDictionary collections)
        {
            _collections = collections;
        }

        public virtual string Get_default_collection_type()
        {
            return _default_collection_type;
        }

        public virtual void Set_default_collection_type(string defaultCollectionType)
        {
            _default_collection_type = defaultCollectionType;
        }

        private string _default_collection_type;

        // Variables are held like this:
        // A stack of maps of variables....
        // or in more human terms:
        // a stack of scopes each containing a symbol table
        // XXX vars contain AnyType... should they be ResultSequence ?
        private JavaStack _scopes;

        /// <summary>Constructor.</summary>
        /// <param name="schema">Schema information from document. May be null.</param>
        public DefaultStaticContext(XSModel schema)
        {
            _xpath1_compatible = false;

            _default_namespace = null;
            _default_function_namespace = FnFunctionLibrary.XPATH_FUNCTIONS_NS;
            _schema = schema;
            builtinTypes = new XSCtrLibrary();

            _functions = new JavaNullKeyHashtable(20); // allow null keys: null namespace
            _namespaces = new JavaNullKeyHashtable(20); // ditto

            _cntxt_item_type = null;

            _scopes = new JavaStack();
            New_scope();

            if (_schema != null)
                Init_schema(schema);

            _base_uri = new XSAnyURI();

            // XXX wildcard prefix
            Add_namespace("*", "*");
        }

        /// <summary>Constructor for schema-less documents.</summary>
        public DefaultStaticContext() : this(null)
        {
        }

        private void Init_schema(XSModel schema)
        {
        }

        /// <summary>return the base URI</summary>
        /// <returns>XSAnyURI</returns>
        public virtual XSAnyURI Base_uri()
        {
            return _base_uri;
        }

        /// <summary>is it xpath1 compatible?</summary>
        /// <returns>boolean</returns>
        public virtual bool Xpath1_compatible()
        {
            return _xpath1_compatible;
        }

        /// <summary>adds namespace</summary>
        /// <param name="prefix">namespace prefix</param>
        /// <param name="namespace">namespace URI</param>
        public virtual void Add_namespace(string prefix, string @namespace)
        {
            // XXX are these reserved ?
            // refer to formal semantics section 2.5.1
            if ((prefix != null) && (prefix.Equals("fs", StringComparison.Ordinal) || prefix.Equals("op", StringComparison.Ordinal) || prefix.Equals("dm", StringComparison.Ordinal)))
                return;
             if (prefix == null) {
               _default_namespace = @namespace;
               _namespaces[""] = @namespace;
             } else {
               _namespaces[prefix] = @namespace;
             }
        }

        /// <summary>Retrieves the default namespace, when one is not allocated</summary>
        /// <returns>string</returns>
        public virtual string Default_namespace()
        {
            return _default_namespace;
        }

        /// <summary>Retrieves the defaul function namespace</summary>
        /// <returns>string</returns>
        public virtual string Default_function_namespace()
        {
            return _default_function_namespace;
        }

        /// <summary>Adds a function to the library.</summary>
        /// <param name="fl">Function library to add.</param>
        public virtual void Add_function_library(FunctionLibrary fl)
        {
            fl.Set_static_context(this);
            _functions[fl.Namespace()] = fl;
        }

        /// <summary>Check for existance of function.</summary>
        /// <param name="name">function name.</param>
        /// <param name="arity">arity of function.</param>
        /// <returns>true if function exists. False otherwise.</returns>
        public virtual bool Function_exists(QName name, int arity)
        {
            string ns = name.Namespace();
            if (!_functions.Contains(ns))
                return false;

            FunctionLibrary fl = (FunctionLibrary) _functions[ns];

            return fl.Function_exists(name, arity);
        }

        protected internal virtual Function Function(QName name, int arity)
        {
            string ns = name.Namespace();
            if (!_functions.Contains(ns))
                return null;

            FunctionLibrary fl = (FunctionLibrary) _functions[ns];

            return fl.Function(name, arity);
        }

        /// <summary>
        /// Creates an atomic from a specific type name initialized with a default
        /// value.
        /// </summary>
        /// <param name="name">name of type to create</param>
        /// <returns>Atomic type of desired type.</returns>
        public virtual AnyAtomicType Make_atomic(QName name)
        {
            string ns = name.Namespace();

            if (!_functions.Contains(ns))
                return null;

            FunctionLibrary fl = (FunctionLibrary) _functions[ns];

            if (!(fl is ConstructorFL))
                return null;

            ConstructorFL cfl = (ConstructorFL) fl;

            return cfl.Atomic_type(name);
        }

        private bool Expand_qname(QName name, string def)
        {
            string prefix = name.Prefix();

            if (prefix == null) {
                name.Set_namespace(def);
                return true;
            }

            if (!Prefix_exists(prefix))
                return false;

            name.Set_namespace(Resolve_prefix(prefix));
            return true;
        }

        /// <summary>Expands the qname's prefix into a namespace.</summary>
        /// <param name="name">qname to expand.</param>
        /// <returns>true on success.</returns>
        public virtual bool Expand_qname(QName name)
        {
            return Expand_qname(name, null);
        }

        /// <summary>Expands a qname and uses the default function namespace if unprefixed.</summary>
        /// <param name="name">qname to expand.</param>
        /// <returns>true on success.</returns>
        public virtual bool Expand_function_qname(QName name)
        {
            return Expand_qname(name, Default_function_namespace());
        }

        /// <summary>
        /// Expands a qname and uses the default type/element namespace if
        /// unprefixed.
        /// </summary>
        /// <param name="name">qname to expand.</param>
        /// <returns>true on success.</returns>
        public virtual bool Expand_elem_type_qname(QName name)
        {
            return Expand_qname(name, Default_namespace());
        }

        /// <summary>
        /// Returns a top-level simple or complex type definition, from the XSModel instance.
        /// A null value is returned, if no such type definition exists.
        /// </summary>
        /// <param name="qname">type name.</param>
        /// <returns>the schema type definition.</returns>
        public virtual XSTypeDefinition GetInScopeTypeDefinition(QName qname)
        {
            return _schema.GetTypeDefinition(qname.Local(), qname.Namespace());
        }

        /// <summary>Checks whether the type is defined in the in scope schema definitions.</summary>
        /// <param name="qname">type name.</param>
        /// <returns>true if type is defined.</returns>
        public virtual bool Type_defined(QName qname)
        {

            if (_schema == null) {
                return builtinTypes.Atomic_type(qname) != null;
            }

            XSTypeDefinition td = _schema.GetTypeDefinition(qname.Local(), qname
                    .Namespace());
            if (td == null)
                return false;

            return true;
        }

        /// <summary>Checks whether the type is defined in the in scope schema definitions.</summary>
        /// <param name="ns">namespace of type.</param>
        /// <param name="type">name of type.</param>
        /// <returns>true if type is defined.</returns>
        public virtual bool Type_defined(string ns, string type)
        {
            return Type_defined(new QName(ns, type));
        }

        /// <summary>is element declared?</summary>
        /// <param name="elem">name of element.</param>
        /// <returns>true if element declared.</returns>
        public virtual bool Element_declared(QName elem)
        {
            if (_schema == null)
                return false;

            XSElementDeclaration ed = _schema.GetElementDeclaration(elem.Local(),
                    elem.Namespace());

            if (ed == null)
                return false;

            return true;
        }

        /// <summary>Obtains schema definition of the type of an element.</summary>
        /// <param name="elem">name of element who's type is desired.</param>
        /// <returns>schema definition of type</returns>
        public virtual XSTypeDefinition Element_type_definition(QName elem)
        {
            XSElementDeclaration ed = _schema.GetElementDeclaration(elem.Local(),
                    elem.Namespace());

            return ed.TypeDefinition;
        }

        /// <summary>Checks if an attribute is in the in-scope schema definitions.</summary>
        /// <param name="attr">name of attribute.</param>
        /// <returns>true if attribute is declared.</returns>
        public virtual bool Attribute_declared(QName attr)
        {
            if (_schema == null)
                return false;

            XSAttributeDeclaration ad = _schema.GetAttributeDeclaration(attr
                    .Local(), attr.Namespace());

            if (ad == null)
                return false;

            return true;
        }

        /// <summary>Retrieves type definition of the attribute in an element.</summary>
        /// <param name="elem">element name</param>
        /// <returns>schema definition of the type of the attribute</returns>
        public virtual XSTypeDefinition Attribute_type_definition(QName elem)
        {
            XSAttributeDeclaration ad = _schema.GetAttributeDeclaration(elem
                    .Local(), elem.Namespace());

            return ad.TypeDefinition;
        }

        /// <summary>does prefix exist?</summary>
        /// <param name="pref">prefix name.</param>
        /// <returns>true if it does.</returns>
        public virtual bool Prefix_exists(string pref)
        {
            return _namespaces.Contains(pref);
        }

        /// <summary>Resolves a prefix into a namespace URI.</summary>
        /// <param name="pref">prefix name</param>
        /// <returns>uri prefix is resolved to or null.</returns>
        public virtual string Resolve_prefix(string pref)
        {
            return (string) _namespaces[pref];
        }

        /// <summary>Checks if an XML node derives from a specified type.</summary>
        /// <param name="at">node actual type</param>
        /// <param name="et">name of expected type</param>
        /// <returns>true if a derivation exists</returns>
        public virtual bool Derives_from(NodeType at, QName et)
        {

            bool isDerivedFrom = false;

            ItemPSVI psvi = (ItemPSVI) at.Node_value();
            XSTypeDefinition td = psvi.TypeDefinition;
            if (td != null) {
                short method = 0;
                if (et.Namespace() == null) {
                    string pre = et.Prefix();
                    if (pre != null) {
                        if (Prefix_exists(pre)) {
                            et.Set_namespace(Resolve_prefix(pre));
                        } else
                            JavaAssert.Assert(false);
                    } else
                        et.Set_namespace(Default_namespace());
                }
                if (XMLConstants.W3C_XML_SCHEMA_NS_URI.Equals(et.Namespace(), StringComparison.Ordinal) && "anyType".Equals(et.Local(), StringComparison.Ordinal) ||
                    td.Name.Equals("anyType", StringComparison.Ordinal) && "anyType".Equals(et.Local(), StringComparison.Ordinal)) {
                    isDerivedFrom = true;
                }
                else if ((td.Name.Equals("anyType", StringComparison.Ordinal) && !"anyType".Equals(et.Local(), StringComparison.Ordinal)) ||
                        (!"anyType".Equals(et.Local(), StringComparison.Ordinal) && !Type_defined(et) && !Function_exists(et, 1))) {
                    isDerivedFrom = false;
                }
                else {
                    isDerivedFrom = td.DerivedFrom(et.Namespace(), et.Local(), method);
                }
            }
            else {
                // check the case for XDM types "untypedAtomic" and "untyped"
                if ((at is AttrType && "untypedAtomic".Equals(et.Local(), StringComparison.Ordinal)) ||
                    (at is ElementType && "untyped".Equals(et.Local(), StringComparison.Ordinal))) {
                    isDerivedFrom = true;
                }
            }

            return isDerivedFrom;
        }

        /// <summary>Checks if an XML node derives from a specified type definition.</summary>
        /// <param name="at">node actual type.</param>
        /// <param name="et">type definition of expected type.</param>
        /// <returns>true if a derivation exists.</returns>
        public virtual bool Derives_from(NodeType at, XSTypeDefinition et)
        {
            ItemPSVI psvi = (ItemPSVI) at.Node_value();
            XSTypeDefinition td = psvi.TypeDefinition;

            short method = 0;

            return td.DerivedFromType(et, method);
        }

        // variable stuff
        /// <summary>Creates a new scope level.</summary>
        public virtual void New_scope()
        {
            IDictionary vars = new Hashtable();

            _scopes.Push(vars);
        }

        /// <summary>Destroys a scope.</summary>
        public virtual void Destroy_scope()
        {
            _scopes.Pop();
        }

        private IDictionary Current_scope()
        {
            return (IDictionary) _scopes.Peek();
        }

        /// <summary>does variable exist in current scope ?</summary>
        /// <param name="var">variable name.</param>
        /// <returns>true if it does.</returns>
        public virtual bool Variable_exists(QName var)
        {
            IDictionary scope = Current_scope();

            return scope.Contains(var);
        }

        /// <summary>checks to see if variable is in scope</summary>
        /// <param name="var">variable name.</param>
        /// <returns>true if variable is in current or above scope.</returns>
        public virtual bool Variable_in_scope(QName var)
        {
            // order doesn't matter..
            for (Iterator i = _scopes.ToIterator(); i.HasNext();) {
                IDictionary scope = (IDictionary) i.Next();

                if (scope.Contains(var))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Adds a variable to current scope.
        ///
        /// used for static checking.... i.e. presence of variables
        /// </summary>
        /// <param name="var">variable name to add.</param>
        public virtual void Add_variable(QName var)
        {
            Set_variable(var, (AnyType) null);
        }

        // overwrites, or creates
        public virtual void Set_variable(QName var, AnyType val)
        {
            IDictionary scope = Current_scope();

            scope[var] = val;
        }

        /*
        * Set a XPath2 sequence into a variable.
        */
        public virtual void Set_variable(QName var, ResultSequence val)
        {
            IDictionary scope = Current_scope();

            scope[var] = val;
        }

        /// <summary>Deletes a variable from current scope.</summary>
        /// <param name="var">variable name to delete.</param>
        /// <returns>false if variable doesn't exist.</returns>
        public virtual bool Del_variable(QName var)
        {
            if (!Variable_exists(var))
                return false;

            IDictionary scope = Current_scope();
            if (scope.JavaRemove(var) == null)
                return false;
            return true;
        }

        // return null if "not found"
        protected internal virtual object Get_var(QName var)
        {
            // go through the stack in reverse order... reverse iterators
            // would be nice here...

            int pos = _scopes.Count;
            while (--pos >= 0) {
                IDictionary scope = (IDictionary) _scopes[pos];

                // gotcha
                if (scope.Contains(var)) {
                    return scope[var];
                }
            }

            return null;
        }

        // debug functions
        /// <summary>Debug function which will print current variable scopes and info.</summary>
        public virtual void Debug_print_vars()
        {
                    int level = 0;

                    for (Iterator i = _scopes.ToIterator(); i.HasNext();) {
                        IDictionary scope = (IDictionary) i.Next();

                        Console.Out.WriteLine("Scope level " + level);
            //          scope.entrySet().iterator();
                        for (Iterator j = scope.ToIterator(); j.HasNext();) {
                            QName varname = (QName) j.Next();

                            AnyType val = (AnyType) scope[varname];

                            string string_val = "null";

                            if (val != null)
                                string_val = val.String_value();

                            Console.Out.WriteLine("Varname: " + varname.String()
                                    + " expanded=" + varname.Expanded() + " Value: "
                                    + string_val);

                        }

                        level++;
                    }
        }

        /// <summary>Set the Base URI for the static context.</summary>
        public virtual void Set_base_uri(string baseuri)
        {
            _base_uri = new XSAnyURI(baseuri);
        }

        public virtual void Set_documents(IDictionary _documents)
        {
            this._documents = _documents;
        }

        public virtual IDictionary Get_documents()
        {
            return _documents;
        }
    }
}
