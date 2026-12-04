/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: runs thread.Test as Xerces-J's build.xml does (target test, run-smoke-test).

using System;
using System.IO;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.Thread
{
    /// <summary>
    /// The two <c>thread.Test</c> runs of Xerces-J's <c>ant test</c>: 20 threads for 10 seconds over
    /// <c>data/personal-schema.xml</c>, with the DOM parser (each document is then normalized with
    /// schema validation) and with the SAX parser. A run passes when it ends with status 0: every
    /// thread's checksum matched the single-threaded parse.
    /// </summary>
    [TestFixture]
    [NonParallelizable] // 20 threads each, for 10 seconds
    public class ThreadStressTest
    {
        [Test]
        public void Dom()
        {
            Run("-dom", "-threads", "20", "-time", "10", "data/personal-schema.xml");
        }

        [Test]
        public void Sax()
        {
            Run("-threads", "20", "-time", "10", "data/personal-schema.xml");
        }

        private static void Run(params string[] args)
        {
            TextWriter savedOut = Console.Out;
            TextWriter savedErr = Console.Error;
            var output = new StringWriter();
            var error = new StringWriter();
            int status;
            try
            {
                // Console.SetOut/SetError make synchronized writers, as the worker threads need
                Console.SetOut(output);
                Console.SetError(error);
                status = Test.RunMain(args);
            }
            finally
            {
                Console.SetOut(savedOut);
                Console.SetError(savedErr);
            }
            TestContext.Out.WriteLine(output.ToString());
            Assert.That(status, Is.EqualTo(0), "thread.Test failed with exit code " + status + "\n" + error);
            Assert.That(error.ToString(), Is.Empty);
        }
    }
}
