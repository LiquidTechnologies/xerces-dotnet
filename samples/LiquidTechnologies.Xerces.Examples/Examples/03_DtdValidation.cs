/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: example 3, DTD validation.

using System;
using LiquidTechnologies.Xerces.SystemXml;

namespace LiquidTechnologies.Xerces.Examples
{
    /// <summary>
    /// DTD validation: check a document against its <c>&lt;!DOCTYPE&gt;</c>. Validity errors do not stop
    /// the parse; they go to the settings' <c>ValidationEventHandler</c>, as with
    /// <see cref="System.Xml.XmlReaderSettings"/>.
    /// </summary>
    public static class DtdValidationExample
    {
        public static void Run()
        {
            var settings = new XercesXmlReaderSettings { DtdValidation = true };
            settings.ValidationEventHandler += (sender, e) =>
                Console.WriteLine($"  line {e.Exception.LineNumber}: {e.Message}");

            // The same settings work with XercesDom, XercesSax and XercesXmlReader.
            XercesDom.Load(Program.Data("note.xml"), settings);

            // Without a ValidationEventHandler the first validity error throws XmlSchemaValidationException.
        }
    }
}
