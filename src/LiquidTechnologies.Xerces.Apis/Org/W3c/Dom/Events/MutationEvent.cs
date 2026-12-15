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
// (org/w3c/dom/events/MutationEvent.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events.EventConstants;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events
{
    /// <summary>
    /// The <c>MutationEvent</c> interface provides specific contextual
    /// information associated with Mutation events.
    /// See also the <a href='http://www.w3.org/TR/2000/REC-DOM-Level-2-Events-20001113'>Document Object Model (DOM) Level 2 Events Specification</a>.
    /// </summary>
    public interface MutationEvent : Event
    {
        /// <summary>
        /// <c>relatedNode</c> is used to identify a secondary node related
        /// to a mutation event. For example, if a mutation event is dispatched
        /// to a node indicating that its parent has changed, the
        /// <c>relatedNode</c> is the changed parent. If an event is
        /// instead dispatched to a subtree indicating a node was changed within
        /// it, the <c>relatedNode</c> is the changed node. In the case of
        /// the DOMAttrModified event it indicates the <c>Attr</c> node
        /// which was modified, added, or removed.
        /// </summary>
        Node? RelatedNode { get; }

        /// <summary>
        /// <c>prevValue</c> indicates the previous value of the
        /// <c>Attr</c> node in DOMAttrModified events, and of the
        /// <c>CharacterData</c> node in DOMCharacterDataModified events.
        /// </summary>
        string? PrevValue { get; }

        /// <summary>
        /// <c>newValue</c> indicates the new value of the <c>Attr</c>
        /// node in DOMAttrModified events, and of the <c>CharacterData</c>
        /// node in DOMCharacterDataModified events.
        /// </summary>
        string? NewValue { get; }

        /// <summary>
        /// <c>attrName</c> indicates the name of the changed
        /// <c>Attr</c> node in a DOMAttrModified event.
        /// </summary>
        string? AttrName { get; }

        /// <summary>
        /// <c>attrChange</c> indicates the type of change which triggered
        /// the DOMAttrModified event. The values can be <c>MODIFICATION</c>
        /// , <c>ADDITION</c>, or <c>REMOVAL</c>.
        /// </summary>
        short AttrChange { get; }

        /// <summary>
        /// The <c>initMutationEvent</c> method is used to initialize the
        /// value of a <c>MutationEvent</c> created through the
        /// <c>DocumentEvent</c> interface. This method may only be called
        /// before the <c>MutationEvent</c> has been dispatched via the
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
        /// <param name="relatedNodeArg">Specifies the <c>Event</c>'s related Node.</param>
        /// <param name="prevValueArg">
        /// Specifies the <c>Event</c>'s
        ///   <c>prevValue</c> attribute. This value may be null.
        /// </param>
        /// <param name="newValueArg">
        /// Specifies the <c>Event</c>'s
        ///   <c>newValue</c> attribute. This value may be null.
        /// </param>
        /// <param name="attrNameArg">
        /// Specifies the <c>Event</c>'s
        ///   <c>attrName</c> attribute. This value may be null.
        /// </param>
        /// <param name="attrChangeArg">
        /// Specifies the <c>Event</c>'s
        ///   <c>attrChange</c> attribute
        /// </param>
        void InitMutationEvent(string typeArg, bool canBubbleArg, bool cancelableArg, Node? relatedNodeArg, string? prevValueArg, string? newValueArg, string? attrNameArg, short attrChangeArg);
    }

    /// <summary>Constants of <see cref="MutationEvent"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class MutationEventConstants
    {
        // attrChangeType
        /// <summary>The <c>Attr</c> was modified in place.</summary>
        public const short MODIFICATION = 1;

        /// <summary>The <c>Attr</c> was just added.</summary>
        public const short ADDITION = 2;

        /// <summary>The <c>Attr</c> was just removed.</summary>
        public const short REMOVAL = 3;
    }
}
