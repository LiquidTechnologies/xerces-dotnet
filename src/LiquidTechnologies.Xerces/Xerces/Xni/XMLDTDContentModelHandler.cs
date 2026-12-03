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
// (org/apache/xerces/xni/XMLDTDContentModelHandler.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Xni
{
    /// <summary>
    /// The DTD content model handler interface defines callback methods
    /// to report information items in DTD content models of an element
    /// declaration. Parser components interested in DTD content model
    /// information implement this interface and are registered as the DTD
    /// content model handler on the DTD content model source.
    /// </summary>
    /// <seealso cref="XMLDTDHandler"/>
    public interface XMLDTDContentModelHandler
    {
        //
        // XMLDTDContentModelHandler methods
        //
        /// <summary>
        /// The start of a content model. Depending on the type of the content
        /// model, specific methods may be called between the call to the
        /// startContentModel method and the call to the endContentModel method.
        /// </summary>
        /// <param name="elementName">the name of the element</param>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void StartContentModel(string elementName, Augmentations augmentations);

        /// <summary>A content model of ANY.</summary>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        /// <seealso cref="XMLDTDContentModelHandler.Empty"/>
        /// <seealso cref="XMLDTDContentModelHandler.StartGroup"/>
        void Any(Augmentations augmentations);

        /// <summary>A content model of EMPTY.</summary>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <seealso cref="XMLDTDContentModelHandler.Any"/>
        /// <seealso cref="XMLDTDContentModelHandler.StartGroup"/>
        void Empty(Augmentations augmentations);

        /// <summary>
        /// A start of either a mixed or children content model. A mixed content model will
        /// immediately be followed by a call to the <see cref="Pcdata"/> method.
        /// A children content model will contain additional groups and/or elements.
        /// </summary>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        /// <seealso cref="XMLDTDContentModelHandler.Any"/>
        /// <seealso cref="XMLDTDContentModelHandler.Empty"/>
        void StartGroup(Augmentations augmentations);

        /// <summary>
        /// The appearance of "#PCDATA" within a group signifying a mixed content model.
        /// This method will be the first called following the content model's <see cref="StartGroup"/>.
        /// </summary>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        /// <seealso cref="XMLDTDContentModelHandler.StartGroup"/>
        void Pcdata(Augmentations augmentations);

        /// <summary>A referenced element in a mixed or children content model.</summary>
        /// <param name="elementName">the name of the referenced element</param>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void Element(string elementName, Augmentations augmentations);

        /// <summary>
        /// The separator between choices or sequences of a mixed or children
        /// content model.
        /// </summary>
        /// <param name="separator">the type of children separator</param>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        /// <seealso cref="XMLDTDContentModelHandler.SEPARATOR_CHOICE"/>
        /// <seealso cref="XMLDTDContentModelHandler.SEPARATOR_SEQUENCE"/>
        void Separator(short separator, Augmentations augmentations);

        /// <summary>
        /// The occurrence count for a child in a children content model or
        /// for the mixed content model group.
        /// </summary>
        /// <param name="occurrence">the occurrence count for the last element or group</param>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        /// <seealso cref="XMLDTDContentModelHandler.OCCURS_ZERO_OR_ONE"/>
        /// <seealso cref="XMLDTDContentModelHandler.OCCURS_ZERO_OR_MORE"/>
        /// <seealso cref="XMLDTDContentModelHandler.OCCURS_ONE_OR_MORE"/>
        void Occurrence(short occurrence, Augmentations augmentations);

        /// <summary>The end of a group for mixed or children content models.</summary>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void EndGroup(Augmentations augmentations);

        /// <summary>The end of a content model.</summary>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void EndContentModel(Augmentations augmentations);

        /// <summary>Get content model source.</summary>
        /// <returns>content model source</returns>
        /// <seealso cref="XMLDTDContentModelSource"/>
        XMLDTDContentModelSource DTDContentModelSource { get; set; }
    }

    /// <summary>Constants of <see cref="XMLDTDContentModelHandler"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class XMLDTDContentModelHandlerConstants
    {
        //
        // Constants
        //
        
        // separators
        /// <summary>
        /// A choice separator for children and mixed content models. This separator is used
        /// to specify that the allowed child is one of a collection.
        /// For example:
        /// <pre>
        /// &lt;!ELEMENT elem (foo|bar)&gt;
        /// &lt;!ELEMENT elem (foo|bar+)&gt;
        /// &lt;!ELEMENT elem (foo|bar|baz)&gt;
        /// &lt;!ELEMENT elem (#PCDATA|foo|bar)*&gt;
        /// </pre>
        /// </summary>
        /// <seealso cref="XMLDTDContentModelHandler.SEPARATOR_SEQUENCE"/>
        public const short SEPARATOR_CHOICE = 0;

        /// <summary>
        /// A sequence separator for children content models. This separator is used to
        /// specify that the allowed children must follow in the specified sequence.
        /// <pre>
        /// &lt;!ELEMENT elem (foo,bar)&gt;
        /// &lt;!ELEMENT elem (foo,bar*)&gt;
        /// &lt;!ELEMENT elem (foo,bar,baz)&gt;
        /// </pre>
        /// </summary>
        /// <seealso cref="XMLDTDContentModelHandler.SEPARATOR_CHOICE"/>
        public const short SEPARATOR_SEQUENCE = 1;

        // occurrence counts
        /// <summary>
        /// This occurrence count limits the element, choice, or sequence in a children content
        /// model to zero or one. In other words, the child is optional.
        /// For example:
        /// <pre>
        /// &lt;!ELEMENT elem (foo?)&gt;
        /// </pre>
        /// </summary>
        /// <seealso cref="XMLDTDContentModelHandler.OCCURS_ZERO_OR_MORE"/>
        /// <seealso cref="XMLDTDContentModelHandler.OCCURS_ONE_OR_MORE"/>
        public const short OCCURS_ZERO_OR_ONE = 2;

        /// <summary>
        /// This occurrence count limits the element, choice, or sequence in a children content
        /// model to zero or more. In other words, the child may appear an arbitrary number of
        /// times, or not at all. This occurrence count is also used for mixed content models.
        /// For example:
        /// <pre>
        /// &lt;!ELEMENT elem (foo*)&gt;
        /// &lt;!ELEMENT elem (#PCDATA|foo|bar)*&gt;
        /// </pre>
        /// </summary>
        /// <seealso cref="XMLDTDContentModelHandler.OCCURS_ZERO_OR_ONE"/>
        /// <seealso cref="XMLDTDContentModelHandler.OCCURS_ONE_OR_MORE"/>
        public const short OCCURS_ZERO_OR_MORE = 3;

        /// <summary>
        /// This occurrence count limits the element, choice, or sequence in a children content
        /// model to one or more. In other words, the child may appear an arbitrary number of
        /// times, but must appear at least once.
        /// For example:
        /// <pre>
        /// &lt;!ELEMENT elem (foo+)&gt;
        /// </pre>
        /// </summary>
        /// <seealso cref="XMLDTDContentModelHandler.OCCURS_ZERO_OR_ONE"/>
        /// <seealso cref="XMLDTDContentModelHandler.OCCURS_ZERO_OR_MORE"/>
        public const short OCCURS_ONE_OR_MORE = 4;
    }
}
