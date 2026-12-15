/*
 * Copyright (c) 1998 World Wide Web Consortium, (Massachusetts Institute of
 * Technology, Institut National de Recherche en Informatique et en
 * Automatique, Keio University).
 * All Rights Reserved. http://www.w3.org/Consortium/Legal/
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/w3c/dom/html/HTMLElement.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Html
{
    /// <summary>
    /// All HTML element interfaces derive from this class. Elements that only
    /// exposethe HTML core attributes are represented by the base
    /// <c>HTMLElement</c> interface. These elements are as follows:HEAD
    /// special: SUB, SUP, SPAN, BDOfont: TT, I, B, U, S, STRIKE, BIG, SMALL
    /// phrase: EM, STRONG, DFN, CODE, SAMP, KBD, VAR, CITE, ACRONYM, ABBRlist:
    /// DD, DTNOFRAMES, NOSCRIPTADDRESS, CENTER
    /// Note. The <c>style</c> attribute for thisinterface is reserved for
    /// future usage.
    /// </summary>
    public interface HTMLElement : Element
    {
        /// <summary>The element's identifier. See the id attribute definition in HTML 4.0.</summary>
        string Id { get; set; }

        /// <summary>
        /// The element's advisory title. See the title attribute definition in HTML
        /// 4.0.
        /// </summary>
        string Title { get; set; }

        /// <summary>
        /// Language code defined in RFC 1766. See the lang attribute definition in
        /// HTML 4.0.
        /// </summary>
        string Lang { get; set; }

        /// <summary>
        /// Specifies the base direction of directionally neutraltext and the
        /// directionality of tables. See the dir attribute definition in HTML 4.0.
        /// </summary>
        string Dir { get; set; }

        /// <summary>
        /// The class attribute of the element. This attribute has been renameddue to
        /// conflicts with the "class" keyword exposed by many languages. See the
        /// class attribute definition in HTML 4.0.
        /// </summary>
        string ClassName { get; set; }
    }
}
