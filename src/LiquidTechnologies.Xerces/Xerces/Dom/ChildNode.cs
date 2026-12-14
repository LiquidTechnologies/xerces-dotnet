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
// (org/apache/xerces/dom/ChildNode.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// ChildNode inherits from NodeImpl and adds the capability of being a child by
    /// having references to its previous and next siblings.
    /// </summary>
    public abstract class ChildNode : NodeImpl
    {
        //
        // Data
        //
        /// <summary>Previous sibling.</summary>
        protected internal ChildNode previousSibling;

        /// <summary>Next sibling.</summary>
        protected internal ChildNode nextSibling;

        //
        // Constructors
        //
        /// <summary>
        /// No public constructor; only subclasses of Node should be
        /// instantiated, and those normally via a Document's factory methods
        ///
        /// Every Node knows what Document it belongs to.
        /// </summary>
        protected internal ChildNode(CoreDocumentImpl ownerDocument) : base(ownerDocument)
        {
        }

        // <init>(CoreDocumentImpl)
        /// <summary>Constructor for serialization.</summary>
        public ChildNode()
        {
        }

        //
        // Node methods
        //
        /// <summary>
        /// Returns a duplicate of a given node. You can consider this a
        /// generic "copy constructor" for nodes. The newly returned object should
        /// be completely independent of the source object's subtree, so changes
        /// in one after the clone has been made will not affect the other.
        ///
        /// Note: since we never have any children deep is meaningless here,
        /// ParentNode overrides this behavior.
        ///
        /// </summary>
        /// <seealso cref="ParentNode"/>
        /// <param name="deep">
        /// if true, recursively clone the subtree under the specified
        ///    node; if false, clone only the node itself (and its attributes, if it is an Element)
        /// </param>
        public override Node CloneNode(bool deep)
        {

            ChildNode newnode = (ChildNode) base.CloneNode(deep);

            // Need to break the association w/ original kids
            newnode.previousSibling = null;
            newnode.nextSibling     = null;
            newnode.IsFirstChild = false;

            return newnode;
        }

        // cloneNode(boolean):Node
        /// <summary>Returns the parent node of this node</summary>
        public override Node ParentNode
        {
            get
            {
                // if we have an owner, ownerNode is our parent, otherwise it's
                // our ownerDocument and we don't have a parent
                return IsOwned ? ownerNode : null;
            }
        }

        /*
        * same as above but returns internal type
        */
        internal sealed override NodeImpl ParentNodeImpl()
        {
            // if we have an owner, ownerNode is our parent, otherwise it's
            // our ownerDocument and we don't have a parent
            return IsOwned ? ownerNode : null;
        }

        /// <summary>The next child of this node's parent, or null if none</summary>
        public override Node NextSibling
        {
            get
            {
                return nextSibling;
            }
        }

        /// <summary>The previous child of this node's parent, or null if none</summary>
        public override Node PreviousSibling
        {
            get
            {
                // if we are the firstChild, previousSibling actually refers to our
                // parent's lastChild, but we hide that
                return IsFirstChild ? null : previousSibling;
            }
        }

        /*
        * same as above but returns internal type
        */
        internal sealed override ChildNode PreviousSiblingImpl()
        {
            // if we are the firstChild, previousSibling actually refers to our
            // parent's lastChild, but we hide that
            return IsFirstChild ? null : previousSibling;
        }
    }
}
