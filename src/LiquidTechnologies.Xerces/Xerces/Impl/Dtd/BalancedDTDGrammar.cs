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
// (org/apache/xerces/impl/dtd/BalancedDTDGrammar.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using static LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandlerConstants;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;

namespace LiquidTechnologies.Xerces.Impl.Dtd
{
    /// <summary>A DTD grammar that produces balanced syntax trees.</summary>
    internal sealed class BalancedDTDGrammar : DTDGrammar
    {
        //
        // Data
        //
        /// <summary>Mixed.</summary>
        private bool fMixed;

        /// <summary>Stack depth</summary>
        private int fDepth = 0;

        /// <summary>Children content model operation stack.</summary>
        private short[] fOpStack = null;

        /// <summary>Holder for choice/sequence/leaf groups at each depth.</summary>
        private int[][] fGroupIndexStack;

        /// <summary>Sizes of the allocated portions of each int[] in fGroupIndexStack.</summary>
        private int[] fGroupIndexStackSizes;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public BalancedDTDGrammar(SymbolTable symbolTable, XMLDTDDescription desc) : base(symbolTable, desc)
        {
        }

        // BalancedDTDGrammar(SymbolTable,XMLDTDDescription)
        
        //
        // Public methods
        //
        /// <summary>
        /// The start of a content model. Depending on the type of the content
        /// model, specific methods may be called between the call to the
        /// startContentModel method and the call to the endContentModel method.
        /// </summary>
        /// <param name="elementName">The name of the element.</param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public sealed override void StartContentModel(string elementName, Augmentations augs)
        {
            fDepth = 0;
            InitializeContentModelStacks();
            base.StartContentModel(elementName, augs);
        }

        // startContentModel(String)
        /// <summary>
        /// A start of either a mixed or children content model. A mixed
        /// content model will immediately be followed by a call to the
        /// <c>pcdata()</c> method. A children content model will
        /// contain additional groups and/or elements.
        /// </summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="Any"/>
        /// <seealso cref="Empty"/>
        public sealed override void StartGroup(Augmentations augs)
        {
            ++fDepth;
            InitializeContentModelStacks();
            fMixed = false;
        }

        // startGroup()
        /// <summary>
        /// The appearance of "#PCDATA" within a group signifying a
        /// mixed content model. This method will be the first called
        /// following the content model's <c>startGroup()</c>.
        /// </summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="StartGroup"/>
        public sealed override void Pcdata(Augmentations augs)
        {
            fMixed = true;
        }

        // pcdata()
        /// <summary>A referenced element in a mixed or children content model.</summary>
        /// <param name="elementName">The name of the referenced element.</param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public sealed override void Element(string elementName, Augmentations augs)
        {
            AddToCurrentGroup(AddUniqueLeafNode(elementName));
        }

        // element(String)
        /// <summary>
        /// The separator between choices or sequences of a mixed or children
        /// content model.
        /// </summary>
        /// <param name="separator">The type of children separator.</param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandler.SEPARATOR_CHOICE"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandler.SEPARATOR_SEQUENCE"/>
        public sealed override void Separator(short separator, Augmentations augs)
        {
            if (separator == XMLDTDContentModelHandlerConstants.SEPARATOR_CHOICE) {
                fOpStack[fDepth] = XMLContentSpec.CONTENTSPECNODE_CHOICE;
            }
            else if (separator == XMLDTDContentModelHandlerConstants.SEPARATOR_SEQUENCE) {
                fOpStack[fDepth] = XMLContentSpec.CONTENTSPECNODE_SEQ;
            }
        }

        // separator(short)
        /// <summary>
        /// The occurrence count for a child in a children content model or
        /// for the mixed content model group.
        /// </summary>
        /// <param name="occurrence">
        /// The occurrence count for the last element
        ///                   or group.
        /// </param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandler.OCCURS_ZERO_OR_ONE"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandler.OCCURS_ZERO_OR_MORE"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandler.OCCURS_ONE_OR_MORE"/>
        public sealed override void Occurrence(short occurrence, Augmentations augs)
        {
            if (!fMixed) {
                int currentIndex = fGroupIndexStackSizes[fDepth] - 1;
                if (occurrence == XMLDTDContentModelHandlerConstants.OCCURS_ZERO_OR_ONE) {
                    fGroupIndexStack[fDepth][currentIndex] = AddContentSpecNode(XMLContentSpec.CONTENTSPECNODE_ZERO_OR_ONE, fGroupIndexStack[fDepth][currentIndex], -1);
                }
                else if ( occurrence == XMLDTDContentModelHandlerConstants.OCCURS_ZERO_OR_MORE) {
                    fGroupIndexStack[fDepth][currentIndex] = AddContentSpecNode(XMLContentSpec.CONTENTSPECNODE_ZERO_OR_MORE, fGroupIndexStack[fDepth][currentIndex], -1);
                }
                else if ( occurrence == XMLDTDContentModelHandlerConstants.OCCURS_ONE_OR_MORE) {
                    fGroupIndexStack[fDepth][currentIndex] = AddContentSpecNode(XMLContentSpec.CONTENTSPECNODE_ONE_OR_MORE, fGroupIndexStack[fDepth][currentIndex], -1);
                }
            }
        }

