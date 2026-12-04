// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSNCName.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the NCName datatype</summary>
    public class XSNCName : XSName
    {
        private const string XS_NC_NAME = "xs:NCName";

        /// <summary>Initialises using the supplied String</summary>
        /// <param name="x">String to be stored</param>
        public XSNCName(string x) : base(x)
        {
        }

        /// <summary>Initialises to null</summary>
        public XSNCName() : this(null)
        {
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"xs:NCName" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_NC_NAME;
        }

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>"NCName" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "NCName";
        }

        /// <summary>
        /// Creates a new ResultSequence consisting of the extractable NCName within
        /// the supplied ResultSequence
        /// </summary>
        /// <param name="arg">The ResultSequence from which to extract the NCName</param>
        /// <returns>New ResultSequence consisting of the NCName supplied</returns>
        /// <exception cref="DynamicError"></exception>
        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
                return rs;

            AnyAtomicType aat = (AnyAtomicType) arg.First();
            string strValue = aat.String_value();

            if (!IsConstraintSatisfied(strValue)) {
                // invalid input
                DynamicError.Throw_type_error();
            }

            rs.Add(new XSNCName(strValue));

            return rs;
        }

        /*
        * Check if a string satisfies the constraints of NCName data type.
        */
        protected internal virtual bool IsConstraintSatisfied(string strValue)
        {

            bool isValidNCName = true;

            if (!XMLChar.IsValidNCName(strValue)) {
                isValidNCName = false;
            }

            return isValidNCName;
        }

        // isConstraintSatisfied
    }
}
