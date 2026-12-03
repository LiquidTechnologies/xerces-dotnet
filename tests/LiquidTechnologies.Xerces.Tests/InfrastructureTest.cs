using System.IO;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests
{
    /// <summary>
    /// Checks the test infrastructure itself (not part of the Xerces-J suite).
    /// </summary>
    [TestFixture]
    public class InfrastructureTest
    {
        [Test]
        public void TestDataIsCopiedWithJavaLayout()
        {
            Assert.That(File.Exists("data/personal.xml"), Is.True);
            Assert.That(File.Exists("tests/jaxp/data/personal-schema.xml"), Is.True);
            Assert.That(File.Exists("tests/xinclude/output/test01.xml"), Is.True);
        }

        [Test]
        public void TestDataKeepsUpstreamLineEndings()
        {
            byte[] bytes = File.ReadAllBytes("tests/xinclude/output/test01.xml");
            Assert.That(System.Array.IndexOf(bytes, (byte)'\r'), Is.EqualTo(-1),
                "Test data must be byte-identical to upstream (LF line endings).");
        }
    }
}
