/*
 * Copyright (c) 2004 World Wide Web Consortium,
 *
 * (Massachusetts Institute of Technology, European Research Consortium for
 * Informatics and Mathematics, Keio University). All Rights Reserved. This
 * work is distributed under the W3C(r) Software License [1] in the hope that
 * it will be useful, but WITHOUT ANY WARRANTY; without even the implied
 * warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
 *
 * [1] http://www.w3.org/Consortium/Legal/2002/copyright-software-20021231
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/w3c/dom/Comment.java, commit 12a1d295).

using System;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom
{
    /// <summary>
    /// This interface inherits from <c>CharacterData</c> and represents the
    /// content of a comment, i.e., all the characters between the starting '
    /// <c>&lt;!--</c>' and ending '<c>--&gt;</c>'. Note that this is
    /// the definition of a comment in XML, and, in practice, HTML, although some
    /// HTML tools may implement the full SGML comment structure.
    ///  No lexical check is done on the content of a comment and it is
    /// therefore possible to have the character sequence <c>"--"</c>
    /// (double-hyphen) in the content, which is illegal in a comment per section
    /// 2.5 of [<a href='http://www.w3.org/TR/2004/REC-xml-20040204'>XML 1.0</a>]. The
    /// presence of this character sequence must generate a fatal error during
    /// serialization.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>Document Object Model (DOM) Level 3 Core Specification</a>.
    /// </summary>
    public interface Comment : CharacterData
    {
    }
}
