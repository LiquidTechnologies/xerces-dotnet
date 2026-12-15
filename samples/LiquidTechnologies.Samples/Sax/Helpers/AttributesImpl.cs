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
// (sax/helpers/AttributesImpl.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;

namespace LiquidTechnologies.Samples.Sax.Helpers
{
    /// <summary>
    /// An Attributes implementation that can perform more operations
    /// than the attribute list helper supplied with the standard SAX2
    /// distribution.
    /// </summary>
    public class AttributesImpl : Attributes
    {
        //
        // Data
        //
        /// <summary>Head node.</summary>
        private ListNode head;

        /// <summary>Tail node.</summary>
        private ListNode tail;

        /// <summary>Length.</summary>
        private int length;

        //
        // Attributes methods
        //
        /// <summary>Returns the number of attributes.</summary>
        public virtual int Length
        {
            get
            {
                return length;
            }
        }

        /// <summary>Returns the index of the specified attribute.</summary>
        public virtual int GetIndex(string raw)
        {
            ListNode place = head;
            int index = 0;
            while (place != null) {
                if (place.raw.Equals(raw, StringComparison.Ordinal)) {
                    return index;
                }
                index++;
                place = place.next;
            }
            return -1;
        }

        /// <summary>Returns the index of the specified attribute.</summary>
        public virtual int GetIndex(string uri, string local)
        {
            ListNode place = head;
            int index = 0;
            while (place != null) {
                if (place.uri.Equals(uri, StringComparison.Ordinal) && place.local.Equals(local, StringComparison.Ordinal)) {
                    return index;
                }
                index++;
                place = place.next;
            }
            return -1;
        }

        /// <summary>Returns the attribute URI by index.</summary>
        public virtual string GetURI(int index)
        {

            ListNode node = GetListNodeAt(index);
            return node != null ? node.uri : null;
        }

        // getURI(int):String
        /// <summary>Returns the attribute local name by index.</summary>
        public virtual string GetLocalName(int index)
        {

            ListNode node = GetListNodeAt(index);
            return node != null ? node.local : null;
        }

        // getLocalName(int):String
        /// <summary>Returns the attribute raw name by index.</summary>
        public virtual string GetQName(int index)
        {

            ListNode node = GetListNodeAt(index);
            return node != null ? node.raw : null;
        }

        // getQName(int):String
        /// <summary>Returns the attribute type by index.</summary>
        public virtual string GetType(int index)
        {

            ListNode node = GetListNodeAt(index);
            return (node != null) ? node.type : null;
        }

        // getType(int):String
        /// <summary>Returns the attribute type by uri and local.</summary>
        public virtual string GetType(string uri, string local)
        {

            ListNode node = GetListNode(uri, local);
            return (node != null) ? node.type : null;
        }

        // getType(String,String):String
        /// <summary>Returns the attribute type by raw name.</summary>
        public virtual string GetType(string raw)
        {

            ListNode node = GetListNode(raw);
            return (node != null) ? node.type : null;
        }

        // getType(String):String
        /// <summary>Returns the attribute value by index.</summary>
        public virtual string GetValue(int index)
        {

            ListNode node = GetListNodeAt(index);
            return (node != null) ? node.value : null;
        }

        // getType(int):String
        /// <summary>Returns the attribute value by uri and local.</summary>
        public virtual string GetValue(string uri, string local)
        {

            ListNode node = GetListNode(uri, local);
            return (node != null) ? node.value : null;
        }

        // getType(String):String
        /// <summary>Returns the attribute value by raw name.</summary>
        public virtual string GetValue(string raw)
        {

            ListNode node = GetListNode(raw);
            return (node != null) ? node.value : null;
        }

        // getType(String):String
        
        //
        // Public methods
        //
        /// <summary>Adds an attribute.</summary>
        public virtual void AddAttribute(string raw, string type, string value)
        {
            AddAttribute(null, null, raw, type, value);
        }

        /// <summary>Adds an attribute.</summary>
        public virtual void AddAttribute(string uri, string local, string raw, string type, string value)
        {

            ListNode node = new ListNode(uri, local, raw, type, value);
            if (length == 0) {
                head = node;
            }
            else {
                tail.next = node;
            }
            tail = node;
            length++;
        }

        // addAttribute(String,StringString,String,String)
        /// <summary>Inserts an attribute.</summary>
        public virtual void InsertAttributeAt(int index, string raw, string type, string value)
        {
            InsertAttributeAt(index, null, null, raw, type, value);
        }

