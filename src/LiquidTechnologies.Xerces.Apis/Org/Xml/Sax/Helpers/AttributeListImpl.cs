// SAX default implementation for AttributeList.
// http://www.saxproject.org
// No warranty; no copyright -- use this as you will.
// $Id: AttributeListImpl.java 226184 2005-04-08 10:53:24Z neeraj $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/xml/sax/helpers/AttributeListImpl.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;

namespace LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers
{
    /// <summary>
    /// Default implementation for AttributeList.
    ///
    /// <blockquote>
    /// <em>This module, both source code and documentation, is in the
    /// Public Domain, and comes with <strong>NO WARRANTY</strong>.</em>
    /// See <a href='http://www.saxproject.org'>http://www.saxproject.org</a>
    /// for further information.
    /// </blockquote>
    ///
    /// AttributeList implements the deprecated SAX1 <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.AttributeList">AttributeList</see> interface, and has been
    /// replaced by the new SAX2 <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.AttributesImpl">AttributesImpl</see> interface.
    ///
    /// This class provides a convenience implementation of the SAX
    /// <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.AttributeList">AttributeList</see> interface.  This
    /// implementation is useful both for SAX parser writers, who can use
    /// it to provide attributes to the application, and for SAX application
    /// writers, who can use it to create a persistent copy of an element's
    /// attribute specifications:
    ///
    /// <pre>
    /// private AttributeList myatts;
    ///
    /// public void startElement (String name, AttributeList atts)
    /// {
    ///              // create a persistent copy of the attribute list
    ///              // for use outside this method
    ///   myatts = new AttributeListImpl(atts);
    ///   [...]
    /// }
    /// </pre>
    ///
    /// Please note that SAX parsers are not required to use this
    /// class to provide an implementation of AttributeList; it is
    /// supplied only as an optional convenience.  In particular,
    /// parser writers are encouraged to invent more efficient
    /// implementations.
    /// </summary>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.AttributeList"/>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler.StartElement"/>
    [Obsolete("This class implements a deprecated interface, <see cref=\"LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.AttributeList\">AttributeList</see>; that interface has been replaced by <see cref=\"LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Attributes\">Attributes</see>, which is implemented in the <see cref=\"LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.AttributesImpl\">AttributesImpl</see> helper class.")]
    public class AttributeListImpl : AttributeList
    {
        /// <summary>
        /// Create an empty attribute list.
        ///
        /// This constructor is most useful for parser writers, who
        /// will use it to create a single, reusable attribute list that
        /// can be reset with the clear method between elements.
        /// </summary>
        /// <seealso cref="AddAttribute"/>
        /// <seealso cref="Clear"/>
        public AttributeListImpl()
        {
        }

        /// <summary>
        /// Construct a persistent copy of an existing attribute list.
        ///
        /// This constructor is most useful for application writers,
        /// who will use it to create a persistent copy of an existing
        /// attribute list.
        /// </summary>
        /// <param name="atts">The attribute list to copy</param>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler.StartElement"/>
        public AttributeListImpl(AttributeList atts)
        {
            SetAttributeList(atts);
        }

        ////////////////////////////////////////////////////////////////////
        // Methods specific to this class.
        ////////////////////////////////////////////////////////////////////
        /// <summary>
        /// Set the attribute list, discarding previous contents.
        ///
        /// This method allows an application writer to reuse an
        /// attribute list easily.
        /// </summary>
        /// <param name="atts">The attribute list to copy.</param>
        public virtual void SetAttributeList(AttributeList atts)
        {
            int count = atts.Length;

            Clear();

            for (int i = 0; i < count; i++) {
                AddAttribute(atts.GetName(i), atts.GetType(i), atts.GetValue(i));
            }
        }

        /// <summary>
        /// Add an attribute to an attribute list.
        ///
        /// This method is provided for SAX parser writers, to allow them
        /// to build up an attribute list incrementally before delivering
        /// it to the application.
        /// </summary>
        /// <param name="name">The attribute name.</param>
        /// <param name="type">The attribute type ("NMTOKEN" for an enumeration).</param>
        /// <param name="value">The attribute value (must not be null).</param>
        /// <seealso cref="RemoveAttribute"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler.StartElement"/>
        public virtual void AddAttribute(string? name, string? type, string? value)
        {
            names.Add(name);
            types.Add(type);
            values.Add(value);
        }

