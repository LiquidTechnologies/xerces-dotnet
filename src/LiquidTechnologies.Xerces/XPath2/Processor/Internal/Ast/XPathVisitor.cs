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
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/XPathVisitor.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Ast;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Visitor class for XPath expressions.</summary>
    public interface XPathVisitor
    {
        /// <summary>Visit XPath.</summary>
        object Visit(XPath xp);

        /// <summary>Visit ForExpr.</summary>
        object Visit(ForExpr fex);

        /// <summary>Visit QuantifiedExpr.</summary>
        object Visit(QuantifiedExpr qex);

        /// <summary>Visit IfExpr.</summary>
        object Visit(IfExpr ifex);

        /// <summary>Visit OrExpr.</summary>
        object Visit(OrExpr orex);

        /// <summary>Visit AndExpr.</summary>
        object Visit(AndExpr andex);

        /// <summary>Visit CmpExpr.</summary>
        object Visit(CmpExpr cmpex);

        /// <summary>Visit RangeExpr.</summary>
        object Visit(RangeExpr rex);

        /// <summary>Visit AddExpr.</summary>
        object Visit(AddExpr addex);

        /// <summary>Visit SubExpr.</summary>
        object Visit(SubExpr subex);

        /// <summary>Visit MulExpr.</summary>
        object Visit(MulExpr mulex);

        /// <summary>Visit DivExpr.</summary>
        object Visit(DivExpr mulex);

        /// <summary>Visit IDivExpr.</summary>
        object Visit(IDivExpr mulex);

        /// <summary>Visit ModExpr.</summary>
        object Visit(ModExpr mulex);

        /// <summary>Visit UnionExpr.</summary>
        object Visit(UnionExpr unex);

        /// <summary>Visit PipeExpr.</summary>
        object Visit(PipeExpr pipex);

        /// <summary>Visit IntersectExpr.</summary>
        object Visit(IntersectExpr iexpr);

        /// <summary>Visit ExceptExpr.</summary>
        object Visit(ExceptExpr eexpr);

        /// <summary>Visit InstOfExpr.</summary>
        object Visit(InstOfExpr ioexp);

        /// <summary>Visit TreatAsExpr.</summary>
        object Visit(TreatAsExpr taexp);

        /// <summary>Visit CastableExpr.</summary>
        object Visit(CastableExpr cexp);

        /// <summary>Visit CastExpr.</summary>
        object Visit(CastExpr cexp);

        /// <summary>Visit MinusExpr.</summary>
        object Visit(MinusExpr e);

        /// <summary>Visit PlusExpr.</summary>
        object Visit(PlusExpr e);

        /// <summary>Visit XPathExpr.</summary>
        object Visit(XPathExpr e);

        /// <summary>Visit ForwardStep.</summary>
        object Visit(ForwardStep e);

        /// <summary>Visit ReverseStep.</summary>
        object Visit(ReverseStep e);

        /// <summary>Visit NameTest.</summary>
        object Visit(NameTest e);

        /// <summary>Visit VarRef.</summary>
        object Visit(VarRef e);

        /// <summary>Visit StringLiteral.</summary>
        object Visit(StringLiteral e);

        /// <summary>Visit IntegerLiteral.</summary>
        object Visit(IntegerLiteral e);

        /// <summary>Visit DoubleLiteral.</summary>
        object Visit(DoubleLiteral e);

        /// <summary>Visit DecimalLiteral.</summary>
        object Visit(DecimalLiteral e);

        /// <summary>Visit ParExpr.</summary>
        object Visit(ParExpr e);

        /// <summary>Visit CntxItemExpr.</summary>
        object Visit(CntxItemExpr e);

        /// <summary>Visit FunctionCall.</summary>
        object Visit(FunctionCall e);

        /// <summary>Visit SingleType.</summary>
        object Visit(SingleType e);

        /// <summary>Visit SequenceType.</summary>
        object Visit(SequenceType e);

        /// <summary>Visit ItemType.</summary>
        object Visit(ItemType e);

        /// <summary>Visit AnyKindTest.</summary>
        object Visit(AnyKindTest e);

        /// <summary>Visit DocumentTest.</summary>
        object Visit(DocumentTest e);

        /// <summary>Visit TextTest.</summary>
        object Visit(TextTest e);

        /// <summary>Visit CommentTest.</summary>
        object Visit(CommentTest e);

        /// <summary>Visit PITest.</summary>
        object Visit(PITest e);

        /// <summary>Visit AttributeTest.</summary>
        object Visit(AttributeTest e);

        /// <summary>Visit SchemaAttrTest.</summary>
        object Visit(SchemaAttrTest e);

        /// <summary>Visit ElementTest.</summary>
        object Visit(ElementTest e);

        /// <summary>Visit SchemElemTest.</summary>
        object Visit(SchemaElemTest e);

        /// <summary>Visit AxisStep.</summary>
        object Visit(AxisStep e);

        /// <summary>Visit FilterExpr.</summary>
        object Visit(FilterExpr e);
    }
}
