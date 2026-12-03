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
// (dom/rename/Test.java, commit d1046958).

using System;
using LiquidTechnologies.Samples.Dom;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.Apis.Org.W3c.Dom.Events;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using static LiquidTechnologies.Apis.Org.W3c.Dom.UserDataHandlerConstants;

namespace LiquidTechnologies.Xerces.Tests.Dom.Rename
{
    /// <summary>
    /// A simple program to test Document.getElementById() and the management
    /// of ID attributes. Originally based on dom.Counter.
    /// This test takes as input input.xml file
    /// </summary>
    [TestFixture]
    [NonParallelizable] // PORT: sets the default parser configuration (DefaultParserConfiguration)
    public class Test :UserDataHandler
    {
        private string savedConfiguration;

        //
        // Constants
        //
        
        // feature ids
        protected internal static readonly string NAMESPACES_FEATURE_ID = "http://xml.org/sax/features/namespaces";

        protected internal static readonly string VALIDATION_FEATURE_ID = "http://xml.org/sax/features/validation";

        protected internal static readonly string SCHEMA_VALIDATION_FEATURE_ID = "http://apache.org/xml/features/validation/schema";

        protected internal static readonly string SCHEMA_FULL_CHECKING_FEATURE_ID = "http://apache.org/xml/features/validation/schema-full-checking";

        protected internal static readonly string DEFERRED_DOM_FEATURE_ID = "http://apache.org/xml/features/dom/defer-node-expansion";

        // default settings
        protected internal const string DEFAULT_PARSER_NAME = "dom.wrappers.Xerces";

        protected internal static readonly bool DEFAULT_NAMESPACES = true;

        protected internal static readonly bool DEFAULT_VALIDATION = false;

        protected internal static readonly bool DEFAULT_SCHEMA_VALIDATION = false;

        protected internal static readonly bool DEFAULT_SCHEMA_FULL_CHECKING = false;

        // Xerces specific feature
        protected internal static readonly bool DEFAULT_DEFERRED_DOM = true;

        private Document document;

        [TearDown]
        public void RestoreConfiguration()
        {
            DefaultParserConfiguration.Restore(savedConfiguration);
        }

        [SetUp]

        public void SetUp()
        {
            savedConfiguration = DefaultParserConfiguration.Use(DefaultParserConfiguration.Xml11);
            ParserWrapper parser = (ParserWrapper)
                JavaClass.NewInstance(JavaClass.ForName(DEFAULT_PARSER_NAME));
            parser.SetFeature(NAMESPACES_FEATURE_ID, DEFAULT_NAMESPACES);
            parser.SetFeature(VALIDATION_FEATURE_ID, DEFAULT_VALIDATION);
            parser.SetFeature(SCHEMA_VALIDATION_FEATURE_ID,
                              DEFAULT_SCHEMA_VALIDATION);
            parser.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID,
                              DEFAULT_SCHEMA_FULL_CHECKING);
            if (parser is LiquidTechnologies.Samples.Dom.Wrappers.Xerces) {
                parser.SetFeature(DEFERRED_DOM_FEATURE_ID,
                                  DEFAULT_DEFERRED_DOM);
            }
            document = parser.Parse("tests/dom/rename/input.xml");
        }

        [Test]

        public void TestReplacementElementReceivesUserDataAfterInsertion()
        {
            Document renameDocument = new DocumentImpl();
            Element parent = renameDocument.CreateElement("parent");
            Element original = renameDocument.CreateElement("original");
            Element sibling = renameDocument.CreateElement("sibling");
            renameDocument.AppendChild(parent);
            parent.AppendChild(original);
            parent.AppendChild(sibling);

            string key = "user-data";
            object value = new object();
            Node[] inserted = new Node[1];
            Node[] notified = new Node[1];
            // PORT: the anonymous classes are nested classes below, given the captured locals
            ((EventTarget) original).AddEventListener("DOMNodeInserted", new InsertionListener(key, value, original, inserted), false);
            original.SetUserData(key, value, new RenameHandler(key, value, original, parent, notified));

            Node replacement = renameDocument.RenameNode(original, "urn:test", "t:renamed");
            ClassicAssert.AreNotSame(original, replacement);
            ClassicAssert.AreSame(replacement, inserted[0]);
            ClassicAssert.AreSame(replacement, notified[0]);
            ClassicAssert.AreSame(sibling, replacement.NextSibling);
            ClassicAssert.AreSame(value, replacement.GetUserData("insertion-data"));
        }

        // PORT: anonymous EventListener of TestReplacementElementReceivesUserDataAfterInsertion
        private sealed class InsertionListener : EventListener {
            private readonly string key;
            private readonly object value;
            private readonly Element original;
            private readonly Node[] inserted;

            internal InsertionListener(string key, object value, Element original, Node[] inserted) {
                this.key = key;
                this.value = value;
                this.original = original;
                this.inserted = inserted;
            }

