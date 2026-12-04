// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/AnyType.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>Common base for every type</summary>
    public abstract class AnyType
    {
        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>Datatype's full pathname</returns>
        public abstract string String_type();

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>Datatype's name</returns>
        public abstract string String_value();
    }
}
