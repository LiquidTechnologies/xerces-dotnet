// Ported to C# by Liquid Technologies from the CUP parser generator runtime
// (java_cup/runtime/Symbol.java, version 0.10k).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.JavaCup.Runtime
{
    /// <summary>
    /// Defines the Symbol class, which is used to represent all terminals
    /// and nonterminals while parsing.  The lexer should pass CUP Symbols
    /// and CUP returns a Symbol.
    /// </summary>
    public class Symbol
    {
        /// <summary>
        /// ****************************
        /// Constructor for l,r values
        /// *****************************
        /// </summary>
        public Symbol(int id, int l, int r, object o) : this(id)
        {

            left = l;
            right = r;
            value = o;
        }

        /// <summary>
        /// ****************************
        /// Constructor for no l,r values
        /// ******************************
        /// </summary>
        public Symbol(int id, object o) : this(id, -1, -1, o)
        {
        }

        /// <summary>
        /// **************************
        /// Constructor for no value
        /// *************************
        /// </summary>
        public Symbol(int id, int l, int r) : this(id, l, r, null)
        {
        }

        /// <summary>
        /// ********************************
        /// Constructor for no value or l,r
        /// *********************************
        /// </summary>
        public Symbol(int sym_num) : this(sym_num, -1)
        {

            left = -1;
            right = -1;
            value = null;
        }

        /// <summary>
        /// ********************************
        /// Constructor to give a start state
        /// *********************************
        /// </summary>
        internal Symbol(int sym_num, int state)
        {
            sym = sym_num;
            parse_state = state;
        }

        /*. . . . . . . . . . . . . . . . . . . . . . . . . . . . . .*/
        /// <summary>The symbol number of the terminal or non terminal being represented</summary>
        public int sym;

        /*. . . . . . . . . . . . . . . . . . . . . . . . . . . . . .*/
        /// <summary>
        /// The parse state to be recorded on the parse stack with this symbol.
        ///  This field is for the convenience of the parser and shouldn't be
        ///  modified except by the parser.
        /// </summary>
        public int parse_state;

        /// <summary>
        /// This allows us to catch some errors caused by scanners recycling
        ///  symbols.  For the use of the parser only. [CSA, 23-Jul-1999]
        /// </summary>
        internal bool used_by_parser = false;

        /// <summary>
        /// ****************************
        /// The data passed to parser
        /// *****************************
        /// </summary>
        public int left, right;

        public object value;

        /// <summary>
        /// **************************
        /// Printing this token out. (Override for pretty-print).
        /// **************************
        /// </summary>
        public override string ToString()
        {
            return "#"+sym;
        }
    }
}