        /// <summary>
        /// Remove an attribute from the list.
        ///
        /// SAX application writers can use this method to filter an
        /// attribute out of an AttributeList.  Note that invoking this
        /// method will change the length of the attribute list and
        /// some of the attribute's indices.
        ///
        /// If the requested attribute is not in the list, this is
        /// a no-op.
        /// </summary>
        /// <param name="name">The attribute name.</param>
        /// <seealso cref="AddAttribute"/>
        public virtual void RemoveAttribute(string? name)
        {
            int i = names.IndexOf(name);

            if (i >= 0) {
                names.RemoveAt(i);
                types.RemoveAt(i);
                values.RemoveAt(i);
            }
        }

        /// <summary>
        /// Clear the attribute list.
        ///
        /// SAX parser writers can use this method to reset the attribute
        /// list between DocumentHandler.startElement events.  Normally,
        /// it will make sense to reuse the same AttributeListImpl object
        /// rather than allocating a new one each time.
        /// </summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler.StartElement"/>
        public virtual void Clear()
        {
            names.Clear();
            types.Clear();
            values.Clear();
        }

        ////////////////////////////////////////////////////////////////////
        // Implementation of org.xml.sax.AttributeList
        ////////////////////////////////////////////////////////////////////
        /// <summary>Return the number of attributes in the list.</summary>
        /// <returns>The number of attributes in the list.</returns>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.AttributeList.Length"/>
        public virtual int Length
        {
            get
            {
                return names.Count;
            }
        }

        /// <summary>Get the name of an attribute (by position).</summary>
        /// <param name="i">The position of the attribute in the list.</param>
        /// <returns>
        /// The attribute name as a string, or null if there
        ///         is no attribute at that position.
        /// </returns>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.AttributeList.Name"/>
        public virtual string? GetName(int i)
        {
            if (i < 0) {
                return null;
            }
            try {
                return (string)names[i];
            } catch (IndexOutOfRangeException) {
                return null;
            }
        }

        /// <summary>Get the type of an attribute (by position).</summary>
        /// <param name="i">The position of the attribute in the list.</param>
        /// <returns>
        /// The attribute type as a string ("NMTOKEN" for an
        ///         enumeration, and "CDATA" if no declaration was
        ///         read), or null if there is no attribute at
        ///         that position.
        /// </returns>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.AttributeList.Type"/>
        public virtual string? GetType(int i)
        {
            if (i < 0) {
                return null;
            }
            try {
                return (string)types[i];
            } catch (IndexOutOfRangeException) {
                return null;
            }
        }

        /// <summary>Get the value of an attribute (by position).</summary>
        /// <param name="i">The position of the attribute in the list.</param>
        /// <returns>
        /// The attribute value as a string, or null if
        ///         there is no attribute at that position.
        /// </returns>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.AttributeList.Value"/>
        public virtual string? GetValue(int i)
        {
            if (i < 0) {
                return null;
            }
            try {
                return (string)values[i];
            } catch (IndexOutOfRangeException) {
                return null;
            }
        }

        /// <summary>Get the type of an attribute (by name).</summary>
        /// <param name="name">The attribute name.</param>
        /// <returns>
        /// The attribute type as a string ("NMTOKEN" for an
        ///         enumeration, and "CDATA" if no declaration was
        ///         read).
        /// </returns>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.AttributeList.Type"/>
        public virtual string? GetType(string name)
        {
            return GetType(names.IndexOf(name));
        }

        /// <summary>Get the value of an attribute (by name).</summary>
        /// <param name="name">The attribute name.</param>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.AttributeList.Value"/>
        public virtual string? GetValue(string name)
        {
            return GetValue(names.IndexOf(name));
        }

        ////////////////////////////////////////////////////////////////////
        // Internal state.
        ////////////////////////////////////////////////////////////////////
        internal ArrayList names = new ArrayList();

        internal ArrayList types = new ArrayList();

        internal ArrayList values = new ArrayList();
    }
}
