// Ported to C# by Liquid Technologies from the CUP parser generator runtime
// (java_cup/runtime/Scanner.java, version 0.10k).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.JavaCup.Runtime
{
    /// <summary>
    /// Defines the Scanner interface, which CUP uses in the default
    /// implementation of <c>lr_parser.scan()</c>.  Integration
    /// of scanners implementing <c>Scanner</c> is facilitated.
    /// </summary>
    public interface Scanner
    {
        /// <summary>Return the next token, or <c>null</c> on end-of-file.</summary>
        Symbol Next_token();
    }
}
