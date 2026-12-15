// Locator2Impl.java - extended LocatorImpl
// http://www.saxproject.org
// Public Domain: no warranty.
// $Id: Locator2Impl.java 226184 2005-04-08 10:53:24Z neeraj $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/xml/sax/ext/Locator2Impl.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;

namespace LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext
{
    /// <summary>
    /// SAX2 extension helper for holding additional Entity information,
    /// implementing the <see cref="Locator2"/> interface.
    ///
    /// <blockquote>
    /// <em>This module, both source code and documentation, is in the
    /// Public Domain, and comes with <strong>NO WARRANTY</strong>.</em>
    /// </blockquote>
    ///
    ///  This is not part of core-only SAX2 distributions.
    /// </summary>
    public class Locator2Impl : LocatorImpl, Locator2
    {
        private string? encoding;

        private string? version;

        /// <summary>
        /// Construct a new, empty Locator2Impl object.
        /// This will not normally be useful, since the main purpose
        /// of this class is to make a snapshot of an existing Locator.
        /// </summary>
        public Locator2Impl()
        {
        }

        /// <summary>
        /// Copy an existing Locator or Locator2 object.
        /// If the object implements Locator2, values of the
        /// <em>encoding</em> and <em>version</em>strings are copied,
        /// otherwise they set to <em>null</em>.
        /// </summary>
        /// <param name="locator">The existing Locator object.</param>
        public Locator2Impl(Locator locator) : base(locator)
        {
            if (locator is Locator2) {
                Locator2    l2 = (Locator2) locator;

                version = l2.XMLVersion;
                encoding = l2.Encoding;
            }
        }

        ////////////////////////////////////////////////////////////////////
        // Locator2 method implementations
        ////////////////////////////////////////////////////////////////////
        /// <summary>Returns the current value of the version property.</summary>
        /// <seealso cref="SetXMLVersion"/>
        public virtual string? XMLVersion
        {
            get
            {
                return version;
            }
            // <summary>Assigns the current value of the version property.</summary>
            // <param name="version">the new "version" value</param>
            // <seealso cref="XMLVersion"/>
            set
            {
                this.version = value;
            }
        }

        /// <summary>Returns the current value of the encoding property.</summary>
        /// <seealso cref="SetEncoding"/>
        public virtual string? Encoding
        {
            get
            {
                return encoding;
            }
            // <summary>Assigns the current value of the encoding property.</summary>
            // <param name="encoding">the new "encoding" value</param>
            // <seealso cref="Encoding"/>
            set
            {
                this.encoding = value;
            }
        }
    }
}
