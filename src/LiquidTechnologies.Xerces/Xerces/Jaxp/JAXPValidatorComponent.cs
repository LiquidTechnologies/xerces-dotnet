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
// (org/apache/xerces/jaxp/JAXPValidatorComponent.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Xs.Opti;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using static LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandlerConstants;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;

namespace LiquidTechnologies.Xerces.Jaxp
{
    /// <summary>
    /// Runs events through a <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation.ValidatorHandler"/>
    /// and performs validation/infoset-augmentation by an external validator.
    ///
    ///
    /// This component sets up the pipeline as follows:
    ///
    /// <!-- this picture may look teribble on your IDE but it is correct. -->
    /// <pre>
    ///             __                                           __
    ///            /  |==> XNI2SAX --> Validator --> SAX2XNI ==>|
    ///           /   |                                         |
    ///       ==>| Tee|                                         | next
    ///           \   |                                         |  component
    ///            \  |============other XNI events============>|
    ///             ~~                                           ~~
    /// </pre>
    ///
    /// only those events that need to go through Validator will go the 1st route,
    /// and other events go the 2nd direct route.
    /// </summary>
    internal sealed class JAXPValidatorComponent : TeeXMLDocumentFilterImpl, XMLComponent
    {
        /// <summary>Property identifier: entity manager.</summary>
        private static readonly string ENTITY_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_MANAGER_PROPERTY;

        /// <summary>Property identifier: error reporter.</summary>
        private static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

        /// <summary>Property identifier: symbol table.</summary>
        private static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        // pipeline parts
        private readonly ValidatorHandler validator;

        private readonly XNI2SAX xni2sax = new XNI2SAX();

        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private readonly SAX2XNI sax2xni;

        // never be null
        private readonly TypeInfoProvider typeInfoProvider;

        /// <summary>
        /// Used to store the <see cref="Augmentations"/> associated with the
        /// current event, so that we can pick it up again
        /// when the event is forwarded by the <see cref="ValidatorHandler"/>.
        ///
        /// UGLY HACK.
        /// </summary>
        private Augmentations fCurrentAug;

        /// <summary><see cref="XMLAttributes"/> version of <see cref="FCurrentAug"/>.</summary>
        private XMLAttributes fCurrentAttributes;

        // components obtained from a manager / property
        private SymbolTable fSymbolTable;

        private XMLErrorReporter fErrorReporter;

        private XMLEntityResolver fEntityResolver;

        /// <param name="validatorHandler">may not be null.</param>
        public JAXPValidatorComponent(ValidatorHandler validatorHandler)
        {
            sax2xni = new SAX2XNI(this);
            this.validator = validatorHandler;
            TypeInfoProvider tip = validatorHandler.TypeInfoProvider;
            if(tip==null)   tip = noInfoProvider;
            this.typeInfoProvider = tip;

            // configure wiring between internal components.
            xni2sax.ContentHandler = validator;
            validator.ContentHandler = sax2xni;
            this.Side = xni2sax;

            // configure validator with proper EntityResolver/ErrorHandler.
            validator.ErrorHandler = new ErrorHandlerProxyImpl(this);
            validator.ResourceResolver = new ResourceResolver(this);
        }

        public override void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            fCurrentAttributes = attributes;
            fCurrentAug = augs;
            xni2sax.StartElement(element,attributes,null);
            fCurrentAttributes = null; // mostly to make it easy to find any bug.
        }

        public override void EndElement(QName element, Augmentations augs)
        {
            fCurrentAug = augs;
            xni2sax.EndElement(element,null);
        }

