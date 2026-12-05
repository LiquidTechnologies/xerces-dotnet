/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     David Carver (STAR) - bug 262765 - add ability to set the base uri 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/StaticContext.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Processor
{
    /// <summary>interface to static context</summary>
    public interface StaticContext
    {
        /// <summary>is it xpath 1.0 compatible.</summary>
        /// <returns>boolean</returns>
        bool Xpath1_compatible();

        /// <summary>namespaces does the prefix exist</summary>
        /// <param name="prefix">is the prefix</param>
        /// <returns>boolean</returns>
        bool Prefix_exists(string prefix);

        /// <param name="prefix">is the prefix</param>
        /// <returns>string</returns>
        string Resolve_prefix(string prefix);

        /// <summary>the default namespace</summary>
        /// <returns>string</returns>
        string Default_namespace();

        /// <summary>the default function namespace</summary>
        /// <returns>string</returns>
        string Default_function_namespace();

        // in scope schema definitions
        /// <param name="attr">is the qname variable</param>
        /// <returns>attributes's type definition</returns>
        XSTypeDefinition Attribute_type_definition(QName attr);

        /// <param name="elem">is the elem of the qname</param>
        /// <returns>element's type definition</returns>
        XSTypeDefinition Element_type_definition(QName elem);

        /// <summary>is the attribute declared?</summary>
        /// <param name="attr">is the attribute of the qname</param>
        /// <returns>boolean</returns>
        bool Attribute_declared(QName attr);

        /// <summary>is the element declared?</summary>
        /// <param name="elem">is the elem of the qname</param>
        /// <returns>boolean</returns>
        bool Element_declared(QName elem);

        // in scope variables
        
        // context item type
        
        
        // function signatures
        /// <summary>is the element declared?</summary>
        /// <param name="name">is the qname name</param>
        /// <param name="arity">integer of qname</param>
        /// <returns>boolean</returns>
        bool Function_exists(QName name, int arity);

        // collations
        
        
        // base uri
        /// <summary>base uri</summary>
        /// <returns>uri</returns>
        XSAnyURI Base_uri();

        // statically known documents
        
        // collections
        
        // other stuff
        /// <summary>new scope</summary>
        void New_scope();

        /// <summary>destroy scope</summary>
        void Destroy_scope();

        /// <summary>add variable</summary>
        /// <param name="name">is the qname</param>
        void Add_variable(QName name);

        /// <summary>delete the variable</summary>
        /// <param name="name">is the qname</param>
        /// <returns>boolean if deleted variable</returns>
        bool Del_variable(QName name);

        /// <param name="name">is the qname</param>
        /// <returns>boolean if variable exists</returns>
        bool Variable_exists(QName name);

        // in current scope only
        /// <param name="var">is the variable of qname</param>
        bool Variable_in_scope(QName var);

        /// <param name="name">is qname</param>
        /// <returns>boolean</returns>
        bool Type_defined(QName name);

        /// <param name="at">the node type</param>
        /// <param name="et">is the qname</param>
        /// <returns>boolean</returns>
        bool Derives_from(NodeType at, QName et);

        /// <param name="at">the node type</param>
        /// <param name="et">is the XSTypeDefinition of the node</param>
        /// <returns>boolean</returns>
        bool Derives_from(NodeType at, XSTypeDefinition et);

        /// <summary>add namespace</summary>
        /// <param name="prefix">the prefix of the namespace</param>
        /// <param name="ns">is the XSTypeDefinition of the node</param>
        void Add_namespace(string prefix, string ns);

        /// <summary>expand function</summary>
        /// <param name="name">is the qname</param>
        /// <returns>boolean if function can be expanded</returns>
        bool Expand_function_qname(QName name);

        /// <summary>expand element type qname</summary>
        /// <param name="name">is the qname</param>
        /// <returns>boolean if function can be expanded</returns>
        bool Expand_elem_type_qname(QName name);

        /// <summary>expand qname</summary>
        /// <param name="name">is the qname</param>
        /// <returns>boolean if function can be expanded</returns>
        bool Expand_qname(QName name);

        /// <summary>add function to library</summary>
        /// <param name="fl">is the function library</param>
        void Add_function_library(FunctionLibrary fl);

        /// <param name="name">is the qname</param>
        /// <returns>any atomic type</returns>
        AnyAtomicType Make_atomic(QName name);

        /// <summary>Sets the base uri for the context.</summary>
        /// <param name="baseuri"></param>
        void Set_base_uri(string baseuri);

        IDictionary Get_collections();

        void Set_collections(IDictionary collections);
    }
}
