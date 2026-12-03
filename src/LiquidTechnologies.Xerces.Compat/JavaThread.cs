/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System.Runtime.CompilerServices;
using System.Threading;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// The interrupt status of Java <c>java.lang.Thread</c>, for code that polls it
    /// (<c>Thread.currentThread()</c>, <c>isInterrupted()</c>, <c>Thread.interrupted()</c>,
    /// <c>interrupt()</c>). Only the flag is kept: <see cref="Interrupt"/> does not wake a thread
    /// blocked in I/O or a wait, as the JVM may do; callers that rely on that must check the flag.
    /// </summary>
    public sealed class JavaThread
    {
        private static readonly ConditionalWeakTable<Thread, JavaThread> Threads = new ConditionalWeakTable<Thread, JavaThread>();

        private volatile bool interrupted;

        private JavaThread()
        {
        }

        /// <summary>The object for the calling thread (Java <c>Thread.currentThread()</c>).</summary>
        public static JavaThread CurrentThread()
        {
            return Threads.GetValue(Thread.CurrentThread, t => new JavaThread());
        }

        /// <summary>Whether the thread has been interrupted; the flag is unchanged (Java <c>isInterrupted()</c>).</summary>
        public bool IsInterrupted()
        {
            return interrupted;
        }

        /// <summary>Sets the interrupt flag (Java <c>interrupt()</c>).</summary>
        public void Interrupt()
        {
            interrupted = true;
        }

        /// <summary>Returns and clears the calling thread's interrupt flag (Java <c>Thread.interrupted()</c>).</summary>
        public static bool Interrupted()
        {
            JavaThread t = CurrentThread();
            bool was = t.interrupted;
            t.interrupted = false;
            return was;
        }
    }
}
