using System;
using System.Collections.Generic;
using System.IO;

namespace InfluencerAnalysis.Model
{
    public class Edge
    {
        public string Target { get; set; }
        public double Weight { get; set; }

        public Edge(string target, double weight)
        {
            Target = target;
            Weight = weight;
        }
    }

    public class SocialNetwork
    {
        private readonly Dictionary<string, List<Edge>> _neighbours
            = new Dictionary<string, List<Edge>>();

        public bool Weighted { get; private set; }

        public IEnumerable<string> Nodes => _neighbours.Keys;

        public int Size => _neighbours.Count;

        public IReadOnlyDictionary<string, List<Edge>> Adjacency => _neighbours;

        private SocialNetwork(bool weighted)
        {
            Weighted = weighted;
        }

        private void AddConnection(string from, string to, double w)
        {
            if (!_neighbours.ContainsKey(from))
            {
                _neighbours[from] = new List<Edge>();
            }

            _neighbours[from].Add(new Edge(to, w));
        }

        // ----- UNWEIGHTED CSV loader -----
        public static SocialNetwork FromUnweightedCsv(string path)
        {
            var net = new SocialNetwork(false);

            foreach (string line in File.ReadLines(path))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split(',');
                if (parts.Length < 2)
                    continue;

                string a = parts[0].Trim();
                string b = parts[1].Trim();

                if (a.Length == 0 || b.Length == 0)
                    continue;

                // undirected
                net.AddConnection(a, b, 1.0);
                net.AddConnection(b, a, 1.0);
            }

            return net;
        }

        // ----- WEIGHTED CSV loader -----
        public static SocialNetwork FromWeightedCsv(string path)
        {
            var net = new SocialNetwork(true);

            bool first = true;

            foreach (string line in File.ReadLines(path))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split(',');
                if (parts.Length < 3)
                    continue;

                string a = parts[0].Trim();
                string b = parts[1].Trim();
                string weightText = parts[2].Trim();

                // handle possible header row
                if (first)
                {
                    first = false;
                    if (!double.TryParse(weightText, out _))
                    {
                        // header detected, skip it and continue
                        continue;
                    }
                }

                if (!double.TryParse(weightText, out double w))
                {
                    // skip invalid weight line
                    continue;
                }

                // undirected
                net.AddConnection(a, b, w);
                net.AddConnection(b, a, w);
            }

            return net;
        }
    }
}
