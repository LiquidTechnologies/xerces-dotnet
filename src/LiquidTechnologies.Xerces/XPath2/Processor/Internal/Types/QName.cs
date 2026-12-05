/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Jesper Moller- bug 281159 - debugging convenience toString method 
 *     David Carver (STAR) - bug 288886 - add unit tests and fix fn:resolve-qname function
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *     Mukul Gandhi	- bug 360306 - improvements to "resolve-QName" function and xs:QName type implementation
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/QName.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of a QName datatype (name of a node)</summary>
    public class QName : CtrType, CmpEq
    {
        private const string XS_Q_NAME = "xs:QName";

        private string _namespace;

        private string _prefix;

        private string _local_part;

        private bool _expanded;

        /// <summary>Initialises using the supplied parameters</summary>
        /// <param name="prefix">Prefix of the node name</param>
        /// <param name="local_part">The node name itself</param>
        /// <param name="ns">The namespace this nodename belongs to</param>
        public QName(string prefix, string local_part, string ns) : this(prefix, local_part)
        {

            if (ns != null) {
                Set_namespace(ns);
            }
        }

        /// <summary>Initialises using the supplied parameters</summary>
        /// <param name="prefix">Prefix of the node name</param>
        /// <param name="local_part">The node name itself</param>
        public QName(string prefix, string local_part)
        {
            _prefix = prefix;
            _local_part = local_part;
            _expanded = false;
        }

        /// <summary>Initialises using only the node name (no prefix)</summary>
        /// <param name="local_part">The node name</param>
        public QName(string local_part) : this(null, local_part)
        {

            Set_namespace(null);
        }

        /// <summary>Initialises with a null prefix and null node name</summary>
        public QName() : this(null, null)
        {
        }

        /// <summary>Creates a new QName by parsing a String representation of the node name</summary>
        /// <param name="str">String representation of the name</param>
        /// <returns>null</returns>
        public static QName Parse_QName(string str)
        {
            int occurs = 0;

            char[] strChrArr = str.ToCharArray();
            for (int chrIndx = 0; chrIndx < strChrArr.Length; chrIndx++) {
              if (strChrArr[chrIndx] == ':') {
                 occurs += 1;
              }
            }

            if (occurs > 1) {
                return null;
            }

            string[] tokens = str.JavaSplit(":");

            if (tokens.Length == 1)
                return new QName(tokens[0]);

            if (tokens.Length == 2) {
                    return new QName(tokens[0], tokens[1]);
            }

            return null;
        }

        /// <summary>
        /// Creates a new ResultSequence consisting of the extractable QName in the
        /// supplied ResultSequence
        /// </summary>
        /// <param name="arg">The ResultSequence to extract from</param>
        /// <returns>New ResultSequence consisting of the QName supplied</returns>
        /// <exception cref="DynamicError"></exception>
        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
                DynamicError.Throw_type_error();

            AnyAtomicType aat = (AnyAtomicType) arg.First();

            if (!(aat is XSString) && !(aat is QName))
                DynamicError.Throw_type_error();

            string sarg = aat.String_value();

            QName qname = Parse_QName(sarg);
            if (qname == null)
                return null;
            rs.Add(qname);

            return rs;
        }

        /// <summary>
        /// Retrieves a String representation of the node name. This method is
        /// functionally identical to string()
        /// </summary>
        /// <returns>String representation of the node name</returns>
        public override string String_value()
        {
            return String();
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"xs:QName" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_Q_NAME;
        }

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>"QName" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "QName";
        }

        /// <summary>
        /// Retrieves a String representation of the node name. This method is
        /// functionally identical to string_value()
        /// </summary>
        /// <returns>String representation of the node name</returns>
        public virtual string String()
        {
            string res = "";

            if (_prefix != null) {
                res = _prefix + ":";
            }

            res += _local_part;
            return res;
        }

        /// <summary>
        /// Retrieves the full pathname including the namespace. This method must not
        /// be called if a namespace does exist for this node
        /// </summary>
        /// <returns>Full pathname including namespace</returns>
        public virtual string Expanded_name()
        {
            // assert _expanded;
            // if(!_expanded)
            // return null;

            string e = "";
            if (_namespace != null)
                e += _namespace + ":";

            return e + _local_part;
        }

        /// <summary>Retrieves the prefix of the node's pathname</summary>
        /// <returns>Prefix of the node's pathname</returns>
        public virtual string Prefix()
        {
            return _prefix;
        }

        /// <summary>Sets the namespace for this node</summary>
        /// <param name="n">Namespace this node belongs in</param>
        public virtual void Set_namespace(string n)
        {
            _namespace = n;
            _expanded = true;
        }

        /// <summary>
        /// Retrieves the namespace that this node belongs in. This method must not
        /// be called if the node does not belong in a namespace
        /// </summary>
        /// <returns>Namespace that this node belongs in</returns>
        public virtual string Namespace()
        {
            // assert _expanded;
            return _namespace;
        }

        /// <summary>Retrieves the node's name</summary>
        /// <returns>Node's name</returns>
        public virtual string Local()
        {
            return _local_part;
        }

        /// <summary>Check for whether a namespace has been defined for this node</summary>
        /// <returns>True if a namespace has been defined for node. False otherwise</returns>
        public virtual bool Expanded()
        {
            return _expanded;
        }

        /// <summary>Equality comparison between this QName and a supplied QName</summary>
        /// <param name="obj">The object to compare with. Should be of type QName</param>
        /// <returns>True if the two represent the same node. False otherwise</returns>
        public override bool Equals(object obj)
        {

            // make sure we are comparing a qname
            if (!(obj is QName))
                return false;

            QName arg = (QName) obj;

            // if they aren't expanded... we can't compare them
            /*if (!_expanded || !arg.expanded()) {
                assert false; // XXX not stricly necessary
                return false;
            } */

            // two cases: null == null, or .equals(other)
            string argn = arg.Namespace();
            if (_namespace != null) {
                if (!_namespace.Equals(argn, StringComparison.Ordinal))
                    return false;
            } else {
                if (argn != null)
                    return false;
            }

            string argl = arg.Local();
            // XXX local part should always be non null ?
            if (_local_part != null) {
                if (!_local_part.Equals(argl, StringComparison.Ordinal))
                    return false;
            } else {
                if (argl != null)
                    return false;
            }

            return true;
        }

        /// <summary>Calculates the hashcode for the full pathname</summary>
        /// <returns>The hashcode for the full pathname</returns>
        public override int GetHashCode()
        {
            int @namespace = 3;
            int local = 4;
            int result = 0;

            // assert expanded();

            if (_namespace != null)
                @namespace = _namespace.JavaHashCode();
            if (_local_part != null)
                local = _local_part.JavaHashCode();

            result = @namespace;
            result ^= (2 * local);

            if (_expanded)
                result ^= (result + 1);

            return result;
        }

        /// <summary>Equality comparison between this QName and the supplied QName</summary>
        /// <param name="arg">The QName to compare with</param>
        /// <returns>True if the two represent the same node. False otherwise</returns>
        /// <exception cref="DynamicError"></exception>
        public virtual bool Eq(AnyType arg, DynamicContext context)
        {
            QName val = (QName) NumericType.Get_single_type(arg, typeof(QName));
            string nsUri = context.Resolve_prefix(val._prefix);
            if (nsUri != null) {
               val._namespace = nsUri;
            }
            return Equals(val);
        }

        public override string ToString()
        {
            return String();
        }
    }
}