        public override void EmptyElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            StartElement(element,attributes,augs);
            EndElement(element,augs);
        }

        public override void Characters(XMLString text, Augmentations augs)
        {
            // since a validator may change the contents,
            // let this one go through a validator
            fCurrentAug = augs;
            xni2sax.Characters(text,null);
        }

        public override void IgnorableWhitespace(XMLString text, Augmentations augs)
        {
            // since a validator may change the contents,
            // let this one go through a validator
            fCurrentAug = augs;
            xni2sax.IgnorableWhitespace(text,null);
        }

        public void Reset(XMLComponentManager componentManager)
        {
            // obtain references from the manager
            fSymbolTable = (SymbolTable)componentManager.GetProperty(SYMBOL_TABLE);
            fErrorReporter = (XMLErrorReporter)componentManager.GetProperty(ERROR_REPORTER);
            try {
                fEntityResolver = (XMLEntityResolver) componentManager.GetProperty(ENTITY_MANAGER);
            }
            catch (XMLConfigurationException) {
                fEntityResolver = null;
            }
        }

        /// <summary>
        /// Uses <see cref="DefaultHandler"/> as a default implementation of
        /// <see cref="ContentHandler"/>.
        ///
        ///
        /// We only forward certain events from a <see cref="ValidatorHandler"/>.
        /// Other events should go "the 2nd direct route".
        /// </summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        private sealed class SAX2XNI : DefaultHandler
        {
            private readonly JAXPValidatorComponent outer;

            /// <summary>
            /// <see cref="Augmentations"/> to send along with events.
            /// We reuse one object for efficiency.
            /// </summary>
            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            private readonly Augmentations fAugmentations;

            /// <summary>
            /// <see cref="QName"/> to send along events.
            /// we reuse one QName for efficiency.
            /// </summary>
            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            private readonly QName fQName;

            internal SAX2XNI(JAXPValidatorComponent outer)
            {
                this.outer = outer;
                fAugmentations = new AugmentationsImpl();
                fQName = new QName();
            }

            public override void Characters(char[] ch, int start, int len)
            {
                try {
                    Handler().Characters(new XMLString(ch,start,len),Aug());
                } catch( XNIException e ) {
                    throw ToSAXException(e);
                }
            }

            public override void IgnorableWhitespace(char[] ch, int start, int len)
            {
                try {
                    Handler().IgnorableWhitespace(new XMLString(ch,start,len),Aug());
                } catch( XNIException e ) {
                    throw ToSAXException(e);
                }
            }

            public override void StartElement(string uri, string localName, string qname, Attributes atts)
            {
                try {
                    outer.UpdateAttributes(atts);
                    Handler().StartElement(ToQName(uri,localName,qname), outer.fCurrentAttributes, ElementAug());
                } catch( XNIException e ) {
                    throw ToSAXException(e);
                }
            }

            public override void EndElement(string uri, string localName, string qname)
            {
                try {
                    Handler().EndElement(ToQName(uri,localName,qname),Aug());
                } catch( XNIException e ) {
                    throw ToSAXException(e);
                }
            }

            private Augmentations ElementAug()
            {
                Augmentations aug = Aug();
                /** aug.putItem(Constants.TYPEINFO,typeInfoProvider.getElementTypeInfo()); **/
                return aug;
            }

            /// <summary>
            /// Gets the <see cref="Augmentations"/> that should be associated with
            /// the current event.
            /// </summary>
            private Augmentations Aug()
            {
                if( outer.fCurrentAug!=null ) {
                    Augmentations r = outer.fCurrentAug;
                    outer.fCurrentAug = null; // we "consumed" this augmentation.
                    return r;
                }
                fAugmentations.RemoveAllItems();
                return fAugmentations;
            }

            /// <summary>Get the handler to which we should send events.</summary>
            private XMLDocumentHandler Handler()
            {
                return outer.DocumentHandler;
            }

            /// <summary>
            /// Converts the <see cref="XNIException"/> received from a downstream
            /// component to a <see cref="SAXException"/>.
            /// </summary>
            private SAXException ToSAXException(XNIException xe)
            {
                Exception e = xe.Exception;
                if( e==null )   e = xe;
                if( e is SAXException )  return (SAXException)e;
                return new SAXException(e);
            }

            /// <summary>
            /// Creates a proper <see cref="QName"/> object from 3 parts.
            ///
            /// This method does the symbolization.
            /// </summary>
            private QName ToQName(string uri, string localName, string qname)
            {
                string prefix = null;
                int idx = qname.IndexOf(':');
                if( idx>0 )
                    prefix = outer.Symbolize(qname.Substring(0, idx));

                localName = outer.Symbolize(localName);
                qname = outer.Symbolize(qname);
                uri = outer.Symbolize(uri);

                // notify handlers
                fQName.SetValues(prefix, localName, qname, uri);
                return fQName;
            }
        }

        /// <summary>
        /// Converts <see cref="XNI"/> events to <see cref="ContentHandler"/> events.
        ///
        ///
        /// Deriving from <see cref="DefaultXMLDocumentHandler"/>
        /// to reuse its default <see cref="LiquidTechnologies.Xerces.Xni.XMLDocumentHandler"/>
        /// implementation.
        /// </summary>
        private sealed class XNI2SAX : DefaultXMLDocumentHandler
        {
            private ContentHandler fContentHandler;

            private string fVersion;

            /// <summary>Namespace context</summary>
            internal NamespaceContext fNamespaceContext;

            /// <summary>For efficiency, we reuse one instance.</summary>
            private readonly AttributesProxy fAttributesProxy = new AttributesProxy(null);

            public ContentHandler ContentHandler
            {
                get
                {
                    return fContentHandler;
                }
                set
                {
                    this.fContentHandler = value;
                }
            }

            public override void XmlDecl(string version, string encoding, string standalone, Augmentations augs)
            {
                this.fVersion = version;
            }

            public override void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
            {
                fNamespaceContext = namespaceContext;
                fContentHandler.SetDocumentLocator(new LocatorProxy(locator));
                try {
                    fContentHandler.StartDocument();
                } catch (SAXException e) {
                    throw new XNIException(e);
                }
            }

            public override void EndDocument(Augmentations augs)
            {
                try {
                    fContentHandler.EndDocument();
                } catch (SAXException e) {
                    throw new XNIException(e);
                }
            }

            public override void ProcessingInstruction(string target, XMLString data, Augmentations augs)
            {
                try {
                    fContentHandler.ProcessingInstruction(target,data.ToString());
                } catch (SAXException e) {
                    throw new XNIException(e);
                }
            }

            public override void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
            {
                try {
                    // start namespace prefix mappings
                    int count = fNamespaceContext.DeclaredPrefixCount;
                    if (count > 0) {
                        string prefix = null;
                        string uri1 = null;
                        for (int i = 0; i < count; i++) {
                            prefix = fNamespaceContext.GetDeclaredPrefixAt(i);
                            uri1 = fNamespaceContext.GetURI(prefix);
                            fContentHandler.StartPrefixMapping(prefix, (uri1 == null)?"":uri1);
                        }
                    }

                    string uri = element.uri != null ? element.uri : "";
                    string localpart = element.localpart;
                    fAttributesProxy.Attributes = attributes;
                    fContentHandler.StartElement(uri, localpart, element.rawname, fAttributesProxy);
                } catch( SAXException e ) {
                    throw new XNIException(e);
                }
            }

            public override void EndElement(QName element, Augmentations augs)
            {
                try {
                    string uri = element.uri != null ? element.uri : "";
                    string localpart = element.localpart;
                    fContentHandler.EndElement(uri, localpart, element.rawname);

                    // send endPrefixMapping events
                    int count = fNamespaceContext.DeclaredPrefixCount;
                    if (count > 0) {
                        for (int i = 0; i < count; i++) {
                            fContentHandler.EndPrefixMapping(fNamespaceContext.GetDeclaredPrefixAt(i));
                        }
                    }
                } catch( SAXException e ) {
                    throw new XNIException(e);
                }
            }

            public override void EmptyElement(QName element, XMLAttributes attributes, Augmentations augs)
            {
                StartElement(element,attributes,augs);
                EndElement(element,augs);
            }

            public override void Characters(XMLString text, Augmentations augs)
            {
                try {
                    fContentHandler.Characters(text.ch,text.offset,text.length);
                } catch (SAXException e) {
                    throw new XNIException(e);
                }
            }

            public override void IgnorableWhitespace(XMLString text, Augmentations augs)
            {
                try {
                    fContentHandler.IgnorableWhitespace(text.ch,text.offset,text.length);
                } catch (SAXException e) {
                    throw new XNIException(e);
                }
            }
        }

        private sealed class DraconianErrorHandler : ErrorHandler
        {
            /// <summary>Singleton instance.</summary>
            private static readonly DraconianErrorHandler ERROR_HANDLER_INSTANCE = new DraconianErrorHandler();

            private DraconianErrorHandler()
            {
            }

            /// <summary>Returns the one and only instance of this error handler.</summary>
            public static DraconianErrorHandler GetInstance()
            {
                return ERROR_HANDLER_INSTANCE;
            }

            /// <summary>Warning: Ignore.</summary>
            public void Warning(SAXParseException e)
            {
                // noop
            }

            /// <summary>Error: Throws back SAXParseException.</summary>
            public void Error(SAXParseException e)
            {
                throw e;
            }

            /// <summary>Fatal Error: Throws back SAXParseException.</summary>
            public void FatalError(SAXParseException e)
            {
                throw e;
            }
        }

        // DraconianErrorHandler
        /// <summary>
        /// Compares the given <see cref="Attributes"/> with <see cref="FCurrentAttributes"/>
        /// and update the latter accordingly.
        /// </summary>
        private void UpdateAttributes(Attributes atts)
        {
            int len = atts.Length;
            for( int i=0; i<len; i++ ) {
                string aqn = atts.GetQName(i);
                int j = fCurrentAttributes.GetIndex(aqn);
                string av = atts.GetValue(i);
                if(j==-1) {
                    // newly added attribute. add to the current attribute list.

                    string prefix;
                    int idx = aqn.IndexOf(':');
                    if( idx<0 ) {
                        prefix = null;
                    } else {
                        prefix = Symbolize(aqn.Substring(0, idx));
                    }

                    j = fCurrentAttributes.AddAttribute(
                        new QName(
                            prefix,
                            Symbolize(atts.GetLocalName(i)),
                            Symbolize(aqn),
                            Symbolize(atts.GetURI(i))),
                        atts.GetType(i),av);
                } else {
                    // the attribute is present.
                    if( !av.Equals(fCurrentAttributes.GetValue(j), StringComparison.Ordinal) ) {
                        // but the value was changed.
                        fCurrentAttributes.SetValue(j,av);
                    }
                }

                /** Augmentations augs = fCurrentAttributes.getAugmentations(j);
                augs.putItem( Constants.TYPEINFO,
                    typeInfoProvider.getAttributeTypeInfo(i) );
                augs.putItem( Constants.ID_ATTRIBUTE,
                    typeInfoProvider.isIdAttribute(i)?Boolean.TRUE:Boolean.FALSE ); **/
            }
        }

        private string Symbolize(string s)
        {
            return fSymbolTable.AddSymbol(s);
        }

        /// <summary><see cref="TypeInfoProvider"/> that returns no info.</summary>
        private static readonly TypeInfoProvider noInfoProvider = new NoInfoProvider();

        /// <summary>PORT: Java anonymous ErrorHandlerProxy (the reporter's handler, else draconian).</summary>
        private sealed class ErrorHandlerProxyImpl : ErrorHandlerProxy
        {
            private readonly JAXPValidatorComponent outer;

            internal ErrorHandlerProxyImpl(JAXPValidatorComponent outer)
            {
                this.outer = outer;
            }

            protected internal override XMLErrorHandler ErrorHandler
            {
                get
                {
                    XMLErrorHandler handler = outer.fErrorReporter.ErrorHandler;
                    if(handler!=null)   return handler;
                    return new ErrorHandlerWrapper(DraconianErrorHandler.GetInstance());
                }
            }
        }

        /// <summary>PORT: Java anonymous LSResourceResolver over the XNI entity resolver.</summary>
        private sealed class ResourceResolver : LSResourceResolver
        {
            private readonly JAXPValidatorComponent outer;

            internal ResourceResolver(JAXPValidatorComponent outer)
            {
                this.outer = outer;
            }

            public LSInput ResolveResource(string type,string ns, string publicId, string systemId, string baseUri) {
                if(outer.fEntityResolver==null)   return null;
                try {
                    XMLInputSource @is = outer.fEntityResolver.ResolveEntity(
                        new XMLResourceIdentifierImpl(publicId,systemId,baseUri,null));
                    if(@is==null)    return null;

                    LSInput di = new DOMInputImpl();
                    di.BaseURI = @is.BaseSystemId;
                    di.ByteStream = @is.ByteStream;
                    di.CharacterStream = @is.CharacterStream;
                    di.Encoding = @is.Encoding;
                    di.PublicId = @is.PublicId;
                    di.SystemId = @is.SystemId;

                    return di;
                } catch( IOException e ) {
                    // erors thrown by the callback is not supposed to be
                    // reported to users.
                    throw new XNIException(e);
                }
            }
        }

        /// <summary>PORT: Java anonymous <see cref="TypeInfoProvider"/> that returns no info.</summary>
        private sealed class NoInfoProvider : TypeInfoProvider
        {
            public override TypeInfo ElementTypeInfo
            {
                get { return null; }
            }
            public override TypeInfo GetAttributeTypeInfo(int index) {
                return null;
            }
            public TypeInfo GetAttributeTypeInfo(string attributeQName) {
                return null;
            }
            public TypeInfo GetAttributeTypeInfo(string attributeUri, string attributeLocalName) {
                return null;
            }
            public override bool IsIdAttribute(int index) {
                return false;
            }
            public override bool IsSpecified(int index) {
                return false;
            }
        }

        //
        //
        // XMLComponent implementation.
        //
        //
        
        // no property/feature supported
        public string[] RecognizedFeatures
        {
            get
            {
                return null;
            }
        }

        public void SetFeature(string featureId, bool state)
        {
        }

        public string[] RecognizedProperties
        {
            get
            {
                return new string[]{ENTITY_MANAGER, ERROR_REPORTER, SYMBOL_TABLE};
            }
        }

        public void SetProperty(string propertyId, object value)
        {
        }

        public bool? GetFeatureDefault(string featureId)
        {
            return null;
        }

        public object GetPropertyDefault(string propertyId)
        {
            return null;
        }
    }
}
