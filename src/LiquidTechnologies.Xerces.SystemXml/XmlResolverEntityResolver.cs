/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.IO;
using System.Xml;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.SystemXml
{
    /// <summary>
    /// Lets Xerces resolve external resources with a <see cref="System.Xml.XmlResolver"/> (for example
    /// <see cref="XmlUrlResolver"/> with credentials, <c>XmlPreloadedResolver</c>, or a custom resolver).
    /// </summary>
    /// <remarks>
    /// As an <see cref="XMLEntityResolver"/> it is set with the
    /// <c>http://apache.org/xml/properties/internal/entity-resolver</c> property of a parser or
    /// schema loader; as an <see cref="LSResourceResolver"/> it is set on a <c>SchemaFactory</c>,
    /// <c>Validator</c> or <c>ValidatorHandler</c> (<c>ResourceResolver</c>), or with the DOM
    /// <c>resource-resolver</c> parameter. The system id is resolved against its base with
    /// <see cref="XmlResolver.ResolveUri"/>, then opened with <see cref="XmlResolver.GetEntity"/> (as a
    /// <see cref="TextReader"/> when the resolver supports that for the URI, otherwise as a <see cref="Stream"/>).
    /// A resource with no system id is left to Xerces (null is returned).
    /// </remarks>
    public class XmlResolverEntityResolver : XMLEntityResolver, LSResourceResolver
    {
        /// <summary>A resolver over <paramref name="resolver"/>.</summary>
        public XmlResolverEntityResolver(XmlResolver resolver)
        {
            Resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
        }

        /// <summary>The <see cref="System.Xml.XmlResolver"/> resources are opened with.</summary>
        public XmlResolver Resolver { get; }

        /// <summary>The absolute URI of <paramref name="systemId"/> against <paramref name="baseUri"/>, or null.</summary>
        protected virtual Uri? ResolveUri(string? systemId, string? baseUri)
        {
            if (string.IsNullOrEmpty(systemId))
            {
                return null;
            }
            Uri? baseLocation = null;
            if (!string.IsNullOrEmpty(baseUri))
            {
                Uri.TryCreate(baseUri, UriKind.Absolute, out baseLocation);
            }
            return Resolver.ResolveUri(baseLocation, systemId);
        }

        private object? Open(Uri uri)
        {
            // PORT: take text when the resolver offers it. XmlPreloadedResolver keeps string entries as
            // text, and gives them as a Stream of UTF-16 bytes without a byte order mark, which Xerces
            // would read as UTF-8.
            Type type = Resolver.SupportsType(uri, typeof(TextReader)) ? typeof(TextReader) : typeof(Stream);
            return Resolver.GetEntity(uri, null, type);
        }

        public virtual XMLInputSource? ResolveEntity(XMLResourceIdentifier? resourceIdentifier)
        {
            if (resourceIdentifier == null)
            {
                return null;
            }
            string? literal = resourceIdentifier.LiteralSystemId;
            Uri? uri = literal != null
                ? ResolveUri(literal, resourceIdentifier.BaseSystemId)
                : ResolveUri(resourceIdentifier.ExpandedSystemId, null);
            if (uri == null)
            {
                return null;
            }
            string systemId = uri.IsAbsoluteUri ? uri.AbsoluteUri : uri.OriginalString;
            switch (Open(uri))
            {
                case Stream stream:
                    return new XMLInputSource(resourceIdentifier.PublicId, systemId, resourceIdentifier.BaseSystemId, stream, null);
                case TextReader reader:
                    return new XMLInputSource(resourceIdentifier.PublicId, systemId, resourceIdentifier.BaseSystemId, reader, null);
                default:
                    return null;
            }
        }

        public virtual LSInput? ResolveResource(string? type, string? namespaceURI, string? publicId, string? systemId, string? baseURI)
        {
            Uri? uri = ResolveUri(systemId, baseURI);
            if (uri == null)
            {
                return null;
            }
            string absolute = uri.IsAbsoluteUri ? uri.AbsoluteUri : uri.OriginalString;
            switch (Open(uri))
            {
                case Stream stream:
                    return new DOMInputImpl(publicId, absolute, baseURI, stream, null);
                case TextReader reader:
                    return new DOMInputImpl(publicId, absolute, baseURI, reader, null);
                default:
                    return null;
            }
        }
    }
}
