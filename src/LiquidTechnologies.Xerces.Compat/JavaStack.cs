/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Collections;
using System.Collections.Generic;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Java <c>java.util.Stack</c> (raw): a <c>Vector</c> with push/pop at the end. Unlike
    /// <see cref="Stack"/>, it is indexable and index 0 is the bottom of the stack, as in Java.
    /// </summary>
    public class JavaStack : ArrayList
    {
        /// <summary>Java <c>push</c>: adds the item at the top and returns it.</summary>
        public object? Push(object? item)
        {
            Add(item);
            return item;
        }

        /// <summary>Java <c>pop</c>: removes and returns the top item.</summary>
        /// <exception cref="InvalidOperationException">if the stack is empty (Java <c>EmptyStackException</c>).</exception>
        public object? Pop()
        {
            object? item = Peek();
            RemoveAt(Count - 1);
            return item;
        }

        /// <summary>Java <c>peek</c>: the top item.</summary>
        /// <exception cref="InvalidOperationException">if the stack is empty (Java <c>EmptyStackException</c>).</exception>
        public object? Peek()
        {
            if (Count == 0)
            {
                throw new InvalidOperationException("Stack empty");
            }
            return this[Count - 1];
        }

        /// <summary>Java <c>empty</c>.</summary>
        public bool Empty()
        {
            return Count == 0;
        }
    }

    /// <summary>Java <c>java.util.Stack&lt;T&gt;</c>: see <see cref="JavaStack"/>.</summary>
    public class JavaStack<T> : List<T>
    {
        /// <summary>Java <c>push</c>: adds the item at the top and returns it.</summary>
        public T Push(T item)
        {
            Add(item);
            return item;
        }

        /// <summary>Java <c>pop</c>: removes and returns the top item.</summary>
        /// <exception cref="InvalidOperationException">if the stack is empty (Java <c>EmptyStackException</c>).</exception>
        public T Pop()
        {
            T item = Peek();
            RemoveAt(Count - 1);
            return item;
        }

        /// <summary>Java <c>peek</c>: the top item.</summary>
        /// <exception cref="InvalidOperationException">if the stack is empty (Java <c>EmptyStackException</c>).</exception>
        public T Peek()
        {
            if (Count == 0)
            {
                throw new InvalidOperationException("Stack empty");
            }
            return this[Count - 1];
        }

        /// <summary>Java <c>empty</c>.</summary>
        public bool Empty()
        {
            return Count == 0;
        }
    }
}
