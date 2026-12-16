using System;
using System.Collections.Generic;
using System.Text;

namespace Generics
{
    internal class OdnoList<T>
    {
        private class Node
        {
            public T _data;
            public Node _next;

            public Node(T data)
            {
                _data = data;
                _next = null;
            }
            
        }
        private Node _head;
        public int _count { get; private set; }

        public bool IsEmpty()
        {
            return _count == 0;
        }

        public void AddFirst(T item)
        {
            Node newNode = new Node(item);
            newNode._next = _head;
            _head = newNode;
            _count++;
        }
        public void AddLast(T item)
        {
            Node newNode = new Node(item);

            if (_head == null)
            {
                _head = newNode;
            }
            else
            {
                Node current = _head;
                while (current._next != null)
                {
                    current = current._next;
                }
                current._next = newNode;
            }

            _count++;
        }
        public void RemoveFirst()
        {
            if (IsEmpty())
            {
                throw new Exception("List is empty");
            }

            _head = _head._next;
            _count--;
        }
        public void RemoveLast()
        {
            if (IsEmpty())
            {
                throw new Exception("List is empty");
            }
            Node current = _head;
            while (current._next._next != null)
            {
                current = current._next;
            }
            current._next = null;
            _count--;
        }

    }
}
