using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace _02_Genric_Class_Cashe
{
    internal class Cache<TKey, TValue>
    {
        private int _maxSize;
        private Dictionary<TKey, TValue> _dcache;
        private List<TKey> _usageOrderList;

        public Cache(int maxSize)
        {
            _maxSize = maxSize;
            _dcache= new Dictionary<TKey, TValue>();
            _usageOrderList = new List<TKey>();
        }

        private void MarkAsUsed(TKey Key)
        {
            _usageOrderList.Remove(Key);
            _usageOrderList.Add(Key);
        }

        private void RemoveLeastUsed()
        {
            TKey LeastUsedKey = _usageOrderList[0];
            _usageOrderList.RemoveAt(0);
            _dcache.Remove(LeastUsedKey);
        }

        public void Add(TKey Key, TValue Value)
        {
            if(_dcache.ContainsKey(Key))
            {
                _dcache[Key] = Value;
                MarkAsUsed(Key);
                return;
            }

            if(_dcache.Count >= _maxSize)
            {
                RemoveLeastUsed();
            }

            _dcache.Add(Key,Value);
            _usageOrderList.Add(Key);

        }

        public TValue Get(TKey Key)
        {
            if (!_dcache.ContainsKey(Key))
            {
                Console.WriteLine("Item Not Found In Cache");
            }
            MarkAsUsed(Key);
            return _dcache[Key];
        }

        public void Remove(TKey Key)
        {
            if( _dcache.ContainsKey(Key))
            {
                _dcache.Remove(Key);
                _usageOrderList.Remove(Key);
            }

        }













    }
}