            public void HandleEvent(Event @event) {
                Node replacement = (Node) @event.Target;
                ClassicAssert.IsNull(replacement.GetUserData(key));
                ClassicAssert.IsNull(original.GetUserData(key));
                replacement.SetUserData("insertion-data", value, null);
                inserted[0] = replacement;
            }
        }

        // PORT: anonymous UserDataHandler of TestReplacementElementReceivesUserDataAfterInsertion
        private sealed class RenameHandler : UserDataHandler {
            private readonly string key;
            private readonly object value;
            private readonly Element original;
            private readonly Element parent;
            private readonly Node[] notified;

            internal RenameHandler(string key, object value, Element original, Element parent, Node[] notified) {
                this.key = key;
                this.value = value;
                this.original = original;
                this.parent = parent;
                this.notified = notified;
            }

            public void Handle(short operation, string dataKey, object data, Node source, Node destination) {
                ClassicAssert.AreEqual(UserDataHandlerConstants.NODE_RENAMED, operation);
                ClassicAssert.AreEqual(key, dataKey);
                ClassicAssert.AreSame(value, data);
                ClassicAssert.AreSame(original, source);
                ClassicAssert.AreSame(parent, destination.ParentNode);
                ClassicAssert.AreSame(value, destination.GetUserData(key));
                notified[0] = destination;
            }
        }

        [Test]

