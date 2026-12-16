using System;
using System.Collections.Generic;
using System.Text;

namespace Generics
{
    internal class PriorityQueue<T>
    {
        private List<(T Item, int Prority)> _items = new List<(T, int)>();
        
        public void Insert(T item, int Prority)
        {
            _items.Add((item, Prority));
        }
        public bool IsEmpty()
        {
            return _items.Count == 0;
        }
        public int Count()
        {
            return _items.Count;
        }
        public T GetBest()
        {
            if (IsEmpty())
            {
                throw new Exception("List is empty");
            }
            int bestindex = 0;
            for(int i = 1; i < _items.Count; i++)
            {
                if (_items[i].Prority < _items[bestindex].Prority)
                {
                    bestindex = i;
                }
            }
            return _items[bestindex].Item;
        }
        public void DeleteBest()
        {
            if (IsEmpty())
            {
                throw new Exception("List is empty");
            }
            int bestindex = 0;
            for(int i = 1; i < _items.Count; i++)
            {
                if (_items[i].Prority < _items[bestindex].Prority)
                {
                    bestindex = i;
                }
            }
            _items.RemoveAt(bestindex);
        }
    }
}
