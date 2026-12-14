/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 * 
 *      http://www.apache.org/licenses/LICENSE-2.0
 * 
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xerces/dom/DocumentImpl.java, commit 12a1d295).

using System;
using System.Collections;
using System.Collections.Generic;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ranges;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Traversal;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom.Events;
using Range = LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ranges.Range;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// The Document interface represents the entire HTML or XML document.
    /// Conceptually, it is the root of the document tree, and provides the
    /// primary access to the document's data.
    ///
    /// Since elements, text nodes, comments, processing instructions,
    /// etc. cannot exist outside the context of a Document, the Document
    /// interface also contains the factory methods needed to create these
    /// objects. The Node objects created have a ownerDocument attribute
    /// which associates them with the Document within whose context they
    /// were created.
    ///
    ///
    /// The DocumentImpl class also implements the DOM Level 2 DocumentTraversal
    /// interface. This interface is comprised of factory methods needed to
    /// create NodeIterators and TreeWalkers. The process of creating NodeIterator
    /// objects also adds these references to this document.
    /// After finishing with an iterator it is important to remove the object
    /// using the remove methods in this implementation. This allows the release of
    /// the references from the iterator objects to the DOM Nodes.
    ///
    ///
    /// <b>Note:</b> When any node in the document is serialized, the
    /// entire document is serialized along with it.
    ///
    /// </summary>
    public class DocumentImpl : CoreDocumentImpl, DocumentTraversal, DocumentEvent, DocumentRange
    {
        //
        // Data
        //
        /// <summary>Node Iterators as a <c>List&lt;Reference&lt;NodeIterator>></></c>.</summary>
        /// <seealso cref="Reference"/>
        /// <seealso cref="NodeIterator"/>
        protected internal List<Reference<NodeIterator>> iterators; // PORT: raw List in Java

        /// <summary>Reference queue for cleared Node Iterator references as a <c>ReferenceQueue&lt;NodeIterator></c>.</summary>
        /// <seealso cref="NodeIterator"/>
        protected internal ReferenceQueue<NodeIterator> iteratorReferenceQueue; // PORT: raw ReferenceQueue in Java

        /// <summary>Ranges as a <c>List&lt;Reference&lt;Range>></c>.</summary>
        /// <seealso cref="Reference"/>
        /// <seealso cref="Range"/>
        protected internal List<Reference<Range>> ranges; // PORT: raw List in Java

        /// <summary>Reference queue for cleared Range references as a <c>ReferenceQueue&lt;Range></c>.</summary>
        /// <seealso cref="Range"/>
        protected internal ReferenceQueue<Range> rangeReferenceQueue; // PORT: raw ReferenceQueue in Java

        /// <summary>Table (<c>Hashtable&lt;NodeImpl, Vector&lt;LEntry>></c>) of for event listeners registered to this document nodes.</summary>
        /// <seealso cref="NodeImpl"/>
        /// <seealso cref="LEntry"/>
        protected internal Hashtable eventListeners;

        /// <summary>Bypass mutation events firing.</summary>
        protected internal bool mutationEvents = false;

        //
        // Constructors
        //
        /// <summary>
        /// NON-DOM: Actually creating a Document is outside the DOM's spec,
        /// since it has to operate in terms of a particular implementation.
        /// </summary>
        public DocumentImpl() : base()
        {
        }

        /// <summary>Constructor.</summary>
        public DocumentImpl(bool grammarAccess) : base(grammarAccess)
        {
        }

        /// <summary>
        /// For DOM2 support.
        /// The createDocument factory method is in DOMImplementation.
        /// </summary>
        public DocumentImpl(DocumentType doctype) : base(doctype)
        {
        }

        /// <summary>For DOM2 support.</summary>
        public DocumentImpl(DocumentType doctype, bool grammarAccess) : base(doctype, grammarAccess)
        {
        }

        //
        // Node methods
        //
        /// <summary>
        /// Deep-clone a document, including fixing ownerDoc for the cloned
        /// children. Note that this requires bypassing the WRONG_DOCUMENT_ERR
        /// protection. I've chosen to implement it by calling importNode
        /// which is DOM Level 2.
        /// </summary>
        /// <param name="deep">boolean, iff true replicate children</param>
        /// <returns>a clone of this <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Node"/></returns>
        public override Node CloneNode(bool deep)
        {

            DocumentImpl newdoc = new DocumentImpl();
            CallUserDataHandlers(this, newdoc, UserDataHandlerConstants.NODE_CLONED);
            CloneNode(newdoc, deep);

            // experimental
            newdoc.mutationEvents = mutationEvents;

            return newdoc;
        }

        // cloneNode(boolean):Node
        /// <summary>
        /// Retrieve information describing the abilities of this particular
        /// DOM implementation. Intended to support applications that may be
        /// using DOMs retrieved from several different sources, potentially
        /// with different underlying representations.
        /// </summary>
        public override DOMImplementation Implementation
        {
            get
            {
                // Currently implemented as a singleton, since it's hardcoded
                // information anyway.
                return DOMImplementationImpl.GetDOMImplementation();
            }
        }

        //
        // DocumentTraversal methods
        //
        /// <summary>
        /// NON-DOM extension:
        /// Create and return a NodeIterator. The NodeIterator is
        /// added to a list of NodeIterators so that it can be
        /// removed to free up the DOM Nodes it references.
        /// </summary>
        /// <param name="root">The root of the iterator.</param>
        /// <param name="whatToShow">The whatToShow mask.</param>
        /// <param name="filter">The NodeFilter installed. Null means no filter.</param>
        public virtual NodeIterator CreateNodeIterator(Node root, short whatToShow, NodeFilter filter)
        {
            return CreateNodeIterator(root, whatToShow, filter, true);
        }

        /// <summary>
        /// Create and return a NodeIterator. The NodeIterator is
        /// added to a list of NodeIterators so that it can be
        /// removed to free up the DOM Nodes it references.
        /// </summary>
        /// <param name="root">The root of the iterator.</param>
        /// <param name="whatToShow">The whatToShow mask.</param>
        /// <param name="filter">The NodeFilter installed. Null means no filter.</param>
        /// <param name="entityReferenceExpansion">
        /// true to expand the contents of
        ///                                 EntityReference nodes
        /// </param>
        public virtual NodeIterator CreateNodeIterator(Node root, int whatToShow, NodeFilter filter, bool entityReferenceExpansion)
        {

            if (root == null) {
                      string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_SUPPORTED_ERR", null);
                      throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);
            }

            NodeIterator iterator = new NodeIteratorImpl(this,
                                                         root,
                                                         whatToShow,
                                                         filter,
                                                         entityReferenceExpansion);
            if (iterators == null) {
                iterators = new List<Reference<NodeIterator>>();
                iteratorReferenceQueue = new ReferenceQueue<NodeIterator>();
            }

            RemoveStaleIteratorReferences();
            iterators.Add(new JavaWeakReference<NodeIterator>(iterator, iteratorReferenceQueue));

            return iterator;
        }

        /// <summary>
        /// NON-DOM extension:
        /// Create and return a TreeWalker.
        /// </summary>
        /// <param name="root">The root of the iterator.</param>
        /// <param name="whatToShow">The whatToShow mask.</param>
        /// <param name="filter">The NodeFilter installed. Null means no filter.</param>
        public virtual TreeWalker CreateTreeWalker(Node root, short whatToShow, NodeFilter filter)
        {
            return CreateTreeWalker(root, whatToShow, filter, true);
        }

        /// <summary>Create and return a TreeWalker.</summary>
        /// <param name="root">The root of the iterator.</param>
        /// <param name="whatToShow">The whatToShow mask.</param>
        /// <param name="filter">The NodeFilter installed. Null means no filter.</param>
        /// <param name="entityReferenceExpansion">
        /// true to expand the contents of
        ///                                 EntityReference nodes
        /// </param>
        public virtual TreeWalker CreateTreeWalker(Node root, int whatToShow, NodeFilter filter, bool entityReferenceExpansion)
        {
            if (root == null) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_SUPPORTED_ERR", null);
                throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);
            }
            return new TreeWalkerImpl(root, whatToShow, filter,
                                      entityReferenceExpansion);
        }

        //
        // Not DOM Level 2. Support DocumentTraversal methods.
        //
        /// <summary>
        /// This is not called by the developer client. The
        /// developer client uses the detach() function on the
        /// NodeIterator itself. 
        ///
        /// This function is called from the NodeIterator#detach().
        /// </summary>
        internal virtual void RemoveNodeIterator(NodeIterator nodeIterator)
        {

            if (nodeIterator == null) return;
            if (iterators == null) return;

            RemoveStaleIteratorReferences();
            Iterator<Reference<NodeIterator>> i = iterators.ToIterator();
            while (i.HasNext()) {
                NodeIterator iterator = (i.Next()).Get();
                if (iterator == nodeIterator) {
                    i.Remove();
                    return;
                }
                // Remove stale reference from the list.
                else if (iterator == null) {
                    i.Remove();
                }
            }
        }

        /// <summary>Remove stale iterator references from the iterator list.</summary>
        private void RemoveStaleIteratorReferences()
        {
            RemoveStaleReferences(iteratorReferenceQueue, iterators);
        }

        /// <summary>Remove stale references from the given list.</summary>
        private void RemoveStaleReferences<T>(ReferenceQueue<T> queue, List<Reference<T>> list) where T : class
        {
            Reference<T> @ref = queue.Poll();
            int count = 0;
            while (@ref != null) {
                ++count;
                @ref = queue.Poll();
            }
            if (count > 0) {
                Iterator<Reference<T>> i = list.ToIterator();
                while (i.HasNext()) {
                    T o = ((Reference<T>) i.Next()).Get();
                    if (o == null) {
                        i.Remove();
                        if (--count <= 0) {
                            return;
                        }
                    }
                }
            }
        }

        //
        // DocumentRange methods
        //
        public virtual Range CreateRange()
        {

            if (ranges == null) {
                ranges = new List<Reference<Range>>();
                rangeReferenceQueue = new();
            }

            Range range = new RangeImpl(this);

            RemoveStaleRangeReferences();
            ranges.Add(new JavaWeakReference<Range>(range, rangeReferenceQueue));

            return range;
        }

        /// <summary>
        /// Not a client function. Called by Range.detach(),
        ///  so a Range can remove itself from the list of
        ///  Ranges.
        /// </summary>
        internal virtual void RemoveRange(Range range)
        {

            if (range == null) return;
            if (ranges == null) return;

            RemoveStaleRangeReferences();
            Iterator<Reference<Range>> i = ranges.ToIterator();
            while (i.HasNext()) {
                Range otherRange = (i.Next()).Get();
                if (otherRange == range) {
                    i.Remove();
                    return;
                }
                // Remove stale reference from the list.
                else if (otherRange == null) {
                    i.Remove();
                }
            }
        }

        /// <summary>
        /// A method to be called when some text was changed in a text node,
        /// so that live objects can be notified.
        /// </summary>
        internal override void ReplacedText(CharacterDataImpl node)
        {
            // notify ranges
            if (ranges != null) {
                NotifyRangesReplacedText(node);
            }
        }

        private void NotifyRangesReplacedText(CharacterDataImpl node)
        {
            RemoveStaleRangeReferences();
            Iterator<Reference<Range>> i = ranges.ToIterator();
            while (i.HasNext()) {
                RangeImpl range = (RangeImpl) (i.Next()).Get();
                if (range != null) {
                    range.ReceiveReplacedText(node);
                }
                // Remove stale reference from the list.
                else {
                    i.Remove();
                }
            }
        }

        /// <summary>
        /// A method to be called when some text was deleted from a text node,
        /// so that live objects can be notified.
        /// </summary>
        internal override void DeletedText(CharacterDataImpl node, int offset, int count)
        {
            // notify ranges
            if (ranges != null) {
                NotifyRangesDeletedText(node, offset, count);
            }
        }

        private void NotifyRangesDeletedText(CharacterDataImpl node, int offset, int count)
        {
            RemoveStaleRangeReferences();
            Iterator<Reference<Range>> i = ranges.ToIterator();
            while (i.HasNext()) {
                RangeImpl range = (RangeImpl) (i.Next()).Get();
                if (range != null) {
                    range.ReceiveDeletedText(node, offset, count);
                }
                // Remove stale reference from the list.
                else {
                    i.Remove();
                }
            }
        }

        /// <summary>
        /// A method to be called when some text was inserted into a text node,
        /// so that live objects can be notified.
        /// </summary>
        internal override void InsertedText(CharacterDataImpl node, int offset, int count)
        {
            // notify ranges
            if (ranges != null) {
                NotifyRangesInsertedText(node, offset, count);
            }
        }

        private void NotifyRangesInsertedText(CharacterDataImpl node, int offset, int count)
        {
            RemoveStaleRangeReferences();
            Iterator<Reference<Range>> i = ranges.ToIterator();
            while (i.HasNext()) {
                RangeImpl range = (RangeImpl) (i.Next()).Get();
                if (range != null) {
                    range.ReceiveInsertedText(node, offset, count);
                }
                // Remove stale reference from the list.
                else {
                    i.Remove();
                }
            }
        }

        /// <summary>
        /// A method to be called when a text node has been split,
        /// so that live objects can be notified.
        /// </summary>
        internal virtual void SplitData(Node node, Node newNode, int offset)
        {
            // notify ranges
            if (ranges != null) {
                NotifyRangesSplitData(node, newNode, offset);
            }
        }

        private void NotifyRangesSplitData(Node node, Node newNode, int offset)
        {
            RemoveStaleRangeReferences();
            Iterator<Reference<Range>> i = ranges.ToIterator();
            while (i.HasNext()) {
                RangeImpl range = (RangeImpl) ((Reference<Range>) i.Next()).Get();
                if (range != null) {
                    range.ReceiveSplitData(node, newNode, offset);
                }
                // Remove stale reference from the list.
                else {
                    i.Remove();
                }
            }
        }

        /// <summary>Remove stale range references from the range list.</summary>
        private void RemoveStaleRangeReferences()
        {
            RemoveStaleReferences(rangeReferenceQueue, ranges);
        }

        //
        // DocumentEvent methods
        //
        /// <summary>
        /// Introduced in DOM Level 2. Optional. 
        /// Create and return Event objects.
        /// </summary>
        /// <param name="type">
        /// The eventType parameter specifies the type of Event
        /// interface to be created.  If the Event interface specified is supported
        /// by the implementation this method will return a new Event of the
        /// interface type requested. If the Event is to be dispatched via the
        /// dispatchEvent method the appropriate event init method must be called
        /// after creation in order to initialize the Event's values.  As an
        /// example, a user wishing to synthesize some kind of Event would call
        /// createEvent with the parameter "Events". The initEvent method could then
        /// be called on the newly created Event to set the specific type of Event
        /// to be dispatched and set its context information.
        /// </param>
        /// <returns>Newly created Event</returns>
        /// <exception cref="DOMException">
        /// NOT_SUPPORTED_ERR: Raised if the implementation
        /// does not support the type of Event interface requested
        /// </exception>
        public virtual Event CreateEvent(string type)
        {
            if (type.EqualsIgnoreCase("Events") ||
                    "Event".Equals(type, StringComparison.Ordinal)) {
                return new EventImpl();
            }
            else if (type.EqualsIgnoreCase("MutationEvents") ||
                    "MutationEvent".Equals(type, StringComparison.Ordinal)) {
                return new MutationEventImpl();
            }
            else if (type.EqualsIgnoreCase("UIEvents") ||
                    "UIEvent".Equals(type, StringComparison.Ordinal)) {
                return new UIEventImpl();
            }
            else if (type.EqualsIgnoreCase("MouseEvents") ||
                    "MouseEvent".Equals(type, StringComparison.Ordinal)) {
                return new MouseEventImpl();
            }
            else {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_SUPPORTED_ERR", null);
                throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);
            }
        }

        /// <summary>Returns true if the DOM implementation generates mutation events.</summary>
        internal override bool MutationEvents
        {
            get
            {
                return mutationEvents;
            }
            // <summary>
            // Sets whether the DOM implementation generates mutation events
            // upon operations.
            // </summary>
            set
            {
                mutationEvents = value;
            }
        }

        /// <summary>
        /// Store event listener registered on a given node
        /// This is another place where we could use weak references! Indeed, the
        /// node here won't be GC'ed as long as some listener is registered on it,
        /// since the eventsListeners table will have a reference to the node.
        /// </summary>
        /// <param name="node">The node to add/remove from the hashtable depending on listeners being null or not</param>
        /// <param name="listeners">A vector of LEntry or null. If this arg has a value then the node will be put in the table</param>
        protected internal virtual void SetEventListeners(NodeImpl node, List<LEntry> listeners)
        {
            if (eventListeners == null) {
                eventListeners = new();
            }
            if (listeners == null) {
                eventListeners.Remove(node);
                if (eventListeners.JavaIsEmpty()) {
                    // stop firing events when there isn't any listener
                    mutationEvents = false;
                }
            } else {
                eventListeners[node] = listeners;
                // turn mutation events on
                mutationEvents = true;
            }
        }

        /// <summary>Retreive event listener registered on a given node</summary>
        protected internal virtual List<LEntry> GetEventListeners(NodeImpl n)
        {
            if (eventListeners == null) {
                return null;
            }
            return (List<LEntry>) eventListeners[n];
        }

        //
        // EventTarget support (public and internal)
        //
        
        //
        // Constants
        //
        
        /*
        * NON-DOM INTERNAL: Class LEntry is just a struct used to represent
        * event listeners registered with this node. Copies of this object
        * are hung from the nodeListeners Vector.
        * <p>
        * I considered using two vectors -- one for capture,
        * one for bubble -- but decided that since the list of listeners
        * is probably short in most cases, it might not be worth spending
        * the space. ***** REVISIT WHEN WE HAVE MORE EXPERIENCE.
        */
        [Serializable]
        // PORT: Java uses this internal type in protected internal member signatures; C# needs the same access.
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        protected internal class LEntry
        {
            private readonly DocumentImpl outer;

            internal string type;

            internal EventListener listener;

            internal bool useCapture;

            /// <summary>NON-DOM INTERNAL: Constructor for Listener list Entry</summary>
            /// <param name="type">event name (NOT event group!) to listen for.</param>
            /// <param name="listener">who gets called when event is dispatched</param>
            /// <param name="useCapture">
            /// true iff listener is registered on
            ///  capturing phase rather than at-target or bubbling
            /// </param>
            internal LEntry(DocumentImpl outer, string type, EventListener listener, bool useCapture)
            {
                this.outer = outer;
                this.type = type;
                this.listener = listener;
                this.useCapture = useCapture;
            }
        }

        // LEntry
        /// <summary>
        /// Introduced in DOM Level 2.  Register an event listener with this
        /// Node. A listener may be independently registered as both Capturing and
        /// Bubbling, but may only be registered once per role; redundant
        /// registrations are ignored.
        /// </summary>
        /// <param name="node">node to add listener to</param>
        /// <param name="type">event name (NOT event group!) to listen for.</param>
        /// <param name="listener">who gets called when event is dispatched</param>
        /// <param name="useCapture">
        /// true iff listener is registered on
        ///  capturing phase rather than at-target or bubbling
        /// </param>
        protected internal override void AddEventListener(NodeImpl node, string type, EventListener listener, bool useCapture)
        {
            // We can't dispatch to blank type-name, and of course we need
            // a listener to dispatch to
            if (type == null || type.JavaIsEmpty() || listener == null)
                return;

            // Each listener may be registered only once per type per phase.
            // Simplest way to code that is to zap the previous entry, if any.
            RemoveEventListener(node, type, listener, useCapture);

            List<LEntry> nodeListeners = GetEventListeners(node);
            if(nodeListeners == null) {
                nodeListeners = new();
                SetEventListeners(node, nodeListeners);
            }
            nodeListeners.Add(new LEntry(this, type, listener, useCapture));

            // Record active listener
            LCount lc = LCount.Lookup(type);
            if (useCapture) {
                ++lc.captures;
                ++lc.total;
            }
            else {
                ++lc.bubbles;
                ++lc.total;
            }
        }

        // addEventListener(NodeImpl,String,EventListener,boolean) :void
        /// <summary>
        /// Introduced in DOM Level 2.  Deregister an event listener previously
        /// registered with this Node.  A listener must be independently removed
        /// from the Capturing and Bubbling roles. Redundant removals (of listeners
        /// not currently registered for this role) are ignored.
        /// </summary>
        /// <param name="node">node to remove listener from</param>
        /// <param name="type">event name (NOT event group!) to listen for.</param>
        /// <param name="listener">who gets called when event is dispatched</param>
        /// <param name="useCapture">
        /// true iff listener is registered on
        ///  capturing phase rather than at-target or bubbling
        /// </param>
        protected internal override void RemoveEventListener(NodeImpl node, string type, EventListener listener, bool useCapture)
        {
            // If this couldn't be a valid listener registration, ignore request
            if (type == null || type.Length == 0 || listener == null)
                return;
            List<LEntry> nodeListeners = GetEventListeners(node);
            if (nodeListeners == null)
                return;

            // Note that addListener has previously ensured that
            // each listener may be registered only once per type per phase.
            // count-down is OK for deletions!
            for (int i = nodeListeners.Count - 1; i >= 0; --i) {
                LEntry le = (LEntry) nodeListeners[i];
                if (le.useCapture == useCapture && le.listener == listener &&
                    le.type.Equals(type, StringComparison.Ordinal)) {
                    nodeListeners.RemoveAt(i);
                    // Storage management: Discard empty listener lists
                    if (nodeListeners.Count == 0)
                        SetEventListeners(node, null);

                    // Remove active listener
                    LCount lc = LCount.Lookup(type);
                    if (useCapture) {
                        --lc.captures;
                        --lc.total;
                    }
                    else {
                        --lc.bubbles;
                        --lc.total;
                    }

                    break;  // Found it; no need to loop farther.
                }
            }
        }

        // removeEventListener(NodeImpl,String,EventListener,boolean) :void
        protected internal override void CopyEventListeners(NodeImpl src, NodeImpl tgt)
        {
            List<LEntry> nodeListeners = GetEventListeners(src);
            if (nodeListeners == null) {
                return;
            }
            SetEventListeners(tgt, (List<LEntry>) nodeListeners.Clone());
        }

        /// <summary>
        /// Introduced in DOM Level 2. 
        /// Distribution engine for DOM Level 2 Events.
        ///
        /// Event propagation runs as follows:
        /// <ol>
        /// <li>Event is dispatched to a particular target node, which invokes
        ///   this code. Note that the event's stopPropagation flag is
        ///   cleared when dispatch begins; thereafter, if it has
        ///   been set before processing of a node commences, we instead
        ///   immediately advance to the DEFAULT phase.
        /// <li>The node's ancestors are established as destinations for events.
        ///   For capture and bubble purposes, node ancestry is determined at
        ///   the time dispatch starts. If an event handler alters the document
        ///   tree, that does not change which nodes will be informed of the event.
        /// <li>CAPTURING_PHASE: Ancestors are scanned, root to target, for
        ///   Capturing listeners. If found, they are invoked (see below).
        /// <li>AT_TARGET:
        ///   Event is dispatched to NON-CAPTURING listeners on the
        ///   target node. Note that capturing listeners on this node are _not_
        ///   invoked.
        /// <li>BUBBLING_PHASE: Ancestors are scanned, target to root, for
        ///   non-capturing listeners.
        /// <li>Default processing: Some DOMs have default behaviors bound to
        ///   specific nodes. If this DOM does, and if the event's preventDefault
        ///   flag has not been set, we now return to the target node and process
        ///   its default handler for this event, if any.
        /// </ol>
        ///
        /// Note that registration of handlers during processing of an event does
        /// not take effect during this phase of this event; they will not be called
        /// until the next time this node is visited by dispatchEvent. On the other
        /// hand, removals take effect immediately.
        ///
        /// If an event handler itself causes events to be dispatched, they are
        /// processed synchronously, before processing resumes
        /// on the event which triggered them. Please be aware that this may
        /// result in events arriving at listeners "out of order" relative
        /// to the actual sequence of requests.
        ///
        /// Note that our implementation resets the event's stop/prevent flags
        /// when dispatch begins.
        /// I believe the DOM's intent is that event objects be redispatchable,
        /// though it isn't stated in those terms.
        /// </summary>
        /// <param name="node">node to dispatch to</param>
        /// <param name="event">
        /// the event object to be dispatched to
        ///              registered EventListeners
        /// </param>
        /// <returns>
        /// true if the event's <c>preventDefault()</c>
        ///              method was invoked by an EventListener; otherwise false.
        /// </returns>
        protected internal override bool DispatchEvent(NodeImpl node, Event @event)
        {
            if (@event == null) return false;

            // Can't use anyone else's implementation, since there's no public
            // API for setting the event's processing-state fields.
            EventImpl evt = (EventImpl)@event;

            // VALIDATE -- must have been initialized at least once, must have
            // a non-null non-blank name.
            if (!evt.initialized || evt.type == null || evt.type.JavaIsEmpty()) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "UNSPECIFIED_EVENT_TYPE_ERR", null);
                throw new EventException(EventException.UNSPECIFIED_EVENT_TYPE_ERR, msg);
            }

            // If nobody is listening for this event, discard immediately
            LCount lc = LCount.Lookup(evt.Type);
            if (lc.total == 0)
                return evt.preventDefault;

            // INITIALIZE THE EVENT'S DISPATCH STATUS
            // (Note that Event objects are reusable in our implementation;
            // that doesn't seem to be explicitly guaranteed in the DOM, but
            // I believe it is the intent.)
            evt.target = node;
            evt.stopPropagation = false;
            evt.preventDefault = false;

            // Capture pre-event parentage chain, not including target;
            // use pre-event-dispatch ancestors even if event handlers mutate
            // document and change the target's context.
            // Note that this is parents ONLY; events do not
            // cross the Attr/Element "blood/brain barrier".
            // DOMAttrModified. which looks like an exception,
            // is issued to the Element rather than the Attr
            // and causes a _second_ DOMSubtreeModified in the Element's
            // tree.
            List<Node> pv = new(10);
            Node p = node;
            Node n = p.ParentNode;
            while (n != null) {
                pv.Add(n);
                p = n;
                n = n.ParentNode;
            }

            // CAPTURING_PHASE:
            if (lc.captures > 0) {
                evt.eventPhase = EventConstants.CAPTURING_PHASE;
                // Ancestors are scanned, root to target, for
                // Capturing listeners.
                for (int j = pv.Count - 1; j >= 0; --j) {
                    if (evt.stopPropagation)
                        break;  // Someone set the flag. Phase ends.

                    // Handle all capturing listeners on this node
                    NodeImpl nn = (NodeImpl) pv[j];
                    evt.currentTarget = nn;
                    List<LEntry> nodeListeners = GetEventListeners(nn);
                    if (nodeListeners != null) {
                        List<LEntry> nl = (List<LEntry>) nodeListeners.Clone();
                        // call listeners in the order in which they got registered
                        int nlsize = nl.Count;
                        for (int i = 0; i < nlsize; i++) {
                            LEntry le = (LEntry) nl[i];
                            if (le.useCapture && le.type.Equals(evt.type, StringComparison.Ordinal) &&
                                nodeListeners.Contains(le)) {
                                try {
                                    le.listener.HandleEvent(evt);
                                }
                                catch (Exception) {
                                    // All exceptions are ignored.
                                }
                            }
                        }
                    }
                }
            }


            // Both AT_TARGET and BUBBLE use non-capturing listeners.
            if (lc.bubbles > 0) {
                // AT_TARGET PHASE: Event is dispatched to NON-CAPTURING listeners
                // on the target node. Note that capturing listeners on the target
                // node are _not_ invoked, even during the capture phase.
                evt.eventPhase = EventConstants.AT_TARGET;
                evt.currentTarget = node;
                List<LEntry> nodeListeners = GetEventListeners(node);
                if (!evt.stopPropagation && nodeListeners != null) {
                    List<LEntry> nl = (List<LEntry>) nodeListeners.Clone();
                    // call listeners in the order in which they got registered
                    int nlsize = nl.Count;
                    for (int i = 0; i < nlsize; i++) {
                        LEntry le = (LEntry) nl[i];
                        if (!le.useCapture && le.type.Equals(evt.type, StringComparison.Ordinal) &&
                            nodeListeners.Contains(le)) {
                            try {
                                le.listener.HandleEvent(evt);
                            }
                            catch (Exception) {
                                // All exceptions are ignored.
                            }
                        }
                    }
                }
                // BUBBLING_PHASE: Ancestors are scanned, target to root, for
                // non-capturing listeners. If the event's preventBubbling flag
                // has been set before processing of a node commences, we
                // instead immediately advance to the default phase.
                // Note that not all events bubble.
                if (evt.bubbles) {
                    evt.eventPhase = EventConstants.BUBBLING_PHASE;
                    int pvsize = pv.Count;
                    for (int j = 0; j < pvsize; j++) {
                        if (evt.stopPropagation)
                            break;  // Someone set the flag. Phase ends.

                        // Handle all bubbling listeners on this node
                        NodeImpl nn = (NodeImpl) pv[j];
                        evt.currentTarget = nn;
                        nodeListeners = GetEventListeners(nn);
                        if (nodeListeners != null) {
                            List<LEntry> nl = (List<LEntry>) nodeListeners.Clone();
                            // call listeners in the order in which they got
                            // registered
                            int nlsize = nl.Count;
                            for (int i = 0; i < nlsize; i++) {
                                LEntry le = (LEntry) nl[i];
                                if (!le.useCapture && le.type.Equals(evt.type, StringComparison.Ordinal) &&
                                    nodeListeners.Contains(le)) {
                                    try {
                                        le.listener.HandleEvent(evt);
                                    }
                                    catch (Exception) {
                                        // All exceptions are ignored.
                                    }
                                }
                            }
                        }
                    }
                }
            }

            // DEFAULT PHASE: Some DOMs have default behaviors bound to specific
            // nodes. If this DOM does, and if the event's preventDefault flag has
            // not been set, we now return to the target node and process its
            // default handler for this event, if any.
            // No specific phase value defined, since this is DOM-internal
            if (lc.defaults > 0 && (!evt.cancelable || !evt.preventDefault)) {
                // evt.eventPhase = Event.DEFAULT_PHASE;
                // evt.currentTarget = node;
                // DO_DEFAULT_OPERATION
            }

            return evt.preventDefault;
        }

        // dispatchEvent(NodeImpl,Event) :boolean
        /// <summary>
        /// NON-DOM INTERNAL: DOMNodeInsertedIntoDocument and ...RemovedFrom...
        /// are dispatched to an entire subtree. This is the distribution code
        /// therefor. They DO NOT bubble, thanks be, but may be captured.
        ///
        /// Similar to code in dispatchingEventToSubtree however this method
        /// is only used on the target node and does not start a dispatching chain
        /// on the sibling of the target node as this is not part of the subtree
        /// ***** At the moment I'm being sloppy and using the normal
        /// capture dispatcher on every node. This could be optimized hugely
        /// by writing a capture engine that tracks our position in the tree to
        /// update the capture chain without repeated chases up to root.
        /// </summary>
        /// <param name="n">target node (that was directly inserted or removed)</param>
        /// <param name="e">event to be sent to that node and its subtree</param>
        protected internal virtual void DispatchEventToSubtree(Node n, Event e)
        {

            ((NodeImpl) n).DispatchEvent(e);
            if (n.NodeType == NodeConstants.ELEMENT_NODE) {
                NamedNodeMap a = n.Attributes;
                for (int i = a.Length - 1; i >= 0; --i)
                    DispatchingEventToSubtree(a.Item(i), e);
            }
            DispatchingEventToSubtree(n.FirstChild, e);
        }

        // dispatchEventToSubtree(NodeImpl,Node,Event) :void
        /// <summary>Dispatches event to the target node's descendents recursively</summary>
        /// <param name="n">node to dispatch to</param>
        /// <param name="e">event to be sent to that node and its subtree</param>
        protected internal virtual void DispatchingEventToSubtree(Node n, Event e)
        {
            if (n==null)
                return;

            // ***** Recursive implementation. This is excessively expensive,
            // and should be replaced in conjunction with optimization
            // mentioned above.
            ((NodeImpl) n).DispatchEvent(e);
            if (n.NodeType == NodeConstants.ELEMENT_NODE) {
                NamedNodeMap a = n.Attributes;
                for (int i = a.Length - 1; i >= 0; --i)
                    DispatchingEventToSubtree(a.Item(i), e);
            }
            DispatchingEventToSubtree(n.FirstChild, e);
            DispatchingEventToSubtree(n.NextSibling, e);
        }

        /// <summary>
        /// NON-DOM INTERNAL: Return object for getEnclosingAttr. Carries
        /// (two values, the Attr node affected (if any) and its previous
        /// string value. Simple struct, no methods.
        /// </summary>
        [Serializable]
        // PORT: Java uses this internal type in protected internal member signatures; C# needs the same access.
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        protected internal class EnclosingAttr
        {
            private readonly DocumentImpl outer;

            internal AttrImpl node;

            internal string oldvalue;

            internal EnclosingAttr(DocumentImpl outer)
            {
                this.outer = outer;
            }
        }

        internal EnclosingAttr savedEnclosingAttr;

        /// <summary>
        /// NON-DOM INTERNAL: Convenience wrapper for calling
        /// dispatchAggregateEvents when the context was established
        /// by <c>savedEnclosingAttr</c>.
        /// </summary>
        /// <param name="node">node to dispatch to</param>
        /// <param name="ea">description of Attr affected by current operation</param>
        protected internal virtual void DispatchAggregateEvents(NodeImpl node, EnclosingAttr ea)
        {
            if (ea != null)
                DispatchAggregateEvents(node, ea.node, ea.oldvalue,
                                        MutationEventConstants.MODIFICATION);
            else
                DispatchAggregateEvents(node, null, null, (short) 0);
        }

        // dispatchAggregateEvents(NodeImpl,EnclosingAttr) :void
        /// <summary>
        /// NON-DOM INTERNAL: Generate the "aggregated" post-mutation events
        /// DOMAttrModified and DOMSubtreeModified.
        /// Both of these should be issued only once for each user-requested
        /// mutation operation, even if that involves multiple changes to
        /// the DOM.
        /// For example, if a DOM operation makes multiple changes to a single
        /// Attr before returning, it would be nice to generate only one
        /// DOMAttrModified, and multiple changes over larger scope but within
        /// a recognizable single subtree might want to generate only one
        /// DOMSubtreeModified, sent to their lowest common ancestor.
        ///
        /// To manage this, use the "internal" versions of insert and remove
        /// with MUTATION_LOCAL, then make an explicit call to this routine
        /// at the higher level. Some examples now exist in our code.
        /// </summary>
        /// <param name="node">The node to dispatch to</param>
        /// <param name="enclosingAttr">
        /// The Attr node (if any) whose value has been changed
        /// as a result of the DOM operation. Null if none such.
        /// </param>
        /// <param name="oldvalue">
        /// The String value previously held by the
        /// enclosingAttr. Ignored if none such.
        /// </param>
        /// <param name="change">
        /// Type of modification to the attr. See
        /// MutationEvent.attrChange
        /// </param>
        protected internal virtual void DispatchAggregateEvents(NodeImpl node, AttrImpl enclosingAttr, string oldvalue, short change)
        {
            // We have to send DOMAttrModified.
            NodeImpl owner = null;
            if (enclosingAttr != null) {
                LCount lc1 = LCount.Lookup(MutationEventImpl.DOM_ATTR_MODIFIED);
                owner = (NodeImpl) enclosingAttr.OwnerElement;
                if (lc1.total > 0) {
                    if (owner != null) {
                        MutationEventImpl me =  new MutationEventImpl();
                        me.InitMutationEvent(MutationEventImpl.DOM_ATTR_MODIFIED,
                                             true, false, enclosingAttr,
                                             oldvalue,
                                             enclosingAttr.NodeValue,
                                             enclosingAttr.NodeName,
                                             change);
                        owner.DispatchEvent(me);
                    }
                }
            }
            // DOMSubtreeModified gets sent to the lowest common root of a
            // set of changes.
            // "This event is dispatched after all other events caused by the
            // mutation have been fired."
            LCount lc = LCount.Lookup(MutationEventImpl.DOM_SUBTREE_MODIFIED);
            if (lc.total > 0) {
                MutationEvent me =  new MutationEventImpl();
                me.InitMutationEvent(MutationEventImpl.DOM_SUBTREE_MODIFIED,
                                     true, false, null, null,
                                     null, null, (short) 0);

                // If we're within an Attr, DStM gets sent to the Attr
                // and to its owningElement. Otherwise we dispatch it
                // locally.
                if (enclosingAttr != null) {
                    DispatchEvent(enclosingAttr, me);
                    if (owner != null)
                        DispatchEvent(owner, me);
                }
                else
                    DispatchEvent(node, me);
            }
        }

        // dispatchAggregateEvents(NodeImpl, AttrImpl,String) :void
        /// <summary>
        /// NON-DOM INTERNAL: Pre-mutation context check, in
        /// preparation for later generating DOMAttrModified events.
        /// Determines whether this node is within an Attr
        /// </summary>
        /// <param name="node">node to get enclosing attribute for</param>
        protected internal virtual void SaveEnclosingAttr(NodeImpl node)
        {
            savedEnclosingAttr = null;
            // MUTATION PREPROCESSING AND PRE-EVENTS:
            // If we're within the scope of an Attr and DOMAttrModified
            // was requested, we need to preserve its previous value for
            // that event.
            LCount lc = LCount.Lookup(MutationEventImpl.DOM_ATTR_MODIFIED);
            if (lc.total > 0) {
                NodeImpl eventAncestor = node;
                while (true) {
                    if (eventAncestor == null)
                        return;
                    int type = eventAncestor.NodeType;
                    if (type == NodeConstants.ATTRIBUTE_NODE) {
                        EnclosingAttr retval = new EnclosingAttr(this);
                        retval.node = (AttrImpl) eventAncestor;
                        retval.oldvalue = retval.node.NodeValue;
                        savedEnclosingAttr = retval;
                        return;
                    }
                    else if (type == NodeConstants.ENTITY_REFERENCE_NODE)
                        eventAncestor = eventAncestor.ParentNodeImpl();
                    else if (type == NodeConstants.TEXT_NODE)
                        eventAncestor = eventAncestor.ParentNodeImpl();
                    else
                        return;
                    // Any other parent means we're not in an Attr
                }
            }
        }

        // saveEnclosingAttr(NodeImpl) :void
        /// <summary>A method to be called when a character data node has been modified</summary>
        internal override void ModifyingCharacterData(NodeImpl node, bool replace)
        {
            if (mutationEvents) {
                if (!replace) {
                    SaveEnclosingAttr(node);
                }
            }
        }

        /// <summary>A method to be called when a character data node has been modified</summary>
        internal override void ModifiedCharacterData(NodeImpl node, string oldvalue, string value, bool replace)
        {
            if (mutationEvents) {
                MutationEventsModifiedCharacterData(node, oldvalue, value, replace);
            }
        }

        private void MutationEventsModifiedCharacterData(NodeImpl node, string oldvalue, string value, bool replace)
        {
            if (!replace) {
                // MUTATION POST-EVENTS:
                LCount lc =
                    LCount.Lookup(MutationEventImpl.DOM_CHARACTER_DATA_MODIFIED);
                if (lc.total > 0) {
                    MutationEvent me = new MutationEventImpl();
                    me.InitMutationEvent(
                                    MutationEventImpl.DOM_CHARACTER_DATA_MODIFIED,
                                        true, false, null,
                                        oldvalue, value, null, (short) 0);
                    DispatchEvent(node, me);
                }

                // Subroutine: Transmit DOMAttrModified and DOMSubtreeModified,
                // if required. (Common to most kinds of mutation)
                DispatchAggregateEvents(node, savedEnclosingAttr);
            } // End mutation postprocessing
        }

        /// <summary>A method to be called when a character data node has been replaced</summary>
        internal override void ReplacedCharacterData(NodeImpl node, string oldvalue, string value)
        {
            //now that we have finished replacing data, we need to perform the same actions
            //that are required after a character data node has been modified
            //send the value of false for replace parameter so that mutation
            //events if appropriate will be initiated
            ModifiedCharacterData(node, oldvalue, value, false);
        }

        /// <summary>A method to be called when a node is about to be inserted in the tree.</summary>
        internal override void InsertingNode(NodeImpl node, bool replace)
        {
            if (mutationEvents) {
                if (!replace) {
                    SaveEnclosingAttr(node);
                }
            }
        }

        /// <summary>A method to be called when a node has been inserted in the tree.</summary>
        internal override void InsertedNode(NodeImpl node, NodeImpl newInternal, bool replace)
        {
            if (mutationEvents) {
                MutationEventsInsertedNode(node, newInternal, replace);
            }

            // notify the range of insertions
            if (ranges != null) {
                NotifyRangesInsertedNode(newInternal);
            }
        }

        private void MutationEventsInsertedNode(NodeImpl node, NodeImpl newInternal, bool replace)
        {
            // MUTATION POST-EVENTS:
            // "Local" events (non-aggregated)
            // New child is told it was inserted, and where
            LCount lc = LCount.Lookup(MutationEventImpl.DOM_NODE_INSERTED);
            if (lc.total > 0) {
                MutationEventImpl me = new MutationEventImpl();
                me.InitMutationEvent(MutationEventImpl.DOM_NODE_INSERTED,
                                     true, false, node,
                                     null, null, null, (short) 0);
                DispatchEvent(newInternal, me);
            }

            // If within the Document, tell the subtree it's been added
            // to the Doc.
            lc = LCount.Lookup(
                            MutationEventImpl.DOM_NODE_INSERTED_INTO_DOCUMENT);
            if (lc.total > 0) {
                NodeImpl eventAncestor = node;
                if (savedEnclosingAttr != null)
                    eventAncestor = (NodeImpl)
                        savedEnclosingAttr.node.OwnerElement;
                if (eventAncestor != null) { // Might have been orphan Attr
                    NodeImpl p = eventAncestor;
                    while (p != null) {
                        eventAncestor = p; // Last non-null ancestor
                        // In this context, ancestry includes
                        // walking back from Attr to Element
                        if (p.NodeType == ATTRIBUTE_NODE) {
                            p = (NodeImpl) ((AttrImpl)p).OwnerElement;
                        }
                        else {
                            p = p.ParentNodeImpl();
                        }
                    }
                    if (eventAncestor.NodeType == NodeConstants.DOCUMENT_NODE){
                        MutationEventImpl me = new MutationEventImpl();
                        me.InitMutationEvent(MutationEventImpl
                                             .DOM_NODE_INSERTED_INTO_DOCUMENT,
                                             false,false,null,null,
                                             null,null,(short)0);
                        DispatchEventToSubtree(newInternal, me);
                    }
                }
            }
            if (!replace) {
                // Subroutine: Transmit DOMAttrModified and DOMSubtreeModified
                // (Common to most kinds of mutation)
                DispatchAggregateEvents(node, savedEnclosingAttr);
            }
        }

        private void NotifyRangesInsertedNode(NodeImpl newInternal)
        {
            RemoveStaleRangeReferences();
            Iterator<Reference<Range>> i = ranges.ToIterator();
            while (i.HasNext()) {
                RangeImpl range = (RangeImpl) (i.Next()).Get();
                if (range != null) {
                    range.InsertedNodeFromDOM(newInternal);
                }
                // Remove stale reference from the list.
                else {
                    i.Remove();
                }
            }
        }

        /// <summary>A method to be called when a node is about to be removed from the tree.</summary>
        internal override void RemovingNode(NodeImpl node, NodeImpl oldChild, bool replace)
        {

            // notify iterators
            if (iterators != null) {
                NotifyIteratorsRemovingNode(oldChild);
            }

            // notify ranges
            if (ranges != null) {
                NotifyRangesRemovingNode(oldChild);
            }

            // mutation events
            if (mutationEvents) {
                MutationEventsRemovingNode(node, oldChild, replace);
            }
        }

        private void NotifyIteratorsRemovingNode(NodeImpl oldChild)
        {
            RemoveStaleIteratorReferences();
            Iterator<Reference<NodeIterator>> i = iterators.ToIterator();
            while (i.HasNext()) {
                NodeIteratorImpl iterator = (NodeIteratorImpl) (i.Next()).Get();
                if (iterator != null) {
                    iterator.RemoveNode(oldChild);
                }
                // Remove stale reference from the list.
                else {
                    i.Remove();
                }
            }
        }

        private void NotifyRangesRemovingNode(NodeImpl oldChild)
        {
            RemoveStaleRangeReferences();
            Iterator<Reference<Range>> i = ranges.ToIterator();
            while (i.HasNext()) {
                RangeImpl range = (RangeImpl) (i.Next()).Get();
                if (range != null) {
                    range.RemoveNode(oldChild);
                }
                // Remove stale reference from the list.
                else {
                    i.Remove();
                }
            }
        }

        private void MutationEventsRemovingNode(NodeImpl node, NodeImpl oldChild, bool replace)
        {
            // MUTATION PREPROCESSING AND PRE-EVENTS:
            // If we're within the scope of an Attr and DOMAttrModified
            // was requested, we need to preserve its previous value for
            // that event.
            if (!replace) {
                SaveEnclosingAttr(node);
            }
            // Child is told that it is about to be removed
            LCount lc = LCount.Lookup(MutationEventImpl.DOM_NODE_REMOVED);
            if (lc.total > 0) {
                MutationEventImpl me= new MutationEventImpl();
                me.InitMutationEvent(MutationEventImpl.DOM_NODE_REMOVED,
                                     true, false, node, null,
                                     null, null, (short) 0);
                DispatchEvent(oldChild, me);
            }

            // If within Document, child's subtree is informed that it's
            // losing that status
            lc = LCount.Lookup(
                             MutationEventImpl.DOM_NODE_REMOVED_FROM_DOCUMENT);
            if (lc.total > 0) {
                NodeImpl eventAncestor = this;
                if(savedEnclosingAttr != null)
                    eventAncestor = (NodeImpl)
                        savedEnclosingAttr.node.OwnerElement;
                if (eventAncestor != null) { // Might have been orphan Attr
                    for (NodeImpl p = eventAncestor.ParentNodeImpl();
                         p != null; p = p.ParentNodeImpl()) {
                        eventAncestor = p; // Last non-null ancestor
                    }
                    if (eventAncestor.NodeType == NodeConstants.DOCUMENT_NODE){
                        MutationEventImpl me = new MutationEventImpl();
                        me.InitMutationEvent(
                              MutationEventImpl.DOM_NODE_REMOVED_FROM_DOCUMENT,
                                             false, false, null,
                                             null, null, null, (short) 0);
                        DispatchEventToSubtree(oldChild, me);
                    }
                }
            }
            // End mutation preprocessing
        }

        /// <summary>A method to be called when a node has been removed from the tree.</summary>
        internal override void RemovedNode(NodeImpl node, bool replace)
        {
            if (mutationEvents) {
                // MUTATION POST-EVENTS:
                // Subroutine: Transmit DOMAttrModified and DOMSubtreeModified,
                // if required. (Common to most kinds of mutation)
                if (!replace) {
                    DispatchAggregateEvents(node, savedEnclosingAttr);
                }
            } // End mutation postprocessing
        }

        /// <summary>A method to be called when a node is about to be replaced in the tree.</summary>
        internal override void ReplacingNode(NodeImpl node)
        {
            if (mutationEvents) {
                SaveEnclosingAttr(node);
            }
        }

        /// <summary>A method to be called when character data is about to be replaced in the tree.</summary>
        internal override void ReplacingData(NodeImpl node)
        {
            if (mutationEvents) {
                SaveEnclosingAttr(node);
            }
        }

        /// <summary>A method to be called when a node has been replaced in the tree.</summary>
        internal override void ReplacedNode(NodeImpl node)
        {
            if (mutationEvents) {
                DispatchAggregateEvents(node, savedEnclosingAttr);
            }
        }

        /// <summary>A method to be called when an attribute value has been modified</summary>
        internal override void ModifiedAttrValue(AttrImpl attr, string oldvalue)
        {
            if (mutationEvents) {
                // MUTATION POST-EVENTS:
                DispatchAggregateEvents(attr, attr, oldvalue,
                                        MutationEventConstants.MODIFICATION);
            }
        }

        /// <summary>A method to be called when an attribute node has been set</summary>
        internal override void SetAttrNode(AttrImpl attr, AttrImpl previous)
        {
            if (mutationEvents) {
                // MUTATION POST-EVENTS:
                if (previous == null) {
                    DispatchAggregateEvents(attr.ownerNode, attr, null,
                                            MutationEventConstants.ADDITION);
                }
                else {
                    DispatchAggregateEvents(attr.ownerNode, attr,
                                            previous.NodeValue,
                                            MutationEventConstants.MODIFICATION);
                }
            }
        }

        /// <summary>A method to be called when an attribute node has been removed</summary>
        internal override void RemovedAttrNode(AttrImpl attr, NodeImpl oldOwner, string name)
        {
            // We can't use the standard dispatchAggregate, since it assumes
            // that the Attr is still attached to an owner. This code is
            // similar but dispatches to the previous owner, "element".
            if (mutationEvents) {
                MutationEventsRemovedAttrNode(attr, oldOwner, name);
            }
        }

        private void MutationEventsRemovedAttrNode(AttrImpl attr, NodeImpl oldOwner, string name)
        {
            // If we have to send DOMAttrModified (determined earlier),
            // do so.
            LCount lc = LCount.Lookup(MutationEventImpl.DOM_ATTR_MODIFIED);
            if (lc.total > 0) {
                MutationEventImpl me= new MutationEventImpl();
                me.InitMutationEvent(MutationEventImpl.DOM_ATTR_MODIFIED,
                                     true, false, attr,
                                     attr.NodeValue, null, name,
                                     MutationEventConstants.REMOVAL);
                DispatchEvent(oldOwner, me);
            }

            // We can hand off to process DOMSubtreeModified, though.
            // Note that only the Element needs to be informed; the
            // Attr's subtree has not been changed by this operation.
            DispatchAggregateEvents(oldOwner, null, null, (short) 0);
        }

        /// <summary>A method to be called when an attribute node has been renamed</summary>
        internal override void RenamedAttrNode(Attr oldAt, Attr newAt)
        {
            // REVISIT: To be implemented!!!
        }

        /// <summary>A method to be called when an element has been renamed</summary>
        internal override void RenamedElement(Element oldEl, Element newEl)
        {
            // REVISIT: To be implemented!!!
        }
    }
}
