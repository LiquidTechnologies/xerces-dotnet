// NamespaceSupport.java - generic Namespace support for SAX.
// http://www.saxproject.org
// Written by David Megginson
// This class is in the Public Domain.  NO WARRANTY!
// $Id: NamespaceSupport.java 226184 2005-04-08 10:53:24Z neeraj $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/xml/sax/helpers/NamespaceSupport.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers
{
    /// <summary>
    /// Encapsulate Namespace logic for use by applications using SAX,
    /// or internally by SAX drivers.
    ///
    /// <blockquote>
    /// <em>This module, both source code and documentation, is in the
    /// Public Domain, and comes with <strong>NO WARRANTY</strong>.</em>
    /// See <a href='http://www.saxproject.org'>http://www.saxproject.org</a>
    /// for further information.
    /// </blockquote>
    ///
    /// This class encapsulates the logic of Namespace processing: it
    /// tracks the declarations currently in force for each context and
    /// automatically processes qualified XML names into their Namespace
    /// parts; it can also be used in reverse for generating XML qnames
    /// from Namespaces.
    ///
    /// Namespace support objects are reusable, but the reset method
    /// must be invoked between each session.
    ///
    /// Here is a simple session:
    ///
    /// <pre>
    /// String parts[] = new String[3];
    /// NamespaceSupport support = new NamespaceSupport();
    ///
    /// support.pushContext();
    /// support.declarePrefix("", "http://www.w3.org/1999/xhtml");
    /// support.declarePrefix("dc", "http://www.purl.org/dc#");
    ///
    /// parts = support.processName("p", parts, false);
    /// System.out.println("Namespace URI: " + parts[0]);
    /// System.out.println("Local name: " + parts[1]);
    /// System.out.println("Raw name: " + parts[2]);
    ///
    /// parts = support.processName("dc:title", parts, false);
    /// System.out.println("Namespace URI: " + parts[0]);
    /// System.out.println("Local name: " + parts[1]);
    /// System.out.println("Raw name: " + parts[2]);
    ///
    /// support.popContext();
    /// </pre>
    ///
    /// Note that this class is optimized for the use case where most
    /// elements do not contain Namespace declarations: if the same
    /// prefix/URI mapping is repeated for each context (for example), this
    /// class will be somewhat less efficient.
    ///
    /// Although SAX drivers (parsers) may choose to use this class to
    /// implement namespace handling, they are not required to do so.
    /// Applications must track namespace information themselves if they
    /// want to use namespace information.
    /// </summary>
    public class NamespaceSupport
    {
        ////////////////////////////////////////////////////////////////////
        // Constants.
        ////////////////////////////////////////////////////////////////////
        /// <summary>
        /// The XML Namespace URI as a constant.
        /// The value is <c>http://www.w3.org/XML/1998/namespace</c>
        /// as defined in the "Namespaces in XML" * recommendation.
        ///
        /// This is the Namespace URI that is automatically mapped
        /// to the "xml" prefix.
        /// </summary>
        public const string XMLNS = "http://www.w3.org/XML/1998/namespace";

        /// <summary>
        /// The namespace declaration URI as a constant.
        /// The value is <c>http://www.w3.org/xmlns/2000/</c>, as defined
        /// in a backwards-incompatible erratum to the "Namespaces in XML"
        /// recommendation.  Because that erratum postdated SAX2, SAX2 defaults
        /// to the original recommendation, and does not normally use this URI.
        ///
        ///
        /// This is the Namespace URI that is optionally applied to
        /// <em>xmlns</em> and <em>xmlns:*</em> attributes, which are used to
        /// declare namespaces.  
        /// </summary>
        /// <seealso cref="SetNamespaceDeclUris"/>
        /// <seealso cref="IsNamespaceDeclUris"/>
        public const string NSDECL = "http://www.w3.org/xmlns/2000/";

        /// <summary>An empty enumeration.</summary>
        private static readonly Enumeration EMPTY_ENUMERATION = new ArrayList().ToEnumeration();

        ////////////////////////////////////////////////////////////////////
        // Constructor.
        ////////////////////////////////////////////////////////////////////
        /// <summary>Create a new Namespace support object.</summary>
        public NamespaceSupport()
        {
            Reset();
        }

        ////////////////////////////////////////////////////////////////////
        // Context management.
        ////////////////////////////////////////////////////////////////////
        /// <summary>
        /// Reset this Namespace support object for reuse.
        ///
        /// It is necessary to invoke this method before reusing the
        /// Namespace support object for a new session.  If namespace
        /// declaration URIs are to be supported, that flag must also
        /// be set to a non-default value.
        ///
        /// </summary>
        /// <seealso cref="SetNamespaceDeclUris"/>
        public virtual void Reset()
        {
            contexts = new Context[32];
            namespaceDeclUris = false;
            contextPos = 0;
            contexts[contextPos] = currentContext = new Context(this);
            currentContext.DeclarePrefix("xml", XMLNS);
        }

        /// <summary>
        /// Start a new Namespace context.
        /// The new context will automatically inherit
        /// the declarations of its parent context, but it will also keep
        /// track of which declarations were made within this context.
        ///
        /// Event callback code should start a new context once per element.
        /// This means being ready to call this in either of two places.
        /// For elements that don't include namespace declarations, the
        /// <em>ContentHandler.startElement()</em> callback is the right place.
        /// For elements with such a declaration, it'd done in the first
        /// <em>ContentHandler.startPrefixMapping()</em> callback.
        /// A boolean flag can be used to
        /// track whether a context has been started yet.  When either of
        /// those methods is called, it checks the flag to see if a new context
        /// needs to be started.  If so, it starts the context and sets the
        /// flag.  After <em>ContentHandler.startElement()</em>
        /// does that, it always clears the flag.
        ///
        /// Normally, SAX drivers would push a new context at the beginning
        /// of each XML element.  Then they perform a first pass over the
        /// attributes to process all namespace declarations, making
        /// <em>ContentHandler.startPrefixMapping()</em> callbacks.
        /// Then a second pass is made, to determine the namespace-qualified
        /// names for all attributes and for the element name.
        /// Finally all the information for the
        /// <em>ContentHandler.startElement()</em> callback is available,
        /// so it can then be made.
        ///
        /// The Namespace support object always starts with a base context
        /// already in force: in this context, only the "xml" prefix is
        /// declared.
        /// </summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler"/>
        /// <seealso cref="PopContext"/>
        public virtual void PushContext()
        {
            int max = contexts.Length;

            contextPos++;

                        // Extend the array if necessary
            if (contextPos >= max) {
                Context[] newContexts= new Context[max*2];
                Array.Copy(contexts, 0, newContexts, 0, max);
                max *= 2;
                contexts = newContexts;
            }

                        // Allocate the context if necessary.
            currentContext = contexts[contextPos]!;
            if (currentContext == null) {
                contexts[contextPos] = currentContext = new Context(this);
            }

                        // Set the parent, if any.
            if (contextPos > 0) {
                currentContext.SetParent(contexts[contextPos - 1]!);
            }
        }

        /// <summary>
        /// Revert to the previous Namespace context.
        ///
        /// Normally, you should pop the context at the end of each
        /// XML element.  After popping the context, all Namespace prefix
        /// mappings that were previously in force are restored.
        ///
        /// You must not attempt to declare additional Namespace
        /// prefixes after popping a context, unless you push another
        /// context first.
        /// </summary>
        /// <seealso cref="PushContext"/>
        public virtual void PopContext()
        {
            contexts[contextPos]!.Clear();
            contextPos--;
            if (contextPos < 0) {
                throw new InvalidOperationException();
            }
            currentContext = contexts[contextPos]!;
            }

        ////////////////////////////////////////////////////////////////////
        // Operations within a context.
        ////////////////////////////////////////////////////////////////////
        /// <summary>
        /// Declare a Namespace prefix.  All prefixes must be declared
        /// before they are referenced.  For example, a SAX driver (parser)
        /// would scan an element's attributes
        /// in two passes:  first for namespace declarations,
        /// then a second pass using <see cref="ProcessName">processName()</see> to
        /// interpret prefixes against (potentially redefined) prefixes.
        ///
        /// This method declares a prefix in the current Namespace
        /// context; the prefix will remain in force until this context
        /// is popped, unless it is shadowed in a descendant context.
        ///
        /// To declare the default element Namespace, use the empty string as
        /// the prefix.
        ///
        /// Note that there is an asymmetry in this library: <see cref="Prefix">getPrefix</see> will not return the "" prefix,
        /// even if you have declared a default element namespace.
        /// To check for a default namespace,
        /// you have to look it up explicitly using <see cref="GetURI">getURI</see>.
        /// This asymmetry exists to make it easier to look up prefixes
        /// for attribute names, where the default prefix is not allowed.
        /// </summary>
        /// <param name="prefix">
        /// The prefix to declare, or the empty string to
        /// indicate the default element namespace.  This may never have
        /// the value "xml" or "xmlns".
        /// </param>
        /// <param name="uri">The Namespace URI to associate with the prefix.</param>
        /// <returns>true if the prefix was legal, false otherwise</returns>
        /// <seealso cref="ProcessName"/>
        /// <seealso cref="GetURI"/>
        /// <seealso cref="Prefix"/>
        public virtual bool DeclarePrefix(string prefix, string uri)
        {
            if (prefix.Equals("xml", StringComparison.Ordinal) || prefix.Equals("xmlns", StringComparison.Ordinal)) {
                return false;
            } else {
                currentContext.DeclarePrefix(prefix, uri);
                return true;
            }
        }

        /// <summary>
        /// Process a raw XML qualified name, after all declarations in the
        /// current context have been handled by <see cref="DeclarePrefix">declarePrefix()</see>.
        ///
        /// This method processes a raw XML qualified name in the
        /// current context by removing the prefix and looking it up among
        /// the prefixes currently declared.  The return value will be the
        /// array supplied by the caller, filled in as follows:
        ///
        /// <dl>
        /// <dt>parts[0]</dt>
        /// <dd>The Namespace URI, or an empty string if none is
        ///  in use.</dd>
        /// <dt>parts[1]</dt>
        /// <dd>The local name (without prefix).</dd>
        /// <dt>parts[2]</dt>
        /// <dd>The original raw name.</dd>
        /// </dl>
        ///
        /// All of the strings in the array will be internalized.  If
        /// the raw name has a prefix that has not been declared, then
        /// the return value will be null.
        ///
        /// Note that attribute names are processed differently than
        /// element names: an unprefixed element name will receive the
        /// default Namespace (if any), while an unprefixed attribute name
        /// will not.
        /// </summary>
        /// <param name="qName">The XML qualified name to be processed.</param>
        /// <param name="parts">
        /// An array supplied by the caller, capable of
        ///        holding at least three members.
        /// </param>
        /// <param name="isAttribute">
        /// A flag indicating whether this is an
        ///        attribute name (true) or an element name (false).
        /// </param>
        /// <returns>
        /// The supplied array holding three internalized strings
        ///        representing the Namespace URI (or empty string), the
        ///        local name, and the XML qualified name; or null if there
        ///        is an undeclared prefix.
        /// </returns>
        /// <seealso cref="DeclarePrefix"/>
        /// <seealso cref="string.Intern"/>
        public virtual string[]? ProcessName(string qName, string[] parts, bool isAttribute)
        {
            string[]? myParts= currentContext.ProcessName(qName, isAttribute);
            if (myParts == null) {
                return null;
            } else {
                parts[0] = myParts[0];
                parts[1] = myParts[1];
                parts[2] = myParts[2];
                return parts;
            }
        }

        /// <summary>
        /// Look up a prefix and get the currently-mapped Namespace URI.
        ///
        /// This method looks up the prefix in the current context.
        /// Use the empty string ("") for the default Namespace.
        /// </summary>
        /// <param name="prefix">The prefix to look up.</param>
        /// <returns>
        /// The associated Namespace URI, or null if the prefix
        ///         is undeclared in this context.
        /// </returns>
        /// <seealso cref="Prefix"/>
        /// <seealso cref="Prefixes"/>
        public virtual string? GetURI(string prefix)
        {
            return currentContext.GetURI(prefix);
        }

        /// <summary>
        /// Return an enumeration of all prefixes whose declarations are
        /// active in the current context.
        /// This includes declarations from parent contexts that have
        /// not been overridden.
        ///
        /// <strong>Note:</strong> if there is a default prefix, it will not be
        /// returned in this enumeration; check for the default prefix
        /// using the <see cref="GetURI">getURI</see> with an argument of "".
        /// </summary>
        /// <returns>An enumeration of prefixes (never empty).</returns>
        /// <seealso cref="DeclaredPrefixes"/>
        /// <seealso cref="GetURI"/>
        public virtual Enumeration Prefixes
        {
            get
            {
                return currentContext.Prefixes;
            }
        }

        /// <summary>
        /// Return one of the prefixes mapped to a Namespace URI.
        ///
        /// If more than one prefix is currently mapped to the same
        /// URI, this method will make an arbitrary selection; if you
        /// want all of the prefixes, use the <see cref="Prefixes"/>
        /// method instead.
        ///
        /// <strong>Note:</strong> this will never return the empty (default) prefix;
        /// to check for a default prefix, use the <see cref="GetURI">getURI</see>
        /// method with an argument of "".
        /// </summary>
        /// <param name="uri">the namespace URI</param>
        /// <returns>
        /// one of the prefixes currently mapped to the URI supplied,
        ///         or null if none is mapped or if the URI is assigned to
        ///         the default namespace
        /// </returns>
        /// <seealso cref="Prefixes"/>
        /// <seealso cref="GetURI"/>
        public virtual string? GetPrefix(string uri)
        {
            return currentContext.GetPrefix(uri);
        }

        /// <summary>
        /// Return an enumeration of all prefixes for a given URI whose
        /// declarations are active in the current context.
        /// This includes declarations from parent contexts that have
        /// not been overridden.
        ///
        /// This method returns prefixes mapped to a specific Namespace
        /// URI.  The xml: prefix will be included.  If you want only one
        /// prefix that's mapped to the Namespace URI, and you don't care
        /// which one you get, use the <see cref="Prefix">getPrefix</see>
        ///  method instead.
        ///
        /// <strong>Note:</strong> the empty (default) prefix is <em>never</em> included
        /// in this enumeration; to check for the presence of a default
        /// Namespace, use the <see cref="GetURI">getURI</see> method with an
        /// argument of "".
        /// </summary>
        /// <param name="uri">The Namespace URI.</param>
        /// <returns>An enumeration of prefixes (never empty).</returns>
        /// <seealso cref="Prefix"/>
        /// <seealso cref="DeclaredPrefixes"/>
        /// <seealso cref="GetURI"/>
        public virtual Enumeration GetPrefixes(string uri)
        {
            ArrayList prefixes = new ArrayList();
            Enumeration allPrefixes = Prefixes;
            while (allPrefixes.HasMoreElements()) {
                string prefix = (string)allPrefixes.NextElement()!;
                if (uri.Equals(GetURI(prefix), StringComparison.Ordinal)) {
                prefixes.Add(prefix);
                }
            }
            return prefixes.ToEnumeration();
        }

        /// <summary>
        /// Return an enumeration of all prefixes declared in this context.
        ///
        /// The empty (default) prefix will be included in this
        /// enumeration; note that this behaviour differs from that of
        /// <see cref="Prefix"/> and <see cref="Prefixes"/>.
        /// </summary>
        /// <returns>
        /// An enumeration of all prefixes declared in this
        ///         context.
        /// </returns>
        /// <seealso cref="Prefixes"/>
        /// <seealso cref="GetURI"/>
        public virtual Enumeration DeclaredPrefixes
        {
            get
            {
                return currentContext.DeclaredPrefixes;
            }
        }

        /// <summary>
        /// Returns true if namespace declaration attributes are placed into
        /// a namespace.  This behavior is not the default.
        /// </summary>
        public virtual bool IsNamespaceDeclUris
        {
            get
            {
                return namespaceDeclUris;
            }
            // <summary>
            // Controls whether namespace declaration attributes are placed
            // into the <see cref="NSDECL">NSDECL</see> namespace
            // by <see cref="ProcessName">processName()</see>.  This may only be
            // changed before any contexts have been pushed.
            // </summary>
            // <exception cref="InvalidOperationException">
            // when attempting to set this
            // after any context has been pushed.
            // </exception>
            set
            {
                if (contextPos != 0)
                    throw new InvalidOperationException ();
                if (value == namespaceDeclUris)
                    return;
                namespaceDeclUris = value;
                if (value)
                    currentContext.DeclarePrefix("xmlns", NSDECL);
                else {
                    contexts[contextPos] = currentContext = new Context(this);
                    currentContext.DeclarePrefix("xml", XMLNS);
                }
            }
        }

        ////////////////////////////////////////////////////////////////////
        // Internal state.
        ////////////////////////////////////////////////////////////////////
        private Context?[] contexts = null!; // PORT: set by Reset(), called from the constructor

        private Context currentContext = null!; // PORT: set by Reset(), called from the constructor

        private int contextPos;

        private bool namespaceDeclUris;

        ////////////////////////////////////////////////////////////////////
        // Internal classes.
        ////////////////////////////////////////////////////////////////////
        /// <summary>
        /// Internal class for a single Namespace context.
        ///
        /// This module caches and reuses Namespace contexts,
        /// so the number allocated
        /// will be equal to the element depth of the document, not to the total
        /// number of elements (i.e. 5-10 rather than tens of thousands).
        /// Also, data structures used to represent contexts are shared when
        /// possible (child contexts without declarations) to further reduce
        /// the amount of memory that's consumed.
        ///
        /// </summary>
        // PORT: non-static inner class in Java - needs an explicit outer reference.
        internal sealed class Context
        {
            /// <summary>Create the root-level Namespace context.</summary>
            private readonly NamespaceSupport outer;

            internal Context(NamespaceSupport outer)
            {
                this.outer = outer;
                CopyTables();
            }

            /// <summary>
            /// (Re)set the parent of this Namespace context.
            /// The context must either have been freshly constructed,
            /// or must have been cleared.
            /// </summary>
            /// <param name="context">The parent Namespace context object.</param>
            internal void SetParent(Context parent)
            {
                this.parent = parent;
                declarations = null;
                prefixTable = parent.prefixTable;
                uriTable = parent.uriTable;
                elementNameTable = parent.elementNameTable;
                attributeNameTable = parent.attributeNameTable;
                defaultNS = parent.defaultNS;
                declSeen = false;
            }

            /// <summary>
            /// Makes associated state become collectible,
            /// invalidating this context.
            /// <see cref="SetParent"/> must be called before
            /// this context may be used again.
            /// </summary>
            internal void Clear()
            {
                parent = null;
                prefixTable = null;
                uriTable = null;
                elementNameTable = null;
                attributeNameTable = null;
                defaultNS = null;
            }

            /// <summary>Declare a Namespace prefix for this context.</summary>
            /// <param name="prefix">The prefix to declare.</param>
            /// <param name="uri">The associated Namespace URI.</param>
            /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.NamespaceSupport.DeclarePrefix"/>
            internal void DeclarePrefix(string prefix, string uri)
            {
                                // Lazy processing...
                //      if (!declsOK)
                //      throw new IllegalStateException (
                //          "can't declare any more prefixes in this context");
                        if (!declSeen) {
                        CopyTables();
                        }
                        if (declarations == null) {
                        declarations = new ArrayList();
                        }

                        prefix = prefix.Intern();
                        uri = uri.Intern();
                        if ("".Equals(prefix, StringComparison.Ordinal)) {
                        if ("".Equals(uri, StringComparison.Ordinal)) {
                            defaultNS = null;
                        } else {
                            defaultNS = uri;
                        }
                        } else {
                        prefixTable![prefix] = uri;
                        uriTable![uri] = prefix; // may wipe out another prefix
                        }
                        declarations.Add(prefix);
            }

            /// <summary>Process an XML qualified name in this context.</summary>
            /// <param name="qName">The XML qualified name.</param>
            /// <param name="isAttribute">true if this is an attribute name.</param>
            /// <returns>
            /// An array of three strings containing the
            ///         URI part (or empty string), the local part,
            ///         and the raw name, all internalized, or null
            ///         if there is an undeclared prefix.
            /// </returns>
            /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.NamespaceSupport.ProcessName"/>
            internal string[]? ProcessName(string qName, bool isAttribute)
            {
                string[]? name;
                Hashtable? table;

                        // Select the appropriate table.
                if (isAttribute) {
                table = attributeNameTable;
                } else {
                table = elementNameTable;
                }

                        // Start by looking in the cache, and
                        // return immediately if the name
                        // is already known in this content
                name = (string[]?)table![qName];
                if (name != null) {
                return name;
                }

                        // We haven't seen this name in this
                        // context before.  Maybe in the parent
                        // context, but we can't assume prefix
                        // bindings are the same.
                name = new string[3];
                name[2] = qName.Intern();
                int index = qName.IndexOf(':');


                        // No prefix.
                if (index == -1) {
                if (isAttribute) {
                    if (qName == "xmlns" && outer.namespaceDeclUris)
                    name[0] = NSDECL;
                    else
                    name[0] = "";
                } else if (defaultNS == null) {
                    name[0] = "";
                } else {
                    name[0] = defaultNS;
                }
                name[1] = name[2];
                }

                        // Prefix
                else {
                string prefix = qName.Substring(0, index);
                string local = qName.Substring(index+1);
                string? uri;
                if ("".Equals(prefix, StringComparison.Ordinal)) {
                    uri = defaultNS;
                } else {
                    uri = (string?)prefixTable![prefix];
                }
                if (uri == null
                    || (!isAttribute && "xmlns".Equals(prefix, StringComparison.Ordinal))) {
                    return null;
                }
                name[0] = uri;
                name[1] = local.Intern();
                }

                        // Save in the cache for future use.
                        // (Could be shared with parent context...)
                table[name[2]] = name;
                return name;
            }

            /// <summary>Look up the URI associated with a prefix in this context.</summary>
            /// <param name="prefix">The prefix to look up.</param>
            /// <returns>
            /// The associated Namespace URI, or null if none is
            ///         declared.
            /// </returns>
            /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.NamespaceSupport.GetURI"/>
            internal string? GetURI(string prefix)
            {
                if ("".Equals(prefix, StringComparison.Ordinal)) {
                return defaultNS;
                } else if (prefixTable == null) {
                return null;
                } else {
                return (string?)prefixTable[prefix];
                }
            }

            /// <summary>
            /// Look up one of the prefixes associated with a URI in this context.
            ///
            /// Since many prefixes may be mapped to the same URI,
            /// the return value may be unreliable.
            /// </summary>
            /// <param name="uri">The URI to look up.</param>
            /// <returns>The associated prefix, or null if none is declared.</returns>
            /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.NamespaceSupport.Prefix"/>
            internal string? GetPrefix(string uri)
            {
                if (uriTable == null) {
                return null;
                } else {
                return (string?)uriTable[uri];
                }
            }

            /// <summary>Return an enumeration of prefixes declared in this context.</summary>
            /// <returns>An enumeration of prefixes (possibly empty).</returns>
            /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.NamespaceSupport.DeclaredPrefixes"/>
            internal Enumeration DeclaredPrefixes
            {
                get
                {
                    if (declarations == null) {
                    return EMPTY_ENUMERATION;
                    } else {
                    return declarations.ToEnumeration();
                    }
                }
            }

            /// <summary>
            /// Return an enumeration of all prefixes currently in force.
            ///
            /// The default prefix, if in force, is <em>not</em>
            /// returned, and will have to be checked for separately.
            /// </summary>
            /// <returns>An enumeration of prefixes (never empty).</returns>
            /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.NamespaceSupport.Prefixes"/>
            internal Enumeration Prefixes
            {
                get
                {
                    if (prefixTable == null) {
                    return EMPTY_ENUMERATION;
                    } else {
                    return prefixTable.Keys.ToEnumeration();
                    }
                }
            }

            ////////////////////////////////////////////////////////////////
            // Internal methods.
            ////////////////////////////////////////////////////////////////
            /// <summary>
            /// Copy on write for the internal tables in this context.
            ///
            /// This class is optimized for the normal case where most
            /// elements do not contain Namespace declarations.
            /// </summary>
            private void CopyTables()
            {
                if (prefixTable != null) {
                prefixTable = (Hashtable)prefixTable.Clone();
                } else {
                prefixTable = new Hashtable();
                }
                if (uriTable != null) {
                uriTable = (Hashtable)uriTable.Clone();
                } else {
                uriTable = new Hashtable();
                }
                elementNameTable = new Hashtable();
                attributeNameTable = new Hashtable();
                declSeen = true;
            }

            ////////////////////////////////////////////////////////////////
            // Protected state.
            ////////////////////////////////////////////////////////////////
            internal Hashtable? prefixTable;

            internal Hashtable? uriTable;

            internal Hashtable? elementNameTable;

            internal Hashtable? attributeNameTable;

            internal string? defaultNS = null;

            ////////////////////////////////////////////////////////////////
            // Internal state.
            ////////////////////////////////////////////////////////////////
            private ArrayList? declarations = null;

            private bool declSeen = false;

            private Context? parent = null;
        }
    }
}
