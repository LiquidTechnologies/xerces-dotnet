// Attributes2Impl.java - extended AttributesImpl
// http://www.saxproject.org
// Public Domain: no warranty.
// $Id: Attributes2Impl.java 226184 2005-04-08 10:53:24Z neeraj $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/xml/sax/ext/Attributes2Impl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;

namespace LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext
{
    /// <summary>
    /// SAX2 extension helper for additional Attributes information,
    /// implementing the <see cref="Attributes2"/> interface.
    ///
    /// <blockquote>
    /// <em>This module, both source code and documentation, is in the
    /// Public Domain, and comes with <strong>NO WARRANTY</strong>.</em>
    /// </blockquote>
    ///
    /// This is not part of core-only SAX2 distributions.
    ///
    /// The <em>specified</em> flag for each attribute will always
    /// be true, unless it has been set to false in the copy constructor
    /// or using <see cref="SetSpecified"/>.
    /// Similarly, the <em>declared</em> flag for each attribute will
    /// always be false, except for defaulted attributes (<em>specified</em>
    /// is false), non-CDATA attributes, or when it is set to true using
    /// <see cref="SetDeclared"/>.
    /// If you change an attribute's type by hand, you may need to modify
    /// its <em>declared</em> flag to match.
    ///
    /// </summary>
    public class Attributes2Impl : AttributesImpl, Attributes2
    {
        private bool[]? declared;

        private bool[]? specified;

        /// <summary>Construct a new, empty Attributes2Impl object.</summary>
        public Attributes2Impl()
        {
        }

        /// <summary>
        /// Copy an existing Attributes or Attributes2 object.
        /// If the object implements Attributes2, values of the
        /// <em>specified</em> and <em>declared</em> flags for each
        /// attribute are copied.
        /// Otherwise the flag values are defaulted to assume no DTD was used,
        /// unless there is evidence to the contrary (such as attributes with
        /// type other than CDATA, which must have been <em>declared</em>).
        ///
        /// This constructor is especially useful inside a
        /// <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler.StartElement">startElement</see> event.
        /// </summary>
        /// <param name="atts">The existing Attributes object.</param>
        public Attributes2Impl(Attributes atts) : base(atts)
        {
        }

        ////////////////////////////////////////////////////////////////////
        // Implementation of Attributes2
        ////////////////////////////////////////////////////////////////////
        
        
        
        // javadoc mostly from interface
        /// <summary>Returns the current value of the attribute's "declared" flag.</summary>
        public virtual bool IsDeclared(int index)
        {
            if (index < 0 || index >= Length)
                throw new IndexOutOfRangeException (
                "No attribute at index: " + index);
            return declared![index];
        }

        // javadoc mostly from interface
        /// <summary>Returns the current value of the attribute's "declared" flag.</summary>
        public virtual bool IsDeclared(string? uri, string localName)
        {
            int index = GetIndex(uri, localName);

            if (index < 0)
                throw new ArgumentException (
                "No such attribute: local=" + localName
                + ", namespace=" + uri);
            return declared![index];
        }

        // javadoc mostly from interface
        /// <summary>Returns the current value of the attribute's "declared" flag.</summary>
        public virtual bool IsDeclared(string qName)
        {
            int index = GetIndex(qName);

            if (index < 0)
                throw new ArgumentException (
                "No such attribute: " + qName);
            return declared![index];
        }

        /// <summary>Returns the current value of an attribute's "specified" flag.</summary>
        /// <param name="index">The attribute index (zero-based).</param>
        /// <returns>current flag value</returns>
        /// <exception cref="IndexOutOfRangeException">
        /// When the
        ///            supplied index does not identify an attribute.
        /// </exception>
        public virtual bool IsSpecified(int index)
        {
            if (index < 0 || index >= Length)
                throw new IndexOutOfRangeException (
                "No attribute at index: " + index);
            return specified![index];
        }

        /// <summary>Returns the current value of an attribute's "specified" flag.</summary>
        /// <param name="uri">
        /// The Namespace URI, or the empty string if
        ///        the name has no Namespace URI.
        /// </param>
        /// <param name="localName">The attribute's local name.</param>
        /// <returns>current flag value</returns>
        /// <exception cref="ArgumentException">
        /// When the
        ///            supplied names do not identify an attribute.
        /// </exception>
        public virtual bool IsSpecified(string? uri, string localName)
        {
            int index = GetIndex(uri, localName);

            if (index < 0)
                throw new ArgumentException (
                "No such attribute: local=" + localName
                + ", namespace=" + uri);
            return specified![index];
        }

