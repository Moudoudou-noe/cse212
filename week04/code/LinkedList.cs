using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

#nullable enable

namespace LinkedListProject
{
    public class Node
    {
        public int Data;
        public Node? Next;
        public Node? Prev;

        public Node(int data)
        {
            Data = data;
            Next = null;
            Prev = null;
        }
    }

    public class LinkedList : IEnumerable<int>
    {
        private Node? _head;
        private Node? _tail;

        public Node? Head => _head;
        public Node? Tail => _tail;

        // Insert at the front
        public void InsertHead(int value)
        {
            Node newNode = new(value);

            if (_head is null)
            {
                _head = newNode;
                _tail = newNode;
                return;
            }

            newNode.Next = _head;
            _head.Prev = newNode;
            _head = newNode;
        }

        // Insert at the end
        public void InsertTail(int value)
        {
            Node newNode = new(value);

            if (_tail is null)
            {
                _head = newNode;
                _tail = newNode;
                return;
            }

            _tail.Next = newNode;
            newNode.Prev = _tail;
            _tail = newNode;
        }

        // Insert after a node with specific value
        public void InsertAfter(int existingValue, int newValue)
        {
            Node? current = _head;
            while (current != null)
            {
                if (current.Data == existingValue)
                {
                    Node newNode = new(newValue);
                    newNode.Next = current.Next;
                    if (current.Next != null)
                        current.Next.Prev = newNode;

                    current.Next = newNode;
                    newNode.Prev = current;

                    if (current == _tail)
                        _tail = newNode;

                    return;
                }
                current = current.Next;
            }
        }

        // Remove head
        public void RemoveHead()
        {
            if (_head is null) return;

            if (_head == _tail)
            {
                _head = null;
                _tail = null;
                return;
            }

            _head = _head.Next;
            if (_head != null)
                _head.Prev = null;
        }

        // Remove tail
        public void RemoveTail()
        {
            if (_tail is null) return;

            if (_head == _tail)
            {
                _head = null;
                _tail = null;
                return;
            }

            _tail = _tail.Prev;
            if (_tail != null)
                _tail.Next = null;
        }

        // Remove first occurrence of value
        public void Remove(int value)
{
    if (_head is null) return;

    Node? curr = _head;
    while (curr is not null)
    {
        if (curr.Data == value)
        {
            Node? prev = curr.Prev;
            Node? next = curr.Next;

            if (prev is null) // c'est la tête
            {
                RemoveHead();
            }
            else if (next is null) // c'est la queue
            {
                RemoveTail();
            }
            else
            {
                // noeud du milieu
                prev.Next = next;
                next.Prev = prev;
            }
            return; // on supprime seulement le premier trouvé
        }

        curr = curr.Next;
    }
}

        // Replace all occurrences
        public void Replace(int oldValue, int newValue)
        {
            Node? curr = _head;
            while (curr != null)
            {
                if (curr.Data == oldValue)
                    curr.Data = newValue;
                curr = curr.Next;
            }
        }

        // Forward iteration
        public IEnumerator<int> GetEnumerator()
        {
            Node? curr = _head;
            while (curr != null)
            {
                yield return curr.Data;
                curr = curr.Next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        // Reverse iteration
        public IEnumerable<int> Reverse()
        {
            Node? curr = _tail;
            while (curr != null)
            {
                yield return curr.Data;
                curr = curr.Prev;
            }
        }

        // Convert to string
        public override string ToString()
        {
            var items = new List<int>();
            Node? curr = _head;
            while (curr != null)
            {
                items.Add(curr.Data);
                curr = curr.Next;
            }
            return $"<LinkedList>{{{string.Join(", ", items)}}}";
        }

        public bool HeadAndTailAreNull() => _head is null && _tail is null;
        public bool HeadAndTailAreNotNull() => _head != null && _tail != null;
    }

    public static class IntArrayExtensionMethods
    {
        public static string AsString(this IEnumerable array)
        {
            return "<IEnumerable>{" + string.Join(", ", array.Cast<int>()) + "}";
        }
    }
}