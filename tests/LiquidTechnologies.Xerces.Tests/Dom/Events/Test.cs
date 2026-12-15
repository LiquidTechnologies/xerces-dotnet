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
// (dom/events/Test.java, commit 12a1d295).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events;

namespace LiquidTechnologies.Xerces.Tests.Dom.Events
{
    [TestFixture]
    public class Test
    {
        internal EventReporter sharedReporter = new EventReporter();

        [Test]

        public void TestMutationEvents()
        {
            Document doc=new LiquidTechnologies.Xerces.Dom.DocumentImpl();
            ReportAllMutations(doc);

            Element root=AddNoisyElement(doc,doc,0);
            Element e=null;
            int i;

            // Individual nodes
            e=AddNoisyElement(doc,root,0);
            Attr a=AddNoisyAttr(doc,e,0);
            a.NodeValue = "Updated A0 of E0, prepare to be acidulated.";
            NamedNodeMap nnm=e.Attributes;
            nnm.RemoveNamedItem(a.Name);
            nnm.SetNamedItem(a);

            // InsertedInto/RemovedFrom tests.
            // ***** These do not currently cross the Attr/Element barrier.
            // DOM spec is pretty clear on that, but this may not be the intent.
            sharedReporter.Off();
            Element lateAdd=doc.CreateElement("lateAdd");
            ReportAllMutations(lateAdd);
            e=lateAdd;
            for(i=0;i<2;++i)
            {
                e=AddNoisyElement(doc,e,i);
                AddNoisyAttr(doc,e,i);
            }
            sharedReporter.On();
            root.AppendChild(lateAdd);
            root.RemoveChild(lateAdd);

            sharedReporter.Off();
            Node e0=root.ReplaceChild(lateAdd,root.FirstChild);
            sharedReporter.On();
            root.ReplaceChild(e0,lateAdd);

            sharedReporter.Off();
            Text t = AddNoisyText(doc, root.FirstChild, "fo");
            sharedReporter.On();
            t.InsertData(1, "o");

            root.SetAttribute("foo", "bar");
        }

        internal virtual Element AddNoisyElement(Document doc, Node parent, int index)
        {
            string nodeName="Root";
            if(parent!=doc)
                nodeName=parent.NodeName+"_E"+index;
            Element e=doc.CreateElement(nodeName);
            ReportAllMutations(e);
            parent.AppendChild(e);
            return e;
        }

        internal virtual Attr AddNoisyAttr(Document doc, Element parent, int index)
        {
            string attrName=parent.NodeName+"_A"+index;
            Attr a=doc.CreateAttribute(attrName);
            ReportAllMutations(a);
            a.NodeValue = "Initialized A"+index+" of "+parent.NodeName;
            parent.SetAttributeNode(a);
            return a;
        }

        internal virtual Text AddNoisyText(Document doc, Node parent, string data)
        {
            Text t = doc.CreateTextNode(data);
            ReportAllMutations(t);
            parent.AppendChild(t);
            return t;
        }

        internal virtual void ReportAllMutations(Node n)
        {
            string[] evtNames={
                "DOMSubtreeModified","DOMAttrModified","DOMCharacterDataModified",
                "DOMNodeInserted","DOMNodeRemoved",
                "DOMNodeInsertedIntoDocument","DOMNodeRemovedFromDocument",
                };

            EventTarget t=(EventTarget)n;

            for(int i=evtNames.Length-1;
                i>=0;
                --i)
            {
                t.AddEventListener(evtNames[i], sharedReporter, true);
                t.AddEventListener(evtNames[i], sharedReporter, false);
            }
        }
    }
}
