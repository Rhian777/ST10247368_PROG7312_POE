using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using PROG7312_MunicipalServices.Models;

namespace PROG7312_MunicipalServices.Data
{
    public class Graph
    {
        private Dictionary<string, List<(string, int)>> adj = new Dictionary<string, List<(string, int)>>();

        private Dictionary<string, List<Issue>> wardDict = new Dictionary<string, List<Issue>>();

        public void AddIssue(Issue issue)
        {
            if (issue == null || string.IsNullOrWhiteSpace(issue.Location))
            {
                return;
            }

            if (!adj.ContainsKey(issue.Location))
            {
                adj[issue.Location] = new List<(string, int)>();
            }

            if (!wardDict.ContainsKey(issue.Location))
            {
                wardDict[issue.Location] = new List<Issue>();
            }

            if (!wardDict[issue.Location].Any(i => i.RequestID == issue.RequestID))
            {
                wardDict[issue.Location].Add(issue);
            }
        }

        public void AddEdge(string wardA, string wardB, int weight)
        {
            if (wardA == wardB)
            {
                return;
            }

            if (!adj.ContainsKey(wardA))
            {
                adj[wardA] = new List<(string, int)>();
            }

            if (!adj.ContainsKey(wardB))
            {
                adj[wardB] = new List<(string, int)>();
            }

            if (!adj[wardA].Any(e => e.Item1 == wardB))
            {
                adj[wardA].Add((wardB, weight));
            }

            if (!adj[wardB].Any(e => e.Item1 == wardA))
            {
                adj[wardB].Add((wardA, weight));
            }
        }

        public IEnumerable<string> GetAllWards()
        {
            return adj.Keys;
        }


        public List<Issue> GetIssuesByWard(string ward)
        {
            if (wardDict.ContainsKey(ward))
            {
                return wardDict[ward];
            }
            else
            {
                return new List<Issue>();
            }

        }

        public IEnumerable<string> BFS(string startWard)
        {
            if (!adj.ContainsKey(startWard))
            {
                yield break; ;
            }

            var visited = new HashSet<string>();

            var queue = new Queue<string>();

            visited.Add(startWard);

            queue.Enqueue(startWard);

            while (queue.Count > 0)
            {
                var ward = queue.Dequeue();

                yield return ward;

                var neighbors = adj[ward].ToList();
                
                for (int i = 0; i < neighbors.Count; i++)
                {
                    string neighbor = neighbors[i].Item1; 

                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }

            }
        }
        public List<(string, string, int)> ComputeMST()
        {
            var edges = new List<(string, string, int)>();
            
            var keys = adj.Keys.ToList();

            for (int i = 0; i < keys.Count; i++)
            {
                string from = keys[i];
                var neighbors = adj[from];

                for (int j = 0; j < neighbors.Count; j++)
                {
                    string to = neighbors[j].Item1;
                    int weight = neighbors[j].Item2;

                    if (string.Compare(from, to) < 0)
                    {
                        edges.Add((from, to, weight));
                    }
                }
            }

            edges.Sort(delegate ((string, string, int) a, (string, string, int) b)
            {
                return a.Item3.CompareTo(b.Item3);
            });

            var parent = adj.Keys.ToDictionary(v => v, v => v);

            var mst = new List<(string, string, int)>();
            
            for (int i = 0; i < edges.Count; i++)
            {
                string a = edges[i].Item1;
                string b = edges[i].Item2;
                int w = edges[i].Item3;

                if (Find(a, parent) != Find(b, parent))
                {
                    mst.Add((a, b, w));
                    Union(a, b, parent);
                }
            }

            return mst;
        }

        private string Find(string v, Dictionary<string, string> parent)
        {
            if (parent[v] == v)
            {
                return v;
            }

            parent[v] = Find(parent[v], parent);
        
            return parent[v];
        }

        private void Union(string a, string b, Dictionary<string, string> parent)
        {
            parent[Find(a, parent)] = Find(b, parent);
        }

    }
}
