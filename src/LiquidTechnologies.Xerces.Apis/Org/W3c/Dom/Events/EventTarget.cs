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
// (org/w3c/dom/events/EventTarget.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events
{
    /// <summary>
    /// The <c>EventTarget</c> interface is implemented by all
    /// <c>Nodes</c> in an implementation which supports the DOM Event
    /// Model. Therefore, this interface can be obtained by using
    /// binding-specific casting methods on an instance of the <c>Node</c>
    /// interface. The interface allows registration and removal of
    /// <c>EventListeners</c> on an <c>EventTarget</c> and dispatch
    /// of events to that <c>EventTarget</c>.
    /// See also the <a href='http://www.w3.org/TR/2000/REC-DOM-Level-2-Events-20001113'>Document Object Model (DOM) Level 2 Events Specification</a>.
    /// </summary>
    public interface EventTarget
    {
        /// <summary>
        /// This method allows the registration of event listeners on the event
        /// target. If an <c>EventListener</c> is added to an
        /// <c>EventTarget</c> while it is processing an event, it will not
        /// be triggered by the current actions but may be triggered during a
        /// later stage of event flow, such as the bubbling phase.
        /// <br> If multiple identical <c>EventListener</c>s are registered
        /// on the same <c>EventTarget</c> with the same parameters the
        /// duplicate instances are discarded. They do not cause the
        /// <c>EventListener</c> to be called twice and since they are
        /// discarded they do not need to be removed with the
        /// <c>removeEventListener</c> method.
        /// </summary>
        /// <param name="type">The event type for which the user is registering</param>
        /// <param name="listener">
        /// The <c>listener</c> parameter takes an interface
        ///   implemented by the user which contains the methods to be called
        ///   when the event occurs.
        /// </param>
        /// <param name="useCapture">
        /// If true, <c>useCapture</c> indicates that the
        ///   user wishes to initiate capture. After initiating capture, all
        ///   events of the specified type will be dispatched to the registered
        ///   <c>EventListener</c> before being dispatched to any
        ///   <c>EventTargets</c> beneath them in the tree. Events which
        ///   are bubbling upward through the tree will not trigger an
        ///   <c>EventListener</c> designated to use capture.
        /// </param>
        void AddEventListener(string type, EventListener? listener, bool useCapture);

        /// <summary>
        /// This method allows the removal of event listeners from the event
        /// target. If an <c>EventListener</c> is removed from an
        /// <c>EventTarget</c> while it is processing an event, it will not
        /// be triggered by the current actions. <c>EventListener</c>s can
        /// never be invoked after being removed.
        /// <br>Calling <c>removeEventListener</c> with arguments which do
        /// not identify any currently registered <c>EventListener</c> on
        /// the <c>EventTarget</c> has no effect.
        /// </summary>
        /// <param name="type">
        /// Specifies the event type of the <c>EventListener</c>
        ///   being removed.
        /// </param>
        /// <param name="listener">
        /// The <c>EventListener</c> parameter indicates the
        ///   <c>EventListener </c> to be removed.
        /// </param>
        /// <param name="useCapture">
        /// Specifies whether the <c>EventListener</c>
        ///   being removed was registered as a capturing listener or not. If a
        ///   listener was registered twice, one with capture and one without,
        ///   each must be removed separately. Removal of a capturing listener
        ///   does not affect a non-capturing version of the same listener, and
        ///   vice versa.
        /// </param>
        void RemoveEventListener(string type, EventListener? listener, bool useCapture);

        /// <summary>
        /// This method allows the dispatch of events into the implementations
        /// event model. Events dispatched in this manner will have the same
        /// capturing and bubbling behavior as events dispatched directly by the
        /// implementation. The target of the event is the
        /// <c> EventTarget</c> on which <c>dispatchEvent</c> is
        /// called.
        /// </summary>
        /// <param name="evt">
        /// Specifies the event type, behavior, and contextual
        ///   information to be used in processing the event.
        /// </param>
        /// <returns>
        /// The return value of <c>dispatchEvent</c> indicates
        ///   whether any of the listeners which handled the event called
        ///   <c>preventDefault</c>. If <c>preventDefault</c> was
        ///   called the value is false, else the value is true.
        /// </returns>
        /// <exception cref="EventException">
        /// UNSPECIFIED_EVENT_TYPE_ERR: Raised if the <c>Event</c>'s type
        ///   was not specified by initializing the event before
        ///   <c>dispatchEvent</c> was called. Specification of the
        ///   <c>Event</c>'s type as <c>null</c> or an empty string
        ///   will also trigger this exception.
        /// </exception>
        bool DispatchEvent(Event evt);
    }
}
