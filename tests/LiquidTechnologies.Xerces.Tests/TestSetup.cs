using System;
using LiquidTechnologies.Xerces.Compat;
using NUnit.Framework;

// JUnit 3 runs each test method on a new instance of its TestCase, so the ported tests keep state in
// instance fields initialised by their declarations (e.g. DOMNormalizerTest's error list). NUnit's
// default is one instance per fixture; this gives the ported tests JUnit's lifecycle.
[assembly: FixtureLifeCycle(LifeCycle.InstancePerTestCase)]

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

        /// <summary>
        /// The ported dom tests load the sample parser wrapper by its Java class name
        /// (dom.wrappers.Xerces), as the samples executable registers it.
        /// </summary>
        [OneTimeSetUp]
        public void RegisterJavaClasses()
        {
            JavaClass.Register("dom.wrappers.Xerces", typeof(LiquidTechnologies.Samples.Dom.Wrappers.Xerces));
        }
    }
}
