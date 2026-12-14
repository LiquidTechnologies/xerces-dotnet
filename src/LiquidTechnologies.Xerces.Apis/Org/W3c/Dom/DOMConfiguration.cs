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
// (org/w3c/dom/DOMConfiguration.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom
{
    /// <summary>
    /// The <c>DOMConfiguration</c> interface represents the configuration
    /// of a document and maintains a table of recognized parameters. Using the
    /// configuration, it is possible to change
    /// <c>Document.normalizeDocument()</c> behavior, such as replacing the
    /// <c>CDATASection</c> nodes with <c>Text</c> nodes or
    /// specifying the type of the schema that must be used when the validation
    /// of the <c>Document</c> is requested. <c>DOMConfiguration</c>
    /// objects are also used in [<a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-LS-20040407'>DOM Level 3 Load and Save</a>]
    ///  in the <c>DOMParser</c> and <c>DOMSerializer</c> interfaces.
    ///  The parameter names used by the <c>DOMConfiguration</c> object
    /// are defined throughout the DOM Level 3 specifications. Names are
    /// case-insensitive. To avoid possible conflicts, as a convention, names
    /// referring to parameters defined outside the DOM specification should be
    /// made unique. Because parameters are exposed as properties in the , names
    /// are recommended to follow the section 5.16 Identifiers of [Unicode] with the addition of the character '-' (HYPHEN-MINUS) but it is not
    /// enforced by the DOM implementation. DOM Level 3 Core Implementations are
    /// required to recognize all parameters defined in this specification. Some
    /// parameter values may also be required to be supported by the
    /// implementation. Refer to the definition of the parameter to know if a
    /// value must be supported or not.
    /// <p ><b>Note:</b>  Parameters are similar to features and properties used in
    /// SAX2 [<a href='http://www.saxproject.org/'>SAX</a>].
    ///  The following list of parameters defined in the DOM:
    /// <dl>
    /// <dt>
    /// <c>"canonical-form"</c></dt>
    /// <dd>
    /// <dl>
    /// <dt><c>true</c></dt>
    /// <dd>[<em>optional</em>] Canonicalize the document according to the rules specified in [<a href='http://www.w3.org/TR/2001/REC-xml-c14n-20010315'>Canonical XML</a>],
    /// such as removing the <c>DocumentType</c> node (if any) from the
    /// tree, or removing superfluous namespace declarations from each element.
    /// Note that this is limited to what can be represented in the DOM; in
    /// particular, there is no way to specify the order of the attributes in the
    /// DOM. In addition,  Setting this parameter to <c>true</c> will also
    /// set the state of the parameters listed below. Later changes to the state
    /// of one of those parameters will revert "canonical-form" back to
    /// <c>false</c>. Parameters set to <c>false</c>: "entities", "
    /// normalize-characters", "cdata-sections". Parameters set to
    /// <c>true</c>: "namespaces", "namespace-declarations", "well-formed",
    /// "element-content-whitespace". Other parameters are not changed unless
    /// explicitly specified in the description of the parameters.</dd>
    /// <dt>
    /// <c>false</c></dt>
    /// <dd>[<em>required</em>] (<em>default</em>)Do not canonicalize the document.</dd>
    /// </dl></dd>
    /// <dt><c>"cdata-sections"</c></dt>
    /// <dd>
    /// <dl>
    /// <dt>
    /// <c>true</c></dt>
    /// <dd>[<em>required</em>] (<em>default</em>)Keep <c>CDATASection</c> nodes in the document.</dd>
    /// <dt><c>false</c></dt>
    /// <dd>[<em>required</em>]Transform <c>CDATASection</c> nodes in the document into
    /// <c>Text</c> nodes. The new <c>Text</c> node is then combined
    /// with any adjacent <c>Text</c> node.</dd>
    /// </dl></dd>
    /// <dt>
    /// <c>"check-character-normalization"</c></dt>
    /// <dd>
    /// <dl>
    /// <dt><c>true</c></dt>
    /// <dd>[<em>optional</em>] Check if the characters in the document are <a href='http://www.w3.org/TR/2004/REC-xml11-20040204/#dt-fullnorm'>fully
    /// normalized</a>, as defined in appendix B of [<a href='http://www.w3.org/TR/2004/REC-xml11-20040204/'>XML 1.1</a>]. When a
    /// sequence of characters is encountered that fails normalization checking,
    /// an error with the <c>DOMError.type</c> equals to
    /// "check-character-normalization-failure" is issued. </dd>
    /// <dt><c>false</c></dt>
    /// <dd>[<em>required</em>] (<em>default</em>)Do not check if characters are normalized.</dd>
    /// </dl></dd>
    /// <dt><c>"comments"</c></dt>
    /// <dd>
    /// <dl>
    /// <dt>
    /// <c>true</c></dt>
    /// <dd>[<em>required</em>] (<em>default</em>)Keep <c>Comment</c> nodes in the document.</dd>
    /// <dt><c>false</c></dt>
    /// <dd>[<em>required</em>]Discard <c>Comment</c> nodes in the document.</dd>
    /// </dl></dd>
    /// <dt>
    /// <c>"datatype-normalization"</c></dt>
    /// <dd>
    /// <dl>
    /// <dt><c>true</c></dt>
    /// <dd>[<em>optional</em>] Expose schema normalized values in the tree, such as <a href='http://www.w3.org/TR/2001/REC-xmlschema-1-20010502/#key-nv'>XML
    /// Schema normalized values</a> in the case of XML Schema. Since this parameter requires to have schema
    /// information, the "validate" parameter will also be set to
    /// <c>true</c>. Having this parameter activated when "validate" is
    /// <c>false</c> has no effect and no schema-normalization will happen.
    /// <p ><b>Note:</b>  Since the document contains the result of the XML 1.0
    /// processing, this parameter does not apply to attribute value
    /// normalization as defined in section 3.3.3 of [<a href='http://www.w3.org/TR/2004/REC-xml-20040204'>XML 1.0</a>] and is only
    /// meant for schema languages other than Document Type Definition (DTD). </dd>
    /// <dt>
    /// <c>false</c></dt>
    /// <dd>[<em>required</em>] (<em>default</em>) Do not perform schema normalization on the tree. </dd>
    /// </dl></dd>
    /// <dt>
    /// <c>"element-content-whitespace"</c></dt>
    /// <dd>
    /// <dl>
    /// <dt><c>true</c></dt>
    /// <dd>[<em>required</em>] (<em>default</em>)Keep all whitespaces in the document.</dd>
    /// <dt><c>false</c></dt>
    /// <dd>[<em>optional</em>] Discard all <c>Text</c> nodes that contain whitespaces in element
    /// content, as described in <a href='http://www.w3.org/TR/2004/REC-xml-infoset-20040204#infoitem.character'>
    /// [element content whitespace]</a>. The implementation is expected to use the attribute
    /// <c>Text.isElementContentWhitespace</c> to determine if a
    /// <c>Text</c> node should be discarded or not.</dd>
    /// </dl></dd>
    /// <dt><c>"entities"</c></dt>
    /// <dd>
    /// <dl>
    /// <dt>
    /// <c>true</c></dt>
    /// <dd>[<em>required</em>] (<em>default</em>)Keep <c>EntityReference</c> nodes in the document.</dd>
    /// <dt>
    /// <c>false</c></dt>
    /// <dd>[<em>required</em>] Remove all <c>EntityReference</c> nodes from the document,
    /// putting the entity expansions directly in their place. <c>Text</c>
    /// nodes are normalized, as defined in <c>Node.normalize</c>. Only <a href='http://www.w3.org/TR/2004/REC-xml-infoset-20040204/#infoitem.rse'>
    /// unexpanded entity references</a> are kept in the document. </dd>
    /// </dl>
    /// <p ><b>Note:</b>  This parameter does not affect <c>Entity</c> nodes. </dd>
    /// <dt>
    /// <c>"error-handler"</c></dt>
    /// <dd>[<em>required</em>] Contains a <c>DOMErrorHandler</c> object. If an error is
    /// encountered in the document, the implementation will call back the
    /// <c>DOMErrorHandler</c> registered using this parameter. The
    /// implementation may provide a default <c>DOMErrorHandler</c> object.
    ///  When called, <c>DOMError.relatedData</c> will contain the closest
    /// node to where the error occurred. If the implementation is unable to
    /// determine the node where the error occurs,
    /// <c>DOMError.relatedData</c> will contain the <c>Document</c>
    /// node. Mutations to the document from within an error handler will result
    /// in implementation dependent behavior. </dd>
    /// <dt><c>"infoset"</c></dt>
    /// <dd>
    /// <dl>
    /// <dt>
    /// <c>true</c></dt>
    /// <dd>[<em>required</em>]Keep in the document the information defined in the XML Information Set [<a href='http://www.w3.org/TR/2004/REC-xml-infoset-20040204/'>XML Information Set</a>]
    /// .This forces the following parameters to <c>false</c>: "
    /// validate-if-schema", "entities", "datatype-normalization", "cdata-sections
    /// ".This forces the following parameters to <c>true</c>: "
    /// namespace-declarations", "well-formed", "element-content-whitespace", "
    /// comments", "namespaces".Other parameters are not changed unless
    /// explicitly specified in the description of the parameters. Note that
    /// querying this parameter with <c>getParameter</c> returns
    /// <c>true</c> only if the individual parameters specified above are
    /// appropriately set.</dd>
    /// <dt><c>false</c></dt>
    /// <dd>Setting <c>infoset</c> to
    /// <c>false</c> has no effect.</dd>
    /// </dl></dd>
    /// <dt><c>"namespaces"</c></dt>
    /// <dd>
    /// <dl>
    /// <dt>
    /// <c>true</c></dt>
    /// <dd>[<em>required</em>] (<em>default</em>) Perform the namespace processing as defined in . </dd>
    /// <dt><c>false</c></dt>
    /// <dd>[<em>optional</em>] Do not perform the namespace processing. </dd>
    /// </dl></dd>
    /// <dt>
    /// <c>"namespace-declarations"</c></dt>
    /// <dd> This parameter has no effect if the
    /// parameter "namespaces" is set to <c>false</c>.
    /// <dl>
    /// <dt><c>true</c></dt>
    /// <dd>[<em>required</em>] (<em>default</em>) Include namespace declaration attributes, specified or defaulted from
    /// the schema, in the document. See also the sections "Declaring Namespaces"
    /// in [<a href='http://www.w3.org/TR/1999/REC-xml-names-19990114/'>XML Namespaces</a>]
    ///  and [<a href='http://www.w3.org/TR/2004/REC-xml-names11-20040204/'>XML Namespaces 1.1</a>]
    /// .</dd>
    /// <dt><c>false</c></dt>
    /// <dd>[<em>required</em>]Discard all namespace declaration attributes. The namespace prefixes (
    /// <c>Node.prefix</c>) are retained even if this parameter is set to
    /// <c>false</c>.</dd>
    /// </dl></dd>
    /// <dt><c>"normalize-characters"</c></dt>
    /// <dd>
    /// <dl>
    /// <dt><c>true</c></dt>
    /// <dd>[<em>optional</em>] <a href='http://www.w3.org/TR/2004/REC-xml11-20040204/#dt-fullnorm'>Fully
    /// normalized</a> the characters in the document as defined in appendix B of [<a href='http://www.w3.org/TR/2004/REC-xml11-20040204/'>XML 1.1</a>]. </dd>
    /// <dt>
    /// <c>false</c></dt>
    /// <dd>[<em>required</em>] (<em>default</em>)Do not perform character normalization.</dd>
    /// </dl></dd>
    /// <dt><c>"schema-location"</c></dt>
    /// <dd>[<em>optional</em>] Represent a <c>DOMString</c> object containing a list of URIs,
    /// separated by whitespaces (characters matching the <a href='http://www.w3.org/TR/2004/REC-xml-20040204#NT-S'>nonterminal
    /// production S</a> defined in section 2.3 [<a href='http://www.w3.org/TR/2004/REC-xml-20040204'>XML 1.0</a>]), that
    /// represents the schemas against which validation should occur, i.e. the
    /// current schema. The types of schemas referenced in this list must match
    /// the type specified with <c>schema-type</c>, otherwise the behavior
    /// of an implementation is undefined.  The schemas specified using this
    /// property take precedence to the schema information specified in the
    /// document itself. For namespace aware schema, if a schema specified using
    /// this property and a schema specified in the document instance (i.e. using
    /// the <c>schemaLocation</c> attribute) in a schema document (i.e.
    /// using schema <c>import</c> mechanisms) share the same
    /// <c>targetNamespace</c>, the schema specified by the user using this
    /// property will be used. If two schemas specified using this property share
    /// the same <c>targetNamespace</c> or have no namespace, the behavior
    /// is implementation dependent.  If no location has been provided, this
    /// parameter is <c>null</c>.
    /// <p ><b>Note:</b>  The <c>"schema-location"</c> parameter is ignored
    /// unless the "schema-type" parameter value is set. It is strongly
    /// recommended that <c>Document.documentURI</c> will be set so that an
    /// implementation can successfully resolve any external entities referenced. </dd>
    /// <dt>
    /// <c>"schema-type"</c></dt>
    /// <dd>[<em>optional</em>] Represent a <c>DOMString</c> object containing an absolute URI
    /// and representing the type of the schema language used to validate a
    /// document against. Note that no lexical checking is done on the absolute
    /// URI.  If this parameter is not set, a default value may be provided by
    /// the implementation, based on the schema languages supported and on the
    /// schema language used at load time. If no value is provided, this
    /// parameter is <c>null</c>.
    /// <p ><b>Note:</b>  For XML Schema [<a href='http://www.w3.org/TR/2001/REC-xmlschema-1-20010502/'>XML Schema Part 1</a>]
    /// , applications must use the value
    /// <c>"http://www.w3.org/2001/XMLSchema"</c>. For XML DTD [<a href='http://www.w3.org/TR/2004/REC-xml-20040204'>XML 1.0</a>],
    /// applications must use the value
    /// <c>"http://www.w3.org/TR/REC-xml"</c>. Other schema languages are
    /// outside the scope of the W3C and therefore should recommend an absolute
    /// URI in order to use this method. </dd>
    /// <dt><c>"split-cdata-sections"</c></dt>
    /// <dd>
    /// <dl>
    /// <dt>
    /// <c>true</c></dt>
    /// <dd>[<em>required</em>] (<em>default</em>)Split CDATA sections containing the CDATA section termination marker
    /// ']]&gt;'. When a CDATA section is split a warning is issued with a
    /// <c>DOMError.type</c> equals to
    /// <c>"cdata-sections-splitted"</c> and
    /// <c>DOMError.relatedData</c> equals to the first
    /// <c>CDATASection</c> node in document order resulting from the split.</dd>
    /// <dt>
    /// <c>false</c></dt>
    /// <dd>[<em>required</em>]Signal an error if a <c>CDATASection</c> contains an
    /// unrepresentable character.</dd>
    /// </dl></dd>
    /// <dt><c>"validate"</c></dt>
    /// <dd>
    /// <dl>
    /// <dt><c>true</c></dt>
    /// <dd>[<em>optional</em>] Require the validation against a schema (i.e. XML schema, DTD, any
    /// other type or representation of schema) of the document as it is being
    /// normalized as defined by [<a href='http://www.w3.org/TR/2004/REC-xml-20040204'>XML 1.0</a>]. If
    /// validation errors are found, or no schema was found, the error handler is
    /// notified. Schema-normalized values will not be exposed according to the
    /// schema in used unless the parameter "datatype-normalization" is
    /// <c>true</c>.  This parameter will reevaluate:
    /// <ul>
    /// <li> Attribute nodes with
    /// <c>Attr.specified</c> equals to <c>false</c>, as specified in
    /// the description of the <c>Attr</c> interface;
    /// </li>
    /// <li> The value of the
    /// attribute <c>Text.isElementContentWhitespace</c> for all
    /// <c>Text</c> nodes;
    /// </li>
    /// <li> The value of the attribute
    /// <c>Attr.isId</c> for all <c>Attr</c> nodes;
    /// </li>
    /// <li> The attributes
    /// <c>Element.schemaTypeInfo</c> and <c>Attr.schemaTypeInfo</c>.
    /// </li>
    /// </ul>
    /// <p ><b>Note:</b>  "validate-if-schema" and "validate" are mutually
    /// exclusive, setting one of them to <c>true</c> will set the other
    /// one to <c>false</c>. Applications should also consider setting the
    /// parameter "well-formed" to <c>true</c>, which is the default for
    /// that option, when validating the document. </dd>
    /// <dt><c>false</c></dt>
    /// <dd>[<em>required</em>] (<em>default</em>) Do not accomplish schema processing, including the internal subset
    /// processing. Default attribute values information are kept. Note that
    /// validation might still happen if "validate-if-schema" is <c>true</c>
    /// . </dd>
    /// </dl></dd>
    /// <dt><c>"validate-if-schema"</c></dt>
    /// <dd>
    /// <dl>
    /// <dt><c>true</c></dt>
    /// <dd>[<em>optional</em>]Enable validation only if a declaration for the document element can be
    /// found in a schema (independently of where it is found, i.e. XML schema,
    /// DTD, or any other type or representation of schema). If validation is
    /// enabled, this parameter has the same behavior as the parameter "validate"
    /// set to <c>true</c>.
    /// <p ><b>Note:</b>  "validate-if-schema" and "validate" are mutually
    /// exclusive, setting one of them to <c>true</c> will set the other
    /// one to <c>false</c>. </dd>
    /// <dt><c>false</c></dt>
    /// <dd>[<em>required</em>] (<em>default</em>) No schema processing should be performed if the document has a schema,
    /// including internal subset processing. Default attribute values
    /// information are kept. Note that validation must still happen if "validate
    /// " is <c>true</c>. </dd>
    /// </dl></dd>
    /// <dt><c>"well-formed"</c></dt>
    /// <dd>
    /// <dl>
    /// <dt><c>true</c></dt>
    /// <dd>[<em>required</em>] (<em>default</em>) Check if all nodes are XML well formed according to the XML version in
    /// use in <c>Document.xmlVersion</c>:
    /// <ul>
    /// <li> check if the attribute
    /// <c>Node.nodeName</c> contains invalid characters according to its
    /// node type and generate a <c>DOMError</c> of type
    /// <c>"wf-invalid-character-in-node-name"</c>, with a
    /// <c>DOMError.SEVERITY_ERROR</c> severity, if necessary;
    /// </li>
    /// <li> check if
    /// the text content inside <c>Attr</c>, <c>Element</c>,
    /// <c>Comment</c>, <c>Text</c>, <c>CDATASection</c> nodes
    /// for invalid characters and generate a <c>DOMError</c> of type
    /// <c>"wf-invalid-character"</c>, with a
    /// <c>DOMError.SEVERITY_ERROR</c> severity, if necessary;
    /// </li>
    /// <li> check if
    /// the data inside <c>ProcessingInstruction</c> nodes for invalid
    /// characters and generate a <c>DOMError</c> of type
    /// <c>"wf-invalid-character"</c>, with a
    /// <c>DOMError.SEVERITY_ERROR</c> severity, if necessary;
    /// </li>
    /// </ul></dd>
    /// <dt>
    /// <c>false</c></dt>
    /// <dd>[<em>optional</em>] Do not check for XML well-formedness. </dd>
    /// </dl></dd>
    /// </dl>
    ///  The resolution of the system identifiers associated with entities is
    /// done using <c>Document.documentURI</c>. However, when the feature
    /// "LS" defined in [<a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-LS-20040407'>DOM Level 3 Load and Save</a>]
    ///  is supported by the DOM implementation, the parameter
    /// "resource-resolver" can also be used on <c>DOMConfiguration</c>
    /// objects attached to <c>Document</c> nodes. If this parameter is
    /// set, <c>Document.normalizeDocument()</c> will invoke the resource
    /// resolver instead of using <c>Document.documentURI</c>.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>Document Object Model (DOM) Level 3 Core Specification</a>.
    /// </summary>
    public interface DOMConfiguration
    {
        /// <summary>Set the value of a parameter.</summary>
        /// <param name="name">The name of the parameter to set.</param>
        /// <param name="value">
        /// The new value or <c>null</c> if the user wishes to
        ///   unset the parameter. While the type of the value parameter is
        ///   defined as <c>DOMUserData</c>, the object type must match the
        ///   type defined by the definition of the parameter. For example, if
        ///   the parameter is "error-handler", the value must be of type
        ///   <c>DOMErrorHandler</c>.
        /// </param>
        /// <exception cref="DOMException">
        /// NOT_FOUND_ERR: Raised when the parameter name is not recognized.
        ///   <br> NOT_SUPPORTED_ERR: Raised when the parameter name is recognized
        ///   but the requested value cannot be set.
        ///   <br> TYPE_MISMATCH_ERR: Raised if the value type for this parameter
        ///   name is incompatible with the expected value type.
        /// </exception>
        void SetParameter(string name, object? value);

        /// <summary>Return the value of a parameter if known.</summary>
        /// <param name="name">The name of the parameter.</param>
        /// <returns>
        /// The current object associated with the specified parameter or
        ///   <c>null</c> if no object has been associated or if the
        ///   parameter is not supported.
        /// </returns>
        /// <exception cref="DOMException">NOT_FOUND_ERR: Raised when the parameter name is not recognized.</exception>
        object? GetParameter(string name);

        /// <summary>Check if setting a parameter to a specific value is supported.</summary>
        /// <param name="name">The name of the parameter to check.</param>
        /// <param name="value">
        /// An object. if <c>null</c>, the returned value is
        ///   <c>true</c>.
        /// </param>
        /// <returns>
        /// <c>true</c> if the parameter could be successfully set
        ///   to the specified value, or <c>false</c> if the parameter is
        ///   not recognized or the requested value is not supported. This does
        ///   not change the current value of the parameter itself.
        /// </returns>
        bool CanSetParameter(string name, object? value);

        /// <summary>
        /// The list of the parameters supported by this
        /// <c>DOMConfiguration</c> object and for which at least one value
        /// can be set by the application. Note that this list can also contain
        /// parameter names defined outside this specification.
        /// </summary>
        DOMStringList ParameterNames { get; }
    }
}
