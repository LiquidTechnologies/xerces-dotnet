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
// (org/apache/xerces/dom/events/UIEventImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Views;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events.EventConstants;

namespace LiquidTechnologies.Xerces.Dom.Events
{
    /// <summary>An implementation of the DOM Level 2 <c>UIEvent</c> interface.</summary>
    public class UIEventImpl : EventImpl, UIEvent
    {
        private AbstractView fView;

        private int fDetail;

        public virtual AbstractView View
        {
            get
            {
                return fView;
            }
        }

        public virtual int Detail
        {
            get
            {
                return fDetail;
            }
        }

        public virtual void InitUIEvent(string typeArg, bool canBubbleArg, bool cancelableArg, AbstractView viewArg, int detailArg)
        {
            fView = viewArg;
            fDetail = detailArg;
            base.InitEvent(typeArg, canBubbleArg, cancelableArg);
        }
    }
}
