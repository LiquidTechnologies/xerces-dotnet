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
// (org/w3c/dom/ls/DOMImplementationLS.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls
{
    /// <summary>
    /// <c>DOMImplementationLS</c> contains the factory methods for creating
    /// Load and Save objects.
    ///  The expectation is that an instance of the
    /// <c>DOMImplementationLS</c> interface can be obtained by using
    /// binding-specific casting methods on an instance of the
    /// <c>DOMImplementation</c> interface or, if the <c>Document</c>
    /// supports the feature <c>"Core"</c> version <c>"3.0"</c>
    /// defined in [<a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>DOM Level 3 Core</a>]
    /// , by using the method <c>DOMImplementation.getFeature</c> with
    /// parameter values <c>"LS"</c> (or <c>"LS-Async"</c>) and
    /// <c>"3.0"</c> (respectively).
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-LS-20040407'>Document Object Model (DOM) Level 3 Load
    /// and Save Specification</a>.
    /// </summary>
    public interface DOMImplementationLS
    {
        /// <summary>
        /// Create a new <c>LSParser</c>. The newly constructed parser may
        /// then be configured by means of its <c>DOMConfiguration</c>
        /// object, and used to parse documents by means of its <c>parse</c>
        ///  method.
        /// </summary>
        /// <param name="mode">
        /// The <c>mode</c> argument is either
        ///   <c>MODE_SYNCHRONOUS</c> or <c>MODE_ASYNCHRONOUS</c>, if
        ///   <c>mode</c> is <c>MODE_SYNCHRONOUS</c> then the
        ///   <c>LSParser</c> that is created will operate in synchronous
        ///   mode, if it's <c>MODE_ASYNCHRONOUS</c> then the
        ///   <c>LSParser</c> that is created will operate in asynchronous
        ///   mode.
        /// </param>
        /// <param name="schemaType">
        /// An absolute URI representing the type of the schema
        ///   language used during the load of a <c>Document</c> using the
        ///   newly created <c>LSParser</c>. Note that no lexical checking
        ///   is done on the absolute URI. In order to create a
        ///   <c>LSParser</c> for any kind of schema types (i.e. the
        ///   LSParser will be free to use any schema found), use the value
        ///   <c>null</c>.
        /// <p ><b>Note:</b>    For W3C XML Schema [<a href='http://www.w3.org/TR/2001/REC-xmlschema-1-20010502/'>XML Schema Part 1</a>]
        ///   , applications must use the value
        ///   <c>"http://www.w3.org/2001/XMLSchema"</c>. For XML DTD [<a href='http://www.w3.org/TR/2004/REC-xml-20040204'>XML 1.0</a>],
        ///   applications must use the value
        ///   <c>"http://www.w3.org/TR/REC-xml"</c>. Other Schema languages
        ///   are outside the scope of the W3C and therefore should recommend an
        ///   absolute URI in order to use this method.
        /// </param>
        /// <returns>
        /// The newly created <c>LSParser</c> object. This
        ///   <c>LSParser</c> is either synchronous or asynchronous
        ///   depending on the value of the <c>mode</c> argument.
        /// <p ><b>Note:</b>    By default, the newly created <c>LSParser</c>
        ///   does not contain a <c>DOMErrorHandler</c>, i.e. the value of
        ///   the "<a href='http://www.w3.org/TR/DOM-Level-3-Core/core.html#parameter-error-handler'>
        ///   error-handler</a>" configuration parameter is <c>null</c>. However, implementations
        ///   may provide a default error handler at creation time. In that case,
        ///   the initial value of the <c>"error-handler"</c> configuration
        ///   parameter on the new <c>LSParser</c> object contains a
        ///   reference to the default error handler.
        /// </returns>
        /// <exception cref="DOMException">
        /// NOT_SUPPORTED_ERR: Raised if the requested mode or schema type is
        ///   not supported.
        /// </exception>
        LSParser CreateLSParser(short mode, string? schemaType);

        /// <summary>Create a new <c>LSSerializer</c> object.</summary>
        /// <returns>
        /// The newly created <c>LSSerializer</c> object.
        /// <p ><b>Note:</b>    By default, the newly created
        ///   <c>LSSerializer</c> has no <c>DOMErrorHandler</c>, i.e.
        ///   the value of the <c>"error-handler"</c> configuration
        ///   parameter is <c>null</c>. However, implementations may
        ///   provide a default error handler at creation time. In that case, the
        ///   initial value of the <c>"error-handler"</c> configuration
        ///   parameter on the new <c>LSSerializer</c> object contains a
        ///   reference to the default error handler.
        /// </returns>
        LSSerializer CreateLSSerializer();

        /// <summary>
        /// Create a new empty input source object where
        /// <c>LSInput.characterStream</c>, <c>LSInput.byteStream</c>
        /// , <c>LSInput.stringData</c> <c>LSInput.systemId</c>,
        /// <c>LSInput.publicId</c>, <c>LSInput.baseURI</c>, and
        /// <c>LSInput.encoding</c> are null, and
        /// <c>LSInput.certifiedText</c> is false.
        /// </summary>
        /// <returns>The newly created input object.</returns>
        LSInput CreateLSInput();

        /// <summary>
        /// Create a new empty output destination object where
        /// <c>LSOutput.characterStream</c>,
        /// <c>LSOutput.byteStream</c>, <c>LSOutput.systemId</c>,
        /// <c>LSOutput.encoding</c> are null.
        /// </summary>
        /// <returns>The newly created output object.</returns>
        LSOutput CreateLSOutput();
    }

    /// <summary>Constants of <see cref="DOMImplementationLS"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class DOMImplementationLSConstants
    {
        // DOMImplementationLSMode
        /// <summary>Create a synchronous <c>LSParser</c>.</summary>
        public const short MODE_SYNCHRONOUS = 1;

        /// <summary>Create an asynchronous <c>LSParser</c>.</summary>
        public const short MODE_ASYNCHRONOUS = 2;
    }
}
