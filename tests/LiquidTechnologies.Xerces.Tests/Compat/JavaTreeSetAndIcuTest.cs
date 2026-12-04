using System;
using System.Collections;
using System.Linq;
using LiquidTechnologies.Xerces.Compat;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.Compat
{
    /// <summary>
    /// <see cref="TreeSet"/> and the ICU4J shims (<see cref="UCharacter"/>, <see cref="UTF16"/>,
    /// <see cref="Normalizer"/>) that the XPath 2.0 engine uses (not part of the Xerces-J suite).
    /// </summary>
    [TestFixture]
    public class JavaTreeSetAndIcuTest
    {
        private sealed class ByLength : Comparator
        {
            public int Compare(object o1, object o2) => ((string)o1).Length - ((string)o2).Length;
        }

        [Test]
        public void TreeSetOrdersAndRemovesDuplicatesByComparator()
        {
            var set = new TreeSet(new ByLength());
            Assert.That(set.Add("ccc"), Is.True);
            Assert.That(set.Add("a"), Is.True);
            Assert.That(set.Add("bb"), Is.True);
            Assert.That(set.Add("x"), Is.False); // same length as "a": already present
            Assert.That(set.Cast<string>(), Is.EqualTo(new[] { "a", "bb", "ccc" }));
            Assert.That(set.Remove("zz"), Is.True); // removes "bb"
            Assert.That(set.Contains("bb"), Is.False);
            Assert.That(set.Count, Is.EqualTo(2));
            Assert.That(set.First(), Is.EqualTo("a"));
            Assert.That(set.Last(), Is.EqualTo("ccc"));
        }

        [Test]
        public void TreeSetNaturalOrderIsOrdinalForStrings()
        {
            var set = new TreeSet();
            foreach (string s in new[] { "b", "a", "B", "é", "A" })
            {
                set.Add(s);
            }
            Assert.That(set.Cast<string>(), Is.EqualTo(new[] { "A", "B", "a", "b", "é" }));
            Assert.That(() => new TreeSet().First(), Throws.InvalidOperationException);
        }

        [Test]
        public void CollectionAddExtension()
        {
            ICollection list = new ArrayList();
            Assert.That(list.Add("x"), Is.True);
            Assert.That(list.Count, Is.EqualTo(1));
            ICollection set = new TreeSet();
            Assert.That(set.Add("x"), Is.True);
            Assert.That(set.Add("x"), Is.False);
            Assert.That(() => ((ICollection)new Hashtable()).Add("x"), Throws.InstanceOf<NotSupportedException>());
        }

        [Test]
        public void CodePoints()
        {
            Assert.That(UCharacter.ToChars(0x41), Is.EqualTo(new[] { 'A' }));
            Assert.That(new string(UCharacter.ToChars(0x1D11E)), Is.EqualTo("\U0001D11E"));
            Assert.That(() => UCharacter.ToChars(0x110000), Throws.ArgumentException);
            Assert.That(UCharacter.ToCodePoint('\uD834', '\uDD1E'), Is.EqualTo(0x1D11E));
            Assert.That(UCharacter.IsHighSurrogate('\uD834') && UCharacter.IsLowSurrogate('\uDD1E'), Is.True);
            Assert.That(UCharacter.CodePointCount("a\U0001D11Eb\uD800", 0, 5), Is.EqualTo(4));
            Assert.That(UCharacter.CodePointCount("a\U0001D11Eb", 2, 4), Is.EqualTo(2)); // starts on a low surrogate
            Assert.That(UTF16.CountCodePoint("\U0001D11E\U0001D11E"), Is.EqualTo(2));
            Assert.That(UTF16.CountCodePoint(null), Is.EqualTo(0));
            Assert.That(UTF16.NewString(new[] { 0x48, 0x1D11E, 0x69 }, 0, 3), Is.EqualTo("H\U0001D11Ei"));
        }

        [Test]
        public void Normalize()
        {
            Assert.That(Normalizer.Normalize("é", Normalizer.NFC), Is.EqualTo("é"));
            Assert.That(Normalizer.Normalize("é", Normalizer.NFD), Is.EqualTo("é"));
            Assert.That(Normalizer.Normalize("ﬁ", Normalizer.NFKC), Is.EqualTo("fi"));
            Assert.That(Normalizer.Normalize("ẛ̣", Normalizer.NFKD), Is.EqualTo("ṩ"));
        }
    }
}
