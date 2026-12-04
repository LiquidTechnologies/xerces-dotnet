/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

// PORT-HANDWRITTEN: tests for the Compat JavaHashMap (no Java original).

using System.Collections;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.Compat
{
    /// <summary>
    /// <see cref="JavaHashMap"/> enumerates in Java <c>HashMap</c>'s order. The expected strings were
    /// printed by Java 8+ for the same operations on a <c>java.util.HashMap</c>.
    /// </summary>
    public class JavaHashMapTest
    {
        private static string Keys(IEnumerable keys)
        {
            var b = new StringBuilder();
            foreach (object k in keys)
            {
                b.Append(k).Append(',');
            }
            return b.ToString();
        }

        private static string Entries(Hashtable map)
        {
            var b = new StringBuilder();
            foreach (DictionaryEntry e in map)
            {
                b.Append(e.Key).Append(',');
            }
            return b.ToString();
        }

        [Test]
        public void IteratesInJavaOrder()
        {
            Hashtable m = new JavaHashMap();
            for (int i = 0; i < 30; i++)
            {
                m["notation" + i] = i;
            }
            m.Remove("notation7");
            m["notation7"] = 7;
            m["Aa"] = 1;
            m["BB"] = 2; // same Java hash as "Aa": insertion order within the bucket
            const string expected = "notation9,Aa,BB,notation8,notation7,notation6,notation5,notation18,notation4,"
                + "notation17,notation3,notation2,notation19,notation14,notation13,notation16,notation15,notation10,"
                + "notation12,notation11,notation1,notation0,notation29,notation28,notation25,notation24,notation27,"
                + "notation26,notation21,notation20,notation23,notation22,";
            Assert.That(Entries(m), Is.EqualTo(expected));
            Assert.That(Keys(m.Keys), Is.EqualTo(expected));
            // the converted code iterates with ToIterator() over IEnumerable
            var b = new StringBuilder();
            for (Iterator it = m.ToIterator(); it.HasNext();)
            {
                b.Append(((DictionaryEntry)it.Next()).Key).Append(',');
            }
            Assert.That(b.ToString(), Is.EqualTo(expected));

            // clear() keeps the grown table
            m.Clear();
            m["zeta"] = 1;
            m["alpha"] = 2;
            m["gif"] = 3;
            m["jpeg"] = 4;
            Assert.That(Entries(m), Is.EqualTo("gif,alpha,jpeg,zeta,"));
            Assert.That(m["gif"], Is.EqualTo(3));
            Assert.That(m.Count, Is.EqualTo(4));
        }
    }
}