        /// <summary>Returns the current value of an attribute's "specified" flag.</summary>
        /// <param name="qName">The XML qualified (prefixed) name.</param>
        /// <returns>current flag value</returns>
        /// <exception cref="ArgumentException">
        /// When the
        ///            supplied name does not identify an attribute.
        /// </exception>
        public virtual bool IsSpecified(string qName)
        {
            int index = GetIndex(qName);

            if (index < 0)
                throw new ArgumentException (
                "No such attribute: " + qName);
            return specified![index];
        }

        ////////////////////////////////////////////////////////////////////
        // Manipulators
        ////////////////////////////////////////////////////////////////////
        /// <summary>
        /// Copy an entire Attributes object.  The "specified" flags are
        /// assigned as true, and "declared" flags as false (except when
        /// an attribute's type is not CDATA),
        /// unless the object is an Attributes2 object.
        /// In that case those flag values are all copied.
        /// </summary>
        /// <seealso cref="AttributesImpl.SetAttributes"/>
        public override void SetAttributes(Attributes atts)
        {
            int length = atts.Length;

            base.SetAttributes(atts);
            declared = new bool [length];
            specified = new bool [length];

            if (atts is Attributes2) {
                Attributes2 a2 = (Attributes2) atts;
                for (int i = 0; i < length; i++) {
                declared![i] = a2.IsDeclared(i);
                specified![i] = a2.IsSpecified(i);
                }
            } else {
                for (int i = 0; i < length; i++) {
                declared![i] = !"CDATA".Equals(atts.GetType(i), StringComparison.Ordinal);
                specified![i] = true;
                }
            }
        }

        /// <summary>
        /// Add an attribute to the end of the list, setting its
        /// "specified" flag to true.  To set that flag's value
        /// to false, use <see cref="SetSpecified"/>.
        ///
        /// Unless the attribute <em>type</em> is CDATA, this attribute
        /// is marked as being declared in the DTD.  To set that flag's value
        /// to true for CDATA attributes, use <see cref="SetDeclared"/>.
        /// </summary>
        /// <seealso cref="AttributesImpl.AddAttribute"/>
        public override void AddAttribute(string? uri, string? localName, string? qName, string? type, string? value)
        {
            base.AddAttribute(uri, localName, qName, type, value);

            int length = Length;

            // PORT: xml-apis 1.4.01 tests "length < specified.length" here, which throws on a new
            // instance (specified is null) and never grows the arrays; this is the corrected
            // SAX 2.0.2 logic that the JDK ships.
            if (specified == null) {
                specified = new bool [length];
                declared = new bool [length];
            } else if (length > specified.Length) {
                bool[] newFlags;

                newFlags = new bool [length];
                Array.Copy(declared!, 0, newFlags, 0, declared!.Length);
                declared = newFlags;

                newFlags = new bool [length];
                Array.Copy(specified!, 0, newFlags, 0, specified.Length);
                specified = newFlags;
            }

            specified![length - 1] = true;
            declared![length - 1] = !"CDATA".Equals(type, StringComparison.Ordinal);
        }

        // javadoc entirely from superclass
        public override void RemoveAttribute(int index)
        {
            int origMax = Length - 1;

            base.RemoveAttribute(index);
            if (index != origMax) {
                Array.Copy(declared!, index + 1, declared, index,
                    origMax - index);
                Array.Copy(specified!, index + 1, specified, index,
                    origMax - index);
            }
        }

        /// <summary>
        /// Assign a value to the "declared" flag of a specific attribute.
        /// This is normally needed only for attributes of type CDATA,
        /// including attributes whose type is changed to or from CDATA.
        /// </summary>
        /// <param name="index">The index of the attribute (zero-based).</param>
        /// <param name="value">The desired flag value.</param>
        /// <exception cref="IndexOutOfRangeException">
        /// When the
        ///            supplied index does not identify an attribute.
        /// </exception>
        /// <seealso cref="SetType"/>
        public virtual void SetDeclared(int index, bool value)
        {
            if (index < 0 || index >= Length)
                throw new IndexOutOfRangeException (
                "No attribute at index: " + index);
            declared![index] = value;
        }

        /// <summary>
        /// Assign a value to the "specified" flag of a specific attribute.
        /// This is the only way this flag can be cleared, except clearing
        /// by initialization with the copy constructor.
        /// </summary>
        /// <param name="index">The index of the attribute (zero-based).</param>
        /// <param name="value">The desired flag value.</param>
        /// <exception cref="IndexOutOfRangeException">
        /// When the
        ///            supplied index does not identify an attribute.
        /// </exception>
        public virtual void SetSpecified(int index, bool value)
        {
            if (index < 0 || index >= Length)
                throw new IndexOutOfRangeException (
                "No attribute at index: " + index);
            specified![index] = value;
        }
    }
}
