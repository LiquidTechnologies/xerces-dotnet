/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Collections;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// <c>java.util.ListIterator</c>: an <see cref="Iterator"/> that also moves backwards.
    /// </summary>
    public interface ListIterator : Iterator
    {
        /// <summary>Returns <c>true</c> if there is an element before the cursor.</summary>
        bool HasPrevious();

        /// <summary>Returns the element before the cursor and moves the cursor back.</summary>
        object? Previous();

        /// <summary>The index of the element <see cref="Iterator.Next"/> would return.</summary>
        int NextIndex();

        /// <summary>The index of the element <see cref="Previous"/> would return.</summary>
        int PreviousIndex();

        /// <summary>Replaces the last element returned (optional operation).</summary>
        void Set(object? o);

        /// <summary>Inserts an element at the cursor (optional operation).</summary>
        void Add(object? o);
    }

    /// <summary><c>java.util.Comparator</c> (raw).</summary>
    public interface Comparator
    {
        /// <summary>Negative, zero or positive as <paramref name="o1"/> is less than, equal to or greater than <paramref name="o2"/>.</summary>
        int Compare(object? o1, object? o2);
    }

    /// <summary>
    /// <c>java.util.Map.Entry</c>, for classes that implement it. Code that only reads entries of a
    /// .NET dictionary uses <see cref="DictionaryEntry"/>.
    /// </summary>
    public interface MapEntry
    {
        /// <summary>Java <c>getKey()</c>.</summary>
        object? Key { get; }

        /// <summary>Java <c>getValue()</c>.</summary>
        object? Value { get; }

        /// <summary>Java <c>setValue(Object)</c>: returns the old value (optional operation).</summary>
        object? SetValue(object? value);
    }

    /// <summary>
    /// <c>java.util.AbstractList</c> (raw): a read-only <see cref="IList"/> built on
    /// <see cref="Get"/> and <see cref="Size"/>. As in Java, modification throws unless a subclass
    /// overrides it, and <see cref="Equals(object)"/>/<see cref="GetHashCode"/> compare elements.
    /// </summary>
    public abstract class AbstractList : IList
    {
        /// <summary>Java <c>get(int)</c>.</summary>
        public abstract object? Get(int index);

        /// <summary>Java <c>size()</c>.</summary>
        public abstract int Size();

        /// <summary>Java <c>contains(Object)</c>.</summary>
        public virtual bool Contains(object? o)
        {
            return IndexOf(o) >= 0;
        }

        /// <summary>Java <c>indexOf(Object)</c>.</summary>
        public virtual int IndexOf(object? o)
        {
            int n = Size();
            for (int i = 0; i < n; i++)
            {
                if (object.Equals(o, Get(i)))
                {
                    return i;
                }
            }
            return -1;
        }

        /// <summary>Java <c>lastIndexOf(Object)</c>.</summary>
        public virtual int LastIndexOf(object? o)
        {
            for (int i = Size() - 1; i >= 0; i--)
            {
                if (object.Equals(o, Get(i)))
                {
                    return i;
                }
            }
            return -1;
        }

        /// <summary>Java <c>isEmpty()</c>.</summary>
        public virtual bool JavaIsEmpty()
        {
            return Size() == 0;
        }

        /// <summary>Java <c>toArray()</c>.</summary>
        public virtual object?[] ToArray()
        {
            object?[] a = new object?[Size()];
            for (int i = 0; i < a.Length; i++)
            {
                a[i] = Get(i);
            }
            return a;
        }

        /// <summary>
        /// Java <c>toArray(Object[])</c>: fills <paramref name="a"/> if it is large enough (setting
        /// the element after the last to <c>null</c>), else a new array of the same element type.
        /// </summary>
        public virtual object?[] ToArray(object?[] a)
        {
            int n = Size();
            if (a.Length < n)
            {
                a = (object?[]) Array.CreateInstance(a.GetType().GetElementType(), n);
            }
            for (int i = 0; i < n; i++)
            {
                a[i] = Get(i);
            }
            if (a.Length > n)
            {
                a[n] = null;
            }
            return a;
        }

        /// <summary>Java <c>iterator()</c>.</summary>
        public virtual Iterator Iterator()
        {
            return new ListItr(this, 0);
        }

        /// <summary>Java <c>listIterator()</c>.</summary>
        public virtual ListIterator ListIterator()
        {
            return new ListItr(this, 0);
        }

        /// <summary>Java <c>listIterator(int)</c>.</summary>
        public virtual ListIterator ListIterator(int index)
        {
            if (index < 0 || index > Size())
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index: " + index);
            }
            return new ListItr(this, index);
        }

        /// <summary>Java <c>set(int, Object)</c> (optional operation).</summary>
        public virtual object? Set(int index, object? element)
        {
            throw new NotSupportedException();
        }

        /// <summary>Java <c>add(int, Object)</c> (optional operation).</summary>
        public virtual void Add(int index, object? element)
        {
            throw new NotSupportedException();
        }

        /// <summary>Java <c>add(Object)</c> (optional operation): appends.</summary>
        public virtual bool Add(object? element)
        {
            Add(Size(), element);
            return true;
        }

        /// <summary>Java <c>remove(int)</c> (optional operation).</summary>
        public virtual object? JavaRemoveAt(int index)
        {
            throw new NotSupportedException();
        }

        /// <summary>Java <c>clear()</c>: removes every element (needs <see cref="JavaRemoveAt"/>).</summary>
        public virtual void Clear()
        {
            for (int i = Size() - 1; i >= 0; i--)
            {
                JavaRemoveAt(i);
            }
        }

        /// <summary>Java <c>AbstractList.equals</c>: another list with equal elements in the same order.</summary>
        public override bool Equals(object? o)
        {
            if (ReferenceEquals(o, this))
            {
                return true;
            }
            if (!(o is IList other))
            {
                return false;
            }
            int n = Size();
            if (other.Count != n)
            {
                return false;
            }
            for (int i = 0; i < n; i++)
            {
                if (!object.Equals(Get(i), other[i]))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Java <c>AbstractList.hashCode</c>.</summary>
        public override int GetHashCode()
        {
            int h = 1;
            int n = Size();
            for (int i = 0; i < n; i++)
            {
                object? e = Get(i);
                h = unchecked(31 * h + (e == null ? 0 : e.GetHashCode()));
            }
            return h;
        }

        /// <summary>Java <c>AbstractCollection.toString</c>: <c>[a, b, c]</c>.</summary>
        public override string ToString()
        {
            var sb = new System.Text.StringBuilder("[");
            int n = Size();
            for (int i = 0; i < n; i++)
            {
                if (i > 0)
                {
                    sb.Append(", ");
                }
                object? e = Get(i);
                sb.Append(ReferenceEquals(e, this) ? "(this Collection)" : (e == null ? "null" : e.ToString()));
            }
            return sb.Append(']').ToString();
        }

        /// <summary>Enumerates the elements in order.</summary>
        public IEnumerator GetEnumerator()
        {
            int n = Size();
            for (int i = 0; i < n; i++)
            {
                yield return Get(i);
            }
        }

        object? IList.this[int index]
        {
            get { return Get(index); }
            set { Set(index, value); }
        }

        int ICollection.Count
        {
            get { return Size(); }
        }

        bool IList.IsReadOnly
        {
            get { return false; }
        }

        bool IList.IsFixedSize
        {
            get { return false; }
        }

        bool ICollection.IsSynchronized
        {
            get { return false; }
        }

        object ICollection.SyncRoot
        {
            get { return this; }
        }

        int IList.Add(object value)
        {
            Add(value);
            return Size() - 1;
        }

        void IList.Insert(int index, object value)
        {
            Add(index, value);
        }

        void IList.Remove(object value)
        {
            int i = IndexOf(value);
            if (i >= 0)
            {
                JavaRemoveAt(i);
            }
        }

        void IList.RemoveAt(int index)
        {
            JavaRemoveAt(index);
        }

        void ICollection.CopyTo(Array array, int index)
        {
            int n = Size();
            for (int i = 0; i < n; i++)
            {
                array.SetValue(Get(i), index + i);
            }
        }

        private sealed class ListItr : ListIterator
        {
            private readonly AbstractList list;
            private int cursor;
            private int lastRet = -1;

            internal ListItr(AbstractList list, int index)
            {
                this.list = list;
                cursor = index;
            }

            public bool HasNext()
            {
                return cursor < list.Size();
            }

            public object? Next()
            {
                if (cursor >= list.Size())
                {
                    throw new InvalidOperationException("No such element");
                }
                lastRet = cursor;
                return list.Get(cursor++);
            }

            public bool HasPrevious()
            {
                return cursor > 0;
            }

            public object? Previous()
            {
                if (cursor <= 0)
                {
                    throw new InvalidOperationException("No such element");
                }
                lastRet = --cursor;
                return list.Get(cursor);
            }

            public int NextIndex()
            {
                return cursor;
            }

            public int PreviousIndex()
            {
                return cursor - 1;
            }

            public void Remove()
            {
                if (lastRet < 0)
                {
                    throw new InvalidOperationException();
                }
                list.JavaRemoveAt(lastRet);
                if (lastRet < cursor)
                {
                    cursor--;
                }
                lastRet = -1;
            }

            public void Set(object? o)
            {
                if (lastRet < 0)
                {
                    throw new InvalidOperationException();
                }
                list.Set(lastRet, o);
            }

            public void Add(object? o)
            {
                list.Add(cursor++, o);
                lastRet = -1;
            }
        }
    }

    /// <summary>
    /// <c>java.util.AbstractSet</c> (raw): a read-only <see cref="ICollection"/> built on
    /// <see cref="Iterator()"/> and <see cref="Size"/>.
    /// </summary>
    public abstract class AbstractSet : ICollection
    {
        /// <summary>Java <c>iterator()</c>.</summary>
        public abstract Iterator Iterator();

        /// <summary>Java <c>size()</c>.</summary>
        public abstract int Size();

        /// <summary>Java <c>contains(Object)</c>.</summary>
        public virtual bool Contains(object? o)
        {
            for (Iterator it = Iterator(); it.HasNext();)
            {
                if (object.Equals(o, it.Next()))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Java <c>isEmpty()</c>.</summary>
        public virtual bool JavaIsEmpty()
        {
            return Size() == 0;
        }

        /// <summary>Java <c>toArray()</c>.</summary>
        public virtual object?[] ToArray()
        {
            object?[] a = new object?[Size()];
            int i = 0;
            for (Iterator it = Iterator(); it.HasNext();)
            {
                a[i++] = it.Next();
            }
            return a;
        }

        /// <summary>Enumerates the elements in iterator order.</summary>
        public IEnumerator GetEnumerator()
        {
            return Iterator().AsEnumerable().GetEnumerator();
        }

        int ICollection.Count
        {
            get { return Size(); }
        }

        bool ICollection.IsSynchronized
        {
            get { return false; }
        }

        object ICollection.SyncRoot
        {
            get { return this; }
        }

        void ICollection.CopyTo(Array array, int index)
        {
            foreach (object? o in this)
            {
                array.SetValue(o, index++);
            }
        }
    }

    /// <summary>
    /// <c>java.util.AbstractMap</c> (raw): a read-only <see cref="IDictionary"/> built on
    /// <see cref="EntrySet"/>, whose elements are <see cref="MapEntry"/>s.
    /// </summary>
    public abstract class AbstractMap : IDictionary
    {
        /// <summary>Java <c>entrySet()</c>.</summary>
        public abstract ICollection EntrySet();

        /// <summary>Java <c>size()</c>.</summary>
        public virtual int Size()
        {
            return EntrySet().Count;
        }

        /// <summary>Java <c>isEmpty()</c>.</summary>
        public virtual bool JavaIsEmpty()
        {
            return Size() == 0;
        }

        /// <summary>Java <c>get(Object)</c>: the value, or <c>null</c>.</summary>
        public virtual object? Get(object? key)
        {
            foreach (MapEntry e in EntrySet())
            {
                if (object.Equals(key, e.Key))
                {
                    return e.Value;
                }
            }
            return null;
        }

        /// <summary>Java <c>containsKey(Object)</c>.</summary>
        public virtual bool ContainsKey(object? key)
        {
            foreach (MapEntry e in EntrySet())
            {
                if (object.Equals(key, e.Key))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Java <c>containsValue(Object)</c>.</summary>
        public virtual bool ContainsValue(object? value)
        {
            foreach (MapEntry e in EntrySet())
            {
                if (object.Equals(value, e.Value))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Java <c>put(Object, Object)</c> (optional operation).</summary>
        public virtual object? Put(object? key, object? value)
        {
            throw new NotSupportedException();
        }

        /// <summary>Java <c>remove(Object)</c> (optional operation).</summary>
        public virtual object? JavaRemove(object? key)
        {
            throw new NotSupportedException();
        }

        /// <summary>Java <c>clear()</c> (optional operation).</summary>
        public virtual void Clear()
        {
            throw new NotSupportedException();
        }

        /// <summary>Java <c>keySet()</c>: a snapshot of the keys.</summary>
        public virtual ICollection KeySet()
        {
            var keys = new ArrayList();
            foreach (MapEntry e in EntrySet())
            {
                keys.Add(e.Key);
            }
            return keys;
        }

        /// <summary>Java <c>values()</c>: a snapshot of the values.</summary>
        public virtual ICollection Values()
        {
            var values = new ArrayList();
            foreach (MapEntry e in EntrySet())
            {
                values.Add(e.Value);
            }
            return values;
        }

        /// <summary>Java <c>AbstractMap.toString</c>: <c>{k1=v1, k2=v2}</c>.</summary>
        public override string ToString()
        {
            var sb = new System.Text.StringBuilder("{");
            bool first = true;
            foreach (MapEntry e in EntrySet())
            {
                if (!first)
                {
                    sb.Append(", ");
                }
                first = false;
                sb.Append(e.Key).Append('=').Append(e.Value);
            }
            return sb.Append('}').ToString();
        }

        object? IDictionary.this[object key]
        {
            get { return Get(key); }
            set { Put(key, value); }
        }

        ICollection IDictionary.Keys
        {
            get { return KeySet(); }
        }

        ICollection IDictionary.Values
        {
            get { return Values(); }
        }

        bool IDictionary.IsReadOnly
        {
            get { return false; }
        }

        bool IDictionary.IsFixedSize
        {
            get { return false; }
        }

        int ICollection.Count
        {
            get { return Size(); }
        }

        bool ICollection.IsSynchronized
        {
            get { return false; }
        }

        object ICollection.SyncRoot
        {
            get { return this; }
        }

        bool IDictionary.Contains(object key)
        {
            return ContainsKey(key);
        }

        void IDictionary.Add(object key, object value)
        {
            Put(key, value);
        }

        void IDictionary.Remove(object key)
        {
            JavaRemove(key);
        }

        IDictionaryEnumerator IDictionary.GetEnumerator()
        {
            var list = new ArrayList();
            foreach (MapEntry e in EntrySet())
            {
                list.Add(new DictionaryEntry(e.Key, e.Value));
            }
            return new EntryEnumerator(list);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IDictionary) this).GetEnumerator();
        }

        void ICollection.CopyTo(Array array, int index)
        {
            foreach (MapEntry e in EntrySet())
            {
                array.SetValue(new DictionaryEntry(e.Key, e.Value), index++);
            }
        }

        private sealed class EntryEnumerator : IDictionaryEnumerator
        {
            private readonly ArrayList entries;
            private int i = -1;

            internal EntryEnumerator(ArrayList entries)
            {
                this.entries = entries;
            }

            public DictionaryEntry Entry
            {
                get { return (DictionaryEntry) entries[i]; }
            }

            public object Key
            {
                get { return Entry.Key; }
            }

            public object Value
            {
                get { return Entry.Value; }
            }

            public object Current
            {
                get { return Entry; }
            }

            public bool MoveNext()
            {
                return ++i < entries.Count;
            }

            public void Reset()
            {
                i = -1;
            }
        }
    }
}
