using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.Apis
{
    /// <summary>Checks the javax.xml.namespace.QName port (not part of the Xerces-J suite).</summary>
    [TestFixture]
    public class QNameTest
    {
        [Test]
        public void Construction()
        {
            QName q = new QName("urn:a", "local", "p");
            Assert.That(q.NamespaceURI, Is.EqualTo("urn:a"));
            Assert.That(q.LocalPart, Is.EqualTo("local"));
            Assert.That(q.Prefix, Is.EqualTo("p"));
            Assert.That(new QName(null, "x").NamespaceURI, Is.EqualTo(XMLConstants.NULL_NS_URI));
            Assert.That(new QName("x").Prefix, Is.EqualTo(XMLConstants.DEFAULT_NS_PREFIX));
            Assert.That(() => new QName("urn:a", null), Throws.InstanceOf<ArgumentException>());
            Assert.That(() => new QName("urn:a", "x", null), Throws.InstanceOf<ArgumentException>());
        }

        [Test]
        public void EqualityIgnoresPrefix()
        {
            QName a = new QName("urn:a", "x", "p");
            QName b = new QName("urn:a", "x", "q");
            Assert.That(a, Is.EqualTo(b));
            Assert.That(a.GetHashCode(), Is.EqualTo(b.GetHashCode()));
            Assert.That(a, Is.Not.EqualTo(new QName("urn:b", "x")));
            Assert.That(a.Equals(null), Is.False);
        }

        [Test]
        public void ToStringAndValueOfRoundTrip()
        {
            Assert.That(new QName("urn:a", "x").ToString(), Is.EqualTo("{urn:a}x"));
            Assert.That(new QName("x").ToString(), Is.EqualTo("x"));
            Assert.That(QName.ValueOf("{urn:a}x"), Is.EqualTo(new QName("urn:a", "x")));
            Assert.That(QName.ValueOf("x"), Is.EqualTo(new QName("x")));
            Assert.That(QName.ValueOf("").LocalPart, Is.EqualTo(""));
        }

        [Test]
        public void ValueOfRejectsBadInput()
        {
            Assert.That(() => QName.ValueOf(null), Throws.InstanceOf<ArgumentException>());
            Assert.That(() => QName.ValueOf("{urn:a"), Throws.InstanceOf<ArgumentException>());
            Assert.That(() => QName.ValueOf("{}x"), Throws.InstanceOf<ArgumentException>());
        }
    }
}
