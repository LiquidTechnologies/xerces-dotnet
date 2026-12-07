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
        private object? referent;
        private readonly ReferenceQueue? queue;
        private bool enqueued;

        /// <summary>Creates a reference with no queue.</summary>
        public SoftReference(object? referent)
            : this(referent, null)
        {
        }

        /// <summary>Creates a reference registered with a queue.</summary>
        public SoftReference(object? referent, ReferenceQueue? q)
        {
            this.referent = referent;
            queue = q;
        }

        /// <summary>The referent, or <c>null</c> once cleared (Java <c>get()</c>).</summary>
        public virtual object? Get()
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
        public virtual SoftReference? Poll()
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

    /// <summary>Java <c>java.lang.ref.Reference&lt;T&gt;</c> (the generic references).</summary>
    public abstract class Reference<T> where T : class
    {
        /// <summary>The referent, or <c>null</c> once cleared (Java <c>get()</c>).</summary>
        public abstract T? Get();

        /// <summary>Clears the referent (Java <c>clear()</c>).</summary>
        public abstract void Clear();
    }

    /// <summary>
    /// Java <c>java.lang.ref.WeakReference&lt;T&gt;</c> over a .NET weak reference. Named
    /// <c>JavaWeakReference</c> to avoid <see cref="System.WeakReference{T}"/>.
    /// </summary>
    public class JavaWeakReference<T> : Reference<T> where T : class
    {
        private readonly System.WeakReference<T> target;

        /// <summary>Creates a reference with no queue.</summary>
        public JavaWeakReference(T referent)
            : this(referent, null)
        {
        }

        /// <summary>
        /// Creates a reference registered with a queue: once the referent is collected,
        /// <see cref="ReferenceQueue{T}.Poll"/> returns this reference.
        /// </summary>
        public JavaWeakReference(T referent, ReferenceQueue<T>? q)
        {
            target = new System.WeakReference<T>(referent);
            if (q != null)
            {
                q.Register(this);
            }
        }

        /// <inheritdoc/>
        public override T? Get()
        {
            return target.TryGetTarget(out T t) ? t : null;
        }

        /// <inheritdoc/>
        public override void Clear()
        {
            target.SetTarget(null!); // PORT: System.WeakReference<T> has no clear; a null target is what Java's clear() leaves
        }
    }

    /// <summary>
    /// Java <c>java.lang.ref.SoftReference&lt;T&gt;</c>: like <see cref="SoftReference"/>, the
    /// referent is held strongly until <see cref="Clear"/> (.NET has no soft references).
    /// </summary>
    public class SoftReference<T> : Reference<T> where T : class
    {
        private T? referent;

        /// <summary>Creates a reference to <paramref name="referent"/>.</summary>
        public SoftReference(T? referent)
        {
            this.referent = referent;
        }

        /// <inheritdoc/>
        public override T? Get()
        {
            return referent;
        }

        /// <inheritdoc/>
        public override void Clear()
        {
            referent = null;
        }
    }

    /// <summary>
    /// Java <c>java.lang.ref.ReferenceQueue&lt;T&gt;</c> for <see cref="JavaWeakReference{T}"/>.
    /// .NET does not notify when a weak target is collected, so <see cref="Poll"/> looks for a
    /// registered reference whose target is gone (each is returned once).
    /// </summary>
    public class ReferenceQueue<T> where T : class
    {
        private readonly List<Reference<T>> registered = new List<Reference<T>>();
        private readonly object sync = new object();

        /// <summary>Removes and returns a reference whose referent was collected, or <c>null</c> (Java <c>poll()</c>).</summary>
        public virtual Reference<T>? Poll()
        {
            lock (sync)
            {
                for (int i = 0; i < registered.Count; i++)
                {
                    if (registered[i].Get() == null)
                    {
                        Reference<T> r = registered[i];
                        registered.RemoveAt(i);
                        return r;
                    }
                }
                return null;
            }
        }

        internal void Register(Reference<T> r)
        {
            lock (sync)
            {
                registered.Add(r);
            }
        }
    }
}
