/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.IO;
using System.Net;
using System.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;

namespace LiquidTechnologies.Xerces.SystemXml.Stax
{
    /// <summary>
    /// An <see cref="XmlResolver"/> that asks a StAX <see cref="XMLResolver"/> (the
    /// <c>javax.xml.stream.resolver</c> property) for external entities. A resolver may return a
    /// <see cref="System.IO.Stream"/> or a <see cref="TextReader"/>; null resolves the URI as
    /// <see cref="XmlUrlResolver"/> does.
    /// </summary>
    internal sealed class StaxXmlResolver : XmlResolver
    {
        private readonly XMLResolver fResolver;
        private readonly XmlUrlResolver fDefault = new XmlUrlResolver();

        internal StaxXmlResolver(XMLResolver resolver)
        {
            fResolver = resolver;
        }

        public override ICredentials? Credentials
        {
            set => fDefault.Credentials = value;
        }

        public override object? GetEntity(Uri absoluteUri, string? role, Type? ofObjectToReturn)
        {
            object? entity = fResolver.ResolveEntity(null, absoluteUri.OriginalString, null, null);
            switch (entity)
            {
                case null:
                    return fDefault.GetEntity(absoluteUri, role, ofObjectToReturn);
                case System.IO.Stream stream when ofObjectToReturn == null || ofObjectToReturn.IsAssignableFrom(typeof(System.IO.Stream)):
                    return stream;
                case TextReader reader when ofObjectToReturn != null && ofObjectToReturn.IsAssignableFrom(typeof(TextReader)):
                    return reader;
                case TextReader reader:
                    return new MemoryStream(System.Text.Encoding.UTF8.GetBytes(reader.ReadToEnd()));
                default:
                    throw new XmlException("The XMLResolver returned an unsupported object: " + entity.GetType().FullName);
            }
        }

        public override bool SupportsType(Uri? absoluteUri, Type? type)
        {
            return type == null || type == typeof(System.IO.Stream) || type == typeof(TextReader);
        }
    }
}
