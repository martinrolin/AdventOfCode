using NetTopologySuite.Geometries;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace AdventOfCode._2025
{

    class Day11 : Helper
    {

        private Dictionary<string, List<string>> dict = new();
        private long part2 = 0;
        Dictionary<(string, bool, bool), long> cache = new();
        public void Solve()
        {
            long part1 = 0;
            
            string allText = File.ReadAllText("Input\\2025\\day11.txt");
            var input = allText.Split("\r\n").ToList();

            
            foreach (var line in input)
            {
                var key = line.Split(": ").First();
                var values = line.Split(": ").Last().Split(" ").ToList();
                dict[key] = values;
            }

            Queue<string> queue = new();
            queue.Enqueue("you");
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                
                if (current == "out")
                {
                    part1++;
                    
                }
                else if (dict.ContainsKey(current))
                {
                    foreach (var item in dict[current])
                    {
                        queue.Enqueue(item);
                    }
                }
            }

            part2 = Traverse("svr", false, false);

            WriteResult(11, part1, part2, Result.twoStars);

         }

        long Traverse(string current, bool fft, bool dac)
        {
            if (current == "out" && fft && dac)
            {
                return 1;
            }
            else if (current == "out")
            {
                return 0;
            }

            long count = 0;
            if (dict.ContainsKey(current))
            {
                foreach (var item in dict[current])
                {                    
                    var nextfft = fft || (item == "fft");
                    var nextdac = dac || (item == "dac");

                    if (cache.ContainsKey((item, nextfft, nextdac)))
                    {
                        count += cache[(item, nextfft, nextdac)];
                    }
                    else
                    {
                        count += Traverse(item, nextfft, nextdac);
                    }                  
                }
            }
            cache[(current, fft, dac)] = count;
            return count;
        }
    }
}