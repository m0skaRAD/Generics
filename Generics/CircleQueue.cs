using System;
using System.Collections.Generic;
using System.Text;

namespace Generics
{
    internal class CircleQueue<T>
    {
        private T[] _arr;
        private int _tail;
        private int _head;
        private int _count;


        public bool IsEmpty()
        {
            return _count == 0;
        }
        public bool IsFull()
        {
            return (_count == _arr.Length);
        }
        public CircleQueue(int size)
        {
            _arr = new T[size];
            _tail = 0;
            _head = 0;
            _count = 0;
        }
        public void Enqueue(T item)
        {
            if (IsFull())
            {
                throw new Exception("Queue is full");
            }
            _arr[_tail] = item;
            _tail = (_tail+1) % _arr.Length;
            _count++;
        }
        public T Dequeue()
        {
            if (IsEmpty())
            {
                throw new Exception("Queue is empty");
            }
            T item = _arr[_head];
            _arr[_head] = default;
            _head = (_head+1) % _arr.Length;
            _count--;
            return item;
        }

        public T Peek()
        {
            if (IsEmpty())
            {
                throw new Exception("Queue is empty");
            }
            return _arr[_head];
        }

    }
}
