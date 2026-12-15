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
// (org/w3c/dom/DOMError.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom
{
    /// <summary>
    /// <c>DOMError</c> is an interface that describes an error.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>Document Object Model (DOM) Level 3 Core Specification</a>.
    /// </summary>
    public interface DOMError
    {
        /// <summary>
        /// The severity of the error, either <c>SEVERITY_WARNING</c>,
        /// <c>SEVERITY_ERROR</c>, or <c>SEVERITY_FATAL_ERROR</c>.
        /// </summary>
        short Severity { get; }

        /// <summary>An implementation specific string describing the error that occurred.</summary>
        string? Message { get; }

        /// <summary>
        /// A <c>DOMString</c> indicating which related data is expected in
        /// <c>relatedData</c>. Users should refer to the specification of
        /// the error in order to find its <c>DOMString</c> type and
        /// <c>relatedData</c> definitions if any.
        /// <p ><b>Note:</b>  As an example,
        /// <c>Document.normalizeDocument()</c> does generate warnings when
        /// the "split-cdata-sections" parameter is in use. Therefore, the method
        /// generates a <c>SEVERITY_WARNING</c> with <c>type</c>
        /// <c>"cdata-sections-splitted"</c> and the first
        /// <c>CDATASection</c> node in document order resulting from the
        /// split is returned by the <c>relatedData</c> attribute.
        /// </summary>
        string? Type { get; }

        /// <summary>The related platform dependent exception if any.</summary>
        object? RelatedException { get; }

        /// <summary>The related <c>DOMError.type</c> dependent data if any.</summary>
        object? RelatedData { get; }

        /// <summary>The location of the error.</summary>
        DOMLocator? Location { get; }
    }

    /// <summary>Constants of <see cref="DOMError"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class DOMErrorConstants
    {
        // ErrorSeverity
        /// <summary>
        /// The severity of the error described by the <c>DOMError</c> is
        /// warning. A <c>SEVERITY_WARNING</c> will not cause the
        /// processing to stop, unless <c>DOMErrorHandler.handleError()</c>
        /// returns <c>false</c>.
        /// </summary>
        public const short SEVERITY_WARNING = 1;

        /// <summary>
        /// The severity of the error described by the <c>DOMError</c> is
        /// error. A <c>SEVERITY_ERROR</c> may not cause the processing to
        /// stop if the error can be recovered, unless
        /// <c>DOMErrorHandler.handleError()</c> returns <c>false</c>.
        /// </summary>
        public const short SEVERITY_ERROR = 2;

        /// <summary>
        /// The severity of the error described by the <c>DOMError</c> is
        /// fatal error. A <c>SEVERITY_FATAL_ERROR</c> will cause the
        /// normal processing to stop. The return value of
        /// <c>DOMErrorHandler.handleError()</c> is ignored unless the
        /// implementation chooses to continue, in which case the behavior
        /// becomes undefined.
        /// </summary>
        public const short SEVERITY_FATAL_ERROR = 3;
    }
}
