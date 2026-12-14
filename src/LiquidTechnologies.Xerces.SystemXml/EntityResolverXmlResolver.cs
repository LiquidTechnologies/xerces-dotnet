/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.IO;
using System.Net;
using System.Xml;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.SystemXml
{
    /// <summary>
    /// Lets <see cref="System.Xml"/> (<see cref="XmlReaderSettings.XmlResolver"/>,
    /// <c>XmlSchemaSet.XmlResolver</c>, <c>XslCompiledTransform</c>) resolve external resources with a
    /// Xerces <see cref="XMLEntityResolver"/> or an <see cref="LSResourceResolver"/>.
    /// </summary>
    /// <remarks>
    /// The resolver is asked with the absolute URI as both the literal and the expanded system id.
    /// When it returns null (or a source with no stream, reader or string) the URI is opened with
    /// <see cref="XmlUrlResolver"/>. A character source is handed over as a
    /// <see cref="TextReader"/>, so its encoding declaration is not applied a second time.
    /// </remarks>
    public class EntityResolverXmlResolver : XmlResolver
    {
        private readonly XMLEntityResolver? fEntityResolver;
        private readonly LSResourceResolver? fResourceResolver;
        private readonly string fResourceType = "http://www.w3.org/TR/REC-xml";
        private readonly XmlUrlResolver fDefault = new XmlUrlResolver();

        // the last resolution, kept between SupportsType and GetEntity
        private Uri? fLastUri;
        private object? fLastEntity;

        /// <summary>A resolver asking <paramref name="resolver"/>.</summary>
        public EntityResolverXmlResolver(XMLEntityResolver resolver)
        {
            fEntityResolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
        }

        /// <summary>A resolver asking <paramref name="resolver"/> for resources of <paramref name="resourceType"/>.</summary>
        /// <param name="resolver">The resolver to ask.</param>
        /// <param name="resourceType">The type passed to <see cref="LSResourceResolver.ResolveResource"/>:
        /// <c>http://www.w3.org/TR/REC-xml</c> (the default) or <c>http://www.w3.org/2001/XMLSchema</c>.</param>
        public EntityResolverXmlResolver(LSResourceResolver resolver, string resourceType = "http://www.w3.org/TR/REC-xml")
        {
            fResourceResolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
            fResourceType = resourceType;
        }

        public override ICredentials? Credentials
        {
            set => fDefault.Credentials = value;
        }

        private object? Resolve(Uri absoluteUri)
        {
            if (fLastUri != null && fLastUri.Equals(absoluteUri))
            {
                object? cached = fLastEntity;
                fLastUri = null;
                fLastEntity = null;
                return cached;
            }
            string systemId = absoluteUri.IsAbsoluteUri ? absoluteUri.AbsoluteUri : absoluteUri.OriginalString;
            if (fEntityResolver != null)
            {
                XMLInputSource? source = fEntityResolver.ResolveEntity(new XMLResourceIdentifierImpl(null, systemId, null, systemId));
                if (source != null)
                {
                    if (source.CharacterStream != null)
                    {
                        return source.CharacterStream;
                    }
                    if (source.ByteStream != null)
                    {
                        return source.ByteStream;
                    }
                }
            }
            else
            {
                LSInput? input = fResourceResolver!.ResolveResource(fResourceType, null, null, systemId, null);
                if (input != null)
                {
                    if (input.CharacterStream != null)
                    {
                        return input.CharacterStream;
                    }
                    if (input.ByteStream != null)
                    {
                        return input.ByteStream;
                    }
                    if (input.StringData != null)
                    {
                        return new StringReader(input.StringData);
                    }
                }
            }
            return null;
        }

        public override object? GetEntity(Uri absoluteUri, string? role, Type? ofObjectToReturn)
        {
            if (absoluteUri == null)
            {
                throw new ArgumentNullException(nameof(absoluteUri));
            }
            object? entity = Resolve(absoluteUri);
            switch (entity)
            {
                case null:
                    return fDefault.GetEntity(absoluteUri, role, ofObjectToReturn);
                case Stream stream when ofObjectToReturn == null || ofObjectToReturn.IsAssignableFrom(typeof(Stream)):
                    return stream;
                case TextReader reader when ofObjectToReturn != null && ofObjectToReturn.IsAssignableFrom(typeof(TextReader)):
                    return reader;
                case Stream stream when ofObjectToReturn!.IsAssignableFrom(typeof(TextReader)):
                    return new StreamReader(stream);
                case TextReader reader:
                    // a byte stream was asked for: UTF-8 without a declaration the reader would re-apply
                    return new MemoryStream(System.Text.Encoding.UTF8.GetBytes(reader.ReadToEnd()));
                default:
                    throw new XmlException("Unsupported entity object: " + entity.GetType().FullName);
            }
        }

        public override bool SupportsType(Uri? absoluteUri, Type? type)
        {
            if (type == null || type == typeof(Stream))
            {
                return true;
            }
            if (type == typeof(TextReader) && absoluteUri != null)
            {
                // System.Xml asks for a TextReader first; say yes only for a character source
                object? entity = Resolve(absoluteUri);
                fLastUri = absoluteUri;
                fLastEntity = entity;
                return entity is TextReader;
            }
            return base.SupportsType(absoluteUri, type);
        }
    }
}
