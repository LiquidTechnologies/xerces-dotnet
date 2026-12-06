// PORT-HANDWRITTEN
// Runs the scd test programs of the Xerces-J XML Schema 1.1 branch (HasDefaultNamespace,
// HasTargetNamespace: Java classes with only a main, not run by Ant) and compares what they print
// with the Java output in Oracle/Scd (the merged XSD 1.1 Xerces-J, run from the xerces-j folder;
// docs/Xsd11JavaBaseline.md).

using System;
using System.IO;
using System.Text;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.Scd
{
    [TestFixture]
    [NonParallelizable]
    public class ScdProgramsTest
    {
        [Test]
        public void HasDefaultNamespace()
        {
            Check(nameof(HasDefaultNamespace), Scd.HasDefaultNamespace.RunMain);
        }

        [Test]
        public void HasTargetNamespace()
        {
            Check(nameof(HasTargetNamespace), Scd.HasTargetNamespace.RunMain);
        }

        private static void Check(string program, Action<string[]> main)
        {
            TextWriter stdout = Console.Out;
            StringWriter output = new StringWriter();
            Console.SetOut(output);
            try
            {
                main(new string[0]);
            }
            finally
            {
                Console.SetOut(stdout);
            }
            string expected = File.ReadAllText(Path.Combine(TestContext.CurrentContext.TestDirectory, "Oracle", "Scd", program + ".txt"), Encoding.UTF8);
            Assert.That(Lines(output.ToString()), Is.EqualTo(Lines(expected)));
        }

        private static string[] Lines(string text)
        {
            return text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
        }
    }
}
