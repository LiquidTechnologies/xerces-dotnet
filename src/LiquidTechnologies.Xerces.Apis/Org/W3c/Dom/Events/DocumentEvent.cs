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
// (org/w3c/dom/events/DocumentEvent.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events
{
    /// <summary>
    /// The <c>DocumentEvent</c> interface provides a mechanism by which the
    /// user can create an Event of a type supported by the implementation. It is
    /// expected that the <c>DocumentEvent</c> interface will be
    /// implemented on the same object which implements the <c>Document</c>
    /// interface in an implementation which supports the Event model.
    /// See also the <a href='http://www.w3.org/TR/2000/REC-DOM-Level-2-Events-20001113'>Document Object Model (DOM) Level 2 Events Specification</a>.
    /// </summary>
    public interface DocumentEvent
    {
        /// <param name="eventType">
        /// The <c>eventType</c> parameter specifies the
        ///   type of <c>Event</c> interface to be created. If the
        ///   <c>Event</c> interface specified is supported by the
        ///   implementation this method will return a new <c>Event</c> of
        ///   the interface type requested. If the <c>Event</c> is to be
        ///   dispatched via the <c>dispatchEvent</c> method the
        ///   appropriate event init method must be called after creation in
        ///   order to initialize the <c>Event</c>'s values. As an example,
        ///   a user wishing to synthesize some kind of <c>UIEvent</c>
        ///   would call <c>createEvent</c> with the parameter "UIEvents".
        ///   The <c>initUIEvent</c> method could then be called on the
        ///   newly created <c>UIEvent</c> to set the specific type of
        ///   UIEvent to be dispatched and set its context information.The
        ///   <c>createEvent</c> method is used in creating
        ///   <c>Event</c>s when it is either inconvenient or unnecessary
        ///   for the user to create an <c>Event</c> themselves. In cases
        ///   where the implementation provided <c>Event</c> is
        ///   insufficient, users may supply their own <c>Event</c>
        ///   implementations for use with the <c>dispatchEvent</c> method.
        /// </param>
        /// <returns>The newly created <c>Event</c></returns>
        /// <exception cref="DOMException">
        /// NOT_SUPPORTED_ERR: Raised if the implementation does not support the
        ///   type of <c>Event</c> interface requested
        /// </exception>
        Event CreateEvent(string eventType);
    }
}
