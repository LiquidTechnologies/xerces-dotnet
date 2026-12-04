// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSAnyURI.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>Represents a Universal Resource Identifier (URI) reference</summary>
    public class XSAnyURI : CtrType, CmpEq, CmpGt, CmpLt
    {
        private const string XS_ANY_URI = "xs:anyURI";

        private string _value;

        /// <summary>Arity 1 Constructor</summary>
        /// <param name="x">String representation of the URI</param>
        public XSAnyURI(string x)
        {
            _value = x;
        }

        /// <summary>Arity 0 Constructor. Initiates URI to null.</summary>
        public XSAnyURI() : this(null)
        {
        }

        /// <summary>Retrieve full type pathname of this datatype</summary>
        /// <returns>"xs:anyURI", the full type pathname of this datatype</returns>
        public override string String_type()
        {
            return XS_ANY_URI;
        }

        /// <summary>Retrieve type name of this datatype</summary>
        /// <returns>"anyURI", the type name of this datatype</returns>
        public override string Type_name()
        {
            return "anyURI";
        }

        /// <summary>
        /// Transforms and retrieves the URI value of this URI datatype in String
        /// format
        /// </summary>
        /// <returns>
        /// the URI value held by this instance of the URI datatype as a
        ///         String
        /// </returns>
        public override string String_value()
        {
            return _value;
        }

        /// <summary>
        /// Creation of a result sequence consisting of a URI from a previous result
        /// sequence.
        /// </summary>
        /// <param name="arg">previous result sequence</param>
        /// <exception cref="DynamicError"></exception>
        /// <returns>new result sequence consisting of the URI supplied</returns>
        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
                return rs;

            AnyType aat = arg.First();

            if (!(aat.String_type().Equals("xs:string", StringComparison.Ordinal)
                    || aat.String_type().Equals(XS_ANY_URI, StringComparison.Ordinal) || aat.String_type()
                    .Equals("xs:untypedAtomic", StringComparison.Ordinal))) {
                throw DynamicError.InvalidType();
            }

            rs.Add(new XSAnyURI(aat.String_value()));

            return rs;
        }

        /// <summary>
        /// Equality comparison between this and the supplied representation which
        /// must be of type xs:anyURI (or, by promotion of this, xs:string)
        /// </summary>
        /// <param name="arg">The representation to compare with</param>
        /// <returns>
        /// True if the two representation are of the same String. False
        ///         otherwise
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public virtual bool Eq(AnyType arg, DynamicContext context)
        {
            if (arg is XSAnyURI || arg is XSString) {
                if (_value != null && _value.Equals(arg.String_value(), StringComparison.Ordinal)) {
                    return true;
                }
            } else {
                throw DynamicError.Throw_type_error();
            }

            return false;
        }

        /// <summary>
        /// Greater than comparison between this and the supplied representation which
        /// must be of type xs:anyURI (or, by promotion of this, xs:string)
        /// </summary>
        public virtual bool Gt(AnyType arg, DynamicContext context)
        {
            if (!(arg is XSAnyURI || arg is XSString)) {
                throw DynamicError.Throw_type_error();
            }

            string anyURI = this.String_value();
            string compareToURI = arg.String_value();
            if (anyURI.CompareToOrdinal(compareToURI) > 0) {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Less than comparison between this and the supplied representation which
        /// must be of type xs:anyURI (or, by promotion of this, xs:string)
        /// </summary>
        public virtual bool Lt(AnyType arg, DynamicContext context)
        {
            if (!(arg is XSAnyURI || arg is XSString)) {
                throw DynamicError.Throw_type_error();
            }

            string anyURI = this.String_value();
            string compareToURI = arg.String_value();
            if (anyURI.CompareToOrdinal(compareToURI) < 0) {
                return true;
            }

            return false;
        }
    }
}
