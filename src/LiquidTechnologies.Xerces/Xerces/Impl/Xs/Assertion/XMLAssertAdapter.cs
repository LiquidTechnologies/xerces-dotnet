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
// (org/apache/xerces/impl/xs/assertion/XMLAssertAdapter.java, commit d1046958).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Impl.Xs.Assertion
{
    /// <summary>
    /// A convenience implementation of the assertions interface. All compliant assertions
    /// processors (using a specific XPath 2.0 engine) should extend this class.
    /// </summary>
    public class XMLAssertAdapter : XSAssertionXPath2ValueImpl, XMLAssertHandler
    {
        // this hashtable contains any implementation specific properties
        private Hashtable properties = null;

        public virtual void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            // TODO Auto-generated method stub
        }

        public virtual void EndElement(QName element, Augmentations augs)
        {
            // TODO Auto-generated method stub
        }

        public virtual void Characters(XMLString text)
        {
            // TODO Auto-generated method stub
        }

        public virtual void Comment(XMLString text)
        {
            // TODO Auto-generated method stub
        }

        public virtual void ProcessingInstruction(string target, XMLString data)
        {
            // TODO Auto-generated method stub
        }

        /// <summary>Allows the user to set specific properties on the underlying implementation.</summary>
        /// <param name="name">name of property</param>
        /// <param name="value">null means to remove property</param>
        public virtual void SetProperty(string name, object value)
        {
            // this handles removal of properties
            if (value == null) {
              if (properties != null) {
                 properties.Remove(name);
              }
              // Unrecognized properties do not cause an exception
              return;
            }

            // create Hashtable if none existed before
            if (properties == null) {
                properties = new Hashtable();
            }

            properties[name] = value;
        }

        /// <summary>
        /// Allows the user to retrieve specific properties on the underlying
        /// implementation.
        /// </summary>
        public virtual object GetProperty(string name)
        {
            // See if it's in the properties Hashtable
            if (properties != null) {
                object val = properties[name];
                if (val != null) {
                  return val;
                }
                else {
                  throw new ArgumentException("the property "+name+" is not set. can't find it's value");
                }
            }

            // unreach
            return null;
        }
    }
}
