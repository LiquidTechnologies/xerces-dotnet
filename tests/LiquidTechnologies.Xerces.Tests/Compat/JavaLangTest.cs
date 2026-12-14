using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Compat;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.Compat
{
    /// <summary>
    /// Checks the java.lang shims: strings, system properties, class lookup and iterators
    /// (not part of the Xerces-J suite).
    /// </summary>
    [TestFixture]
    public class JavaLangTest
    {
        [Test]
        public void StringHelpers()
        {
            Assert.That(" \u0001a ".JavaTrim(), Is.EqualTo("a"), "trims everything <= U+0020");
            Assert.That(" a".JavaTrim(), Is.EqualTo(" a"), "keeps no-break space");
            Assert.That("hello".JavaHashCode(), Is.EqualTo(99162322));
            Assert.That("a".CompareToOrdinal("c"), Is.EqualTo(-2));
            Assert.That("ab".CompareToOrdinal("abc"), Is.EqualTo(-1));
            Assert.That("￿".CompareToOrdinal("a"), Is.EqualTo(0xFFFF - 'a'));
            Assert.That("hello".RegionMatches(true, 1, "XELLX", 1, 3), Is.True);
            Assert.That("hello".RegionMatches(1, "XELLX", 1, 3), Is.False);
            Assert.That("Abc".EqualsIgnoreCase("aBC"), Is.True);
            Assert.That(JavaString.ValueOf(null), Is.EqualTo("null"));
            Assert.That(JavaString.ValueOf(new[] { 'a', 'b', 'c' }, 1, 2), Is.EqualTo("bc"));
        }

        [Test]
        public void SystemProperties()
        {
            Assert.That(JavaSystem.GetProperty("line.separator"), Is.EqualTo(Environment.NewLine));
            const string key = "liquidtechnologies.test.property";
            Assert.That(JavaSystem.GetProperty(key), Is.Null);
            Assert.That(JavaSystem.GetProperty(key, "def"), Is.EqualTo("def"));
            Assert.That(JavaSystem.SetProperty(key, "v1"), Is.Null);
            Assert.That(JavaSystem.SetProperty(key, "v2"), Is.EqualTo("v1"));
            Assert.That(JavaSystem.ClearProperty(key), Is.EqualTo("v2"));
            Assert.That(JavaSystem.GetProperty(key), Is.Null);
        }

        [TestCase("org.apache.xerces.jaxp.DocumentBuilderFactoryImpl", "LiquidTechnologies.Xerces.Jaxp.DocumentBuilderFactoryImpl")]
        [TestCase("org.apache.xerces.util.ObjectFactory$ConfigurationError", "LiquidTechnologies.Xerces.Util.ObjectFactory+ConfigurationError")]
        [TestCase("org.apache.xml.serialize.XMLSerializer", "LiquidTechnologies.Xml.Serialize.XMLSerializer")]
        [TestCase("javax.xml.parsers.DocumentBuilderFactory", "LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers.DocumentBuilderFactory")]
        [TestCase("org.w3c.dom.ls.LSInput", "LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls.LSInput")]
        public void MapJavaName(string java, string dotnet)
        {
            Assert.That(JavaClass.MapJavaName(java), Is.EqualTo(dotnet));
        }

        [Test]
        public void ClassLookup()
        {
            Assert.That(JavaClass.ForName("javax.xml.namespace.QName"), Is.EqualTo(typeof(QName)));
            Assert.That(JavaClass.TryForName("org.example.NoSuchClass"), Is.Null);
            Assert.That(() => JavaClass.ForName("org.example.NoSuchClass"), Throws.InstanceOf<TypeLoadException>());
            JavaClass.Register("org.example.Registered", () => new ArrayList());
            Assert.That(JavaClass.NewInstance("org.example.Registered"), Is.InstanceOf<ArrayList>());
        }

        [Test]
        public void IteratorAdapters()
        {
            ArrayList list = new ArrayList { "a", "b" };
            Enumeration e = list.ToEnumeration();
            Assert.That(e.HasMoreElements(), Is.True);
            Assert.That(e.NextElement(), Is.EqualTo("a"));
            Assert.That(e.NextElement(), Is.EqualTo("b"));
            Assert.That(e.HasMoreElements(), Is.False);

            Iterator it = list.ToIterator();
            ArrayList back = new ArrayList();
            foreach (object o in it.AsEnumerable())
            {
                back.Add(o);
            }
            Assert.That(back, Is.EqualTo(list));
        }
    }
}