        public void TestRename()
        {
            // getting the first "email" element
            NodeList elements = document.GetElementsByTagName("email");
            Element child = (Element) elements.Item(0);
            ClassicAssert.AreEqual("email", child.NodeName, "nodeName should be email");

            // default must be there
            Attr at = child.GetAttributeNode("defaultEmailAttr");
            ClassicAssert.AreEqual("defaultEmailValue", at.Value, "default value of defaultEmailAttr");
            ClassicAssert.IsFalse(at.Specified, "defaultEmailAttr should not be specified");

            // attach some data
            child.SetUserData("mydata", "yo", this);
            ClassicAssert.AreEqual("yo", (string) child.GetUserData("mydata"), "user data should be 'yo'");

            // renaming an element without a url
            Element newChild = (Element) document.RenameNode(child, null, "url");

            ClassicAssert.AreEqual("url", newChild.NodeName, "renamed node name should be url");
            ClassicAssert.IsNull(newChild.NamespaceURI, "namespace should be null");

            // old default must no longer be there
            ClassicAssert.IsFalse(newChild.HasAttribute("defaultEmailAttr"), "should not have defaultEmailAttr after rename");
            ClassicAssert.IsTrue(at.Specified, "defaultEmailAttr should now be specified");

            // new default must be there
            at = newChild.GetAttributeNode("defaultUrlAttr");
            ClassicAssert.AreEqual("defaultUrlValue", at.Value, "default value of defaultUrlAttr");
            ClassicAssert.IsFalse(at.Specified, "defaultUrlAttr should not be specified");

            // data must still be there
            ClassicAssert.AreEqual("yo", (string) newChild.GetUserData("mydata"), "user data should still be 'yo'");
            // and handler must have been called if new node was created
            if (newChild != child) {
                ClassicAssert.AreEqual(UserDataHandlerConstants.NODE_RENAMED, lastOperation, "operation should be NODE_RENAMED");
                ClassicAssert.AreEqual("mydata", lastKey, "key should be 'mydata'");
                ClassicAssert.AreEqual("yo", (string) lastData, "data should be 'yo'");
                ClassicAssert.AreSame(child, lastSource, "source should be original child");
                ClassicAssert.AreSame(newChild, lastDestination, "destination should be new child");
                ResetHandlerData();
            }

            // renaming an element with a url
            Element newChild2 = (Element) document.RenameNode(newChild, "ns1", "foo");

            ClassicAssert.AreEqual("foo", newChild2.NodeName, "renamed node name should be foo");
            ClassicAssert.AreEqual("ns1", newChild2.NamespaceURI, "namespace should be ns1");
            ClassicAssert.IsFalse(newChild2.HasAttribute("defaultUrlAttr"), "should not have defaultUrlAttr after rename");
            // data must still be there
            ClassicAssert.AreEqual("yo", (string) newChild2.GetUserData("mydata"), "user data should still be 'yo'");
            // and handler must have been called if new node was created
            if (newChild2 != newChild) {
                ClassicAssert.AreEqual(UserDataHandlerConstants.NODE_RENAMED, lastOperation, "operation should be NODE_RENAMED");
                ClassicAssert.AreEqual("mydata", lastKey, "key should be 'mydata'");
                ClassicAssert.AreEqual("yo", (string) lastData, "data should be 'yo'");
                ClassicAssert.AreSame(newChild, lastSource, "source should be previous child");
                ClassicAssert.AreSame(newChild2, lastDestination, "destination should be new child2");
                ResetHandlerData();
            }

            // getting the second "email" element
            child = (Element) elements.Item(1);
            ClassicAssert.AreEqual("email", child.NodeName, "second child nodeName should be email");

            // default must be there
            at = child.GetAttributeNode("defaultEmailAttr");
            ClassicAssert.AreEqual("defaultEmailValue", at.Value, "second child default value");
            ClassicAssert.IsFalse(at.Specified, "second child defaultEmailAttr should not be specified");

            // attach some data
            at.SetUserData("mydata", "yo", this);
            ClassicAssert.AreEqual("yo", (string) at.GetUserData("mydata"), "attr user data should be 'yo'");

            // renaming an attribute without a url
            Attr newAt = (Attr) document.RenameNode(at, null, "foo");
            ClassicAssert.AreEqual("foo", newAt.NodeName, "renamed attr name should be foo");
            ClassicAssert.IsNull(newAt.NamespaceURI, "renamed attr namespace should be null");
            ClassicAssert.AreEqual("defaultEmailValue", newAt.Value, "renamed attr value should remain");
            ClassicAssert.IsTrue(newAt.Specified, "renamed attr should be specified");
            ClassicAssert.IsTrue(child.HasAttribute("foo"), "child should have 'foo' attribute");
            // default must be back
            ClassicAssert.IsTrue(child.HasAttribute("defaultEmailAttr"), "defaultEmailAttr should be present");
            // data must still be there
            ClassicAssert.AreEqual("yo", (string) newAt.GetUserData("mydata"), "attr user data should still be 'yo'");
            // and handler must have been called if new node was created
            if (newAt != at) {
                ClassicAssert.AreEqual(UserDataHandlerConstants.NODE_RENAMED, lastOperation, "operation should be NODE_RENAMED");
                ClassicAssert.AreEqual("mydata", lastKey, "key should be 'mydata'");
                ClassicAssert.AreEqual("yo", (string) lastData, "data should be 'yo'");
                ClassicAssert.AreSame(at, lastSource, "source should be original attr");
                ClassicAssert.AreSame(newAt, lastDestination, "destination should be new attr");
                ResetHandlerData();
            }

            // renaming an attribute with a url
            Attr newAt2 = (Attr) document.RenameNode(newAt, "ns1", "bar");
            ClassicAssert.AreEqual("bar", newAt2.NodeName, "renamed attr2 name should be bar");
            ClassicAssert.AreEqual("ns1", newAt2.NamespaceURI, "renamed attr2 namespace should be ns1");
            ClassicAssert.AreEqual("defaultEmailValue", newAt2.Value, "renamed attr2 value should remain");
            ClassicAssert.IsTrue(newAt2.Specified, "renamed attr2 should be specified");
            ClassicAssert.IsTrue(child.HasAttributeNS("ns1", "bar"), "child should have ns1:bar attribute");
            // data must still be there
            ClassicAssert.AreEqual("yo", (string) newAt2.GetUserData("mydata"), "attr2 user data should still be 'yo'");
            // and handler must have been called if new node was created
            if (newAt2 != newAt) {
                ClassicAssert.AreEqual(UserDataHandlerConstants.NODE_RENAMED, lastOperation, "operation should be NODE_RENAMED");
                ClassicAssert.AreEqual("mydata", lastKey, "key should be 'mydata'");
                ClassicAssert.AreEqual("yo", (string) lastData, "data should be 'yo'");
                ClassicAssert.AreSame(newAt, lastSource, "source should be previous attr");
                ClassicAssert.AreSame(newAt2, lastDestination, "destination should be new attr2");
                ResetHandlerData();
            }
        }

        // testRename()
        
        // UserDataHandler related data
        internal short lastOperation = -1;

        internal string lastKey;

        internal object lastData;

        internal Node lastSource;

        internal Node lastDestination;

        internal virtual void ResetHandlerData()
        {
            lastOperation = -1;
            lastKey = null;
            lastData = null;
            lastSource = null;
            lastDestination = null;
        }

        /// <summary>
        /// This method is called whenever the node for which this handler is
        /// registered is imported, cloned, or renamed.
        /// </summary>
        /// <param name="operation">
        /// Specifies the type of operation that is being
        ///   performed on the node.
        /// </param>
        /// <param name="key">Specifies the key for which this handler is being called.</param>
        /// <param name="data">Specifies the data for which this handler is being called.</param>
        /// <param name="src">
        /// Specifies the node being cloned, imported, or renamed. This
        ///   is <c>null</c> when the node is being deleted.
        /// </param>
        /// <param name="dst">
        /// Specifies the node newly created if any, or
        ///   <c>null</c>.
        /// </param>
        public virtual void Handle(short operation, string key, object data, Node src, Node dst)
        {
            lastOperation = operation;
            lastKey = key;
            lastData = data;
            lastSource = src;
            lastDestination = dst;
        }
    }
}
