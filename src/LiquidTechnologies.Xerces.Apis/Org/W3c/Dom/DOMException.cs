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
// (org/w3c/dom/DOMException.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom
{
    /// <summary>
    /// DOM operations only raise exceptions in "exceptional" circumstances, i.e.,
    /// when an operation is impossible to perform (either for logical reasons,
    /// because data is lost, or because the implementation has become unstable).
    /// In general, DOM methods return specific error values in ordinary
    /// processing situations, such as out-of-bound errors when using
    /// <c>NodeList</c>.
    /// Implementations should raise other exceptions under other circumstances.
    /// For example, implementations should raise an implementation-dependent
    /// exception if a <c>null</c> argument is passed when <c>null</c>
    ///  was not expected.
    /// Some languages and object systems do not support the concept of
    /// exceptions. For such systems, error conditions may be indicated using
    /// native error reporting mechanisms. For some bindings, for example,
    /// methods may return error codes similar to those listed in the
    /// corresponding method descriptions.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>Document Object Model (DOM) Level 3 Core Specification</a>.
    /// </summary>
    public class DOMException : Exception
    {
        public DOMException(short code, string? message) : base(message)
        {
            this.code = code;
        }

        /// <summary>
        /// PORT: .NET only. Java sets the cause after construction with <c>initCause</c>
        /// (Xerces DOMUtil.createDOMException/createLSException); .NET exceptions take it here.
        /// </summary>
        public DOMException(short code, string? message, Exception? cause) : base(message, cause)
        {
            this.code = code;
        }

        public short code;

        // ExceptionCode
        /// <summary>If index or size is negative, or greater than the allowed value.</summary>
        public const short INDEX_SIZE_ERR = 1;

        /// <summary>
        /// If the specified range of text does not fit into a
        /// <c>DOMString</c>.
        /// </summary>
        public const short DOMSTRING_SIZE_ERR = 2;

        /// <summary>If any <c>Node</c> is inserted somewhere it doesn't belong.</summary>
        public const short HIERARCHY_REQUEST_ERR = 3;

        /// <summary>
        /// If a <c>Node</c> is used in a different document than the one
        /// that created it (that doesn't support it).
        /// </summary>
        public const short WRONG_DOCUMENT_ERR = 4;

        /// <summary>If an invalid or illegal character is specified, such as in an XML name.</summary>
        public const short INVALID_CHARACTER_ERR = 5;

        /// <summary>
        /// If data is specified for a <c>Node</c> which does not support
        /// data.
        /// </summary>
        public const short NO_DATA_ALLOWED_ERR = 6;

        /// <summary>
        /// If an attempt is made to modify an object where modifications are not
        /// allowed.
        /// </summary>
        public const short NO_MODIFICATION_ALLOWED_ERR = 7;

        /// <summary>
        /// If an attempt is made to reference a <c>Node</c> in a context
        /// where it does not exist.
        /// </summary>
        public const short NOT_FOUND_ERR = 8;

        /// <summary>
        /// If the implementation does not support the requested type of object or
        /// operation.
        /// </summary>
        public const short NOT_SUPPORTED_ERR = 9;

        /// <summary>
        /// If an attempt is made to add an attribute that is already in use
        /// elsewhere.
        /// </summary>
        public const short INUSE_ATTRIBUTE_ERR = 10;

        /// <summary>
        /// If an attempt is made to use an object that is not, or is no longer,
        /// usable.
        /// </summary>
        public const short INVALID_STATE_ERR = 11;

        /// <summary>If an invalid or illegal string is specified.</summary>
        public const short SYNTAX_ERR = 12;

        /// <summary>If an attempt is made to modify the type of the underlying object.</summary>
        public const short INVALID_MODIFICATION_ERR = 13;

        /// <summary>
        /// If an attempt is made to create or change an object in a way which is
        /// incorrect with regard to namespaces.
        /// </summary>
        public const short NAMESPACE_ERR = 14;

        /// <summary>
        /// If a parameter or an operation is not supported by the underlying
        /// object.
        /// </summary>
        public const short INVALID_ACCESS_ERR = 15;

        /// <summary>
        /// If a call to a method such as <c>insertBefore</c> or
        /// <c>removeChild</c> would make the <c>Node</c> invalid
        /// with respect to "partial validity", this exception would be raised
        /// and the operation would not be done. This code is used in [<a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Val-20040127/'>DOM Level 3 Validation</a>]
        /// . Refer to this specification for further information.
        /// </summary>
        public const short VALIDATION_ERR = 16;

        /// <summary>
        /// If the type of an object is incompatible with the expected type of the
        /// parameter associated to the object.
        /// </summary>
        public const short TYPE_MISMATCH_ERR = 17;
    }
}
