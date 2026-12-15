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
// (org/w3c/dom/events/UIEvent.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Views;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events.EventConstants;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events
{
    /// <summary>
    /// The <c>UIEvent</c> interface provides specific contextual information
    /// associated with User Interface events.
    /// See also the <a href='http://www.w3.org/TR/2000/REC-DOM-Level-2-Events-20001113'>Document Object Model (DOM) Level 2 Events Specification</a>.
    /// </summary>
    public interface UIEvent : Event
    {
        /// <summary>
        /// The <c>view</c> attribute identifies the <c>AbstractView</c>
        ///  from which the event was generated.
        /// </summary>
        AbstractView? View { get; }

        /// <summary>
        /// Specifies some detail information about the <c>Event</c>,
        /// depending on the type of event.
        /// </summary>
        int Detail { get; }

        /// <summary>
        /// The <c>initUIEvent</c> method is used to initialize the value of
        /// a <c>UIEvent</c> created through the <c>DocumentEvent</c>
        /// interface. This method may only be called before the
        /// <c>UIEvent</c> has been dispatched via the
        /// <c>dispatchEvent</c> method, though it may be called multiple
        /// times during that phase if necessary. If called multiple times, the
        /// final invocation takes precedence.
        /// </summary>
        /// <param name="typeArg">Specifies the event type.</param>
        /// <param name="canBubbleArg">Specifies whether or not the event can bubble.</param>
        /// <param name="cancelableArg">
        /// Specifies whether or not the event's default
        ///   action can be prevented.
        /// </param>
        /// <param name="viewArg">
        /// Specifies the <c>Event</c>'s
        ///   <c>AbstractView</c>.
        /// </param>
        /// <param name="detailArg">Specifies the <c>Event</c>'s detail.</param>
        void InitUIEvent(string typeArg, bool canBubbleArg, bool cancelableArg, AbstractView? viewArg, int detailArg);
    }
}
