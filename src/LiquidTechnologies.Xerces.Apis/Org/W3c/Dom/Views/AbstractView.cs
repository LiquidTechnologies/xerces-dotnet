/*
 * Copyright (c) 2000 World Wide Web Consortium,
 * (Massachusetts Institute of Technology, Institut National de
 * Recherche en Informatique et en Automatique, Keio University). All
 * Rights Reserved. This program is distributed under the W3C's Software
 * Intellectual Property License. This program is distributed in the
 * hope that it will be useful, but WITHOUT ANY WARRANTY; without even
 * the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR
 * PURPOSE.
 * See W3C License http://www.w3.org/Consortium/Legal/ for more details.
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/w3c/dom/views/AbstractView.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Views
{
    /// <summary>
    /// A base interface that all views shall derive from.
    /// See also the <a href='http://www.w3.org/TR/2000/REC-DOM-Level-2-Views-20001113'>Document Object Model (DOM) Level 2 Views Specification</a>.
    /// </summary>
    public interface AbstractView
    {
        /// <summary>
        /// The source <c>DocumentView</c> of which this is an
        /// <c>AbstractView</c>.
        /// </summary>
        DocumentView? Document { get; }
    }
}
