/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 * 
 *      http://www.apache.org/licenses/LICENSE-2.0
 * 
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// Aug 21, 2000:
//   Fixed bug in isElement and made HTMLdtd public.
//   Contributed by Eric SCHAEFFER" <eschaeffer@posterconseil.com>
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xml/serialize/HTMLdtd.java, commit d1046958).

using System;
using System.Collections;
using System.IO;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;

namespace LiquidTechnologies.Xml.Serialize
{
    /// <summary>
    /// Utility class for accessing information specific to HTML documents.
    /// The HTML DTD is expressed as three utility function groups. Two methods
    /// allow for checking whether an element requires an open tag on printing
    /// (<see cref="IsEmptyTag"/>) or on parsing (<see cref="IsOptionalClosing"/>).
    ///
    /// Two other methods translate character references from name to value and
    /// from value to name. A small entities resource is loaded into memory the
    /// first time any of these methods is called for fast and efficient access.
    ///
    /// </summary>
    [Obsolete("This class was deprecated in Xerces 2.9.0. It is recommended that new applications use JAXP's Transformation API for XML (TrAX) for serializing HTML. See the Xerces documentation for more information.")]
    public sealed class HTMLdtd
    {
        /// <summary>Public identifier for HTML 4.01 (Strict) document type.</summary>
        public const string HTMLPublicId = "-//W3C//DTD HTML 4.01//EN";

        /// <summary>System identifier for HTML 4.01 (Strict) document type.</summary>
        public static readonly string HTMLSystemId = "http://www.w3.org/TR/html4/strict.dtd";

        /// <summary>Public identifier for XHTML 1.0 (Strict) document type.</summary>
        public const string XHTMLPublicId = "-//W3C//DTD XHTML 1.0 Strict//EN";

        /// <summary>System identifier for XHTML 1.0 (Strict) document type.</summary>
        public static readonly string XHTMLSystemId = "http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd";

        /// <summary>
        /// Table of reverse character reference mapping. Character codes are held
        /// as single-character strings, mapped to their reference name.
        /// </summary>
        private static Hashtable _byChar;

        /// <summary>
        /// Table of entity name to value mapping. Entities are held as strings,
        /// character references as <c>Character</c> objects.
        /// </summary>
        private static Hashtable _byName;

        private static Hashtable _boolAttrs;

        /// <summary>Holds element definitions.</summary>
        private static Hashtable _elemDefs;

        /// <summary>
        /// Locates the HTML entities file that is loaded upon initialization.
        /// This file is a resource loaded with the default class loader.
        /// </summary>
        private const string ENTITIES_RESOURCE = "HTMLEntities.res";

        /// <summary>Only opening tag should be printed.</summary>
        private const int ONLY_OPENING = 0x0001;

        /// <summary>Element contains element content only.</summary>
        private const int ELEM_CONTENT = 0x0002;

        /// <summary>Element preserve spaces.</summary>
        private const int PRESERVE = 0x0004;

        /// <summary>Optional closing tag.</summary>
        private const int OPT_CLOSING = 0x0008;

        /// <summary>Element is empty (also means only opening tag)</summary>
        private const int EMPTY = 0x0010 | ONLY_OPENING;

        /// <summary>Allowed to appear in head.</summary>
        private const int ALLOWED_HEAD = 0x0020;

        /// <summary>When opened, closes P.</summary>
        private const int CLOSE_P = 0x0040;

        /// <summary>When opened, closes DD or DT.</summary>
        private const int CLOSE_DD_DT = 0x0080;

        /// <summary>When opened, closes itself.</summary>
        private const int CLOSE_SELF = 0x0100;

        /// <summary>When opened, closes another table section.</summary>
        private const int CLOSE_TABLE = 0x0200;

        /// <summary>When opened, closes TH or TD.</summary>
        private const int CLOSE_TH_TD = 0x04000;

        /// <summary>
        /// Returns true if element is declared to be empty. HTML elements are
        /// defines as empty in the DTD, not by the document syntax.
        /// </summary>
        /// <param name="tagName">the element tag name (upper case)</param>
        /// <returns>true if element is empty</returns>
        public static bool IsEmptyTag(string tagName)
        {
            return IsElement( tagName, EMPTY );
        }

        /// <summary>
        /// Returns true if element is declared to have element content.
        /// Whitespaces appearing inside element content will be ignored,
        /// other text will simply report an error.
        /// </summary>
        /// <param name="tagName">the element tag name (upper case)</param>
        /// <returns>true if element content</returns>
        public static bool IsElementContent(string tagName)
        {
            return IsElement( tagName, ELEM_CONTENT );
        }

