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
// (org/w3c/dom/ls/LSProgressEvent.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events.EventConstants;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls
{
    /// <summary>
    /// This interface represents a progress event object that notifies the
    /// application about progress as a document is parsed. It extends the
    /// <c>Event</c> interface defined in [<a href='http://www.w3.org/TR/2003/NOTE-DOM-Level-3-Events-20031107'>DOM Level 3 Events</a>]
    /// .
    ///  The units used for the attributes <c>position</c> and
    /// <c>totalSize</c> are not specified and can be implementation and
    /// input dependent.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-LS-20040407'>Document Object Model (DOM) Level 3 Load
    /// and Save Specification</a>.
    /// </summary>
    public interface LSProgressEvent : Event
    {
        /// <summary>The input source that is being parsed.</summary>
        LSInput Input { get; }

        /// <summary>
        /// The current position in the input source, including all external
        /// entities and other resources that have been read.
        /// </summary>
        int Position { get; }

        /// <summary>
        /// The total size of the document including all external resources, this
        /// number might change as a document is being parsed if references to
        /// more external resources are seen. A value of <c>0</c> is
        /// returned if the total size cannot be determined or estimated.
        /// </summary>
        int TotalSize { get; }
    }
}
