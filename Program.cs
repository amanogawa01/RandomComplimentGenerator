using System;
using System.IO;
using System.Text.Json;

namespace RandomComplimentGenerator
{
    internal class Program
    {
        private static void Main()
        {
            var filePath = File.ReadAllText("../../../compliments.json");
            Compliment? c = JsonSerializer.Deserialize<Compliment>(filePath);
            if (c?.Compliments != null)
            {
                Random r = new();
                int i = r.Next(c.Compliments.Length);
                Console.WriteLine(c.Compliments[i]);
                Console.ReadKey();
            }
        }

        public class Compliment
        {
            public string[]? Compliments { get; set; }
        }
    }
}