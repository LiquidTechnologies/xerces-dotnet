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
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xerces/util/URI.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// *******************************************************************
    /// A class to represent a Uniform Resource Identifier (URI). This class
    /// is designed to handle the parsing of URIs and provide access to
    /// the various components (scheme, host, port, userinfo, path, query
    /// string and fragment) that may constitute a URI.
    ///
    /// Parsing of a URI specification is done according to the URI
    /// syntax described in
    /// <a href="http://www.ietf.org/rfc/rfc2396.txt?number=2396">RFC 2396</a>,
    /// and amended by
    /// <a href="http://www.ietf.org/rfc/rfc2732.txt?number=2732">RFC 2732</a>.
    ///
    /// Every absolute URI consists of a scheme, followed by a colon (':'),
    /// followed by a scheme-specific part. For URIs that follow the
    /// "generic URI" syntax, the scheme-specific part begins with two
    /// slashes ("//") and may be followed by an authority segment (comprised
    /// of user information, host, and port), path segment, query segment
    /// and fragment. Note that RFC 2396 no longer specifies the use of the
    /// parameters segment and excludes the "user:password" syntax as part of
    /// the authority segment. If "user:password" appears in a URI, the entire
    /// user/password string is stored as userinfo.
    ///
    /// For URIs that do not follow the "generic URI" syntax (e.g. mailto),
    /// the entire scheme-specific part is treated as the "path" portion
    /// of the URI.
    ///
    /// Note that, unlike the java.net.URL class, this class does not provide
    /// any built-in network access functionality nor does it provide any
    /// scheme-specific functionality (for example, it does not know a
    /// default port for a specific scheme). Rather, it only knows the
    /// grammar and basic set of operations that can be applied to a URI.
    /// </summary>
    [Serializable]
    public class URI
    {
        /// <summary>
        /// ****************************************************************
        /// MalformedURIExceptions are thrown in the process of building a URI
        /// or setting fields on a URI when an operation would result in an
        /// invalid URI specification.
        ///
        /// ******************************************************************
        /// </summary>
        public class MalformedURIException : IOException
        {
            /// <summary>
            /// ***************************************************************
            /// Constructs a <c>MalformedURIException</c> with no specified
            /// detail message.
            /// ****************************************************************
            /// </summary>
            public MalformedURIException() : base()
            {
            }

            /// <summary>
            /// **************************************************************
            /// Constructs a <c>MalformedURIException</c> with the
            /// specified detail message.
            /// </summary>
            /// <param name="p_msg">
            /// the detail message.
            /// ****************************************************************
            /// </param>
            public MalformedURIException(string p_msg) : base(p_msg)
            {
            }
        }

        // PORT: byte (unsigned) because PATH_CHARACTERS is 0x80; Java stores it in a signed byte.
        private static readonly byte[] fgLookupTable = new byte[128];

        /**
        * Character Classes
        */
        
        
        //RFC 2732 added '[' and ']' as reserved characters
        /// <summary>reserved characters ;/?:@&=+$,[]</summary>
        private const int RESERVED_CHARACTERS = 0x01;

        /// <summary>
        /// URI punctuation mark characters: -_.!~*'() - these, combined with
        /// alphanumerics, constitute the "unreserved" characters
        /// </summary>
        private const int MARK_CHARACTERS = 0x02;

        /// <summary>scheme can be composed of alphanumerics and these characters: +-.</summary>
        private const int SCHEME_CHARACTERS = 0x04;

        /// <summary>
        /// userinfo can be composed of unreserved, escaped and these
        /// characters: ;:&=+$,
        /// </summary>
        private const int USERINFO_CHARACTERS = 0x08;

        /// <summary>ASCII letter characters</summary>
        private const int ASCII_ALPHA_CHARACTERS = 0x10;

        /// <summary>ASCII digit characters</summary>
        private const int ASCII_DIGIT_CHARACTERS = 0x20;

        /// <summary>ASCII hex characters</summary>
        private const int ASCII_HEX_CHARACTERS = 0x40;

        /// <summary>Path characters</summary>
        private const int PATH_CHARACTERS = 0x80;

        /// <summary>Mask for alpha-numeric characters</summary>
        private const int MASK_ALPHA_NUMERIC = ASCII_ALPHA_CHARACTERS | ASCII_DIGIT_CHARACTERS;

        /// <summary>Mask for unreserved characters</summary>
        private const int MASK_UNRESERVED_MASK = MASK_ALPHA_NUMERIC | MARK_CHARACTERS;

        /// <summary>Mask for URI allowable characters except for %</summary>
        private const int MASK_URI_CHARACTER = MASK_UNRESERVED_MASK | RESERVED_CHARACTERS;

        /// <summary>Mask for scheme characters</summary>
        private const int MASK_SCHEME_CHARACTER = MASK_ALPHA_NUMERIC | SCHEME_CHARACTERS;

        /// <summary>Mask for userinfo characters</summary>
        private const int MASK_USERINFO_CHARACTER = MASK_UNRESERVED_MASK | USERINFO_CHARACTERS;

        /// <summary>Mask for path characters</summary>
        private const int MASK_PATH_CHARACTER = MASK_UNRESERVED_MASK | PATH_CHARACTERS;

        static URI()
        {
            // Add ASCII Digits and ASCII Hex Numbers
            for (int i = '0'; i <= '9'; ++i) {
                fgLookupTable[i] |= ASCII_DIGIT_CHARACTERS | ASCII_HEX_CHARACTERS;
            }

            // Add ASCII Letters and ASCII Hex Numbers
            for (int i = 'A'; i <= 'F'; ++i) {
                fgLookupTable[i] |= ASCII_ALPHA_CHARACTERS | ASCII_HEX_CHARACTERS;
                fgLookupTable[i+0x00000020] |= ASCII_ALPHA_CHARACTERS | ASCII_HEX_CHARACTERS;
            }

            // Add ASCII Letters
            for (int i = 'G'; i <= 'Z'; ++i) {
                fgLookupTable[i] |= ASCII_ALPHA_CHARACTERS;
                fgLookupTable[i+0x00000020] |= ASCII_ALPHA_CHARACTERS;
            }

            // Add Reserved Characters
            fgLookupTable[';'] |= RESERVED_CHARACTERS;
            fgLookupTable['/'] |= RESERVED_CHARACTERS;
            fgLookupTable['?'] |= RESERVED_CHARACTERS;
            fgLookupTable[':'] |= RESERVED_CHARACTERS;
            fgLookupTable['@'] |= RESERVED_CHARACTERS;
            fgLookupTable['&'] |= RESERVED_CHARACTERS;
            fgLookupTable['='] |= RESERVED_CHARACTERS;
            fgLookupTable['+'] |= RESERVED_CHARACTERS;
            fgLookupTable['$'] |= RESERVED_CHARACTERS;
            fgLookupTable[','] |= RESERVED_CHARACTERS;
            fgLookupTable['['] |= RESERVED_CHARACTERS;
            fgLookupTable[']'] |= RESERVED_CHARACTERS;

            // Add Mark Characters
            fgLookupTable['-'] |= MARK_CHARACTERS;
            fgLookupTable['_'] |= MARK_CHARACTERS;
            fgLookupTable['.'] |= MARK_CHARACTERS;
            fgLookupTable['!'] |= MARK_CHARACTERS;
            fgLookupTable['~'] |= MARK_CHARACTERS;
            fgLookupTable['*'] |= MARK_CHARACTERS;
            fgLookupTable['\''] |= MARK_CHARACTERS;
            fgLookupTable['('] |= MARK_CHARACTERS;
            fgLookupTable[')'] |= MARK_CHARACTERS;

            // Add Scheme Characters
            fgLookupTable['+'] |= SCHEME_CHARACTERS;
            fgLookupTable['-'] |= SCHEME_CHARACTERS;
            fgLookupTable['.'] |= SCHEME_CHARACTERS;

            // Add Userinfo Characters
            fgLookupTable[';'] |= USERINFO_CHARACTERS;
            fgLookupTable[':'] |= USERINFO_CHARACTERS;
            fgLookupTable['&'] |= USERINFO_CHARACTERS;
            fgLookupTable['='] |= USERINFO_CHARACTERS;
            fgLookupTable['+'] |= USERINFO_CHARACTERS;
            fgLookupTable['$'] |= USERINFO_CHARACTERS;
            fgLookupTable[','] |= USERINFO_CHARACTERS;

            // Add Path Characters
            fgLookupTable[';'] |= PATH_CHARACTERS;
            fgLookupTable['/'] |= PATH_CHARACTERS;
            fgLookupTable[':'] |= PATH_CHARACTERS;
            fgLookupTable['@'] |= PATH_CHARACTERS;
            fgLookupTable['&'] |= PATH_CHARACTERS;
            fgLookupTable['='] |= PATH_CHARACTERS;
            fgLookupTable['+'] |= PATH_CHARACTERS;
            fgLookupTable['$'] |= PATH_CHARACTERS;
            fgLookupTable[','] |= PATH_CHARACTERS;
        }

        /// <summary>Stores the scheme (usually the protocol) for this URI.</summary>
        private string m_scheme = null;

        /// <summary>If specified, stores the userinfo for this URI; otherwise null</summary>
        private string m_userinfo = null;

        /// <summary>If specified, stores the host for this URI; otherwise null</summary>
        private string m_host = null;

        /// <summary>If specified, stores the port for this URI; otherwise -1</summary>
        private int m_port = -1;

        /// <summary>If specified, stores the port component as it appeared in the URI; otherwise null</summary>
        private string m_portStr = null;

        /// <summary>If specified, stores the registry based authority for this URI; otherwise -1</summary>
        private string m_regAuthority = null;

        /// <summary>If specified, stores the path for this URI; otherwise null</summary>
        private string m_path = null;

        /// <summary>
        /// If specified, stores the query string for this URI; otherwise
        /// null.
        /// </summary>
        private string m_queryString = null;

        /// <summary>If specified, stores the fragment for this URI; otherwise null</summary>
        private string m_fragment = null;

        /// <summary>Construct a new and uninitialized URI.</summary>
        public URI()
        {
        }

        /// <summary>
        /// Construct a new URI from another URI. All fields for this URI are
        /// set equal to the fields of the URI passed in.
        /// </summary>
        /// <param name="p_other">the URI to copy (cannot be null)</param>
        public URI(URI p_other)
        {
            Initialize(p_other);
        }

        /// <summary>
        /// Construct a new URI from a URI specification string. If the
        /// specification follows the "generic URI" syntax, (two slashes
        /// following the first colon), the specification will be parsed
        /// accordingly - setting the scheme, userinfo, host,port, path, query
        /// string and fragment fields as necessary. If the specification does
        /// not follow the "generic URI" syntax, the specification is parsed
        /// into a scheme and scheme-specific part (stored as the path) only.
        /// </summary>
        /// <param name="p_uriSpec">
        /// the URI specification string (cannot be null or
        ///                  empty)
        /// </param>
        /// <exception cref="MalformedURIException">
        /// if p_uriSpec violates any syntax
        ///                                   rules
        /// </exception>
        public URI(string p_uriSpec) : this((URI)null, p_uriSpec)
        {
        }

        /// <summary>
        /// Construct a new URI from a URI specification string. If the
        /// specification follows the "generic URI" syntax, (two slashes
        /// following the first colon), the specification will be parsed
        /// accordingly - setting the scheme, userinfo, host,port, path, query
        /// string and fragment fields as necessary. If the specification does
        /// not follow the "generic URI" syntax, the specification is parsed
        /// into a scheme and scheme-specific part (stored as the path) only.
        /// Construct a relative URI if boolean is assigned to "true"
        /// and p_uriSpec is not valid absolute URI, instead of throwing an exception.
        /// </summary>
        /// <param name="p_uriSpec">
        /// the URI specification string (cannot be null or
        ///                  empty)
        /// </param>
        /// <param name="allowNonAbsoluteURI">
        /// true to permit non-absolute URIs,
        ///                            false otherwise.
        /// </param>
        /// <exception cref="MalformedURIException">
        /// if p_uriSpec violates any syntax
        ///                                   rules
        /// </exception>
        public URI(string p_uriSpec, bool allowNonAbsoluteURI) : this((URI)null, p_uriSpec, allowNonAbsoluteURI)
        {
        }

        /// <summary>
        /// Construct a new URI from a base URI and a URI specification string.
        /// The URI specification string may be a relative URI.
        /// </summary>
        /// <param name="p_base">
        /// the base URI (cannot be null if p_uriSpec is null or
        ///               empty)
        /// </param>
        /// <param name="p_uriSpec">
        /// the URI specification string (cannot be null or
        ///                  empty if p_base is null)
        /// </param>
        /// <exception cref="MalformedURIException">
        /// if p_uriSpec violates any syntax
        ///                                  rules
        /// </exception>
        public URI(URI p_base, string p_uriSpec)
        {
            Initialize(p_base, p_uriSpec);
        }

        /// <summary>
        /// Construct a new URI from a base URI and a URI specification string.
        /// The URI specification string may be a relative URI.
        /// Construct a relative URI if boolean is assigned to "true"
        /// and p_uriSpec is not valid absolute URI and p_base is null
        /// instead of throwing an exception.
        /// </summary>
        /// <param name="p_base">
        /// the base URI (cannot be null if p_uriSpec is null or
        ///               empty)
        /// </param>
        /// <param name="p_uriSpec">
        /// the URI specification string (cannot be null or
        ///                  empty if p_base is null)
        /// </param>
        /// <param name="allowNonAbsoluteURI">
        /// true to permit non-absolute URIs,
        ///                            false otherwise.
        /// </param>
        /// <exception cref="MalformedURIException">
        /// if p_uriSpec violates any syntax
        ///                                  rules
        /// </exception>
        public URI(URI p_base, string p_uriSpec, bool allowNonAbsoluteURI)
        {
            Initialize(p_base, p_uriSpec, allowNonAbsoluteURI);
        }

        /// <summary>
        /// Construct a new URI that does not follow the generic URI syntax.
        /// Only the scheme and scheme-specific part (stored as the path) are
        /// initialized.
        /// </summary>
        /// <param name="p_scheme">the URI scheme (cannot be null or empty)</param>
        /// <param name="p_schemeSpecificPart">
        /// the scheme-specific part (cannot be
        ///                             null or empty)
        /// </param>
        /// <exception cref="MalformedURIException">
        /// if p_scheme violates any
        ///                                  syntax rules
        /// </exception>
        public URI(string p_scheme, string p_schemeSpecificPart)
        {
            if (p_scheme == null || p_scheme.JavaTrim().Length == 0) {
              throw new MalformedURIException(
                    "Cannot construct URI with null/empty scheme!");
            }
            if (p_schemeSpecificPart == null ||
                p_schemeSpecificPart.JavaTrim().Length == 0) {
              throw new MalformedURIException(
                  "Cannot construct URI with null/empty scheme-specific part!");
            }
            Scheme = p_scheme;
            Path = p_schemeSpecificPart;
        }

        /// <summary>
        /// Construct a new URI that follows the generic URI syntax from its
        /// component parts. Each component is validated for syntax and some
        /// basic semantic checks are performed as well.  See the individual
        /// setter methods for specifics.
        /// </summary>
        /// <param name="p_scheme">the URI scheme (cannot be null or empty)</param>
        /// <param name="p_host">the hostname, IPv4 address or IPv6 reference for the URI</param>
        /// <param name="p_path">
        /// the URI path - if the path contains '?' or '#',
        ///               then the query string and/or fragment will be
        ///               set from the path; however, if the query and
        ///               fragment are specified both in the path and as
        ///               separate parameters, an exception is thrown
        /// </param>
        /// <param name="p_queryString">
        /// the URI query string (cannot be specified
        ///                      if path is null)
        /// </param>
        /// <param name="p_fragment">
        /// the URI fragment (cannot be specified if path
        ///                   is null)
        /// </param>
        /// <exception cref="MalformedURIException">
        /// if any of the parameters violates
        ///                                  syntax rules or semantic rules
        /// </exception>
        public URI(string p_scheme, string p_host, string p_path, string p_queryString, string p_fragment) : this(p_scheme, null, p_host, -1, p_path, p_queryString, p_fragment)
        {
        }

        /// <summary>
        /// Construct a new URI that follows the generic URI syntax from its
        /// component parts. Each component is validated for syntax and some
        /// basic semantic checks are performed as well.  See the individual
        /// setter methods for specifics.
        /// </summary>
        /// <param name="p_scheme">the URI scheme (cannot be null or empty)</param>
        /// <param name="p_userinfo">
        /// the URI userinfo (cannot be specified if host
        ///                   is null)
        /// </param>
        /// <param name="p_host">the hostname, IPv4 address or IPv6 reference for the URI</param>
        /// <param name="p_port">
        /// the URI port (may be -1 for "unspecified"; cannot
        ///               be specified if host is null)
        /// </param>
        /// <param name="p_path">
        /// the URI path - if the path contains '?' or '#',
        ///               then the query string and/or fragment will be
        ///               set from the path; however, if the query and
        ///               fragment are specified both in the path and as
        ///               separate parameters, an exception is thrown
        /// </param>
        /// <param name="p_queryString">
        /// the URI query string (cannot be specified
        ///                      if path is null)
        /// </param>
        /// <param name="p_fragment">
        /// the URI fragment (cannot be specified if path
        ///                   is null)
        /// </param>
        /// <exception cref="MalformedURIException">
        /// if any of the parameters violates
        ///                                  syntax rules or semantic rules
        /// </exception>
        public URI(string p_scheme, string p_userinfo, string p_host, int p_port, string p_path, string p_queryString, string p_fragment)
        {
            if (p_scheme == null || p_scheme.JavaTrim().Length == 0) {
              throw new MalformedURIException("Scheme is required!");
            }

            if (p_host == null) {
              if (p_userinfo != null) {
                throw new MalformedURIException(
                     "Userinfo may not be specified if host is not specified!");
              }
              if (p_port != -1) {
                throw new MalformedURIException(
                     "Port may not be specified if host is not specified!");
              }
            }

            if (p_path != null) {
              if (p_path.IndexOf('?') != -1 && p_queryString != null) {
                throw new MalformedURIException(
                  "Query string cannot be specified in path and query string!");
              }

              if (p_path.IndexOf('#') != -1 && p_fragment != null) {
                throw new MalformedURIException(
                  "Fragment cannot be specified in both the path and fragment!");
              }
            }

            Scheme = p_scheme;
            Host = p_host;
            Port = p_port;
            Userinfo = p_userinfo;
            Path = p_path;
            QueryString = p_queryString;
            Fragment = p_fragment;
        }

        /// <summary>Initialize all fields of this URI from another URI.</summary>
        /// <param name="p_other">the URI to copy (cannot be null)</param>
        private void Initialize(URI p_other)
        {
            m_scheme = p_other.Scheme;
            m_userinfo = p_other.Userinfo;
            m_host = p_other.Host;
            m_port = p_other.Port;
            m_portStr = p_other.m_portStr;
            m_regAuthority = p_other.RegBasedAuthority;
            m_path = p_other.Path;
            m_queryString = p_other.QueryString;
            m_fragment = p_other.Fragment;
        }

        /// <summary>
        /// Initializes this URI from a base URI and a URI specification string.
        /// See RFC 2396 Section 4 and Appendix B for specifications on parsing
        /// the URI and Section 5 for specifications on resolving relative URIs
        /// and relative paths.
        /// </summary>
        /// <param name="p_base">
        /// the base URI (may be null if p_uriSpec is an absolute
        ///               URI)
        /// </param>
        /// <param name="p_uriSpec">
        /// the URI spec string which may be an absolute or
        ///                  relative URI (can only be null/empty if p_base
        ///                  is not null)
        /// </param>
        /// <param name="allowNonAbsoluteURI">
        /// true to permit non-absolute URIs,
        ///                         in case of relative URI, false otherwise.
        /// </param>
        /// <exception cref="MalformedURIException">
        /// if p_base is null and p_uriSpec
        ///                                  is not an absolute URI or if
        ///                                  p_uriSpec violates syntax rules
        /// </exception>
        private void Initialize(URI p_base, string p_uriSpec, bool allowNonAbsoluteURI)
        {

            string uriSpec = p_uriSpec;
            int uriSpecLen = (uriSpec != null) ? uriSpec.Length : 0;

            if (p_base == null && uriSpecLen == 0) {
                if (allowNonAbsoluteURI) {
                    m_path = "";
                    return;
                }
                throw new MalformedURIException("Cannot initialize URI with empty parameters.");
            }

            // just make a copy of the base if spec is empty
            if (uriSpecLen == 0) {
                Initialize(p_base);
                return;
            }

            int index = 0;

            // Check for scheme, which must be before '/', '?' or '#'.
            int colonIdx = uriSpec.IndexOf(':');
            if (colonIdx != -1) {
                int searchFrom = colonIdx - 1;
                // search backwards starting from character before ':'.
                int slashIdx = uriSpec.JavaLastIndexOf('/', searchFrom);
                int queryIdx = uriSpec.JavaLastIndexOf('?', searchFrom);
                int fragmentIdx = uriSpec.JavaLastIndexOf('#', searchFrom);

                if (colonIdx == 0 || slashIdx != -1 ||
                    queryIdx != -1 || fragmentIdx != -1) {
                    // A standalone base is a valid URI according to spec
                    if (colonIdx == 0 || (p_base == null && fragmentIdx != 0 && !allowNonAbsoluteURI)) {
                        throw new MalformedURIException("No scheme found in URI.");
                    }
                }
                else {
                    InitializeScheme(uriSpec);
                    index = m_scheme.Length+1;

                    // Neither 'scheme:' or 'scheme:#fragment' are valid URIs.
                    if (colonIdx == uriSpecLen - 1 || uriSpec[colonIdx+1] == '#') {
                        throw new MalformedURIException("Scheme specific part cannot be empty.");
                    }
                }
            }
            else if (p_base == null && uriSpec.IndexOf('#') != 0 && !allowNonAbsoluteURI) {
                throw new MalformedURIException("No scheme found in URI.");
            }

            // Two slashes means we may have authority, but definitely means we're either
            // matching net_path or abs_path. These two productions are ambiguous in that
            // every net_path (except those containing an IPv6Reference) is an abs_path.
            // RFC 2396 resolves this ambiguity by applying a greedy left most matching rule.
            // Try matching net_path first, and if that fails we don't have authority so
            // then attempt to match abs_path.
            //
            // net_path = "//" authority [ abs_path ]
            // abs_path = "/"  path_segments
            if (((index+1) < uriSpecLen) &&
                (uriSpec[index] == '/' && uriSpec[index+1] == '/')) {
                index += 2;
                int startPos = index;

                // Authority will be everything up to path, query or fragment
                char testChar = '\0';
                while (index < uriSpecLen) {
                    testChar = uriSpec[index];
                    if (testChar == '/' || testChar == '?' || testChar == '#') {
                        break;
                    }
                    index++;
                }

                // Attempt to parse authority. If the section is an empty string
                // this is a valid server based authority, so set the host to this
                // value.
                if (index > startPos) {
                    // If we didn't find authority we need to back up. Attempt to
                    // match against abs_path next.
                    if (!InitializeAuthority(uriSpec.Substring(startPos, index - startPos))) {
                        index = startPos - 2;
                    }
                }
                else {
                    m_host = "";
                }
            }

            InitializePath(uriSpec, index);

            // Resolve relative URI to base URI - see RFC 2396 Section 5.2
            // In some cases, it might make more sense to throw an exception
            // (when scheme is specified is the string spec and the base URI
            // is also specified, for example), but we're just following the
            // RFC specifications
            if (p_base != null) {
                Absolutize(p_base);
            }
        }

        /// <summary>
        /// Initializes this URI from a base URI and a URI specification string.
        /// See RFC 2396 Section 4 and Appendix B for specifications on parsing
        /// the URI and Section 5 for specifications on resolving relative URIs
        /// and relative paths.
        /// </summary>
        /// <param name="p_base">
        /// the base URI (may be null if p_uriSpec is an absolute
        ///               URI)
        /// </param>
        /// <param name="p_uriSpec">
        /// the URI spec string which may be an absolute or
        ///                  relative URI (can only be null/empty if p_base
        ///                  is not null)
        /// </param>
        /// <exception cref="MalformedURIException">
        /// if p_base is null and p_uriSpec
        ///                                  is not an absolute URI or if
        ///                                  p_uriSpec violates syntax rules
        /// </exception>
        private void Initialize(URI p_base, string p_uriSpec)
        {

            string uriSpec = p_uriSpec;
            int uriSpecLen = (uriSpec != null) ? uriSpec.Length : 0;

            if (p_base == null && uriSpecLen == 0) {
              throw new MalformedURIException(
                          "Cannot initialize URI with empty parameters.");
            }

            // just make a copy of the base if spec is empty
            if (uriSpecLen == 0) {
              Initialize(p_base);
              return;
            }

            int index = 0;

            // Check for scheme, which must be before '/', '?' or '#'.
            int colonIdx = uriSpec.IndexOf(':');
            if (colonIdx != -1) {
                int searchFrom = colonIdx - 1;
                // search backwards starting from character before ':'.
                int slashIdx = uriSpec.JavaLastIndexOf('/', searchFrom);
                int queryIdx = uriSpec.JavaLastIndexOf('?', searchFrom);
                int fragmentIdx = uriSpec.JavaLastIndexOf('#', searchFrom);

                if (colonIdx == 0 || slashIdx != -1 ||
                    queryIdx != -1 || fragmentIdx != -1) {
                    // A standalone base is a valid URI according to spec
                    if (colonIdx == 0 || (p_base == null && fragmentIdx != 0)) {
                        throw new MalformedURIException("No scheme found in URI.");
                    }
                }
                else {
                    InitializeScheme(uriSpec);
                    index = m_scheme.Length+1;

                    // Neither 'scheme:' or 'scheme:#fragment' are valid URIs.
                    if (colonIdx == uriSpecLen - 1 || uriSpec[colonIdx+1] == '#') {
                        throw new MalformedURIException("Scheme specific part cannot be empty.");
                    }
                }
            }
            else if (p_base == null && uriSpec.IndexOf('#') != 0) {
                throw new MalformedURIException("No scheme found in URI.");
            }

            // Two slashes means we may have authority, but definitely means we're either
            // matching net_path or abs_path. These two productions are ambiguous in that
            // every net_path (except those containing an IPv6Reference) is an abs_path.
            // RFC 2396 resolves this ambiguity by applying a greedy left most matching rule.
            // Try matching net_path first, and if that fails we don't have authority so
            // then attempt to match abs_path.
            //
            // net_path = "//" authority [ abs_path ]
            // abs_path = "/"  path_segments
            if (((index+1) < uriSpecLen) &&
                (uriSpec[index] == '/' && uriSpec[index+1] == '/')) {
              index += 2;
              int startPos = index;

              // Authority will be everything up to path, query or fragment
              char testChar = '\0';
              while (index < uriSpecLen) {
                testChar = uriSpec[index];
                if (testChar == '/' || testChar == '?' || testChar == '#') {
                  break;
                }
                index++;
              }

              // Attempt to parse authority. If the section is an empty string
              // this is a valid server based authority, so set the host to this
              // value.
              if (index > startPos) {
                // If we didn't find authority we need to back up. Attempt to
                // match against abs_path next.
                if (!InitializeAuthority(uriSpec.Substring(startPos, index - startPos))) {
                  index = startPos - 2;
                }
              }
              else {
                m_host = "";
              }
            }

            InitializePath(uriSpec, index);

            // Resolve relative URI to base URI - see RFC 2396 Section 5.2
            // In some cases, it might make more sense to throw an exception
            // (when scheme is specified is the string spec and the base URI
            // is also specified, for example), but we're just following the
            // RFC specifications
            if (p_base != null) {
                Absolutize(p_base);
            }
        }

        /// <summary>Absolutize URI with given base URI.</summary>
        /// <param name="p_base">base URI for absolutization</param>
        public virtual void Absolutize(URI p_base)
        {

            // check to see if this is the current doc - RFC 2396 5.2 #2
            // note that this is slightly different from the RFC spec in that
            // we don't include the check for query string being null
            // - this handles cases where the urispec is just a query
            // string or a fragment (e.g. "?y" or "#s") -
            // see <http://www.ics.uci.edu/~fielding/url/test1.html> which
            // identified this as a bug in the RFC
            if (m_path.Length == 0 && m_scheme == null &&
                m_host == null && m_regAuthority == null) {
                m_scheme = p_base.Scheme;
                m_userinfo = p_base.Userinfo;
                m_host = p_base.Host;
                m_port = p_base.Port;
                m_portStr = p_base.m_portStr;
                m_regAuthority = p_base.RegBasedAuthority;
                m_path = p_base.Path;

                if (m_queryString == null) {
                    m_queryString = p_base.QueryString;

                    if (m_fragment == null) {
                        m_fragment = p_base.Fragment;
                    }
                }
                return;
            }

            // check for scheme - RFC 2396 5.2 #3
            // if we found a scheme, it means absolute URI, so we're done
            if (m_scheme == null) {
                m_scheme = p_base.Scheme;
            }
            else {
                return;
            }

            // check for authority - RFC 2396 5.2 #4
            // if we found a host, then we've got a network path, so we're done
            if (m_host == null && m_regAuthority == null) {
                m_userinfo = p_base.Userinfo;
                m_host = p_base.Host;
                m_port = p_base.Port;
                m_portStr = p_base.m_portStr;
                m_regAuthority = p_base.RegBasedAuthority;
            }
            else {
                return;
            }

            // check for absolute path - RFC 2396 5.2 #5
            if (m_path.Length > 0 &&
                    m_path.StartsWith("/", StringComparison.Ordinal)) {
                return;
            }

            // if we get to this point, we need to resolve relative path
            // RFC 2396 5.2 #6
            string path = "";
            string basePath = p_base.Path;

            // 6a - get all but the last segment of the base URI path
            if (basePath != null && basePath.Length > 0) {
                int lastSlash = basePath.LastIndexOf('/');
                if (lastSlash != -1) {
                    path = basePath.Substring(0, lastSlash+1);
                }
            }
            else if (m_path.Length > 0) {
                path = "/";
            }

            // 6b - append the relative URI path
            path = string.Concat(path, m_path);

            // 6c - remove all "./" where "." is a complete path segment
            int index = -1;
            while ((index = path.IndexOf("/./", StringComparison.Ordinal)) != -1) {
                path = string.Concat(path.Substring(0, index+1), path.Substring(index+3));
            }

            // 6d - remove "." if path ends with "." as a complete path segment
            if (path.EndsWith("/.", StringComparison.Ordinal)) {
                path = path.Substring(0, path.Length-1);
            }

            // 6e - remove all "<segment>/../" where "<segment>" is a complete
            // path segment not equal to ".."
            index = 1;
            int segIndex = -1;
            string tempString = null;

            while ((index = path.JavaIndexOf("/../", index)) > 0) {
                tempString = path.Substring(0, path.IndexOf("/../", StringComparison.Ordinal));
                segIndex = tempString.LastIndexOf('/');
                if (segIndex != -1) {
                    if (!tempString.Substring(segIndex).Equals("..", StringComparison.Ordinal)) {
                        path = string.Concat(path.Substring(0, segIndex+1), path.Substring(index+4));
                        index = segIndex;
                    }
                    else {
                        index += 4;
                    }
                }
                else {
                    index += 4;
                }
            }

            // 6f - remove ending "<segment>/.." where "<segment>" is a
            // complete path segment
            if (path.EndsWith("/..", StringComparison.Ordinal)) {
                tempString = path.Substring(0, path.Length-3);
                segIndex = tempString.LastIndexOf('/');
                if (segIndex != -1) {
                    path = path.Substring(0, segIndex+1);
                }
            }
            m_path = path;
        }

        /// <summary>Initialize the scheme for this URI from a URI string spec.</summary>
        /// <param name="p_uriSpec">the URI specification (cannot be null)</param>
        /// <exception cref="MalformedURIException">
        /// if URI does not have a conformant
        ///                                  scheme
        /// </exception>
        private void InitializeScheme(string p_uriSpec)
        {
            int uriSpecLen = p_uriSpec.Length;
            int index = 0;
            string scheme = null;
            char testChar = '\0';

            while (index < uriSpecLen) {
              testChar = p_uriSpec[index];
              if (testChar == ':' || testChar == '/' ||
                  testChar == '?' || testChar == '#') {
                break;
              }
              index++;
            }
            scheme = p_uriSpec.Substring(0, index);

            if (scheme.Length == 0) {
              throw new MalformedURIException("No scheme found in URI.");
            }
            else {
              Scheme = scheme;
            }
        }

        /// <summary>
        /// Initialize the authority (either server or registry based)
        /// for this URI from a URI string spec.
        /// </summary>
        /// <param name="p_uriSpec">the URI specification (cannot be null)</param>
        /// <returns>
        /// true if the given string matched server or registry
        /// based authority
        /// </returns>
        private bool InitializeAuthority(string p_uriSpec)
        {

            int index = 0;
            int start = 0;
            int end = p_uriSpec.Length;

            char testChar = '\0';
            string userinfo = null;

            // userinfo is everything up to @
            if (p_uriSpec.JavaIndexOf('@', start) != -1) {
              while (index < end) {
                testChar = p_uriSpec[index];
                if (testChar == '@') {
                  break;
                }
                index++;
              }
              userinfo = p_uriSpec.Substring(start, index - start);
              index++;
            }

            // host is everything up to last ':', or up to
            // and including ']' if followed by ':'.
            string host = null;
            start = index;
            bool hasPort = false;
            if (index < end) {
              if (p_uriSpec[start] == '[') {
                int bracketIndex = p_uriSpec.JavaIndexOf(']', start);
                index = (bracketIndex != -1) ? bracketIndex : end;
                if (index+1 < end && p_uriSpec[index+1] == ':') {
                  ++index;
                  hasPort = true;
                }
                else {
                  index = end;
                }
              }
              else {
                int colonIndex = p_uriSpec.JavaLastIndexOf(':', end);
                index = (colonIndex > start) ? colonIndex : end;
                hasPort = (index != end);
              }
            }
            host = p_uriSpec.Substring(start, index - start);
            string port = null;
            if (host.Length > 0) {
              // port
              if (hasPort) {
                index++;
                start = index;
                while (index < end) {
                  index++;
                }
                port = p_uriSpec.Substring(start, index - start);
              }
            }

            if (IsValidServerBasedAuthority(host, port, userinfo)) {
              m_host = host;
              m_portStr = port;
              m_port = ParsePort(port);
              m_userinfo = userinfo;
              return true;
            }
            // If the host is a well-formed address, then this authority was
            // intended to be server based. An invalid port is an error rather
            // than a reason to fall back to a registry based authority.
            else if (hasPort && port != null && !IsValidPort(port) &&
                     IsWellFormedAddress(host)) {
              throw new MalformedURIException("Port is not well formed.");
            }
            // Note: Registry based authority is being removed from a
            // new spec for URI which would obsolete RFC 2396. If the
            // spec is added to XML errata, processing of reg_name
            // needs to be removed. - mrglavas.
            else if (IsValidRegistryBasedAuthority(p_uriSpec)) {
              m_regAuthority = p_uriSpec;
              return true;
            }
            return false;
        }

        /// <summary>
        /// Determines whether the components host, port, and user info
        /// are valid as a server authority.
        /// </summary>
        /// <param name="host">the host component of authority</param>
        /// <param name="port">the port component of authority</param>
        /// <param name="userinfo">the user info component of authority</param>
        /// <returns>
        /// true if the given host, port, and userinfo compose
        /// a valid server authority
        /// </returns>
        private bool IsValidServerBasedAuthority(string host, string port, string userinfo)
        {

            // Check if the host is well formed.
            if (!IsWellFormedAddress(host)) {
              return false;
            }

            // Check that port is well formed if it exists.
            if (port != null && !IsValidPort(port)) {
              return false;
            }

            // Check that userinfo is well formed if it exists.
            if (userinfo != null) {
              // Userinfo can contain alphanumerics, mark characters, escaped
              // and ';',':','&','=','+','$',','
              int index = 0;
              int end = userinfo.Length;
              char testChar = '\0';
              while (index < end) {
                testChar = userinfo[index];
                if (testChar == '%') {
                  if (index+2 >= end ||
                    !IsHex(userinfo[index+1]) ||
                    !IsHex(userinfo[index+2])) {
                    return false;
                  }
                  index += 2;
                }
                else if (!IsUserinfoCharacter(testChar)) {
                  return false;
                }
                ++index;
              }
            }
            return true;
        }

        /// <summary>
        /// Determines whether the given string is a syntactically valid port.
        /// A port consists of zero or more ASCII digits.
        /// </summary>
        /// <param name="port">the port component of authority</param>
        /// <returns>true if the given string is a valid port</returns>
        private static bool IsValidPort(string port)
        {
            int length = port.Length;
            for (int i = 0; i < length; ++i) {
              char testChar = port[i];
              if (testChar < '0' || testChar > '9') {
                return false;
              }
            }
            return true;
        }

        /// <summary>
        /// Parses the given port string into an integer. Returns -1 if the
        /// port is absent, empty, or cannot be represented as an integer.
        /// </summary>
        /// <param name="port">the port component of authority</param>
        /// <returns>the port as an integer, or -1</returns>
        private static int ParsePort(string port)
        {
            if (port == null || port.Length == 0) {
              return -1;
            }
            try {
              return JavaInteger.ParseInt(port);
            }
            catch (FormatException) {
              return -1;
            }
        }

        /// <summary>Determines whether the given string is a registry based authority.</summary>
        /// <param name="authority">the authority component of a URI</param>
        /// <returns>true if the given string is a registry based authority</returns>
        private bool IsValidRegistryBasedAuthority(string authority)
        {
            int index = 0;
            int end = authority.Length;
            char testChar;

            while (index < end) {
              testChar = authority[index];

              // check for valid escape sequence
              if (testChar == '%') {
                if (index+2 >= end ||
                    !IsHex(authority[index+1]) ||
                    !IsHex(authority[index+2])) {
                    return false;
                }
                index += 2;
              }
              // can check against path characters because the set
              // is the same except for '/' which we've already excluded.
              else if (!IsPathCharacter(testChar)) {
                return false;
              }
              ++index;
            }
            return true;
        }

        /// <summary>Initialize the path for this URI from a URI string spec.</summary>
        /// <param name="p_uriSpec">the URI specification (cannot be null)</param>
        /// <param name="p_nStartIndex">the index to begin scanning from</param>
        /// <exception cref="MalformedURIException">if p_uriSpec violates syntax rules</exception>
        private void InitializePath(string p_uriSpec, int p_nStartIndex)
        {
            if (p_uriSpec == null) {
              throw new MalformedURIException(
                        "Cannot initialize path from null string!");
            }

            int index = p_nStartIndex;
            int start = p_nStartIndex;
            int end = p_uriSpec.Length;
            char testChar = '\0';

            // path - everything up to query string or fragment
            if (start < end) {
                // RFC 2732 only allows '[' and ']' to appear in the opaque part.
                if (Scheme == null || p_uriSpec[start] == '/') {

                    // Scan path.
                    // abs_path = "/"  path_segments
                    // rel_path = rel_segment [ abs_path ]
                    while (index < end) {
                        testChar = p_uriSpec[index];

                        // check for valid escape sequence
                        if (testChar == '%') {
                            if (index+2 >= end ||
                            !IsHex(p_uriSpec[index+1]) ||
                            !IsHex(p_uriSpec[index+2])) {
                                throw new MalformedURIException(
                                    "Path contains invalid escape sequence!");
                            }
                            index += 2;
                        }
                        // Path segments cannot contain '[' or ']' since pchar
                        // production was not changed by RFC 2732.
                        else if (!IsPathCharacter(testChar)) {
                            if (testChar == '?' || testChar == '#') {
                                break;
                            }
                            throw new MalformedURIException(
                                "Path contains invalid character: " + testChar);
                        }
                        ++index;
                    }
                }
                else {

                    // Scan opaque part.
                    // opaque_part = uric_no_slash *uric
                    while (index < end) {
                        testChar = p_uriSpec[index];

                        if (testChar == '?' || testChar == '#') {
                            break;
                        }

                        // check for valid escape sequence
                        if (testChar == '%') {
                            if (index+2 >= end ||
                            !IsHex(p_uriSpec[index+1]) ||
                            !IsHex(p_uriSpec[index+2])) {
                                throw new MalformedURIException(
                                    "Opaque part contains invalid escape sequence!");
                            }
                            index += 2;
                        }
                        // If the scheme specific part is opaque, it can contain '['
                        // and ']'. uric_no_slash wasn't modified by RFC 2732, which
                        // I've interpreted as an error in the spec, since the
                        // production should be equivalent to (uric - '/'), and uric
                        // contains '[' and ']'. - mrglavas
                        else if (!IsURICharacter(testChar)) {
                            throw new MalformedURIException(
                                "Opaque part contains invalid character: " + testChar);
                        }
                        ++index;
                    }
                }
            }
            m_path = p_uriSpec.Substring(start, index - start);

            // query - starts with ? and up to fragment or end
            if (testChar == '?') {
              index++;
              start = index;
              while (index < end) {
                testChar = p_uriSpec[index];
                if (testChar == '#') {
                  break;
                }
                if (testChar == '%') {
                   if (index+2 >= end ||
                      !IsHex(p_uriSpec[index+1]) ||
                      !IsHex(p_uriSpec[index+2])) {
                    throw new MalformedURIException(
                            "Query string contains invalid escape sequence!");
                   }
                   index += 2;
                }
                else if (!IsURICharacter(testChar)) {
                  throw new MalformedURIException(
                        "Query string contains invalid character: " + testChar);
                }
                index++;
              }
              m_queryString = p_uriSpec.Substring(start, index - start);
            }

            // fragment - starts with #
            if (testChar == '#') {
              index++;
              start = index;
              while (index < end) {
                testChar = p_uriSpec[index];

                if (testChar == '%') {
                   if (index+2 >= end ||
                      !IsHex(p_uriSpec[index+1]) ||
                      !IsHex(p_uriSpec[index+2])) {
                    throw new MalformedURIException(
                            "Fragment contains invalid escape sequence!");
                   }
                   index += 2;
                }
                else if (!IsURICharacter(testChar)) {
                  throw new MalformedURIException(
                        "Fragment contains invalid character: "+testChar);
                }
                index++;
              }
              m_fragment = p_uriSpec.Substring(start, index - start);
            }
        }

        /// <summary>Returns the port component as a string, or null if no port is present.</summary>
        private string GetPortString()
        {
            if (m_portStr != null) {
              return m_portStr;
            }
            if (m_port != -1) {
              return JavaInteger.ToString(m_port);
            }
            return null;
        }

        /// <summary>Appends the port component, including the preceding colon, if present.</summary>
        private void AppendPort(StringBuilder buffer)
        {
            string port = GetPortString();
            if (port != null) {
              buffer.Append(':');
              buffer.Append(port);
            }
        }

        /// <summary>Get the scheme for this URI.</summary>
        /// <returns>the scheme for this URI</returns>
        public virtual string Scheme
        {
            get
            {
                return m_scheme;
            }
            // <summary>
            // Set the scheme for this URI. The scheme is converted to lowercase
            // before it is set.
            // </summary>
            // <param name="p_scheme">the scheme for this URI (cannot be null)</param>
            // <exception cref="MalformedURIException">
            // if p_scheme is not a conformant
            //                                  scheme name
            // </exception>
            set
            {
                if (value == null) {
                  throw new MalformedURIException(
                            "Cannot set scheme from null string!");
                }
                if (!IsConformantSchemeName(value)) {
                  throw new MalformedURIException("The scheme is not conformant.");
                }

                m_scheme = value.ToLowerInvariant();
            }
        }

        /// <summary>
        /// Get the scheme-specific part for this URI (everything following the
        /// scheme and the first colon). See RFC 2396 Section 5.2 for spec.
        /// </summary>
        /// <returns>the scheme-specific part for this URI</returns>
        public virtual string SchemeSpecificPart
        {
            get
            {
                StringBuilder schemespec = new StringBuilder();

                if (m_host != null || m_regAuthority != null) {
                  schemespec.Append("//");

                  // Server based authority.
                  if (m_host != null) {

                    if (m_userinfo != null) {
                      schemespec.Append(m_userinfo);
                      schemespec.Append('@');
                    }

                    schemespec.Append(m_host);

                    AppendPort(schemespec);
                  }
                  // Registry based authority.
                  else {
                    schemespec.Append(m_regAuthority);
                  }
                }

                if (m_path != null) {
                  schemespec.Append((m_path));
                }

                if (m_queryString != null) {
                  schemespec.Append('?');
                  schemespec.Append(m_queryString);
                }

                if (m_fragment != null) {
                  schemespec.Append('#');
                  schemespec.Append(m_fragment);
                }

                return schemespec.ToString();
            }
        }

        /// <summary>Get the userinfo for this URI.</summary>
        /// <returns>the userinfo for this URI (null if not specified).</returns>
        public virtual string Userinfo
        {
            get
            {
                return m_userinfo;
            }
            // <summary>
            // Set the userinfo for this URI. If a non-null value is passed in and
            // the host value is null, then an exception is thrown.
            // </summary>
            // <param name="p_userinfo">the userinfo for this URI</param>
            // <exception cref="MalformedURIException">
            // if p_userinfo contains invalid
            //                                  characters
            // </exception>
            set
            {
                if (value == null) {
                  m_userinfo = null;
                  return;
                }
                else {
                  if (m_host == null) {
                    throw new MalformedURIException(
                                 "Userinfo cannot be set when host is null!");
                  }

                  // userinfo can contain alphanumerics, mark characters, escaped
                  // and ';',':','&','=','+','$',','
                  int index = 0;
                  int end = value.Length;
                  char testChar = '\0';
                  while (index < end) {
                    testChar = value[index];
                    if (testChar == '%') {
                      if (index+2 >= end ||
                          !IsHex(value[index+1]) ||
                          !IsHex(value[index+2])) {
                        throw new MalformedURIException(
                              "Userinfo contains invalid escape sequence!");
                      }
                    }
                    else if (!IsUserinfoCharacter(testChar)) {
                      throw new MalformedURIException(
                              "Userinfo contains invalid character:"+testChar);
                    }
                    index++;
                  }
                }
                m_userinfo = value;
            }
        }

        /// <summary>Get the host for this URI.</summary>
        /// <returns>the host for this URI (null if not specified).</returns>
        public virtual string Host
        {
            get
            {
                return m_host;
            }
            // <summary>
            // Set the host for this URI. If null is passed in, the userinfo
            // field is also set to null and the port is set to -1.
            //
            // Note: This method overwrites registry based authority if it
            // previously existed in this URI.
            // </summary>
            // <param name="p_host">the host for this URI</param>
            // <exception cref="MalformedURIException">
            // if p_host is not a valid IP
            //                                  address or DNS hostname.
            // </exception>
            set
            {
                if (value == null || value.Length == 0) {
                  if (value != null) {
                    m_regAuthority = null;
                  }
                  m_host = value;
                  m_userinfo = null;
                  m_port = -1;
                  m_portStr = null;
                  return;
                }
                else if (!IsWellFormedAddress(value)) {
                  throw new MalformedURIException("Host is not a well formed address!");
                }
                m_host = value;
                m_regAuthority = null;
            }
        }

        /// <summary>Get the port for this URI.</summary>
        /// <returns>the port for this URI (-1 if not specified).</returns>
        public virtual int Port
        {
            get
            {
                return m_port;
            }
            // <summary>
            // Set the port for this URI. -1 is used to indicate that the port is
            // not specified. Otherwise the port must be a non-negative integer.
            // If a valid port number is passed in and the host field is null,
            // an exception is thrown.
            // </summary>
            // <param name="p_port">the port number for this URI</param>
            // <exception cref="MalformedURIException">
            // if p_port is not -1 and not a
            //                                  valid port number
            // </exception>
            set
            {
                if (value >= 0) {
                  if (m_host == null) {
                    throw new MalformedURIException(
                                  "Port cannot be set when host is null!");
                  }
                }
                else if (value != -1) {
                  throw new MalformedURIException("Invalid port number!");
                }
                m_port = value;
                m_portStr = (value == -1) ? null : JavaInteger.ToString(value);
            }
        }

        /// <summary>Get the registry based authority for this URI.</summary>
        /// <returns>the registry based authority (null if not specified).</returns>
        public virtual string RegBasedAuthority
        {
            get
            {
                return m_regAuthority;
            }
            // <summary>
            // Sets the registry based authority for this URI.
            //
            // Note: This method overwrites server based authority
            // if it previously existed in this URI.
            // </summary>
            // <param name="authority">the registry based authority for this URI</param>
            // <exception cref="MalformedURIException">
            // it authority is not a
            // well formed registry based authority
            // </exception>
            set
            {

                if (value == null) {
                  m_regAuthority = null;
                  return;
                }
                // reg_name = 1*( unreserved | escaped | "$" | "," |
                //            ";" | ":" | "@" | "&" | "=" | "+" )
                else if (value.Length < 1 ||
                  !IsValidRegistryBasedAuthority(value) ||
                  value.IndexOf('/') != -1) {
                  throw new MalformedURIException("Registry based authority is not well formed.");
                }
                m_regAuthority = value;
                m_host = null;
                m_userinfo = null;
                m_port = -1;
                m_portStr = null;
            }
        }

        /// <summary>Get the authority for this URI.</summary>
        /// <returns>the authority</returns>
        public virtual string Authority
        {
            get
            {
                StringBuilder authority = new StringBuilder();
                if (m_host != null || m_regAuthority != null) {
                    authority.Append("//");

                    // Server based authority.
                    if (m_host != null) {

                        if (m_userinfo != null) {
                            authority.Append(m_userinfo);
                            authority.Append('@');
                        }

                        authority.Append(m_host);

                        AppendPort(authority);
                    }
                    // Registry based authority.
                    else {
                        authority.Append(m_regAuthority);
                    }
                }
                return authority.ToString();
            }
        }

        /// <summary>
        /// Get the path for this URI (optionally with the query string and
        /// fragment).
        /// </summary>
        /// <param name="p_includeQueryString">
        /// if true (and query string is not null),
        ///                             then a "?" followed by the query string
        ///                             will be appended
        /// </param>
        /// <param name="p_includeFragment">
        /// if true (and fragment is not null),
        ///                             then a "#" followed by the fragment
        ///                             will be appended
        /// </param>
        /// <returns>
        /// the path for this URI possibly including the query string
        ///         and fragment
        /// </returns>
        public virtual string GetPath(bool p_includeQueryString, bool p_includeFragment)
        {
            StringBuilder pathString = new StringBuilder(m_path);

            if (p_includeQueryString && m_queryString != null) {
              pathString.Append('?');
              pathString.Append(m_queryString);
            }

            if (p_includeFragment && m_fragment != null) {
              pathString.Append('#');
              pathString.Append(m_fragment);
            }
            return pathString.ToString();
        }

        /// <summary>
        /// Get the path for this URI. Note that the value returned is the path
        /// only and does not include the query string or fragment.
        /// </summary>
        /// <returns>the path for this URI.</returns>
        public virtual string Path
        {
            get
            {
                return m_path;
            }
            // <summary>
            // Set the path for this URI. If the supplied path is null, then the
            // query string and fragment are set to null as well. If the supplied
            // path includes a query string and/or fragment, these fields will be
            // parsed and set as well. Note that, for URIs following the "generic
            // URI" syntax, the path specified should start with a slash.
            // For URIs that do not follow the generic URI syntax, this method
            // sets the scheme-specific part.
            // </summary>
            // <param name="p_path">the path for this URI (may be null)</param>
            // <exception cref="MalformedURIException">
            // if p_path contains invalid
            //                                  characters
            // </exception>
            set
            {
                if (value == null) {
                  m_path = null;
                  m_queryString = null;
                  m_fragment = null;
                }
                else {
                  InitializePath(value, 0);
                }
            }
        }

        /// <summary>Get the query string for this URI.</summary>
        /// <returns>
        /// the query string for this URI. Null is returned if there
        ///         was no "?" in the URI spec, empty string if there was a
        ///         "?" but no query string following it.
        /// </returns>
        public virtual string QueryString
        {
            get
            {
                return m_queryString;
            }
            // <summary>
            // Set the query string for this URI. A non-null value is valid only
            // if this is an URI conforming to the generic URI syntax and
            // the path value is not null.
            // </summary>
            // <param name="p_queryString">the query string for this URI</param>
            // <exception cref="MalformedURIException">
            // if p_queryString is not null and this
            //                                  URI does not conform to the generic
            //                                  URI syntax or if the path is null
            // </exception>
            set
            {
                if (value == null) {
                  m_queryString = null;
                }
                else if (!IsGenericURI) {
                  throw new MalformedURIException(
                          "Query string can only be set for a generic URI!");
                }
                else if (Path == null) {
                  throw new MalformedURIException(
                          "Query string cannot be set when path is null!");
                }
                else if (!IsURIString(value)) {
                  throw new MalformedURIException(
                          "Query string contains invalid character!");
                }
                else {
                  m_queryString = value;
                }
            }
        }

        /// <summary>Get the fragment for this URI.</summary>
        /// <returns>
        /// the fragment for this URI. Null is returned if there
        ///         was no "#" in the URI spec, empty string if there was a
        ///         "#" but no fragment following it.
        /// </returns>
        public virtual string Fragment
        {
            get
            {
                return m_fragment;
            }
            // <summary>
            // Set the fragment for this URI. A non-null value is valid only
            // if this is a URI conforming to the generic URI syntax and
            // the path value is not null.
            // </summary>
            // <param name="p_fragment">the fragment for this URI</param>
            // <exception cref="MalformedURIException">
            // if p_fragment is not null and this
            //                                  URI does not conform to the generic
            //                                  URI syntax or if the path is null
            // </exception>
            set
            {
                if (value == null) {
                  m_fragment = null;
                }
                else if (!IsGenericURI) {
                  throw new MalformedURIException(
                     "Fragment can only be set for a generic URI!");
                }
                else if (Path == null) {
                  throw new MalformedURIException(
                          "Fragment cannot be set when path is null!");
                }
                else if (!IsURIString(value)) {
                  throw new MalformedURIException(
                          "Fragment contains invalid character!");
                }
                else {
                  m_fragment = value;
                }
            }
        }

        /// <summary>
        /// Append to the end of the path of this URI. If the current path does
        /// not end in a slash and the path to be appended does not begin with
        /// a slash, a slash will be appended to the current path before the
        /// new segment is added. Also, if the current path ends in a slash
        /// and the new segment begins with a slash, the extra slash will be
        /// removed before the new segment is appended.
        /// </summary>
        /// <param name="p_addToPath">the new segment to be added to the current path</param>
        /// <exception cref="MalformedURIException">
        /// if p_addToPath contains syntax
        ///                                  errors
        /// </exception>
        public virtual void AppendPath(string p_addToPath)
        {
            if (p_addToPath == null || p_addToPath.JavaTrim().Length == 0) {
              return;
            }

            if (!IsURIString(p_addToPath)) {
              throw new MalformedURIException(
                      "Path contains invalid character!");
            }

            if (m_path == null || m_path.JavaTrim().Length == 0) {
              if (p_addToPath.StartsWith("/", StringComparison.Ordinal)) {
                m_path = p_addToPath;
              }
              else {
                m_path = "/" + p_addToPath;
              }
            }
            else if (m_path.EndsWith("/", StringComparison.Ordinal)) {
              if (p_addToPath.StartsWith("/", StringComparison.Ordinal)) {
                m_path = string.Concat(m_path, p_addToPath.Substring(1));
              }
              else {
                m_path = string.Concat(m_path, p_addToPath);
              }
            }
            else {
              if (p_addToPath.StartsWith("/", StringComparison.Ordinal)) {
                m_path = string.Concat(m_path, p_addToPath);
              }
              else {
                m_path = string.Concat(m_path, "/" + p_addToPath);
              }
            }
        }

        /// <summary>Determines if the passed-in Object is equivalent to this URI.</summary>
        /// <param name="p_test">the Object to test for equality.</param>
        /// <returns>
        /// true if p_test is a URI with all values equal to this
        ///         URI, false otherwise
        /// </returns>
        public override bool Equals(object p_test)
        {
            if (p_test is URI) {
              URI testURI = (URI) p_test;
              if (((m_scheme == null && testURI.m_scheme == null) ||
                   (m_scheme != null && testURI.m_scheme != null &&
                    m_scheme.Equals(testURI.m_scheme, StringComparison.Ordinal))) &&
                  ((m_userinfo == null && testURI.m_userinfo == null) ||
                   (m_userinfo != null && testURI.m_userinfo != null &&
                    m_userinfo.Equals(testURI.m_userinfo, StringComparison.Ordinal))) &&
                  ((m_host == null && testURI.m_host == null) ||
                   (m_host != null && testURI.m_host != null &&
                    m_host.Equals(testURI.m_host, StringComparison.Ordinal))) &&
                  ((GetPortString() == null && testURI.GetPortString() == null) ||
                   (GetPortString() != null && testURI.GetPortString() != null &&
                    GetPortString().Equals(testURI.GetPortString(), StringComparison.Ordinal))) &&
                  ((m_path == null && testURI.m_path == null) ||
                   (m_path != null && testURI.m_path != null &&
                    m_path.Equals(testURI.m_path, StringComparison.Ordinal))) &&
                  ((m_queryString == null && testURI.m_queryString == null) ||
                   (m_queryString != null && testURI.m_queryString != null &&
                    m_queryString.Equals(testURI.m_queryString, StringComparison.Ordinal))) &&
                  ((m_fragment == null && testURI.m_fragment == null) ||
                   (m_fragment != null && testURI.m_fragment != null &&
                    m_fragment.Equals(testURI.m_fragment, StringComparison.Ordinal)))) {
                return true;
              }
            }
            return false;
        }

        /// <summary>Get the URI as a string specification. See RFC 2396 Section 5.2.</summary>
        /// <returns>the URI string specification</returns>
        public override string ToString()
        {
            StringBuilder uriSpecString = new StringBuilder();

            if (m_scheme != null) {
              uriSpecString.Append(m_scheme);
              uriSpecString.Append(':');
            }
            uriSpecString.Append(SchemeSpecificPart);
            return uriSpecString.ToString();
        }

        /// <summary>
        /// Get the indicator as to whether this URI uses the "generic URI"
        /// syntax.
        /// </summary>
        /// <returns>
        /// true if this URI uses the "generic URI" syntax, false
        ///         otherwise
        /// </returns>
        public virtual bool IsGenericURI
        {
            get
            {
                // presence of the host (whether valid or empty) means
                // double-slashes which means generic uri
                return (m_host != null);
            }
        }

        /// <summary>Returns whether this URI represents an absolute URI.</summary>
        /// <returns>
        /// true if this URI represents an absolute URI, false
        ///         otherwise
        /// </returns>
        public virtual bool IsAbsoluteURI
        {
            get
            {
                // presence of the scheme means absolute uri
                return (m_scheme != null);
            }
        }

        /// <summary>
        /// Determine whether a scheme conforms to the rules for a scheme name.
        /// A scheme is conformant if it starts with an alphanumeric, and
        /// contains only alphanumerics, '+','-' and '.'.
        /// </summary>
        /// <returns>true if the scheme is conformant, false otherwise</returns>
        public static bool IsConformantSchemeName(string p_scheme)
        {
            if (p_scheme == null || p_scheme.JavaTrim().Length == 0) {
              return false;
            }

            if (!IsAlpha(p_scheme[0])) {
              return false;
            }

            char testChar;
            int schemeLength = p_scheme.Length;
            for (int i = 1; i < schemeLength; ++i) {
              testChar = p_scheme[i];
              if (!IsSchemeCharacter(testChar)) {
                return false;
              }
            }

            return true;
        }

        /// <summary>
        /// Determine whether a string is syntactically capable of representing
        /// a valid IPv4 address, IPv6 reference or the domain name of a network host.
        /// A valid IPv4 address consists of four decimal digit groups separated by a
        /// '.'. Each group must consist of one to three digits. See RFC 2732 Section 3,
        /// and RFC 2373 Section 2.2, for the definition of IPv6 references. A hostname
        /// consists of domain labels (each of which must begin and end with an alphanumeric
        /// but may contain '-') separated by a '.'. See RFC 2396 Section 3.2.2.
        /// </summary>
        /// <returns>
        /// true if the string is a syntactically valid IPv4 address,
        /// IPv6 reference or hostname
        /// </returns>
        public static bool IsWellFormedAddress(string address)
        {
            if (address == null) {
              return false;
            }

            int addrLength = address.Length;
            if (addrLength == 0) {
              return false;
            }

            // Check if the host is a valid IPv6reference.
            if (address.StartsWith("[", StringComparison.Ordinal)) {
              return IsWellFormedIPv6Reference(address);
            }

            // Cannot start with a '.', '-', or end with a '-'.
            if (address.StartsWith(".", StringComparison.Ordinal) ||
                address.StartsWith("-", StringComparison.Ordinal) ||
                address.EndsWith("-", StringComparison.Ordinal)) {
              return false;
            }

            // rightmost domain label starting with digit indicates IP address
            // since top level domain label can only start with an alpha
            // see RFC 2396 Section 3.2.2
            int index = address.LastIndexOf('.');
            if (address.EndsWith(".", StringComparison.Ordinal)) {
              index = address.Substring(0, index).LastIndexOf('.');
            }

            if (index+1 < addrLength && IsDigit(address[index+1])) {
              return IsWellFormedIPv4Address(address);
            }
            else {
              // hostname      = *( domainlabel "." ) toplabel [ "." ]
              // domainlabel   = alphanum | alphanum *( alphanum | "-" ) alphanum
              // toplabel      = alpha | alpha *( alphanum | "-" ) alphanum

              // RFC 2396 states that hostnames take the form described in
              // RFC 1034 (Section 3) and RFC 1123 (Section 2.1). According
              // to RFC 1034, hostnames are limited to 255 characters.
              if (addrLength > 255) {
                return false;
              }

              // domain labels can contain alphanumerics and '-"
              // but must start and end with an alphanumeric
              char testChar;
              int labelCharCount = 0;

              for (int i = 0; i < addrLength; i++) {
                testChar = address[i];
                if (testChar == '.') {
                  if (!IsAlphanum(address[i-1])) {
                    return false;
                  }
                  if (i+1 < addrLength && !IsAlphanum(address[i+1])) {
                    return false;
                  }
                  labelCharCount = 0;
                }
                else if (!IsAlphanum(testChar) && testChar != '-') {
                  return false;
                }
                // RFC 1034: Labels must be 63 characters or less.
                else if (++labelCharCount > 63) {
                  return false;
                }
              }
            }
            return true;
        }

        /// <summary>
        /// Determines whether a string is an IPv4 address as defined by
        /// RFC 2373, and under the further constraint that it must be a 32-bit
        /// address. Though not expressed in the grammar, in order to satisfy
        /// the 32-bit address constraint, each segment of the address cannot
        /// be greater than 255 (8 bits of information).
        ///
        /// <c>IPv4address = 1*3DIGIT "." 1*3DIGIT "." 1*3DIGIT "." 1*3DIGIT</c>
        /// </summary>
        /// <returns>true if the string is a syntactically valid IPv4 address</returns>
        public static bool IsWellFormedIPv4Address(string address)
        {

            int addrLength = address.Length;
            char testChar;
            int numDots = 0;
            int numDigits = 0;

            // make sure that 1) we see only digits and dot separators, 2) that
            // any dot separator is preceded and followed by a digit and
            // 3) that we find 3 dots
            //
            // RFC 2732 amended RFC 2396 by replacing the definition
            // of IPv4address with the one defined by RFC 2373. - mrglavas
            //
            // IPv4address = 1*3DIGIT "." 1*3DIGIT "." 1*3DIGIT "." 1*3DIGIT
            //
            // One to three digits must be in each segment.
            for (int i = 0; i < addrLength; i++) {
              testChar = address[i];
              if (testChar == '.') {
                if ((i > 0 && !IsDigit(address[i-1])) ||
                    (i+1 < addrLength && !IsDigit(address[i+1]))) {
                  return false;
                }
                numDigits = 0;
                if (++numDots > 3) {
                  return false;
                }
              }
              else if (!IsDigit(testChar)) {
                return false;
              }
              // Check that that there are no more than three digits
              // in this segment.
              else if (++numDigits > 3) {
                return false;
              }
              // Check that this segment is not greater than 255.
              else if (numDigits == 3) {
                char first = address[i-2];
                char second = address[i-1];
                if (!(first < '2' ||
                     (first == '2' &&
                     (second < '5' ||
                     (second == '5' && testChar <= '5'))))) {
                  return false;
                }
              }
            }
            return (numDots == 3);
        }

        /// <summary>
        /// Determines whether a string is an IPv6 reference as defined
        /// by RFC 2732, where IPv6address is defined in RFC 2373. The
        /// IPv6 address is parsed according to Section 2.2 of RFC 2373,
        /// with the additional constraint that the address be composed of
        /// 128 bits of information.
        ///
        /// <c>IPv6reference = "[" IPv6address "]"</c>
        ///
        /// Note: The BNF expressed in RFC 2373 Appendix B does not
        /// accurately describe section 2.2, and was in fact removed from
        /// RFC 3513, the successor of RFC 2373.
        /// </summary>
        /// <returns>true if the string is a syntactically valid IPv6 reference</returns>
        public static bool IsWellFormedIPv6Reference(string address)
        {

            int addrLength = address.Length;
            int index = 1;
            int end = addrLength-1;

            // Check if string is a potential match for IPv6reference.
            if (!(addrLength > 2 && address[0] == '['
                && address[end] == ']')) {
                return false;
            }

            // Counter for the number of 16-bit sections read in the address.
            int [] counter = new int[1];

            // Scan hex sequence before possible '::' or IPv4 address.
            index = ScanHexSequence(address, index, end, counter);
            if (index == -1) {
                return false;
            }
            // Address must contain 128-bits of information.
            else if (index == end) {
                return (counter[0] == 8);
            }

            if (index+1 < end && address[index] == ':') {
                if (address[index+1] == ':') {
                    // '::' represents at least one 16-bit group of zeros.
                    if (++counter[0] > 8) {
                        return false;
                    }
                    index += 2;
                    // Trailing zeros will fill out the rest of the address.
                    if (index == end) {
                       return true;
                    }
                }
                // If the second character wasn't ':', in order to be valid,
                // the remainder of the string must match IPv4Address,
                // and we must have read exactly 6 16-bit groups.
                else {
                    return (counter[0] == 6) &&
                        IsWellFormedIPv4Address(address.Substring(index+1, end - (index+1)));
                }
            }
            else {
                return false;
            }

            // 3. Scan hex sequence after '::'.
            int prevCount = counter[0];
            index = ScanHexSequence(address, index, end, counter);

            // We've either reached the end of the string, the address ends in
            // an IPv4 address, or it is invalid. scanHexSequence has already
            // made sure that we have the right number of bits.
            return (index == end) ||
                (index != -1 && IsWellFormedIPv4Address(
                address.Substring((counter[0] > prevCount) ? index+1 : index, end - ((counter[0] > prevCount) ? index+1 : index))));
        }

        /// <summary>
        /// Helper method for isWellFormedIPv6Reference which scans the
        /// hex sequences of an IPv6 address. It returns the index of the
        /// next character to scan in the address, or -1 if the string
        /// cannot match a valid IPv6 address.
        /// </summary>
        /// <param name="address">the string to be scanned</param>
        /// <param name="index">the beginning index (inclusive)</param>
        /// <param name="end">the ending index (exclusive)</param>
        /// <param name="counter">
        /// a counter for the number of 16-bit sections read
        /// in the address
        /// </param>
        /// <returns>
        /// the index of the next character to scan, or -1 if the
        /// string cannot match a valid IPv6 address
        /// </returns>
        private static int ScanHexSequence(string address, int index, int end, int[] counter)
        {

            char testChar;
            int numDigits = 0;
            int start = index;

            // Trying to match the following productions:
            // hexseq = hex4 *( ":" hex4)
            // hex4   = 1*4HEXDIG
            for (; index < end; ++index) {
              testChar = address[index];
              if (testChar == ':') {
                  // IPv6 addresses are 128-bit, so there can be at most eight sections.
                  if (numDigits > 0 && ++counter[0] > 8) {
                      return -1;
                  }
                  // This could be '::'.
                  if (numDigits == 0 || ((index+1 < end) && address[index+1] == ':')) {
                      return index;
                  }
                  numDigits = 0;
              }
              // This might be invalid or an IPv4address. If it's potentially an IPv4address,
              // backup to just after the last valid character that matches hexseq.
              else if (!IsHex(testChar)) {
                  if (testChar == '.' && numDigits < 4 && numDigits > 0 && counter[0] <= 6) {
                      int back = index - numDigits - 1;
                      return (back >= start) ? back : (back+1);
                  }
                  return -1;
              }
              // There can be at most 4 hex digits per group.
              else if (++numDigits > 4) {
                  return -1;
              }
            }
            return (numDigits > 0 && ++counter[0] <= 8) ? end : -1;
        }

        /// <summary>Determine whether a char is a digit.</summary>
        /// <returns>true if the char is betweeen '0' and '9', false otherwise</returns>
        private static bool IsDigit(char p_char)
        {
            return p_char >= '0' && p_char <= '9';
        }

        /// <summary>Determine whether a character is a hexadecimal character.</summary>
        /// <returns>
        /// true if the char is betweeen '0' and '9', 'a' and 'f'
        ///         or 'A' and 'F', false otherwise
        /// </returns>
        private static bool IsHex(char p_char)
        {
            return (p_char <= 'f' && (fgLookupTable[p_char] & ASCII_HEX_CHARACTERS) != 0);
        }

        /// <summary>Determine whether a char is an alphabetic character: a-z or A-Z</summary>
        /// <returns>true if the char is alphabetic, false otherwise</returns>
        private static bool IsAlpha(char p_char)
        {
            return ((p_char >= 'a' && p_char <= 'z') || (p_char >= 'A' && p_char <= 'Z' ));
        }

        /// <summary>Determine whether a char is an alphanumeric: 0-9, a-z or A-Z</summary>
        /// <returns>true if the char is alphanumeric, false otherwise</returns>
        private static bool IsAlphanum(char p_char)
        {
            return (p_char <= 'z' && (fgLookupTable[p_char] & MASK_ALPHA_NUMERIC) != 0);
        }

        /// <summary>
        /// Determine whether a character is a reserved character:
        /// ';', '/', '?', ':', '@', '&', '=', '+', '$', ',', '[', or ']'
        /// </summary>
        /// <returns>true if the string contains any reserved characters</returns>
        private static bool IsReservedCharacter(char p_char)
        {
            return (p_char <= ']' && (fgLookupTable[p_char] & RESERVED_CHARACTERS) != 0);
        }

        /// <summary>Determine whether a char is an unreserved character.</summary>
        /// <returns>true if the char is unreserved, false otherwise</returns>
        private static bool IsUnreservedCharacter(char p_char)
        {
            return (p_char <= '~' && (fgLookupTable[p_char] & MASK_UNRESERVED_MASK) != 0);
        }

        /// <summary>
        /// Determine whether a char is a URI character (reserved or
        /// unreserved, not including '%' for escaped octets).
        /// </summary>
        /// <returns>true if the char is a URI character, false otherwise</returns>
        private static bool IsURICharacter(char p_char)
        {
            return (p_char <= '~' && (fgLookupTable[p_char] & MASK_URI_CHARACTER) != 0);
        }

        /// <summary>Determine whether a char is a scheme character.</summary>
        /// <returns>true if the char is a scheme character, false otherwise</returns>
        private static bool IsSchemeCharacter(char p_char)
        {
            return (p_char <= 'z' && (fgLookupTable[p_char] & MASK_SCHEME_CHARACTER) != 0);
        }

        /// <summary>Determine whether a char is a userinfo character.</summary>
        /// <returns>true if the char is a userinfo character, false otherwise</returns>
        private static bool IsUserinfoCharacter(char p_char)
        {
            return (p_char <= 'z' && (fgLookupTable[p_char] & MASK_USERINFO_CHARACTER) != 0);
        }

        /// <summary>Determine whether a char is a path character.</summary>
        /// <returns>true if the char is a path character, false otherwise</returns>
        private static bool IsPathCharacter(char p_char)
        {
            return (p_char <= '~' && (fgLookupTable[p_char] & MASK_PATH_CHARACTER) != 0);
        }

        /// <summary>
        /// Determine whether a given string contains only URI characters (also
        /// called "uric" in RFC 2396). uric consist of all reserved
        /// characters, unreserved characters and escaped characters.
        /// </summary>
        /// <returns>true if the string is comprised of uric, false otherwise</returns>
        private static bool IsURIString(string p_uric)
        {
            if (p_uric == null) {
              return false;
            }
            int end = p_uric.Length;
            char testChar = '\0';
            for (int i = 0; i < end; i++) {
              testChar = p_uric[i];
              if (testChar == '%') {
                if (i+2 >= end ||
                    !IsHex(p_uric[i+1]) ||
                    !IsHex(p_uric[i+2])) {
                  return false;
                }
                else {
                  i += 2;
                  continue;
                }
              }
              if (IsURICharacter(testChar)) {
                  continue;
              }
              else {
                return false;
              }
            }
            return true;
        }

        /// <summary>PORT: Java overrides equals(Object) only and keeps Object.hashCode().</summary>
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }
}