        /// <summary>
        /// Returns true if element's textual contents preserves spaces.
        /// This only applies to PRE and TEXTAREA, all other HTML elements
        /// do not preserve space.
        /// </summary>
        /// <param name="tagName">the element tag name (upper case)</param>
        /// <returns>true if element's text content preserves spaces</returns>
        public static bool IsPreserveSpace(string tagName)
        {
            return IsElement( tagName, PRESERVE );
        }

        /// <summary>
        /// Returns true if element's closing tag is optional and need not
        /// exist. An error will not be reported for such elements if they
        /// are not closed. For example, <c>LI</c> is most often not closed.
        /// </summary>
        /// <param name="tagName">the element tag name (upper case)</param>
        /// <returns>true if closing tag implied</returns>
        public static bool IsOptionalClosing(string tagName)
        {
            return IsElement( tagName, OPT_CLOSING );
        }

        /// <summary>
        /// Returns true if element's closing tag is generally not printed.
        /// For example, <c>LI</c> should not print the closing tag.
        /// </summary>
        /// <param name="tagName">the element tag name (upper case)</param>
        /// <returns>true if only opening tag should be printed</returns>
        public static bool IsOnlyOpening(string tagName)
        {
            return IsElement( tagName, ONLY_OPENING );
        }

        /// <summary>
        /// Returns true if the opening of one element (<c>tagName</c>) implies
        /// the closing of another open element (<c>openTag</c>). For example,
        /// every opening <c>LI</c> will close the previously open <c>LI</c>,
        /// and every opening <c>BODY</c> will close the previously open <c>HEAD</c>.
        /// </summary>
        /// <param name="tagName">the newly opened element</param>
        /// <param name="openTag">the already opened element</param>
        /// <returns>true if closing tag closes opening tag</returns>
        public static bool IsClosing(string tagName, string openTag)
        {
            // Several elements are defined as closing the HEAD
            if ( openTag.EqualsIgnoreCase( "HEAD" ) )
                return ! IsElement( tagName, ALLOWED_HEAD );
            // P closes iteself
            if ( openTag.EqualsIgnoreCase( "P" ) )
                return IsElement( tagName, CLOSE_P );
            // DT closes DD, DD closes DT
            if ( openTag.EqualsIgnoreCase( "DT" ) || openTag.EqualsIgnoreCase( "DD" ) )
                return IsElement( tagName, CLOSE_DD_DT );
            // LI and OPTION close themselves
            if ( openTag.EqualsIgnoreCase( "LI" ) || openTag.EqualsIgnoreCase( "OPTION" ) )
                return IsElement( tagName, CLOSE_SELF );
            // Each of these table sections closes all the others
            if ( openTag.EqualsIgnoreCase( "THEAD" ) || openTag.EqualsIgnoreCase( "TFOOT" ) ||
                 openTag.EqualsIgnoreCase( "TBODY" ) || openTag.EqualsIgnoreCase( "TR" ) ||
                 openTag.EqualsIgnoreCase( "COLGROUP" ) )
                return IsElement( tagName, CLOSE_TABLE );
            // TD closes TH and TH closes TD
            if ( openTag.EqualsIgnoreCase( "TH" ) || openTag.EqualsIgnoreCase( "TD" ) )
                return IsElement( tagName, CLOSE_TH_TD );
            return false;
        }

        /// <summary>
        /// Returns true if the specified attribute is a URI and should be
        /// escaped appropriately. In HTML URIs are escaped differently
        /// than normal attributes.
        /// </summary>
        /// <param name="tagName">the element's tag name (unused)</param>
        /// <param name="attrName">the attribute's name</param>
        /// <returns>true if the specified attribute is a URI</returns>
        public static bool IsURI(string tagName, string attrName)
        {
            // Stupid checks.
            return ( attrName.EqualsIgnoreCase( "href" ) || attrName.EqualsIgnoreCase( "src" ) );
        }

        /// <summary>
        /// Returns true if the specified attribute is a boolean and should be
        /// printed without the value. This applies to attributes that are true
        /// if they exist, such as selected (OPTION/INPUT).
        /// </summary>
        /// <param name="tagName">the element's tag name</param>
        /// <param name="attrName">the attribute's name</param>
        /// <returns>true if the specified attribute is a boolean</returns>
        public static bool IsBoolean(string tagName, string attrName)
        {
            string[] attrNames;

            attrNames = (string[]) _boolAttrs[tagName.ToUpperInvariant()];
            if ( attrNames == null )
                return false;
            for ( int i = 0 ; i < attrNames.Length ; ++i )
                if ( attrNames[ i ].EqualsIgnoreCase( attrName ) )
                    return true;
            return false;
        }

        /// <summary>
        /// Returns the value of an HTML character reference by its name. If the
        /// reference is not found or was not defined as a character reference,
        /// returns EOF (-1).
        /// </summary>
        /// <param name="name">name of character reference</param>
        /// <returns>a character code or EOF (-1)</returns>
        public static int CharFromName(string name)
        {
            object    value;

            Initialize();
            value = _byName[name];
            if ( value != null && value is int ) {
                return ( (int?) value ).Value;
            }
            return -1;
        }

