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
// (org/w3c/dom/events/MouseEvent.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Views;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events.EventConstants;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events
{
    /// <summary>
    /// The <c>MouseEvent</c> interface provides specific contextual
    /// information associated with Mouse events.
    /// The <c>detail</c> attribute inherited from <c>UIEvent</c>
    /// indicates the number of times a mouse button has been pressed and
    /// released over the same screen location during a user action. The
    /// attribute value is 1 when the user begins this action and increments by 1
    /// for each full sequence of pressing and releasing. If the user moves the
    /// mouse between the mousedown and mouseup the value will be set to 0,
    /// indicating that no click is occurring.
    /// In the case of nested elements mouse events are always targeted at the
    /// most deeply nested element. Ancestors of the targeted element may use
    /// bubbling to obtain notification of mouse events which occur within its
    /// descendent elements.
    /// See also the <a href='http://www.w3.org/TR/2000/REC-DOM-Level-2-Events-20001113'>Document Object Model (DOM) Level 2 Events Specification</a>.
    /// </summary>
    public interface MouseEvent : UIEvent
    {
        /// <summary>
        /// The horizontal coordinate at which the event occurred relative to the
        /// origin of the screen coordinate system.
        /// </summary>
        int ScreenX { get; }

        /// <summary>
        /// The vertical coordinate at which the event occurred relative to the
        /// origin of the screen coordinate system.
        /// </summary>
        int ScreenY { get; }

        /// <summary>
        /// The horizontal coordinate at which the event occurred relative to the
        /// DOM implementation's client area.
        /// </summary>
        int ClientX { get; }

        /// <summary>
        /// The vertical coordinate at which the event occurred relative to the DOM
        /// implementation's client area.
        /// </summary>
        int ClientY { get; }

        /// <summary>
        /// Used to indicate whether the 'ctrl' key was depressed during the firing
        /// of the event.
        /// </summary>
        bool CtrlKey { get; }

        /// <summary>
        /// Used to indicate whether the 'shift' key was depressed during the
        /// firing of the event.
        /// </summary>
        bool ShiftKey { get; }

        /// <summary>
        /// Used to indicate whether the 'alt' key was depressed during the firing
        /// of the event. On some platforms this key may map to an alternative
        /// key name.
        /// </summary>
        bool AltKey { get; }

        /// <summary>
        /// Used to indicate whether the 'meta' key was depressed during the firing
        /// of the event. On some platforms this key may map to an alternative
        /// key name.
        /// </summary>
        bool MetaKey { get; }

        /// <summary>
        /// During mouse events caused by the depression or release of a mouse
        /// button, <c>button</c> is used to indicate which mouse button
        /// changed state. The values for <c>button</c> range from zero to
        /// indicate the left button of the mouse, one to indicate the middle
        /// button if present, and two to indicate the right button. For mice
        /// configured for left handed use in which the button actions are
        /// reversed the values are instead read from right to left.
        /// </summary>
        short Button { get; }

        /// <summary>
        /// Used to identify a secondary <c>EventTarget</c> related to a UI
        /// event. Currently this attribute is used with the mouseover event to
        /// indicate the <c>EventTarget</c> which the pointing device
        /// exited and with the mouseout event to indicate the
        /// <c>EventTarget</c> which the pointing device entered.
        /// </summary>
        EventTarget? RelatedTarget { get; }

        /// <summary>
        /// The <c>initMouseEvent</c> method is used to initialize the value
        /// of a <c>MouseEvent</c> created through the
        /// <c>DocumentEvent</c> interface. This method may only be called
        /// before the <c>MouseEvent</c> has been dispatched via the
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
        /// <param name="detailArg">Specifies the <c>Event</c>'s mouse click count.</param>
        /// <param name="screenXArg">
        /// Specifies the <c>Event</c>'s screen x
        ///   coordinate
        /// </param>
        /// <param name="screenYArg">
        /// Specifies the <c>Event</c>'s screen y
        ///   coordinate
        /// </param>
        /// <param name="clientXArg">
        /// Specifies the <c>Event</c>'s client x
        ///   coordinate
        /// </param>
        /// <param name="clientYArg">
        /// Specifies the <c>Event</c>'s client y
        ///   coordinate
        /// </param>
        /// <param name="ctrlKeyArg">
        /// Specifies whether or not control key was depressed
        ///   during the <c>Event</c>.
        /// </param>
        /// <param name="altKeyArg">
        /// Specifies whether or not alt key was depressed during
        ///   the <c>Event</c>.
        /// </param>
        /// <param name="shiftKeyArg">
        /// Specifies whether or not shift key was depressed
        ///   during the <c>Event</c>.
        /// </param>
        /// <param name="metaKeyArg">
        /// Specifies whether or not meta key was depressed
        ///   during the <c>Event</c>.
        /// </param>
        /// <param name="buttonArg">Specifies the <c>Event</c>'s mouse button.</param>
        /// <param name="relatedTargetArg">
        /// Specifies the <c>Event</c>'s related
        ///   <c>EventTarget</c>.
        /// </param>
        void InitMouseEvent(string typeArg, bool canBubbleArg, bool cancelableArg, AbstractView? viewArg, int detailArg, int screenXArg, int screenYArg, int clientXArg, int clientYArg, bool ctrlKeyArg, bool altKeyArg, bool shiftKeyArg, bool metaKeyArg, short buttonArg, EventTarget? relatedTargetArg);
    }
}
