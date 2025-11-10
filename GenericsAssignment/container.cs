using System;
using System.Collections.Generic;

namespace GenericsAssignment
{
    // Interface: Defines contract for storage/retrieval
    public interface IStorable<T>
    {
        void Save(T item);      // Method to store
        T[] RetrieveAll();      // Method to retrieve all as array
        int Count { get; }      // Read-only property
    }

    // Generic class: Container<T> implementing IStorable<T>
    public class Container<T> : IStorable<T> where T : class  // Optional constraint: T must be a reference type (e.g., no primitives like int)
    {
        private List<T> items;  // camelCase for fields

        // Constructor: Initialize the list
        public Container()
        {
            items = new List<T>();
        }

        // Implements Save
        public void Save(T item)
        {
            items.Add(item);
        }

        // Implements RetrieveAll
        public T[] RetrieveAll()
        {
            return items.ToArray();  // Convert List<T> to T[]
        }

        // Implements Count
        public int Count => items.Count;

        // Extension: FindMax (requires IComparable<T> constraint if used)
        // Uncomment the next line in class declaration to enable: where T : IComparable<T>
        // public T FindMax()
        // {
        //     if (items.Count == 0) throw new InvalidOperationException("Empty container");
        //     T max = items[0];
        //     foreach (var item in items)
        //     {
        //         if (item.CompareTo(max) > 0) max = item;
        //     }
        //     return max;
        // }
    }
}