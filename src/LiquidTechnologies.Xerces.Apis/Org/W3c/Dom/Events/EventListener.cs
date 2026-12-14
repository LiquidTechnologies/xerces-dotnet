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
// (org/w3c/dom/events/EventListener.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events
{
    /// <summary>
    /// The <c>EventListener</c> interface is the primary method for
    /// handling events. Users implement the <c>EventListener</c> interface
    /// and register their listener on an <c>EventTarget</c> using the
    /// <c>AddEventListener</c> method. The users should also remove their
    /// <c>EventListener</c> from its <c>EventTarget</c> after they
    /// have completed using the listener.
    ///  When a <c>Node</c> is copied using the <c>cloneNode</c>
    /// method the <c>EventListener</c>s attached to the source
    /// <c>Node</c> are not attached to the copied <c>Node</c>. If
    /// the user wishes the same <c>EventListener</c>s to be added to the
    /// newly created copy the user must add them manually.
    /// See also the <a href='http://www.w3.org/TR/2000/REC-DOM-Level-2-Events-20001113'>Document Object Model (DOM) Level 2 Events Specification</a>.
    /// </summary>
    public interface EventListener
    {
        /// <summary>
        /// This method is called whenever an event occurs of the type for which
        /// the <c> EventListener</c> interface was registered.
        /// </summary>
        /// <param name="evt">
        /// The <c>Event</c> contains contextual information
        ///   about the event. It also contains the <c>stopPropagation</c>
        ///   and <c>preventDefault</c> methods which are used in
        ///   determining the event's flow and default action.
        /// </param>
        void HandleEvent(Event evt);
    }
}