        /// <summary>Inserts an attribute.</summary>
        public virtual void InsertAttributeAt(int index, string uri, string local, string raw, string type, string value)
        {

            // if list is empty, add attribute
            if (length == 0 || index >= length) {
                AddAttribute(uri, local, raw, type, value);
                return;
            }

            // insert at beginning of list
            ListNode node = new ListNode(uri, local, raw, type, value);
            if (index < 1) {
                node.next = head;
                head = node;
            }
            else {
                ListNode prev = GetListNodeAt(index - 1);
                node.next = prev.next;
                prev.next = node;
            }
            length++;
        }

        // insertAttributeAt(int,String,String,String,String,String)
        /// <summary>Removes an attribute.</summary>
        public virtual void RemoveAttributeAt(int index)
        {

            if (length == 0) {
                return;
            }

            if (index == 0) {
                head = head.next;
                if (head == null) {
                    tail = null;
                }
                length--;
            }
            else {
                ListNode prev = GetListNodeAt(index - 1);
                ListNode node = GetListNodeAt(index);
                if (node != null) {
                    prev.next = node.next;
                    if (node == tail) {
                        tail = prev;
                    }
                    length--;
                }
            }
        }

        // removeAttributeAt(int)
        /// <summary>Removes the specified attribute.</summary>
        public virtual void RemoveAttribute(string raw)
        {
            RemoveAttributeAt(GetIndex(raw));
        }

        /// <summary>Removes the specified attribute.</summary>
        public virtual void RemoveAttribute(string uri, string local)
        {
            RemoveAttributeAt(GetIndex(uri, local));
        }

        //
        // Private methods
        //
        /// <summary>Returns the node at the specified index.</summary>
        private ListNode GetListNodeAt(int i)
        {

            for (ListNode place = head; place != null; place = place.next) {
                if (--i == -1) {
                    return place;
                }
            }

            return null;
        }

        // getListNodeAt(int):ListNode
        /// <summary>Returns the first node with the specified uri and local.</summary>
        public virtual ListNode GetListNode(string uri, string local)
        {

            if (uri != null && local != null) {
                ListNode place = head;
                while (place != null) {
                    if (place.uri != null && place.local != null &&
                        place.uri.Equals(uri, StringComparison.Ordinal) && place.local.Equals(local, StringComparison.Ordinal)) {
                        return place;
                    }
                    place = place.next;
                }
            }
            return null;
        }

        // getListNode(String,String):ListNode
        /// <summary>Returns the first node with the specified raw name.</summary>
        private ListNode GetListNode(string raw)
        {

            if (raw != null) {
                for (ListNode place = head; place != null; place = place.next) {
                    if (place.raw != null && place.raw.Equals(raw, StringComparison.Ordinal)) {
                        return place;
                    }
                }
            }

            return null;
        }

        // getListNode(String):ListNode
        
        //
        // Object methods
        //
        /// <summary>Returns a string representation of this object.</summary>
        public override string ToString()
        {
            StringBuilder str = new StringBuilder();

            str.Append('[');
            str.Append("len=");
            str.Append(length);
            str.Append(", {");
            for (ListNode place = head; place != null; place = place.next) {
                str.Append(place.ToString());
                if (place.next != null) {
                    str.Append(", ");
                }
            }
            str.Append("}]");

            return str.ToString();
        }

        // toString():String
        
        //
        // Classes
        //
        /// <summary>An attribute node.</summary>
        // PORT: Java uses this internal type in public member signatures; C# needs the same access.
        public class ListNode
        {
            //
            // Data
            //
            /// <summary>Attribute uri.</summary>
            public string uri;

            /// <summary>Attribute local.</summary>
            public string local;

            /// <summary>Attribute raw.</summary>
            public string raw;

            /// <summary>Attribute type.</summary>
            public string type;

            /// <summary>Attribute value.</summary>
            public string value;

            /// <summary>Next node.</summary>
            public ListNode next;

            //
            // Constructors
            //
            /// <summary>Constructs a list node.</summary>
            public ListNode(string uri, string local, string raw, string type, string value)
            {

                this.uri   = uri;
                this.local = local;
                this.raw   = raw;
                this.type  = type;
                this.value = value;
            }

            // <init>(String,String,String,String,String)
            
            //
            // Object methods
            //
            /// <summary>Returns string representation of this object.</summary>
            public override string ToString()
            {
                return raw != null ? raw : local;
            }
        }

        // class ListNode
    }
}
