using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Bootstrap;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Compat;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.Apis
{
    /// <summary>
    /// Checks the API exception types and the factory lookups that replace Java's
    /// FactoryFinder/service loading (not part of the Xerces-J suite).
    /// </summary>
    [TestFixture]
    public class ApiExceptionsAndFactoriesTest
    {
        [Test]
        public void SaxExceptionMessages()
        {
            IOException io = new IOException("io");
            SAXException wrapped = new SAXException(io);
            Assert.That(wrapped.Message, Is.EqualTo("io"), "falls back to the wrapped exception's message");
            Assert.That(wrapped.Exception, Is.SameAs(io));
            Assert.That(wrapped.InnerException, Is.SameAs(io));
            Assert.That(wrapped.ToString(), Is.EqualTo(io.ToString()));

            Assert.That(new SAXException().Message, Is.Null, "Java getMessage() is null");
            Assert.That(new SAXException("m", io).Message, Is.EqualTo("m"));
        }

        [Test]
        public void SaxParseExceptionLocation()
        {
            SAXParseException e = new SAXParseException("msg", "pub", "sys", 3, 4);
            Assert.That(e.Message, Is.EqualTo("msg"));
            Assert.That(e.PublicId, Is.EqualTo("pub"));
            Assert.That(e.SystemId, Is.EqualTo("sys"));
            Assert.That(e.LineNumber, Is.EqualTo(3));
            Assert.That(e.ColumnNumber, Is.EqualTo(4));
        }

        [Test]
        public void FactoryConfigurationErrorMessage()
        {
            Exception inner = new InvalidOperationException("inner");
            Assert.That(new FactoryConfigurationError(inner, null).Message, Is.EqualTo("inner"));
            Assert.That(new FactoryConfigurationError("outer").Message, Is.EqualTo("outer"));
            Assert.That(new FactoryConfigurationError(inner).Message, Is.EqualTo(inner.ToString()),
                "the Exception constructor uses e.toString() as the message");
        }

        [Test]
        public void XmlReaderFactoryUsesDriverProperty()
        {
            const string driver = "org.example.test.FilterReader";
            JavaClass.Register(driver, () => new XMLFilterImpl());
            JavaClass.Register("org.example.test.NotAReader", () => new object());
            try
            {
                JavaSystem.SetProperty("org.xml.sax.driver", driver);
                Assert.That(XMLReaderFactory.CreateXMLReader(), Is.InstanceOf<XMLFilterImpl>());
                Assert.That(XMLReaderFactory.CreateXMLReader(driver), Is.InstanceOf<XMLFilterImpl>());
                Assert.That(() => XMLReaderFactory.CreateXMLReader("org.example.test.NoSuchReader"),
                    Throws.InstanceOf<SAXException>());
                Assert.That(() => XMLReaderFactory.CreateXMLReader("org.example.test.NotAReader"),
                    Throws.InstanceOf<SAXException>());
            }
            finally
            {
                JavaSystem.ClearProperty("org.xml.sax.driver");
            }
        }

        [Test]
        public void DocumentBuilderFactoryReportsMissingProvider()
        {
            const string key = "javax.xml.parsers.DocumentBuilderFactory";
            try
            {
                JavaSystem.SetProperty(key, "org.example.test.NoSuchFactory");
                Assert.That(() => DocumentBuilderFactory.NewInstance(), Throws.InstanceOf<FactoryConfigurationError>());
            }
            finally
            {
                JavaSystem.ClearProperty(key);
            }
        }

        [Test]
        public void SchemaFactoryRejectsUnknownLanguage()
        {
            Assert.That(() => SchemaFactory.NewInstance("urn:example:no-such-schema-language"),
                Throws.InstanceOf<ArgumentException>());
        }

        [Test]
        public void DomImplementationRegistryUsesSourceListProperty()
        {
            const string source = "org.example.test.EmptySource";
            JavaClass.Register(source, () => new EmptySource());
            try
            {
                JavaSystem.SetProperty(DOMImplementationRegistry.PROPERTY, source);
                DOMImplementationRegistry registry = DOMImplementationRegistry.NewInstance();
                Assert.That(registry.GetDOMImplementation("Core 3.0"), Is.Null);
                Assert.That(registry.GetDOMImplementationList("Core 3.0").Length, Is.EqualTo(0));
            }
            finally
            {
                JavaSystem.ClearProperty(DOMImplementationRegistry.PROPERTY);
            }
        }

        [TestCase(@"C:\dir\a b.xml", "file:///C:/dir/a%20b.xml")]
        [TestCase(@"C:\x\%#.xml", "file:///C:/x/%25%23.xml")]
        [TestCase("C:\\\u00e9.xml", "file:///C:/%C3%A9.xml")]
        public void FilePathToUriEscapes(string path, string expected)
        {
            if (Path.DirectorySeparatorChar != '\\')
            {
                path = path.Replace('\\', Path.DirectorySeparatorChar);
            }
            Assert.That(FilePathToURI.Filepath2URI(path), Is.EqualTo(expected));
        }

        private sealed class EmptySource : DOMImplementationSource
        {
            public DOMImplementation GetDOMImplementation(string features)
            {
                return null;
            }

            public DOMImplementationList GetDOMImplementationList(string features)
            {
                return new EmptyList();
            }
        }

        private sealed class EmptyList : DOMImplementationList
        {
            public int Length => 0;

            public DOMImplementation Item(int index)
            {
                return null;
            }
        }
    }
}
