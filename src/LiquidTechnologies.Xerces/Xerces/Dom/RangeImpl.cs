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
// (org/apache/xerces/dom/RangeImpl.java, commit 12a1d295).

using System;
using System.Collections.Generic;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ranges;
using Range = LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ranges.Range;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ranges.RangeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// The RangeImpl class implements the org.w3c.dom.range.Range interface.
    ///   Please see the API documentation for the interface classes
    ///  and use the interfaces in your client programs.
    /// </summary>
    public class RangeImpl : Range
    {
        //
        // Constants
        //
        
        
        //
        // Data
        //
        private DocumentImpl fDocument;

        private Node fStartContainer;

        private Node fEndContainer;

        private int fStartOffset;

        private int fEndOffset;

        private bool fDetach = false;

        private Node fInsertNode = null;

        private Node fDeleteNode = null;

        private Node fSplitNode = null;

        // Was the Node inserted from the Range or the Document
        private bool fInsertedFromRange = false;

        /// <summary>
        /// The constructor. Clients must use DocumentRange.createRange(),
        ///  because it registers the Range with the document, so it can
        ///  be fixed-up.
        /// </summary>
        public RangeImpl(DocumentImpl document)
        {
            fDocument = document;
            fStartContainer = document;
            fEndContainer = document;
            fStartOffset = 0;
            fEndOffset = 0;
            fDetach = false;
        }

        public virtual Node StartContainer
        {
            get
            {
                if ( fDetach ) {
                    throw new DOMException(
                        DOMException.INVALID_STATE_ERR,
                        DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
                }
                return fStartContainer;
            }
        }

        public virtual int StartOffset
        {
            get
            {
                if ( fDetach ) {
                    throw new DOMException(
                        DOMException.INVALID_STATE_ERR,
                        DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
                }
                return fStartOffset;
            }
        }

        public virtual Node EndContainer
        {
            get
            {
                if ( fDetach ) {
                    throw new DOMException(
                        DOMException.INVALID_STATE_ERR,
                        DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
                }
                return fEndContainer;
            }
        }

        public virtual int EndOffset
        {
            get
            {
                if ( fDetach ) {
                    throw new DOMException(
                        DOMException.INVALID_STATE_ERR,
                        DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
                }
                return fEndOffset;
            }
        }

        public virtual bool Collapsed
        {
            get
            {
                if ( fDetach ) {
                    throw new DOMException(
                        DOMException.INVALID_STATE_ERR,
                        DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
                }
                return (fStartContainer == fEndContainer
                     && fStartOffset == fEndOffset);
            }
        }

        public virtual Node CommonAncestorContainer
        {
            get
            {
                if ( fDetach ) {
                    throw new DOMException(
                        DOMException.INVALID_STATE_ERR,
                        DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
                }

                List<Node> startV = new();
                Node node;
                for (node=fStartContainer; node != null;
                     node=node.ParentNode)
                {
                    startV.Add(node);
                }

                List<Node> endV = new();
                for (node=fEndContainer; node != null;
                     node=node.ParentNode)
                {
                    endV.Add(node);
                }
                int s = startV.Count-1;
                int e = endV.Count-1;
                object result = null;
                while (s>=0 && e>=0) {
                    if (startV[s] == endV[e]) {
                        result = startV[s];
                    } else {
                        break;
                    }
                    --s;
                    --e;
                }
                return (Node)result;
            }
        }

        public virtual void SetStart(Node refNode, int offset)
        {
            if (fDocument.errorChecking) {
                if ( fDetach) {
                    throw new DOMException(
                            DOMException.INVALID_STATE_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
                }
                if ( !IsLegalContainer(refNode)) {
                    throw new RangeExceptionImpl(
                            RangeException.INVALID_NODE_TYPE_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_NODE_TYPE_ERR", null));
                }
                if ( fDocument != refNode.OwnerDocument && fDocument != refNode) {
                    throw new DOMException(
                            DOMException.WRONG_DOCUMENT_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "WRONG_DOCUMENT_ERR", null));
                }
            }

            CheckIndex(refNode, offset);

            fStartContainer = refNode;
            fStartOffset = offset;

            // If one boundary-point of a Range is set to have a root container
            // other
            // than the current one for the Range, the Range should be collapsed to
            // the new position.
            // The start position of a Range should never be after the end position.
            if (CommonAncestorContainer == null
                    || (fStartContainer == fEndContainer && fEndOffset < fStartOffset)) {
                Collapse(true);
            }
        }

        public virtual void SetEnd(Node refNode, int offset)
        {
            if (fDocument.errorChecking) {
                if (fDetach) {
                    throw new DOMException(
                            DOMException.INVALID_STATE_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
                }
                if ( !IsLegalContainer(refNode)) {
                    throw new RangeExceptionImpl(
                            RangeException.INVALID_NODE_TYPE_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_NODE_TYPE_ERR", null));
                }
                if ( fDocument != refNode.OwnerDocument && fDocument != refNode) {
                    throw new DOMException(
                            DOMException.WRONG_DOCUMENT_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "WRONG_DOCUMENT_ERR", null));
                }
            }

            CheckIndex(refNode, offset);

            fEndContainer = refNode;
            fEndOffset = offset;

            // If one boundary-point of a Range is set to have a root container
            // other
            // than the current one for the Range, the Range should be collapsed to
            // the new position.
            // The start position of a Range should never be after the end position.
            if (CommonAncestorContainer == null
                    || (fStartContainer == fEndContainer && fEndOffset < fStartOffset)) {
                Collapse(false);
            }
        }

        public virtual void SetStartBefore(Node refNode)
        {
            if (fDocument.errorChecking) {
                if (fDetach) {
                    throw new DOMException(
                            DOMException.INVALID_STATE_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
                }
                if ( !HasLegalRootContainer(refNode) ||
                        !IsLegalContainedNode(refNode) )
                {
                    throw new RangeExceptionImpl(
                            RangeException.INVALID_NODE_TYPE_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_NODE_TYPE_ERR", null));
                }
                if ( fDocument != refNode.OwnerDocument && fDocument != refNode) {
                    throw new DOMException(
                            DOMException.WRONG_DOCUMENT_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "WRONG_DOCUMENT_ERR", null));
                }
            }

            fStartContainer = refNode.ParentNode;
            int i = 0;
            for (Node n = refNode; n!=null; n = n.PreviousSibling) {
                i++;
            }
            fStartOffset = i-1;

            // If one boundary-point of a Range is set to have a root container
            // other
            // than the current one for the Range, the Range should be collapsed to
            // the new position.
            // The start position of a Range should never be after the end position.
            if (CommonAncestorContainer == null
                    || (fStartContainer == fEndContainer && fEndOffset < fStartOffset)) {
                Collapse(true);
            }
        }

        public virtual void SetStartAfter(Node refNode)
        {
            if (fDocument.errorChecking) {
                if (fDetach) {
                    throw new DOMException(
                            DOMException.INVALID_STATE_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
                }
                if ( !HasLegalRootContainer(refNode) ||
                        !IsLegalContainedNode(refNode)) {
                    throw new RangeExceptionImpl(
                            RangeException.INVALID_NODE_TYPE_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_NODE_TYPE_ERR", null));
                }
                if ( fDocument != refNode.OwnerDocument && fDocument != refNode) {
                    throw new DOMException(
                            DOMException.WRONG_DOCUMENT_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "WRONG_DOCUMENT_ERR", null));
                }
            }
            fStartContainer = refNode.ParentNode;
            int i = 0;
            for (Node n = refNode; n!=null; n = n.PreviousSibling) {
                i++;
            }
            fStartOffset = i;

            // If one boundary-point of a Range is set to have a root container
            // other
            // than the current one for the Range, the Range should be collapsed to
            // the new position.
            // The start position of a Range should never be after the end position.
            if (CommonAncestorContainer == null
                    || (fStartContainer == fEndContainer && fEndOffset < fStartOffset)) {
                Collapse(true);
            }
        }

        public virtual void SetEndBefore(Node refNode)
        {
            if (fDocument.errorChecking) {
                if (fDetach) {
                    throw new DOMException(
                            DOMException.INVALID_STATE_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
                }
                if ( !HasLegalRootContainer(refNode) ||
                        !IsLegalContainedNode(refNode)) {
                    throw new RangeExceptionImpl(
                            RangeException.INVALID_NODE_TYPE_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_NODE_TYPE_ERR", null));
                }
                if ( fDocument != refNode.OwnerDocument && fDocument != refNode) {
                    throw new DOMException(
                            DOMException.WRONG_DOCUMENT_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "WRONG_DOCUMENT_ERR", null));
                }
            }
            fEndContainer = refNode.ParentNode;
            int i = 0;
            for (Node n = refNode; n!=null; n = n.PreviousSibling) {
                i++;
            }
            fEndOffset = i-1;

            // If one boundary-point of a Range is set to have a root container
            // other
            // than the current one for the Range, the Range should be collapsed to
            // the new position.
            // The start position of a Range should never be after the end position.
            if (CommonAncestorContainer == null
                    || (fStartContainer == fEndContainer && fEndOffset < fStartOffset)) {
                Collapse(false);
            }
        }

        public virtual void SetEndAfter(Node refNode)
        {
            if (fDocument.errorChecking) {
                if( fDetach) {
                    throw new DOMException(
                            DOMException.INVALID_STATE_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
                }
                if ( !HasLegalRootContainer(refNode) ||
                        !IsLegalContainedNode(refNode)) {
                    throw new RangeExceptionImpl(
                            RangeException.INVALID_NODE_TYPE_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_NODE_TYPE_ERR", null));
                }
                if ( fDocument != refNode.OwnerDocument && fDocument != refNode) {
                    throw new DOMException(
                            DOMException.WRONG_DOCUMENT_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "WRONG_DOCUMENT_ERR", null));
                }
            }
            fEndContainer = refNode.ParentNode;
            int i = 0;
            for (Node n = refNode; n!=null; n = n.PreviousSibling) {
                i++;
            }
            fEndOffset = i;

            // If one boundary-point of a Range is set to have a root container
            // other
            // than the current one for the Range, the Range should be collapsed to
            // the new position.
            // The start position of a Range should never be after the end position.
            if (CommonAncestorContainer == null
                    || (fStartContainer == fEndContainer && fEndOffset < fStartOffset)) {
                Collapse(false);
            }
        }

        public virtual void Collapse(bool toStart)
        {

            if( fDetach) {
                throw new DOMException(
                DOMException.INVALID_STATE_ERR,
                    DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
            }

            if (toStart) {
                fEndContainer = fStartContainer;
                fEndOffset = fStartOffset;
            } else {
                fStartContainer = fEndContainer;
                fStartOffset = fEndOffset;
            }
        }

        public virtual void SelectNode(Node refNode)
        {
            if (fDocument.errorChecking) {
                if (fDetach) {
                    throw new DOMException(
                            DOMException.INVALID_STATE_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
                }
                if ( !IsLegalContainer( refNode.ParentNode ) ||
                        !IsLegalContainedNode( refNode ) ) {
                    throw new RangeExceptionImpl(
                            RangeException.INVALID_NODE_TYPE_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_NODE_TYPE_ERR", null));
                }
                if ( fDocument != refNode.OwnerDocument && fDocument != refNode) {
                    throw new DOMException(
                            DOMException.WRONG_DOCUMENT_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "WRONG_DOCUMENT_ERR", null));
                }
            }
            Node parent = refNode.ParentNode;
            if (parent != null ) // REVIST: what to do if it IS null?
            {
                fStartContainer = parent;
                fEndContainer = parent;
                int i = 0;
                for (Node n = refNode; n!=null; n = n.PreviousSibling) {
                    i++;
                }
                fStartOffset = i-1;
                fEndOffset = fStartOffset+1;
            }
        }

        public virtual void SelectNodeContents(Node refNode)
        {
            if (fDocument.errorChecking) {
                if( fDetach) {
                    throw new DOMException(
                            DOMException.INVALID_STATE_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
                }
                if ( !IsLegalContainer(refNode)) {
                    throw new RangeExceptionImpl(
                            RangeException.INVALID_NODE_TYPE_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_NODE_TYPE_ERR", null));
                }
                if ( fDocument != refNode.OwnerDocument && fDocument != refNode) {
                    throw new DOMException(
                            DOMException.WRONG_DOCUMENT_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "WRONG_DOCUMENT_ERR", null));
                }
            }
            fStartContainer = refNode;
            fEndContainer = refNode;
            Node first = refNode.FirstChild;
            fStartOffset = 0;
            if (first == null) {
                fEndOffset = 0;
            } else {
                int i = 0;
                for (Node n = first; n!=null; n = n.NextSibling) {
                    i++;
                }
                fEndOffset = i;
            }
        }

        public virtual short CompareBoundaryPoints(short how, Range sourceRange)
        {
            if (fDocument.errorChecking) {
                if( fDetach) {
                    throw new DOMException(
                            DOMException.INVALID_STATE_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
                }
                // WRONG_DOCUMENT_ERR: Raised if the two Ranges are not in the same Document or DocumentFragment.
                if ((fDocument != sourceRange.StartContainer.OwnerDocument
                        && fDocument != sourceRange.StartContainer
                        && sourceRange.StartContainer != null)
                        || (fDocument != sourceRange.EndContainer.OwnerDocument
                                && fDocument != sourceRange.EndContainer
                                && sourceRange.StartContainer != null)) {
                    throw new DOMException(DOMException.WRONG_DOCUMENT_ERR,
                            DOMMessageFormatter.FormatMessage( DOMMessageFormatter.DOM_DOMAIN, "WRONG_DOCUMENT_ERR", null));
                }
            }

            Node endPointA;
            Node endPointB;
            int offsetA;
            int offsetB;

            if (how == START_TO_START) {
                endPointA = sourceRange.StartContainer;
                endPointB = fStartContainer;
                offsetA = sourceRange.StartOffset;
                offsetB = fStartOffset;
            } else
            if (how == START_TO_END) {
                endPointA = sourceRange.StartContainer;
                endPointB = fEndContainer;
                offsetA = sourceRange.StartOffset;
                offsetB = fEndOffset;
            } else
            if (how == END_TO_START) {
                endPointA = sourceRange.EndContainer;
                endPointB = fStartContainer;
                offsetA = sourceRange.EndOffset;
                offsetB = fStartOffset;
            } else {
                endPointA = sourceRange.EndContainer;
                endPointB = fEndContainer;
                offsetA = sourceRange.EndOffset;
                offsetB = fEndOffset;
            }

            // The DOM Spec outlines four cases that need to be tested
            // to compare two range boundary points:
            //   case 1: same container
            //   case 2: Child C of container A is ancestor of B
            //   case 3: Child C of container B is ancestor of A
            //   case 4: preorder traversal of context tree.

            // case 1: same container
            if (endPointA == endPointB) {
                if (offsetA < offsetB) return 1;
                if (offsetA == offsetB) return 0;
                return -1;
            }
            // case 2: Child C of container A is ancestor of B
            // This can be quickly tested by walking the parent chain of B
            for ( Node c = endPointB, p = c.ParentNode;
                 p != null;
                 c = p, p = p.ParentNode)
            {
                if (p == endPointA) {
                    int index = IndexOf(c, endPointA);
                    if (offsetA <= index) return 1;
                    return -1;
                }
            }

            // case 3: Child C of container B is ancestor of A
            // This can be quickly tested by walking the parent chain of A
            for ( Node c = endPointA, p = c.ParentNode;
                 p != null;
                 c = p, p = p.ParentNode)
            {
                if (p == endPointB) {
                    int index = IndexOf(c, endPointB);
                    if (index < offsetB) return 1;
                    return -1;
                }
            }

            // case 4: preorder traversal of context tree.
            // Instead of literally walking the context tree in pre-order,
            // we use relative node depth walking which is usually faster

            int depthDiff = 0;
            for ( Node n = endPointA; n != null; n = n.ParentNode )
                depthDiff++;
            for ( Node n = endPointB; n != null; n = n.ParentNode )
                depthDiff--;
            while (depthDiff > 0) {
                endPointA = endPointA.ParentNode;
                depthDiff--;
            }
            while (depthDiff < 0) {
                endPointB = endPointB.ParentNode;
                depthDiff++;
            }
            for (Node pA = endPointA.ParentNode,
                 pB = endPointB.ParentNode;
                 pA != pB;
                 pA = pA.ParentNode, pB = pB.ParentNode )
            {
                endPointA = pA;
                endPointB = pB;
            }
            for ( Node n = endPointA.NextSibling;
                 n != null;
                 n = n.NextSibling )
            {
                if (n == endPointB) {
                    return 1;
                }
            }
            return -1;
        }

        public virtual void DeleteContents()
        {
            TraverseContents(DELETE_CONTENTS);
        }

        public virtual DocumentFragment ExtractContents()
        {
            return TraverseContents(EXTRACT_CONTENTS);
        }

        public virtual DocumentFragment CloneContents()
        {
            return TraverseContents(CLONE_CONTENTS);
        }

        public virtual void InsertNode(Node newNode)
        {
            if ( newNode == null ) return; //throw exception?

            int type = newNode.NodeType;

            if (fDocument.errorChecking) {
                if (fDetach) {
                    throw new DOMException(
                            DOMException.INVALID_STATE_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
                }
                if ( fDocument != newNode.OwnerDocument ) {
                    throw new DOMException(DOMException.WRONG_DOCUMENT_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "WRONG_DOCUMENT_ERR", null));
                }

                if (type == NodeConstants.ATTRIBUTE_NODE
                        || type == NodeConstants.ENTITY_NODE
                        || type == NodeConstants.NOTATION_NODE
                        || type == NodeConstants.DOCUMENT_NODE)
                {
                    throw new RangeExceptionImpl(
                            RangeException.INVALID_NODE_TYPE_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_NODE_TYPE_ERR", null));
                }
            }
            Node cloneCurrent;
            Node current;
            int currentChildren = 0;
            fInsertedFromRange = true;

            //boolean MULTIPLE_MODE = false;
            if (fStartContainer.NodeType == NodeConstants.TEXT_NODE) {

                Node parent = fStartContainer.ParentNode;
                currentChildren = parent.ChildNodes.Length; //holds number of kids before insertion
                // split text node: results is 3 nodes..
                cloneCurrent = fStartContainer.CloneNode(false);
                ((TextImpl)cloneCurrent).SetNodeValueInternal(
                        (cloneCurrent.NodeValue).Substring(fStartOffset));
                ((TextImpl)fStartContainer).SetNodeValueInternal(
                        (fStartContainer.NodeValue).Substring(0, fStartOffset));
                Node next = fStartContainer.NextSibling;
                if (next != null) {
                        if (parent !=  null) {
                            parent.InsertBefore(newNode, next);
                            parent.InsertBefore(cloneCurrent, next);
                        }
                } else {
                        if (parent != null) {
                            parent.AppendChild(newNode);
                            parent.AppendChild(cloneCurrent);
                        }
                }
                 //update ranges after the insertion
                 if ( fEndContainer == fStartContainer) {
                      fEndContainer = cloneCurrent; //endContainer is the new Node created
                      fEndOffset -= fStartOffset;
                 }
                 else if ( fEndContainer == parent ) {    //endContainer was not a text Node.
                      //endOffset + = number_of_children_added
                       fEndOffset += (parent.ChildNodes.Length - currentChildren);
                 }

                 // signal other Ranges to update their start/end containers/offsets
                 SignalSplitData(fStartContainer, cloneCurrent, fStartOffset);


            } else { // ! TEXT_NODE
                if ( fEndContainer == fStartContainer )      //need to remember number of kids
                    currentChildren= fEndContainer.ChildNodes.Length;

                current = fStartContainer.FirstChild;
                int i = 0;
                for(i = 0; i < fStartOffset && current != null; i++) {
                    current=current.NextSibling;
                }
                if (current != null) {
                    fStartContainer.InsertBefore(newNode, current);
                } else {
                    fStartContainer.AppendChild(newNode);
                }
                //update fEndOffset. ex:<body><p/></body>. Range(start;end): body,0; body,1
                // insert <h1>: <body></h1><p/></body>. Range(start;end): body,0; body,2
                if ( fEndContainer == fStartContainer && fEndOffset != 0 ) {     //update fEndOffset if not 0
                    fEndOffset += (fEndContainer.ChildNodes.Length - currentChildren);
                }
            }
            fInsertedFromRange = false;
        }

        public virtual void SurroundContents(Node newParent)
        {
            if (newParent==null) return;
            int type = newParent.NodeType;

            if (fDocument.errorChecking) {
                if (fDetach) {
                    throw new DOMException(
                            DOMException.INVALID_STATE_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
                }
                if (type == NodeConstants.ATTRIBUTE_NODE
                        || type == NodeConstants.ENTITY_NODE
                        || type == NodeConstants.NOTATION_NODE
                        || type == NodeConstants.DOCUMENT_TYPE_NODE
                        || type == NodeConstants.DOCUMENT_NODE
                        || type == NodeConstants.DOCUMENT_FRAGMENT_NODE)
                {
                    throw new RangeExceptionImpl(
                            RangeException.INVALID_NODE_TYPE_ERR,
                            DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_NODE_TYPE_ERR", null));
                }
            }

            Node realStart = fStartContainer;
            Node realEnd = fEndContainer;
            if (fStartContainer.NodeType == NodeConstants.TEXT_NODE) {
                realStart = fStartContainer.ParentNode;
            }
            if (fEndContainer.NodeType == NodeConstants.TEXT_NODE) {
                realEnd = fEndContainer.ParentNode;
            }

            if (realStart != realEnd) {
                throw new RangeExceptionImpl(
                RangeException.BAD_BOUNDARYPOINTS_ERR,
                    DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "BAD_BOUNDARYPOINTS_ERR", null));
            }

            DocumentFragment frag = ExtractContents();
            InsertNode(newParent);
            newParent.AppendChild(frag);
            SelectNode(newParent);
        }

        public virtual Range CloneRange()
        {
            if( fDetach) {
                throw new DOMException(
                DOMException.INVALID_STATE_ERR,
                    DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
            }

            Range range = fDocument.CreateRange();
            range.SetStart(fStartContainer, fStartOffset);
            range.SetEnd(fEndContainer, fEndOffset);
            return range;
        }

        public override string ToString()
        {
            if( fDetach) {
                throw new DOMException(
                DOMException.INVALID_STATE_ERR,
                    DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
            }

            Node node = fStartContainer;
            Node stopNode = fEndContainer;
            StringBuilder sb = new StringBuilder();
            if (fStartContainer.NodeType == NodeConstants.TEXT_NODE
             || fStartContainer.NodeType == NodeConstants.CDATA_SECTION_NODE
            ) {
                if (fStartContainer == fEndContainer) {
                    sb.Append(fStartContainer.NodeValue.Substring(fStartOffset, fEndOffset - fStartOffset));
                    return sb.ToString();
                }
                sb.Append(fStartContainer.NodeValue.Substring(fStartOffset));
                node=NextNode(node,true); //fEndContainer!=fStartContainer

            }
            else {  //fStartContainer is not a TextNode
                node=node.FirstChild;
                if (fStartOffset>0) { //find a first node within a range, specified by fStartOffset
                   int counter=0;
                   while (counter<fStartOffset && node!=null) {
                       node=node.NextSibling;
                       counter++;
                   }
                }
                if (node == null) {
                       node = NextNode(fStartContainer,false);
                }
            }
            if ( fEndContainer.NodeType!= NodeConstants.TEXT_NODE &&
                 fEndContainer.NodeType!= NodeConstants.CDATA_SECTION_NODE ){
                 int i=fEndOffset;
                 stopNode = fEndContainer.FirstChild;
                 while( i>0 && stopNode!=null ){
                     --i;
                     stopNode = stopNode.NextSibling;
                 }
                 if ( stopNode == null )
                     stopNode = NextNode( fEndContainer, false );
             }
             while (node != stopNode) {  //look into all kids of the Range
                 if (node == null) break;
                 if (node.NodeType == NodeConstants.TEXT_NODE
                 ||  node.NodeType == NodeConstants.CDATA_SECTION_NODE) {
                     sb.Append(node.NodeValue);
                 }

                 node = NextNode(node, true);
             }

            if (fEndContainer.NodeType == NodeConstants.TEXT_NODE
             || fEndContainer.NodeType == NodeConstants.CDATA_SECTION_NODE) {
                sb.Append(fEndContainer.NodeValue.Substring(0, fEndOffset));
            }
            return sb.ToString();
        }

        public virtual void Detach()
        {
            if( fDetach) {
                throw new DOMException(
                DOMException.INVALID_STATE_ERR,
                    DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
            }
            fDetach = true;
            fDocument.RemoveRange(this);
        }

        //
        // Mutation functions
        //
        /// <summary>
        /// Signal other Ranges to update their start/end
        ///  containers/offsets. The data has already been split
        ///  into the two Nodes.
        /// </summary>
        internal virtual void SignalSplitData(Node node, Node newNode, int offset)
        {
            fSplitNode = node;
            // notify document
            fDocument.SplitData(node, newNode, offset);
            fSplitNode = null;
        }

        /// <summary>
        /// Fix up this Range if another Range has split a Text Node
        ///  into 2 Nodes.
        /// </summary>
        internal virtual void ReceiveSplitData(Node node, Node newNode, int offset)
        {
            if (node == null || newNode == null) return;
            if (fSplitNode == node) return;

            if (node == fStartContainer
            && fStartContainer.NodeType == NodeConstants.TEXT_NODE) {
                if (fStartOffset > offset) {
                    fStartOffset = fStartOffset - offset;
                    fStartContainer = newNode;
                }
            }
            if (node == fEndContainer
            && fEndContainer.NodeType == NodeConstants.TEXT_NODE) {
                if (fEndOffset > offset) {
                    fEndOffset = fEndOffset-offset;
                    fEndContainer = newNode;
                }
            }
        }

        /// <summary>
        /// This function inserts text into a Node and invokes
        ///  a method to fix-up all other Ranges.
        /// </summary>
        internal virtual void DeleteData(CharacterData node, int offset, int count)
        {
            fDeleteNode = node;
            node.DeleteData( offset,  count);
            fDeleteNode = null;
        }

        /// <summary>
        /// This function is called from DOM.
        ///  The  text has already beeen inserted.
        ///  Fix-up any offsets.
        /// </summary>
        internal virtual void ReceiveDeletedText(CharacterDataImpl node, int offset, int count)
        {
            if (node == null) return;
            if (fDeleteNode == node) return;
            if (node == fStartContainer) {
                if (fStartOffset > offset + count) {
                    fStartOffset = offset + (fStartOffset - (offset + count));
                }
                else if (fStartOffset > offset) {
                    fStartOffset = offset;
                }
            }
            if (node == fEndContainer) {
                if (fEndOffset > offset + count) {
                    fEndOffset = offset + (fEndOffset - (offset + count));
                }
                else if (fEndOffset > offset) {
                    fEndOffset = offset;
                }
            }
        }

        /// <summary>
        /// This function inserts text into a Node and invokes
        ///  a method to fix-up all other Ranges.
        /// </summary>
        internal virtual void InsertData(CharacterData node, int index, string insert)
        {
            fInsertNode = node;
            node.InsertData( index,  insert);
            fInsertNode = null;
        }

        /// <summary>
        /// This function is called from DOM.
        ///  The text has already beeen inserted.
        ///  Fix-up any offsets.
        /// </summary>
        internal virtual void ReceiveInsertedText(CharacterDataImpl node, int index, int len)
        {
            if (node == null) return;
            if (fInsertNode == node) return;
            if (node == fStartContainer) {
                if (index < fStartOffset) {
                    fStartOffset = fStartOffset + len;
                }
            }
            if (node == fEndContainer) {
                if (index < fEndOffset) {
                    fEndOffset = fEndOffset + len;
                }
            }
        }

        /// <summary>
        /// This function is called from DOM.
        ///  The text has already beeen replaced.
        ///  Fix-up any offsets.
        /// </summary>
        internal virtual void ReceiveReplacedText(CharacterDataImpl node)
        {
            if (node == null) return;
            if (node == fStartContainer) {
                fStartOffset = 0;
            }
            if (node == fEndContainer) {
                fEndOffset = 0;
            }
        }

        /// <summary>
        /// This function is called from the DOM.
        ///  This node has already been inserted into the DOM.
        ///  Fix-up any offsets.
        /// </summary>
        public virtual void InsertedNodeFromDOM(Node node)
        {
            if (node == null) return;
            if (fInsertNode == node) return;
            if (fInsertedFromRange) return; // Offsets are adjusted in Range.insertNode

            Node parent = node.ParentNode;

            if (parent == fStartContainer) {
                int index = IndexOf(node, fStartContainer);
                if (index < fStartOffset) {
                    fStartOffset++;
                }
            }

            if (parent == fEndContainer) {
                int index = IndexOf(node, fEndContainer);
                if (index < fEndOffset) {
                    fEndOffset++;
                }
            }
        }

        /// <summary>
        /// This function is called within Range
        ///  instead of Node.removeChild,
        ///  so that the range can remember that it is actively
        ///  removing this child.
        /// </summary>
        private Node fRemoveChild = null;

        internal virtual Node RemoveChild(Node parent, Node child)
        {
            fRemoveChild = child;
            Node n = parent.RemoveChild(child);
            fRemoveChild = null;
            return n;
        }

        /// <summary>
        /// This function must be called by the DOM _BEFORE_
        ///  a node is deleted, because at that time it is
        ///  connected in the DOM tree, which we depend on.
        /// </summary>
        internal virtual void RemoveNode(Node node)
        {
            if (node == null) return;
            if (fRemoveChild == node) return;

            Node parent = node.ParentNode;

            if (parent == fStartContainer) {
                int index = IndexOf(node, fStartContainer);
                if (index < fStartOffset) {
                    fStartOffset--;
                }
            }

            if (parent == fEndContainer) {
                int index = IndexOf(node, fEndContainer);
                if (index < fEndOffset) {
                    fEndOffset--;
                }
            }
            //startContainer or endContainer or both is/are the ancestor(s) of the Node to be deleted
            if (parent != fStartContainer
            ||  parent != fEndContainer) {
                if (IsAncestorOf(node, fStartContainer)) {
                    fStartContainer = parent;
                    fStartOffset = IndexOf( node, parent);
                }
                if (IsAncestorOf(node, fEndContainer)) {
                    fEndContainer = parent;
                    fEndOffset = IndexOf( node, parent);
                }
            }
        }

        //
        // Utility functions.
        //
        
        // parameters for traverseContents(int)
        //REVIST: use boolean, since there are only 2 now...
        internal const int EXTRACT_CONTENTS = 1;

        internal const int CLONE_CONTENTS = 2;

        internal const int DELETE_CONTENTS = 3;

        /// <summary>
        /// This is the master routine invoked to visit the nodes
        /// selected by this range.  For each such node, different
        /// actions are taken depending on the value of the
        /// <c>how</c> argument.
        /// </summary>
        /// <param name="how">
        /// Specifies what type of traversal is being
        ///               requested (extract, clone, or delete).
        ///               Legal values for this argument are:
        ///
        ///               <ol>
        ///               <li><c>EXTRACT_CONTENTS</c> - will produce
        ///               a document fragment containing the range's content.
        ///               Partially selected nodes are copied, but fully
        ///               selected nodes are moved.
        ///
        ///               <li><c>CLONE_CONTENTS</c> - will leave the
        ///               context tree of the range undisturbed, but sill
        ///               produced cloned content in a document fragment
        ///
        ///               <li><c>DELETE_CONTENTS</c> - will delete from
        ///               the context tree of the range, all fully selected
        ///               nodes.
        ///               </ol>
        /// </param>
        /// <returns>
        /// Returns a document fragment containing any
        ///         copied or extracted nodes.  If the <c>how</c>
        ///         parameter was <c>DELETE_CONTENTS</c>, the
        ///         return value is null.
        /// </returns>
        private DocumentFragment TraverseContents(int how)
        {
            if (fStartContainer == null || fEndContainer == null) {
                return null; // REVIST: Throw exception?
            }

            //Check for a detached range.
            if( fDetach) {
                throw new DOMException(
                    DOMException.INVALID_STATE_ERR,
                    DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
            }

            /*
              Traversal is accomplished by first determining the
              relationship between the endpoints of the range.
              For each of four significant relationships, we will
              delegate the traversal call to a method that
              can make appropriate assumptions.
             */

            // case 1: same container
            if ( fStartContainer == fEndContainer )
                return TraverseSameContainer( how );


            // case 2: Child C of start container is ancestor of end container
            // This can be quickly tested by walking the parent chain of
            // end container
            int endContainerDepth = 0;
            for ( Node c = fEndContainer, p = c.ParentNode;
                 p != null;
                 c = p, p = p.ParentNode)
            {
                if (p == fStartContainer)
                    return TraverseCommonStartContainer( c, how );
                ++endContainerDepth;
            }

            // case 3: Child C of container B is ancestor of A
            // This can be quickly tested by walking the parent chain of A
            int startContainerDepth = 0;
            for ( Node c = fStartContainer, p = c.ParentNode;
                 p != null;
                 c = p, p = p.ParentNode)
            {
                if (p == fEndContainer)
                    return TraverseCommonEndContainer( c, how );
                ++startContainerDepth;
            }

            // case 4: There is a common ancestor container.  Find the
            // ancestor siblings that are children of that container.
            int depthDiff = startContainerDepth - endContainerDepth;

            Node startNode = fStartContainer;
            while (depthDiff > 0) {
                startNode = startNode.ParentNode;
                depthDiff--;
            }

            Node endNode = fEndContainer;
            while (depthDiff < 0) {
                endNode = endNode.ParentNode;
                depthDiff++;
            }

            // ascend the ancestor hierarchy until we have a common parent.
            for( Node sp = startNode.ParentNode, ep = endNode.ParentNode;
                 sp!=ep;
                 sp = sp.ParentNode, ep = ep.ParentNode )
            {
                startNode = sp;
                endNode = ep;
            }
            return TraverseCommonAncestors( startNode, endNode, how );
        }

        /// <summary>
        /// Visits the nodes selected by this range when we know
        /// a-priori that the start and end containers are the same.
        /// This method is invoked by the generic <c>traverse</c>
        /// method.
        /// </summary>
        /// <param name="how">
        /// Specifies what type of traversal is being
        ///               requested (extract, clone, or delete).
        ///               Legal values for this argument are:
        ///
        ///               <ol>
        ///               <li><c>EXTRACT_CONTENTS</c> - will produce
        ///               a document fragment containing the range's content.
        ///               Partially selected nodes are copied, but fully
        ///               selected nodes are moved.
        ///
        ///               <li><c>CLONE_CONTENTS</c> - will leave the
        ///               context tree of the range undisturbed, but sill
        ///               produced cloned content in a document fragment
        ///
        ///               <li><c>DELETE_CONTENTS</c> - will delete from
        ///               the context tree of the range, all fully selected
        ///               nodes.
        ///               </ol>
        /// </param>
        /// <returns>
        /// Returns a document fragment containing any
        ///         copied or extracted nodes.  If the <c>how</c>
        ///         parameter was <c>DELETE_CONTENTS</c>, the
        ///         return value is null.
        /// </returns>
        private DocumentFragment TraverseSameContainer(int how)
        {
            DocumentFragment frag = null;
            if (how != DELETE_CONTENTS) {
                frag = fDocument.CreateDocumentFragment();
            }

            // If selection is empty, just return the fragment
            if (fStartOffset == fEndOffset) {
                return frag;
            }

            // Text, CDATASection, Comment and ProcessingInstruction nodes need special case handling
            short nodeType = fStartContainer.NodeType;
            if (nodeType == NodeConstants.TEXT_NODE ||
                nodeType == NodeConstants.CDATA_SECTION_NODE ||
                nodeType == NodeConstants.COMMENT_NODE ||
                nodeType == NodeConstants.PROCESSING_INSTRUCTION_NODE) {
                // get the substring
                string s = fStartContainer.NodeValue;
                string sub = s.Substring(fStartOffset, fEndOffset - fStartOffset);

                // set the original text node to its new value
                if (how != CLONE_CONTENTS) {
                    ((CharacterDataImpl)fStartContainer).DeleteData(fStartOffset,
                         fEndOffset-fStartOffset);
                    // Nothing is partially selected, so collapse to start point
                    Collapse(true);
                }
                if (how == DELETE_CONTENTS) {
                    return null;
                }
                if (nodeType == NodeConstants.TEXT_NODE) {
                    frag.AppendChild(fDocument.CreateTextNode(sub));
                }
                else if (nodeType == NodeConstants.CDATA_SECTION_NODE) {
                    frag.AppendChild(fDocument.CreateCDATASection(sub));
                }
                else if (nodeType == NodeConstants.COMMENT_NODE) {
                    frag.AppendChild(fDocument.CreateComment(sub));
                }
                else { // nodeType == Node.PROCESSING_INSTRUCTION_NODE
                    frag.AppendChild(fDocument.CreateProcessingInstruction(fStartContainer.NodeName, sub));
                }
                return frag;
            }

            // Copy nodes between the start/end offsets.
            Node n = GetSelectedNode( fStartContainer, fStartOffset );
            int cnt = fEndOffset - fStartOffset;
            while( cnt > 0 ) {
                Node sibling = n.NextSibling;
                Node xferNode = TraverseFullySelected( n, how );
                if ( frag!=null )
                    frag.AppendChild( xferNode );
                --cnt;
                n = sibling;
            }

            // Nothing is partially selected, so collapse to start point
            if (how != CLONE_CONTENTS) {
                Collapse(true);
            }
            return frag;
        }

        /// <summary>
        /// Visits the nodes selected by this range when we know
        /// a-priori that the start and end containers are not the
        /// same, but the start container is an ancestor of the
        /// end container. This method is invoked by the generic
        /// <c>traverse</c> method.
        /// </summary>
        /// <param name="endAncestor">
        /// The ancestor of the end container that is a direct child
        ///               of the start container.
        /// </param>
        /// <param name="how">
        /// Specifies what type of traversal is being
        ///               requested (extract, clone, or delete).
        ///               Legal values for this argument are:
        ///
        ///               <ol>
        ///               <li><c>EXTRACT_CONTENTS</c> - will produce
        ///               a document fragment containing the range's content.
        ///               Partially selected nodes are copied, but fully
        ///               selected nodes are moved.
        ///
        ///               <li><c>CLONE_CONTENTS</c> - will leave the
        ///               context tree of the range undisturbed, but sill
        ///               produced cloned content in a document fragment
        ///
        ///               <li><c>DELETE_CONTENTS</c> - will delete from
        ///               the context tree of the range, all fully selected
        ///               nodes.
        ///               </ol>
        /// </param>
        /// <returns>
        /// Returns a document fragment containing any
        ///         copied or extracted nodes.  If the <c>how</c>
        ///         parameter was <c>DELETE_CONTENTS</c>, the
        ///         return value is null.
        /// </returns>
        private DocumentFragment TraverseCommonStartContainer(Node endAncestor, int how)
        {
            DocumentFragment frag = null;
            if ( how!=DELETE_CONTENTS)
                frag = fDocument.CreateDocumentFragment();
            Node n = TraverseRightBoundary( endAncestor, how );
            if ( frag!=null )
                frag.AppendChild( n );

            int endIdx = IndexOf( endAncestor, fStartContainer );
            int cnt = endIdx - fStartOffset;
            if ( cnt <=0 )
            {
                // Collapse to just before the endAncestor, which
                // is partially selected.
                if ( how != CLONE_CONTENTS )
                {
                    SetEndBefore( endAncestor );
                    Collapse( false );
                }
                return frag;
            }

            n = endAncestor.PreviousSibling;
            while( cnt > 0 )
            {
                Node sibling = n.PreviousSibling;
                Node xferNode = TraverseFullySelected( n, how );
                if ( frag!=null )
                    frag.InsertBefore( xferNode, frag.FirstChild );
                --cnt;
                n = sibling;
            }
            // Collapse to just before the endAncestor, which
            // is partially selected.
            if ( how != CLONE_CONTENTS )
            {
                SetEndBefore( endAncestor );
                Collapse( false );
            }
            return frag;
        }

        /// <summary>
        /// Visits the nodes selected by this range when we know
        /// a-priori that the start and end containers are not the
        /// same, but the end container is an ancestor of the
        /// start container. This method is invoked by the generic
        /// <c>traverse</c> method.
        /// </summary>
        /// <param name="startAncestor">
        /// The ancestor of the start container that is a direct
        ///               child of the end container.
        /// </param>
        /// <param name="how">
        /// Specifies what type of traversal is being
        ///               requested (extract, clone, or delete).
        ///               Legal values for this argument are:
        ///
        ///               <ol>
        ///               <li><c>EXTRACT_CONTENTS</c> - will produce
        ///               a document fragment containing the range's content.
        ///               Partially selected nodes are copied, but fully
        ///               selected nodes are moved.
        ///
        ///               <li><c>CLONE_CONTENTS</c> - will leave the
        ///               context tree of the range undisturbed, but sill
        ///               produced cloned content in a document fragment
        ///
        ///               <li><c>DELETE_CONTENTS</c> - will delete from
        ///               the context tree of the range, all fully selected
        ///               nodes.
        ///               </ol>
        /// </param>
        /// <returns>
        /// Returns a document fragment containing any
        ///         copied or extracted nodes.  If the <c>how</c>
        ///         parameter was <c>DELETE_CONTENTS</c>, the
        ///         return value is null.
        /// </returns>
        private DocumentFragment TraverseCommonEndContainer(Node startAncestor, int how)
        {
            DocumentFragment frag = null;
            if ( how!=DELETE_CONTENTS)
                frag = fDocument.CreateDocumentFragment();
            Node n = TraverseLeftBoundary( startAncestor, how );
            if ( frag!=null )
                frag.AppendChild( n );
            int startIdx = IndexOf( startAncestor, fEndContainer );
            ++startIdx;  // Because we already traversed it....

            int cnt = fEndOffset - startIdx;
            n = startAncestor.NextSibling;
            while( cnt > 0 )
            {
                Node sibling = n.NextSibling;
                Node xferNode = TraverseFullySelected( n, how );
                if ( frag!=null )
                    frag.AppendChild( xferNode );
                --cnt;
                n = sibling;
            }

            if ( how != CLONE_CONTENTS )
            {
                SetStartAfter( startAncestor );
                Collapse( true );
            }

            return frag;
        }

        /// <summary>
        /// Visits the nodes selected by this range when we know
        /// a-priori that the start and end containers are not
        /// the same, and we also know that neither the start
        /// nor end container is an ancestor of the other.
        /// This method is invoked by
        /// the generic <c>traverse</c> method.
        /// </summary>
        /// <param name="startAncestor">
        /// Given a common ancestor of the start and end containers,
        ///               this parameter is the ancestor (or self) of the start
        ///               container that is a direct child of the common ancestor.
        /// </param>
        /// <param name="endAncestor">
        /// Given a common ancestor of the start and end containers,
        ///               this parameter is the ancestor (or self) of the end
        ///               container that is a direct child of the common ancestor.
        /// </param>
        /// <param name="how">
        /// Specifies what type of traversal is being
        ///               requested (extract, clone, or delete).
        ///               Legal values for this argument are:
        ///
        ///               <ol>
        ///               <li><c>EXTRACT_CONTENTS</c> - will produce
        ///               a document fragment containing the range's content.
        ///               Partially selected nodes are copied, but fully
        ///               selected nodes are moved.
        ///
        ///               <li><c>CLONE_CONTENTS</c> - will leave the
        ///               context tree of the range undisturbed, but sill
        ///               produced cloned content in a document fragment
        ///
        ///               <li><c>DELETE_CONTENTS</c> - will delete from
        ///               the context tree of the range, all fully selected
        ///               nodes.
        ///               </ol>
        /// </param>
        /// <returns>
        /// Returns a document fragment containing any
        ///         copied or extracted nodes.  If the <c>how</c>
        ///         parameter was <c>DELETE_CONTENTS</c>, the
        ///         return value is null.
        /// </returns>
        private DocumentFragment TraverseCommonAncestors(Node startAncestor, Node endAncestor, int how)
        {
            DocumentFragment frag = null;
            if ( how!=DELETE_CONTENTS)
                frag = fDocument.CreateDocumentFragment();

            Node n = TraverseLeftBoundary( startAncestor, how );
            if ( frag!=null )
                frag.AppendChild( n );

            Node commonParent = startAncestor.ParentNode;
            int startOffset = IndexOf( startAncestor, commonParent );
            int endOffset = IndexOf( endAncestor, commonParent );
            ++startOffset;

            int cnt = endOffset - startOffset;
            Node sibling = startAncestor.NextSibling;

            while( cnt > 0 )
            {
                Node nextSibling = sibling.NextSibling;
                n = TraverseFullySelected( sibling, how );
                if ( frag!=null )
                    frag.AppendChild( n );
                sibling = nextSibling;
                --cnt;
            }

            n = TraverseRightBoundary( endAncestor, how );
            if ( frag!=null )
                frag.AppendChild( n );

            if ( how != CLONE_CONTENTS )
            {
                SetStartAfter( startAncestor );
                Collapse( true );
            }
            return frag;
        }

        /// <summary>
        /// Traverses the "right boundary" of this range and
        /// operates on each "boundary node" according to the
        /// <c>how</c> parameter.  It is a-priori assumed
        /// by this method that the right boundary does
        /// not contain the range's start container.
        ///
        /// A "right boundary" is best visualized by thinking
        /// of a sample tree:<pre>
        ///                 A
        ///                /|\
        ///               / | \
        ///              /  |  \
        ///             B   C   D
        ///            /|\     /|\
        ///           E F G   H I J
        /// </pre>
        /// Imagine first a range that begins between the
        /// "E" and "F" nodes and ends between the
        /// "I" and "J" nodes.  The start container is
        /// "B" and the end container is "D".  Given this setup,
        /// the following applies:
        ///
        /// Partially Selected Nodes: B, D<br>
        /// Fully Selected Nodes: F, G, C, H, I
        ///
        /// The "right boundary" is the highest subtree node
        /// that contains the ending container.  The root of
        /// this subtree is always partially selected.
        ///
        /// In this example, the nodes that are traversed
        /// as "right boundary" nodes are: H, I, and D.
        /// </summary>
        /// <param name="root">The node that is the root of the "right boundary" subtree.</param>
        /// <param name="how">
        /// Specifies what type of traversal is being
        ///               requested (extract, clone, or delete).
        ///               Legal values for this argument are:
        ///
        ///               <ol>
        ///               <li><c>EXTRACT_CONTENTS</c> - will produce
        ///               a node containing the boundaries content.
        ///               Partially selected nodes are copied, but fully
        ///               selected nodes are moved.
        ///
        ///               <li><c>CLONE_CONTENTS</c> - will leave the
        ///               context tree of the range undisturbed, but will
        ///               produced cloned content.
        ///
        ///               <li><c>DELETE_CONTENTS</c> - will delete from
        ///               the context tree of the range, all fully selected
        ///               nodes within the boundary.
        ///               </ol>
        /// </param>
        /// <returns>
        /// Returns a node that is the result of visiting nodes.
        ///         If the traversal operation is
        ///         <c>DELETE_CONTENTS</c> the return value is null.
        /// </returns>
        private Node TraverseRightBoundary(Node root, int how)
        {
            Node next = GetSelectedNode( fEndContainer, fEndOffset-1 );
            bool isFullySelected = ( next!=fEndContainer );

            if ( next==root )
                return TraverseNode( next, isFullySelected, false, how );

            Node parent = next.ParentNode;
            Node clonedParent = TraverseNode( parent, false, false, how );

            while( parent!=null )
            {
                while( next!=null )
                {
                    Node prevSibling = next.PreviousSibling;
                    Node clonedChild =
                        TraverseNode( next, isFullySelected, false, how );
                    if ( how!=DELETE_CONTENTS )
                    {
                        clonedParent.InsertBefore(
                            clonedChild,
                            clonedParent.FirstChild
                        );
                    }
                    isFullySelected = true;
                    next = prevSibling;
                }
                if ( parent==root )
                    return clonedParent;

                next = parent.PreviousSibling;
                parent = parent.ParentNode;
                Node clonedGrandParent = TraverseNode( parent, false, false, how );
                if ( how!=DELETE_CONTENTS )
                    clonedGrandParent.AppendChild( clonedParent );
                clonedParent = clonedGrandParent;

            }

            // should never occur
            return null;
        }

        /// <summary>
        /// Traverses the "left boundary" of this range and
        /// operates on each "boundary node" according to the
        /// <c>how</c> parameter.  It is a-priori assumed
        /// by this method that the left boundary does
        /// not contain the range's end container.
        ///
        /// A "left boundary" is best visualized by thinking
        /// of a sample tree:<pre>
        ///
        ///                 A
        ///                /|\
        ///               / | \
        ///              /  |  \
        ///             B   C   D
        ///            /|\     /|\
        ///           E F G   H I J
        /// </pre>
        /// Imagine first a range that begins between the
        /// "E" and "F" nodes and ends between the
        /// "I" and "J" nodes.  The start container is
        /// "B" and the end container is "D".  Given this setup,
        /// the following applies:
        ///
        /// Partially Selected Nodes: B, D<br>
        /// Fully Selected Nodes: F, G, C, H, I
        ///
        /// The "left boundary" is the highest subtree node
        /// that contains the starting container.  The root of
        /// this subtree is always partially selected.
        ///
        /// In this example, the nodes that are traversed
        /// as "left boundary" nodes are: F, G, and B.
        /// </summary>
        /// <param name="root">The node that is the root of the "left boundary" subtree.</param>
        /// <param name="how">
        /// Specifies what type of traversal is being
        ///               requested (extract, clone, or delete).
        ///               Legal values for this argument are:
        ///
        ///               <ol>
        ///               <li><c>EXTRACT_CONTENTS</c> - will produce
        ///               a node containing the boundaries content.
        ///               Partially selected nodes are copied, but fully
        ///               selected nodes are moved.
        ///
        ///               <li><c>CLONE_CONTENTS</c> - will leave the
        ///               context tree of the range undisturbed, but will
        ///               produced cloned content.
        ///
        ///               <li><c>DELETE_CONTENTS</c> - will delete from
        ///               the context tree of the range, all fully selected
        ///               nodes within the boundary.
        ///               </ol>
        /// </param>
        /// <returns>
        /// Returns a node that is the result of visiting nodes.
        ///         If the traversal operation is
        ///         <c>DELETE_CONTENTS</c> the return value is null.
        /// </returns>
        private Node TraverseLeftBoundary(Node root, int how)
        {
            Node next = GetSelectedNode( StartContainer, StartOffset );
            bool isFullySelected = ( next!=StartContainer );

            if ( next==root )
                return TraverseNode( next, isFullySelected, true, how );

            Node parent = next.ParentNode;
            Node clonedParent = TraverseNode( parent, false, true, how );

            while( parent!=null )
            {
                while( next!=null )
                {
                    Node nextSibling = next.NextSibling;
                    Node clonedChild =
                        TraverseNode( next, isFullySelected, true, how );
                    if ( how!=DELETE_CONTENTS )
                        clonedParent.AppendChild(clonedChild);
                    isFullySelected = true;
                    next = nextSibling;
                }
                if ( parent==root )
                    return clonedParent;

                next = parent.NextSibling;
                parent = parent.ParentNode;
                Node clonedGrandParent = TraverseNode( parent, false, true, how );
                if ( how!=DELETE_CONTENTS )
                    clonedGrandParent.AppendChild( clonedParent );
                clonedParent = clonedGrandParent;

            }

            // should never occur
            return null;
        }

        /// <summary>
        /// Utility method for traversing a single node.
        /// Does not properly handle a text node containing both the
        /// start and end offsets.  Such nodes should
        /// have been previously detected and been routed to traverseCharacterDataNode.
        /// </summary>
        /// <param name="n">The node to be traversed.</param>
        /// <param name="isFullySelected">
        /// Set to true if the node is fully selected.  Should be
        ///               false otherwise.
        ///               Note that although the DOM 2 specification says that a
        ///               text node that is boththe start and end container is not
        ///               selected, we treat it here as if it were partially
        ///               selected.
        /// </param>
        /// <param name="isLeft">
        /// Is true if we are traversing the node as part of navigating
        ///               the "left boundary" of the range.  If this value is false,
        ///               it implies we are navigating the "right boundary" of the
        ///               range.
        /// </param>
        /// <param name="how">
        /// Specifies what type of traversal is being
        ///               requested (extract, clone, or delete).
        ///               Legal values for this argument are:
        ///
        ///               <ol>
        ///               <li><c>EXTRACT_CONTENTS</c> - will simply
        ///               return the original node.
        ///
        ///               <li><c>CLONE_CONTENTS</c> - will leave the
        ///               context tree of the range undisturbed, but will
        ///               return a cloned node.
        ///
        ///               <li><c>DELETE_CONTENTS</c> - will delete the
        ///               node from it's parent, but will return null.
        ///               </ol>
        /// </param>
        /// <returns>
        /// Returns a node that is the result of visiting the node.
        ///         If the traversal operation is
        ///         <c>DELETE_CONTENTS</c> the return value is null.
        /// </returns>
        private Node TraverseNode(Node n, bool isFullySelected, bool isLeft, int how)
        {
            if ( isFullySelected ) {
                return TraverseFullySelected( n, how );
            }
            short nodeType = n.NodeType;
            if (nodeType == NodeConstants.TEXT_NODE ||
                nodeType == NodeConstants.CDATA_SECTION_NODE ||
                nodeType == NodeConstants.COMMENT_NODE ||
                nodeType == NodeConstants.PROCESSING_INSTRUCTION_NODE) {
                return TraverseCharacterDataNode( n, isLeft, how );
            }
            return TraversePartiallySelected( n, how );
        }

        /// <summary>
        /// Utility method for traversing a single node when
        /// we know a-priori that the node if fully
        /// selected.
        /// </summary>
        /// <param name="n">The node to be traversed.</param>
        /// <param name="how">
        /// Specifies what type of traversal is being
        ///               requested (extract, clone, or delete).
        ///               Legal values for this argument are:
        ///
        ///               <ol>
        ///               <li><c>EXTRACT_CONTENTS</c> - will simply
        ///               return the original node.
        ///
        ///               <li><c>CLONE_CONTENTS</c> - will leave the
        ///               context tree of the range undisturbed, but will
        ///               return a cloned node.
        ///
        ///               <li><c>DELETE_CONTENTS</c> - will delete the
        ///               node from it's parent, but will return null.
        ///               </ol>
        /// </param>
        /// <returns>
        /// Returns a node that is the result of visiting the node.
        ///         If the traversal operation is
        ///         <c>DELETE_CONTENTS</c> the return value is null.
        /// </returns>
        private Node TraverseFullySelected(Node n, int how)
        {
            switch( how )
            {
            case CLONE_CONTENTS:
                return n.CloneNode( true );
            case EXTRACT_CONTENTS:
                if ( n.NodeType==NodeConstants.DOCUMENT_TYPE_NODE )
                {
                    // TBD: This should be a HIERARCHY_REQUEST_ERR
                    throw new DOMException(
                            DOMException.HIERARCHY_REQUEST_ERR,
                    DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "HIERARCHY_REQUEST_ERR", null));
                }
                return n;
            case DELETE_CONTENTS:
                n.ParentNode.RemoveChild(n);
                return null;
            }
            return null;
        }

        /// <summary>
        /// Utility method for traversing a single node when
        /// we know a-priori that the node if partially
        /// selected and is not a text node.
        /// </summary>
        /// <param name="n">The node to be traversed.</param>
        /// <param name="how">
        /// Specifies what type of traversal is being
        ///               requested (extract, clone, or delete).
        ///               Legal values for this argument are:
        ///
        ///               <ol>
        ///               <li><c>EXTRACT_CONTENTS</c> - will simply
        ///               return the original node.
        ///
        ///               <li><c>CLONE_CONTENTS</c> - will leave the
        ///               context tree of the range undisturbed, but will
        ///               return a cloned node.
        ///
        ///               <li><c>DELETE_CONTENTS</c> - will delete the
        ///               node from it's parent, but will return null.
        ///               </ol>
        /// </param>
        /// <returns>
        /// Returns a node that is the result of visiting the node.
        ///         If the traversal operation is
        ///         <c>DELETE_CONTENTS</c> the return value is null.
        /// </returns>
        private Node TraversePartiallySelected(Node n, int how)
        {
            switch( how )
            {
            case DELETE_CONTENTS:
                return null;
            case CLONE_CONTENTS:
            case EXTRACT_CONTENTS:
                return n.CloneNode( false );
            }
            return null;
        }

        /// <summary>
        /// Utility method for traversing a node containing character data
        /// (either a Text, CDATASection, Comment or ProcessingInstruction node)
        /// that we know a-priori to be on a left or right boundary of the range.
        /// This method does not properly handle text nodes that contain
        /// both the start and end points of the range.
        /// </summary>
        /// <param name="n">The node to be traversed.</param>
        /// <param name="isLeft">
        /// Is true if we are traversing the node as part of navigating
        ///               the "left boundary" of the range.  If this value is false,
        ///               it implies we are navigating the "right boundary" of the
        ///               range.
        /// </param>
        /// <param name="how">
        /// Specifies what type of traversal is being
        ///               requested (extract, clone, or delete).
        ///               Legal values for this argument are:
        ///
        ///               <ol>
        ///               <li><c>EXTRACT_CONTENTS</c> - will simply
        ///               return the original node.
        ///
        ///               <li><c>CLONE_CONTENTS</c> - will leave the
        ///               context tree of the range undisturbed, but will
        ///               return a cloned node.
        ///
        ///               <li><c>DELETE_CONTENTS</c> - will delete the
        ///               node from it's parent, but will return null.
        ///               </ol>
        /// </param>
        /// <returns>
        /// Returns a node that is the result of visiting the node.
        ///         If the traversal operation is
        ///         <c>DELETE_CONTENTS</c> the return value is null.
        /// </returns>
        private Node TraverseCharacterDataNode(Node n, bool isLeft, int how)
        {
            string txtValue = n.NodeValue;
            string newNodeValue;
            string oldNodeValue;

            if ( isLeft )
            {
                int offset = StartOffset;
                newNodeValue = txtValue.Substring(offset);
                oldNodeValue = txtValue.Substring(0, offset);
            }
            else
            {
                int offset = EndOffset;
                newNodeValue = txtValue.Substring(0, offset);
                oldNodeValue = txtValue.Substring(offset);
            }

            if ( how != CLONE_CONTENTS )
                n.NodeValue = oldNodeValue;
            if ( how==DELETE_CONTENTS )
                return null;
            Node newNode = n.CloneNode( false );
            newNode.NodeValue = newNodeValue;
            return newNode;
        }

        internal virtual void CheckIndex(Node refNode, int offset)
        {
            if (offset < 0) {
                throw new DOMException(
                    DOMException.INDEX_SIZE_ERR,
                    DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INDEX_SIZE_ERR", null));
            }

            int type = refNode.NodeType;

            // If the node contains text, ensure that the
            // offset of the range is <= to the length of the text
            if (type == NodeConstants.TEXT_NODE
                || type == NodeConstants.CDATA_SECTION_NODE
                || type == NodeConstants.COMMENT_NODE
                || type == NodeConstants.PROCESSING_INSTRUCTION_NODE) {
                if (offset > refNode.NodeValue.Length) {
                    throw new DOMException(DOMException.INDEX_SIZE_ERR,
                    DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INDEX_SIZE_ERR", null));
                }
            }
            else {
                // Since the node is not text, ensure that the offset
                // is valid with respect to the number of child nodes
                if (offset > refNode.ChildNodes.Length) {
                throw new DOMException(DOMException.INDEX_SIZE_ERR,
                    DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INDEX_SIZE_ERR", null));
                }
            }
        }

        /// <summary>
        /// Given a node, calculate what the Range's root container
        /// for that node would be.
        /// </summary>
        private Node GetRootContainer(Node node)
        {
            if ( node==null )
                return null;

            while( node.ParentNode!=null )
                node = node.ParentNode;
            return node;
        }

        /// <summary>
        /// Returns true IFF the given node can serve as a container
        /// for a range's boundary points.
        /// </summary>
        private bool IsLegalContainer(Node node)
        {
            if ( node==null )
                return false;

            while( node!=null )
            {
                switch( node.NodeType )
                {
                case NodeConstants.ENTITY_NODE:
                case NodeConstants.NOTATION_NODE:
                case NodeConstants.DOCUMENT_TYPE_NODE:
                    return false;
                }
                node = node.ParentNode;
            }

            return true;
        }

        /// <summary>
        /// Finds the root container for the given node and determines
        /// if that root container is legal with respect to the
        /// DOM 2 specification.  At present, that means the root
        /// container must be either an attribute, a document,
        /// or a document fragment.
        /// </summary>
        private bool HasLegalRootContainer(Node node)
        {
            if ( node==null )
                return false;

            Node rootContainer = GetRootContainer( node );
            switch( rootContainer.NodeType )
            {
            case NodeConstants.ATTRIBUTE_NODE:
            case NodeConstants.DOCUMENT_NODE:
            case NodeConstants.DOCUMENT_FRAGMENT_NODE:
                return true;
            }
            return false;
        }

        /// <summary>
        /// Returns true IFF the given node can be contained by
        /// a range.
        /// </summary>
        private bool IsLegalContainedNode(Node node)
        {
            if ( node==null )
                return false;
            switch( node.NodeType )
            {
            case NodeConstants.DOCUMENT_NODE:
            case NodeConstants.DOCUMENT_FRAGMENT_NODE:
            case NodeConstants.ATTRIBUTE_NODE:
            case NodeConstants.ENTITY_NODE:
            case NodeConstants.NOTATION_NODE:
                return false;
            }
            return true;
        }

        internal virtual Node NextNode(Node node, bool visitChildren)
        {

            if (node == null) return null;

            Node result;
            if (visitChildren) {
                result = node.FirstChild;
                if (result != null) {
                    return result;
                }
            }

            // if hasSibling, return sibling
            result = node.NextSibling;
            if (result != null) {
                return result;
            }


            // return parent's 1st sibling.
            Node parent = node.ParentNode;
            while (parent != null
                   && parent != fDocument
                    ) {
                result = parent.NextSibling;
                if (result != null) {
                    return result;
                } else {
                    parent = parent.ParentNode;
                }

            } // while (parent != null && parent != fRoot) {

            // end of list, return null
            return null;
        }

        /// <summary>is a an ancestor of b ?</summary>
        internal virtual bool IsAncestorOf(Node a, Node b)
        {
            for (Node node=b; node != null; node=node.ParentNode) {
                if (node == a) return true;
            }
            return false;
        }

        /// <summary>what is the index of the child in the parent</summary>
        internal virtual int IndexOf(Node child, Node parent)
        {
            if (child.ParentNode != parent) return -1;
            int i = 0;
            for(Node node = parent.FirstChild; node!= child; node=node.NextSibling) {
                i++;
            }
            return i;
        }

        /// <summary>
        /// Utility method to retrieve a child node by index.  This method
        /// assumes the caller is trying to find out which node is
        /// selected by the given index.  Note that if the index is
        /// greater than the number of children, this implies that the
        /// first node selected is the parent node itself.
        /// </summary>
        /// <param name="container">A container node</param>
        /// <param name="offset">
        /// An offset within the container for which a selected node should
        ///                  be computed.  If the offset is less than zero, or if the offset
        ///                  is greater than the number of children, the container is returned.
        /// </param>
        /// <returns>
        /// Returns either a child node of the container or the
        ///         container itself.
        /// </returns>
        private Node GetSelectedNode(Node container, int offset)
        {
            if ( container.NodeType == NodeConstants.TEXT_NODE )
                return container;

            // This case is an important convenience for
            // traverseRightBoundary()
            if ( offset<0 )
                return container;

            Node child = container.FirstChild;
            while( child!=null && offset > 0 )
            {
                --offset;
                child = child.NextSibling;
            }
            if ( child!=null )
                return child;
            return container;
        }
    }
}