        // occurrence(short)
        /// <summary>The end of a group for mixed or children content models.</summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public sealed override void EndGroup(Augmentations augs)
        {
            int length = fGroupIndexStackSizes[fDepth];
            int group = length > 0 ? AddContentSpecNodes(0, length - 1) : AddUniqueLeafNode(null);
            --fDepth;
            AddToCurrentGroup(group);
        }

        // endGroup()
        /// <summary>The end of the DTD.</summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public sealed override void EndDTD(Augmentations augs)
        {
            base.EndDTD(augs);
            fOpStack = null;
            fGroupIndexStack = null;
            fGroupIndexStackSizes = null;
        }

        // endDTD()
        
        //
        // Protected methods
        //
        /// <summary>Adds the content spec to the given element declaration.</summary>
        protected internal sealed override void AddContentSpecToElement(XMLElementDecl elementDecl)
        {
            int contentSpec = fGroupIndexStackSizes[0] > 0 ? fGroupIndexStack[0][0] : -1;
            SetContentSpecIndex(fCurrentElementIndex, contentSpec);
        }

        //
        // Private methods
        //
        /// <summary>Creates a subtree from the leaf nodes at the current depth.</summary>
        private int AddContentSpecNodes(int begin, int end)
        {
            if (begin == end) {
                return fGroupIndexStack[fDepth][begin];
            }
            int middle = (begin + end) >>> 1;
            return AddContentSpecNode(fOpStack[fDepth],
                    AddContentSpecNodes(begin, middle),
                    AddContentSpecNodes(middle + 1, end));
        }

        // addContentSpecNodes(int,int)
        /// <summary>Initialize the stacks which temporarily hold content models.</summary>
        private void InitializeContentModelStacks()
        {
            if (fOpStack == null) {
                fOpStack = new short[8];
                fGroupIndexStack = new int [8][];
                fGroupIndexStackSizes = new int [8];
            }
            else if (fDepth == fOpStack.Length) {
                short [] newOpStack = new short[fDepth * 2];
                Array.Copy(fOpStack, 0, newOpStack, 0, fDepth);
                fOpStack = newOpStack;
                int [][] newGroupIndexStack = new int[fDepth * 2][];
                Array.Copy(fGroupIndexStack, 0, newGroupIndexStack, 0, fDepth);
                fGroupIndexStack = newGroupIndexStack;
                int [] newGroupIndexStackLengths = new int[fDepth * 2];
                Array.Copy(fGroupIndexStackSizes, 0, newGroupIndexStackLengths, 0, fDepth);
                fGroupIndexStackSizes = newGroupIndexStackLengths;
            }
            fOpStack[fDepth] = -1;
            fGroupIndexStackSizes[fDepth] = 0;
        }

        // initializeContentModelStacks()
        /// <summary>Add XMLContentSpec to the current group.</summary>
        /// <param name="contentSpec">handle to the XMLContentSpec to add to the current group</param>
        private void AddToCurrentGroup(int contentSpec)
        {
            int [] currentGroup = fGroupIndexStack[fDepth];
            int length = fGroupIndexStackSizes[fDepth]++;
            if (currentGroup == null) {
                currentGroup = new int[8];
                fGroupIndexStack[fDepth] = currentGroup;
            }
            else if (length == currentGroup.Length) {
                int [] newGroup = new int[currentGroup.Length * 2];
                Array.Copy(currentGroup, 0, newGroup, 0, currentGroup.Length);
                currentGroup = newGroup;
                fGroupIndexStack[fDepth] = currentGroup;
            }
            currentGroup[length] = contentSpec;
        }

        // addToCurrentGroup(int)
    }
}
