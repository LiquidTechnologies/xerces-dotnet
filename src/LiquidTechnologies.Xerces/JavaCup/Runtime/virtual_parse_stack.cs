// Ported to C# by Liquid Technologies from the CUP parser generator runtime
// (java_cup/runtime/virtual_parse_stack.java, version 0.10k).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.JavaCup.Runtime
{
    /// <summary>
    /// This class implements a temporary or "virtual" parse stack that
    ///  replaces the top portion of the actual parse stack (the part that
    ///  has been changed by some set of operations) while maintaining its
    ///  original contents.  This data structure is used when the parse needs
    ///  to "parse ahead" to determine if a given error recovery attempt will
    ///  allow the parse to continue far enough to consider it successful.  Once
    ///  success or failure of parse ahead is determined the system then
    ///  reverts to the original parse stack (which has not actually been
    ///  modified).  Since parse ahead does not execute actions, only parse
    ///  state is maintained on the virtual stack, not full Symbol objects.
    /// </summary>
    /// <seealso cref="LiquidTechnologies.JavaCup.Runtime.lr_parser"/>
    public class virtual_parse_stack
    {
        /*-----------------------------------------------------------*/
        /*--- Constructor(s) ----------------------------------------*/
        /*-----------------------------------------------------------*/
        /// <summary>Constructor to build a virtual stack out of a real stack.</summary>
        public virtual_parse_stack(JavaStack shadowing_stack)
        {
              /* sanity check */
              if (shadowing_stack == null)
            throw new Exception(
              "Internal parser error: attempt to create null virtual stack");

              /* set up our internals */
              real_stack = shadowing_stack;
              vstack     = new JavaStack();
              real_next  = 0;

              /* get one element onto the virtual portion of the stack */
              Get_from_real();
        }

        /*-----------------------------------------------------------*/
        /*--- (Access to) Instance Variables ------------------------*/
        /*-----------------------------------------------------------*/
        /// <summary>
        /// The real stack that we shadow.  This is accessed when we move off
        ///  the bottom of the virtual portion of the stack, but is always left
        ///  unmodified.
        /// </summary>
        protected internal JavaStack real_stack;

        /*. . . . . . . . . . . . . . . . . . . . . . . . . . . . . .*/
        /// <summary>
        /// Top of stack indicator for where we leave off in the real stack.
        ///  This is measured from top of stack, so 0 would indicate that no
        ///  elements have been "moved" from the real to virtual stack.
        /// </summary>
        protected internal int real_next;

        /*. . . . . . . . . . . . . . . . . . . . . . . . . . . . . .*/
        /// <summary>
        /// The virtual top portion of the stack.  This stack contains Integer
        ///  objects with state numbers.  This stack shadows the top portion
        ///  of the real stack within the area that has been modified (via operations
        ///  on the virtual stack).  When this portion of the stack becomes empty we
        ///  transfer elements from the underlying stack onto this stack.
        /// </summary>
        protected internal JavaStack vstack;

        /*-----------------------------------------------------------*/
        /*--- General Methods ---------------------------------------*/
        /*-----------------------------------------------------------*/
        /// <summary>
        /// Transfer an element from the real to the virtual stack.  This assumes
        ///  that the virtual stack is currently empty.
        /// </summary>
        protected internal virtual void Get_from_real()
        {
            Symbol stack_sym;

            /* don't transfer if the real stack is empty */
            if (real_next >= real_stack.Count) return;

            /* get a copy of the first Symbol we have not transfered */
            stack_sym = (Symbol)real_stack[real_stack.Count-1-real_next];

            /* record the transfer */
            real_next++;

            /* put the state number from the Symbol onto the virtual stack */
            vstack.Push(new int?(stack_sym.parse_state));
        }

        /*. . . . . . . . . . . . . . . . . . . . . . . . . . . . . .*/
        /// <summary>Indicate whether the stack is empty.</summary>
        public virtual bool Empty()
        {
             /* if vstack is empty then we were unable to transfer onto it and
            the whole thing is empty. */
             return vstack.Empty();
        }

        /*. . . . . . . . . . . . . . . . . . . . . . . . . . . . . .*/
        /// <summary>Return value on the top of the stack (without popping it).</summary>
        public virtual int Top()
        {
              if (vstack.Empty())
            throw new Exception(
                  "Internal parser error: top() called on empty virtual stack");

              return ((int?)vstack.Peek()).Value;
        }

        /*. . . . . . . . . . . . . . . . . . . . . . . . . . . . . .*/
        /// <summary>Pop the stack.</summary>
        public virtual void Pop()
        {
              if (vstack.Empty())
            throw new Exception(
                  "Internal parser error: pop from empty virtual stack");

              /* pop it */
              vstack.Pop();

              /* if we are now empty transfer an element (if there is one) */
              if (vstack.Empty())
                Get_from_real();
        }

        /*. . . . . . . . . . . . . . . . . . . . . . . . . . . . . .*/
        /// <summary>Push a state number onto the stack.</summary>
        public virtual void Push(int state_num)
        {
            vstack.Push(new int?(state_num));
        }

        /*-----------------------------------------------------------*/
    }
}
