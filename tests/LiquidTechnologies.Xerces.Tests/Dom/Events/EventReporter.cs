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
// (dom/events/EventReporter.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events;

namespace LiquidTechnologies.Xerces.Tests.Dom.Events
{
    internal class EventReporter : EventListener
    {
        internal bool silent = false;

        // Toggle this to mask reports you don't care about
        internal int count = 0;

        internal string[] phasename = {"?","CAPTURING","AT_TARGET","BUBBLING","?"};

        internal string[] attrChange = {"?","MODIFICATION","ADDITION","REMOVAL"};

        public virtual void On()
        {
            Console.Out.WriteLine();
            Console.Out.WriteLine("EventReporter awakened:");
            Console.Out.WriteLine();
            silent=false;
        }

        public virtual void Off()
        {
            Console.Out.WriteLine();
            Console.Out.WriteLine("EventReporter muted");
            Console.Out.WriteLine();
            silent=true;
        }

        public virtual void HandleEvent(Event evt)
        {
            ++count;
            if(silent)
                return;

            Console.Out.Write("EVT "+count+": '"+
                evt.Type+
                "' listener '"+((Node)evt.CurrentTarget).NodeName+
                "' target '"+((Node)evt.Target).NodeName+
                "' while "+phasename[evt.EventPhase] +
                "... ");
            if(evt.Bubbles) Console.Out.Write("will bubble");
            if(evt.Cancelable) Console.Out.Write("can cancel");
            Console.Out.WriteLine();
            if(evt is MutationEvent)
            {
                MutationEvent me=(MutationEvent)evt;
                if(me.RelatedNode!=null)
                    Console.Out.WriteLine("\trelatedNode='"+me.RelatedNode+"'");
                if(me.AttrName!=null)
                    Console.Out.WriteLine("\tattrName='"+me.AttrName+"'");
                if(me.PrevValue!=null)
                    Console.Out.WriteLine("\tprevValue='"+me.PrevValue+"'");
                if(me.NewValue!=null)
                    Console.Out.WriteLine("\tnewValue='"+me.NewValue+"'");
                if(me.Type.Equals("DOMAttrModified", StringComparison.Ordinal))
                    Console.Out.WriteLine("\tattrChange='"+attrChange[me.AttrChange]+"'");
            }
        }
    }
}
