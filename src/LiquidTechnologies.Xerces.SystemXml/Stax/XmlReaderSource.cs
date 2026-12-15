/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stax;

namespace LiquidTechnologies.Xerces.SystemXml.Stax
{
    /// <summary>
    /// A <see cref="StAXSource"/> that reads a <see cref="System.Xml.XmlReader"/>: pass an
    /// <see cref="System.Xml.XmlReader"/> wherever Xerces takes a StAX source (for example
    /// <c>Validator.Validate</c>).
    /// </summary>
    public class XmlReaderSource : StAXSource
    {
        /// <summary>A source over <paramref name="reader"/>, which is not closed with it.</summary>
        public XmlReaderSource(XmlReader reader) : base(new XmlReaderStreamReader(reader))
        {
            XmlReader = reader;
        }

        /// <summary>The <see cref="System.Xml.XmlReader"/> read.</summary>
        public XmlReader XmlReader { get; }
    }
}
