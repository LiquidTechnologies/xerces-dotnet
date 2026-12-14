/*
 * Copyright (c) 2004 World Wide Web Consortium,
 *
 * (Massachusetts Institute of Technology, European Research Consortium for
 * Informatics and Mathematics, Keio University). All Rights Reserved. This
 * work is distributed under the W3C(r) Software License [1] in the hope that
 * it will be useful, but WITHOUT ANY WARRANTY; without even the implied
 * warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
 *
 * [1] http://www.w3.org/Consortium/Legal/2002/copyright-software-20021231
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/w3c/dom/ls/LSParser.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls
{
    /// <summary>
    /// An interface to an object that is able to build, or augment, a DOM tree
    /// from various input sources.
    ///  <c>LSParser</c> provides an API for parsing XML and building the
    /// corresponding DOM document structure. A <c>LSParser</c> instance
    /// can be obtained by invoking the
    /// <c>DOMImplementationLS.createLSParser()</c> method.
    ///  As specified in [<a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>DOM Level 3 Core</a>]
    /// , when a document is first made available via the LSParser:
    /// <ul>
    /// <li> there will
    /// never be two adjacent nodes of type NODE_TEXT, and there will never be
    /// empty text nodes.
    /// </li>
    /// <li> it is expected that the <c>value</c> and
    /// <c>nodeValue</c> attributes of an <c>Attr</c> node initially
    /// return the <a href='http://www.w3.org/TR/2004/REC-xml-20040204#AVNormalize'>XML 1.0
    /// normalized value</a>. However, if the parameters "<a href='http://www.w3.org/TR/DOM-Level-3-Core/core.html#parameter-validate-if-schema'>
    /// validate-if-schema</a>" and "<a href='http://www.w3.org/TR/DOM-Level-3-Core/core.html#parameter-datatype-normalization'>
    /// datatype-normalization</a>" are set to <c>true</c>, depending on the attribute normalization
    /// used, the attribute values may differ from the ones obtained by the XML
    /// 1.0 attribute normalization. If the parameters "<a href='http://www.w3.org/TR/DOM-Level-3-Core/core.html#parameter-datatype-normalization'>
    /// datatype-normalization</a>" is set to <c>false</c>, the XML 1.0 attribute normalization is
    /// guaranteed to occur, and if the attributes list does not contain
    /// namespace declarations, the <c>attributes</c> attribute on
    /// <c>Element</c> node represents the property <b>[attributes]</b> defined in [<a href='http://www.w3.org/TR/2004/REC-xml-infoset-20040204/'>XML Information Set</a>]
    /// .
    /// </li>
    /// </ul>
    ///  Asynchronous <c>LSParser</c> objects are expected to also
    /// implement the <c>events::EventTarget</c> interface so that event
    /// listeners can be registered on asynchronous <c>LSParser</c>
    /// objects.
    ///  Events supported by asynchronous <c>LSParser</c> objects are:
    /// <dl>
    /// <dt>load</dt>
    /// <dd>
    ///  The <c>LSParser</c> finishes to load the document. See also the
    /// definition of the <c>LSLoadEvent</c> interface. </dd>
    /// <dt>progress</dt>
    /// <dd> The
    /// <c>LSParser</c> signals progress as data is parsed.  This
    /// specification does not attempt to define exactly when progress events
    /// should be dispatched. That is intentionally left as
    /// implementation-dependent. Here is one example of how an application might
    /// dispatch progress events: Once the parser starts receiving data, a
    /// progress event is dispatched to indicate that the parsing starts. From
    /// there on, a progress event is dispatched for every 4096 bytes of data
    /// that is received and processed. This is only one example, though, and
    /// implementations can choose to dispatch progress events at any time while
    /// parsing, or not dispatch them at all.  See also the definition of the
    /// <c>LSProgressEvent</c> interface. </dd>
    /// </dl>
    /// <p ><b>Note:</b>  All events defined in this specification use the
    /// namespace URI <c>"http://www.w3.org/2002/DOMLS"</c>.
    ///  While parsing an input source, errors are reported to the application
    /// through the error handler (<c>LSParser.domConfig</c>'s "<a href='http://www.w3.org/TR/DOM-Level-3-Core/core.html#parameter-error-handler'>
    /// error-handler</a>" parameter). This specification does in no way try to define all possible
    /// errors that can occur while parsing XML, or any other markup, but some
    /// common error cases are defined. The types (<c>DOMError.type</c>) of
    /// errors and warnings defined by this specification are:
    /// <dl>
    /// <dt>
    /// <c>"check-character-normalization-failure" [error]</c> </dt>
    /// <dd> Raised if
    /// the parameter "<a href='http://www.w3.org/TR/DOM-Level-3-Core/core.html#parameter-check-character-normalization'>
    /// check-character-normalization</a>" is set to true and a string is encountered that fails normalization
    /// checking. </dd>
    /// <dt><c>"doctype-not-allowed" [fatal]</c></dt>
    /// <dd> Raised if the
    /// configuration parameter "disallow-doctype" is set to <c>true</c>
    /// and a doctype is encountered. </dd>
    /// <dt><c>"no-input-specified" [fatal]</c></dt>
    /// <dd>
    /// Raised when loading a document and no input is specified in the
    /// <c>LSInput</c> object. </dd>
    /// <dt>
    /// <c>"pi-base-uri-not-preserved" [warning]</c></dt>
    /// <dd> Raised if a processing
    /// instruction is encountered in a location where the base URI of the
    /// processing instruction can not be preserved.  One example of a case where
    /// this warning will be raised is if the configuration parameter "<a href='http://www.w3.org/TR/DOM-Level-3-Core/core.html#parameter-entities'>
    /// entities</a>" is set to <c>false</c> and the following XML file is parsed:
    /// <pre>
    /// &lt;!DOCTYPE root [ &lt;!ENTITY e SYSTEM 'subdir/myentity.ent' ]&gt;
    /// &lt;root&gt; &amp;e; &lt;/root&gt;</pre>
    ///  And <c>subdir/myentity.ent</c>
    /// contains:
    /// <pre>&lt;one&gt; &lt;two/&gt; &lt;/one&gt; &lt;?pi 3.14159?&gt;
    /// &lt;more/&gt;</pre>
    /// </dd>
    /// <dt><c>"unbound-prefix-in-entity" [warning]</c></dt>
    /// <dd> An
    /// implementation dependent warning that may be raised if the configuration
    /// parameter "<a href='http://www.w3.org/TR/DOM-Level-3-Core/core.html#parameter-namespaces'>
    /// namespaces</a>" is set to <c>true</c> and an unbound namespace prefix is
    /// encountered in an entity's replacement text. Raising this warning is not
    /// enforced since some existing parsers may not recognize unbound namespace
    /// prefixes in the replacement text of entities. </dd>
    /// <dt>
    /// <c>"unknown-character-denormalization" [fatal]</c></dt>
    /// <dd> Raised if the
    /// configuration parameter "ignore-unknown-character-denormalizations" is
    /// set to <c>false</c> and a character is encountered for which the
    /// processor cannot determine the normalization properties. </dd>
    /// <dt>
    /// <c>"unsupported-encoding" [fatal]</c></dt>
    /// <dd> Raised if an unsupported
    /// encoding is encountered. </dd>
    /// <dt><c>"unsupported-media-type" [fatal]</c></dt>
    /// <dd>
    /// Raised if the configuration parameter "supported-media-types-only" is set
    /// to <c>true</c> and an unsupported media type is encountered. </dd>
    /// </dl>
    ///  In addition to raising the defined errors and warnings, implementations
    /// are expected to raise implementation specific errors and warnings for any
    /// other error and warning cases such as IO errors (file not found,
    /// permission denied,...), XML well-formedness errors, and so on.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-LS-20040407'>Document Object Model (DOM) Level 3 Load
    /// and Save Specification</a>.
    /// </summary>
    public interface LSParser
    {
        /// <summary>
        /// The <c>DOMConfiguration</c> object used when parsing an input
        /// source. This <c>DOMConfiguration</c> is specific to the parse
        /// operation. No parameter values from this <c>DOMConfiguration</c>
        ///  object are passed automatically to the <c>DOMConfiguration</c>
        /// object on the <c>Document</c> that is created, or used, by the
        /// parse operation. The DOM application is responsible for passing any
        /// needed parameter values from this <c>DOMConfiguration</c>
        /// object to the <c>DOMConfiguration</c> object referenced by the
        /// <c>Document</c> object.
        /// <br> In addition to the parameters recognized in on the <a href='http://www.w3.org/TR/DOM-Level-3-Core/core.html#DOMConfiguration'>
        /// DOMConfiguration</a> interface defined in [<a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>DOM Level 3 Core</a>]
        /// , the <c>DOMConfiguration</c> objects for <c>LSParser</c>
        /// add or modify the following parameters:
        /// <dl>
        /// <dt>
        /// <c>"charset-overrides-xml-encoding"</c></dt>
        /// <dd>
        /// <dl>
        /// <dt><c>true</c></dt>
        /// <dd>[<em>optional</em>] (<em>default</em>) If a higher level protocol such as HTTP [<a href='http://www.ietf.org/rfc/rfc2616.txt'>IETF RFC 2616</a>] provides an
        /// indication of the character encoding of the input stream being
        /// processed, that will override any encoding specified in the XML
        /// declaration or the Text declaration (see also section 4.3.3,
        /// "Character Encoding in Entities", in [<a href='http://www.w3.org/TR/2004/REC-xml-20040204'>XML 1.0</a>]).
        /// Explicitly setting an encoding in the <c>LSInput</c> overrides
        /// any encoding from the protocol. </dd>
        /// <dt><c>false</c></dt>
        /// <dd>[<em>required</em>] The parser ignores any character set encoding information from
        /// higher-level protocols. </dd>
        /// </dl></dd>
        /// <dt><c>"disallow-doctype"</c></dt>
        /// <dd>
        /// <dl>
        /// <dt>
        /// <c>true</c></dt>
        /// <dd>[<em>optional</em>] Throw a fatal <b>"doctype-not-allowed"</b> error if a doctype node is found while parsing the document. This is
        /// useful when dealing with things like SOAP envelopes where doctype
        /// nodes are not allowed. </dd>
        /// <dt><c>false</c></dt>
        /// <dd>[<em>required</em>] (<em>default</em>) Allow doctype nodes in the document. </dd>
        /// </dl></dd>
        /// <dt>
        /// <c>"ignore-unknown-character-denormalizations"</c></dt>
        /// <dd>
        /// <dl>
        /// <dt>
        /// <c>true</c></dt>
        /// <dd>[<em>required</em>] (<em>default</em>) If, while verifying full normalization when [<a href='http://www.w3.org/TR/2004/REC-xml11-20040204/'>XML 1.1</a>] is
        /// supported, a processor encounters characters for which it cannot
        /// determine the normalization properties, then the processor will
        /// ignore any possible denormalizations caused by these characters.
        /// This parameter is ignored for [<a href='http://www.w3.org/TR/2004/REC-xml-20040204'>XML 1.0</a>]. </dd>
        /// <dt>
        /// <c>false</c></dt>
        /// <dd>[<em>optional</em>] Report an fatal <b>"unknown-character-denormalization"</b> error if a character is encountered for which the processor cannot
        /// determine the normalization properties. </dd>
        /// </dl></dd>
        /// <dt><c>"infoset"</c></dt>
        /// <dd> See
        /// the definition of <c>DOMConfiguration</c> for a description of
        /// this parameter. Unlike in [<a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>DOM Level 3 Core</a>]
        /// , this parameter will default to <c>true</c> for
        /// <c>LSParser</c>. </dd>
        /// <dt><c>"namespaces"</c></dt>
        /// <dd>
        /// <dl>
        /// <dt><c>true</c></dt>
        /// <dd>[<em>required</em>] (<em>default</em>) Perform the namespace processing as defined in [<a href='http://www.w3.org/TR/1999/REC-xml-names-19990114/'>XML Namespaces</a>]
        ///  and [<a href='http://www.w3.org/TR/2004/REC-xml-names11-20040204/'>XML Namespaces 1.1</a>]
        /// . </dd>
        /// <dt><c>false</c></dt>
        /// <dd>[<em>optional</em>] Do not perform the namespace processing. </dd>
        /// </dl></dd>
        /// <dt>
        /// <c>"resource-resolver"</c></dt>
        /// <dd>[<em>required</em>] A reference to a <c>LSResourceResolver</c> object, or null. If
        /// the value of this parameter is not null when an external resource
        /// (such as an external XML entity or an XML schema location) is
        /// encountered, the implementation will request that the
        /// <c>LSResourceResolver</c> referenced in this parameter resolves
        /// the resource. </dd>
        /// <dt><c>"supported-media-types-only"</c></dt>
        /// <dd>
        /// <dl>
        /// <dt>
        /// <c>true</c></dt>
        /// <dd>[<em>optional</em>] Check that the media type of the parsed resource is a supported media
        /// type. If an unsupported media type is encountered, a fatal error of
        /// type <b>"unsupported-media-type"</b> will be raised. The media types defined in [<a href='http://www.ietf.org/rfc/rfc3023.txt'>IETF RFC 3023</a>] must always
        /// be accepted. </dd>
        /// <dt><c>false</c></dt>
        /// <dd>[<em>required</em>] (<em>default</em>) Accept any media type. </dd>
        /// </dl></dd>
        /// <dt><c>"validate"</c></dt>
        /// <dd> See the definition of
        /// <c>DOMConfiguration</c> for a description of this parameter.
        /// Unlike in [<a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>DOM Level 3 Core</a>]
        /// , the processing of the internal subset is always accomplished, even
        /// if this parameter is set to <c>false</c>. </dd>
        /// <dt>
        /// <c>"validate-if-schema"</c></dt>
        /// <dd> See the definition of
        /// <c>DOMConfiguration</c> for a description of this parameter.
        /// Unlike in [<a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>DOM Level 3 Core</a>]
        /// , the processing of the internal subset is always accomplished, even
        /// if this parameter is set to <c>false</c>. </dd>
        /// <dt>
        /// <c>"well-formed"</c></dt>
        /// <dd> See the definition of
        /// <c>DOMConfiguration</c> for a description of this parameter.
        /// Unlike in [<a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>DOM Level 3 Core</a>]
        /// , this parameter cannot be set to <c>false</c>. </dd>
        /// </dl>
        /// </summary>
        DOMConfiguration DomConfig { get; }

        /// <summary>
        /// When a filter is provided, the implementation will call out to the
        /// filter as it is constructing the DOM tree structure. The filter can
        /// choose to remove elements from the document being constructed, or to
        /// terminate the parsing early.
        /// <br> The filter is invoked after the operations requested by the
        /// <c>DOMConfiguration</c> parameters have been applied. For
        /// example, if "<a href='http://www.w3.org/TR/DOM-Level-3-Core/core.html#parameter-validate'>
        /// validate</a>" is set to <c>true</c>, the validation is done before invoking the
        /// filter.
        /// </summary>
        LSParserFilter? Filter { get; set; }

        /// <summary>
        /// <c>true</c> if the <c>LSParser</c> is asynchronous,
        /// <c>false</c> if it is synchronous.
        /// </summary>
        bool Async { get; }

        /// <summary>
        /// <c>true</c> if the <c>LSParser</c> is currently busy
        /// loading a document, otherwise <c>false</c>.
        /// </summary>
        bool Busy { get; }

        /// <summary>
        /// Parse an XML document from a resource identified by a
        /// <c>LSInput</c>.
        /// </summary>
        /// <param name="input">
        /// The <c>LSInput</c> from which the source of the
        ///   document is to be read.
        /// </param>
        /// <returns>
        /// If the <c>LSParser</c> is a synchronous
        ///   <c>LSParser</c>, the newly created and populated
        ///   <c>Document</c> is returned. If the <c>LSParser</c> is
        ///   asynchronous, <c>null</c> is returned since the document
        ///   object may not yet be constructed when this method returns.
        /// </returns>
        /// <exception cref="DOMException">
        /// INVALID_STATE_ERR: Raised if the <c>LSParser</c>'s
        ///   <c>LSParser.busy</c> attribute is <c>true</c>.
        /// </exception>
        /// <exception cref="LSException">
        /// PARSE_ERR: Raised if the <c>LSParser</c> was unable to load
        ///   the XML document. DOM applications should attach a
        ///   <c>DOMErrorHandler</c> using the parameter "<a href='http://www.w3.org/TR/DOM-Level-3-Core/core.html#parameter-error-handler'>
        ///   error-handler</a>" if they wish to get details on the error.
        /// </exception>
        Document? Parse(LSInput input);

        /// <summary>
        /// Parse an XML document from a location identified by a URI reference [<a href='http://www.ietf.org/rfc/rfc2396.txt'>IETF RFC 2396</a>]. If the URI
        /// contains a fragment identifier (see section 4.1 in [<a href='http://www.ietf.org/rfc/rfc2396.txt'>IETF RFC 2396</a>]), the
        /// behavior is not defined by this specification, future versions of
        /// this specification may define the behavior.
        /// </summary>
        /// <param name="uri">The location of the XML document to be read.</param>
        /// <returns>
        /// If the <c>LSParser</c> is a synchronous
        ///   <c>LSParser</c>, the newly created and populated
        ///   <c>Document</c> is returned, or <c>null</c> if an error
        ///   occured. If the <c>LSParser</c> is asynchronous,
        ///   <c>null</c> is returned since the document object may not yet
        ///   be constructed when this method returns.
        /// </returns>
        /// <exception cref="DOMException">
        /// INVALID_STATE_ERR: Raised if the <c>LSParser.busy</c>
        ///   attribute is <c>true</c>.
        /// </exception>
        /// <exception cref="LSException">
        /// PARSE_ERR: Raised if the <c>LSParser</c> was unable to load
        ///   the XML document. DOM applications should attach a
        ///   <c>DOMErrorHandler</c> using the parameter "<a href='http://www.w3.org/TR/DOM-Level-3-Core/core.html#parameter-error-handler'>
        ///   error-handler</a>" if they wish to get details on the error.
        /// </exception>
        Document? ParseURI(string uri);

        /// <summary>
        /// Parse an XML fragment from a resource identified by a
        /// <c>LSInput</c> and insert the content into an existing document
        /// at the position specified with the <c>context</c> and
        /// <c>action</c> arguments. When parsing the input stream, the
        /// context node (or its parent, depending on where the result will be
        /// inserted) is used for resolving unbound namespace prefixes. The
        /// context node's <c>ownerDocument</c> node (or the node itself if
        /// the node of type <c>DOCUMENT_NODE</c>) is used to resolve
        /// default attributes and entity references.
        /// <br> As the new data is inserted into the document, at least one
        /// mutation event is fired per new immediate child or sibling of the
        /// context node.
        /// <br> If the context node is a <c>Document</c> node and the action
        /// is <c>ACTION_REPLACE_CHILDREN</c>, then the document that is
        /// passed as the context node will be changed such that its
        /// <c>xmlEncoding</c>, <c>documentURI</c>,
        /// <c>xmlVersion</c>, <c>inputEncoding</c>,
        /// <c>xmlStandalone</c>, and all other such attributes are set to
        /// what they would be set to if the input source was parsed using
        /// <c>LSParser.parse()</c>.
        /// <br> This method is always synchronous, even if the
        /// <c>LSParser</c> is asynchronous (<c>LSParser.async</c> is
        /// <c>true</c>).
        /// <br> If an error occurs while parsing, the caller is notified through
        /// the <c>ErrorHandler</c> instance associated with the "<a href='http://www.w3.org/TR/DOM-Level-3-Core/core.html#parameter-error-handler'>
        /// error-handler</a>" parameter of the <c>DOMConfiguration</c>.
        /// <br> When calling <c>parseWithContext</c>, the values of the
        /// following configuration parameters will be ignored and their default
        /// values will always be used instead: "<a href='http://www.w3.org/TR/DOM-Level-3-Core/core.html#parameter-validate'>
        /// validate</a>", "<a href='http://www.w3.org/TR/DOM-Level-3-Core/core.html#parameter-validate-if-schema'>
        /// validate-if-schema</a>", and "<a href='http://www.w3.org/TR/DOM-Level-3-Core/core.html#parameter-element-content-whitespace'>
        /// element-content-whitespace</a>". Other parameters will be treated normally, and the parser is expected
        /// to call the <c>LSParserFilter</c> just as if a whole document
        /// was parsed.
        /// </summary>
        /// <param name="input">
        /// The <c>LSInput</c> from which the source document
        ///   is to be read. The source document must be an XML fragment, i.e.
        ///   anything except a complete XML document (except in the case where
        ///   the context node of type <c>DOCUMENT_NODE</c>, and the action
        ///   is <c>ACTION_REPLACE_CHILDREN</c>), a DOCTYPE (internal
        ///   subset), entity declaration(s), notation declaration(s), or XML or
        ///   text declaration(s).
        /// </param>
        /// <param name="contextArg">
        /// The node that is used as the context for the data
        ///   that is being parsed. This node must be a <c>Document</c>
        ///   node, a <c>DocumentFragment</c> node, or a node of a type
        ///   that is allowed as a child of an <c>Element</c> node, e.g. it
        ///   cannot be an <c>Attribute</c> node.
        /// </param>
        /// <param name="action">
        /// This parameter describes which action should be taken
        ///   between the new set of nodes being inserted and the existing
        ///   children of the context node. The set of possible actions is
        ///   defined in <c>ACTION_TYPES</c> above.
        /// </param>
        /// <returns>
        /// Return the node that is the result of the parse operation. If
        ///   the result is more than one top-level node, the first one is
        ///   returned.
        /// </returns>
        /// <exception cref="DOMException">
        /// HIERARCHY_REQUEST_ERR: Raised if the content cannot replace, be
        ///   inserted before, after, or as a child of the context node (see also
        ///   <c>Node.insertBefore</c> or <c>Node.replaceChild</c> in [<a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>DOM Level 3 Core</a>]
        ///   ).
        ///   <br> NOT_SUPPORTED_ERR: Raised if the <c>LSParser</c> doesn't
        ///   support this method, or if the context node is of type
        ///   <c>Document</c> and the DOM implementation doesn't support
        ///   the replacement of the <c>DocumentType</c> child or
        ///   <c>Element</c> child.
        ///   <br> NO_MODIFICATION_ALLOWED_ERR: Raised if the context node is a
        ///   read only node and the content is being appended to its child list,
        ///   or if the parent node of the context node is read only node and the
        ///   content is being inserted in its child list.
        ///   <br> INVALID_STATE_ERR: Raised if the <c>LSParser.busy</c>
        ///   attribute is <c>true</c>.
        /// </exception>
        /// <exception cref="LSException">
        /// PARSE_ERR: Raised if the <c>LSParser</c> was unable to load
        ///   the XML fragment. DOM applications should attach a
        ///   <c>DOMErrorHandler</c> using the parameter "<a href='http://www.w3.org/TR/DOM-Level-3-Core/core.html#parameter-error-handler'>
        ///   error-handler</a>" if they wish to get details on the error.
        /// </exception>
        Node? ParseWithContext(LSInput input, Node contextArg, short action);

        /// <summary>
        /// Abort the loading of the document that is currently being loaded by
        /// the <c>LSParser</c>. If the <c>LSParser</c> is currently
        /// not busy, a call to this method does nothing.
        /// </summary>
        void Abort();
    }

    /// <summary>Constants of <see cref="LSParser"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class LSParserConstants
    {
        // ACTION_TYPES
        /// <summary>
        /// Append the result of the parse operation as children of the context
        /// node. For this action to work, the context node must be an
        /// <c>Element</c> or a <c>DocumentFragment</c>.
        /// </summary>
        public const short ACTION_APPEND_AS_CHILDREN = 1;

        /// <summary>
        /// Replace all the children of the context node with the result of the
        /// parse operation. For this action to work, the context node must be an
        /// <c>Element</c>, a <c>Document</c>, or a
        /// <c>DocumentFragment</c>.
        /// </summary>
        public const short ACTION_REPLACE_CHILDREN = 2;

        /// <summary>
        /// Insert the result of the parse operation as the immediately preceding
        /// sibling of the context node. For this action to work the context
        /// node's parent must be an <c>Element</c> or a
        /// <c>DocumentFragment</c>.
        /// </summary>
        public const short ACTION_INSERT_BEFORE = 3;

        /// <summary>
        /// Insert the result of the parse operation as the immediately following
        /// sibling of the context node. For this action to work the context
        /// node's parent must be an <c>Element</c> or a
        /// <c>DocumentFragment</c>.
        /// </summary>
        public const short ACTION_INSERT_AFTER = 4;

        /// <summary>
        /// Replace the context node with the result of the parse operation. For
        /// this action to work, the context node must have a parent, and the
        /// parent must be an <c>Element</c> or a
        /// <c>DocumentFragment</c>.
        /// </summary>
        public const short ACTION_REPLACE = 5;
    }
}
