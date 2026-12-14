// SAX default implementation for Locator.
// http://www.saxproject.org
// No warranty; no copyright -- use this as you will.
// $Id: LocatorImpl.java 226184 2005-04-08 10:53:24Z neeraj $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/xml/sax/helpers/LocatorImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;

namespace LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers
{
    /// <summary>
    /// Provide an optional convenience implementation of Locator.
    ///
    /// <blockquote>
    /// <em>This module, both source code and documentation, is in the
    /// Public Domain, and comes with <strong>NO WARRANTY</strong>.</em>
    /// See <a href='http://www.saxproject.org'>http://www.saxproject.org</a>
    /// for further information.
    /// </blockquote>
    ///
    /// This class is available mainly for application writers, who
    /// can use it to make a persistent snapshot of a locator at any
    /// point during a document parse:
    ///
    /// <pre>
    /// Locator locator;
    /// Locator startloc;
    ///
    /// public void setLocator (Locator locator)
    /// {
    ///         // note the locator
    ///   this.locator = locator;
    /// }
    ///
    /// public void startDocument ()
    /// {
    ///         // save the location of the start of the document
    ///         // for future use.
    ///   Locator startloc = new LocatorImpl(locator);
    /// }
    /// </pre>
    ///
    /// Normally, parser writers will not use this class, since it
    /// is more efficient to provide location information only when
    /// requested, rather than constantly updating a Locator object.
    /// </summary>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Locator"/>
    public class LocatorImpl : Locator
    {
        /// <summary>
        /// Zero-argument constructor.
        ///
        /// This will not normally be useful, since the main purpose
        /// of this class is to make a snapshot of an existing Locator.
        /// </summary>
        public LocatorImpl()
        {
        }

        /// <summary>
        /// Copy constructor.
        ///
        /// Create a persistent copy of the current state of a locator.
        /// When the original locator changes, this copy will still keep
        /// the original values (and it can be used outside the scope of
        /// DocumentHandler methods).
        /// </summary>
        /// <param name="locator">The locator to copy.</param>
        public LocatorImpl(Locator locator)
        {
            PublicId = locator.PublicId;
            SystemId = locator.SystemId;
            LineNumber = locator.LineNumber;
            ColumnNumber = locator.ColumnNumber;
        }

        ////////////////////////////////////////////////////////////////////
        // Implementation of org.xml.sax.Locator
        ////////////////////////////////////////////////////////////////////
        /// <summary>Return the saved public identifier.</summary>
        /// <returns>
        /// The public identifier as a string, or null if none
        ///         is available.
        /// </returns>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Locator.PublicId"/>
        /// <seealso cref="SetPublicId"/>
        public virtual string? PublicId
        {
            get
            {
                return publicId;
            }
            // <summary>Set the public identifier for this locator.</summary>
            // <param name="publicId">
            // The new public identifier, or null
            //        if none is available.
            // </param>
            // <seealso cref="PublicId"/>
            set
            {
                this.publicId = value;
            }
        }

        /// <summary>Return the saved system identifier.</summary>
        /// <returns>
        /// The system identifier as a string, or null if none
        ///         is available.
        /// </returns>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Locator.SystemId"/>
        /// <seealso cref="SetSystemId"/>
        public virtual string? SystemId
        {
            get
            {
                return systemId;
            }
            // <summary>Set the system identifier for this locator.</summary>
            // <param name="systemId">
            // The new system identifier, or null
            //        if none is available.
            // </param>
            // <seealso cref="SystemId"/>
            set
            {
                this.systemId = value;
            }
        }

        /// <summary>Return the saved line number (1-based).</summary>
        /// <returns>The line number as an integer, or -1 if none is available.</returns>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Locator.LineNumber"/>
        /// <seealso cref="SetLineNumber"/>
        public virtual int LineNumber
        {
            get
            {
                return lineNumber;
            }
            // <summary>Set the line number for this locator (1-based).</summary>
            // <param name="lineNumber">The line number, or -1 if none is available.</param>
            // <seealso cref="LineNumber"/>
            set
            {
                this.lineNumber = value;
            }
        }

        /// <summary>Return the saved column number (1-based).</summary>
        /// <returns>The column number as an integer, or -1 if none is available.</returns>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Locator.ColumnNumber"/>
        /// <seealso cref="SetColumnNumber"/>
        public virtual int ColumnNumber
        {
            get
            {
                return columnNumber;
            }
            // <summary>Set the column number for this locator (1-based).</summary>
            // <param name="columnNumber">The column number, or -1 if none is available.</param>
            // <seealso cref="ColumnNumber"/>
            set
            {
                this.columnNumber = value;
            }
        }

        ////////////////////////////////////////////////////////////////////
        // Internal state.
        ////////////////////////////////////////////////////////////////////
        private string? publicId;

        private string? systemId;

        private int lineNumber;

        private int columnNumber;
    }
}
