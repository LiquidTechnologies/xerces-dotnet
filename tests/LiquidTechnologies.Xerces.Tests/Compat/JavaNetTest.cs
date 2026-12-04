/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

// PORT-HANDWRITTEN: tests for the Compat java.net shims (no Java original).

using System;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.Compat
{
    /// <summary><see cref="JavaUrl"/> and <see cref="URLConnection"/> behave like Java's.</summary>
    public class JavaNetTest
    {
        [Test]
        public void NewUrlThrowsAnIOException()
        {
            // Java: new URL("名前空間URI") throws MalformedURLException ("no protocol"), an IOException
            Assert.That(() => JavaUrl.NewUrl("名前空間URI"), Throws.InstanceOf<MalformedURLException>());
            Assert.That(() => JavaUrl.NewUrl("relative/path.xsd"), Throws.InstanceOf<IOException>());
            Assert.That(JavaUrl.NewUrl("http://example.org/a.xsd").Host, Is.EqualTo("example.org"));
        }

        [Test]
        public void DirectoryReadsAsItsListing()
        {
            // Java FileURLConnection: a directory reads as its sorted entry names, one per line
            string dir = Path.Combine(Path.GetTempPath(), "JavaNetTest-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            try
            {
                File.WriteAllText(Path.Combine(dir, "b.xml"), "<b/>");
                File.WriteAllText(Path.Combine(dir, "a.xml"), "<a/>");
                Directory.CreateDirectory(Path.Combine(dir, "c"));
                using (Stream s = new Uri(dir + Path.DirectorySeparatorChar).OpenStream())
                using (var r = new StreamReader(s, Encoding.UTF8))
                {
                    Assert.That(r.ReadToEnd(), Is.EqualTo("a.xml\nb.xml\nc\n"));
                }
            }
            finally
            {
                Directory.Delete(dir, true);
            }
        }
    }
}
