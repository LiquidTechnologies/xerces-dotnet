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
// (org/w3c/dom/DOMErrorHandler.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom
{
    /// <summary>
    /// <c>DOMErrorHandler</c> is a callback interface that the DOM
    /// implementation can call when reporting errors that happens while
    /// processing XML data, or when doing some other processing (e.g. validating
    /// a document). A <c>DOMErrorHandler</c> object can be attached to a
    /// <c>Document</c> using the "error-handler" on the
    /// <c>DOMConfiguration</c> interface. If more than one error needs to
    /// be reported during an operation, the sequence and numbers of the errors
    /// passed to the error handler are implementation dependent.
    ///  The application that is using the DOM implementation is expected to
    /// implement this interface.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>Document Object Model (DOM) Level 3 Core Specification</a>.
    /// </summary>
    public interface DOMErrorHandler
    {
        /// <summary>
        /// This method is called on the error handler when an error occurs.
        /// <br> If an exception is thrown from this method, it is considered to be
        /// equivalent of returning <c>true</c>.
        /// </summary>
        /// <param name="error">
        /// The error object that describes the error. This object
        ///   may be reused by the DOM implementation across multiple calls to
        ///   the <c>handleError</c> method.
        /// </param>
        /// <returns>
        /// If the <c>handleError</c> method returns
        ///   <c>false</c>, the DOM implementation should stop the current
        ///   processing when possible. If the method returns <c>true</c>,
        ///   the processing may continue depending on
        ///   <c>DOMError.severity</c>.
        /// </returns>
        bool HandleError(DOMError error);
    }
}
