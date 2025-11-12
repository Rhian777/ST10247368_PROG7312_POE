using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PROG7312_MunicipalServices.Models;

namespace PROG7312_MunicipalServices.Data
{
    public class MinHeap
    {
        private List<Issue> heap = new List<Issue>();

        public void Insert(Issue issue)
        {
            heap.Add(issue);
            
            int i = heap.Count - 1;
            
            while (i > 0)
            {
                int parent = (i - 1) / 2;
                
                if (heap[i].Priority >= heap[parent].Priority)
                {
                    break;
                }

                Swap(i, parent);
                
                i = parent;
            }
        }

        public Issue ExtractMin()
        {
            if (heap.Count == 0)
            {
                return null;
            }

            var min = heap[0];
            
            heap[0] = heap[^1];
            
            heap.RemoveAt(heap.Count - 1);
            
            Heapify(0);
            
            return min;
        }

        public Issue PeekMin()
        {
            if (heap.Count > 0)
            {
                return heap[0];
            }
            else
            {
                return null;
            }

        }

        private void Heapify(int i)
        {
            int left = 2 * i + 1;
            int right = 2 * i + 2;
            int smallest = i;

            if (left < heap.Count && heap[left].Priority < heap[smallest].Priority)
            {
                smallest = left;
            }

            if (right < heap.Count && heap[right].Priority < heap[smallest].Priority)
            {
                smallest = right;
            }

            if (smallest != i)
            {
                Swap(i, smallest);
                Heapify(smallest);
            }
        }

        private void Swap(int a, int b)
        {
            var temp = heap[a];
            heap[a] = heap[b];
            heap[b] = temp;
        }

        public int Count()
        {
            return heap.Count;
        }
        public IEnumerable<Issue> AllIssues()
        {
            return heap;
        }
    }
}
