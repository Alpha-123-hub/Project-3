using InfluencerAnalysis.Algorithms;
using InfluencerAnalysis.Model;
using System;

namespace InfluencerAnalysis
{
    class App
    {
        static void Main()
        {
            Console.WriteLine("Influencer Analysis Tool");
            Console.WriteLine("1) Use unweighted network");
            Console.WriteLine("2) Use weighted network");
            Console.Write("Select option (1/2): ");

            string input = Console.ReadLine();

            if (input == "1")
            {
                string path = "Data/unweighted_network.csv";
                Console.WriteLine($"Loading unweighted network from: {path}");
                SocialNetwork net = SocialNetwork.FromUnweightedCsv(path);

                var scores = Metrics.CalculateUnweighted(net);
                Metrics.ShowBestAndWorst(scores);
            }
            else if (input == "2")
            {
                string path = "Data/weighted_network.csv";
                Console.WriteLine($"Loading weighted network from: {path}");
                SocialNetwork net = SocialNetwork.FromWeightedCsv(path);

                var scores = Metrics.CalculateWeighted(net);
                Metrics.ShowBestAndWorst(scores);
            }
            else
            {
                Console.WriteLine("Unknown option.");
            }

            Console.WriteLine("\nDone. Press any key to exit...");
            Console.ReadKey();
        }
    }
}
