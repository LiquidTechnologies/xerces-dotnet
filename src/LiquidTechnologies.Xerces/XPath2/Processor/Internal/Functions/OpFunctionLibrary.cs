/*******************************************************************************
 * Copyright (c) 2005, 2009 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/OpFunctionLibrary.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Maintains a library of built-in operators as functions.
    ///
    /// This is necessary if normalization is being used.
    /// </summary>
    public class OpFunctionLibrary : FunctionLibrary
    {
        // XXX should be internal
        public static readonly string XPATH_OP_NS = "http://www.w3.org/TR/2003/WD-xquery-semantics-20030502/";

        /// <summary>Constructor for OpFunctionLibrary.</summary>
        public OpFunctionLibrary() : base(XPATH_OP_NS)
        {


            // operators according to formal semantics
            Add_function(new FsDiv());
            Add_function(new FsEq());
            Add_function(new FsGe());
            Add_function(new FsGt());
            Add_function(new FsIDiv());
            Add_function(new FsLe());
            Add_function(new FsLt());
            Add_function(new FsMinus());
            Add_function(new FsMod());
            Add_function(new FsNe());
            Add_function(new FsPlus());
            Add_function(new FsTimes());

            // utility functions in formal semantics
            Add_function(new FsConvertOperand());

            // operators according to functions & operators
            Add_function(new OpExcept());
            Add_function(new OpIntersect());
            Add_function(new OpTo());
            Add_function(new OpUnion());
        }
    }
}
