// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/AttrType.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the AttributeType datatype</summary>
    public class AttrType : NodeType
    {
        private const string ATTRIBUTE = "attribute";

        private Attr _value;

        // constructor only usefull for string_type()
        // XXX needs to be fixed in future
        /// <summary>Initialises to null</summary>
        public AttrType() : this(null)
        {
        }

        /// <summary>Initialises according to the supplied parameters</summary>
        /// <param name="v">The attribute being represented</param>
        public AttrType(Attr v) : base(v)
        {

            _value = v;
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"attribute" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return ATTRIBUTE;
        }

        /// <summary>Retrieves a String representation of the attribute being stored</summary>
        /// <returns>String representation of the attribute being stored</returns>
        public override string String_value()
        {
            return _value.Value;
        }

        /// <summary>
        /// Creates a new ResultSequence consisting of the typed value of an
        /// attribute node.
        /// </summary>
        /// <returns>New ResultSequence consisting of the typed-value sequence.</returns>
        public override ResultSequence Typed_value()
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (!(_value is PSVIAttrNSImpl)) {
                rs.Add(new XSUntypedAtomic(String_value()));
            }
            else {
                PSVIAttrNSImpl typeInfo = (PSVIAttrNSImpl) _value;

                XSTypeDefinition typeDef = typeInfo.TypeDefinition;
                if (typeDef != null) {
                   rs = GetXDMTypedValue(typeDef, typeInfo.ItemValueTypes);
                }
                else {
                   rs.Add(new XSUntypedAtomic(String_value()));
                }
            }

            return rs;
        }

        /// <summary>Retrieves the name of the node</summary>
        /// <returns>Name of the node</returns>
        public override QName Node_name()
        {
            QName name = new QName(_value.Prefix, _value.LocalName,
                    _value.NamespaceURI);

            return name;
        }

        /// <summary>Checks if the current node is of type ID</summary>
        public override bool IsID
        {
            get
            {
                return IsAttrType(SCHEMA_TYPE_ID);
            }
        }

        public override bool IsIDREF
        {
            get
            {
                return IsAttrType(SCHEMA_TYPE_IDREF);
            }
        }

        protected internal virtual bool IsAttrType(string typeName)
        {
            if (_value.OwnerDocument.IsSupported("Core", "3.0")) {
                return TypeInfo(typeName);
            }
            return false;
        }

        private bool TypeInfo(string typeName)
        {
            TypeInfo typeInfo = _value.SchemaTypeInfo;
            return IsType(typeInfo, typeName);
        }
    }
}
