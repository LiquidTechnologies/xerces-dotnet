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
// (org/apache/xerces/util/ErrorHandlerProxy.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// Wraps <see cref="XMLErrorHandler"/> and make it look like a SAX <see cref="ErrorHandler"/>.
    ///
    ///
    /// The derived class should override the <see cref="ErrorHandler"/> method
    /// so that it will return the correct <see cref="XMLErrorHandler"/> instance.
    /// This method will be called whenever an error/warning is found.
    ///
    ///
    /// Experience shows that it is better to store the actual
    /// <see cref="XMLErrorHandler"/> in one place and looks up that variable,
    /// rather than copying it into every component that needs an error handler
    /// and update all of them whenever it is changed, IMO.
    /// </summary>
    public abstract class ErrorHandlerProxy : ErrorHandler
    {
        public virtual void Error(SAXParseException e)
        {
            XMLErrorHandler eh = ErrorHandler;
            if (eh is ErrorHandlerWrapper) {
                ((ErrorHandlerWrapper)eh).fErrorHandler.Error(e);
            }
            else {
                eh.Error("","",ErrorHandlerWrapper.CreateXMLParseException(e));
            }
            // if an XNIException is thrown, just let it go.
            // REVISIT: is this OK? or should we try to wrap it into SAXException?
        }

        public virtual void FatalError(SAXParseException e)
        {
            XMLErrorHandler eh = ErrorHandler;
            if (eh is ErrorHandlerWrapper) {
                ((ErrorHandlerWrapper)eh).fErrorHandler.FatalError(e);
            }
            else {
                eh.FatalError("","",ErrorHandlerWrapper.CreateXMLParseException(e));
            }
        }

        public virtual void Warning(SAXParseException e)
        {
            XMLErrorHandler eh = ErrorHandler;
            if (eh is ErrorHandlerWrapper) {
                ((ErrorHandlerWrapper)eh).fErrorHandler.Warning(e);
            }
            else {
                eh.Warning("","",ErrorHandlerWrapper.CreateXMLParseException(e));
            }
        }

        protected internal abstract XMLErrorHandler ErrorHandler { get; }
    }
}
