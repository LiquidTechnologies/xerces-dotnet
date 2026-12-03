/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System.Collections.Generic;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Java <c>java.lang.ref.SoftReference</c>. .NET has no soft references (cleared only under
    /// memory pressure), so the referent is held strongly until <see cref="Clear"/> is called. The
    /// JVM is also allowed to keep soft references until it runs out of memory, so this is a valid
    /// (if conservative) implementation: Xerces' soft-reference caches simply never shrink by
    /// themselves.
    /// </summary>
    public class SoftReference
    {
        private object referent;
        private readonly ReferenceQueue queue;
        private bool enqueued;

        /// <summary>Creates a reference with no queue.</summary>
        public SoftReference(object referent)
            : this(referent, null)
        {
        }

        /// <summary>Creates a reference registered with a queue.</summary>
        public SoftReference(object referent, ReferenceQueue q)
        {
            this.referent = referent;
            queue = q;
        }

        /// <summary>The referent, or <c>null</c> once cleared (Java <c>get()</c>).</summary>
        public virtual object Get()
        {
            return referent;
        }

        /// <summary>Clears the referent without enqueuing (Java <c>clear()</c>).</summary>
        public virtual void Clear()
        {
            referent = null;
        }

        /// <summary>Whether the reference has been enqueued (Java <c>isEnqueued()</c>).</summary>
        public virtual bool IsEnqueued => enqueued;

        /// <summary>Clears the referent and adds the reference to its queue (Java <c>enqueue()</c>).</summary>
        public virtual bool Enqueue()
        {
            referent = null;
            if (queue == null || enqueued)
            {
                return false;
            }
            enqueued = true;
            queue.Add(this);
            return true;
        }
    }

    /// <summary>
    /// Java <c>java.lang.ref.ReferenceQueue</c>. With strongly held <see cref="SoftReference"/>s
    /// only explicitly enqueued references appear here.
    /// </summary>
    public class ReferenceQueue
    {
        private readonly Queue<SoftReference> items = new Queue<SoftReference>();
        private readonly object sync = new object();

        /// <summary>Removes and returns the next enqueued reference, or <c>null</c> (Java <c>poll()</c>).</summary>
        public virtual SoftReference Poll()
        {
            lock (sync)
            {
                return items.Count == 0 ? null : items.Dequeue();
            }
        }

        internal void Add(SoftReference r)
        {
            lock (sync)
            {
                items.Enqueue(r);
            }
        }
    }
}
