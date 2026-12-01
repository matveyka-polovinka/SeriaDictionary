using System.Collections.Generic;
using UnityEngine;

namespace SeriaDictFramework
{
    [System.Serializable]
    public sealed class SerializedDictionary<TKey, TValue>
    {
        [SerializeField] private List<SeriaDictItem> _items;

        private Dictionary<TKey, TValue> _value;
        public Dictionary<TKey, TValue> Value
        {
            get
            {
                if(_value != null) return _value;

                _value = new();
                foreach(var i in _items) _value.Add(i.Key, i.Value); 
                return _value;
            }
        }

        [System.Serializable]
        public class SeriaDictItem
        {
            public TKey Key;
            public TValue Value;
        }
    }
}