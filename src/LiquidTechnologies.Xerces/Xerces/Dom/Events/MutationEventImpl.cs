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
// (org/apache/xerces/dom/events/MutationEventImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events.EventConstants;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events.MutationEventConstants;

namespace LiquidTechnologies.Xerces.Dom.Events
{
    /// <summary>An implementation of the DOM Level 2 <c>MutationEvent</c> interface.</summary>
    public class MutationEventImpl : EventImpl, MutationEvent
    {
        internal Node relatedNode = null;

        internal string prevValue = null;

        internal string newValue = null;

        internal string attrName = null;

        // REVISIT: The DOM Level 2 PR has a bug: the init method should let this
        // attribute be specified. Since it doesn't we have to give write access.
        public short attrChange;

        // NON-DOM CONSTANTS: Storage efficiency, avoid risk of typos.
        public const string DOM_SUBTREE_MODIFIED = "DOMSubtreeModified";

        public const string DOM_NODE_INSERTED = "DOMNodeInserted";

        public const string DOM_NODE_REMOVED = "DOMNodeRemoved";

        public const string DOM_NODE_REMOVED_FROM_DOCUMENT = "DOMNodeRemovedFromDocument";

        public const string DOM_NODE_INSERTED_INTO_DOCUMENT = "DOMNodeInsertedIntoDocument";

        public const string DOM_ATTR_MODIFIED = "DOMAttrModified";

        public const string DOM_CHARACTER_DATA_MODIFIED = "DOMCharacterDataModified";

        /// <returns>
        /// the name of the Attr which
        /// changed, for DOMAttrModified events.
        /// Undefined for others.
        /// </returns>
        public virtual string AttrName
        {
            get
            {
                return attrName;
            }
        }

        /// <summary>
        /// <c>attrChange</c> indicates the type of change which triggered
        /// the DOMAttrModified event. The values can be <c>MODIFICATION</c>
        /// , <c>ADDITION</c>, or <c>REMOVAL</c>.
        /// </summary>
        public virtual short AttrChange
        {
            get
            {
                return attrChange;
            }
        }

        /// <returns>
        /// the new string value of the Attr for DOMAttrModified events, or
        /// of the CharacterData node for DOMCharDataModifed events.
        /// Undefined for others.
        /// </returns>
        public virtual string NewValue
        {
            get
            {
                return newValue;
            }
        }

        /// <returns>
        /// the previous string value of the Attr for DOMAttrModified events, or
        /// of the CharacterData node for DOMCharDataModifed events.
        /// Undefined for others.
        /// </returns>
        public virtual string PrevValue
        {
            get
            {
                return prevValue;
            }
        }

        /// <returns>
        /// a Node related to this event, other than the target that the
        /// node was dispatched to. For DOMNodeRemoved, it is the node which
        /// was removed.
        /// No other uses are currently defined.
        /// </returns>
        public virtual Node RelatedNode
        {
            get
            {
                return relatedNode;
            }
        }

        /// <summary>
        /// Initialize a mutation event, or overwrite the event's current
        /// settings with new values of the parameters.
        /// </summary>
        public virtual void InitMutationEvent(string typeArg, bool canBubbleArg, bool cancelableArg, Node relatedNodeArg, string prevValueArg, string newValueArg, string attrNameArg, short attrChangeArg)
        {
            relatedNode = relatedNodeArg;
            prevValue = prevValueArg;
            newValue = newValueArg;
            attrName = attrNameArg;
            attrChange = attrChangeArg;
            base.InitEvent(typeArg, canBubbleArg, cancelableArg);
        }
    }
}
