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
// (org/w3c/dom/ls/LSLoadEvent.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events.EventConstants;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls
{
    /// <summary>
    /// This interface represents a load event object that signals the completion
    /// of a document load.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-LS-20040407'>Document Object Model (DOM) Level 3 Load
    /// and Save Specification</a>.
    /// </summary>
    public interface LSLoadEvent : Event
    {
        /// <summary>The document that finished loading.</summary>
        Document? NewDocument { get; }

        /// <summary>The input source that was parsed.</summary>
        LSInput Input { get; }
    }
}
