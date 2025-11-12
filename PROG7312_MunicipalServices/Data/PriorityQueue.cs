using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROG7312_MunicipalServices.Data
{
    internal class PriorityQueue<T>
    {
        private readonly SortedDictionary<int, Queue<T>> _dict = new SortedDictionary<int, Queue<T>>();

        public void Enqueue(int priority, T item)
        {
            if (!_dict.TryGetValue(priority, out var q))
            {
                q = new Queue<T>();
                _dict[priority] = q;
            }
            q.Enqueue(item);
        }

        public T Dequeue()
        {
            foreach (var kv in _dict)
            {
                var q = kv.Value;
                if (q.Count > 0)
                {
                    var item = q.Dequeue();
                    if (q.Count == 0) _dict.Remove(kv.Key);
                    return item;
                }
            }
            throw new InvalidOperationException("Queue is empty");
        }

        public bool IsEmpty()
        {
            foreach (var q in _dict.Values) if (q.Count > 0) return false;
            return true;
        }
    }
}
