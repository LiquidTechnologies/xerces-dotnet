// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/DocType.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.XPath2.Processor;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the DocumentType datatype</summary>
    public class DocType : NodeType
    {
        private const string DOCUMENT = "document";

        private Document _value;

        private string _string_value;

        /// <summary>Initialises according to the supplied parameters</summary>
        /// <param name="v">The document being represented</param>
        public DocType(Document v) : base(v)
        {

            _value = v;
            _string_value = null;
        }

        /// <summary>Retrieves the actual document being represented</summary>
        /// <returns>Actual document being represented</returns>
        public virtual Document Value()
        {
            return _value;
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"document" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return DOCUMENT;
        }

        /// <summary>Retrieves a String representation of the document being stored</summary>
        /// <returns>String representation of the document being stored</returns>
        public override string String_value()
        {
            // XXX caching
            if (_string_value == null)
                _string_value = ElementType.Textnode_strings(_value);

            return _string_value;
        }

        /// <summary>Creates a new ResultSequence consisting of the document being stored</summary>
        /// <returns>New ResultSequence consisting of the document being stored</returns>
        public override ResultSequence Typed_value()
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            // XXX no psvi
            rs.Add(new XSUntypedAtomic(String_value()));

            return rs;
        }

        /// <summary>Retrieves the name of the node</summary>
        /// <returns>QName representation of the name of the node</returns>
        public override QName Node_name()
        {
            return null;
        }

        public override bool IsID
        {
            get
            {
                // TODO Auto-generated method stub
                return false;
            }
        }

        public override bool IsIDREF
        {
            get
            {
                return false;
            }
        }
    }
}