        /// <summary>
        /// Returns the name of an HTML character reference based on its character
        /// value. Only valid for entities defined from character references. If no
        /// such character value was defined, return null.
        /// </summary>
        /// <param name="value">Character value of entity</param>
        /// <returns>Entity's name or null</returns>
        public static string FromChar(int value)
        {
            if (value > 0xffff)
                 return null;

             string name;

             Initialize();
             name = (string) _byChar[JavaInteger.ValueOf( value )];
             return name;
        }

        /// <summary>
        /// Initialize upon first access. Will load all the HTML character references
        /// into a list that is accessible by name or character value and is optimized
        /// for character substitution. This method may be called any number of times
        /// but will execute only once.
        /// </summary>
        private static void Initialize()
        {
            Stream     @is = null;
            TextReader      reader = null;
            int             index;
            string          name;
            string          value;
            int             code;
            string          line;

            // Make sure not to initialize twice.
            if ( _byName != null )
                return;
            try {
                _byName = new Hashtable();
                _byChar = new Hashtable();
                // PORT: Java Class.getResourceAsStream (relative to org.apache.xml.serialize) -> embedded resource
                @is = typeof(HTMLdtd).Assembly.GetManifestResourceStream( "org.apache.xml.serialize." + ENTITIES_RESOURCE );
                if ( @is == null ) {
                    throw new Exception(
                        DOMMessageFormatter.FormatMessage(
                        DOMMessageFormatter.SERIALIZER_DOMAIN,
                        "ResourceNotFound", new object[] {ENTITIES_RESOURCE}));
                }
                reader = JavaCharset.NewInputStreamReader( @is, "ASCII" );
                line = reader.ReadLine();
                while ( line != null ) {
                    if ( line.Length == 0 || line[0] == '#' ) {
                        line = reader.ReadLine();
                        continue;
                    }
                    index = line.IndexOf( ' ' );
                    if ( index > 1 ) {
                        name = line.Substring(0, index);
                        ++index;
                        if ( index < line.Length ) {
                            value = line.Substring(index);
                            index = value.IndexOf( ' ' );
                            if ( index > 0 )
                                value = value.Substring(0, index);
                            code = JavaInteger.ParseInt( value );
                                            DefineEntity( name, (char) code );
                        }
                    }
                    line = reader.ReadLine();
                }
                @is.Close();
            }  catch ( Exception except ) {
                throw new Exception(
                    DOMMessageFormatter.FormatMessage(
                    DOMMessageFormatter.SERIALIZER_DOMAIN,
                    "ResourceNotLoaded", new object[] {ENTITIES_RESOURCE, except.ToString()}));
            } finally {
                if ( @is != null ) {
                    try {
                        @is.Close();
                    } catch (Exception) { }
                }
            }
        }

        /// <summary>
        /// Defines a new character reference. The reference's name and value are
        /// supplied. Nothing happens if the character reference is already defined.
        ///
        /// Unlike internal entities, character references are a string to single
        /// character mapping. They are used to map non-ASCII characters both on
        /// parsing and printing, primarily for HTML documents. '&lt;amp;' is an
        /// example of a character reference.
        ///
        /// </summary>
        /// <param name="name">the entity's name</param>
        /// <param name="value">the entity's value</param>
        private static void DefineEntity(string name, char value)
        {
            if ( _byName[name] == null ) {
                _byName[name] = JavaInteger.ValueOf( value );
                _byChar[JavaInteger.ValueOf( value )] = name;
            }
        }

        private static void DefineElement(string name, int flags)
        {
            _elemDefs[name] = JavaInteger.ValueOf( flags );
        }

        private static void DefineBoolean(string tagName, string attrName)
        {
            DefineBoolean( tagName, new string[] { attrName } );
        }

        private static void DefineBoolean(string tagName, string[] attrNames)
        {
            _boolAttrs[tagName] = attrNames;
        }

        private static bool IsElement(string name, int flag)
        {
            int? flags;

            flags = (int?) _elemDefs[name.ToUpperInvariant()];
            if ( flags == null ) {
                return false;
            }
            return ( ( flags.Value & flag ) == flag );
        }

