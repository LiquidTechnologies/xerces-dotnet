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
// (org/apache/xerces/dom/events/MouseEventImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Views;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events.EventConstants;

namespace LiquidTechnologies.Xerces.Dom.Events
{
    /// <summary>An implementation of the DOM Level 2 <c>MouseEvent</c> interface.</summary>
    public class MouseEventImpl : UIEventImpl, MouseEvent
    {
        private int fScreenX;

        private int fScreenY;

        private int fClientX;

        private int fClientY;

        private bool fCtrlKey;

        private bool fAltKey;

        private bool fShiftKey;

        private bool fMetaKey;

        private short fButton;

        private EventTarget fRelatedTarget;

        public virtual int ScreenX
        {
            get
            {
                return fScreenX;
            }
        }

        public virtual int ScreenY
        {
            get
            {
                return fScreenY;
            }
        }

        public virtual int ClientX
        {
            get
            {
                return fClientX;
            }
        }

        public virtual int ClientY
        {
            get
            {
                return fClientY;
            }
        }

        public virtual bool CtrlKey
        {
            get
            {
                return fCtrlKey;
            }
        }

        public virtual bool AltKey
        {
            get
            {
                return fAltKey;
            }
        }

        public virtual bool ShiftKey
        {
            get
            {
                return fShiftKey;
            }
        }

        public virtual bool MetaKey
        {
            get
            {
                return fMetaKey;
            }
        }

        public virtual short Button
        {
            get
            {
                return fButton;
            }
        }

        public virtual EventTarget RelatedTarget
        {
            get
            {
                return fRelatedTarget;
            }
        }

        public virtual void InitMouseEvent(string typeArg, bool canBubbleArg, bool cancelableArg, AbstractView viewArg, int detailArg, int screenXArg, int screenYArg, int clientXArg, int clientYArg, bool ctrlKeyArg, bool altKeyArg, bool shiftKeyArg, bool metaKeyArg, short buttonArg, EventTarget relatedTargetArg)
        {
            fScreenX = screenXArg;
            fScreenY = screenYArg;
            fClientX = clientXArg;
            fClientY = clientYArg;
            fCtrlKey = ctrlKeyArg;
            fAltKey = altKeyArg;
            fShiftKey = shiftKeyArg;
            fMetaKey = metaKeyArg;
            fButton = buttonArg;
            fRelatedTarget = relatedTargetArg;
            base.InitUIEvent(typeArg, canBubbleArg, cancelableArg, viewArg, detailArg);
        }
    }
}
