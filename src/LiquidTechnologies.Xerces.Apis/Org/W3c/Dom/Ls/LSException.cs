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
// (org/w3c/dom/ls/LSException.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls
{
    /// <summary>
    /// Parser or write operations may throw an <c>LSException</c> if the
    /// processing is stopped. The processing can be stopped due to a
    /// <c>DOMError</c> with a severity of
    /// <c>DOMError.SEVERITY_FATAL_ERROR</c> or a non recovered
    /// <c>DOMError.SEVERITY_ERROR</c>, or if
    /// <c>DOMErrorHandler.handleError()</c> returned <c>false</c>.
    /// <p ><b>Note:</b>  As suggested in the definition of the constants in the
    /// <c>DOMError</c> interface, a DOM implementation may choose to
    /// continue after a fatal error, but the resulting DOM tree is then
    /// implementation dependent.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-LS-20040407'>Document Object Model (DOM) Level 3 Load
    /// and Save Specification</a>.
    /// </summary>
    public class LSException : Exception
    {
        public LSException(short code, string? message) : base(message)
        {
            this.code = code;
        }

        /// <summary>
        /// PORT: .NET only. Java sets the cause after construction with <c>initCause</c>
        /// (Xerces DOMUtil.createDOMException/createLSException); .NET exceptions take it here.
        /// </summary>
        public LSException(short code, string? message, Exception? cause) : base(message, cause)
        {
            this.code = code;
        }

        public short code;

        // LSExceptionCode
        /// <summary>
        /// If an attempt was made to load a document, or an XML Fragment, using
        /// <c>LSParser</c> and the processing has been stopped.
        /// </summary>
        public const short PARSE_ERR = 81;

        /// <summary>
        /// If an attempt was made to serialize a <c>Node</c> using
        /// <c>LSSerializer</c> and the processing has been stopped.
        /// </summary>
        public const short SERIALIZE_ERR = 82;
    }
}
