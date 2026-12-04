// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSByte.java, xercesj/xpath20 commit be006f92).

using System;
using System.Numerics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    public class XSByte : XSShort
    {
        private const string XS_BYTE = "xs:byte";

        /// <summary>Initializes a representation of 0</summary>
        public XSByte() : this(new BigInteger(0))
        {
        }

        /// <summary>Initializes a representation of the supplied byte value</summary>
        /// <param name="x">Byte to be stored</param>
        public XSByte(BigInteger x) : base(x)
        {
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"xs:byte" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_BYTE;
        }

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>"byte" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "byte";
        }

        /// <summary>
        /// Creates a new ResultSequence consisting of the extractable 'byte' in the
        /// supplied ResultSequence
        /// </summary>
        /// <param name="arg">The ResultSequence from which the byte is to be extracted</param>
        /// <returns>New ResultSequence consisting of the 'byte' supplied</returns>
        /// <exception cref="DynamicError"></exception>
        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
                return rs;

            // the function conversion rules apply here too. Get the argument
            // and convert it's string value to a byte.
            AnyType aat = arg.First();

            try {
                BigInteger bigInt = JavaBigInteger.Parse(aat.String_value());

                // doing the range checking
                BigInteger min = new BigInteger(-128L);
                BigInteger max = new BigInteger(127L);

                if (bigInt.CompareTo(min) < 0 || bigInt.CompareTo(max) > 0) {
                   // invalid input
                   throw DynamicError.Cant_cast(null);
                }

                rs.Add(new XSByte(bigInt));

                return rs;
            } catch (FormatException) {
                throw DynamicError.Cant_cast(null);
            }
        }
    }
}