        static HTMLdtd()
        {
            _elemDefs = new Hashtable();
            DefineElement( "ADDRESS", CLOSE_P );
            DefineElement( "AREA", EMPTY );
            DefineElement( "BASE",  EMPTY | ALLOWED_HEAD );
            DefineElement( "BASEFONT", EMPTY );
            DefineElement( "BLOCKQUOTE", CLOSE_P );
            DefineElement( "BODY", OPT_CLOSING );
            DefineElement( "BR", EMPTY );
            DefineElement( "COL", EMPTY );
            DefineElement( "COLGROUP", ELEM_CONTENT | OPT_CLOSING | CLOSE_TABLE );
            DefineElement( "DD", OPT_CLOSING | ONLY_OPENING | CLOSE_DD_DT );
            DefineElement( "DIV", CLOSE_P );
            DefineElement( "DL", ELEM_CONTENT | CLOSE_P );
            DefineElement( "DT", OPT_CLOSING | ONLY_OPENING | CLOSE_DD_DT );
            DefineElement( "FIELDSET", CLOSE_P );
            DefineElement( "FORM", CLOSE_P );
            DefineElement( "FRAME", EMPTY | OPT_CLOSING );
            DefineElement( "H1", CLOSE_P );
            DefineElement( "H2", CLOSE_P );
            DefineElement( "H3", CLOSE_P );
            DefineElement( "H4", CLOSE_P );
            DefineElement( "H5", CLOSE_P );
            DefineElement( "H6", CLOSE_P );
            DefineElement( "HEAD", ELEM_CONTENT | OPT_CLOSING );
            DefineElement( "HR", EMPTY | CLOSE_P );
            DefineElement( "HTML", ELEM_CONTENT | OPT_CLOSING );
            DefineElement( "IMG", EMPTY );
            DefineElement( "INPUT", EMPTY );
            DefineElement( "ISINDEX", EMPTY | ALLOWED_HEAD );
            DefineElement( "LI", OPT_CLOSING | ONLY_OPENING | CLOSE_SELF );
            DefineElement( "LINK", EMPTY | ALLOWED_HEAD );
            DefineElement( "MAP", ALLOWED_HEAD );
            DefineElement( "META", EMPTY | ALLOWED_HEAD );
            DefineElement( "OL", ELEM_CONTENT | CLOSE_P );
            DefineElement( "OPTGROUP", ELEM_CONTENT );
            DefineElement( "OPTION", OPT_CLOSING | ONLY_OPENING | CLOSE_SELF );
            DefineElement( "P", OPT_CLOSING | CLOSE_P | CLOSE_SELF );
            DefineElement( "PARAM", EMPTY );
            DefineElement( "PRE", PRESERVE | CLOSE_P );
            DefineElement( "SCRIPT", ALLOWED_HEAD | PRESERVE );
            DefineElement( "NOSCRIPT", ALLOWED_HEAD | PRESERVE );
            DefineElement( "SELECT", ELEM_CONTENT );
            DefineElement( "STYLE", ALLOWED_HEAD | PRESERVE );
            DefineElement( "TABLE", ELEM_CONTENT | CLOSE_P );
            DefineElement( "TBODY", ELEM_CONTENT | OPT_CLOSING | CLOSE_TABLE );
            DefineElement( "TD", OPT_CLOSING | CLOSE_TH_TD );
            DefineElement( "TEXTAREA", PRESERVE );
            DefineElement( "TFOOT", ELEM_CONTENT | OPT_CLOSING | CLOSE_TABLE );
            DefineElement( "TH", OPT_CLOSING | CLOSE_TH_TD );
            DefineElement( "THEAD", ELEM_CONTENT | OPT_CLOSING | CLOSE_TABLE );
            DefineElement( "TITLE", ALLOWED_HEAD );
            DefineElement( "TR", ELEM_CONTENT | OPT_CLOSING | CLOSE_TABLE );
            DefineElement( "UL", ELEM_CONTENT | CLOSE_P );

            _boolAttrs = new Hashtable();
            DefineBoolean( "AREA", "href" );
            DefineBoolean( "BUTTON", "disabled" );
            DefineBoolean( "DIR", "compact" );
            DefineBoolean( "DL", "compact" );
            DefineBoolean( "FRAME", "noresize" );
            DefineBoolean( "HR", "noshade" );
            DefineBoolean( "IMAGE", "ismap" );
            DefineBoolean( "INPUT", new string[] { "defaultchecked", "checked", "readonly", "disabled" } );
            DefineBoolean( "LINK", "link" );
            DefineBoolean( "MENU", "compact" );
            DefineBoolean( "OBJECT", "declare" );
            DefineBoolean( "OL", "compact" );
            DefineBoolean( "OPTGROUP", "disabled" );
            DefineBoolean( "OPTION", new string[] { "default-selected", "selected", "disabled" } );
            DefineBoolean( "SCRIPT", "defer" );
            DefineBoolean( "SELECT", new string[] { "multiple", "disabled" } );
            DefineBoolean( "STYLE", "disabled" );
            DefineBoolean( "TD", "nowrap" );
            DefineBoolean( "TH", "nowrap" );
            DefineBoolean( "TEXTAREA", new string[] { "disabled", "readonly" } );
            DefineBoolean( "UL", "compact" );

            Initialize();
        }
    }
}
