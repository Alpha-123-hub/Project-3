using System;
using System.Collections.Generic;
using System.Linq;
using InfluencerAnalysis.Model;

namespace InfluencerAnalysis.Algorithms
{
    public static class Metrics
    {
        // ---------- BFS distances ----------
        private static Dictionary<string, int> Bfs(SocialNetwork net, string source)
        {
            var dist = new Dictionary<string, int>();
            var q = new Queue<string>();

            foreach (string node in net.Nodes)
            {
                dist[node] = int.MaxValue;
            }

            dist[source] = 0;
            q.Enqueue(source);

            var adj = net.Adjacency;

            while (q.Count > 0)
            {
                string current = q.Dequeue();

                if (!adj.ContainsKey(current))
                    continue;

                foreach (Edge e in adj[current])
                {
                    string next = e.Target;
                    if (dist[next] == int.MaxValue)
                    {
                        dist[next] = dist[current] + 1;
                        q.Enqueue(next);
                    }
                }
            }

            return dist;
        }

        // ---------- Dijkstra distances ----------
        private static Dictionary<string, double> Dijkstra(SocialNetwork net, string source)
        {
            var dist = new Dictionary<string, double>();
            var visited = new Dictionary<string, bool>();

            foreach (string node in net.Nodes)
            {
                dist[node] = double.PositiveInfinity;
                visited[node] = false;
            }

            dist[source] = 0.0;

            var adj = net.Adjacency;

            for (int step = 0; step < net.Size; step++)
            {
                string bestNode = null;
                double bestDist = double.PositiveInfinity;

                foreach (string node in net.Nodes)
                {
                    if (!visited[node] && dist[node] < bestDist)
                    {
                        bestDist = dist[node];
                        bestNode = node;
                    }
                }

                if (bestNode == null)
                    break;

                visited[bestNode] = true;

                if (!adj.ContainsKey(bestNode))
                    continue;

                foreach (Edge e in adj[bestNode])
                {
                    double candidate = dist[bestNode] + e.Weight;
                    if (candidate < dist[e.Target])
                    {
                        dist[e.Target] = candidate;
                    }
                }
            }

            return dist;
        }

        // ---------- Influence: unweighted ----------
        public static Dictionary<string, double> CalculateUnweighted(SocialNetwork net)
        {
            var result = new Dictionary<string, double>();
            int n = net.Size;

            foreach (string v in net.Nodes)
            {
                var dist = Bfs(net, v);
                int sum = dist.Values.Where(x => x != int.MaxValue).Sum();

                double score = sum == 0 ? 0.0 : (double)(n - 1) / sum;
                result[v] = score;
            }

            return result;
        }

        // ---------- Influence: weighted ----------
        public static Dictionary<string, double> CalculateWeighted(SocialNetwork net)
        {
            var result = new Dictionary<string, double>();
            int n = net.Size;

            foreach (string v in net.Nodes)
            {
                var dist = Dijkstra(net, v);
                double sum = dist.Values.Sum();

                double score = sum == 0 ? 0.0 : (double)(n - 1) / sum;
                result[v] = score;
            }

            return result;
        }

        public static void ShowBestAndWorst(Dictionary<string, double> scores)
        {
            var list = scores.OrderByDescending(p => p.Value).ToList();

            var top = list.First();
            var bottom = list.Last();

            Console.WriteLine();
            Console.WriteLine($"Highest influence : {top.Key} (score {top.Value:F4})");
            Console.WriteLine($"Lowest influence  : {bottom.Key} (score {bottom.Value:F4})");
        }
    }
}
