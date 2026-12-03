using System;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests
{
    /// <summary>
    /// Assembly-wide test setup. The ported Xerces-J tests open data files with paths relative to
    /// the repository root (e.g. "tests/jaxp/data/personal-schema.xml"). The test data is copied to
    /// the output directory with that layout, so the current directory is set to the output directory.
    /// </summary>
    [SetUpFixture]
    public sealed class TestSetup
    {
        [OneTimeSetUp]
        public void SetCurrentDirectory()
        {
            Environment.CurrentDirectory = TestContext.CurrentContext.TestDirectory;
        }
    }
}
