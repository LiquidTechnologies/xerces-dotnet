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
// (org/w3c/dom/events/EventException.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events
{
    /// <summary>
    /// Event operations may throw an <c>EventException</c> as specified in
    /// their method descriptions.
    /// See also the <a href='http://www.w3.org/TR/2000/REC-DOM-Level-2-Events-20001113'>Document Object Model (DOM) Level 2 Events Specification</a>.
    /// </summary>
    public class EventException : Exception
    {
        public EventException(short code, string? message) : base(message)
        {
            this.code = code;
        }

        public short code;

        // EventExceptionCode
        /// <summary>
        /// If the <c>Event</c>'s type was not specified by initializing the
        /// event before the method was called. Specification of the Event's type
        /// as <c>null</c> or an empty string will also trigger this
        /// exception.
        /// </summary>
        public const short UNSPECIFIED_EVENT_TYPE_ERR = 0;
    }
}
