using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Compat;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.Apis
{
    /// <summary>
    /// Checks the org.xml.sax.helpers/ext ports: NamespaceSupport, AttributesImpl and
    /// Attributes2Impl (not part of the Xerces-J suite).
    /// </summary>
    [TestFixture]
    public class SaxHelpersTest
    {
        [Test]
        public void XmlPrefixIsPredeclared()
        {
            NamespaceSupport ns = new NamespaceSupport();
            Assert.That(ns.GetURI("xml"), Is.EqualTo(NamespaceSupport.XMLNS));
            Assert.That(ns.DeclarePrefix("xml", "urn:x"), Is.False);
            Assert.That(ns.DeclarePrefix("xmlns", "urn:x"), Is.False);
        }

        [Test]
        public void ProcessNameUsesScopedDeclarations()
        {
            NamespaceSupport ns = new NamespaceSupport();
            ns.PushContext();
            Assert.That(ns.DeclarePrefix("", "urn:d"), Is.True);
            Assert.That(ns.DeclarePrefix("p", "urn:p"), Is.True);

            Assert.That(ns.ProcessName("p:a", new string[3], false), Is.EqualTo(new[] { "urn:p", "a", "p:a" }));
            Assert.That(ns.ProcessName("a", new string[3], false), Is.EqualTo(new[] { "urn:d", "a", "a" }));
            Assert.That(ns.ProcessName("a", new string[3], true), Is.EqualTo(new[] { "", "a", "a" }),
                "unprefixed attributes are in no namespace");
            Assert.That(ns.ProcessName("q:a", new string[3], false), Is.Null);

            Assert.That(ns.GetPrefix("urn:p"), Is.EqualTo("p"));
            Assert.That(ns.GetPrefix("urn:d"), Is.Null, "getPrefix never returns the default prefix");
            Assert.That(Collect(ns.DeclaredPrefixes), Is.EquivalentTo(new[] { "", "p" }));

            ns.PushContext();
            ns.DeclarePrefix("p", "urn:p2");
            Assert.That(ns.GetURI("p"), Is.EqualTo("urn:p2"));
            ns.PopContext();
            Assert.That(ns.GetURI("p"), Is.EqualTo("urn:p"));
            ns.PopContext();
            Assert.That(ns.GetURI("p"), Is.Null);
        }

        [Test]
        public void NamespaceDeclUris()
        {
            NamespaceSupport ns = new NamespaceSupport();
            ns.IsNamespaceDeclUris = true;
            ns.PushContext();
            Assert.That(ns.ProcessName("xmlns:x", new string[3], true),
                Is.EqualTo(new[] { NamespaceSupport.NSDECL, "x", "xmlns:x" }));
            Assert.That(() => ns.IsNamespaceDeclUris = false, Throws.InstanceOf<InvalidOperationException>());
        }

        [Test]
        public void AttributesImplAccessors()
        {
            AttributesImpl atts = new AttributesImpl();
            atts.AddAttribute("urn:a", "x", "p:x", "CDATA", "1");
            atts.AddAttribute("", "y", "y", "ID", "2");
            Assert.That(atts.Length, Is.EqualTo(2));
            Assert.That(atts.GetIndex("urn:a", "x"), Is.EqualTo(0));
            Assert.That(atts.GetIndex("y"), Is.EqualTo(1));
            Assert.That(atts.GetIndex("nope"), Is.EqualTo(-1));
            Assert.That(atts.GetValue("p:x"), Is.EqualTo("1"));
            Assert.That(atts.GetType("", "y"), Is.EqualTo("ID"));
            Assert.That(atts.GetValue(5), Is.Null, "out-of-range index gives null, as in Java");

            AttributesImpl copy = new AttributesImpl(atts);
            atts.RemoveAttribute(0);
            Assert.That(atts.Length, Is.EqualTo(1));
            Assert.That(atts.GetQName(0), Is.EqualTo("y"));
            Assert.That(copy.Length, Is.EqualTo(2), "the copy is independent");
            Assert.That(() => atts.RemoveAttribute(3), Throws.InstanceOf<IndexOutOfRangeException>());

            atts.Clear();
            Assert.That(atts.Length, Is.EqualTo(0));
        }

        [Test]
        public void AttributesImplGrowsPastInitialCapacity()
        {
            AttributesImpl atts = new AttributesImpl();
            for (int i = 0; i < 40; i++)
            {
                atts.AddAttribute("", "a" + i, "a" + i, "CDATA", i.ToString(System.Globalization.CultureInfo.InvariantCulture));
            }
            Assert.That(atts.Length, Is.EqualTo(40));
            Assert.That(atts.GetValue("a39"), Is.EqualTo("39"));
        }

        [Test]
        public void Attributes2ImplFlags()
        {
            Attributes2Impl atts = new Attributes2Impl();
            atts.AddAttribute("", "a", "a", "CDATA", "v");
            atts.AddAttribute("", "b", "b", "NMTOKEN", "v");
            Assert.That(atts.IsSpecified(0), Is.True);
            Assert.That(atts.IsDeclared(0), Is.False, "CDATA attributes are undeclared by default");
            Assert.That(atts.IsDeclared(1), Is.True, "non-CDATA types imply a declaration");
            atts.SetSpecified(0, false);
            Assert.That(atts.IsSpecified("a"), Is.False);
            atts.RemoveAttribute(0);
            Assert.That(atts.IsDeclared(0), Is.True, "flags shift with removal");
        }

        private static ArrayList Collect(Enumeration e)
        {
            ArrayList list = new ArrayList();
            while (e.HasMoreElements())
            {
                list.Add(e.NextElement());
            }
            return list;
        }
    }
}
